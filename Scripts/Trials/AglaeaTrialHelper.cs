using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Trials;

/// <summary>逐火试炼的创建、随机获取与三选一。</summary>
public static class AglaeaTrialHelper
{
    public const string Romance = "ROMANCE";
    public const string Pathway = "PATHWAY";
    public const string Strife = "STRIFE";
    public const string LifeDeath = "LIFE_DEATH";
    public const string Reason = "REASON";
    public const string Sky = "SKY";
    public const string Trickery = "TRICKERY";
    public const string WorldBearing = "WORLD_BEARING";
    public const string Law = "LAW";
    public const string Ocean = "OCEAN";
    public const string Time = "TIME";
    public const string Earth = "EARTH";
    public const string TrueSelf = "TRUE_SELF";

    public static readonly string[] AllKeys =
    [
        Romance, Pathway, Strife, LifeDeath, Reason, Sky, Trickery,
        WorldBearing, Law, Ocean, Time, Earth, TrueSelf,
    ];

    public static CardModel Create(Player player, string key, bool upgraded)
    {
        var combat = player.Creature.CombatState;
        if (combat == null)
        {
            throw new InvalidOperationException("Trial cards can only be created in combat.");
        }

        CardModel card = key switch
        {
            Romance => combat.CreateCard<AglaeaTrialRomance>(player),
            Pathway => combat.CreateCard<AglaeaTrialPathway>(player),
            Strife => combat.CreateCard<AglaeaTrialStrife>(player),
            LifeDeath => combat.CreateCard<AglaeaTrialLifeDeath>(player),
            Reason => combat.CreateCard<AglaeaTrialReason>(player),
            Sky => combat.CreateCard<AglaeaTrialSky>(player),
            Trickery => combat.CreateCard<AglaeaTrialTrickery>(player),
            WorldBearing => combat.CreateCard<AglaeaTrialWorldBearing>(player),
            Law => combat.CreateCard<AglaeaTrialLaw>(player),
            Ocean => combat.CreateCard<AglaeaTrialOcean>(player),
            Time => combat.CreateCard<AglaeaTrialTime>(player),
            Earth => combat.CreateCard<AglaeaTrialEarth>(player),
            TrueSelf => combat.CreateCard<AglaeaTrialTrueSelf>(player),
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, null),
        };

        if (upgraded && card.IsUpgradable)
        {
            CardCmd.Upgrade(card);
        }

        ApplyTrueSelfUpgrade(player, card);
        return card;
    }

    public static async Task AddRandomToHand(
        Player player, bool upgraded, bool allowTrueSelf)
    {
        var keys = EligibleKeys(player, allowTrueSelf).ToList();
        if (keys.Count == 0)
        {
            MainFile.Logger.Warn("[Aglaea] 没有可发放的逐火试炼。");
            return;
        }

        string key = player.RunState.Rng.CombatCardGeneration.NextItem(keys);
        if (key == null)
        {
            return;
        }

        CardModel card = Create(player, key, upgraded);
        await CardPileCmd.AddGeneratedCardToCombat(
            card, PileType.Hand, player, CardPilePosition.Random);
    }

    public static async Task OfferChoice(
        PlayerChoiceContext choiceContext, Player player, bool upgraded, bool allowTrueSelf)
    {
        var keys = EligibleKeys(player, allowTrueSelf).ToList();
        if (keys.Count == 0)
        {
            return;
        }

        Shuffle(keys, player.RunState.Rng.CombatCardGeneration);
        int count = Math.Min(3, keys.Count);
        List<CardModel> cards = keys.Take(count)
            .Select(k => Create(player, k, upgraded))
            .ToList();

        CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(
            choiceContext, cards, player, canSkip: false);
        if (chosen == null)
        {
            return;
        }

        await CardCmd.AutoPlay(choiceContext, chosen, null);
    }

    private static IEnumerable<string> EligibleKeys(Player player, bool allowTrueSelf)
    {
        bool hasTrueSelf = player.Creature.GetPower<TrueSelfTrialPower>() != null;
        return AllKeys.Where(k =>
            (allowTrueSelf || k != TrueSelf) &&
            (k != TrueSelf || !hasTrueSelf));
    }

    private static void Shuffle(List<string> list, MegaCrit.Sts2.Core.Random.Rng rng)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.NextInt(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    /// <summary>爱的祝福：获得逐火的试炼时将其升级。</summary>
    private static void ApplyTrueSelfUpgrade(Player player, CardModel card)
    {
        if (card is not AglaeaTrialCard)
        {
            return;
        }

        var blessing = player.Creature.GetPower<TrueSelfTrialPower>();
        if (blessing != null && card.IsUpgradable)
        {
            CardCmd.Upgrade(card);
        }
    }
}
