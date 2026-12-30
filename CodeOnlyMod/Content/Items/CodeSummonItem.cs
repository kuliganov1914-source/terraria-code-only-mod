using CodeOnlyMod.Content.NPCs;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CodeOnlyMod.Content.Items
{
    public class CodeSummonItem : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.SuspiciousLookingTentacle;

        public override void SetStaticDefaults() {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults() {
            Item.CloneDefaults(ItemID.SuspiciousLookingTentacle);
            Item.maxStack = 20;
            Item.value = Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Purple;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient(ItemID.SuspiciousLookingTentacle)
                .AddIngredient(ItemID.SoulofNight)
                .AddTile(TileID.DemonAltar)
                .Register();
        }

        public override bool CanUseItem(Player player) {
            return !NPC.AnyNPCs(ModContent.NPCType<CodeOnlyBoss>());
        }

        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<CodeOnlyBoss>();

                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                }
                else {
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                }
            }

            return true;
        }
    }
}
