# Space Hulk - text configs and launch stack (DOSBox Staging 0.83.1)

| File | Destination |
|---|---|
| `hulk.conf` | `C:\Games\W40K-DOS\hulk.conf` (loaded by `HULK-STEAM.exe`) |
| `HULK.bat` | `C:\HULK\HULK.bat` (the game folder itself) |
| `HULK-STEAM.cs` | Source of the compiled wrapper `C:\Games\W40K-DOS\HULK-STEAM.exe` (build: `csc /target:winexe /out:HULK-STEAM.exe HULK-STEAM.cs`; the compiled exe is intentionally not distributed) - the Steam shortcut target |
| `Copiar-Space-Hulk.bat` | Ally desktop helper: copies the wrapper path to the clipboard for Steam's Target field |

`hulk.conf` carries the whole chain: `[webserver]` on, `[cpu] cycles = auto`, `[sdl]` fullscreen + aspect, and `[autoexec]` = `mount c C:\` -> `cd \HULK` -> `HULK.bat`. `HULK.bat` is `MAIN.exe SB C E 220 7 1 5` (sound driver, CD drive letter, language, address, IRQ, DMA, high DMA). No CD image is mounted: the CD letter argument is only a path prefix and the full game tree lives on disk.
