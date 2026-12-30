using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Aetherforge.Content.Items
{
    public class RiftCore : ModItem
    {
        public override void SetDefaults() {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.defense = 8;
            Item.value = Terraria.Item.sellPrice(gold: 15);
            Item.rare = ItemRarityID.Purple;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) {
            player.GetDamage(DamageClass.Summon) += 0.15f;
            player.maxMinions += 1;
            player.endurance += 0.05f;

            if (Main.rand.NextBool(8)) {
                Vector2 offset = new Vector2(Main.rand.NextFloat(-24f, 24f), Main.rand.NextFloat(-32f, 8f));
                Dust dust = Dust.NewDustPerfect(player.Center + offset, DustID.TintableDustLighted, Vector2.Zero, 0, new Color(180, 80, 255), 1.2f);
                dust.noGravity = true;
            }
        }
    }
}
