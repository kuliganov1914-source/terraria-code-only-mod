using CalamityLevel.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class AbyssSummon : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.TruffleWorm}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Summon");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Summons the Abyss Warden");

    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 20;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.consumable = true;
        Item.shoot = ModContent.ProjectileType<AbyssSummonProjectile>();
        Item.shootSpeed = 8f;
        Item.mana = 20;
        Item.value = Item.buyPrice(gold: 10);
        Item.rare = ItemRarityID.Purple;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.TruffleWorm, 5)
            .AddIngredient(ItemID.SoulofFlight, 10)
            .AddIngredient(ItemID.SoulofNight, 10)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
