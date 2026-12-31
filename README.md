# Godslayers Legacy

Pre-Hardmode content update for Terraria 1.4.4 and tModLoader 2026.10.3.1.

## Included

- Sky Highlands and Titan Forge biomes, five tiles, three ore types, bars, recipes and world generation.
- Sky Wisp, Reef Crab and Forge Hound with animation and elemental attacks.
- Aurelion, Sylvana, Thalassa, Gephest and Eol with three health phases, state-based animation frames, distinct attack patterns and essence drops.
- Boss summoning relics and five placeable altars with right-click summoning and multiplayer spawn handling.
- Tier 1 and Tier 2 weapons for melee, magic, ranged and summoner classes.
- Functional whip AI and a minion with a buff, minion slot, targeting and owner cleanup.
- Solarite and Titan armor sets, three accessories and five God Sparks with a `P` keybind, cooldown and inventory indicator.
- English and Russian localization.

## Verification

- C# build against tModLoader 2026.10.3.1: passed with 0 errors and 0 warnings.
- Official tModLoader mod packaging: passed.
- Dedicated-server mod load: passed without mod errors.
- Small-world generation and loopback server startup: passed without mod errors.

Visual sources now use explicit pixel maps in `tools/pixel_art.py`; attack trails use discrete pixel particles in `PixelTrail.cs` rather than flat vector rays.

Hardmode and post-Moonlord content are not included yet. Final artistic refinement, true GPU shader effects, gameplay balancing and multiplayer playtesting remain separate validation work; the current visuals are not a claim of Calamity-level hand-drawn art.

See `PRE_HARDMODE_PLAN.md` for the progression roadmap.
