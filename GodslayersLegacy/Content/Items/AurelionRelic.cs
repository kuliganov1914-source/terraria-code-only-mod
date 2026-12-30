using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class AurelionRelic : ModItem
    {
        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.value = Terraria.Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Purple;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(5)
                .AddIngredient(ItemID.SoulofLight)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}
