using Terraria.ID;
using Terraria.ModLoader;
using WhipProjectile = GodslayersLegacy.Content.Projectiles.ThornWhip;

namespace GodslayersLegacy.Content.Items
{
    public class ThornWhip : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.DefaultToWhip(ModContent.ProjectileType<WhipProjectile>(), 30, 2f, 4);
            Item.DamageType = DamageClass.Summon;
            Item.channel = true;
            Item.value = Terraria.Item.buyPrice(gold: 8);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(4).AddIngredient<SolariteBar>(2).AddTile(TileID.WorkBenches).Register();
        }
    }
}
