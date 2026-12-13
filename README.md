![Space Hulk cover art](assets/space-hulk-cover-2.png)

# Space Hulk PC Preservation (1993)

Working preservation and playability restoration for **Space Hulk** (1993, DOS, Electronic Arts), tested on the ROG Ally X with DOSBox Staging 0.83.1.

- Portfolio guide: https://anthonylzq.dev/preservation/space-hulk
- Archive.org item: https://archive.org/details/space-hulk-pc-preservation-pack-v2

## Contents

- `preservation-guides/space-hulk.md` - the working configuration: verified source with SHA-256, install, the MAIN.exe argument interface, Steam art, controls from the manual, and the full problem/fix table.
- `preservation-guides/space-hulk-manual-en.md` - verbatim manual transcription (EN), one markdown line per printed line so the word-lookup geometry is preserved.
- `configs/space-hulk/` - DOSBox Staging config, launcher bat, the Steam wrapper source and the desktop clipboard helper; per-file destinations in its own README.
- `CHECKSUMS.txt` - SHA-256 of the planned Archive.org item files; verify with `shasum -a 256 -c CHECKSUMS.txt`.

## Verified primary source

`Space-Hulk_DOS_EN_ISO-Version.zip` (MyAbandonware), SHA-256 `efe4f2f082c510023320b26588ac2484ec1610637e803a8d9efa3d2847de00a2`, identical on the Mac master copy and the ROG Ally X copy. The EN/DE/FR manuals and the missions book ship as PDFs inside the ISO.

## Launch chain

`HULK-STEAM.exe -> dosbox --conf hulk.conf -> HULK.bat -> MAIN.exe SB C E 220 7 1 5`, no CD mount: the CD letter argument is only a path prefix and the full game tree lives on disk.
