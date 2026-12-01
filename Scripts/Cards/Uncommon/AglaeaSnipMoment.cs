using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 裁断之时：给予间隙织线；若目标已有间隙织线，额外给予 1 层虚弱（升级 2）。
/// 获得 12 点格挡（升级 15）。
/// </summary>
public class AglaeaSnipMoment() : AglaeaCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(12, ValueProp.Move),
        new PowerVar<WeakPower>("Weak", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeaveLinePower>(),
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target != null)
        {
            bool alreadyMarked = target.GetPower<WeaveLinePower>() != null;

            await PowerCmd.Apply<WeaveLinePower>(
                choiceContext, target, 1, cardPlay.Player.Creature, this);

            if (alreadyMarked)
            {
                await PowerCmd.Apply<WeakPower>(
                    choiceContext, target, DynamicVars["Weak"].IntValue,
                    cardPlay.Player.Creature, this);
            }
        }

        await CreatureCmd.GainBlock(
            cardPlay.Player.Creature, DynamicVars.Block.IntValue, ValueProp.Move, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["Weak"].UpgradeValueBy(1m);
    }
}
