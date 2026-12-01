using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using System;
using System.Linq;
using MainFile = Aglaea.MainFile;

namespace MoeNegiMod.Aglaea.Compat;

/// <summary>
/// 图鉴自检：图鉴滚动复用卡槽会对每张卡调用 UpgradeInternal/OnUpgrade 与升级描述；
/// 任一卡抛异常都会表现为卡牌重叠/同卡多处/整行消失（曾因 PowerVar 强类型访问与
/// CalculatedDamageVar 缺变量导致）。启动后自动跑一遍，只记录异常与汇总。
/// </summary>
internal static class CompendiumSelfTest
{
    public static void Schedule()
    {
        if (Engine.GetMainLoop() is not SceneTree tree)
        {
            return;
        }

        var upgradeTimer = tree.CreateTimer(6.0);
        upgradeTimer.Timeout += RunUpgradeTest;

        var descTimer = tree.CreateTimer(18.0);
        descTimer.Timeout += RunDescriptionTest;
    }

    private static void RunUpgradeTest()
    {
        int total = 0;
        int errors = 0;

        try
        {
            foreach (var canonical in OurCards())
            {
                total++;
                try
                {
                    var clone = canonical.ToMutable();
                    clone.UpgradeInternal();
                    clone.FinalizeUpgradeInternal();
                }
                catch (Exception ex)
                {
                    errors++;
                    MainFile.Logger.Error($"[Aglaea][selftest] {canonical.Id.Entry} 升级失败：{ex}");
                }
            }

            MainFile.Logger.Info($"[Aglaea][selftest] 图鉴升级自检：{total} 张，异常 {errors} 张。");
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"[Aglaea][selftest] 升级自检本身失败：{ex}");
        }
    }

    private static void RunDescriptionTest()
    {
        int total = 0;
        int errors = 0;

        try
        {
            foreach (var canonical in OurCards())
            {
                total++;
                try
                {
                    var clone = canonical.ToMutable();
                    clone.UpgradeInternal();
                    clone.FinalizeUpgradeInternal();
                    _ = clone.GetDescriptionForUpgradePreview();
                }
                catch (Exception ex)
                {
                    errors++;
                    MainFile.Logger.Error($"[Aglaea][selftest] {canonical.Id.Entry} 升级描述失败：{ex}");
                }
            }

            MainFile.Logger.Info($"[Aglaea][selftest] 图鉴描述自检：{total} 张，异常 {errors} 张。");
        }
        catch (Exception ex)
        {
            MainFile.Logger.Error($"[Aglaea][selftest] 描述自检本身失败：{ex}");
        }
    }

    private static System.Collections.Generic.IEnumerable<CardModel> OurCards()
    {
        return ModelDb.AllCards
            .Where(c => c.Id.Entry.StartsWith("MOENEGIMOD-AGLAEA"))
            .GroupBy(c => c.Id)
            .Select(g => g.First());
    }
}
