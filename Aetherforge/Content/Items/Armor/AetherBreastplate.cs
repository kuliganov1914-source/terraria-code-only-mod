using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class AetherBreastplate : ModItem
    {
        public override void SetDefaults() {
            Item.width = 24;
            Item.height = 24;
            Item.defense = 16;
            Item.value = Terraria.Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Purple;
        }

        public override void UpdateEquip(Player player) {
            player.endurance += 0.05f;
        }
    }
}
