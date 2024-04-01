using ChainedPuzzles;
using GameData;
using LevelGeneration;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.PluginInfo;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.GameScripts.ReactorEvents
{
    public class TerminalBackdoorScript : MonoBehaviour
    {
        private LG_ComputerTerminal? _terminal;
        public LG_WardenObjective_Reactor? Reactor;
        private ReactorEventScript? reactorScript;
        private ChainedPuzzleInstance? puzzleInstance, puzzleInstanceMid;
        public int WaveNumberActive, Index;
        private string? downloadingText, finishedDownloadText = string.Empty;
        private float downloadTime;
        private List<List<WardenObjectiveEventData>> eventsOnComplete = new List<List<WardenObjectiveEventData>>();
        public TERM_Command CommandSlot;
        public eTerminalSetup TerminalType;

        public void Setup(LG_ComputerTerminal terminal, LG_WardenObjective_Reactor reactor, ReactorEventScript eventScript, ReactorTerminalSettings settings, int waveNumber, int index)
        {
            _terminal = terminal;
            Reactor = reactor;
            reactorScript = eventScript;
            WaveNumberActive = waveNumber;
            Index = index;
            eventsOnComplete = settings.EventsOnComplete;
            TerminalCommandInfo _CommandInfo = settings.CommandInfo;
            CommandSlot = _CommandInfo.TerminalCommandSlot;
            _terminal.m_command.AddCommand(_CommandInfo.TerminalCommandSlot, _CommandInfo.TerminalCommand, _CommandInfo.CommandDescription, TERM_CommandRule.OnlyOnce);
            switch (settings.TerminalSetup)
            {
                case eTerminalSetup.BackdoorCommand:
                    eventScript.BackdoorScripts.Add(this);
                    ChainedPuzzleDataBlock? _PuzzleData = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(_CommandInfo.ChainedPuzzleID > 0 ? _CommandInfo.ChainedPuzzleID : 4);
                    ChainedPuzzleDataBlock? _PuzzleDataMid = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(_CommandInfo.ChainedPuzzleID > 0 ? _CommandInfo.ChainedPuzzleID : 4);
                    puzzleInstance = ChainedPuzzleManager.CreatePuzzleInstance(_PuzzleData, _terminal.SpawnNode.m_area, _terminal.m_wardenObjectiveSecurityScanAlign.position, _terminal.transform);
                    if (_CommandInfo.ChainedPuzzleMidID > 0)
                        puzzleInstanceMid = ChainedPuzzleManager.CreatePuzzleInstance(_PuzzleDataMid, _terminal.SpawnNode.m_area, _terminal.m_wardenObjectiveSecurityScanAlign.position, _terminal.transform);
                    ConfigureChainedPuzzles();
                    PluginSetup.LogSource.LogDebug($"Setting up BackdoorCommand on {_terminal.PublicName} with {Reactor.PublicName} for Wave {WaveNumberActive}");
                    break;
                case eTerminalSetup.TerminalGather:
                    downloadingText = settings.TerminalGatherDownloadText;
                    finishedDownloadText = settings.TerminalGatherDownloadCompleteText;
                    downloadTime = settings.DownloadTime;
                    PluginSetup.LogSource.LogDebug($"Setting up TerminalGather on {_terminal.PublicName} with {reactor.PublicName} for Wave {WaveNumberActive}");
                    break;
            }
        }

        private void ConfigureChainedPuzzles()
        {
            if (puzzleInstanceMid)
            {
                puzzleInstance.OnPuzzleSolved += (Action)(() =>
                {
                    if (SNet.IsMaster)
                        puzzleInstanceMid.AttemptInteract(eChainedPuzzleInteraction.Activate);
                });
                puzzleInstanceMid.OnPuzzleSolved += (Action)(() => reactorScript.OnEventComplete(Index, eventsOnComplete));
            }
            else
                puzzleInstance.add_OnPuzzleSolved((Action)(() => reactorScript.OnEventComplete(Index, eventsOnComplete)));
        }

        public void StartChainedPuzzles()
        {
            _terminal.m_command.AddOutput(TerminalLineType.Normal, "Starting Biometric Scan", 1.5f);
            _terminal.m_command.OnEndOfQueue += (Action)(() => 
            {
                if (SNet.IsMaster)
                    puzzleInstance.AttemptInteract(eChainedPuzzleInteraction.Activate);
            });
        }

        public void OnTerminalGather()
        {
            _terminal.m_command.AddOutput(TerminalLineType.SpinningWaitDone, downloadingText, downloadTime);
            _terminal.m_command.AddOutput(TerminalLineType.Normal, finishedDownloadText);
            _terminal.m_command.OnEndOfQueue += (Action)(() =>
            {
                reactorScript.OnEventComplete(Index, eventsOnComplete);
            });
        }
    }
}
