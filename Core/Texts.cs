using TaleWorlds.Localization;

namespace BanditsDontDropEpicLoot.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=BDDEL_OboUSm8}Bandits Don't Drop Epic Loot";
        public const string GroupMain = "{=BDDEL_rOjAjQq}Settings";
        public const string AllowFine = "{=BDDEL_ndToSCT}Bandits Drop Fine Quality Items";
        public const string AllowFineHint = "{=BDDEL_LueIWPz}Allow bandits to drop Fine quality items. [Default: true]";
        public const string AllowMasterwork = "{=BDDEL_rPBOfvB}Bandits Drop Masterwork Quality Items";
        public const string AllowMasterworkHint = "{=BDDEL_BWmoRao}Allow bandits to drop Masterwork quality items. [Default: false]";
        public const string AllowLegendary = "{=BDDEL_SnGcxSF}Bandits Drop Legendary Quality Items";
        public const string AllowLegendaryHint = "{=BDDEL_mt1iFxr}Allow bandits to drop Legendary quality items. [Default: false]";
        public const string GroupTechnical = "{=BDDEL_xNrw4Dd}Technical settings";
        public const string LoggingEnabled = "{=BDDEL_zJuMrbJ}Logging for debugging";
        public const string LoggingEnabledHint = "{=BDDEL_KccMdCs}Logging for debugging (English only). [Default: false]";
        #endregion
    }
}
