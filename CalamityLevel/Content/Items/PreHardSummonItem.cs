using CalamityLevel.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public abstract class PreHardSummonItem : ModItem
{
    protected abstract int BossNpcType { get; }
    protected abstract int RecipeIngredientId { get; }
    protected abstract int RecipeIngredientAmount { get; }
    protected abstract int RecipeTileId { get; }

    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 20;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.consumable = true;
        Item.shoot = ModContent.ProjectileType<PreHardSummonProjectile>();
        Item.shootSpeed = 8f;
        Item.mana = 20;
        Item.value = Item.buyPrice(gold: 10);
        Item.rare = ItemRarityID.Orange;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, BossNpcType, 0f);
        return false;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(RecipeIngredientId, RecipeIngredientAmount)
            .AddTile(RecipeTileId)
            .Register();
    }
}
