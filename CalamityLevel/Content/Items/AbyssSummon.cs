using CalamityLevel.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class AbyssSummon : PreHardSummonItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.TruffleWorm}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Summon");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Summons the Abyss Warden");

    protected override int BossNpcType => ModContent.NPCType<AbyssWarden>();
    protected override int RecipeIngredientId => ItemID.HellstoneBar;
    protected override int RecipeIngredientAmount => 10;
    protected override int RecipeTileId => TileID.Hellforge;

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.value = Item.buyPrice(gold: 15);
        Item.rare = ItemRarityID.Pink;
    }
}
