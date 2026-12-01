using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using MoeNegiMod.Aglaea.Powers;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 光速螺旋桨（普通）：每抽 15 张牌，本回合获得 3 点力量。
/// 计数跨战斗保留（[SavedProperty]），统计所有抽牌（包括回合开始自然抽牌）。
/// </summary>
public class AglaeaLightSpeedPropeller : AglaeaRelics
{
    private const int CardsPerTrigger = 15;

    private const int StrengthPerTrigger = 2;

    private int _drawCount;

    public override RelicRarity Rarity => RelicRarity.Rare;

    [SavedProperty]
    public int DrawCount
    {
        get => _drawCount;
        set
        {
            AssertMutable();
            _drawCount = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override bool ShowCounter => true;

    public override int DisplayAmount => DrawCount;

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card.Owner != Owner)
        {
            return;
        }

        DrawCount++;

        while (DrawCount >= CardsPerTrigger)
        {
            DrawCount -= CardsPerTrigger;
            await PowerCmd.Apply<AglaeaLightSpeedStrengthPower>(
                choiceContext, Owner.Creature, StrengthPerTrigger, Owner.Creature, null);
        }
    }
}
