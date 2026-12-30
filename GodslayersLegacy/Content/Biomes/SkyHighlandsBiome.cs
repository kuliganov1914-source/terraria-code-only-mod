using GodslayersLegacy.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Biomes
{
    public class SkyHighlandsBiome : ModBiome
    {
        public override string BestiaryIcon => "GodslayersLegacy/Content/Biomes/SkyHighlandsIcon";
        public override string BackgroundPath => BestiaryIcon;
        public override string MapBackground => BestiaryIcon;
        public override Color? BackgroundColor => new Color(80, 120, 200);

        public override bool IsBiomeActive(Player player) {
            if (!player.ZoneOverworldHeight && !player.ZoneSkyHeight) {
                return false;
            }

            Point pos = player.Center.ToTileCoordinates();
            for (int x = -8; x <= 8; x++) {
                for (int y = -4; y <= 4; y++) {
                    int tx = pos.X + x;
                    int ty = pos.Y + y;
                    if (tx < 0 || ty < 0 || tx >= Main.maxTilesX || ty >= Main.maxTilesY) {
                        continue;
                    }

                    if (Main.tile[tx, ty].TileType == ModContent.TileType<SkyMarble>()) {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
