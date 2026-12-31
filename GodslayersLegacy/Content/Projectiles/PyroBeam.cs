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
            for (int i = 3; i >= 1; i--) {
                if (i < Projectile.oldPos.Length && Projectile.oldPos[i] != Vector2.Zero) {
                    Main.spriteBatch.Draw(texture, Projectile.oldPos[i] + new Vector2(Projectile.width, Projectile.height) * 0.5f - Main.screenPosition,
                        null, new Color(255, 120, 60, 45 * (4 - i)), Projectile.oldRot[i], origin, new Vector2(2.2f, 1f), SpriteEffects.None, 0f);
                }
            }
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, origin, new Vector2(2.8f, 1.2f), SpriteEffects.None, 0f);
            return false;
        }
    }
}
