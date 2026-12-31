using GodslayersLegacy.Content.Items;
using GodslayersLegacy.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.NPCs
{
    public abstract class ElementalBoss : ModNPC
    {
        protected abstract int Kind { get; }

        private int Phase => NPC.life * 3 < NPC.lifeMax ? 2 : NPC.life * 2 < NPC.lifeMax ? 1 : 0;

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults() {
            NPC.width = 80;
            NPC.height = 96;
            NPC.damage = 60 + Kind * 5;
            NPC.defense = 10 + Kind * 2;
            NPC.lifeMax = 1800 + Kind * 400;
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
            int state = (int)NPC.ai[1];
            float timer = NPC.ai[0];
            int frame = state == 0 ? 0 : timer < 30f ? 1 : timer < 70f ? 2 : 3;
            NPC.frame.Y = frame * frameHeight;
        }

        public override void AI() {
            if (NPC.target < 0 || NPC.target >= Main.maxPlayers || !Main.player[NPC.target].active || Main.player[NPC.target].dead) {
                NPC.TargetClosest();
            }
            if (NPC.target < 0 || NPC.target >= Main.maxPlayers || Main.netMode == NetmodeID.MultiplayerClient) {
                return;
            }

            Player target = Main.player[NPC.target];
            if (!target.active || target.dead) {
                return;
            }

            NPC.ai[0] += 1f;
            float timer = NPC.ai[0];
            int state = (int)NPC.ai[1];
            int phase = Phase;

            if (state == 0) {
                Orbit(target, timer, phase);
                if (timer >= 110f - phase * 15f) {
                    NPC.ai[1] = Main.rand.Next(1, 5);
                    NPC.ai[0] = 0f;
                    NPC.netUpdate = true;
                }
                return;
            }

            if (timer == 30f) {
                FireAttack(state, target, phase);
            }
            if (timer == 55f && phase > 0) {
                Radial(Kind, 4 + phase * 2);
            }
            if (timer >= (phase == 2 ? 70f : 95f)) {
                NPC.ai[1] = 0f;
                NPC.ai[0] = 0f;
                NPC.netUpdate = true;
            }
        }

        private void Orbit(Player target, float time, int phase) {
            Vector2 orbit = target.Center + new Vector2((float)Math.Sin(time * 0.02f) * (140f + phase * 20f), -90f + (float)Math.Cos(time * 0.025f) * 50f);
            NPC.velocity = (orbit - NPC.Center) * (0.04f + phase * 0.008f);
            if (NPC.velocity.Length() > 9f + phase * 2f) {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * (9f + phase * 2f);
            }
        }

        private void FireAttack(int attack, Player target, int phase) {
            switch (Kind) {
                case 0:
                    if (attack == 1) Fan(target, 0, 5 + phase * 2);
                    else if (attack == 2) Radial(0, 8 + phase * 2);
                    else if (attack == 3) Meteors(target, 0, 2 + phase);
                    else Dash(target, 0);
                    break;
                case 1:
                    if (attack == 1) Spikes(target, 1);
                    else if (attack == 2) Fan(target, 1, 6 + phase);
                    else if (attack == 3) Radial(1, 8 + phase * 2);
                    else Spiral(1, 8 + phase * 2);
                    break;
                case 2:
                    if (attack == 1) Radial(2, 10 + phase * 2);
                    else if (attack == 2) Fan(target, 2, 5 + phase);
                    else if (attack == 3) Geysers(target, 2);
                    else Spiral(2, 10 + phase * 2);
                    break;
                case 3:
                    if (attack == 1) Meteors(target, 3, 3 + phase);
                    else if (attack == 2) Radial(3, 10 + phase * 2);
                    else if (attack == 3) Fan(target, 3, 5 + phase);
                    else Meteors(target, 3, 4 + phase);
                    break;
                default:
                    if (attack == 1) Lightning(target, 4);
                    else if (attack == 2) Radial(4, 12 + phase * 2);
                    else if (attack == 3) Fan(target, 4, 7 + phase);
                    else TeleportStrike(target);
                    break;
            }
        }

        private void Fan(Player target, int kind, int count) {
            Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
            for (int i = 0; i < count; i++) {
                float offset = (i - (count - 1) * 0.5f) * 0.14f;
                SpawnBolt(NPC.Center, direction.RotatedBy(offset) * 8f, kind, NPC.damage / 3);
            }
        }

        private void Radial(int kind, int count) {
            for (int i = 0; i < count; i++) {
                Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * 7f;
                SpawnBolt(NPC.Center, velocity, kind, NPC.damage / 4);
            }
        }

        private void Spiral(int kind, int count) {
            float offset = NPC.ai[0] * 0.08f;
            for (int i = 0; i < count; i++) {
                Vector2 velocity = Vector2.UnitX.RotatedBy(offset + MathHelper.TwoPi * i / count) * 7f;
                SpawnBolt(NPC.Center, velocity, kind, NPC.damage / 4);
            }
        }

        private void Meteors(Player target, int kind, int count) {
            for (int i = 0; i < count; i++) {
                Vector2 position = target.Center + new Vector2((i - (count - 1) * 0.5f) * 65f, -350f);
                SpawnBolt(position, Vector2.UnitY * 8f, kind, NPC.damage / 3, 1);
            }
        }

        private void Spikes(Player target, int kind) {
            for (int i = -2; i <= 2; i++) {
                Vector2 position = target.Center + new Vector2(i * 45f, 70f);
                SpawnBolt(position, Vector2.UnitY * -8f, kind, NPC.damage / 3);
            }
        }

        private void Geysers(Player target, int kind) {
            for (int i = -1; i <= 1; i++) {
                Vector2 position = target.Center + new Vector2(i * 70f, 90f);
                SpawnBolt(position, Vector2.UnitY * -10f, kind, NPC.damage / 3);
            }
        }

        private void Lightning(Player target, int kind) {
            for (int i = -1; i <= 1; i++) {
                Vector2 position = target.Center + new Vector2(i * 80f, -320f);
                SpawnBolt(position, Vector2.UnitY * 12f, kind, NPC.damage / 3);
            }
        }

        private void Dash(Player target, int kind) {
            Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
            NPC.velocity = direction * 15f;
            for (int i = 0; i < 3; i++) {
                SpawnBolt(NPC.Center - direction * i * 30f, direction.RotatedBy((i - 1) * 0.2f) * 7f, kind, NPC.damage / 4);
            }
        }

        private void TeleportStrike(Player target) {
            Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
            NPC.position = target.Center - direction * 120f - new Vector2(NPC.width, NPC.height) * 0.5f;
            NPC.velocity = direction * 12f;
            Lightning(target, 4);
        }

        private void SpawnBolt(Vector2 position, Vector2 velocity, int kind, int damage, int variant = 0) {
            int projectile = Projectile.NewProjectile(NPC.GetSource_FromAI(), position, velocity,
                ModContent.ProjectileType<ElementalBolt>(), damage, 0f, Main.myPlayer);
            Main.projectile[projectile].ai[0] = kind;
            Main.projectile[projectile].ai[1] = variant;
            Main.projectile[projectile].hostile = true;
            Main.projectile[projectile].friendly = false;
            Main.projectile[projectile].DamageType = DamageClass.Default;
            Main.projectile[projectile].netUpdate = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            int essence = Kind switch {
                0 => ModContent.ItemType<AurelionEssence>(),
                1 => ModContent.ItemType<SylvanaEssence>(),
                2 => ModContent.ItemType<ThalassaEssence>(),
                3 => ModContent.ItemType<GephestEssence>(),
                _ => ModContent.ItemType<EolEssence>()
            };
            int bar = Kind switch {
                1 or 2 => ModContent.ItemType<AquamariniteBar>(),
                3 => ModContent.ItemType<PyroclastBar>(),
                _ => ModContent.ItemType<SolariteBar>()
            };
            npcLoot.Add(ItemDropRule.Common(essence));
            npcLoot.Add(ItemDropRule.Common(essence));
            npcLoot.Add(ItemDropRule.Common(essence));
            npcLoot.Add(ItemDropRule.Common(bar));
        }
    }
}
