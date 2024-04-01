using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches.HSUActivatorPatches
{
    [HarmonyPatch(typeof(LG_HSUActivator_Core), "SetupFromCustomGeomorph")]
    internal class ActivatorCore_SetupFromCustomGeomorph_PF
    {
        public static void Postfix(LG_HSUActivator_Core __instance)
        {
            OnSetupFromCustomGeomorph?.Invoke(__instance);
            PluginSetup.LogSource.LogDebug($"{__instance.PublicName} is being setup from a custom geomorph!");
        }

        public static Action<LG_HSUActivator_Core>? OnSetupFromCustomGeomorph;
    }
}
