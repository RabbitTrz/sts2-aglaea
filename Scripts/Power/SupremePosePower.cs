using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Character;
using MoeNegiMod.Aglaea.Commands;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 至高之姿（玩家身上的 Buff，Counter 叠层）：
/// 层数 > 0 时，自己每打出 1 张攻击牌：抽 1 张牌，并获得 1 层金丝；
/// 衣匠攻击不扣除生命值（由 TailorCmd 读取本 power 判断）。
/// 每回合开始时失去 1 层；层数归 0 时移除所有金丝。
/// </summary>
public sealed class SupremePosePower : AglaeaPower
{
    /// <summary>角色身上的环状形态特效（进入至高之姿时挂上、失去时移除）。</summary>
    private Node2D? _vfx;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<GoldenThreadPower>()
    ];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        _vfx = AglaeaVfx.AttachFormVfx(Owner, AglaeaVfx.SupremePoseAuraScenePath);
        MainFile.Logger.Info(
            $"[Aglaea] 至高之姿获得：{Amount} 层（回合 {Owner.Player?.PlayerCombatState?.TurnNumber}）");
        return Task.CompletedTask;
    }

    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power == this && amount > 0m)
        {
            MainFile.Logger.Info(
                $"[Aglaea] 至高之姿叠层：+{amount} -> {Amount}（回合 {Owner.Player?.PlayerCombatState?.TurnNumber}）");
        }
        return Task.CompletedTask;
    }

    // 每打出 1 张自己的攻击牌：抽 1 张牌 → 获得 1 层金丝。不再消耗至高之姿层数。
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack)
        {
            return;
        }

        if (cardPlay.Card.Owner?.Creature != Owner)
        {
            return;
        }

        if (Amount <= 0)
        {
            return;
        }

        var player = Owner.Player;
        if (player == null)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, 1, player);
        await PowerCmd.Apply<GoldenThreadPower>(
            choiceContext, Owner, 1, Owner, cardPlay.Card);
    }

    // 玩家回合开始：失去 1 层。蓄势绵延在场时跳过。
    //
    // 时点放在 BeforeHandDraw：它早于本回合的抽牌，也早于所有“抽到自动打出”的效果。
    // 原先放在 AfterPlayerTurnStartEarly 时，开局抽牌阶段自动打出的【苦难织者】等
    // 会先给至高之姿，随后同一个 Early 钩子立刻把它衰减掉，表现为偶发的“刚开始就结束”。
    // 攻击、药水、遗物等其它时点给的至高之姿都在抽牌之后，不受影响。
    public override async Task BeforeHandDraw(
        Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player || !Owner.IsAlive)
        {
            return;
        }

        if (Owner.GetPower<EndlessChargePower>() != null)
        {
            return;
        }

        if (Amount <= 0)
        {
            return;
        }

        int turn = player.PlayerCombatState?.TurnNumber ?? -1;

        if (Amount <= 1)
        {
            MainFile.Logger.Info($"[Aglaea] 至高之姿回合衰减：{Amount} -> 0（回合 {turn}）");
            await SupremePoseCmd.Exit(choiceContext, player, null);
        }
        else
        {
            MainFile.Logger.Info($"[Aglaea] 至高之姿回合衰减：{Amount} -> {Amount - 1}（回合 {turn}）");
            SetAmount(Amount - 1);
        }
    }

    // 至高之姿被移除（任何方式）时：撤掉环状特效，并清空金丝。
    // “退出”路径（SupremePoseCmd.Exit）会先移走金丝；这里只是兜底。
    public override async Task AfterRemoved(Creature oldOwner)
    {
        _vfx?.QueueFree();
        _vfx = null;

        await GoldenThreadCmd.RemoveAllSilent(oldOwner);
    }
}
