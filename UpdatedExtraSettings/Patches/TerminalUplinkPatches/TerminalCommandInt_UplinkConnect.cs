using HarmonyLib;
using LevelGeneration;
using Localization;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "TerminalUplinkConnect")]
    internal class TerminalCommandInt_UplinkConnect
    {
        public static bool Prefix(LG_ComputerTerminalCommandInterpreter __instance, string param1, string param2, ref bool __result)
        {
            return true;
            LG_ComputerTerminal terminal = __instance.m_terminal;
            if (terminal.m_isWardenObjective)
                return true;
            if (LG_ComputerTerminalManager.OngoingUplinkConnectionTerminalId != 0 && LG_ComputerTerminalManager.OngoingUplinkConnectionTerminalId != terminal.SyncID)
            {
                __instance.AddOngoingUplinkOutput();
                return false;
            }
            if (param1 == __instance.m_terminal.UplinkPuzzle.TerminalUplinkIP)
            {
                __instance.m_terminal.TrySyncSetCommandRule((TERM_Command)25, (TERM_CommandRule)1);
                if (__instance.m_terminal.ChainedPuzzleForWardenObjective)
                {
                    __instance.m_terminal.ChainedPuzzleForWardenObjective.OnPuzzleSolved += (Action)(() =>
                    {
                        __instance.StartTerminalUplinkSequence(param1, false);
                    });
                    __instance.AddOutputEmptyLine();
                    __instance.AddOutput(Text.Get(3268596368U));
                    __instance.AddOutput(Text.Get(3041541194U));
                    __instance.m_terminal.ChainedPuzzleForWardenObjective.AttemptInteract(ChainedPuzzles.eChainedPuzzleInteraction.Activate);
                }
                else
                    __instance.StartTerminalUplinkSequence(param1, false);
                __result = true;
            }
            else
            {
                __instance.AddUplinkWrongAddressError(param1);
                __result = false;
            }
            return false;
        }
    }
}
