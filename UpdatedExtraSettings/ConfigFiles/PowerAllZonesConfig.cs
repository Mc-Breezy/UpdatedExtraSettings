using GameData;
using LevelGeneration;
using System.Text.Json.Serialization;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class PowerAllZonesConfig
    {
        [JsonIgnore]
        public int AmountNeeded { get; set; }

        public List<PowerZoneConfig> ZoneInfo = new List<PowerZoneConfig>();

        public string? ObjectiveHeader { get; set; }
        public string? SubObjectiveText { get; set; }
        public bool DisplayObjectiveSlowly { get; set; }
        public float TimeToDisplay { get; set; }
        public ElevatorPowerInfo OnDrop { get; set; }
        public LG_LayerType LayerToComplete { get; set; }

        public uint LevelID { get; set; }
        public bool internalEnabled { get; set; }
        public string? internalName { get; set; }

        public PowerAllZonesConfig() 
        {
            AmountNeeded = 0;
            ZoneInfo.Add(new PowerZoneConfig());
            OnDrop = new ElevatorPowerInfo();
            LevelID = 0;
            internalEnabled = false;
            internalName = "Test";
            ObjectiveHeader = "";
            SubObjectiveText = "";
            DisplayObjectiveSlowly = false;
            TimeToDisplay = 30f;
        }
    }

    public class PowerZoneConfig
    {
        public bool SlowLights { get; set; }
        public float TimeBetweenLights { get; set; }
        public bool DisableConnectedSecurityDoors { get; set; }
        public List<Placements> DoorsToTarget { get; set; }
        public Placements? TargetZone { get; set; }
        public List<WardenObjectiveEventData> EventsOnZonePowered = new List<WardenObjectiveEventData>();

        public List<PowerAllZonesTerminalConfig> TerminalPlacements = new();
        public List<PowerAllZonesGeneratorConfig> GeneratorPlacements = new List<PowerAllZonesGeneratorConfig>();

        public PowerZoneConfig() 
        {
            SlowLights = false;
            TimeBetweenLights = 0;
            DisableConnectedSecurityDoors = false;
            TargetZone = new Placements();
            TerminalPlacements.Add(new PowerAllZonesTerminalConfig());
            GeneratorPlacements.Add(new PowerAllZonesGeneratorConfig());
        }
    }

    public class ElevatorPowerInfo 
    {
        public float TimeTillShutdown { get; set; }
        public List<Placements> ExcludedTerminals = new List<Placements>();
        public List<Placements> ExcludedLights = new List<Placements>();

        public ElevatorPowerInfo() 
        {
            TimeTillShutdown = 5f;
            ExcludedTerminals.Add(new Placements());
        }
    }

    public enum eVerificationType
    {
        None,
        TerminalCommand,
        VerificationCode
    }
}
