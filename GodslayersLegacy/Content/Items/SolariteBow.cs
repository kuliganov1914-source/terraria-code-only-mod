using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SolariteBow : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 28;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 2f;
            Item.value = Terraria.Item.buyPrice(gold: 8);
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.crit = 8;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 8f;
            Item.useAmmo = AmmoID.Arrow;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(8)
                .AddIngredient<AquamariniteBar>(2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
