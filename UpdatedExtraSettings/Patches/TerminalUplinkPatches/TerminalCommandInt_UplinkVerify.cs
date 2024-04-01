using HarmonyLib;
using LevelGeneration;
using Localization;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "TerminalUplinkVerify")]
    internal class TerminalCommandInt_UplinkVerify
    {
        public static bool Prefix(LG_ComputerTerminalCommandInterpreter __instance, string param1, string param2, ref bool __result)
        {
            return true;
            if (__instance.m_terminal.m_isWardenObjective)
                return true;
            TerminalUplinkPuzzle uplinkPuzzle = __instance.m_terminal.UplinkPuzzle;
            int currentRoundIndex = uplinkPuzzle.m_roundIndex;
            if (uplinkPuzzle.Connected) 
            {
                __instance.AddOutput(TerminalLineType.SpinningWaitNoDone, Text.Get(2734004688U), 3f);
                if (!uplinkPuzzle.Solved && uplinkPuzzle.CurrentRound.CorrectCode.ToUpper() == param1.ToUpper())
                {
                    __instance.AddOutput(string.Format(Text.Get(1221800228U), uplinkPuzzle.CurrentProgress));
                    if (uplinkPuzzle.TryGoToNextRound())
                    {
                        int newRoundIndex = uplinkPuzzle.m_roundIndex;
                        __instance.AddOutput(TerminalLineType.ProgressWait, Text.Get(27959760U), 3f);
                        __instance.AddOutputEmptyLine();
                        __instance.AddOutput(string.Format(Text.Get(4269617288U), uplinkPuzzle.CurrentProgress, uplinkPuzzle.CurrentRound.CorrectPrefix), true);
                        __instance.OnEndOfQueue += (Action)(() =>
                        {
                            uplinkPuzzle.CurrentRound.ShowGui = true;
                        });
                    }
                    else
                    {
                        __instance.AddOutput(TerminalLineType.SpinningWaitNoDone, Text.Get(1780488547U), 3f);
                        __instance.AddOutputEmptyLine();
                        __instance.OnEndOfQueue += (Action)(() =>
                        {
                            __instance.AddOutput(0, string.Format(Text.Get(3928683780U), uplinkPuzzle.TerminalUplinkIP), 2f);
                            __instance.AddOutputEmptyLine();
                            LG_ComputerTerminalManager.OngoingUplinkConnectionTerminalId = 0U;
                            uplinkPuzzle.Solved = true;
                            WardenObjectiveManager.StopAllWardenObjectiveEnemyWaves();
                            Il2CppSystem.Action onPuzzleSolved = __instance.m_terminal.UplinkPuzzle.OnPuzzleSolved;
                            if (onPuzzleSolved == null)
                                return;
                            onPuzzleSolved.Invoke();
                        });
                    }
                }
                else if (uplinkPuzzle.Solved)
                {
                    __instance.AddOutputEmptyLine();
                    __instance.AddOutput((TerminalLineType)1, Text.Get(4080876165U), 0f);
                    __instance.AddOutput(0, Text.Get(4104839742U), 6f);
                }
                else
                {
                    __instance.AddOutputEmptyLine();
                    __instance.AddOutput((TerminalLineType)1, string.Format(Text.Get(507647514U), uplinkPuzzle.CurrentRound.CorrectPrefix), 0f, 0, 0);
                    __instance.AddOutput(0, Text.Get(4104839742U), 3f);
                }
            }
            else
            {
                __instance.AddOutputEmptyLine();
                __instance.AddOutput(Text.Get(403360908U));
            }
            __result = false;
            return false;
        }
    }
}
