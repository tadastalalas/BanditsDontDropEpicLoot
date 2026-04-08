using HarmonyLib;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;


namespace BanditsDontDropEpicLoot
{
    public class SubModule : MBSubModuleBase
    {
        private Harmony _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            _harmony = new Harmony("BanditsDontDropEpicLoot");
            _harmony.PatchAll();
        }

        protected override void OnSubModuleUnloaded()
        {
            _harmony?.UnpatchAll("BanditsDontDropEpicLoot");
            base.OnSubModuleUnloaded();
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot() => base.OnBeforeInitialModuleScreenSetAsRoot();
    }

    [HarmonyPatch(typeof(DefaultBattleRewardModel), nameof(DefaultBattleRewardModel.GetLootedItemFromTroop))]
    public static class GetLootedItemFromTroopPatch
    {
        public static void Postfix(CharacterObject character, ref EquipmentElement __result)
        {
            if (__result.ItemModifier == null)
                return;

            if (character.Occupation == Occupation.Bandit)
            {
                var settings = ModSettings.Instance;
                var quality = __result.ItemModifier.ItemQuality;

                bool shouldRestrict = quality switch
                {
                    ItemQuality.Legendary => settings?.AllowLegendary != true,
                    ItemQuality.Masterwork => settings?.AllowMasterwork != true,
                    ItemQuality.Fine => settings?.AllowFine != true,
                    _ => false
                };

                if (shouldRestrict)
                {
                    __result = new EquipmentElement(__result.Item, null, null, false);
                }
            }
        }
    }

    public class ModSettings : AttributeGlobalSettings<ModSettings>
    {
        public override string Id => "BanditsDontDropEpicLoot";
        public override string DisplayName => "Bandits Don't Drop Epic Loot";
        public override string FolderName => "BanditsDontDropEpicLoot";
        public override string FormatType => "json";

        [SettingPropertyBool("Bandits Drop Fine Quality Items", HintText = "Allow bandits to drop Fine quality items. [Default: true]", Order = 0, RequireRestart = false)]
        [SettingPropertyGroup("Settings", GroupOrder = 0)]
        public bool AllowFine { get; set; } = true;

        [SettingPropertyBool("Bandits Drop Masterwork Quality Items", HintText = "Allow bandits to drop Masterwork quality items. [Default: false]", Order = 1, RequireRestart = false)]
        [SettingPropertyGroup("Settings", GroupOrder = 0)]
        public bool AllowMasterwork { get; set; } = false;

        [SettingPropertyBool("Bandits Drop Legendary Quality Items", HintText = "Allow bandits to drop Legendary quality items. [Default: false]", Order = 2, RequireRestart = false)]
        [SettingPropertyGroup("Settings", GroupOrder = 0)]
        public bool AllowLegendary { get; set; } = false;
    }
}