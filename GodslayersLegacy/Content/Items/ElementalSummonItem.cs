using GodslayersLegacy.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Items
{
    public abstract class ElementalSummonItem : ModItem
    {
        protected abstract int Kind { get; }

        public override string Texture => $"GodslayersLegacy/Content/Items/Summon{Kind}";

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.value = Terraria.Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Green;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient<SolariteBar>(10)
                .AddIngredient<AquamariniteBar>(5)
                .AddIngredient<PyroclastBar>(5)
                .AddTile(TileID.Anvils)
                .Register();
        }

        public override bool? UseItem(Player player) {
            if (Main.netMode == NetmodeID.MultiplayerClient) {
                return true;
            }

            int bossType = Kind switch {
                0 => ModContent.NPCType<Aurelion>(),
                1 => ModContent.NPCType<Sylvana>(),
                2 => ModContent.NPCType<Thalassa>(),
                3 => ModContent.NPCType<Gephest>(),
                _ => ModContent.NPCType<Eol>()
            };
            NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y, bossType);
            return true;
        }
    }
}
