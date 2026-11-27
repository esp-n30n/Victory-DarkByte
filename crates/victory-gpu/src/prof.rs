//! A sampling profiler of our own threads (`VICTORY_PROF=1`).
//!
//! A thread of ours ("victory-prof") wakes about every millisecond between
//! `VICTORY_PROF_FROM` and `VICTORY_PROF_TO` seconds after it starts (90 and
//! 120 by default), suspends each thread whose name starts with one of
//! `VICTORY_PROF_THREADS` (comma separated; `victory-list,victory-submit` by
//! default) for a moment, and notes where it is and up to 12 callers (by the
//! images' unwind tables). Then it names the places (dbghelp, from the PDBs
//! next to the images) and logs the 60 functions most often on top (self)
//! and on the stack (inclusive), per thread group.
//!
//! Nothing is allocated while a thread is held: the stack is unwound into a
//! fixed array and counted after the thread runs again.
#![allow(unsafe_op_in_unsafe_fn)]

use std::collections::HashMap;
use std::time::{Duration, Instant};

use windows_sys::Win32::Foundation::{CloseHandle, HANDLE};
use windows_sys::Win32::System::Diagnostics::Debug::{
    CONTEXT, CONTEXT_FULL_AMD64, GetThreadContext, RtlLookupFunctionEntry, RtlVirtualUnwind, SYMBOL_INFOW,
    SymFromAddrW, SymInitializeW, UNW_FLAG_NHANDLER,
};
use windows_sys::Win32::System::Diagnostics::ToolHelp::{
    CreateToolhelp32Snapshot, TH32CS_SNAPTHREAD, THREADENTRY32, Thread32First, Thread32Next,
};
use windows_sys::Win32::System::Threading::{
    GetCurrentProcess, GetCurrentProcessId, GetThreadDescription, OpenThread, ResumeThread, SuspendThread,
    THREAD_GET_CONTEXT, THREAD_QUERY_LIMITED_INFORMATION, THREAD_SUSPEND_RESUME,
};

const DEPTH: usize = 12;

#[repr(C, align(16))]
struct Ctx(CONTEXT);

fn number(name: &str, default: f64) -> f64 {
    std::env::var(name).ok().and_then(|v| v.trim().parse().ok()).unwrap_or(default)
}

/// Starts the profiler once, if asked for.
pub(crate) fn start() {
    static ONCE: std::sync::Once = std::sync::Once::new();
    ONCE.call_once(|| {
        if std::env::var_os("VICTORY_PROF").is_none_or(|v| v != "1") {
            return;
        }
        let _ = std::thread::Builder::new().name("victory-prof".into()).spawn(run);
    });
}

/// Our threads whose names start with one of `prefixes`: (handle, group).
fn threads(prefixes: &[String]) -> Vec<(HANDLE, String)> {
    let mut found = Vec::new();
    // SAFETY: a snapshot of this process's threads, walked and closed.
    unsafe {
        let snap = CreateToolhelp32Snapshot(TH32CS_SNAPTHREAD, 0);
        if snap.is_null() || snap as isize == -1 {
            return found;
        }
        let me = GetCurrentProcessId();
        let mine = windows_sys::Win32::System::Threading::GetCurrentThreadId();
        let mut entry: THREADENTRY32 = std::mem::zeroed();
        entry.dwSize = size_of::<THREADENTRY32>() as u32;
        let mut ok = Thread32First(snap, &mut entry);
        while ok != 0 {
            if entry.th32OwnerProcessID == me && entry.th32ThreadID != mine {
                let h = OpenThread(
                    THREAD_SUSPEND_RESUME | THREAD_GET_CONTEXT | THREAD_QUERY_LIMITED_INFORMATION,
                    0,
                    entry.th32ThreadID,
                );
                if !h.is_null() {
                    let mut name: *mut u16 = std::ptr::null_mut();
                    let mut text = String::new();
                    if GetThreadDescription(h, &mut name) >= 0 && !name.is_null() {
                        let mut n = 0;
                        while *name.add(n) != 0 {
                            n += 1;
                        }
                        text = String::from_utf16_lossy(std::slice::from_raw_parts(name, n));
                        windows_sys::Win32::Foundation::LocalFree(name.cast());
                    }
                    // Threads without a name are the title's: the group "title".
                    if text.is_empty() {
                        text = "title".into();
                    }
                    match prefixes.iter().find(|p| text.starts_with(p.as_str())) {
                        Some(p) => found.push((h, p.clone())),
                        None => {
                            CloseHandle(h);
                        }
                    }
                }
            }
            ok = Thread32Next(snap, &mut entry);
        }
        CloseHandle(snap);
    }
    found
}

/// Where `thread` is: the instruction and up to `DEPTH - 1` callers.
unsafe fn sample(thread: HANDLE, out: &mut [u64; DEPTH]) -> usize {
    let mut ctx: Ctx = std::mem::zeroed();
    ctx.0.ContextFlags = CONTEXT_FULL_AMD64;
    if SuspendThread(thread) == u32::MAX {
        return 0;
    }
    let mut n = 0;
    if GetThreadContext(thread, &mut ctx.0) != 0 {
        while n < DEPTH {
            let pc = ctx.0.Rip;
            if pc == 0 {
                break;
            }
            out[n] = pc;
            n += 1;
            let mut base = 0u64;
            let entry = RtlLookupFunctionEntry(pc, &mut base, std::ptr::null_mut());
            if entry.is_null() {
                // A leaf: the return address is on top of the stack.
                let rsp = ctx.0.Rsp as *const u64;
                if rsp.is_null() {
                    break;
                }
                ctx.0.Rip = *rsp;
                ctx.0.Rsp += 8;
            } else {
                let mut data = std::ptr::null_mut();
                let mut frame = 0u64;
                RtlVirtualUnwind(UNW_FLAG_NHANDLER, base, pc, entry, &mut ctx.0, &mut data, &mut frame, std::ptr::null_mut());
            }
        }
    }
    ResumeThread(thread);
    n
}

fn run() {
    let from = Duration::from_secs_f64(number("VICTORY_PROF_FROM", 90.0));
    let to = Duration::from_secs_f64(number("VICTORY_PROF_TO", 120.0));
    let prefixes: Vec<String> = std::env::var("VICTORY_PROF_THREADS")
        .unwrap_or_else(|_| "victory-list,victory-submit".into())
        .split(',')
        .map(|s| s.trim().to_owned())
        .filter(|s| !s.is_empty())
        .collect();
    let began = Instant::now();
    while began.elapsed() < from {
        std::thread::sleep(Duration::from_millis(200));
    }
    let mut targets = threads(&prefixes);
    tracing::info!(threads = targets.len(), "profiler: sampling");
    let mut selfs: HashMap<(String, u64), u32> = HashMap::new();
    let mut incl: HashMap<(String, u64), u32> = HashMap::new();
    let mut samples: HashMap<String, u32> = HashMap::new();
    let mut stacks: HashMap<(String, Vec<u64>), u32> = HashMap::new();
    let mut last_scan = Instant::now();
    let mut stack = [0u64; DEPTH];
    while began.elapsed() < to {
        if last_scan.elapsed() > Duration::from_secs(2) {
            for (h, _) in targets.drain(..) {
                // SAFETY: handles we opened.
                unsafe { CloseHandle(h) };
            }
            targets = threads(&prefixes);
            last_scan = Instant::now();
        }
        for (h, group) in &targets {
            // SAFETY: a handle of ours to a thread of this process.
            let n = unsafe { sample(*h, &mut stack) };
            if n == 0 {
                continue;
            }
            *samples.entry(group.clone()).or_default() += 1;
            *stacks.entry((group.clone(), stack[..n].to_vec())).or_default() += 1;
            *selfs.entry((group.clone(), stack[0])).or_default() += 1;
            let mut seen: Vec<u64> = Vec::with_capacity(n);
            for &pc in &stack[..n] {
                if !seen.contains(&pc) {
                    seen.push(pc);
                    *incl.entry((group.clone(), pc)).or_default() += 1;
                }
            }
        }
        std::thread::sleep(Duration::from_micros(900));
    }
    for (h, _) in targets.drain(..) {
        // SAFETY: handles we opened.
        unsafe { CloseHandle(h) };
    }
    report(&samples, &selfs, &incl, &stacks);
}

/// The function at `pc`: its name and start.
fn name(pc: u64, cache: &mut HashMap<u64, (String, u64)>) -> (String, u64) {
    if let Some(n) = cache.get(&pc) {
        return n.clone();
    }
    const MAX: usize = 512;
    #[repr(C, align(8))]
    struct Buf([u8; size_of::<SYMBOL_INFOW>() + MAX * 2]);
    let mut buf = Buf([0; size_of::<SYMBOL_INFOW>() + MAX * 2]);
    let info = buf.0.as_mut_ptr().cast::<SYMBOL_INFOW>();
    let mut disp = 0u64;
    // SAFETY: a buffer of the size the record says; this process.
    let named = unsafe {
        (*info).SizeOfStruct = size_of::<SYMBOL_INFOW>() as u32;
        (*info).MaxNameLen = MAX as u32;
        if SymFromAddrW(GetCurrentProcess(), pc, &mut disp, info) != 0 {
            let len = ((*info).NameLen as usize).min(MAX);
            let name = std::slice::from_raw_parts((*info).Name.as_ptr(), len);
            Some((String::from_utf16_lossy(name), (*info).Address))
        } else {
            None
        }
    };
    let n = named.unwrap_or_else(|| (format!("?{pc:#x}"), pc));
    cache.insert(pc, n.clone());
    n
}

fn report(
    samples: &HashMap<String, u32>,
    selfs: &HashMap<(String, u64), u32>,
    incl: &HashMap<(String, u64), u32>,
    stacks: &HashMap<(String, Vec<u64>), u32>,
) {
    // The executable's folder (its PDB is there), then the default path.
    let dir = std::env::current_exe().ok().and_then(|p| p.parent().map(|d| d.to_string_lossy().into_owned())).unwrap_or_default();
    let path: Vec<u16> = dir.encode_utf16().chain(std::iter::once(0)).collect();
    // SAFETY: once, for this process; a NUL-terminated path.
    unsafe { SymInitializeW(GetCurrentProcess(), path.as_ptr(), 1) };
    let mut cache = HashMap::new();
    for (group, &total) in samples {
        for (what, map) in [("self", selfs), ("inclusive", incl)] {
            let mut by: HashMap<String, u32> = HashMap::new();
            for ((g, pc), &n) in map {
                if g == group {
                    *by.entry(name(*pc, &mut cache).0).or_default() += n;
                }
            }
            let mut list: Vec<(String, u32)> = by.into_iter().collect();
            list.sort_by_key(|e| std::cmp::Reverse(e.1));
            let lines: Vec<String> = list
                .iter()
                .take(60)
                .map(|(n, c)| format!("{:5.1}% {}", f64::from(*c) * 100.0 / f64::from(total.max(1)), n))
                .collect();
            tracing::info!("profiler: {group} ({total} samples), {what}:\n{}", lines.join("\n"));
        }
        // Each sample charged to the nearest function of ours on its stack
        // (what it was in, or what called into the system or the driver),
        // and that function with the foreign one it was in.
        let mut own: HashMap<String, u32> = HashMap::new();
        let mut pair: HashMap<String, u32> = HashMap::new();
        // The source line of the nearest function of ours, for the hottest.
        let mut lines_of: HashMap<String, u32> = HashMap::new();
        for ((g, st), &n) in stacks {
            if g != group {
                continue;
            }
            let Some(&pc) = st.iter().find(|pc| name(**pc, &mut cache).0.starts_with("victory")) else { continue };
            let mut line = windows_sys::Win32::System::Diagnostics::Debug::IMAGEHLP_LINEW64 {
                SizeOfStruct: size_of::<windows_sys::Win32::System::Diagnostics::Debug::IMAGEHLP_LINEW64>() as u32,
                ..Default::default()
            };
            let mut disp = 0u32;
            // SAFETY: a sized record; dbghelp owns the file name it points at.
            let at = unsafe {
                if windows_sys::Win32::System::Diagnostics::Debug::SymGetLineFromAddrW64(GetCurrentProcess(), pc, &mut disp, &mut line) != 0
                    && !line.FileName.is_null()
                {
                    let mut k = 0;
                    while *line.FileName.add(k) != 0 {
                        k += 1;
                    }
                    let file = String::from_utf16_lossy(std::slice::from_raw_parts(line.FileName, k));
                    let short = file.rsplit(['\\', '/']).take(2).collect::<Vec<_>>().into_iter().rev().collect::<Vec<_>>().join("/");
                    format!("{short}:{}", line.LineNumber)
                } else {
                    format!("{}+?", name(pc, &mut cache).0)
                }
            };
            *lines_of.entry(at).or_default() += n;
        }
        {
            let mut list: Vec<(String, u32)> = lines_of.into_iter().collect();
            list.sort_by_key(|e| std::cmp::Reverse(e.1));
            let lines: Vec<String> = list
                .iter()
                .take(60)
                .map(|(n, c)| format!("{:5.1}% {}", f64::from(*c) * 100.0 / f64::from(total.max(1)), n))
                .collect();
            tracing::info!("profiler: {group} ({total} samples), lines:\n{}", lines.join("\n"));
        }
        for ((g, st), &n) in stacks {
            if g != group {
                continue;
            }
            let names: Vec<String> = st.iter().map(|pc| name(*pc, &mut cache).0).collect();
            let Some(at) = names.iter().position(|n| n.starts_with("victory")) else { continue };
            *own.entry(names[at].clone()).or_default() += n;
            if at > 0 {
                *pair.entry(format!("{} -> {}", names[at], names[0])).or_default() += n;
            }
        }
        for (what, map) in [("charged to ours", own), ("ours -> foreign", pair)] {
            let mut list: Vec<(String, u32)> = map.into_iter().collect();
            list.sort_by_key(|e| std::cmp::Reverse(e.1));
            let lines: Vec<String> = list
                .iter()
                .take(50)
                .map(|(n, c)| format!("{:5.1}% {}", f64::from(*c) * 100.0 / f64::from(total.max(1)), n))
                .collect();
            tracing::info!("profiler: {group} ({total} samples), {what}:\n{}", lines.join("\n"));
        }
    }
}
