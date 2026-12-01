using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Commands;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 诛线：造成 20 点伤害。若本牌击杀目标，使衣匠的最大生命值永久提升 1 点（升级 2 点）。
/// 击杀通过「诛线记录」遗物跨战斗累计。
/// </summary>
public class AglaeaExecuteThread() : AglaeaCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(20, ValueProp.Move),
        new PowerVar<TailorMaxHpBonusPower>("Bonus", 1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<TailorMaxHpBonusPower>(),
        TipTailor
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }

        bool wasAlive = target.IsAlive;
        await CommonActions.CardAttack(this, cardPlay).Execute(choiceContext);

        if (!wasAlive || !target.IsDead)
        {
            return;
        }

        int bonus = DynamicVars["Bonus"].IntValue;

        // 跨战斗记录。
        await TailorCmd.RecordExecution(choiceContext, cardPlay.Player, this, bonus);

        // 本场立即生效：已在场衣匠 + 后续召唤的衣匠。
        foreach (var tailor in TailorCmd.AliveTailors(cardPlay.Player))
        {
            await CreatureCmd.GainMaxHp(tailor, bonus);
        }

        await PowerCmd.Apply<TailorMaxHpBonusPower>(
            choiceContext, cardPlay.Player.Creature, bonus, cardPlay.Player.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Bonus"].UpgradeValueBy(1m);
    }
}
