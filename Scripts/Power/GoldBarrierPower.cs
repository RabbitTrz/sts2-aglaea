using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 金丝成障：金丝被移除时，按移除的层数 × Amount 获得格挡。
/// Amount = 1（基础）/ 2（升级）。
/// </summary>
public sealed class GoldBarrierPower : AglaeaPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<GoldenThreadPower>()
    ];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnGoldRemoved(PlayerChoiceContext choiceContext, int removed)
    {
        if (removed <= 0 || Amount <= 0)
        {
            return;
        }

        await CreatureCmd.GainBlock(
            Owner, removed * Amount, ValueProp.Move, null, fast: true);
    }
}
