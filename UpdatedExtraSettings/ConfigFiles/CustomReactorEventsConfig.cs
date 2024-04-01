using LevelGeneration;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class CustomReactorEventsConfig
    {
        public List<ReactorPlacementConfig> ReactorInfos = new List<ReactorPlacementConfig>();
        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public CustomReactorEventsConfig() 
        {
            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
            ReactorInfos = new List<ReactorPlacementConfig>
            {
                new ReactorPlacementConfig()
            };
        }
    }

    public class ReactorPlacementConfig
    {
        public List<ReactorEventsConfig> WaveInfo = new List<ReactorEventsConfig>();
        public Extras.Placements? ReactorPlacement { get; set; }
        public List<Extras.HSUActivatorPlacement>? ActivatorInfo { get; set; }
        public bool Malfunction { get; set; }
        public float ReactorMalfunctionTimer { get; set; }
        public string? ReactorMalfunctionGUI { get; set; }
        public bool ChangeLights { get; set; }
        public Extras.LightOptions? lightOptions { get; set; }

        public ReactorPlacementConfig()
        {
            WaveInfo = new List<ReactorEventsConfig>()
            {
                new ReactorEventsConfig()
            };
            ReactorPlacement = new Extras.Placements();
            ActivatorInfo = new List<Extras.HSUActivatorPlacement>()
            {
                new Extras.HSUActivatorPlacement()
            };
            Malfunction = false;
            ReactorMalfunctionTimer = 0;
            ChangeLights = false;
            lightOptions = new Extras.LightOptions();
        }
    }

    public class ReactorEventsConfig
    {
        public int WaveNumber { get; set; }
        public bool AutoVerify { get; set; }
        public bool EndGameOnVerifyFail { get; set; }
        public bool GoToState { get; set; }
        public eReactorInteraction TargetState { get; set; }
        public string? GuiMessage { get; set; }
        public string? CompletedObjectiveMessage { get; set; }
        public int AmountNeeded { get; set; }
        public Extras.eReactorEventType EventType { get; set; }
        public List<Extras.ReactorTerminalSettings> TerminalPlacements = new List<Extras.ReactorTerminalSettings>();
        public List<Extras.ReactorGenPlacement> GeneratorPlacements = new List<Extras.ReactorGenPlacement>();
        public List<Extras.HSUPlacement> HSUActivatorPlacements = new List<Extras.HSUPlacement>();

        public ReactorEventsConfig() 
        {
            WaveNumber = 0;
            AutoVerify = false;
            EndGameOnVerifyFail = false;
            GoToState = false;
            TargetState = eReactorInteraction.Finish_startup;
            GuiMessage = "";
            AmountNeeded = 0;
            EventType = Extras.eReactorEventType.Generator;
            TerminalPlacements = new List<Extras.ReactorTerminalSettings>()
            {
                new Extras.ReactorTerminalSettings()
            };
            GeneratorPlacements = new List<Extras.ReactorGenPlacement>()
            {
                new Extras.ReactorGenPlacement()
            };
            HSUActivatorPlacements = new List<Extras.HSUPlacement>()
            {
                new Extras.HSUPlacement()
            };
        }
    }
}
