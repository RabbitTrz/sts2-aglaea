using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MoeNegiMod.Aglaea.Powers;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Potions;

/// <summary>仙馔秘酿（罕见药水）：获得 1 层至高之姿。</summary>
public sealed class AglaeaAmbrosiaBrew : CustomPotionModel
{
    public AglaeaAmbrosiaBrew() : base(autoAdd: false)
    {
    }

    public override PotionRarity Rarity => PotionRarity.Uncommon;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    public override string? CustomPackedImagePath =>
        "res://Aglaea/images/potions/aglaea_ambrosia_brew.png";

    public override string? CustomPackedOutlinePath =>
        "res://Aglaea/images/potions/aglaea_ambrosia_brew_outline.png";

    public override string? CustomLargeImagePath =>
        "res://Aglaea/images/potions/large/aglaea_ambrosia_brew.png";

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        await PowerCmd.Apply<SupremePosePower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, null);
    }
}
