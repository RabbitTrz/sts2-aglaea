using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 金枝誓言（商店遗物）：每回合开始时，获得 1 点能量，失去 1 点能量。
/// 净能量不变，但会触发“获得能量”（手链）与“失去能量”（金血浇铸）的效果。
/// </summary>
public class AglaeaGoldenBranchOath : AglaeaRelics
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(1),
        new EnergyVar("Lose", 1)
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
        {
            return;
        }

        await PlayerCmd.GainEnergy(1, player);
        await PlayerCmd.LoseEnergy(1, player);
    }
}
