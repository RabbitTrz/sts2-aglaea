using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Commands;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 命定共舞：造成 10 点伤害。若处于至高之姿，造成 2 倍伤害（升级 3 倍），随后退出至高之姿。
/// </summary>
public class AglaeaDestinedDance() : AglaeaCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(10m),
        new ExtraDamageVar(10m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            static (card, _) => GetPoseMultiplier(card)),
        new DynamicVar("Multiplier", 2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        .. TipPose
    ];

    private static decimal GetPoseMultiplier(CardModel card)
    {
        var creature = card.Owner?.Creature;
        if (creature == null)
        {
            return 0m;
        }

        var pose = creature.GetPower<SupremePosePower>();
        if (pose == null || pose.Amount <= 0)
        {
            return 0m;
        }

        return card.IsUpgraded ? 2m : 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }

        var player = cardPlay.Player;
        var pose = player.Creature.GetPower<SupremePosePower>();
        bool inPose = pose != null && pose.Amount > 0;

        decimal damage = DynamicVars["CalculationBase"].BaseValue
            + DynamicVars["ExtraDamage"].BaseValue * GetPoseMultiplier(this);

        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (inPose)
        {
            await SupremePoseCmd.Exit(choiceContext, player, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}
