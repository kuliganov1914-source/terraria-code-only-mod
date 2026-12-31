using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;

namespace GodslayersLegacy.Content.Projectiles
{
    public static class PixelTrail
    {
        public static void DrawBeam(Projectile projectile, Color primary, Color secondary) {
            if (projectile.velocity.LengthSquared() < 0.001f) {
                return;
            }

            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 direction = projectile.velocity.SafeNormalize(Vector2.UnitX);
            Vector2 side = direction.RotatedBy(MathHelper.PiOver2);
            for (int distance = 0; distance < 72; distance += 3) {
                if ((distance / 3 + projectile.identity) % 11 == 0) {
                    continue;
                }

                float wave = (float)Math.Sin((distance + projectile.identity) * 0.31f) * 2f;
                int width = 3 + (int)(2.5f + wave);
                Vector2 center = projectile.Center - direction * distance - Main.screenPosition;
                for (int offset = -width; offset <= width; offset += 2) {
                    float edge = Math.Abs(offset) / (float)Math.Max(1, width);
                    Color color = Color.Lerp(secondary, primary, edge) * 0.82f;
                    int size = edge < 0.35f ? 3 : 2;
                    Vector2 position = center + side * offset;
                    Rectangle rectangle = new Rectangle((int)position.X, (int)position.Y, size, size);
                    Main.spriteBatch.Draw(pixel, rectangle, color);
                }
            }
        }

        public static void Draw(Projectile projectile, Color primary, Color secondary) {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            for (int index = 4; index >= 1; index--) {
                if (index >= projectile.oldPos.Length || projectile.oldPos[index] == Vector2.Zero) {
                    continue;
                }

                Vector2 center = projectile.oldPos[index] + new Vector2(projectile.width, projectile.height) * 0.5f - Main.screenPosition;
                float strength = (5 - index) / 4f;
                for (int particle = 0; particle < 7; particle++) {
                    float angle = projectile.identity * 0.37f + index * 1.71f + particle * 2.39f;
                    float distance = 2f + particle * 1.7f + strength * 5f;
                    Vector2 offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * distance;
                    int size = Math.Max(1, 4 - particle / 2 - index / 2);
                    Color color = Color.Lerp(primary, secondary, strength * 0.65f) * (0.18f + strength * 0.22f);
                    Rectangle rectangle = new Rectangle((int)(center.X + offset.X), (int)(center.Y + offset.Y), size, size);
                    Main.spriteBatch.Draw(pixel, rectangle, color);
                }
            }
        }
    }
}
