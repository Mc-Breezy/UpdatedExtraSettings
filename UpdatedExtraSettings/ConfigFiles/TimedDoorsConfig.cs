using Localization;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class TimedDoorsConfig
    {
        public List<TimedDoorsSecondConfig> DoorsInfo = new List<TimedDoorsSecondConfig>();

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public TimedDoorsConfig() 
        {
            DoorsInfo = new List<TimedDoorsSecondConfig>() 
            {
                new TimedDoorsSecondConfig()
            };

            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
        }
    }

    public class TimedDoorsSecondConfig
    {
        public List<Extras.EnemyWaveInfo> EnemyWaves = new List<Extras.EnemyWaveInfo>();
        public Extras.Placements? TerminalPlacement { get; set; }
        public Extras.TerminalCommandInfo? TerminalCommand { get; set; }
        public Extras.Placements? DoorLocation { get; set; }
        public string OnDoorUnlockMessage { get; set; }
        public string DoorText { get; set; }
        public string UIMessage { get; set; }
        public float TimeUntilUnlock { get; set; }
        public bool OpenDoor { get;set; }

        public TimedDoorsSecondConfig()
        {
            EnemyWaves = new List<Extras.EnemyWaveInfo>()
            {
                new Extras.EnemyWaveInfo()
            };
            TerminalPlacement = new Extras.Placements();
            TerminalCommand = new Extras.TerminalCommandInfo();
            DoorLocation = new Extras.Placements();
            TimeUntilUnlock = 0;
            OpenDoor = false;
            OnDoorUnlockMessage = "Door to [ZONE_0] has been unlocked";
            DoorText = "<color=red>//ERROR: DOOR BROKEN! USE {0} TO FIX</color>";
            UIMessage = "TIME UNTIL REPAIR:";
        }
    }
}
