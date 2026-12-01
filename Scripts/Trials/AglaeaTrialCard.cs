using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MoeNegiMod.Aglaea.Cards;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Trials;

/// <summary>
/// 逐火的试炼卡基类：0 费 token 能力牌，打出后应用对应的试炼能力。
/// </summary>
[Pool(typeof(TokenCardPool))]
public abstract class AglaeaTrialCard : AglaeaCard
{
    protected AglaeaTrialCard() : base(0, CardType.Power, CardRarity.Token, TargetType.Self)
    {
    }

    protected async Task ApplyTrial<T>(PlayerChoiceContext choiceContext, CardPlay cardPlay, decimal amount)
        where T : PowerModel
    {
        await PowerCmd.Apply<T>(
            choiceContext, cardPlay.Player.Creature, amount, cardPlay.Player.Creature, this);
    }
}
