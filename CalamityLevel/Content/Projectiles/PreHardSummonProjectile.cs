using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityLevel.Content.Projectiles;

public class PreHardSummonProjectile : ModProjectile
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

        int bossType = (int)Projectile.ai[0];
        if (bossType > 0 && !NPC.AnyNPCs(bossType))
        {
            int slot = NPC.NewNPC(
                Projectile.GetSource_FromThis(),
                (int)player.Center.X,
                (int)player.Center.Y - 80,
                bossType);

            if (Main.netMode == NetmodeID.Server && slot < Main.maxNPCs)
            {
                NetMessage.SendData(MessageID.SyncNPC, number: slot);
            }
        }

        Projectile.Kill();
    }
}
