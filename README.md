# VIctory DarkByte

A PC-tuned build of [VIctory](https://github.com/Marvisak/VIctory), the
compatibility layer that runs an Xbox Series title natively on Windows from files
you supply, with a launcher that sets everything up for you.

**This repository contains no game files, code or assets.** You need your own
copy of the game. It is not affiliated with or endorsed by the game's developer
or publisher, or by Microsoft.

## What's different

- **Runs on Windows 10** (Agility SDK bundled).
- **+37 % fps** on the test PC (16 → 22 fps average in the open world) and no more
  slowdown over long sessions (a memory leak is fixed).
- **Cleaner picture**: no VHS-like streaks, no white blotches on floors, stable
  indoor lighting, no flickering objects while moving.
- **Borderless fullscreen**, an **FPS counter** (F3), and closing any game window
  closes them all.
- **A launcher** in 26 languages: pick the game folder once and press PLAY.
  It can show your game in Discord and tells you when an update is out.

Details and measurements: [ENHANCEMENTS.md](ENHANCEMENTS.md).

## Quick start

1. Download the `.zip` from [Releases](../../releases/latest) and unzip it anywhere.
2. Open **`VIctory DarkByte.exe`** and choose your language.
3. Click **Browse...** and select the folder that contains `game_scarlett_master.exe`.
4. Press **PLAY**. The first start compiles shaders and can take a few minutes.

Options in the launcher:

| Option | What it does |
|---|---|
| Borderless fullscreen | Fills the monitor (needed for AMD Fluid Motion Frames) |
| FPS counter | Shows fps in the top-left corner; F3 hides it |
| Series X profile | Higher resolution; uses more RAM (with 32 GB it can run out and stutter) |
| Show in Discord | "Playing ..." in Discord while the game runs. Create an application at <https://discord.com/developers/applications>, name it as you want it shown, and paste its *Application ID* |

Saves, shader cache and logs stay inside the launcher's folder (`data\`, `cache\`,
`logs\`). Updates keep them and your settings.

Prefer no launcher? [`scripts/play.cmd`](scripts/play.cmd) does the same: edit
`GAME_DIR` and run it.

## Requirements

- Windows 10 or 11, 64-bit
- A DirectX 12 GPU with Shader Model 6.6 and mesh shaders (AMD RX 6000/7000/9000,
  NVIDIA RTX 2000 or newer); tested on an RX 7800 XT 16 GB
- A CPU with AVX2 (Intel 4th gen or newer, AMD Ryzen); tested on an i5-14600K
- 32 GB of RAM at least (the game uses about 27 GB; 16 GB is not enough)
- About 2 GB free for the shader cache

## Build it yourself

1. Install Rust (the version in `rust-toolchain.toml`) and build:

       cargo build --release -p victory

2. Copy `D3D12Core.dll` from the [Agility SDK](https://devblogs.microsoft.com/directx/directx12agility/)
   (1.620) to `target\release\D3D12\`.
3. Build the launcher with the C# compiler that ships with Windows:

       tools\launcher\build.cmd target\release\"VIctory DarkByte.exe"

## History

This fork stacks on [avatarmanz/VIctory-7900XTX](docs/README-7900xtx.md) and
Belobug's AMD fork (both no longer on GitHub, history kept here), and on
[fxceless/victory-fork](docs/README-fxceless.md). The architecture of VIctory is
in [docs/architecture.md](docs/architecture.md).

## License

GPL-3.0-or-later, like VIctory. Changes made with [Claude Code](https://claude.com/claude-code).
