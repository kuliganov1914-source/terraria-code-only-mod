using GodslayersLegacy.Content.Projectiles;
using WhipProjectile = GodslayersLegacy.Content.Projectiles.ThornWhip;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class AquaBlade : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 34;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Terraria.Item.buyPrice(gold: 8);
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.crit = 5;
        }

        public override bool? UseItem(Player player) {
            int projectile = Projectile.NewProjectile(player.GetSource_FromThis(), player.Center + new Microsoft.Xna.Framework.Vector2(player.direction * 30f, 0f),
                Microsoft.Xna.Framework.Vector2.Zero, ModContent.ProjectileType<WhipProjectile>(), Item.damage, Item.knockBack, player.whoAmI);
            Main.projectile[projectile].DamageType = DamageClass.Melee;
            return true;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(6).AddIngredient<SolariteBar>(2).AddTile(TileID.WorkBenches).Register();
        }
    }
}
