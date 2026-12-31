using GodslayersLegacy.Content.Buffs;
using GodslayersLegacy.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class CycloneStaff : ModItem
    {
        public override void SetStaticDefaults() {
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
        }

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 22;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Terraria.Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.Green;
            Item.buffType = ModContent.BuffType<ElementalMinionBuff>();
            Item.shoot = ModContent.ProjectileType<VerdantMinion>();
            Item.shootSpeed = 10f;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
            position = Main.MouseWorld;
            player.LimitPointToPlayerReachableArea(ref position);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
            player.AddBuff(Item.buffType, 2);
            return true;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(6).AddIngredient<PyroclastBar>(4).AddTile(TileID.Anvils).Register();
        }
    }
}
