using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class AbyssBlade : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.LastPrism}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Blade");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "A blade that cuts through the abyss");

    public override void SetDefaults()
    {
        Item.damage = 75;
        Item.DamageType = DamageClass.Melee;
        Item.crit = 12;
        Item.width = 40;
        Item.height = 40;
        Item.useTime = 16;
        Item.useAnimation = 16;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 7f;
        Item.value = Item.buyPrice(gold: 20);
        Item.rare = ItemRarityID.Pink;
        Item.UseSound = SoundID.Item1;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.HellstoneBar, 15)
            .AddIngredient(ItemID.SoulofFright, 10)
            .AddIngredient(ItemID.SoulofMight, 10)
            .AddTile(TileID.Hellforge)
            .Register();
    }
}
