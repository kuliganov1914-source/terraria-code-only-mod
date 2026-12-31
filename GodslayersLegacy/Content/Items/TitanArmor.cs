using GodslayersLegacy.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Head)]
    public class TitanHelmet : ModItem
    {
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 12;
            Item.value = Terraria.Item.buyPrice(gold: 25);
            Item.rare = ItemRarityID.Pink;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) {
            return body.type == ModContent.ItemType<TitanBreastplate>() && legs.type == ModContent.ItemType<TitanLeggings>();
        }

        public override void UpdateArmorSet(Player player) {
            player.setBonus = Language.GetTextValue("Mods.GodslayersLegacy.Items.TitanHelmet.SetBonus");
            player.AddBuff(ModContent.BuffType<TitanSetBonus>(), 2);
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<PyroclastBar>(10).AddIngredient<GephestEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    [AutoloadEquip(EquipType.Body)]
    public class TitanBreastplate : ModItem
    {
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 16;
            Item.value = Terraria.Item.buyPrice(gold: 30);
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateEquip(Player player) {
            player.endurance += 0.04f;
            player.lifeRegen += 3;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<PyroclastBar>(14).AddIngredient<SolariteBar>(6).AddIngredient<GephestEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    [AutoloadEquip(EquipType.Legs)]
    public class TitanLeggings : ModItem
    {
        public override void SetDefaults() {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 14;
            Item.value = Terraria.Item.buyPrice(gold: 28);
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateEquip(Player player) {
            player.moveSpeed += 0.08f;
            player.statDefense += 2;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<PyroclastBar>(12).AddIngredient<AquamariniteBar>(6).AddIngredient<GephestEssence>().AddTile(TileID.Anvils).Register();
        }
    }
}
