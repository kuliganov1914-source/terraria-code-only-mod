using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class SolarSpear : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.penetrate = 1;
            Projectile.DamageType = DamageClass.Default;
        }
    }
}
