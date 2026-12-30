using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Buffs
{
    public class SolariteSetBonus : ModBuff
    {
        public override void SetDefaults() {
            Main.debuff[Type] = false;
            Main.buffNoSave[Type] = true;
        }

        public override void UpdatePlayer(Player player, ref int buffIndex) {
            player.GetDamage(DamageClass.Generic) += 0.12f;
            player.endurance += 0.05f;
        }
    }
}
