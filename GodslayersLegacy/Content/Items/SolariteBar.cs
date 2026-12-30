using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SolariteBar : ModItem
    {
        public override void SetDefaults() {
            Item.width = 30;
            Item.height = 24;
            Item.value = Terraria.Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteOreItem>(3)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}
