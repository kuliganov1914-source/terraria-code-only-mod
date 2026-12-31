using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class FrostLeggings : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Leggings");

    protected override int VanillaItemId => ItemID.CrimsonGreaves;
    protected override int ArmorDefense => 12;
    protected override int ArmorValue => 8;
    protected override int RecipeIngredientId => ItemID.CrimtaneBar;
    protected override int RecipeIngredientAmount => 15;
    protected override int RecipeTileId => TileID.Anvils;
}
