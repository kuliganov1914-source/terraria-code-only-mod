using GodslayersLegacy.Content.Items;
using GodslayersLegacy.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace GodslayersLegacy.Content.Tiles
{
    public class SkyAltar : ModTile
    {
        public override void SetStaticDefaults() {
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table | AnchorType.SolidSide, 2, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(240, 190, 70), CreateMapEntryName());
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) {
            return true;
        }

        public override bool RightClick(int i, int j) {
            Player player = Main.LocalPlayer;
            if (!player.HasItem(ModContent.ItemType<AurelionRelic>())) {
                Main.NewText(this.GetLocalization("AltarMissingRelic").Value, 240, 190, 70);
                return true;
            }

            if (NPC.AnyNPCs(ModContent.NPCType<Aurelion>())) {
                return true;
            }

            SoundEngine.PlaySound(SoundID.Roar, new Vector2(i * 16, j * 16));
            int type = ModContent.NPCType<Aurelion>();
            if (Main.netMode != NetmodeID.MultiplayerClient) {
                NPC.SpawnOnPlayer(player.whoAmI, type);
            }
            else {
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }

            return true;
        }
    }
}
