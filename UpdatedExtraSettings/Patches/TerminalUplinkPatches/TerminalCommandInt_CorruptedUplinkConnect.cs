using HarmonyLib;
using LevelGeneration;
using Localization;
using UnityEngine.UIElements;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "TerminalCorruptedUplinkConnect")]
    internal class TerminalCommandInt_CorruptedUplinkConnect
    {
        public static bool Prefix(LG_ComputerTerminalCommandInterpreter __instance, string param1, string param2, ref bool __result)
        {
            return true;
            LG_ComputerTerminal terminal = __instance.m_terminal;
            if (terminal.m_isWardenObjective)
                return true;
            LG_ComputerTerminal corruptedUplinkReceiver = terminal.CorruptedUplinkReceiver;
            if (!corruptedUplinkReceiver)
                return false;
            if (LG_ComputerTerminalManager.OngoingUplinkConnectionTerminalId != 0U && LG_ComputerTerminalManager.OngoingUplinkConnectionTerminalId != terminal.SyncID)
            {
                __instance.AddOngoingUplinkOutput();
                __result = false;
                return false;
            }
            LG_ComputerTerminalManager.OngoingUplinkConnectionTerminalId = terminal.SyncID;

            if (param1.ToUpper() == terminal.UplinkPuzzle.TerminalUplinkIP.ToUpper())
            {
                if (corruptedUplinkReceiver.m_command.HasRegisteredCommand((TERM_Command)27))
                    terminal.m_command.AddUplinkCorruptedOutput();
                else
                {
                    terminal.m_command.AddUplinkCorruptedOutput();
                    terminal.m_command.AddOutputEmptyLine();
                    terminal.m_command.AddOutput(TerminalLineType.ProgressWait, string.Format(Text.Get(3492863045U), corruptedUplinkReceiver.PublicName), 3f);
                    terminal.m_command.AddOutput(0, Text.Get(2761366063U), 0.6f);
                    terminal.m_command.AddOutputEmptyLine();
                    terminal.m_command.AddOutput(0, Text.Get(3435969025U), 0.8f, 0, 0);
                    corruptedUplinkReceiver.m_command.AddCommand((TERM_Command)27, "UPLINK_CONFIRM", new LocalizedText
                    {
                        UntranslatedText = Text.Get(112719254U),
                        Id = 0U
                    }, TERM_CommandRule.OnlyOnceDelete);
                    corruptedUplinkReceiver.m_command.AddOutput(0, string.Format(Text.Get(1173595354U), terminal.PublicName));
                }
            }
            else
            {
                terminal.m_command.AddUplinkWrongAddressError(param1);
            }
            return false;
        }
    }
}
