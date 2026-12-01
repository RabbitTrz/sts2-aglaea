using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Threading.Tasks;

namespace MoeNegiMod.Aglaea.Powers;

/// <summary>监听“退出至高之姿”（层数被全部移除）。</summary>
public interface ISupremePoseExitListener
{
    Task OnSupremePoseExited(PlayerChoiceContext choiceContext, Player player, int poseStacks, int goldStacks);
}
