using GodslayersLegacy.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    internal static class PixelProjectileRenderer
    {
        public static bool Draw(ModProjectile modProjectile, Texture2D texture, Color tint) {
            if (texture == null) {
                return true;
            }

            Projectile projectile = modProjectile.Projectile;
            int frameCount = Main.projFrames[projectile.type];
            if (frameCount <= 0) {
                frameCount = 1;
            }

            int frame = projectile.frame % frameCount;
            int frameHeight = texture.Height / frameCount;
            Rectangle source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = new Vector2(texture.Width, frameHeight) * 0.5f;
            Vector2 centerOffset = new Vector2(projectile.width, projectile.height) * 0.5f;

            for (int i = 7; i >= 1; i--) {
                if (i >= projectile.oldPos.Length || projectile.oldPos[i] == Vector2.Zero) {
                    continue;
                }

                float alpha = (8 - i) * 0.035f;
                Color trailColor = new Color(tint.R, tint.G, tint.B, (byte)(255f * alpha));
                float scale = 0.82f + (8 - i) * 0.018f;
                Main.spriteBatch.Draw(
                    texture,
                    projectile.oldPos[i] + centerOffset - Main.screenPosition,
                    source,
                    trailColor,
                    projectile.oldRot[i],
                    origin,
                    scale,
                    SpriteEffects.None,
                    0f);
            }

            Texture2D particle = PixelArtRuntime.Particle;
            if (particle != null) {
                for (int i = 0; i < 6; i++) {
                    float phase = (float)Main.GameUpdateCount * 0.12f + i * 1.7f + projectile.identity;
                    Vector2 trailCenter = projectile.Center - projectile.velocity * (0.025f * (i + 1));
                    Vector2 offset = new Vector2(
                        (float)Math.Cos(phase) * (8 + i * 2),
                        (float)Math.Sin(phase * 1.3f) * (6 + i));
                    Color sparkColor = new Color(tint.R, tint.G, tint.B, (byte)(80 + i * 20));
                    Main.spriteBatch.Draw(
                        particle,
                        trailCenter + offset - Main.screenPosition,
                        null,
                        sparkColor,
                        phase,
                        new Vector2(4f, 4f),
                        0.45f + i * 0.04f,
                        SpriteEffects.None,
                        0f);
                }
            }

            Main.spriteBatch.Draw(
                texture,
                projectile.Center - Main.screenPosition,
                source,
                tint,
                projectile.rotation,
                origin,
                1f,
                SpriteEffects.None,
                0f);
            return false;
        }
    }
}
