BanditsDontDropEpicLoot: workspace instructions. They override the global file.

- <Prefix>: BDDEL (Bddel in type names). <Root> namespace and ModuleId: BanditsDontDropEpicLoot.
- Logger: `Diagnostics\BddelLog.cs` (Debug / Warn / Error).
- Harmony: the mod has no Harmony patches and no own Harmony instance. Harmony stays a dependency because the generated
  Bannerlord.ModuleLoader DLL uses it.
- `ModSettings.Reload()` runs in `SubModule.OnGameStart`, campaigns only; then `AddModel(new BddelBattleRewardModel())`.
- Models: `Models\BddelBattleRewardModel.cs` wraps the active BattleRewardModel (GetLootedItemFromTroop). Gate: `Core\LootRules.cs`.
- The mod saves nothing (no CampaignBehavior, no SyncData).
- Kept exception: the MCM Id stays "BanditsDontDropEpicLoot" with FormatType "json". It is released; changing it resets players' settings.
- Kept exception: Lib.Harmony 2.3.3 (the version the mod shipped with).
