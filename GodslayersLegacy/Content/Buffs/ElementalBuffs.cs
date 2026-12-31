using GodslayersLegacy.Content.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Buffs
{
    public class ElementalMinionBuff : ModBuff
    {
        public override void SetStaticDefaults() {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<VerdantMinion>()] > 0) {
                player.buffTime[buffIndex] = 18000;
            }
            else {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }

    public class SolariteFury : ModBuff {
        public override void Update(Player player, ref int buffIndex) {
            player.statDefense += 4;
            player.moveSpeed += 0.08f;
            player.endurance += 0.03f;
        }
    }

    public class AquamariniteFlow : ModBuff {
        public override void Update(Player player, ref int buffIndex) {
            player.lifeRegen += 4;
            player.moveSpeed += 0.05f;
            player.endurance += 0.02f;
        }
    }

    public class PyroclastHeat : ModBuff {
        public override void Update(Player player, ref int buffIndex) {
            player.statDefense += 6;
            player.endurance += 0.05f;
        }
    }

    public class SolariteSetBonus : ModBuff {
        public override void Update(Player player, ref int buffIndex) {
            player.statDefense += 8;
            player.moveSpeed += 0.12f;
            player.endurance += 0.05f;
        }
    }

    public class TitanSetBonus : ModBuff {
        public override void Update(Player player, ref int buffIndex) {
            player.statDefense += 10;
            player.lifeRegen += 6;
            player.endurance += 0.08f;
        }
    }
}
