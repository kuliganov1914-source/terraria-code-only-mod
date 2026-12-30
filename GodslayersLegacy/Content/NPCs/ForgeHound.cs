using GodslayersLegacy.Content.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.NPCs
{
    public class ForgeHound : ModNPC
    {
        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults() {
            NPC.width = 56;
            NPC.height = 48;
            NPC.damage = 38;
            NPC.defense = 7;
            NPC.lifeMax = 120;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Terraria.Item.sellPrice(gold: 1);
            NPC.knockBackResist = 0.35f;
            AIType = NPCID.GoblinPeon;
            AnimationType = 0;
        }

        public override void FindFrame(int frameHeight) {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 9) {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight) {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) {
            bool deep = spawnInfo.Player.ZoneRockLayerHeight || spawnInfo.Player.ZoneUnderworldHeight;
            return deep && !Main.hardMode ? 0.06f : 0f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
            target.AddBuff(BuffID.OnFire, 180);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PyroclastOreItem>()));
        }
    }
}
