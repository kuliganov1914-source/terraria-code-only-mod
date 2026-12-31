using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace GodslayersLegacy.Systems
{
    public class GodSparkInterface : ModSystem
    {
        public override void PostDrawInterface(SpriteBatch spriteBatch) {
            if (Main.netMode == NetmodeID.Server || !Main.playerInventory) {
                return;
            }

            GodSparkPlayer sparkPlayer = Main.LocalPlayer.GetModPlayer<GodSparkPlayer>();
            if (sparkPlayer.Spark <= 0) {
                return;
            }

            Texture2D texture = ModContent.Request<Texture2D>($"GodslayersLegacy/Content/Items/Spark{sparkPlayer.Spark - 1}").Value;
            spriteBatch.Draw(texture, new Rectangle(20, 20, 48, 48), Color.White);
            if (sparkPlayer.Cooldown > 0) {
                string cooldown = ((sparkPlayer.Cooldown + 59) / 60).ToString();
                Utils.DrawBorderString(spriteBatch, cooldown, new Vector2(74, 34), Color.White);
            }
        }
    }
}
