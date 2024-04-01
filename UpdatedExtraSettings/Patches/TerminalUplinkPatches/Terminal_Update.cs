using HarmonyLib;
using LevelGeneration;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminal), "Update")]
    internal class Terminal_Update
    {
        public static void Postfix(LG_ComputerTerminal __instance)
        {
            return;
            if (!__instance.m_isWardenObjective && __instance.UplinkPuzzle != null)
                __instance.UplinkPuzzle.UpdateGUI(false);
        }
    }
}
