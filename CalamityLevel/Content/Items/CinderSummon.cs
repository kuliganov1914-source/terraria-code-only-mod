using CalamityLevel.Content.NPCs;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class CinderSummon : PreHardSummonItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.Bomb}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Summon");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Summons the Cinder Imp");

    protected override int BossNpcType => ModContent.NPCType<CinderImp>();
    protected override int RecipeIngredientId => ItemID.DemoniteBar;
    protected override int RecipeIngredientAmount => 10;
    protected override int RecipeTileId => TileID.Anvils;
}
