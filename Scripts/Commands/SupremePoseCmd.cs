using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Powers;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Commands;

/// <summary>
/// “退出至高之姿”的统一入口：移除所有层数、清空金丝，并通知退出监听者
/// （静息蓄势、金丝成障等）。
/// </summary>
public static class SupremePoseCmd
{
    public static async Task<int> Exit(
        PlayerChoiceContext choiceContext, Player player, AbstractModel? source)
    {
        var creature = player.Creature;
        var pose = creature.GetPower<SupremePosePower>();
        if (pose == null)
        {
            return 0;
        }

        int removed = pose.Amount;

        // 先移除金丝：金丝成障按实际移除层数给格挡。
        int goldRemoved = await GoldenThreadCmd.RemoveAll(choiceContext, player, source);

        await PowerCmd.Remove<SupremePosePower>(creature);

        if (removed > 0)
        {
            foreach (var listener in creature.Powers.OfType<ISupremePoseExitListener>().ToList())
            {
                await listener.OnSupremePoseExited(choiceContext, player, removed, goldRemoved);
            }
        }

        return removed;
    }

    /// <summary>旧接口别名，保留给尚未改写的卡牌。</summary>
    public static Task<int> RemoveAllDirectly(
        PlayerChoiceContext choiceContext, Player player, AbstractModel? source)
        => Exit(choiceContext, player, source);
}
