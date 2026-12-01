using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MoeNegiMod.Aglaea.Trials;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Potions;

/// <summary>英雄变量（稀有药水）：将随机 1 项逐火的试炼放入手牌（不能开出真我）。</summary>
public sealed class AglaeaHeroVariable : CustomPotionModel
{
    public AglaeaHeroVariable() : base(autoAdd: false)
    {
    }

    public override PotionRarity Rarity => PotionRarity.Rare;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    public override string? CustomPackedImagePath =>
        "res://Aglaea/images/potions/aglaea_hero_variable.png";

    public override string? CustomPackedOutlinePath =>
        "res://Aglaea/images/potions/aglaea_hero_variable_outline.png";

    public override string? CustomLargeImagePath =>
        "res://Aglaea/images/potions/large/aglaea_hero_variable.png";

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        await AglaeaTrialHelper.AddRandomToHand(
            Owner, upgraded: false, allowTrueSelf: false);
    }
}
