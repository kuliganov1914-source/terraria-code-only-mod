using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class FrostPlate : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Plate");

    protected override int VanillaItemId => ItemID.CrimsonScalemail;
    protected override int ArmorDefense => 14;
    protected override int ArmorValue => 10;
    protected override int RecipeIngredientId => ItemID.CrimtaneBar;
    protected override int RecipeIngredientAmount => 20;
    protected override int RecipeTileId => TileID.Anvils;
}
