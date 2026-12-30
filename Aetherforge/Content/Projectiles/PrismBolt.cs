using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Projectiles
{
    public class PrismBolt : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 12;
            Projectile.height = 12;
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
