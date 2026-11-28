# PC enhancements

Changes on top of Belobug's fork (`Belobug/VIctory-Belobug-AMD`, based on
`avatarmanz/VIctory-7900XTX`; neither repository is on GitHub any more, their
full history is kept here) of [VIctory](https://github.com/Marvisak/VIctory),
measured on one PC: Windows 10 19045, Intel i5-14600K (6 performance + 8
efficiency cores), AMD Radeon RX 7800 XT 16 GB, 32 GB of RAM, Series S profile.

**This repository contains no game files.** You need your own copy of the game.
It is not affiliated with or endorsed by the game's developer or publisher, or
by Microsoft.

## Results

A fixed run in the open-world area (walking and turning the camera), same save:

| | Before | After |
|---|---|---|
| Average fps | 15.5 – 16.5 | 21.8 – 22.0 (+37 %) |
| Minimum | 14 – 15 | ~20 |
| Worst frame | ~70 ms | ~50 ms |
| 40 minutes in a row | dropped to ~17 fps (memory leak) | flat, no crashes |

A stable 30 fps is not reached on this PC: in busy areas the thread that sends
work to the GPU (~36 ms), the title's own render thread (~31 ms) and the GPU
(~29 ms, 75–85 % busy) are all close to the limit. Light areas run at 30 fps.

## Changes

| Change | How | Effect |
|---|---|---|
| Windows 10 | Agility SDK exported (`D3D12SDKVersion` 620, `D3D12\` folder) | The game starts on Windows 10 |
| Memory leak | The padding bytes of view descriptions are zeroed before a view's "shape" is stored | Memory stays flat; no more 22 → 17 fps after 25 minutes |
| No VHS look | `VICTORY_TEMPORAL_RENDERER=6` (the title's own temporal upscaler instead of the console FSR 4) | Clean picture and ~7 ms less per frame |
| White blotches on floors | `VICTORY_NO_SSR=opaque` (skips the ray passes of screen-space reflections on opaque surfaces) | Floors and counters look right; water keeps its reflections |
| Flicker while moving | `VICTORY_PIPELINE_WAIT_MS=150` | Objects whose pipeline is still compiling no longer blink (toggling pixels 1.15 % → 0.03 %) |
| Indoor light | `VICTORY_AMBIENT=constant:0.3` | A room no longer lights up only when you look at the window |
| Skipping programs in release | `VICTORY_SKIP_PIPELINES` outside diagnostics builds | |
| Decompression | `VICTORY_DSTORAGE_WORKERS=<n>`, `VICTORY_DSTORAGE_SLOW=1` (options; not used) | Limiting it to 4 slow cores made high-detail objects arrive late (pop-in) and was not faster in a repeat (24.6 vs 25.8 fps), so the launcher keeps the default: one worker per thread |
| Closing | Closing any game window ends the process | |
| Borderless fullscreen | `VICTORY_BORDERLESS=1`: our own window, picture composed at the monitor's resolution | Needed for AMD Fluid Motion Frames (which does not kick in below its minimum fps) |
| FPS counter | `VICTORY_PANEL=1` (F3 hides it) | |
| Optional vsync | `VICTORY_PRESENT_SYNC=1` | |
| Testing without getting in the way | `VICTORY_WINDOW_POS`, `VICTORY_WINDOW_QUIET`, `VICTORY_NO_PADS`; `VICTORY_KEYS` in release | |
| Tools | `VICTORY_PROF=1` (CPU profiler by function and line), `VICTORY_HEAP_PROF=1` (memory profiler) | They found the leak |
| Launcher | [`tools/launcher`](tools/launcher): language picker (26 languages), options, Discord status, updates | |

Every recommended setting is in [`scripts/play.cmd`](scripts/play.cmd) and in the
launcher.

## Tried and dropped

More or fewer threads, performance cores only, priorities, frames in flight, a
lower internal resolution (+1–2 fps, worse picture) or a higher one (the game
closes on Series S), memory above 4 GB in place (the CPU copies less but the GPU,
reading over PCIe, goes to 97 %), skipping ray passes without ray tracing (they
cost almost nothing), ray tracing with renderer 6 (broken picture), exclusive
fullscreen or changing the desktop resolution (the game closes), PC FSR at 4K
(0.6 fps on this PC).

## License

GPL-3.0-or-later, like VIctory. Changes made with [Claude Code](https://claude.com/claude-code).
