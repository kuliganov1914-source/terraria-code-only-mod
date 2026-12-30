using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CodeOnlyMod.Content.Items
{
    public class CodeCharm : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.AnkhShield;

        public override void SetDefaults() {
            Item.CloneDefaults(ItemID.AnkhShield);
            Item.defense = 15;
            Item.value = Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Purple;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.endurance += 0.1f;
            player.moveSpeed += 0.2f;
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.1f;
        }
    }
}
