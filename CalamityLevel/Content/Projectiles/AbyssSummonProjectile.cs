using CalamityLevel.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Projectiles;

public class AbyssSummonProjectile : ModProjectile
{
    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.WoodenArrowFriendly}";

    public override void SetDefaults()
    {
        Projectile.width = 30;
        Projectile.height = 30;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 60;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead)
        {
            Projectile.Kill();
            return;
        }

        Projectile.Center = player.Center;
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }

        if (!NPC.AnyNPCs(ModContent.NPCType<AbyssWarden>()))
        {
            int slot = NPC.NewNPC(
                Projectile.GetSource_FromThis(),
                (int)player.Center.X,
                (int)player.Center.Y - 80,
                ModContent.NPCType<AbyssWarden>());

            if (Main.netMode == NetmodeID.Server && slot < Main.maxNPCs)
            {
                NetMessage.SendData(MessageID.SyncNPC, number: slot);
            }
        }

        Projectile.Kill();
    }
}
