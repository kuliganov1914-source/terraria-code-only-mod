using CalamityLevel.Content.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.NPCs;

public class CinderImp : PreHardBoss
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Cinder Imp");

    protected override int TextureNpcId => NPCID.Demon;
    protected override int BossProjectileId => ProjectileID.CursedFlameHostile;
    protected override int MaxLife => 2500;
    protected override int BossDamage => 35;
    protected override int BossDefense => 8;
    protected override int BossValueGold => 5;
    protected override int BossWidth => 80;
    protected override int BossHeight => 80;
    protected override int ShotInterval => 90;
    protected override int EnragedShotInterval => 65;
    protected override int Shots => 4;
    protected override int EnragedShots => 8;
    protected override float ShotSpeed => 8f;

    protected override void ApplyDebuffs(Player target)
    {
        target.AddBuff(BuffID.OnFire, 300);
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CinderBlade>()));
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CinderEmber>(), 4));
    }
}
