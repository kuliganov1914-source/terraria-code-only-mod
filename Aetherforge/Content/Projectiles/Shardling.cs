using Aetherforge.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Projectiles
{
    public class Shardling : ModProjectile
    {
        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults() {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
        }

        public override bool MinionContactDamage() {
            return true;
        }

        public override bool? CanCutTiles() {
            return false;
        }

        public override void AI() {
            Player owner = Main.player[Projectile.owner];
            if (owner.dead || !owner.active) {
                owner.ClearBuff(ModContent.BuffType<ShardlingBuff>());
                Projectile.Kill();
                return;
            }

            if (owner.HasBuff(ModContent.BuffType<ShardlingBuff>())) {
                Projectile.timeLeft = 2;
            }

            Vector2 idlePosition = owner.Center + new Vector2(-owner.direction * (30f + Projectile.minionPos * 30f), -50f);
            if (Main.myPlayer == owner.whoAmI && Vector2.Distance(Projectile.Center, idlePosition) > 2000f) {
                Projectile.Center = idlePosition;
                Projectile.netUpdate = true;
            }

            NPC target = null;
            float bestDistance = 700f;
            for (int i = 0; i < Main.maxNPCs; i++) {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.life <= 0) {
                    continue;
                }

                float distance = Vector2.Distance(npc.Center, Projectile.Center);
                if (distance < bestDistance) {
                    bestDistance = distance;
                    target = npc;
                }
            }

            Vector2 destination = target != null ? target.Center : idlePosition;
            Vector2 toDestination = destination - Projectile.Center;
            float speed = target != null ? 10f : 6f;
            if (toDestination.Length() > 24f) {
                Projectile.velocity = toDestination.SafeNormalize(Vector2.Zero) * speed;
            }
            else {
                Projectile.velocity *= 0.9f;
            }

            if (target != null && Main.myPlayer == owner.whoAmI) {
                Projectile.localAI[0]--;
                if (Projectile.localAI[0] <= 0f) {
                    Vector2 shotDirection = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
                    Projectile.NewProjectile(
                        Projectile.GetSource_FromAI(),
                        Projectile.Center,
                        shotDirection * 12f,
                        ModContent.ProjectileType<ShardBolt>(),
                        Projectile.damage,
                        Projectile.knockBack,
                        Projectile.owner);
                    Projectile.localAI[0] = 30f;
                }
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 6) {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type]) {
                    Projectile.frame = 0;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
            target.AddBuff(ModContent.BuffType<PrismBurn>(), 600);
        }
    }
}
