using GameData;
using LevelGeneration;
using Localization;
using System.Text.Json.Serialization;
using UnityEngine;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class Extras
    {
        public class Placements 
        {
            public LG_LayerType Layer { get; set; }
            public eLocalZoneIndex ZoneIndex { get; set; }
            public eDimensionIndex DimensionIndex { get; set; }
            public int AreaIndex { get; set; }
            public int GenTermIndex { get; set; }
            public bool Random { get; set; }
        }

        public class TerminalCommandInfo
        {
            public string? TerminalCommand { get; set; } = "";
            public LocalizedText? CommandDescription { get; set;}
            public uint ChainedPuzzleID { get; set;}
            public uint ChainedPuzzleMidID { get; set;}
            public TERM_Command TerminalCommandSlot { get; set; } = TERM_Command.UniqueCommand1;

        }

        public class UplinkInfo
        {
            public uint ChainedPuzzleToStart { get; set;}
            public uint NumberOfRounds { get; set; }
            public bool IsCorrupted { get; set; }
            public bool RandomReceiver { get; set; }
            public Placements? ReceiverPlacement { get; set; }
            public List<GenericEnemyWaveData>? EnemyWaveData { get; set; }

            public UplinkInfo()
            {
                NumberOfRounds = 1;
                IsCorrupted = false;
                ReceiverPlacement = new Placements();
                EnemyWaveData = new ();
            }

        }

        public class EnemyWaveInfo
        {
            public uint SurvivalWaveSettingsID { get; set; }
            public uint SurvivalWavePopulationID { get; set; }
            public SurvivalWaveSpawnType WaveSpawnType { get; set; }
            public bool OverrideSpawnZone { get; set; }
            public Placements? SpawnSettings { get; set; }
            public float Delay { get; set; }
            public int AreaDistance { get; set; }
            public bool PlayScreamOnSpawn { get; set; }

            public EnemyWaveInfo()
            {
                SurvivalWaveSettingsID = 3;
                SurvivalWavePopulationID = 7;
                WaveSpawnType = SurvivalWaveSpawnType.ClosestToSuppliedNodeButNoBetweenPlayers;
                OverrideSpawnZone = false;
                SpawnSettings = new Placements();
                Delay = 0;
                AreaDistance = 2;
                PlayScreamOnSpawn = true;
            }
        }

        public class LightOptions
        {
            public float LightBlink { get; set; }
            public float LightIntensity { get; set; }
            public UnityEngine.Color LightColor { get; set; }
        }

        public class ReactorTerminalSettings
        {
            public Placements? TerminalPlacement { get; set; }
            public TerminalCommandInfo? CommandInfo { get; set; }
            public UplinkInfo? UplinkInfo { get; set; }
            public string? TerminalGatherDownloadText { get; set; }
            public string? TerminalGatherDownloadCompleteText { get; set; }
            public float DownloadTime { get; set; }
            public List<List<WardenObjectiveEventData>> EventsOnComplete = new ();

            [JsonIgnore]
            public eTerminalSetup TerminalSetup { get; set; }
            public ReactorTerminalSettings() 
            {
                TerminalPlacement = new Placements();
                CommandInfo = new TerminalCommandInfo();
                UplinkInfo = new UplinkInfo();
            }
        }

        public class HSUActivatorPlacement
        {
            public Placements? ActivatorPlacement { get; set; }

            public uint[] ItemIDsForActivator = new uint[2];
            public uint ChainedPuzzleID { get; set; }
            public Vector3 ScanPosition { get; set; }
            public bool RequireItemInExitScan { get; set; }
            public bool CanTakeOutItem { get; set; }
            public bool CanUseAgainForWave { get; set; }
            public eCarryItemInsertTargetType TargetType { get; set; }
            public HSUActivatorPlacement()
            {
                ActivatorPlacement = new Placements();
                ItemIDsForActivator = new uint[2] { 137, 141 };
                ChainedPuzzleID = 4;
                ScanPosition = new Vector3();
                RequireItemInExitScan = false;
            }
        }

        public class ReactorGenPlacement
        {
            public Placements? GenPlacement { get; set; }
            public List<List<WardenObjectiveEventData>> EventsOnComplete = new ();

            public ReactorGenPlacement() 
            {
                GenPlacement = new Placements();
            }
        }

        public class PowerAllZonesTerminalConfig 
        {
            public eVerificationType VerificationType { get; set; }
            public Placements? TerminalPlacement { get; set; }
            public TerminalCommandInfo? TerminalCommandInfo { get; set; }
            public Placements? VerificationTerminalPlacement { get; set; }
            public TerminalCommandInfo? VerificationCommandInfo { get; set; }

            public PowerAllZonesTerminalConfig()
            {
                VerificationType = eVerificationType.None;
                TerminalPlacement = new Placements();
                TerminalCommandInfo = new TerminalCommandInfo();
                VerificationTerminalPlacement = new Placements();
                VerificationCommandInfo = new TerminalCommandInfo();
            }
        }

        public class PowerAllZonesGeneratorConfig
        {
            public Placements? GeneratorPlacement { get; set; }
            public bool PowerTerminal { get; set; }
            public bool isObjective { get; set; }
            public string? MessageOnPower { get; set; }
            public List<Placements> TerminalsToPower = new List<Placements>();

            public PowerAllZonesGeneratorConfig()
            {
                GeneratorPlacement = new Placements();
                PowerTerminal = false;
                isObjective = false;
                MessageOnPower = "POWER RESTORED TO {0}"; //{0} will be the names of all terminals
                TerminalsToPower.Add(new Placements());
            }
        }

        public class HSUPlacement
        {
            public Placements? ActivatorPlacement { get; set; }
            public List<List<WardenObjectiveEventData>> EventsOnComplete = new();

            public HSUPlacement()
            {
                ActivatorPlacement = new Placements();
            }
        }

        public class GeneratorInfo
        {
            public LG_Zone? GenZone { get; set; }
            public List<LG_PowerGenerator_Core> GenCores = new List<LG_PowerGenerator_Core>();

            public GeneratorInfo(LG_Zone _Zone, LG_PowerGenerator_Core _Core)
            {
                GenZone = _Zone;
                GenCores.Add(_Core);
            }
        }

        public class KillEvent
        {
            public int KillRequirement { get; set; }
            public List<WardenObjectiveEventData> Events = new List<WardenObjectiveEventData>();

            public KillEvent() 
            {
                KillRequirement = 0;
            }
        }

        public class WeightedItem
        {
            public uint puzzleID { get; set; }
            public float weight { get; set; }
        }

        public enum eReactorEventType 
        {
            None,
            Generator,
            TerminalUplink,
            BackdoorCommand,
            TerminalGather,
            InsertBigPickup
        }

        public enum eTerminalSetup
        {
            BackdoorCommand,
            TerminalGather
        }

        public struct DummyStruct { }
    }
}
