using GameData;
using HarmonyLib;
using LevelGeneration;
using Localization;
using UpdatedExtraSettings.GameScripts;

namespace UpdatedExtraSettings.Patches.TerminalUplinkPatches
{
    [HarmonyPatch(typeof(LG_ComputerTerminalCommandInterpreter), "StartTerminalUplinkSequence")]
    internal class TerminalCommandInt_StartUplink
    {
        public static bool Prefix(LG_ComputerTerminalCommandInterpreter __instance, string uplinkIp, bool corrupted = false)
        {
            return true;
            if (!corrupted)
            {
                LG_ComputerTerminal uplinkTerminal = __instance.m_terminal;
                if (uplinkTerminal.m_isWardenObjective)
                    return true;
                uplinkTerminal.m_command.AddOutput(TerminalLineType.ProgressWait, string.Format(Text.Get(2583360288U), uplinkIp), 3f);
                __instance.TerminalUplinkSequenceOutputs(uplinkTerminal, false);
                uplinkTerminal.m_command.OnEndOfQueue += (Action)(() =>
                {
                    uplinkTerminal.UplinkPuzzle.Connected = true;
                    uplinkTerminal.UplinkPuzzle.CurrentRound.ShowGui = true;
                    uplinkTerminal.UplinkPuzzle.OnStartSequence();
                    UplinkScript script = uplinkTerminal.gameObject.GetComponent<UplinkScript>();
                    if (script && script.UplinkInfo.EnemyWaveData.Count > 0)
                    {
                        Il2CppSystem.Collections.Generic.List<GenericEnemyWaveData> waveData = new Il2CppSystem.Collections.Generic.List<GenericEnemyWaveData>();
                        foreach (GenericEnemyWaveData item in script.UplinkInfo.EnemyWaveData)
                            waveData.Add(item);
                        WardenObjectiveManager.TriggerEnemyWaves(waveData, uplinkTerminal.SpawnNode);
                    }
                });
            }
            else
            {
                LG_ComputerTerminal uplinkTerminal = __instance.m_terminal;
                LG_ComputerTerminal receiverTerminal = __instance.m_terminal.CorruptedUplinkReceiver;
                if (receiverTerminal.m_isWardenObjective)
                    return true;
                receiverTerminal.m_command.AddOutput(TerminalLineType.ProgressWait, string.Format(Text.Get(2056072887U), receiverTerminal.PublicName));
                receiverTerminal.m_command.AddOutputEmptyLine();
                uplinkTerminal.m_command.AddOutput(TerminalLineType.ProgressWait, string.Format(Text.Get(2056072887U), receiverTerminal.PublicName), 3f);
                uplinkTerminal.m_command.AddOutputEmptyLine();
                uplinkTerminal.m_command.TerminalUplinkSequenceOutputs(receiverTerminal, false);
                uplinkTerminal.m_command.TerminalUplinkSequenceOutputs(uplinkTerminal, true);
                uplinkTerminal.m_command.OnEndOfQueue += (Action)(() =>
                {
                    receiverTerminal.UplinkPuzzle.Connected = true;
                    receiverTerminal.UplinkPuzzle.CurrentRound.ShowGui = true;
                    receiverTerminal.UplinkPuzzle.OnStartSequence();
                    UplinkScript script = uplinkTerminal.gameObject.GetComponent<UplinkScript>();
                    if (script && script.UplinkInfo.EnemyWaveData.Count > 0)
                    {
                        Il2CppSystem.Collections.Generic.List<GenericEnemyWaveData> waveData = new Il2CppSystem.Collections.Generic.List<GenericEnemyWaveData>();
                        foreach (GenericEnemyWaveData item in script.UplinkInfo.EnemyWaveData)
                            waveData.Add(item);
                        WardenObjectiveManager.TriggerEnemyWaves(waveData, uplinkTerminal.SpawnNode);
                    }
                });
            }

            return false;
        }
    }
}
