using Aetherforge.Content.Items;
using Aetherforge.Content.Items.Armor;
using Aetherforge.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.NPCs
{
    public class PrismWarden : ModNPC
    {
        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults() {
            NPC.width = 80;
            NPC.height = 96;
            NPC.damage = 220;
            NPC.defense = 50;
            NPC.lifeMax = 30000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Terraria.Item.sellPrice(gold: 25);
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            Music = MusicID.Boss2;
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

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShardlingStaff>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RiftCore>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherHelmet>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherBreastplate>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherLeggings>()));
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
                (float)Math.Sin(time * 0.015f) * 240f,
                -150f + (float)Math.Cos(time * 0.02f) * 90f);
            NPC.velocity = (orbit - NPC.Center) * 0.03f;

            float maxSpeed = secondPhase ? 13f : 9f;
            if (NPC.velocity.Length() > maxSpeed) {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * maxSpeed;
            }

            NPC.rotation = NPC.velocity.X * 0.0015f;

            if (Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            float radialInterval = secondPhase ? 90f : 150f;
            if (time % radialInterval == 0f) {
                int count = secondPhase ? 20 : 12;
                float speed = secondPhase ? 11f : 8f;
                Vector2 baseDirection = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);

                for (int i = 0; i < count; i++) {
                    Vector2 velocity = baseDirection.RotatedBy(MathHelper.TwoPi * i / count) * speed;
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        NPC.Center,
                        velocity,
                        ModContent.ProjectileType<PrismBolt>(),
                        NPC.damage / 2,
                        0f,
                        Main.myPlayer);
                }
            }

            if (time % 60f == 0f) {
                Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                float speed = secondPhase ? 17f : 13f;
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    direction * speed,
                    ModContent.ProjectileType<PrismBolt>(),
                    NPC.damage / 3,
                    0f,
                    Main.myPlayer);
            }
        }
    }
}
