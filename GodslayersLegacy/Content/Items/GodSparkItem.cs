using GodslayersLegacy.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public abstract class GodSparkItem : ModItem
    {
        protected abstract int Kind { get; }

        public override string Texture => $"GodslayersLegacy/Content/Items/Spark{Kind}";

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.accessory = true;
            Item.value = Terraria.Item.buyPrice(gold: 30);
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetModPlayer<GodSparkPlayer>().Spark = Kind + 1;
        }
    }

    public class AurelionSpark : GodSparkItem {
        protected override int Kind => 0;

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AurelionEssence>().AddIngredient<SolariteBar>(10).AddTile(TileID.Anvils).Register();
        }
    }

    public class SylvanaSpark : GodSparkItem {
        protected override int Kind => 1;

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SylvanaEssence>().AddIngredient<AquamariniteBar>(10).AddTile(TileID.Anvils).Register();
        }
    }

    public class ThalassaSpark : GodSparkItem {
        protected override int Kind => 2;

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<ThalassaEssence>().AddIngredient<AquamariniteBar>(12).AddTile(TileID.Anvils).Register();
        }
    }

    public class GephestSpark : GodSparkItem {
        protected override int Kind => 3;

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<GephestEssence>().AddIngredient<PyroclastBar>(12).AddTile(TileID.Anvils).Register();
        }
    }

    public class EolSpark : GodSparkItem {
        protected override int Kind => 4;

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<EolEssence>().AddIngredient<SolariteBar>(15).AddIngredient<PyroclastBar>(10).AddTile(TileID.Anvils).Register();
        }
    }
}
