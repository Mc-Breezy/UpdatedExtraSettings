using GTFO.API;
using HarmonyLib;
using UpdatedExtraSettings.GameScripts;
using UpdatedExtraSettings.GameScripts.HackDoors;
using UpdatedExtraSettings.GameScripts.TerminalPortal;
using UpdatedExtraSettings.GameScripts.TimedDoors;
using UpdatedExtraSettings.GameScripts.WardenObjectives;
using UpdatedExtraSettings.Patches;
using UpdatedExtraSettings.Patches.ActionClasses;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Managers
{
    public class ResetManager
    {
        //public static List<HackDoorScript> HackDoorScripts = new List<HackDoorScript>();
        //public static List<TerminalPortalScript> TerminalPortalScripts = new List<TerminalPortalScript>();
        //public static List<ReactorEventScript> ReactorEventScripts = new List<ReactorEventScript>();
        public static List<HSUActivatorScript> HSUActivatorScripts = new List<HSUActivatorScript>();
        //public static List<TimedDoorScript> TimedDoorScripts = new List<TimedDoorScript>();
        public static List<ICheckpointEvent> CheckpointEvents = new List<ICheckpointEvent>();


        public static void StartGame()
        {
            BuilderActions.OnBuild += ClearDictionaries;
            OnCheckPointLoad.OnCheckpointReload += OnCheckpointReload;
            OnCheckPointSaved.OnCheckpointStored += OnCheckpointStored;
        }

        private static void ClearDictionaries()
        {
            Generator_Core_Setup_PF.GenInfo.Clear();
            //HackDoorScripts.Clear();
            //TerminalPortalScripts.Clear();
            //ReactorEventScripts.Clear();
            HSUActivatorScripts.Clear();
            //TimedDoorScripts.Clear();
            PluginSetup.LogSource.LogDebug("Clearing dictionaries for ResetManager");
        }

        private static void OnCheckpointReload()
        {
            EnemyActions.OnCheckpointReload();

            if (CheckpointEvents.Count > 0)
                for (int i = 0; i < CheckpointEvents.Count; i++)
                    CheckpointEvents[i].OnCheckpointReload();
            if (HSUActivatorScripts.Count > 0)
                for (int HSUAi = 0; HSUAi < HSUActivatorScripts.Count; HSUAi++)
                    HSUActivatorScripts[HSUAi].OnCheckpoint();
            /*
            if (HackDoorScripts.Count > 0)
                for (int Hi = 0; Hi < HackDoorScripts.Count; Hi++)
                    HackDoorScripts[Hi].OnCheckPoint();
            if (TerminalPortalScripts.Count > 0)
                for (int TPi = 0; TPi < TerminalPortalScripts.Count; TPi++)
                    TerminalPortalScripts[TPi].OnCheckPoint();
            if (ReactorEventScripts.Count > 0)
                for (int RESi = 0; RESi < ReactorEventScripts.Count; RESi++)
                    ReactorEventScripts[RESi].OnCheckPoint();
            if (TimedDoorScripts.Count > 0)
                for (int TDSi = 0; TDSi < TimedDoorScripts.Count; TDSi++)
                    TimedDoorScripts[TDSi].OnCheckpoint();
            */
            PluginSetup.LogSource.LogDebug("RESET MANAGER: Oncheckpointreload");
        }

        private static void OnCheckpointStored()
        {
            EnemyActions.OnCheckpointStored();

            if (CheckpointEvents.Count > 0)
                for (int i = 0; i < CheckpointEvents.Count; i++)
                    CheckpointEvents[i].OnCheckpointStored();
            /*
            if (TimedDoorScripts.Count > 0)
                for (int TDSi = 0; TDSi < TimedDoorScripts.Count; TDSi++)
                    TimedDoorScripts[TDSi].OnCheckpointStored();
            */
            PluginSetup.LogSource.LogDebug("RESET MANAGER: Oncheckpointstored");
        }
    }

    [HarmonyPatch(typeof(CheckpointManager), "ReloadCheckpoint")]
    public class OnCheckPointLoad
    {
        public static void Postfix() 
        {
            SyncInvoke();
            NetworkAPI.InvokeEvent("Sync_Checkpoint_Reload", ExtraManager.DummyStruct);
        }

        public static void SyncInvoke() => OnCheckpointReload?.Invoke();

        public static Action? OnCheckpointReload;
    }

    [HarmonyPatch(typeof(CheckpointManager), "StoreCheckpoint")]
    public class OnCheckPointSaved
    {
        public static void Postfix()
        {
            SyncInvoke();
            NetworkAPI.InvokeEvent("Sync_Checkpoint_Saved", ExtraManager.DummyStruct);
        }

        public static void SyncInvoke() => OnCheckpointStored?.Invoke();

        public static Action? OnCheckpointStored;
    }
}
