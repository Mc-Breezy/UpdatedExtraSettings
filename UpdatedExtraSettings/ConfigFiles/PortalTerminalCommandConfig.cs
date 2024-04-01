using GameData;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class PortalTerminalCommandConfig
    {
        public List<PortalTerminalCommandSecondaryConfig> PortalInfo = new List<PortalTerminalCommandSecondaryConfig>();

        public uint LevelID { get; set; }
        public string? internalName { get;set; }
        public bool internalEnabled { get; set; }

        public PortalTerminalCommandConfig() 
        {
            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
            PortalInfo = new List<PortalTerminalCommandSecondaryConfig>()
            {
                new PortalTerminalCommandSecondaryConfig()
            };
        }
    }

    public class PortalTerminalCommandSecondaryConfig
    {
        public Extras.Placements? PortalPlacement { get; set; }
        public Extras.Placements? TerminalPlacement { get; set; }
        public Extras.TerminalCommandInfo? TerminalCommandInfo { get; set; }
        public eDimensionIndex TargetedDimension { get; set; }
        public eLocalZoneIndex TargetedLocalZone { get; set; }
        public bool AddCommandToTerminal { get; set; }

        public List<WardenObjectiveEventData> OnCommandInput = new List<WardenObjectiveEventData>();
        public PortalTerminalCommandSecondaryConfig() 
        {
            PortalPlacement = new Extras.Placements();
            TerminalPlacement = new Extras.Placements();
            TerminalCommandInfo = new Extras.TerminalCommandInfo();
            TargetedDimension = eDimensionIndex.Dimension_1;
            TargetedLocalZone = eLocalZoneIndex.Zone_0;
            AddCommandToTerminal = true;
        }
    }
}
