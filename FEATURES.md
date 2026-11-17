# BanditsDontDropEpicLoot — Features

| Feature | Gate | File |
|---|---|---|
| Fine quality items looted from bandits lose their quality unless allowed | setting:AllowFine | `Patches\DefaultBattleRewardModelPatch.cs`, `Core\LootRules.cs` |
| Masterwork quality items looted from bandits lose their quality unless allowed | setting:AllowMasterwork | `Patches\DefaultBattleRewardModelPatch.cs`, `Core\LootRules.cs` |
| Legendary quality items looted from bandits lose their quality unless allowed | setting:AllowLegendary | `Patches\DefaultBattleRewardModelPatch.cs`, `Core\LootRules.cs` |
| Settings: MCM when loaded, otherwise ModConfiguration.xml | always | `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs`, `_Module\ModConfiguration.xml` |
| Log file (problems always, debug lines only when enabled) | setting:LoggingEnabled | `Diagnostics\BddelLog.cs`, `Core\ModInfo.cs` |
| Localization (English + 12 languages) | — | `Core\Texts.cs`, `_Module\ModuleData\Languages\` |
