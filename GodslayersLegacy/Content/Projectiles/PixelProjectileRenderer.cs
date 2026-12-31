using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    internal static class PixelProjectileRenderer
    {
        public static bool Draw(ModProjectile modProjectile, Color tint) {
            Projectile projectile = modProjectile.Projectile;
            Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
            int frameCount = Main.projFrames[projectile.type];
            if (frameCount <= 0) {
                frameCount = 1;
            }

            int frame = projectile.frame % frameCount;
            int frameHeight = texture.Height / frameCount;
            Rectangle source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = new Vector2(texture.Width, frameHeight) * 0.5f;
            Vector2 centerOffset = new Vector2(projectile.width, projectile.height) * 0.5f;

            for (int i = 4; i >= 1; i--) {
                if (i >= projectile.oldPos.Length || projectile.oldPos[i] == Vector2.Zero) {
                    continue;
                }

                float alpha = (5 - i) * 0.055f;
                Color trailColor = new Color(tint.R, tint.G, tint.B, (byte)(255f * alpha));
                Main.spriteBatch.Draw(
                    texture,
                    projectile.oldPos[i] + centerOffset - Main.screenPosition,
                    source,
                    trailColor,
                    projectile.oldRot[i],
                    origin,
                    1f,
                    SpriteEffects.None,
                    0f);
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
