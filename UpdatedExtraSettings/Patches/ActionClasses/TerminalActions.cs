using FluffyUnderware.DevTools.Extensions;
using LevelGeneration;
using UpdatedExtraSettings.GameScripts.PowerAllZones;
using UpdatedExtraSettings.GameScripts.ReactorEvents;

namespace UpdatedExtraSettings.Patches.ActionClasses
{
    public class TerminalActions
    {
        public static void SetupActions() 
        {
            TerminalCommandInterpreter_RC_PF.OnCommandReceived += ReactorTerminalBackdoorCheck;
            TerminalCommandInterpreter_RC_PF.OnCommandReceived += PowerAllZonesTerminalCheck;
        }

        static void PowerAllZonesTerminalCheck(TERM_Command cmd, string inputLine, string param1, string param2, LG_ComputerTerminalCommandInterpreter __instance)
        {
            PowerZoneTerminalScript terminalScript = __instance.m_terminal.GetComponent<PowerZoneTerminalScript>();
            if (!terminalScript)
                return;

            if (cmd != terminalScript.configData.VerificationCommandInfo.TerminalCommandSlot || terminalScript.configData.VerificationType != ConfigFiles.eVerificationType.VerificationCode)
                return;

            terminalScript.VerifyCode(param1);
        }

        //Is this method possible in an update void? (TEST THIS THEN DELETE)
        static void ReactorTerminalBackdoorCheck(TERM_Command cmd, string inputLine, string param1, string param2, LG_ComputerTerminalCommandInterpreter __instance)
        {
            TerminalBackdoorScript terminalScript = __instance.m_terminal.GetComponent<TerminalBackdoorScript>();
            if (!terminalScript)
                return;

            if (terminalScript.CommandSlot != cmd)
                return;

            if (terminalScript.WaveNumberActive == terminalScript.Reactor.m_currentWaveCount)
            {
                switch (terminalScript.TerminalType)
                {
                    case ConfigFiles.Extras.eTerminalSetup.BackdoorCommand:
                        terminalScript.StartChainedPuzzles();
                        break;
                    case ConfigFiles.Extras.eTerminalSetup.TerminalGather:
                        terminalScript.OnTerminalGather();
                        break;
                }
            }
            else 
            {
                __instance.AddOutput(TerminalLineType.Fail, "//ERROR: INCORRECT SEQUENCE");
                __instance.m_terminal.m_stateReplicator.m_currentState.UsedCommands.Remove(terminalScript.CommandSlot); //is this needed?
            }
        }
    }
}
