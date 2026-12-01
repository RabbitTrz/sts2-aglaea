using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Cards;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>
/// 苦难织者的抽到自动打出驱动（隐藏）。
/// </summary>
public sealed class SorrowWeaverAutoPlayPower : AglaeaPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    private sealed class Data
    {
        public readonly HashSet<CardModel> AutoPlayingCards = new();
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override async Task AfterCardDrawnEarly(
        PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card is not AglaeaSorrowWeaver)
        {
            return;
        }

        if (card.Owner?.Creature != Owner)
        {
            return;
        }

        var data = GetInternalData<Data>();
        if (data.AutoPlayingCards.Contains(card))
        {
            return;
        }

        data.AutoPlayingCards.Add(card);
        try
        {
            await CardCmd.AutoPlay(choiceContext, card, null);
        }
        finally
        {
            data.AutoPlayingCards.Remove(card);
        }
    }
}
