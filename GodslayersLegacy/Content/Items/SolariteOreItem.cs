using GodslayersLegacy.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SolariteOreItem : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.OreDropsFromSlime[Type] = (3, 13);
        }

        public override void SetDefaults() {
            Item.DefaultToPlaceableTile(ModContent.TileType<SolariteOre>());
            Item.width = 64;
            Item.height = 64;
            Item.value = 3000;
        }
    }
}
