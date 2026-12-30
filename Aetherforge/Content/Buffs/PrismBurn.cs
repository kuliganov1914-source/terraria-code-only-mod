using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Buffs
{
    public class PrismBurn : ModBuff
    {
        public override void SetStaticDefaults() {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            BuffID.Sets.LongTimeSupported[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex) {
            npc.lifeRegen -= 6;
        }
    }
}
