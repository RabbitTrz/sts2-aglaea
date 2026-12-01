using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MoeNegiMod.Aglaea.Commands;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Potions;

/// <summary>阿赖耶华（普通药水）：召唤 2 名衣匠。</summary>
public sealed class AglaeaAlayaFlower : CustomPotionModel
{
    public AglaeaAlayaFlower() : base(autoAdd: false)
    {
    }

    public override PotionRarity Rarity => PotionRarity.Common;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    public override string? CustomPackedImagePath =>
        "res://Aglaea/images/potions/aglaea_alaya_flower.png";

    public override string? CustomPackedOutlinePath =>
        "res://Aglaea/images/potions/aglaea_alaya_flower_outline.png";

    public override string? CustomLargeImagePath =>
        "res://Aglaea/images/potions/large/aglaea_alaya_flower.png";

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        for (int i = 0; i < 2; i++)
        {
            await TailorCmd.Summon(choiceContext, Owner, this);
        }
    }
}
