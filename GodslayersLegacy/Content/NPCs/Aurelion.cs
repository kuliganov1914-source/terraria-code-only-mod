using GodslayersLegacy.Content.Items;
using GodslayersLegacy.Content.Projectiles;
using GodslayersLegacy.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.NPCs
{
    public class Aurelion : ModNPC
    {
        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults() {
            NPC.width = 112;
            NPC.height = 140;
            NPC.damage = 90;
            NPC.defense = 20;
            NPC.lifeMax = 6000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Terraria.Item.sellPrice(gold: 10);
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            Music = MusicID.Boss1;
        }

        public override void FindFrame(int frameHeight) {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 8) {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight) {
                    NPC.frame.Y = 0;
                }
            }
        }

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            float time = NPC.ai[0] * 0.025f;
            Vector2 center = NPC.Center - screenPos + Main.screenPosition;
            for (int ring = 0; ring < 2; ring++) {
                float radius = 72f + ring * 13f;
                float direction = ring == 0 ? 1f : -1f;
                for (int i = 0; i < 16; i += 2) {
                    float a0 = time * direction + MathHelper.TwoPi * i / 16f;
                    float a1 = a0 + 0.09f;
                    Vector2 p0 = center + new Vector2((float)Math.Cos(a0) * radius, (float)Math.Sin(a0) * radius * 0.72f);
                    Vector2 p1 = center + new Vector2((float)Math.Cos(a1) * radius, (float)Math.Sin(a1) * radius * 0.72f);
                    Color color = ring == 0 ? new Color(255, 214, 105, 80) : new Color(80, 230, 220, 70);
                    SolarRender.GlowLine(spriteBatch, p0, p1, ring == 0 ? 1f : 0.75f, color);
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AurelionSpark>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SolariteBar>()));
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
                (float)Math.Sin(time * 0.02f) * 160f,
                -100f + (float)Math.Cos(time * 0.025f) * 60f);
            NPC.velocity = (orbit - NPC.Center) * 0.04f;
            if (NPC.velocity.Length() > 10f) {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 10f;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            float fanInterval = secondPhase ? 60f : 90f;
            if (time % fanInterval == 0f) {
                Vector2 baseDirection = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                for (int i = -2; i <= 2; i++) {
                    Vector2 velocity = baseDirection.RotatedBy(i * 0.15f) * (secondPhase ? 12f : 9f);
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center,
                        velocity,
                        ModContent.ProjectileType<SolarSpear>(),
                        NPC.damage / 3,
                        0f,
                        Main.myPlayer);
                }
            }

            if (time % 240f == 0f) {
                for (int i = 0; i < 8; i++) {
                    Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 8) * 7f;
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center,
                        velocity,
                        ModContent.ProjectileType<SolarSpear>(),
                        NPC.damage / 4,
                        0f,
                        Main.myPlayer);
                }
            }

            if (time % 180f == 0f) {
                Vector2 position = target.Center + new Vector2(Main.rand.Next(-200, 201), -400f);
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    position,
                    Vector2.UnitY * 10f,
                    ModContent.ProjectileType<SolarSpear>(),
                    NPC.damage / 3,
                    0f,
                    Main.myPlayer);
            }
        }
    }
}
