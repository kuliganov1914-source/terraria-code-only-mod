using GodslayersLegacy.Content.Projectiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SolariteGun : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 24;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 1.5f;
            Item.value = Terraria.Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.crit = 10;
            Item.shoot = ModContent.ProjectileType<SolarArrow>();
            Item.shootSpeed = 14f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<PyroclastBar>(8).AddIngredient<SolariteBar>(4).AddTile(TileID.Anvils).Register();
        }
    }
}
