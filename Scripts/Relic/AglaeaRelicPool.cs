using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MoeNegiMod.Aglaea.Character;
using MoeNegiMod.Aglaea.Extensions;
using MoeNegiMod.Aglaea.Relics;
using System;
using System.Collections.Generic;

namespace MoeNegiMod.Aglaea.Character;

public partial class AglaeaRelicPool : CustomRelicPoolModel
{
    // 不要覆盖 EnergyColorName：BaseLib 用它生成自定义能量图标哨兵前缀。
    public override string? BigEnergyIconPath => "charui/big_energy.png".ImagePath();

    public override string? TextEnergyIconPath => "charui/text_energy.png".ImagePath();

    public override Color LabOutlineColor => Aglaea.Color;

    protected override IEnumerable<RelicModel> GenerateAllRelics()
    {
        // v0.2.0 起三件旧事件遗物改为普通遗物池类别；新遗物也在这里登记。
        yield return ModelDb.Relic<AglaeaAntiGravityBoots>();
        yield return ModelDb.Relic<AglaeaFirestormTide>();
        yield return ModelDb.Relic<AglaeaLightSpeedPropeller>();
        yield return ModelDb.Relic<AglaeaGoldenBranchOath>();
        yield return ModelDb.Relic<AglaeaBlackSunGriffinHead>();
        yield return ModelDb.Relic<AglaeaKnowledgeAnchor>();
        yield return ModelDb.Relic<AglaeaEmberSeed>();
    }
}