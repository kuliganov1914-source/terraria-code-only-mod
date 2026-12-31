using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class AbyssPlate : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Plate");

    protected override int VanillaItemId => ItemID.ShadowScalemail;
    protected override int ArmorDefense => 20;
    protected override int ArmorValue => 18;
    protected override int RecipeIngredientId => ItemID.HellstoneBar;
    protected override int RecipeIngredientAmount => 20;
    protected override int RecipeTileId => TileID.Hellforge;
}
