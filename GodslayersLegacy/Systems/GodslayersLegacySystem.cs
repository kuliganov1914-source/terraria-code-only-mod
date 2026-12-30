using Terraria.ModLoader;

namespace GodslayersLegacy.Systems
{
    public class GodslayersLegacySystem : ModSystem
    {
        internal static ModKeybind SparkKey { get; private set; }

        public override void Load() {
            SparkKey = KeybindLoader.RegisterKeybind(Mod, "ActivateSpark", "R");
        }

        public override void Unload() {
            SolarRender.Unload();
            SparkKey = null;
        }
    }
}
