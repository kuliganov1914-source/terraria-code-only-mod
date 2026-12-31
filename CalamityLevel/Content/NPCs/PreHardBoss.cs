using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityLevel.Content.NPCs;

public abstract class PreHardBoss : ModNPC
{
    protected abstract int TextureNpcId { get; }
    protected abstract int BossProjectileId { get; }
    protected abstract int MaxLife { get; }
    protected abstract int BossDamage { get; }
    protected abstract int BossDefense { get; }
    protected abstract int BossValueGold { get; }

    protected virtual int BossWidth => 100;
    protected virtual int BossHeight => 100;
    protected virtual int ShotInterval => 80;
    protected virtual int EnragedShotInterval => 55;
    protected virtual int Shots => 6;
    protected virtual int EnragedShots => 10;
    protected virtual float ShotSpeed => 9f;

    public override string Texture => $"Terraria/Images/NPC_{TextureNpcId}";

    public override void SetDefaults()
    {
        NPC.width = BossWidth;
        NPC.height = BossHeight;
        NPC.damage = BossDamage;
        NPC.defense = BossDefense;
        NPC.lifeMax = MaxLife;
        NPC.knockBackResist = 0f;
        NPC.noTileCollide = true;
        NPC.noGravity = true;
        NPC.boss = true;
        NPC.lavaImmune = true;
        NPC.npcSlots = 10f;
        NPC.value = Item.buyPrice(gold: BossValueGold);
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.aiStyle = -1;
    }

    public override void AI()
    {
        if (!NPC.HasValidTarget)
        {
            NPC.TargetClosest();
            return;
        }

        Player target = Main.player[NPC.target];
        if (!target.active || target.dead)
        {
            NPC.TargetClosest();
            return;
        }

        bool enraged = NPC.life < NPC.lifeMax / 2;
        float moveSpeed = enraged ? 5f : 3.5f;
        NPC.ai[0]++;

        Vector2 toTarget = target.Center - NPC.Center;
        float distance = toTarget.Length();
        Vector2 direction = distance > 0f ? toTarget / distance : Vector2.Zero;

        if (NPC.ai[1] > 0f)
        {
            NPC.ai[1]--;
            NPC.velocity = direction * (enraged ? 18f : 14f);
        }
        else
        {
            if (distance > 220f)
            {
                NPC.velocity += direction * (enraged ? 0.16f : 0.11f);
            }
            else if (distance < 140f)
            {
                NPC.velocity -= direction * 0.08f;
            }
            else
            {
                NPC.velocity += direction.RotatedBy(MathHelper.PiOver2) * 0.06f;
            }

            NPC.velocity *= 0.94f;
            if (NPC.velocity.Length() > moveSpeed)
            {
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * moveSpeed;
            }

            if (NPC.ai[0] % 300f == 0f)
            {
                NPC.ai[1] = enraged ? 24f : 18f;
                NPC.netUpdate = true;
            }
        }

        NPC.position.X = MathHelper.Clamp(NPC.position.X, 0, Main.maxTilesX * 16 - NPC.width);
        NPC.position.Y = MathHelper.Clamp(NPC.position.Y, 0, Main.maxTilesY * 16 - NPC.height);
        NPC.rotation = NPC.velocity.X * 0.02f;
        NPC.direction = NPC.velocity.X < 0f ? -1 : 1;

        int shotInterval = enraged ? EnragedShotInterval : ShotInterval;
        if (NPC.ai[0] % shotInterval == 0f && Main.netMode != NetmodeID.MultiplayerClient)
        {
            int shots = enraged ? EnragedShots : Shots;
            for (int i = 0; i < shots; i++)
            {
                Vector2 shotVelocity = direction.RotatedBy(MathHelper.TwoPi * i / shots) * ShotSpeed;
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    shotVelocity,
                    BossProjectileId,
                    NPC.damage / 2,
                    1f,
                    Main.myPlayer);
            }
        }
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
    {
        ApplyDebuffs(target);
    }

    protected virtual void ApplyDebuffs(Player target)
    {
    }
}
