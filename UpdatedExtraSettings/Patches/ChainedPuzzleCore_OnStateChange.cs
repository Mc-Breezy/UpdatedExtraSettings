using ChainedPuzzles;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Player;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.ScanManagers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(CP_Bioscan_Core), "OnSyncStateChange")]
    internal class ChainedPuzzleCore_OnStateChange
    {
        public static bool Prefix(eBioscanStatus status, float progress, Il2CppSystem.Collections.Generic.List<PlayerAgent> playersInScan, int playersMax, Il2CppStructArray<bool> reqItemStatus, bool isDropinState, CP_Bioscan_Core __instance)
        {
            if (!MiscConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return true;

            if (status == eBioscanStatus.Scanning) 
            {
                ClusterScanManager managerForScan = null;
                SyncScanManager.Current.ScanManagers.TryGetValue(__instance.m_owner.Cast<ChainedPuzzleInstance>(), out managerForScan);
                if (managerForScan == null)
                    return true;

                if (PlayerManager.PlayerAgentsInLevel.Count == 1)
                {
                    foreach (CP_Bioscan_Core core in managerForScan.BioscanCores)
                        if (core != __instance)
                            core.OnSyncStateChange(status, progress, playersInScan, playersMax, reqItemStatus, isDropinState);
                    return true;
                }
                else
                {
                    if (managerForScan.AreAllScansActive())
                        return true;
                    else
                        return false;
                }
            }
            return true;
        }
    }
}
