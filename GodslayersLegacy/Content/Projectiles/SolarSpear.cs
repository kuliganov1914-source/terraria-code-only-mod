using GodslayersLegacy.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class SolarSpear : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.WoodenArrowFriendly}";

        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults() {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.penetrate = 1;
            Projectile.light = 0.65f;
            Projectile.DamageType = DamageClass.Default;
        }

        public override void PostAI() {
            if (Projectile.velocity.LengthSquared() > 0.001f) {
                Projectile.rotation = Projectile.velocity.ToRotation();
            }

            if (Projectile.localAI[0] == 1f) {
                float sway = (float)Math.Sin(Projectile.timeLeft * 0.09f) * 0.018f;
                Projectile.velocity = Projectile.velocity.RotatedBy(sway);
            }
            else if (Projectile.localAI[0] == 2f) {
                Projectile.velocity.Y += 0.12f;
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5) {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            return PixelProjectileRenderer.Draw(this, PixelArtRuntime.SolarSpear, Color.White);
        }

        public override void OnKill(int timeLeft) {
            if (Main.netMode != NetmodeID.MultiplayerClient && (Projectile.localAI[0] == 2f || Projectile.identity % 3 == 0)) {
                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    Projectile.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<SolarExplosion>(),
                    0,
                    0f,
                    Main.myPlayer);
            }

            for (int i = 0; i < 8; i++) {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Silver);
                dust.noGravity = true;
                dust.velocity = (Projectile.velocity * -0.12f) + Main.rand.NextVector2Circular(3f, 3f);
                dust.scale *= 0.8f;
            }
        }
    }
}
