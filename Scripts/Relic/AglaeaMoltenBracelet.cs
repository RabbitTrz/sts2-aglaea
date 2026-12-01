using MegaCrit.Sts2.Core.Entities.Relics;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 熔光手链（欧洛巴斯之触升级后的初始遗物）：
/// 战斗开始时获得 3 点能量；每获得 10 点能量，获得 2 层至高之姿。
/// </summary>
public class AglaeaMoltenBracelet : AglaeaEnergyBracelet
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override int CombatStartEnergy => 2;

    protected override int EnergyPerTrigger => 10;

    protected override int PosePerTrigger => 1;
}
