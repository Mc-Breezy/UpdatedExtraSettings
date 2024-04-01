using GameData;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.ConfigFiles
{
    internal class TerminalUplinkConfigs
    {
        public List<TerminalUplinkSecondConfig> TerminalUplinkLocations = new List<TerminalUplinkSecondConfig>();

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get;set; }
    }

    public class TerminalUplinkSecondConfig
    {
        public Placements? TerminalPlacement { get; set; }
        public UplinkInfo? UplinkInfo { get; set; }
        public List<WardenObjectiveEventData>? OnUplinkComplete { get; set; }
    }
}
