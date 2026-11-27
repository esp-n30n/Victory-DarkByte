@echo off
title Grand Theft Auto VI (VIctory)
rem ===========================================================================
rem  PON AQUI LA CARPETA DE TU JUEGO (la que tiene game_scarlett_master.exe):
set "GAME_DIR=D:\Juegos\GTA VI"
rem ===========================================================================
setlocal
set "HERE=%~dp0"
if not exist "%GAME_DIR%\game_scarlett_master.exe" (
  echo No encuentro "%GAME_DIR%\game_scarlett_master.exe".
  echo Abre este .bat con el Bloc de notas y cambia GAME_DIR por la carpeta de tu juego.
  pause
  exit /b 1
)
set "VICTORY_GAME_DIR=%GAME_DIR%"
set "VICTORY_CACHE_DIR=%HERE%cache"
set "VICTORY_DATA_DIR=%HERE%datos"
rem Mejoras de rendimiento (fork de Belobug + ajustes probados en un i5-14600K / RX 7800 XT)
set "VICTORY_PORT_CONSTANTS=1"
set "VICTORY_PORT_JOURNAL=1"
set "VICTORY_PORT_CBV=1"
set "VICTORY_PIPELINE_WAIT_MS=150"
set "VICTORY_CARD_BUFFERS_MIN_KB=256"
set "VICTORY_LAND_SKIP=1"
set "VICTORY_DSTORAGE_SLOW=1"
set "VICTORY_DSTORAGE_WORKERS=4"
rem Imagen: renderizador limpio (sin efecto VHS), reflejos de suelos arreglados, luz de interiores estable
set "VICTORY_TEMPORAL_RENDERER=6"
set "VICTORY_NO_SSR=opaque"
set "VICTORY_AMBIENT=constant:0.3"
rem Contador de fps arriba a la izquierda (F3 lo oculta)
set "VICTORY_PANEL=1"
rem Ajustes del autor del fork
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
rem Discord: "jugando a Grand Theft Auto VI" mientras el juego esta abierto
if exist "%HERE%discord\GTA6Live.exe" start "" "%HERE%discord\GTA6Live.exe"
"%HERE%victory.exe" run "%GAME_DIR%\game_scarlett_master.exe" --console series-s --execute 2> "%HERE%registro.log"
rem Prepara en segundo plano lo que se ha usado (la proxima vez va mas suave)
powershell -NoProfile -WindowStyle Hidden -Command "Start-Process -WindowStyle Hidden -FilePath '%HERE%victory.exe' -ArgumentList 'warm','--used' -RedirectStandardOutput '%HERE%warm.log' -RedirectStandardError '%HERE%warm.err.log'"
exit
