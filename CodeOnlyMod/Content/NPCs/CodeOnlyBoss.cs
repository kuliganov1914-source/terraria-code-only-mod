using CodeOnlyMod.Content.Items;
using CodeOnlyMod.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CodeOnlyMod.Content.NPCs
{
    public class CodeOnlyBoss : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.DukeFishron;

        public override void SetStaticDefaults() {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults() {
            NPC.width = 160;
            NPC.height = 120;
            NPC.damage = 160;
            NPC.defense = 35;
            NPC.lifeMax = 18000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.sellPrice(gold: 20);
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            AnimationType = NPCID.DukeFishron;
            Music = MusicID.Boss2;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CodeSword>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CodeStaff>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CodeCharm>()));
        }

        public override void AI() {
            if (NPC.target < 0 || NPC.target >= Main.maxPlayers || !Main.player[NPC.target].active || Main.player[NPC.target].dead) {
                NPC.TargetClosest();
            }

            if (NPC.target < 0 || NPC.target >= Main.maxPlayers) {
                return;
            }

            Player target = Main.player[NPC.target];
            if (!target.active || target.dead) {
                return;
            }

            bool secondPhase = NPC.life < NPC.lifeMax / 2;
            NPC.ai[0] += 1f;
            float time = NPC.ai[0];

            Vector2 orbit = target.Center + new Vector2(
                (float)Math.Sin(time * 0.015f) * 220f,
                -140f + (float)Math.Cos(time * 0.02f) * 80f);
            NPC.velocity = (orbit - NPC.Center) * 0.03f;

            float maxSpeed = secondPhase ? 12f : 8f;
            if (NPC.velocity.Length() > maxSpeed) {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * maxSpeed;
            }

            NPC.rotation = NPC.velocity.X * 0.002f;

            if (Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            float radialInterval = secondPhase ? 90f : 150f;
            if (time % radialInterval == 0f) {
                int count = secondPhase ? 18 : 12;
                float speed = secondPhase ? 10f : 8f;
                Vector2 baseDirection = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);

                for (int i = 0; i < count; i++) {
                    Vector2 velocity = baseDirection.RotatedBy(MathHelper.TwoPi * i / count) * speed;
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center,
                        velocity,
                        ModContent.ProjectileType<NullBolt>(),
                        NPC.damage / 2,
                        0f,
                        Main.myPlayer);
                }
            }

            if (time % 60f == 0f) {
                Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                float speed = secondPhase ? 16f : 12f;
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    direction * speed,
                    ModContent.ProjectileType<NullBolt>(),
                    NPC.damage / 3,
                    0f,
                    Main.myPlayer);
            }
        }
    }
}
