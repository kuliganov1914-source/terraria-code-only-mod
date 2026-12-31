using GodslayersLegacy.Content.Buffs;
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
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults() {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanCutTiles() => false;

        public override bool MinionContactDamage() => true;

        public override void AI() {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead) {
                owner.ClearBuff(ModContent.BuffType<ElementalMinionBuff>());
                Projectile.Kill();
                return;
            }

            if (owner.HasBuff(ModContent.BuffType<ElementalMinionBuff>())) {
                Projectile.timeLeft = 2;
            }

            Vector2 idle = owner.Center + new Vector2(-owner.direction * (36f + Projectile.minionPos * 32f), -52f);
            if (owner.HasMinionAttackTargetNPC) {
                NPC target = Main.npc[owner.MinionAttackTargetNPC];
                if (target.active && !target.friendly && target.life > 0 && Vector2.Distance(target.Center, owner.Center) < 1200f) {
                    idle = target.Center;
                }
            }

            Vector2 offset = idle - Projectile.Center;
            if (Main.myPlayer == owner.whoAmI && offset.Length() > 2000f) {
                Projectile.Center = idle;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
                offset = Vector2.Zero;
            }

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, offset * 0.08f, 0.16f);
            Projectile.position += Projectile.velocity;
            Projectile.rotation = Projectile.velocity.X * 0.03f;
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
