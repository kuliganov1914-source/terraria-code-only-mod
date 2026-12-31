using GodslayersLegacy.Content.Buffs;
using GodslayersLegacy.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace GodslayersLegacy.Systems
{
    public class GodSparkPlayer : ModPlayer
    {
        public int Spark { get; set; }
        public int Cooldown { get; private set; }

        public override void ResetEffects() {
            Spark = 0;
        }

        public override void PostUpdate() {
            if (Cooldown > 0) {
                Cooldown--;
            }
        }

        public override void ProcessTriggers(TriggersSet triggersSet) {
            if (Spark <= 0 || Cooldown > 0 || global::GodslayersLegacy.GodslayersLegacy.SparkKey?.JustPressed != true) {
                return;
            }
            ActivateSpark();
        }

        private void ActivateSpark() {
            Cooldown = 600;
            switch (Spark) {
                case 1:
                    Player.velocity = new Vector2(Player.direction * 18f, Player.velocity.Y);
                    Player.immune = true;
                    Player.immuneTime = Math.Max(Player.immuneTime, 30);
                    SpawnRing(0, 6);
                    break;
                case 2:
                    Player.statLife = Math.Min(Player.statLifeMax2, Player.statLife + 50);
                    Player.AddBuff(ModContent.BuffType<AquamariniteFlow>(), 600);
                    SpawnRing(1, 8);
                    break;
                case 3:
                    Player.immune = true;
                    Player.immuneTime = Math.Max(Player.immuneTime, 60);
                    SpawnRing(2, 10);
                    break;
                case 4:
                    Player.AddBuff(ModContent.BuffType<PyroclastHeat>(), 600);
                    SpawnRing(3, 12);
                    break;
                default:
                    Player.AddBuff(ModContent.BuffType<SolariteFury>(), 600);
                    SpawnRing(4, 14);
                    break;
            }
        }

        private void SpawnRing(int kind, int count) {
            for (int i = 0; i < count; i++) {
                Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * 9f;
                int projectile = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, velocity,
                    ModContent.ProjectileType<ElementalBolt>(), 80 + Spark * 10, 4f, Player.whoAmI);
                Projectile spawned = Main.projectile[projectile];
                spawned.ai[0] = kind;
                spawned.hostile = false;
                spawned.friendly = true;
                spawned.penetrate = 3;
                spawned.DamageType = DamageClass.Generic;
                spawned.netUpdate = true;
            }
        }
    }
}
