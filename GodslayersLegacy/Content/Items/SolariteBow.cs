using GodslayersLegacy.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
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
            Item.shoot = ModContent.ProjectileType<SolarArrow>();
            Item.shootSpeed = 10f;
            Item.useAmmo = AmmoID.Arrow;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            type = ModContent.ProjectileType<SolarArrow>();
            return true;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SolariteBar>(8).AddIngredient<AquamariniteBar>(2).AddTile(TileID.WorkBenches).Register();
        }
    }
}
