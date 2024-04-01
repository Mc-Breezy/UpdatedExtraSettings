namespace UpdatedExtraSettings.ConfigFiles
{
    public class HackDoorConfigs
    {
        public List<HackDoorSecond> DoorLockInfo = new List<HackDoorSecond>();

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public HackDoorConfigs() 
        {
            internalName = "Test";
            LevelID = 0;
            internalEnabled = false;
            DoorLockInfo = new List<HackDoorSecond>
            {
                new HackDoorSecond()
            };
        }
    }

    public class HackDoorSecond 
    {
        public uint ChainedPuzzleID { get; set; }
        public uint SurvivalWavePopulationSetting { get; set; }
        public uint SurvivalWaveSettingsID { get; set; }
        public bool SpawnEnemyWaveOnHackMiss { get; set; }
        public bool BypassSecurityScan { get; set; }
        public HackDoorSecond() 
        {
            ChainedPuzzleID = 0;
            SurvivalWavePopulationSetting = 0;
            SurvivalWaveSettingsID = 0;
            SpawnEnemyWaveOnHackMiss = false;
        }
    }
}
