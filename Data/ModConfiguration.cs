namespace BanditsDontDropEpicLoot.Data;

// Shape of ModConfiguration.xml and the only place where defaults live (MCMSettings uses them too).
// No number settings: nothing to clamp.
public class ModConfiguration
{
    public const bool AllowFineDefault = true;
    public const bool AllowMasterworkDefault = false;
    public const bool AllowLegendaryDefault = false;
    public const bool LoggingEnabledDefault = false;

    public SettingsSection Settings { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    public class SettingsSection
    {
        public bool AllowFine { get; set; } = AllowFineDefault;
        public bool AllowMasterwork { get; set; } = AllowMasterworkDefault;
        public bool AllowLegendary { get; set; } = AllowLegendaryDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
