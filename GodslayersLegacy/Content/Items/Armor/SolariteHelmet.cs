using GodslayersLegacy.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class SolariteHelmet : ModItem
    {
        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.defense = 5;
            Item.value = Terraria.Item.buyPrice(gold: 6);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateEquip(Player player) {
            player.GetCritChance(DamageClass.Generic) += 3f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) {
            return body.type == ModContent.ItemType<SolariteBreastplate>() && legs.type == ModContent.ItemType<SolariteLeggings>();
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = this.GetLocalization("SetBonus").Value;
            player.AddBuff(ModContent.BuffType<SolariteSetBonus>(), 2);
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(8)
                .AddIngredient<AquamariniteBar>(2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
