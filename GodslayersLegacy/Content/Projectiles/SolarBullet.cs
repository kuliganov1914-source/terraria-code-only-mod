using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class SolarBullet : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.penetrate = 2;
            Projectile.light = 0.6f;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void PostAI() {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Main.rand.NextBool(3)) {
                Dust.NewDustPerfect(Projectile.Center, DustID.Gold, -Projectile.velocity * 0.1f, 80, new Color(255, 220, 120), 0.7f);
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f;
            for (int i = 3; i >= 1; i--) {
                if (i < Projectile.oldPos.Length && Projectile.oldPos[i] != Vector2.Zero) {
                    Main.spriteBatch.Draw(texture, Projectile.oldPos[i] + new Vector2(Projectile.width, Projectile.height) * 0.5f - Main.screenPosition,
                        null, new Color(255, 190, 70, 45 * (4 - i)), Projectile.oldRot[i], origin, 1f, SpriteEffects.None, 0f);
                }
            }
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }
}
