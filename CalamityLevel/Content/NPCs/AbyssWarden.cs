using CalamityLevel.Content.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.NPCs;

public class AbyssWarden : PreHardBoss
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Abyss Warden");

    protected override int TextureNpcId => NPCID.DukeFishron;
    protected override int BossProjectileId => ProjectileID.CursedFlameHostile;
    protected override int MaxLife => 9000;
    protected override int BossDamage => 70;
    protected override int BossDefense => 22;
    protected override int BossValueGold => 20;
    protected override int BossWidth => 120;
    protected override int BossHeight => 120;
    protected override int ShotInterval => 65;
    protected override int EnragedShotInterval => 45;
    protected override int Shots => 8;
    protected override int EnragedShots => 12;
    protected override float ShotSpeed => 10f;

    protected override void ApplyDebuffs(Player target)
    {
        target.AddBuff(BuffID.Poisoned, 360);
        target.AddBuff(BuffID.CursedInferno, 360);
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssBlade>()));
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssCore>(), 4));
    }
}
