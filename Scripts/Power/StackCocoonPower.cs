using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Cards;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 叠茧：下一次打出若虫时，获得 Amount 点格挡，然后移除自身。
/// 多张叠茧叠加到同一次若虫。
/// </summary>
public sealed class StackCocoonPower : AglaeaPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<AglaeaChrysalis>()
    ];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is not AglaeaChrysalis)
        {
            return;
        }

        if (cardPlay.Card.Owner?.Creature != Owner)
        {
            return;
        }

        int block = Amount;
        await PowerCmd.Remove(this);
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Move, null, fast: true);
    }
}
