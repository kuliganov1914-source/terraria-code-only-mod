using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class AetherLeggings : ModItem
    {
        public override void SetDefaults() {
            Item.width = 24;
            Item.height = 24;
            Item.defense = 14;
            Item.value = Terraria.Item.sellPrice(gold: 9);
            Item.rare = ItemRarityID.Purple;
        }

        public override void UpdateEquip(Player player) {
            player.moveSpeed += 0.15f;
        }
    }
}
