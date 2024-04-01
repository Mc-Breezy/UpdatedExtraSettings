using ChainedPuzzles;
using HarmonyLib;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(CP_PlayerScanner), nameof(CP_PlayerScanner.StopScan))]
    public static class ScanSpeedInformation
    {
        public static void Postfix(CP_PlayerScanner __instance)
        {
            PluginSetup.LogSource.LogDebug($"Scan Speeds: [{__instance.m_scanSpeeds[0]}] | [{__instance.m_scanSpeeds[1]}] | [{__instance.m_scanSpeeds[2]}] | [{__instance.m_scanSpeeds[3]}]");
        }
    }
}
