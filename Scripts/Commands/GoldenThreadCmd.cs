using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Powers;
using System;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Commands;

/// <summary>
/// 金丝的移除入口。所有“金丝被移除”都走这里，才能让「金丝成障」按实际移除层数给格挡。
/// </summary>
public static class GoldenThreadCmd
{
    public static async Task<int> RemoveAll(
        PlayerChoiceContext choiceContext, Player player, AbstractModel? source)
    {
        var golden = player.Creature.GetPower<GoldenThreadPower>();
        if (golden == null)
        {
            return 0;
        }

        int removed = golden.Amount;
        if (removed <= 0)
        {
            await PowerCmd.Remove(golden);
            return 0;
        }

        await PowerCmd.Remove(golden);
        await NotifyBarrier(choiceContext, player, removed);
        return removed;
    }

    /// <summary>静默移除（至高之姿被外部效果直接移除时的兜底，不触发金丝成障）。</summary>
    public static async Task RemoveAllSilent(Creature owner)
    {
        var golden = owner.GetPower<GoldenThreadPower>();
        if (golden != null)
        {
            await PowerCmd.Remove(golden);
        }
    }

    public static async Task<int> Remove(
        PlayerChoiceContext choiceContext, Player player, int amount, AbstractModel? source)
    {
        if (amount <= 0)
        {
            return 0;
        }

        var golden = player.Creature.GetPower<GoldenThreadPower>();
        if (golden == null)
        {
            return 0;
        }

        int removed = Math.Min(amount, golden.Amount);
        if (removed <= 0)
        {
            return 0;
        }

        if (removed >= golden.Amount)
        {
            await PowerCmd.Remove(golden);
        }
        else
        {
            await PowerCmd.ModifyAmount(
                choiceContext, golden, -removed, player.Creature, source as CardModel, true);
        }

        await NotifyBarrier(choiceContext, player, removed);
        return removed;
    }

    private static async Task NotifyBarrier(PlayerChoiceContext choiceContext, Player player, int removed)
    {
        var barrier = player.Creature.GetPower<GoldBarrierPower>();
        if (barrier != null)
        {
            await barrier.OnGoldRemoved(choiceContext, removed);
        }
    }
}
