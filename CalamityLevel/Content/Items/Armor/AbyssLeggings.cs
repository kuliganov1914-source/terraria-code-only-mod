using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class AbyssLeggings : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Leggings");

    protected override int VanillaItemId => ItemID.ShadowGreaves;
    protected override int ArmorDefense => 18;
    protected override int ArmorValue => 15;
    protected override int RecipeIngredientId => ItemID.HellstoneBar;
    protected override int RecipeIngredientAmount => 15;
    protected override int RecipeTileId => TileID.Hellforge;
}
