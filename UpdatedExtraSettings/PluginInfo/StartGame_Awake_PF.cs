using GameData;
using GTFO.API;
using GTFO.Exlude.Test;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UpdatedExtraSettings.GameScripts;
using UpdatedExtraSettings.GameScripts.HackDoors;
using UpdatedExtraSettings.GameScripts.Misc;
using UpdatedExtraSettings.GameScripts.PowerAllZones;
using UpdatedExtraSettings.GameScripts.ReactorEvents;
using UpdatedExtraSettings.GameScripts.TerminalPortal;
using UpdatedExtraSettings.GameScripts.TimedDoors;
using UpdatedExtraSettings.GameScripts.WardenObjectives;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.PowerOnZones;
using UpdatedExtraSettings.Managers.ScanManagers;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.PluginInfo
{
    [HarmonyPatch(typeof(StartMainGame), "Awake")]
    internal class StartGame_Awake_PF
    {
        public static void Postfix()
        {
            foreach (Type Monobehavior in GameScripts)
                ClassInjector.RegisterTypeInIl2Cpp(Monobehavior);

            PluginSetup.LogSource.LogDebug("StartGame_Awake");
            ResetManager.StartGame();
            LevelGenActions.SetupActions();
            TerminalActions.SetupActions();
            EnemyActions.SetupActions();
            ChainedPuzzleActions.SetupActions();
            NetworkTransmission.SetupNetworkEvents();
            _ = new PowerZoneObjectiveManager();
            _ = new SyncScanManager();
            //AssetAPI.OnAssetBundlesLoaded += (() => AttachShadersToObjects());
            //AssetShardManager.OnEnemyAssetsLoaded += (Action)(() => FindPouncerData());
        }

        public static List<Type> GameScripts = new List<Type>()
        {
            typeof(HackDoorScript),
            typeof(TerminalPortalScript),
            typeof(ReactorEventScript),
            typeof(TerminalBackdoorScript),
            typeof(ReactorGenScript),
            typeof(UplinkScript),
            typeof(HSUActivatorScript),
            typeof(TimedDoorScript),
            typeof(PowerZoneTerminalScript),
            typeof(PowerZoneGeneratorScript),
            typeof(WorldInteractionCheckerScript),
            typeof(ConsumableSentry),
            typeof(BlindScript),
            typeof(TestScript)
        };

        private static void FindPouncerData()
        {

        }

        private static void AttachShadersToObjects()
        {

        }
    }


    [HarmonyPatch(typeof(GameDataInit), "ReInitialize")]
    internal class GameDataInit_ReInitialize
    {
        public static void Prefix()
        {
            PluginSetup.LoadConfigFiles();
            PluginSetup.LogSource.LogDebug("Reloading config files");
        }
    }
}
