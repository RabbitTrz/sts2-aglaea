using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MoeNegiMod.Aglaea.Commands;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 史诗终结：移除自身所有 power（含负面），生命值降低至 1，
/// 造成等同于目标最大生命值的伤害。升级：保留。
/// </summary>
public class AglaeaEpicFinale() : AglaeaCard(5,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }

        var player = cardPlay.Player;
        var creature = player.Creature;

        // 先走统一的退出入口，让静息蓄势/金丝成障等退出效果结算。
        if (creature.GetPower<SupremePosePower>() != null)
        {
            await SupremePoseCmd.Exit(choiceContext, player, this);
        }

        // 移除自身全部 power（包括负面）。
        foreach (var power in creature.Powers.ToList())
        {
            await PowerCmd.Remove(power);
        }

        creature.SetCurrentHpInternal(1);

        await DamageCmd.Attack(target.MaxHp)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
