using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class CinderLeggings : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Leggings");

    protected override int VanillaItemId => ItemID.ObsidianPants;
    protected override int ArmorDefense => 8;
    protected override int ArmorValue => 4;
    protected override int RecipeIngredientId => ItemID.Obsidian;
    protected override int RecipeIngredientAmount => 15;
    protected override int RecipeTileId => TileID.Anvils;
}
