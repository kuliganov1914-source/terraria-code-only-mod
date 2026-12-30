using GodslayersLegacy.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Projectiles
{
    public class SolarSpear : ModProjectile
    {
        public override void SetStaticDefaults() {
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults() {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.penetrate = 1;
            Projectile.light = 0.8f;
            Projectile.DamageType = DamageClass.Default;
        }

        public override bool PreDrawExtras() {
            List<Vector2> points = new List<Vector2>();
            Vector2 centerOffset = new Vector2(Projectile.width, Projectile.height) * 0.5f;
            for (int i = Math.Min(10, Projectile.oldPos.Length - 1); i >= 1; i--) {
                Vector2 point = Projectile.oldPos[i] + centerOffset;
                if (point == centerOffset) {
                    continue;
                }

                if (Vector2.DistanceSquared(point, Projectile.Center) > 128f * 128f) {
                    break;
                }

                points.Add(point);
            }

            points.Add(Projectile.Center);
            SolarRender.Ribbon(points, 6f, new Color(30, 170, 215, 45));
            SolarRender.Ribbon(points, 2f, new Color(180, 255, 240, 110));
            return true;
        }

        public override bool PreDraw(ref Color lightColor) {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawOrigin = new Vector2(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Math.Min(10, Projectile.oldPos.Length - 1); k >= 1; k--) {
                if (Projectile.oldPos[k] == Vector2.Zero) {
                    continue;
                }

                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * (1f - k / 11f) * 0.28f;
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            return true;
        }

        public override void OnKill(int timeLeft) {
            for (int i = 0; i < 8; i++) {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Silver);
                dust.noGravity = true;
                dust.velocity = (Projectile.velocity * -0.12f) + Main.rand.NextVector2Circular(3f, 3f);
                dust.scale *= 0.8f;
            }
        }
    }
}
