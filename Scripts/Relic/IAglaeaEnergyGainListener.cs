using MegaCrit.Sts2.Core.Entities.Players;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>遗物监听“获得能量”：由 EnergyEventsPatch 在 PlayerCombatState.Energy 正变化时调用。</summary>
public interface IAglaeaEnergyGainListener
{
    void OnEnergyGained(Player player, int amount);
}
