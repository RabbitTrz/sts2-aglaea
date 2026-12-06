using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MoeNegiMod.Aglaea.Cards;
using MoeNegiMod.Aglaea.Compat;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 能量手链基类（黄金手链 / 熔光手链）。
/// 战斗开始时获得起始能量；每累计获得一定能量，获得固定层数的至高之姿。
/// 计数跨战斗保留（遗物字段 [SavedProperty]），统计自然回合能量与所有获得。
/// </summary>
public abstract class AglaeaEnergyBracelet : AglaeaRelics, IAglaeaEnergyGainListener
{
    protected abstract int CombatStartEnergy { get; }

    protected abstract int EnergyPerTrigger { get; }

    protected abstract int PosePerTrigger { get; }

    private bool _startedThisCombat;

    private int _energyGained;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(CombatStartEnergy),
        new EnergyVar("Trigger", EnergyPerTrigger),
        new PowerVar<SupremePosePower>("Pose", PosePerTrigger)
    ];

    public override bool ShowCounter => true;

    public override int DisplayAmount => EnergyGained;

    [SavedProperty]
    public int EnergyGained
    {
        get => _energyGained;
        set
        {
            AssertMutable();
            _energyGained = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task BeforeCombatStart()
    {
        _startedThisCombat = false;

        // 苦难织者：牌组里有它就挂载“抽到自动打出”驱动。
        if (Owner.Deck.Cards.Any(c => c is AglaeaSorrowWeaver)
            && Owner.Creature.GetPower<SorrowWeaverAutoPlayPower>() == null)
        {
            await PowerCmd.Apply<SorrowWeaverAutoPlayPower>(
                new BlockingPlayerChoiceContext(), Owner.Creature, 1, Owner.Creature, null);
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
        {
            return;
        }

        var combat = player.PlayerCombatState;
        if (combat == null)
        {
            return;
        }

        // 自然能量：每个玩家回合开始按 MaxEnergy 计数，不受上回合剩余能量影响。
        if (combat.MaxEnergy > 0)
        {
            OnEnergyGained(player, combat.MaxEnergy);
        }

        if (!_startedThisCombat)
        {
            _startedThisCombat = true;

            // 读档进入已进行中的战斗时不再补发起始能量。
            if (combat.TurnNumber == 1)
            {
                // 起始能量不再交给 setter 补丁计数：多人实测这笔 +1 会在一端被捕获、
                // 另一端漏掉，导致遗物 EnergyGained 校验和不一致。这里统一静默后显式计数。
                int before = combat.Energy;
                AglaeaEnergyEvents.SuppressDepth++;
                try
                {
                    await PlayerCmd.GainEnergy(CombatStartEnergy, player);
                }
                finally
                {
                    AglaeaEnergyEvents.SuppressDepth--;
                }

                int gained = combat.Energy - before;
                if (gained > 0)
                {
                    OnEnergyGained(player, gained);
                }
            }
        }

        // 诊断用：确认两端在同一回合算出的计数一致。
        MainFile.Logger.Info(
            $"[Aglaea] 手链回合开始：{Id.Entry} 回合={combat.TurnNumber} MaxEnergy={combat.MaxEnergy} 能量={combat.Energy} 计数={EnergyGained}");
    }

    public void OnEnergyGained(Player player, int amount)
    {
        if (player != Owner || amount <= 0 || Owner.Creature == null)
        {
            return;
        }

        EnergyGained += amount;

        // 诊断用：多人下若再次出现计数分歧，可直接对比两端的每一笔能量来源。
        MainFile.Logger.Info(
            $"[Aglaea] 手链能量 +{amount} -> {EnergyGained}（{Id.Entry}）");

        while (EnergyGained >= EnergyPerTrigger)
        {
            EnergyGained -= EnergyPerTrigger;
            TaskHelper.RunSafely(ApplyPose());
        }
    }

    private async Task ApplyPose()
    {
        await PowerCmd.Apply<SupremePosePower>(
            new ThrowingPlayerChoiceContext(), Owner.Creature, PosePerTrigger, Owner.Creature, null);
    }
}
