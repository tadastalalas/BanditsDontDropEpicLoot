using BanditsDontDropEpicLoot.Core;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BanditsDontDropEpicLoot;

public class SubModule : MBSubModuleBase
{
    private Harmony? _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        _harmony = new Harmony(ModInfo.HarmonyId);
        // Assembly passed explicitly: the no-argument PatchAll() takes it from the call stack, which under the
        // module loader can be the loader's assembly, so no patch would be applied.
        _harmony.PatchAll(typeof(SubModule).Assembly);
    }

    protected override void OnSubModuleUnloaded()
    {
        _harmony?.UnpatchAll(ModInfo.HarmonyId);
        base.OnSubModuleUnloaded();
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
        ModSettings.Reload();
    }
}
