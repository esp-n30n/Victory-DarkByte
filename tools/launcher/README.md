# Launcher

`VIctory DarkByte.exe`: a small Windows Forms app (C# 5, .NET Framework 4, which
every Windows 10/11 has) that:

- asks for the language on first start (26 languages, in [`Strings.cs`](Strings.cs));
- remembers the game folder and checks that `game_scarlett_master.exe` is in it;
- starts `victory.exe` with the settings of [`../../scripts/play.cmd`](../../scripts/play.cmd)
  plus the chosen options, with output to `logs\victory.log`;
- shows "Playing ..." in Discord while the game runs (Discord's local pipe;
  needs your own Discord Application ID);
- checks `releases/latest` of the GitHub repository (`Repo` in `Launcher.cs`)
  and, if it is newer than `Version`, offers to download and install it,
  keeping `settings.ini`, `cache\`, `data\` and `logs\`.

## Build

    build.cmd                          (writes "VIctory DarkByte.exe" here)
    build.cmd "C:\out\VIctory DarkByte.exe"

It uses `csc.exe` from `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319`. The icon
is drawn by the launcher itself (`--write-icon`), so there are no image files.

## Command line

| | |
|---|---|
| `--play` | Start the game right away (for a desktop shortcut) |
| `--install-zip <file>` | Install a downloaded release by hand |
| `--snapshot <dir> [lang]` | Draw the windows to PNGs, show nothing |
| `--check-strings` | Write `strings-check.txt`: every language has every text |

## Adding a language

Add one `Add("code", "Native name", ...)` block in `Strings.cs` with one text per
key of `enum K`, in order, then run `--check-strings`.

## Releasing an update

1. Raise `Version` in `Launcher.cs`.
2. Publish a GitHub release tagged `vX.Y.Z` with the `.zip` as an asset (the
   launcher takes the first `.zip`).
