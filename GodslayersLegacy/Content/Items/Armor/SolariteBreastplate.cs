using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class SolariteBreastplate : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.defense = 7;
            Item.value = Terraria.Item.buyPrice(gold: 7);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateEquip(Player player) {
            player.statManaMax2 += 20;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(10)
                .AddIngredient<PyroclastBar>(2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
