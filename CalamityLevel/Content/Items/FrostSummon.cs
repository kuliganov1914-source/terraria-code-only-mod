using CalamityLevel.Content.NPCs;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class FrostSummon : PreHardSummonItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.IceMirror}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Summon");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Summons the Frost Revenant");

    protected override int BossNpcType => ModContent.NPCType<FrostRevenant>();
    protected override int RecipeIngredientId => ItemID.IceBlock;
    protected override int RecipeIngredientAmount => 20;
    protected override int RecipeTileId => TileID.Anvils;
}
