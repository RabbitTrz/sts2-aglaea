using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MoeNegiMod.Aglaea.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Trials;

/// <summary>浪漫的试炼：失去所有能量；每回合开始获得能量。</summary>
public sealed class AglaeaTrialRomance() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.SetEnergy(0, cardPlay.Player);
        await ApplyTrial<RomanceTrialPower>(choiceContext, cardPlay, DynamicVars.Energy.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m);
}

/// <summary>门径的试炼：额外召唤一次；召唤的衣匠生命值降为最大生命值的一半；衣匠最大数量 +4（升级 +6）。</summary>
public sealed class AglaeaTrialPathway() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Limit", 4m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Player;
        await PowerCmd.Apply<TailorLimitPower>(
            choiceContext, player.Creature, DynamicVars["Limit"].IntValue, player.Creature, this);
        await ApplyTrial<PathwayTrialPower>(choiceContext, cardPlay, 1);
    }

    protected override void OnUpgrade() => DynamicVars["Limit"].UpgradeValueBy(2m);
}

/// <summary>纷争的试炼：所有非召唤物单位获得 3 层易伤；每回合开始给敌人易伤。</summary>
public sealed class AglaeaTrialStrife() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<VulnerablePower>("Vulnerable", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Player;
        var combat = player.Creature.CombatState;
        if (combat != null)
        {
            foreach (var creature in combat.Creatures
                         .Where(c => c.IsAlive && c.PetOwner == null)
                         .ToList())
            {
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext, creature, 3, player.Creature, this);
            }
        }

        await ApplyTrial<StrifeTrialPower>(
            choiceContext, cardPlay, DynamicVars["Vulnerable"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["Vulnerable"].UpgradeValueBy(1m);
}

/// <summary>死生的试炼：所有敌人获得 40/50 层灾厄；每回合开始自身获得 2 层灾厄。</summary>
public sealed class AglaeaTrialLifeDeath() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DoomPower>("Doom", 40m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Player;
        var combat = player.Creature.CombatState;
        if (combat != null)
        {
            foreach (var enemy in combat.Enemies.Where(e => e.IsAlive).ToList())
            {
                await PowerCmd.Apply<DoomPower>(
                    choiceContext, enemy, DynamicVars["Doom"].IntValue, player.Creature, this);
            }
        }

        // 能力层数 = 每回合自身获得的灾厄（固定 2），不是给敌人的灾厄数。
        await ApplyTrial<LifeDeathTrialPower>(choiceContext, cardPlay, 2);
    }

    protected override void OnUpgrade() => DynamicVars["Doom"].UpgradeValueBy(10m);
}

/// <summary>理性的试炼：所有卡牌耗能 +1，并获得重放 1/2。</summary>
public sealed class AglaeaTrialReason() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Replay", 1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ApplyTrial<ReasonTrialPower>(
            choiceContext, cardPlay, DynamicVars["Replay"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["Replay"].UpgradeValueBy(1m);
}

/// <summary>天空的试炼：失去 6 点生命；每次失去生命时恢复 4/5 点生命。</summary>
public sealed class AglaeaTrialSky() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Heal", 4m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(
            choiceContext, cardPlay.Player.Creature, 6,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        await ApplyTrial<SkyTrialPower>(
            choiceContext, cardPlay, DynamicVars["Heal"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["Heal"].UpgradeValueBy(1m);
}

/// <summary>诡计的试炼：每回合开始抽 2/3 张牌，随机丢弃 1 张。</summary>
public sealed class AglaeaTrialTrickery() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ApplyTrial<TrickeryTrialPower>(
            choiceContext, cardPlay, DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>负世的试炼：杀死其他所有我方单位；之后无法拥有召唤物；任何单位死亡获得 4/5 力量与敏捷。</summary>
public sealed class AglaeaTrialWorldBearing() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Stats", 4m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Player;
        await ApplyTrial<WorldBearingTrialPower>(
            choiceContext, cardPlay, DynamicVars["Stats"].IntValue);

        var combat = player.Creature.CombatState;
        if (combat != null)
        {
            foreach (var ally in combat.Allies
                         .Where(c => c != player.Creature && c.IsAlive)
                         .ToList())
            {
                await CreatureCmd.Kill(ally);
            }
        }
    }

    protected override void OnUpgrade() => DynamicVars["Stats"].UpgradeValueBy(1m);
}

/// <summary>律法的试炼：本场降级所有卡牌；每回合前 1/2 张牌永久升级。</summary>
public sealed class AglaeaTrialLaw() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ApplyTrial<LawTrialPower>(
            choiceContext, cardPlay, DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>海洋的试炼：所有卡牌获得虚无；每回合开始从消耗堆随机回手 2/3 张牌。</summary>
public sealed class AglaeaTrialOcean() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ApplyTrial<OceanTrialPower>(
            choiceContext, cardPlay, DynamicVars.Cards.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>岁月的试炼：新召唤衣匠 +10/12 最大生命；衣匠受击死亡时你失去 5 点生命。</summary>
public sealed class AglaeaTrialTime() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("MaxHp", 10m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ApplyTrial<TimeTrialPower>(
            choiceContext, cardPlay, DynamicVars["MaxHp"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["MaxHp"].UpgradeValueBy(2m);
}

/// <summary>大地的试炼：失去 4 点敏捷；每回合开始获得 15/20 点格挡。</summary>
public sealed class AglaeaTrialEarth() : AglaeaTrialCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(15, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DexterityPower>(
            choiceContext, cardPlay.Player.Creature, -4, cardPlay.Player.Creature, this);
        await ApplyTrial<EarthTrialPower>(
            choiceContext, cardPlay, DynamicVars.Block.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(5m);
}

/// <summary>爱的祝福（原真我的试炼）：获得逐火的试炼时将其升级；升级后打出时额外选择 1 项。</summary>
public sealed class AglaeaTrialTrueSelf() : AglaeaTrialCard
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ApplyTrial<TrueSelfTrialPower>(choiceContext, cardPlay, 1);

        if (IsUpgraded)
        {
            // 此时能力已生效，选到的试炼会在获得时被自动升级。
            await AglaeaTrialHelper.OfferChoice(
                choiceContext, cardPlay.Player, upgraded: false, allowTrueSelf: true);
        }
    }

    protected override void OnUpgrade()
    {
    }
}
