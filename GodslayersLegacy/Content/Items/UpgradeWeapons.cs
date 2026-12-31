using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public class SolarEdge : AquaBlade
    {
        public override string Texture => "GodslayersLegacy/Content/Items/AquaBlade";

        public override void SetDefaults() {
            base.SetDefaults();
            Item.damage = 55;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.value = Terraria.Item.buyPrice(gold: 25);
            Item.rare = ItemRarityID.Pink;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<SolariteBar>(15).AddIngredient<AurelionEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    public class VerdantRod : PyroWand
    {
        public override string Texture => "GodslayersLegacy/Content/Items/PyroWand";

        public override void SetDefaults() {
            base.SetDefaults();
            Item.damage = 42;
            Item.mana = 12;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.value = Terraria.Item.buyPrice(gold: 25);
            Item.rare = ItemRarityID.Pink;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(12).AddIngredient<SylvanaEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    public class TidalLongbow : SolariteBow
    {
        public override string Texture => "GodslayersLegacy/Content/Items/SolariteBow";

        public override void SetDefaults() {
            base.SetDefaults();
            Item.damage = 45;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.value = Terraria.Item.buyPrice(gold: 25);
            Item.rare = ItemRarityID.Pink;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<AquamariniteBar>(15).AddIngredient<ThalassaEssence>().AddTile(TileID.Anvils).Register();
        }
    }

    public class StormScepter : CycloneStaff
    {
        public override string Texture => "GodslayersLegacy/Content/Items/CycloneStaff";

        public override void SetDefaults() {
            base.SetDefaults();
            Item.damage = 38;
            Item.mana = 12;
            Item.value = Terraria.Item.buyPrice(gold: 30);
            Item.rare = ItemRarityID.Pink;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient<PyroclastBar>(15).AddIngredient<GephestEssence>().AddTile(TileID.Anvils).Register();
        }
    }
}
