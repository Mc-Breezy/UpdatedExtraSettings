using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using GTFO.API;
using GTFO.API.JSON.Converters;
using HarmonyLib;
using InjectLib.JsonNETInjection;
using InjectLib.JsonNETInjection.Supports;
using MTFO.Managers;
using System.Diagnostics;
using System.Text.Json;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts.Misc;

namespace UpdatedExtraSettings.PluginInfo
{
    [BepInPlugin("com.Breeze.ExtraSettings", "ExtraSettings", "0.0.1")]
    [BepInDependency("GTFO.InjectLib", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInProcess("GTFO.exe")]
    public class PluginSetup : BasePlugin
    {
        public override void Load()
        {
            LogSource = Log;
            if (!Directory.Exists(ExtraSettingsPath)) 
                Directory.CreateDirectory(ExtraSettingsPath);
            m_Harmony = new("UpdatedExtraSettings");
            m_Harmony.PatchAll();
            SerializerOptions.Converters.Add(new LocalizedTextConverter());
            SerializerOptions.Converters.Add(new Vector3Converter());
            SerializerOptions.Converters.Add(new Vector2Converter());
            SerializerOptions.Converters.Add(new ColorConverter());
            SerializerOptions.Converters.Add(new InjectLibConnector());
            CustomEnumsHandler.Inject();
            JsonInjector.SetConverter(new EventTypeConverter());
            JsonInjector.AddHandler(new EventDataHandler());
            JsonInjector.AddHandler(new ItemDataHandler());
            LoadConfigFiles();
            AssetAPI.OnAssetBundlesLoaded += LoadAssets;
            Log.LogDebug("ExtraSettings has loaded!");
        }

        private static void LoadAssets()
        {
            PrefabAPI.CreateConsumableInstance<ConsumableSentry>("Assets/MyPrefabs/Consumable_Sentry.prefab");
        }

        public static void LoadConfigFiles()
        {
            Stopwatch sw = Stopwatch.StartNew();
            HackDoorConfigSetup.Load();
            TerminalPortalConfigSetup.Load();
            ReactorWaveEventsConfigSetup.Load();
            TimedDoorsConfigSetup.Load();
            HuntEnemiesConfigSetup.Load();
            CustomTScansConfigSetup.Load();
            RandomAlarmConfigSetup.Load();
            CustomEnemySpawnsConfigSetup.Load();
            PowerAllZonesConfigSetup.Load();
            MiscConfigSetup.Load();
            sw.Stop();
            LogSource.LogDebug("It took " + sw.ElapsedMilliseconds + " ms to load all the configs");
        }

        public static ManualLogSource? LogSource;
        public static Harmony? m_Harmony;
        public static string ExtraSettingsPath = Path.Combine(ConfigManager.CustomPath, "ExtraSettings");
        public static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions() 
        {
            ReadCommentHandling = JsonCommentHandling.Skip,
            PropertyNameCaseInsensitive = true,
            IncludeFields = true,
            AllowTrailingCommas = true,
            WriteIndented = true
        };
    }

    public class HackDoorConfigSetup
    {
        static string Name { get; } = "HackSecurityDoor.json";

        static List<HackDoorConfigs>? Configs;
        public static Dictionary<uint, List<HackDoorSecond>>? EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<HackDoorConfigs>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<HackDoorConfigs>
                {
                    new HackDoorConfigs()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].DoorLockInfo);
        }
    }

    public class TerminalPortalConfigSetup
    {
        public static string Name { get; } = "TerminalPortal.json";
        static List<PortalTerminalCommandConfig>? Configs;
        public static Dictionary<uint, List<PortalTerminalCommandSecondaryConfig>> EnabledConfigs = new ();

        public static void Load() 
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<PortalTerminalCommandConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<PortalTerminalCommandConfig>()
                {
                    new PortalTerminalCommandConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].PortalInfo);
        }
    }

    public class ReactorWaveEventsConfigSetup
    {
        public static string Name { get; } = "ReactorEvents.json";
        private static List<CustomReactorEventsConfig>? Configs;
        public static Dictionary<uint, List<ReactorPlacementConfig>> EnabledConfigs = new ();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<CustomReactorEventsConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<CustomReactorEventsConfig>()
                {
                    new CustomReactorEventsConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].ReactorInfos);
        }
    }

    public class TimedDoorsConfigSetup
    {
        public static string Name { get; } = "TimedDoors.json";
        private static List<TimedDoorsConfig>? Configs;
        public static Dictionary<uint, List<TimedDoorsSecondConfig>> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<TimedDoorsConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<TimedDoorsConfig>()
                {
                    new TimedDoorsConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].DoorsInfo);
        }
    }

    public class HuntEnemiesConfigSetup
    {
        public static string Name { get; } = "HuntEnemies.json";
        private static List<HuntEnemyObjectiveConfig>? Configs;
        public static Dictionary<uint, HuntEnemyObjectiveConfig> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<HuntEnemyObjectiveConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<HuntEnemyObjectiveConfig>()
                {
                    new HuntEnemyObjectiveConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i]);
        }
    }

    public class CustomTScansConfigSetup
    {
        public static string Name { get; } = "CustomTScans.json";
        private static List<MovableScanConfig>? Configs;
        public static Dictionary<uint, List<SecondaryMovableScansConfig>> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<MovableScanConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<MovableScanConfig>()
                {
                    new MovableScanConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].ScansInformation);
        }
    }

    public class RandomAlarmConfigSetup
    {
        public static string Name { get; } = "RandomAlarms.json";
        private static List<RandomAlarmConfig>? Configs;
        public static Dictionary<uint, List<RandomAlarmSecondConfig>> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<RandomAlarmConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<RandomAlarmConfig>()
                {
                    new RandomAlarmConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].ScanInfo);
        }
    }

    public class CustomEnemySpawnsConfigSetup
    {
        public static string Name { get; } = "EnemySpawns.json";
        private static List<CustomEnemySpawnsConfig>? Configs;
        public static Dictionary<uint, GroupInfo> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<CustomEnemySpawnsConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<CustomEnemySpawnsConfig>()
                {
                    new CustomEnemySpawnsConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i].GroupSpawns);
        }
    }

    public class PowerAllZonesConfigSetup
    {
        public static string Name { get; } = "PowerZones.json";
        private static List<PowerAllZonesConfig>? Configs;
        public static Dictionary<uint, PowerAllZonesConfig> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<PowerAllZonesConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<PowerAllZonesConfig>()
                {
                    new PowerAllZonesConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i]);
        }
    }

    public class MiscConfigSetup
    {
        public static string Name { get; } = "Misc.json";
        private static List<MiscConfig>? Configs;
        public static Dictionary<uint, MiscConfig> EnabledConfigs = new();

        public static void Load()
        {
            string jsonPath = Path.Combine(PluginSetup.ExtraSettingsPath, Name);
            if (File.Exists(jsonPath))
            {
                Configs = JsonSerializer.Deserialize<List<MiscConfig>>(File.ReadAllText(jsonPath), PluginSetup.SerializerOptions);
                PluginSetup.LogSource.LogDebug(Name + " has loaded successfully");
            }
            else
            {
                Configs = new List<MiscConfig>()
                {
                    new MiscConfig()
                };
                string jsonOutput = JsonSerializer.Serialize(Configs, PluginSetup.SerializerOptions);
                File.WriteAllText(jsonPath, jsonOutput);
                PluginSetup.LogSource.LogWarning(Name + " did not exist, creating it now");
            }
            EnabledConfigs.Clear();
            int count = Configs.Count;
            for (int i = 0; i < count; i++)
                if (Configs[i].internalEnabled)
                    EnabledConfigs.Add(Configs[i].LevelID, Configs[i]);
        }
    }
}
