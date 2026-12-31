using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class AbyssHelmet : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Helmet");

    protected override int VanillaItemId => ItemID.ShadowHelmet;
    protected override int ArmorDefense => 18;
    protected override int ArmorValue => 15;
    protected override int RecipeIngredientId => ItemID.HellstoneBar;
    protected override int RecipeIngredientAmount => 15;
    protected override int RecipeTileId => TileID.Hellforge;

    public override bool IsArmorSet(Item head, Item body, Item legs)
    {
        return head.type == Type && body.type == ModContent.ItemType<AbyssPlate>() && legs.type == ModContent.ItemType<AbyssLeggings>();
    }

    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = "Increases damage by 15%";
        player.GetDamage(DamageClass.Generic) += 0.15f;
    }
}
