using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MoeNegiMod.Aglaea.Acts;
using System.Collections.Generic;
using System.Reflection.Emit;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Compat;

/// <summary>
/// 第四章地图的纵向长度压缩。
///
/// 原版地图界面把所有章节都铺在固定的纵向跨度上：
/// 行距由 <c>2325f</c>（_totalHeight）算出，Boss 节点固定放在 <c>-1980f</c>。
/// 我们的第四章只有「休息点 → 商店 → Boss」三个点，于是唯一一行房间被拉到 2325px，
/// 整张地图显得特别长、特别空。
///
/// 这里只对 <see cref="AglaeaZandarAct"/> 生效：把 2325 和 -1980 两个常量乘 0.5，
/// 节点和它们之间的连线（DrawPaths 用的是压缩后的坐标）一起收拢；
/// 其它章节原样返回。
///
/// v0.115 起行距计算被抽到了 <see cref="NMapScreen.LayOutPoints"/>（internal static），
/// 所以 2325 的补丁打在这个方法上，-1980 仍在 SetMap 里。
/// </summary>
internal static class Act4MapLayout
{
    private const float Compression = 0.5f;

    /// <summary>当前正在绘制的地图（由 SetMap / LayOutPoints 的 prefix 写入）。</summary>
    internal static ActMap? CurrentMap;

    public static float Compress(float value)
        => CurrentMap is AglaeaZandarActMap
            ? value * Compression
            : value;
}

[HarmonyPatch(typeof(NMapScreen), nameof(NMapScreen.SetMap))]
internal static class Act4MapLengthPatch
{
    [HarmonyPrefix]
    private static void Prefix(ActMap map)
    {
        Act4MapLayout.CurrentMap = map;
    }

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);
        var compress = AccessTools.Method(typeof(Act4MapLayout), nameof(Act4MapLayout.Compress));
        int replaced = 0;

        // _bossPointNode.Position = new Vector2(-200f, -1980f * spacingScale);
        matcher.MatchStartForward(new CodeMatch(OpCodes.Ldc_R4, -1980f));
        if (!matcher.IsInvalid)
        {
            matcher.InsertAfter(new CodeInstruction(OpCodes.Call, compress));
            replaced++;
        }

        if (replaced < 1)
        {
            MainFile.Logger.Warn(
                $"[Aglaea] 第四章地图 Boss 点位置补丁未生效（命中 {replaced}/1 个常量）。");
        }
        else
        {
            MainFile.Logger.Info("[Aglaea] 已补丁 NMapScreen.SetMap：第四章 Boss 点纵向压缩到 50%。");
        }

        return matcher.InstructionEnumeration();
    }
}

[HarmonyPatch(typeof(NMapScreen), "LayOutPoints")]
internal static class Act4MapLayoutPatch
{
    [HarmonyPrefix]
    private static void Prefix(ActMap map)
    {
        Act4MapLayout.CurrentMap = map;
    }

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);
        var compress = AccessTools.Method(typeof(Act4MapLayout), nameof(Act4MapLayout.Compress));
        int replaced = 0;

        // Vector2 vector = new Vector2(1050f / columnCount, (2325f * num - num2) / (rowCount - 1));
        matcher.MatchStartForward(new CodeMatch(OpCodes.Ldc_R4, 2325f));
        if (!matcher.IsInvalid)
        {
            matcher.InsertAfter(new CodeInstruction(OpCodes.Call, compress));
            replaced++;
        }

        if (replaced < 1)
        {
            MainFile.Logger.Warn(
                $"[Aglaea] 第四章地图行距补丁未生效（命中 {replaced}/1 个常量）。");
        }
        else
        {
            MainFile.Logger.Info("[Aglaea] 已补丁 NMapScreen.LayOutPoints：第四章地图纵向压缩到 50%。");
        }

        return matcher.InstructionEnumeration();
    }
}
