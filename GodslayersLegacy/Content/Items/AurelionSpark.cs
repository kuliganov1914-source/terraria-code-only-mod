using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class AurelionSpark : ModItem
    {
        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.defense = 4;
            Item.value = Terraria.Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Purple;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetDamage(DamageClass.Generic) += 0.1f;
            player.endurance += 0.05f;
        }
    }
}
