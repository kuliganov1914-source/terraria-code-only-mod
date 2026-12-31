using GodslayersLegacy.Content.Projectiles;
using Terraria.ID;
using WhipProjectile = GodslayersLegacy.Content.Projectiles.ThornWhip;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class ThornWhip : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 30;
            Item.DamageType = DamageClass.Summoner;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Terraria.Item.buyPrice(gold: 8);
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<WhipProjectile>();
            Item.shootSpeed = 1f;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(4).AddIngredient<SolariteBar>(2).AddTile(TileID.WorkBenches).Register();
        }
    }
}
