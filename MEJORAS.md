# Mejoras para PC (rama `a-publier`)

Cambios sobre el fork de Belobug (`Belobug/VIctory-Belobug-AMD`, basado en
`avatarmanz/VIctory-7900XTX`; los dos repositorios ya no están en GitHub, su historia
completa sigue aquí) de [VIctory](https://github.com/Marvisak/VIctory), medidos en un PC: Windows 10 19045, Intel i5-14600K (6 núcleos rápidos + 8 lentos),
AMD Radeon RX 7800 XT 16 GB, 32 GB de RAM, perfil Series S.

**Este repositorio no contiene nada del juego.** Hace falta tu propia copia.
No tiene relación con Rockstar Games, Take-Two ni Microsoft.

## Resultados

Prueba fija en la zona libre (andar y girar la cámara), misma partida:

| | Antes | Después |
|---|---|---|
| fps de media | 15,5 – 16,5 | 21,8 – 22,0 (+37 %) |
| mínimo | 14 – 15 | ~20 |
| peor frame | ~70 ms | ~50 ms |
| 40 minutos seguidos | bajaba a ~17 fps (fuga de memoria) | plano, sin cierres |

30 fps estables no se alcanzan en este PC: en zonas cargadas el hilo que envía el trabajo a
la gráfica (~36 ms), el hilo de render del propio juego (~31 ms) y la GPU (~29 ms, 75–85 %
ocupada) están todos cerca del límite.

## Cambios

| Cambio | Cómo | Efecto |
|---|---|---|
| Windows 10 | Agility SDK exportado (`D3D12SDKVersion` 620, carpeta `D3D12\`) | El juego arranca en Windows 10 |
| Fuga de memoria | Se ponen a cero los bytes de relleno de las descripciones antes de guardar la "forma" de una vista | Memoria plana; ya no baja de 22 a 17 fps en 25 minutos |
| Imagen sin efecto VHS | `VICTORY_TEMPORAL_RENDERER=6` (el reescalador temporal propio del juego en vez del FSR 4 de consola) | Imagen limpia y ~7 ms menos por frame |
| Manchas blancas en suelos | `VICTORY_NO_SSR=opaque` (sin los pases de rayos del SSR de superficies opacas) | Suelos y encimeras bien; el agua conserva sus reflejos |
| Saltar programas en release | `VICTORY_SKIP_PIPELINES` fuera de los builds de diagnóstico | |
| Descompresión | `VICTORY_DSTORAGE_WORKERS=4`, `VICTORY_DSTORAGE_SLOW=1` | ~+1 fps en CPUs híbridas |
| Cerrar | Cerrar cualquier ventana del juego termina el proceso | |
| Pantalla completa sin bordes | `VICTORY_BORDERLESS=1`: ventana propia, imagen compuesta a la resolución del monitor | Necesario para AMD Fluid Motion Frames (que no actúa por debajo de su mínimo de fps) |
| Vsync opcional | `VICTORY_PRESENT_SYNC=1` | |
| Pruebas sin molestar | `VICTORY_WINDOW_POS`, `VICTORY_WINDOW_QUIET`, `VICTORY_NO_PADS`; `VICTORY_KEYS` en release | |
| Herramientas | `VICTORY_PROF=1` (perfilador de CPU por funciones y líneas), `VICTORY_HEAP_PROF=1` (perfilador de memoria) | Con ellas se encontró la fuga |

Ajustes recomendados (además de los de `scripts\play.ps1`): `VICTORY_PORT_CONSTANTS=1`,
`VICTORY_PORT_JOURNAL=1`, `VICTORY_PORT_CBV=1`, `VICTORY_CARD_BUFFERS_MIN_KB=256`,
`VICTORY_LAND_SKIP=1`, `VICTORY_PIPELINE_WAIT_MS=150` (con 40 ms los objetos cuyo pipeline
aún se compila parpadean al moverse), `VICTORY_AMBIENT=constant:0.3` (la luz indirecta
estimada desde la pantalla hacía que una habitación se iluminara al mirar la ventana).
Todo eso está en [`scripts/jugar.cmd`](scripts/jugar.cmd).

## Probado y descartado

Más hilos o menos, núcleos rápidos, prioridades, frames en vuelo, resolución interna
menor (+1–2 fps, peor imagen) o mayor (el juego se cierra en Series S), la memoria por
encima de 4 GB en sitio (la CPU copia menos pero la GPU, al leer por PCIe, pasa al 97 %),
saltar los pases de rayos sin ray tracing (apenas cuestan), ray tracing con el renderizador
6 (imagen rota), pantalla completa exclusiva o cambiar la resolución del escritorio (el
juego se cierra), FSR de PC a 4K (0,6 fps en este PC).

## Uso

1. Compila: `cargo build --release -p victory` y copia `D3D12Core.dll` del
   [Agility SDK](https://devblogs.microsoft.com/directx/directx12agility/) a
   `target\release\D3D12\`.
2. Copia [`scripts/jugar.cmd`](scripts/jugar.cmd) junto a `victory.exe` (o descarga el
   .zip de *Releases*, que ya lo trae así), edita `GAME_DIR` y ábrelo.

Estado de Discord opcional en [`tools/discord-presence`](tools/discord-presence).

## Licencia

GPL-3.0-or-later, como VIctory. Cambios hechos con [Claude Code](https://claude.com/claude-code).
