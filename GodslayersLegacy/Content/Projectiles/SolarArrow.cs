using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class SolarArrow : ElementalBolt
    {
        public override string Texture => "GodslayersLegacy/Content/Projectiles/ElementalBolt";

        public override void SetDefaults() {
            base.SetDefaults();
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
        }
    }
}
