using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class AbyssCore : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.AnkhShield}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Core");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Grants resistance and speed");

    public override void SetDefaults()
    {
        Item.width = 30;
        Item.height = 30;
        Item.accessory = true;
        Item.defense = 15;
        Item.value = Item.buyPrice(gold: 18);
        Item.rare = ItemRarityID.Purple;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.endurance += 0.08f;
        player.moveSpeed += 0.12f;
        player.buffImmune[BuffID.Poisoned] = true;
        player.buffImmune[BuffID.CursedInferno] = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.HallowedBar, 10)
            .AddIngredient(ItemID.SoulofFlight, 15)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
