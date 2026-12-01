using MegaCrit.Sts2.Core.Entities.Relics;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 黄金手链（初始遗物）：战斗开始时获得 2 点能量；每获得 12 点能量，获得 1 层至高之姿。
/// </summary>
public class AglaeaToy : AglaeaEnergyBracelet
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override int CombatStartEnergy => 1;

    protected override int EnergyPerTrigger => 12;

    protected override int PosePerTrigger => 1;
}
