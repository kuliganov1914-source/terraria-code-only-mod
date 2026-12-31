using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class FrostCore : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.IceMirror}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Core");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Grants frost resistance and speed");

    public override void SetDefaults()
    {
        Item.width = 30;
        Item.height = 30;
        Item.accessory = true;
        Item.defense = 5;
        Item.value = Item.buyPrice(gold: 6);
        Item.rare = ItemRarityID.Orange;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.endurance += 0.05f;
        player.moveSpeed += 0.08f;
        player.buffImmune[BuffID.Frostburn] = true;
        player.buffImmune[BuffID.Chilled] = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.IceBlock, 15)
            .AddIngredient(ItemID.SoulofSight, 3)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
