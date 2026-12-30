using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Tiles
{
    public class SolariteOre : ModTile
    {
        public override void SetStaticDefaults() {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            AddMapEntry(new Color(240, 190, 70), CreateMapEntryName());
            DustType = DustID.Gold;
            HitSound = SoundID.Tink;
        }
    }
}
