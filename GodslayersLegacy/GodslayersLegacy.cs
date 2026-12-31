using Terraria.ModLoader;

namespace GodslayersLegacy
{
    public class GodslayersLegacy : Mod
    {
        public static ModKeybind SparkKey { get; private set; }

        public override void Load() {
            SparkKey = KeybindLoader.RegisterKeybind(this, "GodSpark", "P");
        }
    }
}
