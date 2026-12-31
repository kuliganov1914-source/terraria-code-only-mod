using GodslayersLegacy.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public abstract class ElementalAltarItem : ModItem
    {
        protected abstract int Kind { get; }
        protected abstract int TileType { get; }

        public override string Texture => $"GodslayersLegacy/Content/Items/Altar{Kind}";

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.value = Terraria.Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.Green;
            Item.DefaultToPlaceableTile(TileType);
        }

        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<SolariteBar>(20);
            if (Kind > 0) {
                recipe.AddIngredient(RequiredEssenceType());
            }
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

        private int RequiredEssenceType() => Kind switch {
            1 => ModContent.ItemType<AurelionEssence>(),
            2 => ModContent.ItemType<SylvanaEssence>(),
            3 => ModContent.ItemType<ThalassaEssence>(),
            _ => ModContent.ItemType<GephestEssence>()
        };
    }

    public class AurelionAltarItem : ElementalAltarItem {
        protected override int Kind => 0;
        protected override int TileType => ModContent.TileType<AurelionAltar>();
    }

    public class SylvanaAltarItem : ElementalAltarItem {
        protected override int Kind => 1;
        protected override int TileType => ModContent.TileType<SylvanaAltar>();
    }

    public class ThalassaAltarItem : ElementalAltarItem {
        protected override int Kind => 2;
        protected override int TileType => ModContent.TileType<ThalassaAltar>();
    }

    public class GephestAltarItem : ElementalAltarItem {
        protected override int Kind => 3;
        protected override int TileType => ModContent.TileType<GephestAltar>();
    }

    public class EolAltarItem : ElementalAltarItem {
        protected override int Kind => 4;
        protected override int TileType => ModContent.TileType<EolAltar>();
    }
}
