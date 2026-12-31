using GodslayersLegacy.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Head)]
    public class SolariteHelmet : ModItem
    {
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 8;
            Item.value = Terraria.Item.buyPrice(gold: 12);
            Item.rare = ItemRarityID.Orange;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) {
            return body.type == ModContent.ItemType<SolariteBreastplate>() && legs.type == ModContent.ItemType<SolariteLeggings>();
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = Language.GetTextValue("Mods.GodslayersLegacy.Items.SolariteHelmet.SetBonus");
            player.AddBuff(ModContent.BuffType<SolariteSetBonus>(), 2);
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SolariteBar>(8).AddIngredient<AurelionEssence>().AddTile(TileID.WorkBenches).Register();
        }
    }

    [AutoloadEquip(EquipType.Body)]
    public class SolariteBreastplate : ModItem
    {
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 12;
            Item.value = Terraria.Item.buyPrice(gold: 16);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateEquip(Player player) {
            player.statManaMax2 += 20;
            player.maxMinions += 1;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SolariteBar>(12).AddIngredient<AquamariniteBar>(6).AddIngredient<AurelionEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    [AutoloadEquip(EquipType.Legs)]
    public class SolariteLeggings : ModItem
    {
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 10;
            Item.value = Terraria.Item.buyPrice(gold: 14);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateEquip(Player player) {
            player.moveSpeed += 0.05f;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SolariteBar>(10).AddIngredient<PyroclastBar>(4).AddIngredient<AurelionEssence>().AddTile(TileID.Anvils).Register();
        }
    }
}
