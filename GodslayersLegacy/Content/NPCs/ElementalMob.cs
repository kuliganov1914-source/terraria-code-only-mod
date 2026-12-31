using GodslayersLegacy.Content.Items;
using GodslayersLegacy.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.NPCs
{
    public abstract class ElementalMob : ModNPC
    {
        protected abstract int Kind { get; }

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults() {
            NPC.width = 48;
            NPC.height = 48;
            NPC.damage = 25 + Kind * 5;
            NPC.defense = 2 + Kind;
            NPC.lifeMax = 70 + Kind * 25;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Terraria.Item.sellPrice(silver: 20);
            NPC.knockBackResist = 0.5f;
            NPC.noGravity = Kind == 0;
            NPC.noTileCollide = Kind == 0;
            AIType = Kind == 0 ? NPCID.Harpy : NPCID.GoblinPeon;
        }

        public override void FindFrame(int frameHeight) {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 10) {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight) {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override void PostAI() {
            NPC.localAI[0] += 1f;
            if (NPC.localAI[0] < 120f || Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            NPC.localAI[0] = 0f;
            if (NPC.target < 0 || NPC.target >= Main.maxPlayers) {
                return;
            }
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead) {
                return;
            }
            Vector2 velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 6f;
            int projectile = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                ModContent.ProjectileType<ElementalBolt>(), NPC.damage / 2, 0f, Main.myPlayer);
            Main.projectile[projectile].ai[0] = Kind;
            Main.projectile[projectile].hostile = true;
            Main.projectile[projectile].friendly = false;
            Main.projectile[projectile].DamageType = DamageClass.Default;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) {
            if (Main.hardMode) {
                return 0f;
            }
            if (Kind == 0) {
                return spawnInfo.Sky ? 0.08f : 0f;
            }
            if (Kind == 1) {
                return spawnInfo.Water ? 0.08f : 0f;
            }
            return spawnInfo.Player.ZoneRockLayerHeight || spawnInfo.Player.ZoneUnderworldHeight ? 0.08f : 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            if (Kind == 0) {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SolariteOreItem>()));
            }
            else if (Kind == 1) {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AquamariniteOreItem>()));
            }
            else {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PyroclastOreItem>()));
            }
        }
    }
}
