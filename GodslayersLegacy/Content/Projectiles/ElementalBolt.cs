using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class ElementalBolt : ModProjectile
    {
        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults() {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.penetrate = 1;
            Projectile.light = 0.5f;
            Projectile.DamageType = DamageClass.Default;
        }

        public override void PostAI() {
            int kind = (int)Projectile.ai[0];
            Projectile.frame = Math.Max(0, Math.Min(kind, 4));
            if (Projectile.velocity.LengthSquared() > 0.001f) {
                Projectile.rotation = Projectile.velocity.ToRotation();
            }

            if (Projectile.hostile && kind == 1) {
                Player target = FindTarget();
                if (target != null) {
                    Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Projectile.velocity) * Projectile.velocity.Length();
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
                }
            }
            else if (kind == 2) {
                Projectile.velocity = Projectile.velocity.RotatedBy((float)Math.Sin(Projectile.timeLeft * 0.08f) * 0.025f);
            }
            else if (kind == 3 || Projectile.ai[1] == 1f) {
                Projectile.velocity.Y += 0.12f;
            }
            else if (kind == 4) {
                Projectile.rotation += 0.08f;
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle source = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = new Vector2(texture.Width, frameHeight) * 0.5f;
            for (int i = 3; i >= 1; i--) {
                if (i < Projectile.oldPos.Length && Projectile.oldPos[i] != Vector2.Zero) {
                    Color trail = new Color(255, 255, 255, 35 * (4 - i));
                    Main.spriteBatch.Draw(texture, Projectile.oldPos[i] + new Vector2(Projectile.width, Projectile.height) * 0.5f - Main.screenPosition,
                        source, trail, Projectile.oldRot[i], origin, 1f, SpriteEffects.None, 0f);
                }
            }
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, source, Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
            return false;
        }

        public override void OnKill(int timeLeft) {
            for (int i = 0; i < 8; i++) {
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Projectile.velocity * -0.15f, 80, new Color(255, 180, 90), 0.8f);
            }
        }

        private Player FindTarget() {
            Player closest = null;
            float distance = float.MaxValue;
            for (int i = 0; i < Main.maxPlayers; i++) {
                Player player = Main.player[i];
                if (!player.active || player.dead) {
                    continue;
                }
                float current = Vector2.DistanceSquared(player.Center, Projectile.Center);
                if (current < distance) {
                    distance = current;
                    closest = player;
                }
            }
            return closest;
        }
    }
}
