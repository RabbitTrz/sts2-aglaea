using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 蓄势绵延：每回合开始时失去 2 点能量；至高之姿不会在回合开始时被消耗。
/// 至高之姿的回合衰减在 SupremePosePower 中检查本能力是否存在。
/// </summary>
public sealed class EndlessChargePower : AglaeaPower
{
    private const int EnergyLossPerTurn = 2;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<SupremePosePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(EnergyLossPerTurn)
    ];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        Flash();
        await PlayerCmd.LoseEnergy(EnergyLossPerTurn, player);
    }
}
