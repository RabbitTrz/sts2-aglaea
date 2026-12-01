using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MoeNegiMod.Aglaea.Commands;
using MoeNegiMod.Aglaea.Powers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 列阵（2 费）：召唤最大数量的衣匠（最多实际召唤 20 次）；新召唤逻辑会把已有的衣匠替换一遍。消耗。
/// 升级：去除消耗。
/// </summary>
public class AglaeaArray() : AglaeaCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int MaxSummons = 20;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<TailorSwarmPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int summons = Math.Min(MaxSummons, TailorCmd.GetMaxTailors(cardPlay.Player));
        for (int i = 0; i < summons; i++)
        {
            await TailorCmd.Summon(choiceContext, cardPlay.Player, this);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
