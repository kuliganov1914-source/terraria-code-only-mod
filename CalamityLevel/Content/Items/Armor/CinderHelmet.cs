using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Items.Armor;

public class CinderHelmet : PreHardArmorPiece
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Helmet");

    protected override int VanillaItemId => ItemID.ObsidianHelm;
    protected override int ArmorDefense => 8;
    protected override int ArmorValue => 4;
    protected override int RecipeIngredientId => ItemID.Obsidian;
    protected override int RecipeIngredientAmount => 15;
    protected override int RecipeTileId => TileID.WorkBenches;

    public override bool IsArmorSet(Item head, Item body, Item legs)
    {
        return head.type == Type && body.type == ModContent.ItemType<CinderPlate>() && legs.type == ModContent.ItemType<CinderLeggings>();
    }

    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = "Increases damage by 10%";
        player.GetDamage(DamageClass.Generic) += 0.10f;
    }
}
