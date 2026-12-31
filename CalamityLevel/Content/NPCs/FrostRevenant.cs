using CalamityLevel.Content.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityLevel.Content.NPCs;

public class FrostRevenant : PreHardBoss
{
    public override LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), () => "Frost Revenant");

    protected override int TextureNpcId => NPCID.Flocko;
    protected override int BossProjectileId => ProjectileID.EyeFire;
    protected override int MaxLife => 5000;
    protected override int BossDamage => 55;
    protected override int BossDefense => 15;
    protected override int BossValueGold => 12;
    protected override int ShotInterval => 75;
    protected override int EnragedShotInterval => 50;
    protected override int Shots => 6;
    protected override int EnragedShots => 10;
    protected override float ShotSpeed => 10f;

    protected override void ApplyDebuffs(Player target)
    {
        target.AddBuff(BuffID.Frostburn, 360);
        target.AddBuff(BuffID.Chilled, 360);
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrostStaff>()));
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrostCore>(), 4));
    }
}
