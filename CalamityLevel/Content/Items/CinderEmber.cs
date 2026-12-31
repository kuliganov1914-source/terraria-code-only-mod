using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class CinderEmber : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.ObsidianShield}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Ember");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Grants fire resistance");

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
        player.buffImmune[BuffID.OnFire] = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Obsidian, 10)
            .AddIngredient(ItemID.SoulofMight, 3)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
