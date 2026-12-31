using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class FrostHelmet : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Helmet");

    protected override int VanillaItemId => ItemID.CrimsonHelmet;
    protected override int ArmorDefense => 12;
    protected override int ArmorValue => 8;
    protected override int RecipeIngredientId => ItemID.CrimtaneBar;
    protected override int RecipeIngredientAmount => 15;
    protected override int RecipeTileId => TileID.Anvils;

    public override bool IsArmorSet(Item head, Item body, Item legs)
    {
        return head.type == Type && body.type == ModContent.ItemType<FrostPlate>() && legs.type == ModContent.ItemType<FrostLeggings>();
    }

    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = "Increases magic and ranged damage by 10%";
        player.GetDamage(DamageClass.Magic) += 0.10f;
        player.GetDamage(DamageClass.Ranged) += 0.10f;
    }
}
