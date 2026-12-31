using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class CinderBlade : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.DemonScythe}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Blade");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "A blade forged in hellfire");

    public override void SetDefaults()
    {
        Item.damage = 45;
        Item.DamageType = DamageClass.Melee;
        Item.crit = 8;
        Item.width = 40;
        Item.height = 40;
        Item.useTime = 20;
        Item.useAnimation = 20;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 5f;
        Item.value = Item.buyPrice(gold: 8);
        Item.rare = ItemRarityID.Orange;
        Item.UseSound = SoundID.Item1;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.DemoniteBar, 12)
            .AddIngredient(ItemID.SoulofMight, 5)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
