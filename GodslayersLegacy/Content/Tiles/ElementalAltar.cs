using GodslayersLegacy.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Tiles
{
    public abstract class ElementalAltar : ModTile
    {
        protected abstract int Kind { get; }

        private int BossType => Kind switch {
            0 => ModContent.NPCType<Aurelion>(),
            1 => ModContent.NPCType<Sylvana>(),
            2 => ModContent.NPCType<Thalassa>(),
            3 => ModContent.NPCType<Gephest>(),
            _ => ModContent.NPCType<Eol>()
        };

        public override void SetStaticDefaults() {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Color(180, 150, 100), CreateMapEntryName());
            DustType = DustID.Gold;
            HitSound = SoundID.Tink;
        }

        public override bool RightClick(int i, int j) {
            Player player = Main.LocalPlayer;
            if (NPC.AnyNPCs(BossType)) {
                return true;
            }

            if (Main.netMode != NetmodeID.MultiplayerClient) {
                NPC.SpawnOnPlayer(player.whoAmI, BossType);
            }
            else {
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
            }
            return true;
        }
    }

    public class AurelionAltar : ElementalAltar {
        protected override int Kind => 0;
    }

    public class SylvanaAltar : ElementalAltar {
        protected override int Kind => 1;
    }

    public class ThalassaAltar : ElementalAltar {
        protected override int Kind => 2;
    }

    public class GephestAltar : ElementalAltar {
        protected override int Kind => 3;
    }

    public class EolAltar : ElementalAltar {
        protected override int Kind => 4;
    }
}
