using GodslayersLegacy.Content.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SkyAltarItem : ModItem
    {
        public override void SetDefaults() {
            Item.DefaultToPlaceableTile(ModContent.TileType<SkyAltar>());
            Item.width = 64;
            Item.height = 64;
            Item.value = Terraria.Item.buyPrice(gold: 10);
        }
    }
}
