using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public abstract class ElementalEssence : ModItem
    {
        protected abstract int Kind { get; }

        public override string Texture => $"GodslayersLegacy/Content/Items/Summon{Kind}";

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.value = Terraria.Item.buyPrice(gold: 20);
            Item.rare = ItemRarityID.Orange;
        }
    }

    public class AurelionEssence : ElementalEssence {
        protected override int Kind => 0;
    }

    public class SylvanaEssence : ElementalEssence {
        protected override int Kind => 1;
    }

    public class ThalassaEssence : ElementalEssence {
        protected override int Kind => 2;
    }

    public class GephestEssence : ElementalEssence {
        protected override int Kind => 3;
    }

    public class EolEssence : ElementalEssence {
        protected override int Kind => 4;
    }
}
