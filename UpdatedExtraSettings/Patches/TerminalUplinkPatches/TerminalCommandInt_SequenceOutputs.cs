using HarmonyLib;
using LevelGeneration;
using Localization;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "TerminalUplinkSequenceOutputs")]
    internal class TerminalCommandInt_SequenceOutputs
    {
        public static bool Prefix(LG_ComputerTerminal terminal, bool corrupted)
        {
            return true;
            if (terminal.m_isWardenObjective)
                return true;
            terminal.m_command.AddOutput(TerminalLineType.SpinningWaitNoDone, Text.Get(3418104670U), 3f);
            terminal.m_command.AddOutputEmptyLine();
            if (!corrupted)
                terminal.m_command.AddOutput(string.Format(Text.Get(947485599U), terminal.UplinkPuzzle.CurrentRound.CorrectPrefix));
            return false;
        }
    }
}
