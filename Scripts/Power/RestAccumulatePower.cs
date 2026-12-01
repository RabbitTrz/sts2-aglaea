using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 静息蓄势：退出至高之姿时，每移除 1 层获得 1 点力量与 1 点敏捷。
/// Amount = 每层换算的点数（升级后为 2）。
/// </summary>
public sealed class RestAccumulatePower : AglaeaPower, ISupremePoseExitListener
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SupremePosePower>(),
        HoverTipFactory.FromPower<GoldenThreadPower>(),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnSupremePoseExited(
        PlayerChoiceContext choiceContext, Player player, int poseStacks, int goldStacks)
    {
        if (Amount <= 0 || poseStacks <= 0)
        {
            return;
        }

        int value = (int)(Amount * poseStacks);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, value, Owner, null);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, value, Owner, null);
    }
}
