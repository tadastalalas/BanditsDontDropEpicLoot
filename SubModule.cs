using BanditsDontDropEpicLoot.Core;
using BanditsDontDropEpicLoot.Diagnostics;
using BanditsDontDropEpicLoot.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BanditsDontDropEpicLoot;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
        ModSettings.Reload();

        // Concrete type, so AddModel<T> wraps the active BattleRewardModel and sets BaseModel.
        BddelBattleRewardModel battleRewardModel = new();
        gameStarterObject.AddModel(battleRewardModel);
        BddelLog.Debug("Battle reward model wraps " + battleRewardModel.BaseModelName + ".");
    }
}
