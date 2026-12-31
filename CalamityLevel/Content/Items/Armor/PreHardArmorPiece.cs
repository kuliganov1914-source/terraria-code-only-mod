using Terraria;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public abstract class PreHardArmorPiece : ModItem
{
    protected abstract int VanillaItemId { get; }
    protected abstract int ArmorDefense { get; }
    protected abstract int ArmorValue { get; }
    protected abstract int RecipeIngredientId { get; }
    protected abstract int RecipeIngredientAmount { get; }
    protected abstract int RecipeTileId { get; }

    public override string Texture => $"Terraria/Images/Item_{VanillaItemId}";

    public override void SetDefaults()
    {
        Item.CloneDefaults(VanillaItemId);
        Item.defense = ArmorDefense;
        Item.value = Item.buyPrice(gold: ArmorValue);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(RecipeIngredientId, RecipeIngredientAmount)
            .AddTile(RecipeTileId)
            .Register();
    }
}
