using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class ThornWhip : ModProjectile
    {
        public override void SetStaticDefaults() {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults() {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 18;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Summoner;
        }

        public override void PostAI() {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead) {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center + new Vector2(owner.direction * 36f, -8f);
            Projectile.rotation += 0.32f * owner.direction;
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = new Vector2(texture.Width, texture.Height) * 0.5f;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }
}
