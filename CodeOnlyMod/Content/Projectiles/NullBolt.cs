using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CodeOnlyMod.Content.Projectiles
{
    public class NullBolt : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PinkLaser;

        public override void SetDefaults() {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.penetrate = 1;
            Projectile.DamageType = DamageClass.Default;
        }

        public override void AI() {
            Projectile.rotation += 0.25f;

            if (Projectile.velocity.Length() < 14f) {
                Projectile.velocity *= 1.01f;
            }
        }
    }
}
