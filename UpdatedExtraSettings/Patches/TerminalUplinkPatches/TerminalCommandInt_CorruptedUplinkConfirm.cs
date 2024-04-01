using HarmonyLib;
using LevelGeneration;
using Localization;
using SNetwork;
using UpdatedExtraSettings.Managers;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "TerminalCorruptedUplinkConfirm")]
    internal class TerminalCommandInt_CorruptedUplinkConfirm
    {
        public static bool Prefix(LG_ComputerTerminalCommandInterpreter __instance, string param1, string param2, ref bool __result)
        {
            return true;
            LG_ComputerTerminal receiver = __instance.m_terminal;
            LG_ComputerTerminal corruptedUplinkReceiver = __instance.m_terminal.CorruptedUplinkReceiver;
            if (!corruptedUplinkReceiver) 
            {
                __result = false;
                return false;
            }
            if (corruptedUplinkReceiver.m_isWardenObjective)
                return true;
            receiver.m_command.AddOutput(0, string.Format(Text.Get(2816126705U), corruptedUplinkReceiver.PublicName));
            if (corruptedUplinkReceiver.ChainedPuzzleForWardenObjective != null)
            {
                corruptedUplinkReceiver.ChainedPuzzleForWardenObjective.OnPuzzleSolved += (Action)(() =>
                {
                    receiver.m_command.StartTerminalUplinkSequence(string.Empty, true);
                });
                corruptedUplinkReceiver.m_command.AddOutputEmptyLine();
                corruptedUplinkReceiver.m_command.AddOutput(Text.Get(3268596368U));
                corruptedUplinkReceiver.m_command.AddOutput(Text.Get(2277987284U));
                receiver.m_command.AddOutputEmptyLine();
                receiver.m_command.AddOutput(Text.Get(3268596368U));
                receiver.m_command.AddOutput(Text.Get(2277987284U));
                corruptedUplinkReceiver.ChainedPuzzleForWardenObjective.AttemptInteract(0);
            }
            else
            {
                receiver.m_command.StartTerminalUplinkSequence(string.Empty, true);
            }
            __result = true;
            return false;
        }
    }
}
