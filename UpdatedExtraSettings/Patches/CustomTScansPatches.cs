using ChainedPuzzles;
using HarmonyLib;
using LevelGeneration;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(ChainedPuzzleInstance), "SetupMovement")]
    internal class CustomTScansPatches
    {
        public static int ScanCreationIndex;

        public static bool Prefix(GameObject gameObject, LG_Area sourceArea, ChainedPuzzleInstance __instance)
        {
            if (!CustomTScansConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return true;

            SecondaryMovableScansConfig configData = null;
            if (CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][ScanCreationIndex].ChainedPuzzleID == __instance.Data.persistentID)
                configData = CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][ScanCreationIndex];
            /*
            for (int i = 0; i < CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count; i++)
                if (CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i].ChainedPuzzleID == __instance.Data.persistentID)
                    configData = CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i];
            */

            if (configData == null)
            {
                if (ScanCreationIndex < CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count)
                    ScanCreationIndex++;
                return true;
            }

            iChainedPuzzleMovable movable = gameObject.GetComponent<iChainedPuzzleMovable>();
            if (movable == null || !movable.UsingStaticBioscanPoints)
                return true;
            CP_BasicMovable basicMovable = movable.Cast<CP_BasicMovable>();
            CP_Bioscan_Core core = basicMovable.GetComponent<iChainedPuzzleCore>().TryCast<CP_Bioscan_Core>();
            if (core == null)
                return true;
            core.m_revealWithHoloPath = false;
            for (int i = 0; i < configData.ScanPositions.Count; i++)
            {
                if (configData.ScanPositions[i].PuzzleIndex == core.m_puzzleIndex)
                {
                    foreach (Vector3 position in configData.ScanPositions[i].ScanPoints)
                        movable.ScanPositions.Add(position);
                    basicMovable.m_amountOfPositions = configData.ScanPositions[i].AmountOfPositions;
                    if (configData.ScanPositions[i].ScanSpeed != 0)
                        basicMovable.m_movementSpeed = configData.ScanPositions[i].ScanSpeed;
                }
            }

            if (ScanCreationIndex < CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count)
                ScanCreationIndex++;
            PluginSetup.LogSource.LogDebug($"Setting up a custom T-Scan for ChainedpuzzleID {configData.ChainedPuzzleID}!");
            return false;
        }
    }

    [HarmonyPatch(typeof(CP_Cluster_Core), "Setup")]
    internal class CP_Cluster_Setup
    {
        public static void Postfix(CP_Cluster_Core __instance)
        {
            OnClusterSetup?.Invoke(__instance);
        }

        public static Action<CP_Cluster_Core>? OnClusterSetup;
    }

    [HarmonyPatch(typeof(CP_Bioscan_Core), "Setup")]
    internal class CP_Bioscan_Core_Setup
    {
        public static void Postfix(CP_Bioscan_Core __instance)
        {
            OnBioscanCoreSetup?.Invoke(__instance);
        }

        public static Action<CP_Bioscan_Core>? OnBioscanCoreSetup;
    }
}
