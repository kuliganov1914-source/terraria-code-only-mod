using GodslayersLegacy.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class CycloneStaff : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 22;
            Item.DamageType = DamageClass.Summoner;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Terraria.Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.Green;
        }

        public override bool UseItem(Player player) {
            int minionType = ModContent.ProjectileType<VerdantMinion>();
            for (int i = 0; i < Main.maxProjectiles; i++) {
                if (Main.projectile[i].active && Main.projectile[i].type == minionType && Main.projectile[i].owner == player.whoAmI) {
                    return false;
                }
            }

            Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, minionType,
                Item.damage, Item.knockBack, player.whoAmI);
            return true;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(6).AddIngredient<PyroclastBar>(4).AddTile(TileID.Anvils).Register();
        }
    }
}
