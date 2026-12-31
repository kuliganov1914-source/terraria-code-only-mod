using GodslayersLegacy.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public abstract class ElementalAccessory : ModItem
    {
        protected abstract int Kind { get; }
        protected abstract int BuffType { get; }

        public override string Texture => $"GodslayersLegacy/Content/Items/Accessory{Kind}";

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.accessory = true;
            Item.value = Terraria.Item.buyPrice(gold: 15);
            Item.rare = ItemRarityID.Orange;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.AddBuff(BuffType, 2);
        }
    }

    public class SolariteCharm : ElementalAccessory {
        protected override int Kind => 0;
        protected override int BuffType => ModContent.BuffType<SolariteFury>();

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SolariteBar>(8).AddIngredient<AurelionEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    public class TidalCharm : ElementalAccessory {
        protected override int Kind => 1;
        protected override int BuffType => ModContent.BuffType<AquamariniteFlow>();

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(8).AddIngredient<SylvanaEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    public class ForgeCharm : ElementalAccessory {
        protected override int Kind => 2;
        protected override int BuffType => ModContent.BuffType<PyroclastHeat>();

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<PyroclastBar>(8).AddIngredient<GephestEssence>().AddTile(TileID.Anvils).Register();
        }
    }
}
