using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class RandomAlarmConfig
    {
        public List<RandomAlarmSecondConfig> ScanInfo = new List<RandomAlarmSecondConfig>();

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public RandomAlarmConfig() 
        {
            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
            ScanInfo = new List<RandomAlarmSecondConfig>() 
            {
                new RandomAlarmSecondConfig()
            };
        }
    }

    public class RandomAlarmSecondConfig
    {
        public List<WeightedItem> PossibleChainedPuzzleIDs = new List<WeightedItem>();
        public RandomCheckpointInfo CheckpointScanInfo = new RandomCheckpointInfo();
        public uint ChainedPuzzleToChange { get; set; }

        public RandomAlarmSecondConfig()
        {
            PossibleChainedPuzzleIDs = new List<WeightedItem>()
            {
                new WeightedItem()
            };
        }
    }

    public class RandomCheckpointInfo
    {
        public List<WeightedItem> CheckpointChainedpuzzleIDs = new List<WeightedItem>();
        public bool ChangeCheckpointScan { get; set; }
        public Placements? DoorLocation { get; set; }
        public RandomCheckpointInfo() 
        {
            CheckpointChainedpuzzleIDs = new List<WeightedItem>()
            {
                new WeightedItem()
            };
            DoorLocation = new Placements();
        }
    }
}
