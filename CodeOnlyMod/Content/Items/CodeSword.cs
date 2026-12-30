using Terraria.ID;
using Terraria.ModLoader;

namespace CodeOnlyMod.Content.Items
{
    public class CodeSword : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Excalibur;

        public override void SetDefaults() {
            Item.CloneDefaults(ItemID.Excalibur);
            Item.damage = 220;
            Item.crit = 12;
            Item.knockBack = 8f;
            Item.value = Terraria.Item.sellPrice(gold: 15);
            Item.rare = ItemRarityID.Purple;
        }
    }
}
