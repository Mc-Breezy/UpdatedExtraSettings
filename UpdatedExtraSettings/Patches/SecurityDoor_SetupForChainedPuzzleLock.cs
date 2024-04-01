using ChainedPuzzles;
using HarmonyLib;
using LevelGeneration;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;
using static LevelGeneration.LG_SecurityDoor;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_SecurityDoor), "SetupChainedPuzzleLock")]
    internal class SecurityDoor_SetupForChainedPuzzleLock
    {
        public static bool Prefix(ref uint puzzleDataId)
        {
            if (!RandomAlarmConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return true;

            List<RandomAlarmSecondConfig> configs = RandomAlarmConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
            for (int i = 0; i < configs.Count; i++)
            {
                if (puzzleDataId == configs[i].ChainedPuzzleToChange)
                {
                    if (SNet.IsMaster)
                        ExtraManager.GetRandomID(configs[i].PossibleChainedPuzzleIDs);
                    puzzleDataId = ExtraManager.SyncedUInt;
                    PluginSetup.LogSource.LogDebug("Generating random uint from possible ids for ChainedPuzzleID: " + configs[i].ChainedPuzzleToChange + " New ID: " + puzzleDataId);
                }
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(LG_CheckpointScannerJob), "Build")]
    internal class SecurityDoor_Build
    {
        public static void Postfix(LG_CheckpointScannerJob __instance) 
        {
            if (!RandomAlarmConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            List<RandomAlarmSecondConfig> configs = RandomAlarmConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
            for (int i = 0; i < configs.Count; i++)
            {
                if (configs[i].CheckpointScanInfo.ChangeCheckpointScan && ExtraManager.GetDoorByPlacement(configs[i].CheckpointScanInfo.DoorLocation) == __instance.m_door)
                {
                    if (SNet.IsMaster)
                        ExtraManager.GetRandomID(configs[i].CheckpointScanInfo.CheckpointChainedpuzzleIDs);
                    Vector3 pos;
                    if (__instance.m_door.GetChainedPuzzleStartPosition(out pos))
                    {
                        Il2CppSystem.Action OnPuzzleSolved = __instance.m_door.m_checkpointPuzzle.OnPuzzleSolved;
                        __instance.m_door.m_checkpointPuzzle = ChainedPuzzleManager.CreatePuzzleInstance(ExtraManager.SyncedUInt, __instance.m_door.gameObject.GetComponentInParent<LG_Area>(), pos, __instance.m_door.transform);
                        if (SNet.IsMaster) 
                        {
                            __instance.m_door.m_checkpointPuzzle.OnPuzzleSolved += OnPuzzleSolved;
                            /*
                            __instance.m_door.m_checkpointPuzzle.OnPuzzleSolved += (Action)(() =>
                            {
                                CheckpointManager.StoreCheckpoint(__instance.m_door.m_locksComp.transform.position);
                                pDoorState currentSyncState = __instance.m_door.m_sync.GetCurrentSyncState();
                                currentSyncState.hasBeenOpenedDuringGame = true;
                                __instance.m_door.m_sync.SetStateUnsynced(currentSyncState);
                                SNet.Capture.CaptureGameState(eBufferType.Checkpoint);
                                __instance.m_door.m_sync.AttemptDoorInteraction(eDoorInteractionType.Open);
                            });
                            */
                        }
                        PluginSetup.LogSource.LogDebug("Generating random uint from possible ids for ChainedPuzzleID: " + configs[i].ChainedPuzzleToChange + " New ID: " + ExtraManager.SyncedUInt + " | Changing checkpoint scan");
                    }
                }
            }
        }
    }
}
