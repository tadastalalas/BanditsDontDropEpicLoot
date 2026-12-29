using BanditsDontDropEpicLoot.Core;
using BanditsDontDropEpicLoot.Data;

namespace BanditsDontDropEpicLoot.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool AllowFine() => MCMSettings.Instance?.AllowFine ?? ModConfiguration.AllowFineDefault;

    internal override bool AllowMasterwork() => MCMSettings.Instance?.AllowMasterwork ?? ModConfiguration.AllowMasterworkDefault;

    internal override bool AllowLegendary() => MCMSettings.Instance?.AllowLegendary ?? ModConfiguration.AllowLegendaryDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
