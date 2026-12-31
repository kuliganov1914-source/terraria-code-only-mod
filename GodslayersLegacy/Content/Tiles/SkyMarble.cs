using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Tiles
{
    public class SkyMarble : ModTile
    {
        public override void SetStaticDefaults() {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            AddMapEntry(new Color(190, 205, 220), CreateMapEntryName());
            DustType = DustID.Stone;
            HitSound = SoundID.Tink;
        }
    }
}
