using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Relics;

/// <summary>
/// 反重力皮靴（稀有）：战斗中生成的卡牌获得附魔「迅速 1」。
/// 「迅速」（Swift）是游戏自带的附魔：打出时抽 1 张牌，然后自身失效。
/// </summary>
public class AglaeaAntiGravityBoots : AglaeaRelics
{
    private const int EnchantAmount = 1;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (creator != Owner || card.Enchantment != null)
        {
            return Task.CompletedTask;
        }

        var swift = ModelDb.Enchantment<Swift>().ToMutable();
        if (swift.CanEnchant(card))
        {
            CardCmd.Enchant(swift, card, EnchantAmount);
        }

        return Task.CompletedTask;
    }
}
