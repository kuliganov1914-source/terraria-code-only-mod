using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class AetherHelmet : ModItem
    {
        public override void SetDefaults() {
            Item.width = 24;
            Item.height = 24;
            Item.defense = 12;
            Item.value = Terraria.Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Purple;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) {
            return body.type == ModContent.ItemType<AetherBreastplate>() && legs.type == ModContent.ItemType<AetherLeggings>();
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = this.GetLocalization("SetBonus").Value;
            player.GetDamage(DamageClass.Generic) += 0.15f;
            player.maxMinions += 1;
        }
    }
}
