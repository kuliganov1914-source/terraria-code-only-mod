# terraria-code-only-mod

Original boss mod for **tModLoader 1.4.4** with no custom PNG files. Items, the boss and the projectile reference vanilla Terraria textures through their `Texture` properties.

## Content

- **The Null Compiler** — an original two-phase boss with orbiting movement, radial attacks and aimed attacks.
- **Null Core** — boss summon item.
- **Single File Sword** — high-damage melee drop.
- **Stack Overflow Staff** — magic weapon drop.
- **Monochrome Charm** — accessory drop with endurance, movement and minion bonuses.
- English and Russian localization.

## Installation

1. Copy the `CodeOnlyMod` folder into the `Mod Sources` folder of tModLoader.
2. Enable **Code Only Mod** in the mod browser and restart Terraria.
3. Use **Null Core** to summon the boss.

The repository intentionally contains no PNG files. tModLoader can use a placeholder mod icon when `icon.png` is absent.

## Verification

The source has not been compiled against Terraria/tModLoader assemblies in this repository. Build and test it with tModLoader 1.4.4.
