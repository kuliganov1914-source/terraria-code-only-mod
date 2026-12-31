using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items;

public class FrostStaff : ModItem
{
    public override string Texture => $"Terraria/Images/Item_{ItemID.IceRod}";

    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Staff");

    public override LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "Calls down freezing ice blocks");

    public override void SetDefaults()
    {
        Item.damage = 38;
        Item.DamageType = DamageClass.Magic;
        Item.mana = 8;
        Item.width = 40;
        Item.height = 40;
        Item.useTime = 25;
        Item.useAnimation = 25;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.noMelee = true;
        Item.shoot = ProjectileID.IceBlock;
        Item.shootSpeed = 10f;
        Item.knockBack = 4f;
        Item.value = Item.buyPrice(gold: 8);
        Item.rare = ItemRarityID.Orange;
        Item.UseSound = SoundID.Item1;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.IceBlock, 20)
            .AddIngredient(ItemID.SoulofSight, 5)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
