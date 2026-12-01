using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MoeNegiMod.Aglaea.Trials;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 火种（普通遗物）：战斗开始时，将随机 1 项逐火的试炼放入手牌。
/// 火种 / 英雄变量都不能开出「爱的祝福」（只有逐火之路能提供它）。
/// </summary>
public class AglaeaEmberSeed : AglaeaRelics
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override async Task BeforeHandDraw(
        Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1)
        {
            return;
        }

        Flash();
        await AglaeaTrialHelper.AddRandomToHand(
            player, upgraded: false, allowTrueSelf: false);
    }
}
