using GodslayersLegacy.Content.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SkyAltarItem : ModItem
    {
        public override void SetDefaults() {
            Item.DefaultToPlaceableTile(ModContent.TileType<SkyAltar>());
            Item.width = 32;
            Item.height = 32;
            Item.value = Terraria.Item.buyPrice(gold: 10);
        }
    }
}
