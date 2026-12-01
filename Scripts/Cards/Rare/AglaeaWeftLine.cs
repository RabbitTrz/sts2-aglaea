using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 纬线：无论连携打击处于何处（手牌/抽牌堆/弃牌堆/消耗堆），将其打出并消耗。
/// 升级：打出升级后的连携打击。新版没有“消耗”词条。
/// </summary>
public class AglaeaWeftLine() : AglaeaCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<AglaeaLinkedStrike>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Player;

        var linked = new List<CardModel>();
        linked.AddRange(CardPile.GetCards(player, PileType.Hand).Where(c => c is AglaeaLinkedStrike));
        linked.AddRange(CardPile.GetCards(player, PileType.Draw).Where(c => c is AglaeaLinkedStrike));
        linked.AddRange(CardPile.GetCards(player, PileType.Discard).Where(c => c is AglaeaLinkedStrike));
        linked.AddRange(CardPile.GetCards(player, PileType.Exhaust).Where(c => c is AglaeaLinkedStrike));

        foreach (var card in linked)
        {
            // 消耗堆里的牌先移回战斗区，才能走正常的打出流程。
            if (card.Pile?.Type == PileType.Exhaust)
            {
                await CardPileCmd.Add(card, PileType.Play);
            }

            if (IsUpgraded && card.IsUpgradable)
            {
                CardCmd.Upgrade(card);
            }

            await CardCmd.AutoPlay(choiceContext, card, null);
            await CardCmd.Exhaust(choiceContext, card);
        }
    }
}
