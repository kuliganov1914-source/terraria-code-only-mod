# Explicit pixel-art pipeline

Run from the repository root:

```sh
python3 tools/pixel_art.py
```

The generator uses hand-authored ASCII pixel maps, palettes, pixel runs and explicit placement coordinates. It does not use `line`, `ellipse`, `rectangle`, GPU ribbons or vector beam rendering. Nearest-neighbor scaling is used only to preserve the pixel grid.

Generated PNG files are checked in because tModLoader loads item, NPC, tile and equipment textures as resources. The editable visual source is this generator, not the old shape-drawing scripts.

Runtime attack trails use `PixelTrail.cs`: discrete screen-space pixels with deterministic offsets, sizes and colors instead of repeated flat sprite rays.
