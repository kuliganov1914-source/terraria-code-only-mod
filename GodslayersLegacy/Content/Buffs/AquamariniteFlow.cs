using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Buffs
{
    public class AquamariniteFlow : ModBuff
    {
        public override void SetDefaults() {
            Main.debuff[Type] = false;
            Main.buffNoSave[Type] = true;
        }

        public override void UpdatePlayer(Player player, ref int buffIndex) {
            player.moveSpeed += 0.08f;
        }
    }
}
