using HarmonyLib;
using LevelGeneration;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "ReceiveCommand")]
    internal class TerminalCommandInterpreter_RC_PF
    {
        public static void Postfix(TERM_Command cmd, string inputLine, string param1, string param2, LG_ComputerTerminalCommandInterpreter __instance) 
        {
            OnCommandReceived?.Invoke(cmd, inputLine, param1, param2, __instance);
        }

        public static Action<TERM_Command, string, string, string, LG_ComputerTerminalCommandInterpreter>? OnCommandReceived;
    }
}
