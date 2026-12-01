using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Character;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Cards;

/// <summary>
/// 苦难织者：被抽到时自动打出。失去所有能量，获得 1 点能量（升级 2），获得 1 层至高之姿。
/// 不消耗，打出后进弃牌堆。
/// </summary>
public class AglaeaSorrowWeaver() : AglaeaCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        .. TipPose
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        AglaeaVfx.PlaySupremeIntroOnce(cardPlay.Player.Creature);

        var player = cardPlay.Player;
        await PlayerCmd.SetEnergy(0, player);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, player);
        await PowerCmd.Apply<SupremePosePower>(
            choiceContext, player.Creature, 1, player.Creature, this);
    }

    // 战斗内新生成的副本也补挂自动打出驱动；初始牌组由手链在战斗开始时挂载。
    public override async Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this || card.Owner?.Creature == null)
        {
            return;
        }

        var owner = card.Owner;
        if (owner.Creature.GetPower<SorrowWeaverAutoPlayPower>() == null)
        {
            await PowerCmd.Apply<SorrowWeaverAutoPlayPower>(
                new ThrowingPlayerChoiceContext(), owner.Creature, 1, owner.Creature, null);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1m);
    }
}
