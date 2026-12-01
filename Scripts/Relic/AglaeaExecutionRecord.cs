using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using MoeNegiMod.Aglaea.Commands;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 诛线记录（隐藏计数遗物）：记录本局内「诛线」累计为衣匠提升的最大生命值。
/// 不参与掉落，只在诛线首次斩杀时创建；Kills 随存档持久化，跨战斗保留。
/// 战斗开始时按累计值给玩家挂载 TailorMaxHpBonusPower，使之后召唤的衣匠获得加成。
/// </summary>
public class AglaeaExecutionRecord : AglaeaRelics
{
    private const string _killsKey = "Kills";

    private int _kills;

    public override RelicRarity Rarity => RelicRarity.None;

    public override bool IsAllowedInShops => false;

    public override bool IsStackable => false;

    public override bool ShowCounter => true;

    public override int DisplayAmount => Kills;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(_killsKey, _kills)];

    [SavedProperty]
    public int Kills
    {
        get => _kills;
        set
        {
            AssertMutable();
            _kills = value;
            DynamicVars[_killsKey].BaseValue = _kills;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task BeforeCombatStart()
    {
        if (Kills <= 0)
        {
            return;
        }

        foreach (var tailor in TailorCmd.AliveTailors(Owner))
        {
            await CreatureCmd.GainMaxHp(tailor, Kills);
        }

        await PowerCmd.Apply<TailorMaxHpBonusPower>(
            new BlockingPlayerChoiceContext(), Owner.Creature, Kills, Owner.Creature, null);
    }
}
