using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.ValueProps;
using System.Threading.Tasks;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 金血浇铸：每回合第一次失去能量时，失去 1 点生命，并恢复本次失去的能量。
/// “失去能量”包含出牌耗能与其它明确扣能效果（由 EnergyEventsPatch 观察 Energy setter 得到）。
/// </summary>
public sealed class GiltBloodForgePower : AglaeaPower
{
    private bool _usedThisTurn;

    private bool _resolving;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterApplied(MegaCrit.Sts2.Core.Entities.Creatures.Creature? applier, MegaCrit.Sts2.Core.Models.CardModel? cardSource)
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            _usedThisTurn = false;
        }

        return Task.CompletedTask;
    }

    /// <summary>由 EnergyEventsPatch 在能量实际减少后调用。amount 为正的失去量。</summary>
    internal void OnEnergyLost(int amount)
    {
        if (amount <= 0 || _usedThisTurn || _resolving)
        {
            return;
        }

        var player = Owner.Player;
        if (player == null || !Owner.IsAlive || !CombatManager.Instance.IsInProgress || CombatManager.Instance.IsOverOrEnding)
        {
            return;
        }

        _usedThisTurn = true;
        TaskHelper.RunSafely(Resolve(player, amount));
    }

    private async Task Resolve(Player player, int lostEnergy)
    {
        _resolving = true;
        try
        {
            // 与原版 Ironclad 的失血牌（Offering / Bloodletting / Hemokinesis）一致：
            // 不格挡、不吃力量/虚弱等倍率。
            await CreatureCmd.Damage(
                new ThrowingPlayerChoiceContext(), Owner, 1,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, null);

            if (Owner.IsAlive && CombatManager.Instance.IsInProgress && !CombatManager.Instance.IsOverOrEnding)
            {
                await PlayerCmd.GainEnergy(lostEnergy, player);
            }
        }
        catch (System.Exception ex)
        {
            MainFile.Logger.Warn($"[Aglaea] 金血浇铸结算失败：{ex.Message}");
        }
        finally
        {
            _resolving = false;
        }
    }
}
