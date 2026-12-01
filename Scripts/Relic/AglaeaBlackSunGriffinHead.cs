using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 黑日狮鹫的头（罕见）：战斗开始时，使随机一张攻击牌在本场战斗中耗能变为 0，并展示该牌。
/// </summary>
public class AglaeaBlackSunGriffinHead : AglaeaRelics
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override Task BeforeCombatStart()
    {
        var player = Owner;
        var combat = player.PlayerCombatState;
        if (combat == null)
        {
            return Task.CompletedTask;
        }

        // 战斗开始时牌组克隆都在抽牌堆里。
        List<CardModel> candidates = combat.DrawPile.Cards
            .Where(c => c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable))
            .ToList();

        if (candidates.Count == 0)
        {
            return Task.CompletedTask;
        }

        CardModel card = player.RunState.Rng.CombatCardSelection.NextItem(candidates);
        if (card == null)
        {
            return Task.CompletedTask;
        }

        card.EnergyCost.SetThisCombat(0);
        CardCmd.Preview(card);
        Flash();
        return Task.CompletedTask;
    }
}
