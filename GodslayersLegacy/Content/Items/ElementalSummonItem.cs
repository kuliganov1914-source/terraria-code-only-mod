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

        private int BossType => Kind switch {
            0 => ModContent.NPCType<Aurelion>(),
            1 => ModContent.NPCType<Sylvana>(),
            2 => ModContent.NPCType<Thalassa>(),
            3 => ModContent.NPCType<Gephest>(),
            _ => ModContent.NPCType<Eol>()
        };

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults() {
            Item.width = 64;
            Item.height = 64;
            Item.maxStack = 20;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.value = Terraria.Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Green;
        }

        public override bool CanUseItem(Player player) {
            return !NPC.AnyNPCs(BossType);
        }

        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) {
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    NPC.SpawnOnPlayer(player.whoAmI, BossType);
                }
                else {
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
                }
            }
            return true;
        }

        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<SolariteBar>(10 + Kind * 2);
            recipe.AddIngredient<AquamariniteBar>(5 + Kind);
            if (Kind >= 2) {
                recipe.AddIngredient<PyroclastBar>(5);
            }
            if (Kind > 0) {
                recipe.AddIngredient(RequiredEssenceType());
            }
            recipe.AddTile(Kind < 2 ? TileID.WorkBenches : TileID.Anvils);
            recipe.Register();
        }

        private int RequiredEssenceType() => Kind switch {
            1 => ModContent.ItemType<AurelionEssence>(),
            2 => ModContent.ItemType<SylvanaEssence>(),
            3 => ModContent.ItemType<ThalassaEssence>(),
            _ => ModContent.ItemType<GephestEssence>()
        };
    }
}
