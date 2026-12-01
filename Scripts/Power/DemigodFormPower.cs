using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Commands;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 半神形态：自己每攻击 1 次获得 1 层神性。
/// 衣匠攻击时消耗全部神性，额外攻击（层数-1）次；触发的那次普通攻击本身已经计入总次数。
/// </summary>
public sealed class DemigodFormPower : AglaeaPower, ITailorAttackListener
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DivinityPower>(),
        HoverTipFactory.FromPower<TailorSwarmPower>()
    ];

    private const int TailorAttackDamage = 3;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // 角色每攻击一次 +1 神性（多段攻击每段计一次）。
    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || !props.IsPoweredAttack())
        {
            return;
        }

        await PowerCmd.Apply<DivinityPower>(choiceContext, Owner, 1, Owner, cardSource);
    }

    public async Task BeforeTailorAttack(
        PlayerChoiceContext choiceContext, Player player, Creature tailor, Creature target)
    {
        if (_consuming || player == null)
        {
            return;
        }

        var divinity = player.Creature.GetPower<DivinityPower>();
        if (divinity == null || divinity.Amount <= 0)
        {
            return;
        }

        _consuming = true;
        int stacks = divinity.Amount;
        divinity.SetAmount(0);

        // 总次数 = 神性层数；当前这次普通攻击已经是一击，所以额外攻击 = 层数 - 1。
        int extra = stacks - 1;
        try
        {
            for (int i = 0; i < extra; i++)
            {
                await TailorCmd.AttackWith(choiceContext, player, tailor, TailorAttackDamage, extraAttack: true);
            }
        }
        finally
        {
            _consuming = false;
        }
    }

    public Task AfterTailorAttack(
        PlayerChoiceContext choiceContext, Player player, Creature tailor, Creature target, int damage)
    {
        return Task.CompletedTask;
    }

    private bool _consuming;
}
