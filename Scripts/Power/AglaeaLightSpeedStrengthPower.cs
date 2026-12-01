using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MoeNegiMod.Aglaea.Relics;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>光速螺旋桨给予的“本回合力量”：回合结束时由 TemporaryStrengthPower 自动移除。</summary>
public sealed class AglaeaLightSpeedStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Relic<AglaeaLightSpeedPropeller>();
}
