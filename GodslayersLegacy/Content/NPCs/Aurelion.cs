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
        private const int StateIdle = 0;
        private const int StateDash = 1;
        private const int StateFan = 2;
        private const int StateRadial = 3;
        private const int StateMeteor = 4;

        public override string Texture => "Terraria/Images/NPC_1";

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = PixelArtRuntime.AurelionStates * PixelArtRuntime.AurelionFramesPerState;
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
            if (NPC.frameCounter >= 8) {
                NPC.frameCounter = 0;
                NPC.localAI[1] = (NPC.localAI[1] + 1) % PixelArtRuntime.AurelionFramesPerState;
                NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
            Texture2D texture = PixelArtRuntime.Aurelion;
            if (texture == null) {
                return true;
            }

            DrawAura(spriteBatch, screenPos);
            int state = Math.Max(0, Math.Min((int)NPC.ai[1], PixelArtRuntime.AurelionStates - 1));
            int animation = (int)NPC.localAI[1] % PixelArtRuntime.AurelionFramesPerState;
            int frame = state * PixelArtRuntime.AurelionFramesPerState + animation;
            frame = Math.Max(0, Math.Min(frame, Main.npcFrameCount[Type] - 1));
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

            float time = (float)Main.GameUpdateCount * ((int)NPC.ai[1] == StateDash ? 0.15f : 0.06f);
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

            int phase = NPC.life < NPC.lifeMax / 4 ? 3 : NPC.life < NPC.lifeMax / 2 ? 2 : 1;
            NPC.ai[0] += 1f;
            float timer = NPC.ai[0];
            int state = (int)NPC.ai[1];

            if (Main.netMode != NetmodeID.Server) {
                if (state == StateDash && timer <= 30f && timer % 5f == 0f) {
                    SpawnWarning(NPC.Center, 20);
                }
                if (state == StateDash && timer > 30f && timer <= 75f && timer % 3f == 0f) {
                    SpawnDashTrail();
                }
                if (state == StateMeteor && timer == 20f) {
                    SpawnWarning(target.Center, 28);
                }
            }

            if (Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            switch (state) {
                case StateDash:
                    UpdateDash(target, timer, phase);
                    break;
                case StateFan:
                    Orbit(target, timer, 0.35f);
                    if (timer == 30f) {
                        FireFan(target, phase);
                    }
                    if (timer >= 75f) {
                        EnterState(StateIdle);
                    }
                    break;
                case StateRadial:
                    Orbit(target, timer, 0.35f);
                    if (timer == 35f) {
                        FireRadial(phase);
                    }
                    if (timer >= 85f) {
                        EnterState(StateIdle);
                    }
                    break;
                case StateMeteor:
                    Orbit(target, timer, 0.35f);
                    if (timer == 45f) {
                        FireMeteors(target, phase);
                    }
                    if (timer >= 95f) {
                        EnterState(StateIdle);
                    }
                    break;
                default:
                    Orbit(target, timer, 1f);
                    int idleDuration = phase == 1 ? 150 : phase == 2 ? 110 : 80;
                    if (timer >= idleDuration) {
                        EnterState(ChooseAttack());
                    }
                    break;
            }
        }

        private void Orbit(Player target, float time, float speedMultiplier) {
            Vector2 orbit = target.Center + new Vector2(
                (float)Math.Sin(time * 0.02f) * 160f,
                -100f + (float)Math.Cos(time * 0.025f) * 60f);
            NPC.velocity = (orbit - NPC.Center) * 0.04f * speedMultiplier;
            if (NPC.velocity.Length() > 10f) {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 10f;
            }
        }

        private void UpdateDash(Player target, float timer, int phase) {
            if (timer <= 30f) {
                NPC.velocity *= 0.88f;
                return;
            }

            if (timer <= 75f) {
                Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                NPC.velocity = direction * (12f + phase * 2f);
                return;
            }

            SpawnExplosion(NPC.Center);
            EnterState(StateIdle);
        }

        private int ChooseAttack() {
            int next = Main.rand.Next(1, 5);
            if (next == (int)NPC.localAI[0]) {
                next = next % 4 + 1;
            }
            NPC.localAI[0] = next;
            return next;
        }

        private void EnterState(int state) {
            NPC.ai[0] = 0f;
            NPC.ai[1] = state;
            NPC.netUpdate = true;
        }

        private void FireFan(Player target, int phase) {
            int count = 3 + phase * 2;
            Vector2 baseDirection = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < count; i++) {
                float offset = (i - (count - 1) * 0.5f) * 0.13f;
                Vector2 velocity = baseDirection.RotatedBy(offset) * (8f + phase);
                int projectile = Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    velocity,
                    ModContent.ProjectileType<SolarSpear>(),
                    NPC.damage / 3,
                    0f,
                    Main.myPlayer);
                Main.projectile[projectile].localAI[0] = 0f;
            }
        }

        private void FireRadial(int phase) {
            int count = 6 + phase * 2;
            for (int i = 0; i < count; i++) {
                Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * (6f + phase);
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

        private void FireMeteors(Player target, int phase) {
            for (int i = 0; i < phase; i++) {
                float offset = (i - (phase - 1) * 0.5f) * 70f;
                Vector2 position = target.Center + new Vector2(offset, -400f);
                int projectile = Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    position,
                    Vector2.UnitY * 8f,
                    ModContent.ProjectileType<SolarSpear>(),
                    NPC.damage / 3,
                    0f,
                    Main.myPlayer);
                Main.projectile[projectile].localAI[0] = 2f;
                Main.projectile[projectile].netUpdate = true;
            }
        }

        private void SpawnWarning(Vector2 center, float radius) {
            for (int i = 0; i < 10; i++) {
                Vector2 offset = Main.rand.NextVector2Circular(radius, radius);
                Dust dust = Dust.NewDustDirect(center + offset - new Vector2(4f, 4f), 8, 8, DustID.Silver);
                dust.noGravity = true;
                dust.velocity = Vector2.Zero;
                dust.scale = 1.2f;
            }
        }

        private void SpawnDashTrail() {
            Vector2 center = NPC.Center - NPC.velocity * 0.08f;
            for (int i = 0; i < 3; i++) {
                Dust dust = Dust.NewDustDirect(
                    center - new Vector2(NPC.width, NPC.height) * 0.5f,
                    NPC.width,
                    NPC.height,
                    i % 2 == 0 ? DustID.Gold : DustID.Silver);
                dust.noGravity = true;
                dust.velocity = -NPC.velocity * 0.18f + Main.rand.NextVector2Circular(2f, 2f);
                dust.scale = 1.1f;
            }
        }

        private void SpawnExplosion(Vector2 position) {
            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                position,
                Vector2.Zero,
                ModContent.ProjectileType<SolarExplosion>(),
                0,
                0f,
                Main.myPlayer);
        }
    }
}
