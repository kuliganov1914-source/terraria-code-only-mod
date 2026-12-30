using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class PyroclastBar : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.value = Terraria.Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<PyroclastOreItem>(3)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}
