using GodslayersLegacy.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class SolarExplosion : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.WoodenArrowFriendly}";

        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 6;
        }

        public override void SetDefaults() {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 24;
            Projectile.penetrate = -1;
        }

        public override void PostAI() {
            Projectile.localAI[0] += 1f;
            int frame = (int)(Projectile.localAI[0] / 4f);
            Projectile.frame = Math.Min(frame, Main.projFrames[Type] - 1);
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = PixelArtRuntime.Explosion;
            if (texture == null) {
                return true;
            }

            int frameCount = Main.projFrames[Type];
            int frameHeight = texture.Height / frameCount;
            int frame = Math.Min((int)(Projectile.localAI[0] / 4f), frameCount - 1);
            Rectangle source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = new Vector2(texture.Width, frameHeight) * 0.5f;
            float progress = MathHelper.Clamp(Projectile.localAI[0] / 24f, 0f, 1f);
            float scale = 0.65f + progress * 1.5f;
            Color color = new Color(255, 255, 255, (byte)(255f * (1f - progress)));
            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,
                source,
                color,
                progress * 0.8f,
                origin,
                scale,
                SpriteEffects.None,
                0f);

            Texture2D particle = PixelArtRuntime.Particle;
            if (particle != null) {
                for (int i = 0; i < 12; i++) {
                    float angle = i * MathHelper.TwoPi / 12 + Projectile.identity * 0.37f + progress * 2f;
                    float distance = 12f + progress * 55f + i % 3 * 5f;
                    Vector2 position = Projectile.Center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * distance - Main.screenPosition;
                    Color sparkColor = new Color(255, 220, 130, (byte)(180f * (1f - progress)));
                    Main.spriteBatch.Draw(
                        particle,
                        position,
                        null,
                        sparkColor,
                        angle,
                        new Vector2(4f, 4f),
                        0.7f + (1f - progress) * 0.5f,
                        SpriteEffects.None,
                        0f);
                }
            }

            return false;
        }
    }
}
