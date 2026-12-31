using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class VerdantMinion : ModProjectile
    {
        public override void SetStaticDefaults() {
            Main.projFrames[Type] = 2;
        }

        public override void SetDefaults() {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 3600;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Summoner;
        }

        public override void PostAI() {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead) {
                Projectile.Kill();
                return;
            }

            float time = (float)Main.GameUpdateCount * 0.03f + Projectile.identity;
            Vector2 desired = owner.Center + new Vector2((float)Math.Cos(time), (float)Math.Sin(time)) * 62f;
            Projectile.velocity = (desired - Projectile.Center) * 0.08f;
            Projectile.position += Projectile.velocity;
            Projectile.rotation = time;
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 12) {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 2;
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / 2;
            Rectangle source = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = new Vector2(texture.Width, frameHeight) * 0.5f;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, source, Color.White,
                Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }
}
