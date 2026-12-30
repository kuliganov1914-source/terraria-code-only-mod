using Terraria.ID;
using Terraria.ModLoader;

namespace CodeOnlyMod.Content.Items
{
    public class CodeStaff : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.MagicMissile;

        public override void SetDefaults() {
            Item.CloneDefaults(ItemID.MagicMissile);
            Item.damage = 160;
            Item.mana = 20;
            Item.knockBack = 4f;
            Item.value = Terraria.Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Purple;
        }
    }
}
