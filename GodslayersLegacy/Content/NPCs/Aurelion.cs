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
        public override string Texture => "Terraria/Images/NPC_1";

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults() {
            NPC.width = 96;
            NPC.height = 112;
            NPC.damage = 70;
            NPC.defense = 12;
            NPC.lifeMax = 3200;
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
            if (NPC.frameCounter >= 10) {
                NPC.frameCounter = 0;
                NPC.ai[1] = (NPC.ai[1] + 1) % Main.npcFrameCount[Type];
                NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            Texture2D texture = PixelArtRuntime.Aurelion;
            if (texture == null) {
                return true;
            }

            DrawAura(spriteBatch, screenPos);
            int frameCount = Main.npcFrameCount[Type];
            int frame = (int)NPC.ai[1] % frameCount;
            if (frame < 0) {
                frame = 0;
            }

            Rectangle source = new Rectangle(0, frame * PixelArtRuntime.AurelionFrameSize, PixelArtRuntime.AurelionFrameSize, PixelArtRuntime.AurelionFrameSize);
            Vector2 origin = new Vector2(PixelArtRuntime.AurelionFrameSize, PixelArtRuntime.AurelionFrameSize) * 0.5f;
            SpriteEffects effects = NPC.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(texture, NPC.Center - screenPos, source, new Color(255, 225, 150, 35), 0f, origin, 1.08f, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, NPC.Center - screenPos, source, Color.White, 0f, origin, 1f, effects, 0f);
            return false;
        }

        private void DrawAura(SpriteBatch spriteBatch, Vector2 screenPos) {
            Texture2D particle = PixelArtRuntime.Particle;
            if (particle == null) {
                return;
            }

            float time = (float)Main.GameUpdateCount * 0.06f;
            for (int i = 0; i < 16; i++) {
                float angle = time + i * MathHelper.TwoPi / 16;
                float radius = 58f + (float)Math.Sin(time * 2f + i) * 8f;
                Vector2 position = NPC.Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius - screenPos;
                Color color = i % 2 == 0 ? new Color(255, 220, 130, 110) : new Color(100, 220, 255, 90);
                spriteBatch.Draw(
                    particle,
                    position,
                    null,
                    color,
                    angle,
                    new Vector2(4f, 4f),
                    0.55f + i % 3 * 0.12f,
                    SpriteEffects.None,
                    0f);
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
            float time = NPC.ai[0]++;
            float meteorInterval = secondPhase ? 240f : 300f;

            Vector2 orbit = target.Center + new Vector2(
                (float)Math.Sin(time * 0.02f) * 160f,
                -100f + (float)Math.Cos(time * 0.025f) * 60f);
            NPC.velocity = (orbit - NPC.Center) * 0.04f;
            if (NPC.velocity.Length() > 10f) {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 10f;
            }

            if (time % meteorInterval == meteorInterval - 45f) {
                NPC.localAI[0] = target.Center.X;
                NPC.localAI[1] = target.Center.Y;
                if (Main.netMode != NetmodeID.Server) {
                    for (int i = 0; i < 10; i++) {
                        Vector2 offset = Main.rand.NextVector2Circular(28f, 28f);
                        Dust dust = Dust.NewDustDirect(target.Center + offset - new Vector2(4f, 4f), 8, 8, DustID.Silver);
                        dust.noGravity = true;
                        dust.velocity = Vector2.Zero;
                        dust.scale = 1.2f;
                    }
                }
            }

            if (Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            float fanInterval = secondPhase ? 90f : 120f;
            if (time > 0f && time % fanInterval == 0f) {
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

            float radialInterval = secondPhase ? 300f : 360f;
            if (time > 0f && time % radialInterval == 0f) {
                int count = secondPhase ? 12 : 8;
                for (int i = 0; i < count; i++) {
                    Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * (secondPhase ? 8f : 7f);
                    int projectile = Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center,
                        velocity,
                        ModContent.ProjectileType<SolarSpear>(),
                        NPC.damage / 4,
                        0f,
                        Main.myPlayer);
                    Main.projectile[projectile].localAI[0] = 1f;
                    Main.projectile[projectile].netUpdate = true;
                }
            }

            if (time > 0f && time % meteorInterval == 0f) {
                Vector2 meteorTarget = new Vector2(NPC.localAI[0], NPC.localAI[1]);
                if (meteorTarget == Vector2.Zero) {
                    meteorTarget = target.Center;
                }

                Vector2 position = meteorTarget + new Vector2(0f, -400f);
                int meteor = Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    position,
                    Vector2.UnitY * 8f,
                    ModContent.ProjectileType<SolarSpear>(),
                    NPC.damage / 3,
                    0f,
                    Main.myPlayer);
                Main.projectile[meteor].localAI[0] = 2f;
                Main.projectile[meteor].netUpdate = true;
            }
        }
    }
}
