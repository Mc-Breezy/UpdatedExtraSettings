using HarmonyLib;
using LevelGeneration;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_PowerGenerator_Core), "SyncStatusChanged")]
    internal class GeneratorCore_SyncStatus_PF
    {
        public static void Postfix(LG_PowerGenerator_Core __instance, pPowerGeneratorState state) 
        {
            OnSyncStatusChanged?.Invoke(__instance, state);
        }

        public static Action<LG_PowerGenerator_Core, pPowerGeneratorState>? OnSyncStatusChanged;
    }
}
