using GodslayersLegacy.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SolariteCharm : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.accessory = true;
            Item.defense = 2;
            Item.value = Terraria.Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.AddBuff(ModContent.BuffType<SolariteFury>(), 2);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(5)
                .AddIngredient<AquamariniteBar>(2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
