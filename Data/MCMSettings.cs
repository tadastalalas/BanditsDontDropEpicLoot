using BanditsDontDropEpicLoot.Core;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace BanditsDontDropEpicLoot.Data;

// Used only when MCM is loaded. The only file that may use MCM types.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id and format: changing either resets every player's saved settings.
    private const string SettingsId = ModInfo.ModuleId;
    private const string SaveFormat = "json";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.AllowFine, Order = 0, RequireRestart = false, HintText = Texts.Ids.AllowFineHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool AllowFine { get; set; } = ModConfiguration.AllowFineDefault;

    [SettingPropertyBool(Texts.Ids.AllowMasterwork, Order = 1, RequireRestart = false, HintText = Texts.Ids.AllowMasterworkHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool AllowMasterwork { get; set; } = ModConfiguration.AllowMasterworkDefault;

    [SettingPropertyBool(Texts.Ids.AllowLegendary, Order = 2, RequireRestart = false, HintText = Texts.Ids.AllowLegendaryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool AllowLegendary { get; set; } = ModConfiguration.AllowLegendaryDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 1)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}
