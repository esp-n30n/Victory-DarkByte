//! A sampling heap profiler (`VICTORY_HEAP_PROF=1`, diagnostics builds).
//!
//! One block in 256, picked by its address (so that its release is picked
//! too, with no lookup for the others), is noted with the stack that made
//! it. Every `VICTORY_HEAP_PROF_SECS` (60) a thread of ours logs the call
//! sites that hold the most bytes of such blocks still alive, times 256:
//! where memory that is never given back is made.
#![allow(unsafe_op_in_unsafe_fn)]

use std::cell::Cell;
use std::sync::atomic::{AtomicBool, AtomicU8, Ordering};

const FRAMES: usize = 10;
/// Slots of the table (a power of two); a full table drops new blocks.
const SLOTS: usize = 1 << 20;
const RATE_BITS: u32 = 8;

#[derive(Clone, Copy)]
struct Entry {
    at: usize,
    size: usize,
    stack: [usize; FRAMES],
}

const EMPTY: Entry = Entry { at: 0, size: 0, stack: [0; FRAMES] };

static ON: AtomicU8 = AtomicU8::new(0); // 0 unknown, 1 off, 2 on
static LOCK: AtomicBool = AtomicBool::new(false);
static mut ENTRIES: *mut Entry = std::ptr::null_mut();

thread_local! {
    static INSIDE: Cell<bool> = const { Cell::new(false) };
}

fn picked(at: usize) -> bool {
    let h = (at as u64 >> 4).wrapping_mul(0x9E37_79B9_7F4A_7C15);
    (h >> (64 - RATE_BITS)) == 0
}

fn slot(at: usize) -> usize {
    ((at as u64 >> 4).wrapping_mul(0xC2B2_AE3D_27D4_EB4F) >> 44) as usize & (SLOTS - 1)
}

fn on() -> bool {
    match ON.load(Ordering::Relaxed) {
        2 => true,
        1 => false,
        _ => false, // decided by `start`
    }
}

fn lock() {
    while LOCK.compare_exchange_weak(false, true, Ordering::Acquire, Ordering::Relaxed).is_err() {
        std::hint::spin_loop();
    }
}

fn unlock() {
    LOCK.store(false, Ordering::Release);
}

/// A block was made.
pub(crate) fn made(at: *mut u8, size: usize) {
    if !on() || !picked(at as usize) {
        return;
    }
    if INSIDE.try_with(|i| i.replace(true)).unwrap_or(true) {
        return;
    }
    let mut stack = [0usize; FRAMES];
    // SAFETY: room for FRAMES addresses.
    unsafe {
        windows_sys::Win32::System::Diagnostics::Debug::RtlCaptureStackBackTrace(
            2,
            FRAMES as u32,
            stack.as_mut_ptr().cast(),
            std::ptr::null_mut(),
        )
    };
    lock();
    // SAFETY: the table is made before `ON` turns on, and used under LOCK.
    unsafe {
        let mut s = slot(at as usize);
        for _ in 0..64 {
            let e = &mut *ENTRIES.add(s);
            if e.at == 0 {
                *e = Entry { at: at as usize, size, stack };
                break;
            }
            s = (s + 1) & (SLOTS - 1);
        }
    }
    unlock();
    let _ = INSIDE.try_with(|i| i.set(false));
}

/// A block was given back.
pub(crate) fn freed(at: *mut u8) {
    if !on() || !picked(at as usize) {
        return;
    }
    lock();
    // SAFETY: as in `made`.
    unsafe {
        let mut s = slot(at as usize);
        for _ in 0..64 {
            let e = &mut *ENTRIES.add(s);
            if e.at == at as usize {
                // Keep the probe chain: mark as a tombstone of size 0 at 1.
                *e = Entry { at: 1, size: 0, stack: [0; FRAMES] };
                break;
            }
            if e.at == 0 {
                break;
            }
            s = (s + 1) & (SLOTS - 1);
        }
    }
    unlock();
}

/// Starts it, if asked for.
pub(crate) fn start() {
    static ONCE: std::sync::Once = std::sync::Once::new();
    ONCE.call_once(|| {
        if std::env::var_os("VICTORY_HEAP_PROF").is_none_or(|v| v != "1") {
            ON.store(1, Ordering::Relaxed);
            return;
        }
        let table = vec![EMPTY; SLOTS].into_boxed_slice();
        // SAFETY: set once, before `ON` turns on; never freed.
        unsafe { ENTRIES = Box::leak(table).as_mut_ptr() };
        ON.store(2, Ordering::Release);
        let _ = std::thread::Builder::new().name("victory-heapprof".into()).spawn(report_loop);
    });
}

fn report_loop() {
    INSIDE.with(|i| i.set(true));
    let secs = std::env::var("VICTORY_HEAP_PROF_SECS").ok().and_then(|v| v.parse().ok()).unwrap_or(60u64);
    let dir = std::env::current_exe().ok().and_then(|p| p.parent().map(|d| d.to_string_lossy().into_owned())).unwrap_or_default();
    let path: Vec<u16> = dir.encode_utf16().chain(std::iter::once(0)).collect();
    // SAFETY: once; a NUL-terminated path.
    unsafe {
        windows_sys::Win32::System::Diagnostics::Debug::SymInitializeW(
            windows_sys::Win32::System::Threading::GetCurrentProcess(),
            path.as_ptr(),
            1,
        )
    };
    let mut names: std::collections::HashMap<usize, String> = std::collections::HashMap::new();
    loop {
        std::thread::sleep(std::time::Duration::from_secs(secs));
        // A copy of the live entries, taken under the lock into memory made
        // before it (no allocation while it is held).
        let mut live: Vec<Entry> = Vec::with_capacity(SLOTS);
        lock();
        // SAFETY: under LOCK.
        unsafe {
            for s in 0..SLOTS {
                let e = *ENTRIES.add(s);
                if e.at > 1 && live.len() < live.capacity() {
                    live.push(e);
                }
            }
        }
        unlock();
        // By call site: the first frames that are not allocation machinery.
        let mut by: std::collections::HashMap<String, (u64, u64)> = std::collections::HashMap::new();
        let mut total = 0u64;
        for e in &live {
            let mut parts = Vec::new();
            for &pc in e.stack.iter().filter(|&&pc| pc != 0) {
                let n = names.entry(pc).or_insert_with(|| name(pc)).clone();
                if n.starts_with("alloc::") || n.starts_with("core::") || n.starts_with("std::")
                    || n.starts_with("hashbrown::") || n.contains("Counting") || n.contains("heapprof")
                    || n.starts_with("__rust") || n.starts_with("RtlCapture")
                {
                    continue;
                }
                parts.push(n);
                if parts.len() == 3 {
                    break;
                }
            }
            let key = parts.join(" < ");
            let v = by.entry(key).or_default();
            v.0 += e.size as u64;
            v.1 += 1;
            total += e.size as u64;
        }
        let mut list: Vec<_> = by.into_iter().collect();
        list.sort_by_key(|e| std::cmp::Reverse(e.1.0));
        let scale = 1u64 << RATE_BITS;
        let lines: Vec<String> = list
            .iter()
            .take(30)
            .map(|(k, (b, n))| format!("{:8.1} MB {:7} blocks  {k}", (*b * scale) as f64 / 1e6, n * scale))
            .collect();
        tracing::info!(
            "heap profile: about {:.0} MB alive in sampled blocks x{scale}:\n{}",
            (total * scale) as f64 / 1e6,
            lines.join("\n")
        );
    }
}

fn name(pc: usize) -> String {
    use windows_sys::Win32::System::Diagnostics::Debug::{SYMBOL_INFOW, SymFromAddrW};
    const MAX: usize = 400;
    #[repr(C, align(8))]
    struct Buf([u8; size_of::<SYMBOL_INFOW>() + MAX * 2]);
    let mut buf = Buf([0; size_of::<SYMBOL_INFOW>() + MAX * 2]);
    let info = buf.0.as_mut_ptr().cast::<SYMBOL_INFOW>();
    let mut disp = 0u64;
    // SAFETY: a buffer of the size the record says.
    unsafe {
        (*info).SizeOfStruct = size_of::<SYMBOL_INFOW>() as u32;
        (*info).MaxNameLen = MAX as u32;
        if SymFromAddrW(windows_sys::Win32::System::Threading::GetCurrentProcess(), pc as u64, &mut disp, info) != 0 {
            let len = ((*info).NameLen as usize).min(MAX);
            let n = String::from_utf16_lossy(std::slice::from_raw_parts((*info).Name.as_ptr(), len));
            // Generic arguments make names long: keep the path.
            return n.split('<').next().unwrap_or(&n).to_owned();
        }
    }
    format!("?{pc:#x}")
}

