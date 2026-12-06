## BDDEL v1.5.7.1

- `Models\BddelBattleRewardModel.cs` wraps the active `BattleRewardModel` (was a Harmony Postfix on `DefaultBattleRewardModel.GetLootedItemFromTroop`, `Patches\DefaultBattleRewardModelPatch.cs`, deleted).
  - Why: the patch only ran while `DefaultBattleRewardModel` was still called. War Sails' `NavalDLCBattleRewardModel` and Story Mode's `StoryModeBattleRewardModel` happen to forward this call to their `BaseModel`, but any mod that replaces the battle reward model without forwarding silently turned the feature off.
  - `GetLootedItemFromTroop`: calls `BaseModel.GetLootedItemFromTroop(character, targetValue)` first, then strips the quality with the same gate (`LootRules.IsRestricted`), null checks and debug line as the old Postfix. Every other member (all abstract, no virtual ones) forwards to `BaseModel`.
  - Registered in `SubModule.OnGameStart` (campaign only, after `ModSettings.Reload()`) with `AddModel(new BddelBattleRewardModel())` typed concretely, so the `AddModel<T>(MBGameModel<T>)` overload sets `BaseModel`. New debug line logs the wrapped model's type once per campaign start.
  - Checked in 1.4.8 and 1.5.7 source: `BattleRewardModel` member list identical (no `#if`); `DefaultBattleRewardModel` never calls `GetLootedItemFromTroop` itself; callers (`MapEvent`, 1.5.7 `BattleWreckageCampaignBehavior`) go through `Campaign.Current.Models.BattleRewardModel`; no `is DefaultBattleRewardModel` checks.
- `SubModule`: removed the mod's own `Harmony` instance, `PatchAll` (`OnSubModuleLoad`) and `UnpatchAll` (`OnSubModuleUnloaded`): the mod has no Harmony patches left. `Core\ModInfo.cs`: removed `HarmonyId`.
  - Harmony stays required: the generated `Bannerlord.ModuleLoader.BanditsDontDropEpicLoot.dll` uses it to forward `MBSubModuleBase` calls to the per-version DLL. `Lib.Harmony`, `BUTR.Harmony.Analyzer` and the `Bannerlord.Harmony` entries in `_Module\SubModule.xml` unchanged.
  - Side effect: the old `UnpatchAll("BanditsDontDropEpicLoot")` (id = ModuleId) could also remove the module loader's patches on unload; gone now.
- `_Module\Changelog.txt`: player line for v1.5.7.1. `NexusDescription.txt` Compatibility: Harmony patch line → wrapper + load-order note. `.github\copilot-instructions.md`, `FEATURES.md` updated.
- Save compatibility: none (models are not saved; the mod saves nothing).
- Test: `..\Build-AllVersions.ps1` (1.5.7, 1.4.8, 1.4.7 build, 0 warnings); in game with and without War Sails, sandbox and Story Mode: bandit loot per quality setting, non-bandit loot unchanged, renown/influence/morale/prisoners after battle unchanged; log line "Battle reward model wraps …" with Logging for debugging on.

## BDDEL v1.5.7.0

- Migrated to the standard mod layout. No gameplay change; save compatibility: none (the mod saves nothing).
- csproj: `Bannerlord.BuildResourcesLite.Sdk/1.2.3.41`, `netstandard2.0`, one DLL per game version (`$(ModuleId).v$(GameVersion)`) loaded by `Bannerlord.ModuleLoader.Injector` 1.0.1.50.
  - `<Version>` 1.0.5 → 1.5.7.0. `ModuleName` → `Bandits Don't Drop Epic Loot`. `ModuleUrl` kept (Nexus mod 9009).
  - Removed `net472;net6` targets, game `HintPath` references, `Bannerlord.BuildResources`, `Nullable`, `IsExternalInit`, `Harmony.Extensions` (unused).
  - `Bannerlord.MCM` 5.13.1 (`IncludeAssets="compile"`).
  - Kept `Lib.Harmony` 2.3.3 and `BUTR.Harmony.Analyzer` 1.0.1.50.
- `_Module\SubModule.xml`: single `Bannerlord Module Loader` SubModule entry; Harmony first via `$harmonyversion$`; MCM optional (`DependedModuleMetadata` with `$mcmversion$`, no longer in `DependedModules`).
  - Dropped the `StoryMode` and `CustomBattle` dependencies: no code uses them.
- Files moved/split (namespace = folder, file-scoped):
  - `SubModule.cs` held everything; now only `SubModule`.
  - `GetLootedItemFromTroopPatch` → `Patches\DefaultBattleRewardModelPatch.cs` `DefaultBattleRewardModelPatch` (class-level `[HarmonyPatch]`, Postfix); quality gate → `Core\LootRules.cs` `IsRestricted`.
  - MCM `ModSettings` → `Data\MCMSettings.cs` `MCMSettings`.
  - Added a null check on `character` (old code had none).
- `SubModule`: `PatchAll` still in `OnSubModuleLoad`, now with the assembly passed explicitly (module loader); `UnpatchAll` in `OnSubModuleUnloaded`; Harmony id unchanged (`ModInfo.HarmonyId` = `BanditsDontDropEpicLoot`). `ModSettings.Reload()` in `OnGameStart`, campaign only.
- Settings: MCM when loaded, else `_Module\ModConfiguration.xml` (`Core\ModSettings.cs`, `Data\ModConfiguration.cs`). Sections `Settings` (`AllowFine` true, `AllowMasterwork` false, `AllowLegendary` false), `TechnicalSettings` (`LoggingEnabled` false); keys = the old MCM property names.
  - Before: MCM `Instance == null` blocked all three qualities (`settings?.AllowX != true`); now the xml defaults apply.
  - New `LoggingEnabled` ("Technical settings", GroupOrder 1, default false).
  - MCM Id `BanditsDontDropEpicLoot` and `FormatType` `json` kept (released). Group "Settings" label kept.
- Logging: new `Diagnostics\BddelLog.cs` → `Modules\BanditsDontDropEpicLoot\logs\`. Debug line when a looted item's quality is removed.
- Texts: new `Core\Texts.cs`; all MCM labels/hints moved there (were plain literals). Added `BDDEL_OboUSm8`, `BDDEL_rOjAjQq`, `BDDEL_ndToSCT`, `BDDEL_LueIWPz`, `BDDEL_rPBOfvB`, `BDDEL_BWmoRao`, `BDDEL_SnGcxSF`, `BDDEL_mt1iFxr`, `BDDEL_xNrw4Dd`, `BDDEL_zJuMrbJ`, `BDDEL_KccMdCs` (English + 12 languages).
- Verified against 1.5.7 source, all unchanged, no `#if`: `DefaultBattleRewardModel.GetLootedItemFromTroop(CharacterObject, float)` (public override), `EquipmentElement(ItemObject, ItemModifier, ItemObject, bool)`, `ItemModifier.ItemQuality`, `ItemQuality`, `CharacterObject.Occupation`, `Occupation.Bandit`.
- No changelog existed: created `_Module\Changelog.txt`, this file, `FEATURES.md`, `.github\copilot-instructions.md`; rewrote `NexusDescription.txt` in the template style.
- Test: `..\Build-AllVersions.ps1`; with and without MCM: bandit loot per quality setting, non-bandit loot unchanged, `ModConfiguration.xml` missing/broken/partial, `logs\` file with Logging for debugging on.
