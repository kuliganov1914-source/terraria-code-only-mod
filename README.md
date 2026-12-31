# Godslayers Legacy

Full-game Terraria mod following the user-provided **GODSLAYERS LEGACY** GDD.

## Rank I implementation

- `SkyHighlandsBiome` and `SkyMarble` tile.
- `SolariteOre` tile, `SolariteOreItem`, `SolariteBar` and world generation.
- `SkyAltar` with `AurelionRelic` offering and RightClick boss summon.
- `Aurelion` boss with runtime-generated state-based pixel art: idle, dash, fan, radial and meteor poses, plus three HP phases.
- Pre-Hardmode foundation: Aquamarinite and Pyroclast ores/bars, ForgeStone, TitanForge biome and world generation.
- Sky Wisp, Reef Crab and Forge Hound enemies with vertical two-frame sprites, drops and natural spawn conditions.
- Solarite Bow, AquaBlade and PyroWand weapons with recipes and runtime-generated PyroBolt and SolarSpear textures.
- Solarite Charm, Aquamarinite Anklet, Pyroclast Emblem and their buffs.
- Solarite Helmet, Breastplate and Leggings with equip textures, individual bonuses and the Elemental Aegis set buff.
- `AurelionSpark` accessory with an `R` keybind dash and brief invulnerability.
- English and Russian localization.

Boss and attack visuals are generated from C# pixel canvases on the main thread. Sprite-based trails, particles and explosions do not use GPU primitives or PNG assets for these effects.

## Installation

Copy the `GodslayersLegacy` folder into the tModLoader `Mod Sources` folder, enable the mod and restart Terraria.

## Verification

The source has not been compiled against Terraria/tModLoader assemblies in this repository. Build and test it with tModLoader 1.4.4.
