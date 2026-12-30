using GodslayersLegacy.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Biomes
{
    public class TitanForgeBiome : ModBiome
    {
        public override string BestiaryIcon => "GodslayersLegacy/Content/Biomes/TitanForgeIcon";
        public override string BackgroundPath => BestiaryIcon;
        public override string MapBackground => BestiaryIcon;
        public override Color? BackgroundColor => new Color(120, 45, 35);

        public override bool IsBiomeActive(Player player) {
            if (!player.ZoneRockLayerHeight && !player.ZoneUnderworldHeight) {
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

                    int type = Main.tile[tx, ty].TileType;
                    if (type == ModContent.TileType<ForgeStone>() || type == ModContent.TileType<PyroclastOre>()) {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
