# Pre-Hardmode rebuild checklist

## Foundation
- Clean mod shell and resource-loading rules.
- Runtime-generated pixel textures created and disposed on the FNA main thread.
- No unstable GPU ribbon renderer.

## World and resources
- Sky Highlands and Titan Forge biomes.
- Solarite, Aquamarinite and Pyroclast ore tiles, items and bars.
- Pre-Hardmode world-generation passes and biome progression.

## Mobs
- Sky Wisp, Reef Crab and Forge Hound.
- Distinct animation states, movement and elemental attacks.
- Original code-generated sprite sheets.

## Bosses
- Aurelion: dash, aimed fans and falling stars.
- Sylvana: ground spikes, homing seeds and petal vortex.
- Thalassa: tidal crescents, ricochet pearls and geysers.
- Gephest: hammer shockwaves, magma meteors and arena heat.
- Eol: teleport strikes, lightning columns and storm vortex.
- State-based idle, windup, attack and recovery animation.

## Weapons
- Melee combo with sprite trails.
- Magic beam with a readable projectile shape.
- Unique bow ammunition and a separate ranged gun.
- Summoner whip and a functional minion staff.

## Final validation
- Compile with the target tModLoader version.
- Test loading, world generation, spawning, attacks, drops, recipes and multiplayer synchronization.
- Validate any shader pass separately before enabling it.

Current status: mod shell only; gameplay content remains to be implemented stage by stage.
