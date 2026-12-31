using Terraria;
using Terraria.ModLoader;

namespace GodslayersLegacy.Systems
{
    public class GodslayersLegacySystem : ModSystem
    {
        internal static ModKeybind SparkKey { get; private set; }

        public override void Load() {
            SparkKey = KeybindLoader.RegisterKeybind(Mod, "ActivateSpark", "R");
        }

        public override void OnModLoad() {
            if (Main.dedServ) {
                return;
            }

            Main.QueueMainThreadAction(() => {
                _ = PixelArtRuntime.Aurelion;
                _ = PixelArtRuntime.SolarSpear;
                _ = PixelArtRuntime.PyroBolt;
                _ = PixelArtRuntime.Explosion;
                _ = PixelArtRuntime.Particle;
            });
        }

        public override void Unload() {
            SparkKey = null;
            PixelArtRuntime.Unload();
        }
    }
}
