using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class PyroBeam : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 30;
            Projectile.penetrate = -1;
            Projectile.light = 0.7f;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void PostAI() {
            if (Projectile.velocity.LengthSquared() > 0.001f) {
                Projectile.rotation = Projectile.velocity.ToRotation();
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
            for (int i = 0; i < 6; i++) {
                Dust.NewDustPerfect(target.Center, DustID.Torch, Main.rand.NextVector2Circular(3f, 3f), 80, new Color(255, 180, 80), 0.8f);
            }
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f;
            PixelTrail.Draw(Projectile, new Color(255, 90, 35), new Color(255, 235, 150));
            PixelTrail.DrawBeam(Projectile, new Color(255, 70, 30), new Color(255, 245, 180));
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, origin, new Vector2(0.8f, 0.8f), SpriteEffects.None, 0f);
            return false;
        }
    }
}
