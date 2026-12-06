using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace BanditsDontDropEpicLoot.Core;

// Read-only rules used by the battle reward model wrapper.
internal static class LootRules
{
    // A bandit's looted item of this quality must lose its quality.
    internal static bool IsRestricted(CharacterObject character, ItemQuality quality) =>
        character.Occupation == Occupation.Bandit && !IsQualityAllowed(quality);

    private static bool IsQualityAllowed(ItemQuality quality) => quality switch
    {
        ItemQuality.Legendary => ModSettings.AllowLegendary,
        ItemQuality.Masterwork => ModSettings.AllowMasterwork,
        ItemQuality.Fine => ModSettings.AllowFine,
        _ => true,
    };
}
