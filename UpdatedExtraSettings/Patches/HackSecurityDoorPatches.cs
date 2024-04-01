using ChainedPuzzles;
using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.GameScripts.HackDoors;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_SecurityDoor_Locks), "SetupForChainedPuzzle")]
    internal class HackSecurityDoorPatches
    {
        public static void Postfix(ChainedPuzzleInstance puzzleToOpen, LG_SecurityDoor_Locks __instance)
        {
            OnChainedPuzzleSetup?.Invoke(puzzleToOpen, __instance);
        }

        public static void SetupHackLocks(ChainedPuzzleInstance instance, LG_SecurityDoor_Locks doorLock) 
        {
            PluginSetup.LogSource.LogDebug("Setting up Chained Puzzle Lock!");
            if (!HackDoorConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;
            int HCount = HackDoorConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count;
            for (int i = 0; i < HCount; i++)
            {
                if (HackDoorConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i].ChainedPuzzleID == instance.Data.persistentID)
                    doorLock.m_door.gameObject.AddComponent<HackDoorScript>().Setup(doorLock, HackDoorConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i]);
            }
        }

        public static Action<ChainedPuzzleInstance, LG_SecurityDoor_Locks>? OnChainedPuzzleSetup;
    }
}
