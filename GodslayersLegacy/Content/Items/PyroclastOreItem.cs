using GodslayersLegacy.Content.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class PyroclastOreItem : ModItem
    {
        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults() {
            Item.DefaultToPlaceableTile(ModContent.TileType<PyroclastOre>());
            Item.width = 64;
            Item.height = 64;
            Item.value = 3000;
        }
    }
}
