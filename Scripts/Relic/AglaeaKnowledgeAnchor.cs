using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Saves.Runs;
using MoeNegiMod.Aglaea.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 识刻锚（稀有）：每两个回合结束时，使随机一个敌人的临时力量下降效果变为永久。
/// 计数跨战斗保留。
/// </summary>
public class AglaeaKnowledgeAnchor : AglaeaRelics
{
    private int _turnCounter;

    [SavedProperty]
    public int TurnCounter
    {
        get => _turnCounter;
        set
        {
            AssertMutable();
            _turnCounter = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool ShowCounter => true;

    public override int DisplayAmount => TurnCounter;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner.Creature))
        {
            return;
        }

        TurnCounter++;
        if (TurnCounter < 2)
        {
            return;
        }

        TurnCounter = 0;

        var combat = Owner.Creature.CombatState;
        if (combat == null)
        {
            return;
        }

        var candidates = combat.Enemies
            .Where(e => e.IsAlive && e.HasTemporaryStrengthDown())
            .ToList();

        if (candidates.Count == 0)
        {
            return;
        }

        var target = Owner.RunState.Rng.CombatTargets.NextItem(candidates);
        if (target == null)
        {
            return;
        }

        foreach (var power in target.GetTemporaryStrengthDowns())
        {
            // 移除临时力量下降 power，已施加的负力量保留下来 = 永久。
            await PowerCmd.Remove(power);
        }

        Flash();
    }
}
