using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class SolariteLeggings : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.defense = 5;
            Item.value = Terraria.Item.buyPrice(gold: 6);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateEquip(Player player) {
            player.moveSpeed += 0.05f;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(8)
                .AddIngredient<AquamariniteBar>(2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
