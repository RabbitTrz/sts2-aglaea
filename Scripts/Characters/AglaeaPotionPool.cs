using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;
using MoeNegiMod.Aglaea.Extensions;
using MoeNegiMod.Aglaea.Potions;
using System.Collections.Generic;

namespace MoeNegiMod.Aglaea.Character;

/// <summary>阿格莱雅的药水池：原版共享药水 + 本模组药水。</summary>
public partial class AglaeaPotionPool : CustomPotionPoolModel
{
    public override string? BigEnergyIconPath => "charui/big_energy.png".ImagePath();

    public override string? TextEnergyIconPath => "charui/text_energy.png".ImagePath();

    protected override IEnumerable<PotionModel> GenerateAllPotions()
    {
        foreach (var potion in ModelDb.PotionPool<SharedPotionPool>().AllPotions)
        {
            yield return potion;
        }

        yield return ModelDb.Potion<AglaeaAlayaFlower>();
        yield return ModelDb.Potion<AglaeaAmbrosiaBrew>();
        yield return ModelDb.Potion<AglaeaHeroVariable>();
    }
}
