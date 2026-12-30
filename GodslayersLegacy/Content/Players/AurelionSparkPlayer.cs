using GodslayersLegacy.Content.Items;
using GodslayersLegacy.Systems;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace GodslayersLegacy.Content.Players
{
    public class AurelionSparkPlayer : ModPlayer
    {
        private int cooldown;

        public override void ProcessTriggers(TriggersSet triggersSet) {
            if (cooldown > 0) {
                cooldown--;
            }

            bool equipped = false;
            for (int i = 0; i < Player.armor.Length; i++) {
                if (Player.armor[i].type == ModContent.ItemType<AurelionSpark>()) {
                    equipped = true;
                    break;
                }
            }

            if (!equipped || cooldown > 0 || !GodslayersLegacySystem.SparkKey.JustPressed) {
                return;
            }

            Player.velocity.X += Player.direction * 14f;
            Player.immune = true;
            Player.immuneTime = 30;
            cooldown = 600;
        }
    }
}
