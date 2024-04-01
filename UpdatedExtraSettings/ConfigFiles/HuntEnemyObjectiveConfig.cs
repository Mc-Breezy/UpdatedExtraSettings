using LevelGeneration;
using Localization;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class HuntEnemyObjectiveConfig
    {
        public uint EnemyID { get; set; }
        public bool ShowCustomProgressionMessage { get; set; }
        public LocalizedText ProgressionHeader { get; set; }
        public LocalizedText ProgressionBody { get; set; }
        public bool ShowWardenIntel { get; set; }
        public string? MessageOnKill { get; set; }
        public bool UseOnBossDeathEvents { get; set; }
        public int NumberOfKillsNeeded { get; set; }
        public bool CompleteObjective { get; set; }
        public LG_LayerType TargetedObjectiveLayer { get; set; }
        public List<Extras.KillEvent> EventsOnKill = new List<Extras.KillEvent>();

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public HuntEnemyObjectiveConfig() 
        {
            EnemyID = 0;
            ShowWardenIntel = true;
            MessageOnKill = "ENEMY KILLED! {0}/{1}";
            ShowCustomProgressionMessage = false;
            UseOnBossDeathEvents = false;
            NumberOfKillsNeeded = 0;
            CompleteObjective = true;
            TargetedObjectiveLayer = LG_LayerType.MainLayer;
            EventsOnKill.Add(new Extras.KillEvent());
            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
        }
    }
}
