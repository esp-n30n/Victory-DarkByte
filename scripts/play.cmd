@echo off
title VIctory DarkByte
rem ===========================================================================
rem  PUT YOUR GAME FOLDER HERE (the one with game_scarlett_master.exe):
set "GAME_DIR=C:\Games\MyGame"
rem ===========================================================================
rem  The launcher ("VIctory DarkByte.exe") does the same with a UI; this is the
rem  no-launcher way. Keep this file next to victory.exe.
setlocal
set "HERE=%~dp0"
if not exist "%GAME_DIR%\game_scarlett_master.exe" (
  echo "%GAME_DIR%\game_scarlett_master.exe" was not found.
  echo Open this file in Notepad and set GAME_DIR to your game folder.
  pause
  exit /b 1
)
set "VICTORY_GAME_DIR=%GAME_DIR%"
set "VICTORY_CACHE_DIR=%HERE%cache"
set "VICTORY_DATA_DIR=%HERE%data"
rem Performance (Belobug's fork + settings measured on an i5-14600K / RX 7800 XT)
set "VICTORY_PORT_CONSTANTS=1"
set "VICTORY_PORT_JOURNAL=1"
set "VICTORY_PORT_CBV=1"
set "VICTORY_PIPELINE_WAIT_MS=150"
set "VICTORY_CARD_BUFFERS_MIN_KB=256"
set "VICTORY_LAND_SKIP=1"
set "VICTORY_DSTORAGE_SLOW=1"
set "VICTORY_DSTORAGE_WORKERS=4"
rem Picture: clean renderer (no VHS look), floor reflections fixed, stable indoor light
set "VICTORY_TEMPORAL_RENDERER=6"
set "VICTORY_NO_SSR=opaque"
set "VICTORY_AMBIENT=constant:0.3"
rem FPS counter in the top-left corner (F3 hides it)
set "VICTORY_PANEL=1"
rem Borderless fullscreen (remove this line for a window)
set "VICTORY_BORDERLESS=1"
rem Settings of the fork's author
set "VICTORY_PIPELINE_BOOK=1"
set "VICTORY_TEXTURE_NO_WAIT=1"
set "VICTORY_RELAY=2"
set "VICTORY_WIDE_BACK=1"
set "VICTORY_CARD_REHASH_RUNS=1"
set "VICTORY_JOIN_COPIES=1"
set "VICTORY_INDIRECT_WINDOW=1"
set "VICTORY_RELAY_COPY=1"
set "VICTORY_CARD_STEPS=2"
set "VICTORY_INDIRECT_BATCH=2"
set "VICTORY_MAP_THREADS=1"
set "VICTORY_TITLE_PRIORITIES=0"
set "VICTORY_CARD_AWAKE=1"
set "VICTORY_SHOW_AFTER=1"
set "VICTORY_SKIP_PIPELINES=none"
set "VICTORY_THIN=1"
set "VICTORY_JOIN_PARTS=8"
set "VICTORY_UPLOAD_AHEAD=1"
if not defined VICTORY_LOG set "VICTORY_LOG=info"
cd /d "%HERE%"
if not exist "%HERE%logs" mkdir "%HERE%logs"
"%HERE%victory.exe" run "%GAME_DIR%\game_scarlett_master.exe" --console series-s --execute > "%HERE%logs\victory.log" 2>&1
rem Prepare in the background what was used (the next start is smoother)
powershell -NoProfile -WindowStyle Hidden -Command "Start-Process -WindowStyle Hidden -FilePath '%HERE%victory.exe' -ArgumentList 'warm','--used' -RedirectStandardOutput '%HERE%logs\warm.log' -RedirectStandardError '%HERE%logs\warm.err.log'"
exit
