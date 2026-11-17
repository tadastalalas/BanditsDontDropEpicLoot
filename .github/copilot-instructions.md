BanditsDontDropEpicLoot: workspace instructions. They override the global file.

- <Prefix>: BDDEL (Bddel in type names). <Root> namespace and ModuleId: BanditsDontDropEpicLoot.
- Logger: `Diagnostics\BddelLog.cs` (Debug / Warn / Error).
- Harmony: PatchAll runs in `SubModule.OnSubModuleLoad` (assembly passed explicitly), UnpatchAll in `OnSubModuleUnloaded`,
  Harmony id "BanditsDontDropEpicLoot" (`Core\ModInfo.cs` HarmonyId).
- `ModSettings.Reload()` runs in `SubModule.OnGameStart`, campaigns only.
- Patches: `Patches\DefaultBattleRewardModelPatch.cs` (GetLootedItemFromTroop). Gate: `Core\LootRules.cs`.
- The mod saves nothing (no CampaignBehavior, no SyncData).
- Kept exception: the MCM Id stays "BanditsDontDropEpicLoot" with FormatType "json". It is released; changing it resets players' settings.
- Kept exception: Lib.Harmony 2.3.3 (the version the mod shipped with).
