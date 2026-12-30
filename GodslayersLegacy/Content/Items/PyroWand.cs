using GodslayersLegacy.Content.Projectiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class PyroWand : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 26;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 8;
            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Terraria.Item.buyPrice(gold: 8);
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.crit = 4;
            Item.shoot = ModContent.ProjectileType<PyroBolt>();
            Item.shootSpeed = 7f;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<PyroclastBar>(6)
                .AddIngredient<SolariteBar>(2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
