using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class CinderPlate : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Plate");

    protected override int VanillaItemId => ItemID.ObsidianShirt;
    protected override int ArmorDefense => 10;
    protected override int ArmorValue => 5;
    protected override int RecipeIngredientId => ItemID.Obsidian;
    protected override int RecipeIngredientAmount => 20;
    protected override int RecipeTileId => TileID.Anvils;
}
