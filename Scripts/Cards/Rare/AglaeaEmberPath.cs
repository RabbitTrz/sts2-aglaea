using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MoeNegiMod.Aglaea.Trials;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 逐火之路：每回合开始时三选一，自动打出对应的逐火试炼。
/// </summary>
public class AglaeaEmberPath() : AglaeaCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // v0.2.0 平衡调整：升级不再给升级试炼，而是打出时立刻多选一次。
        await PowerCmd.Apply<EmberPathTrialPower>(
            choiceContext, cardPlay.Player.Creature, 1,
            cardPlay.Player.Creature, this);

        if (IsUpgraded)
        {
            await AglaeaTrialHelper.OfferChoice(
                choiceContext, cardPlay.Player, upgraded: false, allowTrueSelf: true);
        }
    }

    protected override void OnUpgrade()
    {
    }
}
