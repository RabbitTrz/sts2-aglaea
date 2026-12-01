using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Commands;
using MoeNegiMod.Aglaea.Monsters;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Trials;

/// <summary>浪漫的试炼：每回合开始获得能量。</summary>
public sealed class RomanceTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            await PlayerCmd.GainEnergy(Amount, player);
        }
    }
}

/// <summary>门径的试炼：召唤额外 1 次，召唤的衣匠生命值降为最大生命值的一半。</summary>
public sealed class PathwayTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}

/// <summary>纷争的试炼：每回合开始给所有敌人易伤。</summary>
public sealed class StrifeTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || player.Creature.CombatState == null)
        {
            return;
        }

        foreach (var enemy in player.Creature.CombatState.Enemies.Where(e => e.IsAlive).ToList())
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext, enemy, Amount, Owner, null);
        }
    }
}

/// <summary>死生的试炼：每回合开始自身获得 2 层灾厄。</summary>
public sealed class LifeDeathTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            await PowerCmd.Apply<DoomPower>(choiceContext, Owner, Amount, Owner, null);
        }
    }
}

/// <summary>理性的试炼：所有自己的卡牌耗能 +1，并获得重放。</summary>
public sealed class ReasonTrialPower : AglaeaPower
{
    /// <summary>每张牌已获得的理性重放层数（能力叠层时只补差额）。</summary>
    private readonly Dictionary<CardModel, int> _replayApplied = new();

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool TryModifyEnergyCostInCombat(
        CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner == Owner.Player && originalCost >= 0m)
        {
            modifiedCost = originalCost + 1m;
            return true;
        }
        return false;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.Player?.PlayerCombatState == null)
        {
            return Task.CompletedTask;
        }

        foreach (var card in Owner.Player.PlayerCombatState.AllCards.ToList())
        {
            ApplyReplay(card);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.Owner == Owner.Player)
        {
            ApplyReplay(card);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card.Owner == Owner.Player)
        {
            ApplyReplay(card);
        }
        return Task.CompletedTask;
    }

    private void ApplyReplay(CardModel card)
    {
        if (card.Owner != Owner.Player)
        {
            return;
        }

        int amount = (int)Amount;
        if (amount <= 0)
        {
            return;
        }

        _replayApplied.TryGetValue(card, out int applied);
        int delta = amount - applied;
        if (delta <= 0)
        {
            return;
        }

        card.BaseReplayCount += delta;
        _replayApplied[card] = amount;
    }
}

/// <summary>天空的试炼：每次失去生命时恢复生命。</summary>
public sealed class SkyTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        // 只在失去生命后仍然存活时治疗：避免把致命伤害「奶」回来。
        if (creature == Owner && delta < 0m && Owner.IsAlive)
        {
            await CreatureCmd.Heal(Owner, Amount);
        }
    }
}

/// <summary>诡计的试炼：每回合开始抽牌并随机弃 1 张。</summary>
public sealed class TrickeryTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, Amount, player);
        var hand = CardPile.GetCards(player, PileType.Hand).ToList();
        if (hand.Count == 0)
        {
            return;
        }

        var discard = player.RunState.Rng.CombatCardSelection.NextItem(hand);
        if (discard != null)
        {
            await CardCmd.Discard(choiceContext, discard);
        }
    }
}

/// <summary>负世的试炼：任何单位死亡时获得力量与敏捷（并禁止召唤）。</summary>
public sealed class WorldBearingTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || !Owner.IsAlive || creature == Owner)
        {
            return;
        }

        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, Amount, Owner, null);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, Amount, Owner, null);
    }
}

/// <summary>律法的试炼：本场降级所有卡牌；每回合前 Amount 张牌永久升级。</summary>
public sealed class LawTrialPower : AglaeaPower
{
    private int _upgradesThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            _upgradesThisTurn = 0;
        }
        return Task.CompletedTask;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.Player?.PlayerCombatState != null)
        {
            foreach (var card in Owner.Player.PlayerCombatState.AllCards.ToList())
            {
                Downgrade(card);
            }
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.Owner == Owner.Player)
        {
            Downgrade(card);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card.Owner == Owner.Player)
        {
            Downgrade(card);
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player || _upgradesThisTurn >= (int)Amount)
        {
            return;
        }

        _upgradesThisTurn++;

        var deckCard = cardPlay.Card.DeckVersion;
        if (deckCard == null)
        {
            return;
        }

        if (deckCard.IsUpgradable)
        {
            CardCmd.Upgrade(deckCard);
        }

        if (Owner.Player?.PlayerCombatState == null)
        {
            return;
        }

        foreach (var card in Owner.Player.PlayerCombatState.AllCards.ToList())
        {
            if (card.DeckVersion == deckCard && card.IsUpgradable)
            {
                CardCmd.Upgrade(card);
            }
        }
    }

    private static void Downgrade(CardModel card)
    {
        while (card.CurrentUpgradeLevel > 0)
        {
            CardCmd.Downgrade(card);
        }
    }
}

/// <summary>海洋的试炼：所有卡牌获得虚无；每回合从消耗堆随机回手。</summary>
public sealed class OceanTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords)
    {
        if (card.Owner != Owner.Player)
        {
            return false;
        }
        return keywords.Add(CardKeyword.Ethereal);
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InvokeKeywordsChanged();
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        InvokeKeywordsChanged(oldOwner);
        return Task.CompletedTask;
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.Owner == Owner.Player)
        {
            card.InvokeKeywordsChanged();
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card.Owner == Owner.Player)
        {
            card.InvokeKeywordsChanged();
        }
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        var exhaust = CardPile.GetCards(player, PileType.Exhaust).ToList();
        int count = System.Math.Min((int)Amount, exhaust.Count);
        for (int i = 0; i < count; i++)
        {
            var card = player.RunState.Rng.CombatCardSelection.NextItem(exhaust);
            if (card == null)
            {
                break;
            }
            exhaust.Remove(card);
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }

    private void InvokeKeywordsChanged()
    {
        if (Owner.Player?.PlayerCombatState == null)
        {
            return;
        }

        foreach (var card in Owner.Player.PlayerCombatState.AllCards.ToList())
        {
            card.InvokeKeywordsChanged();
        }
    }

    private static void InvokeKeywordsChanged(Creature oldOwner)
    {
        if (oldOwner.Player?.PlayerCombatState == null)
        {
            return;
        }

        foreach (var card in oldOwner.Player.PlayerCombatState.AllCards.ToList())
        {
            card.InvokeKeywordsChanged();
        }
    }
}

/// <summary>岁月的试炼：新召唤衣匠 +最大生命；衣匠受击死亡时自身失去 5 生命。</summary>
public sealed class TimeTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || !Owner.IsAlive || Owner.Player == null)
        {
            return;
        }

        if (creature.Monster is not AglaeaTailorMonster ||
            creature.PetOwner != Owner.Player ||
            TailorCmd.LastDeathCause != TailorCmd.TailorDeathCause.DamageAbsorbed)
        {
            return;
        }

        await CreatureCmd.Damage(
            choiceContext, Owner, 5,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, null);
    }
}

/// <summary>大地的试炼：每回合开始获得格挡。</summary>
public sealed class EarthTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            await CreatureCmd.GainBlock(
                Owner, Amount, ValueProp.Unpowered, null, fast: true);
        }
    }
}

/// <summary>爱的祝福（原真我的试炼）：获得逐火的试炼时将其升级。</summary>
public sealed class TrueSelfTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}

/// <summary>逐火之路：每回合开始三选一。</summary>
public sealed class EmberPathTrialPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive)
        {
            return;
        }

        // 平衡调整后，升级效果改为“打出时多选一次”，每回合的选取不再提供升级试炼。
        await AglaeaTrialHelper.OfferChoice(
            choiceContext, player, upgraded: false, allowTrueSelf: true);
    }
}
