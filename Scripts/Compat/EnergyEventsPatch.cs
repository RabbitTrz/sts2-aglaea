using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MoeNegiMod.Aglaea.Powers;
using MoeNegiMod.Aglaea.Relics;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Compat;

/// <summary>
/// 能量获得/失去的统一观察点。
///
/// 游戏没有“获得能量后”的 hook；但 <see cref="PlayerCombatState.Energy"/> 的 setter 是所有能量变化的
/// 唯一汇聚点：自然能量（ResetEnergy）、GainEnergy、LoseEnergy、SetEnergy、以及出牌耗能
/// （CardModel.SpendEnergy → PlayerCombatState.LoseEnergy）都会经过它。
///
/// 这里只做观察，不改变能量本身。正 delta 通知遗物（黄金/熔光手链等），负 delta 通知金血浇铸。
/// </summary>
internal static class AglaeaEnergyEvents
{
    internal static int ResetDepth;

    /// <summary>
    /// 手链发放“战斗开始能量”时临时静默 setter 计数，改由手链显式计数。
    /// 多人实测：这一笔 +1 在不同客户端可能只有一边被 setter 捕获，导致
    /// relic 的 EnergyGained 校验和 4 vs 3，直接触发 StateDivergence。
    /// </summary>
    internal static int SuppressDepth;

    internal static void Handle(Player player, int delta, bool duringReset)
    {
        if (delta > 0)
        {
            // 回合自然能量由手链在 AfterPlayerTurnStart 里按 MaxEnergy 显式计数；
            // 这里跳过 ResetEnergy/AddMaxEnergyToCurrent 的 setter，避免“剩余能量导致 delta=0 时漏计”或重复计数。
            if (duringReset || SuppressDepth > 0)
            {
                return;
            }

            foreach (var relic in player.Relics)
            {
                if (relic is not IAglaeaEnergyGainListener listener)
                {
                    continue;
                }

                try
                {
                    listener.OnEnergyGained(player, delta);
                }
                catch (System.Exception ex)
                {
                    MainFile.Logger.Warn($"[Aglaea] 能量获得监听失败（{relic.Id.Entry}）：{ex.Message}");
                }
            }
            return;
        }

        // 回合开始 ResetEnergy 把超额能量降回上限，不算“失去能量”。
        if (delta < 0 && !duringReset)
        {
            var gilt = player.Creature.GetPower<GiltBloodForgePower>();
            if (gilt != null)
            {
                try
                {
                    gilt.OnEnergyLost(-delta);
                }
                catch (System.Exception ex)
                {
                    MainFile.Logger.Warn($"[Aglaea] 金血浇铸监听失败：{ex.Message}");
                }
            }
        }
    }
}

/// <summary>标记 ResetEnergy 的执行窗口，供 setter 补丁区分“自然能量/重置”和普通得失。</summary>
[HarmonyPatch(typeof(PlayerCombatState), nameof(PlayerCombatState.ResetEnergy))]
internal static class AglaeaEnergyResetMarkerPatch
{
    [HarmonyPrefix]
    private static void Prefix()
    {
        AglaeaEnergyEvents.ResetDepth++;
    }

    [HarmonyPostfix]
    private static void Postfix()
    {
        AglaeaEnergyEvents.ResetDepth--;
    }
}

/// <summary>
/// 不重置能量的回合走 AddMaxEnergyToCurrent；同样标记为“自然能量窗口”，由手链统一计数。
/// </summary>
[HarmonyPatch(typeof(PlayerCombatState), nameof(PlayerCombatState.AddMaxEnergyToCurrent))]
internal static class AglaeaEnergyAddMaxMarkerPatch
{
    [HarmonyPrefix]
    private static void Prefix()
    {
        AglaeaEnergyEvents.ResetDepth++;
    }

    [HarmonyPostfix]
    private static void Postfix()
    {
        AglaeaEnergyEvents.ResetDepth--;
    }
}

/// <summary>观察 PlayerCombatState.Energy 的每次实际变化。</summary>
[HarmonyPatch(typeof(PlayerCombatState), "set_Energy")]
internal static class AglaeaEnergyChangedPatch
{
    internal static readonly AccessTools.FieldRef<PlayerCombatState, Player> PlayerField =
        AccessTools.FieldRefAccess<PlayerCombatState, Player>("_player");

    [HarmonyPrefix]
    private static void Prefix(PlayerCombatState __instance, out int __state)
    {
        __state = __instance.Energy;
    }

    [HarmonyPostfix]
    private static void Postfix(PlayerCombatState __instance, int __state)
    {
        int delta = __instance.Energy - __state;
        if (delta == 0)
        {
            return;
        }

        if (!CombatManager.Instance.IsInProgress || CombatManager.Instance.IsOverOrEnding)
        {
            return;
        }

        Player player;
        try
        {
            player = PlayerField(__instance);
        }
        catch
        {
            return;
        }

        if (player?.Creature == null)
        {
            return;
        }

        AglaeaEnergyEvents.Handle(player, delta, AglaeaEnergyEvents.ResetDepth > 0);
    }
}

/// <summary>
/// 直接观察 <see cref="PlayerCombatState.GainEnergy"/> 的实际能量增量。
///
/// v0.115 beta 有玩家反馈“能量获取牌（如披姿）加能量后手链计数不变”。
/// 仅依赖 Energy 属性 setter 的 Harmony postfix 可能受新版本实现/内联影响；
/// 这里在 GainEnergy 的入口/出口直接比较 Energy，并临时静默 setter 防止重复计数。
/// PlayerCmd.GainEnergy、SetEnergy 以及绝大多数能量获取牌最终都走这个方法。
/// </summary>
[HarmonyPatch(typeof(PlayerCombatState), nameof(PlayerCombatState.GainEnergy))]
internal static class AglaeaEnergyGainPatch
{
    // Harmony 只认单个 __state 参数；多个状态字段必须打包进同一个类型。
    private struct GainEnergyState
    {
        public int EnergyBefore;

        public bool Suppressed;
    }

    [HarmonyPrefix]
    private static void Prefix(PlayerCombatState __instance, out GainEnergyState __state)
    {
        __state = new GainEnergyState
        {
            EnergyBefore = __instance.Energy,
            Suppressed = AglaeaEnergyEvents.SuppressDepth > 0 || AglaeaEnergyEvents.ResetDepth > 0,
        };
        // 静默 setter 补丁，避免同一笔能量被两个 patch 各计一次。
        AglaeaEnergyEvents.SuppressDepth++;
    }

    [HarmonyPostfix]
    private static void Postfix(PlayerCombatState __instance, GainEnergyState __state)
    {
        AglaeaEnergyEvents.SuppressDepth--;
        if (__state.Suppressed)
        {
            return;
        }

        int delta = __instance.Energy - __state.EnergyBefore;
        if (delta <= 0)
        {
            return;
        }

        if (!CombatManager.Instance.IsInProgress || CombatManager.Instance.IsOverOrEnding)
        {
            return;
        }

        Player player;
        try
        {
            player = AglaeaEnergyChangedPatch.PlayerField(__instance);
        }
        catch
        {
            return;
        }

        if (player?.Creature == null)
        {
            return;
        }

        AglaeaEnergyEvents.Handle(player, delta, duringReset: false);
    }
}
