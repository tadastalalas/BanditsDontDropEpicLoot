using BanditsDontDropEpicLoot.Core;
using BanditsDontDropEpicLoot.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;

namespace BanditsDontDropEpicLoot.Patches;

// BDDEL-FEATURE: Bandit loot loses its Fine / Masterwork / Legendary quality unless allowed | gate: setting:AllowFine/AllowMasterwork/AllowLegendary | Postfix: strips the quality from the item vanilla picked
[HarmonyPatch(typeof(DefaultBattleRewardModel), nameof(DefaultBattleRewardModel.GetLootedItemFromTroop))]
internal class DefaultBattleRewardModelPatch
{
    private static void Postfix(CharacterObject character, ref EquipmentElement __result)
    {
        if (character == null || __result.ItemModifier == null) return;
        if (!LootRules.IsRestricted(character, __result.ItemModifier.ItemQuality)) return;

        if (ModSettings.LoggingEnabled) BddelLog.Debug("Removed " + __result.ItemModifier.ItemQuality + " from " + __result.Item?.StringId + " looted from " + character.StringId + ".");
        __result = new EquipmentElement(__result.Item, null, null, false);
    }
}
