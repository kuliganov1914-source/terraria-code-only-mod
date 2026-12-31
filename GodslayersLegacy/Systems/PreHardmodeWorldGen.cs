using GodslayersLegacy.Content.Tiles;
using System.Collections.Generic;
using Terraria;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace GodslayersLegacy.Systems
{
    public class PreHardmodeWorldGen : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
            int shiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));
            if (shiniesIndex == -1) {
                return;
            }

            tasks.Insert(shiniesIndex + 1, new ElementalOrePass("Solarite Ore", 237.4298f, ModContent.TileType<SolariteOre>(), 6E-05f, (int)GenVars.worldSurfaceLow));
            tasks.Insert(shiniesIndex + 2, new ElementalOrePass("Aquamarinite Ore", 180f, ModContent.TileType<AquamariniteOre>(), 4E-05f, Main.maxTilesY / 2));
            tasks.Insert(shiniesIndex + 3, new ElementalOrePass("Pyroclast Ore", 180f, ModContent.TileType<PyroclastOre>(), 4E-05f, Main.maxTilesY / 2));
            tasks.Insert(shiniesIndex + 4, new ElementalOrePass("Forge Stone", 120f, ModContent.TileType<ForgeStone>(), 8E-05f, Main.maxTilesY / 2));
            tasks.Insert(shiniesIndex + 5, new ElementalOrePass("Sky Marble", 180f, ModContent.TileType<SkyMarble>(), 8E-05f, (int)GenVars.worldSurfaceLow));
        }
    }

    public class ElementalOrePass : GenPass
    {
        private readonly int tileType;
        private readonly float frequency;
        private readonly int minY;

        public ElementalOrePass(string name, float loadWeight, int tileType, float frequency, int minY) : base(name, loadWeight) {
            this.tileType = tileType;
            this.frequency = frequency;
            this.minY = minY;
        }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
            progress.Message = "Generating elemental resources";
            int attempts = (int)(Main.maxTilesX * Main.maxTilesY * frequency);
            for (int k = 0; k < attempts; k++) {
                int x = WorldGen.genRand.Next(0, Main.maxTilesX);
                int y = WorldGen.genRand.Next(minY, Main.maxTilesY);
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(3, 7), WorldGen.genRand.Next(2, 6), tileType);
            }
        }
    }
}
