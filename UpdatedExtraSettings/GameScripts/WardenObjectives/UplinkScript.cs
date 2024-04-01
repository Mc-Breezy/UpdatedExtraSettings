using GameData;
using LevelGeneration;
using UnityEngine;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Patches.ActionClasses;
using UpdatedExtraSettings.PluginInfo;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.GameScripts
{
    public class UplinkScript : MonoBehaviour
    {
        public UplinkInfo? UplinkInfo;
        private ReactorEventScript? eventScript;
        private LG_WardenObjective_Reactor? _reactor => eventScript.Reactor;
        private List<List<WardenObjectiveEventData>> wardenEvents = new List<List<WardenObjectiveEventData>>();
        private LG_ComputerTerminal? _terminal;
        private int _index, waveNumber;
        private bool hasBeenReset = false;

        public void Setup(LG_ComputerTerminal terminal, Placements terminalPlacement, UplinkInfo uplinkInfo, List<List<WardenObjectiveEventData>> events, ReactorEventScript? script = null, int index = 0, int wave = 0)
        {
            UplinkInfo = uplinkInfo;
            eventScript = script;
            wardenEvents = events;
            _index = index;
            waveNumber = wave;
            _terminal = terminal;

            if (script)
                script.UplinkScripts.Add(this);

            LevelGenActions.BuildUplinkTerminals(terminal, uplinkInfo, uplinkInfo.ReceiverPlacement);
            terminal.UplinkPuzzle.OnPuzzleSolved += (Action)OnUplinkComplete;
            terminal.AddLine(TerminalLineType.Normal, $"Uplink Terminal: Use IP Address: {terminal.UplinkPuzzle.TerminalUplinkIP}");
            terminal.AddLine("");
            PluginSetup.LogSource.LogDebug($"Setting up {terminal.PublicName} as an uplink terminal!");
        }

        private void Update() 
        {
            if (hasBeenReset && GameStateManager.CurrentStateName == eGameStateName.InLevel)
            {
                _terminal.AddLine(TerminalLineType.Normal, $"Uplink Terminal: Use IP Address: {_terminal.UplinkPuzzle.TerminalUplinkIP}");
                _terminal.AddLine("");
                hasBeenReset = false;
            }
        }

        private void OnUplinkComplete()
        {
            if (eventScript)
                eventScript.OnEventComplete(_index, wardenEvents);
            else
                ExtraManager.CallWardenEventsFromList(wardenEvents[0]);
        }

        public void OnCheckpoint()
        {
            hasBeenReset = true;
            _terminal.AddLine(TerminalLineType.Normal, $"Uplink Terminal: Use IP Address: {_terminal.UplinkPuzzle.TerminalUplinkIP}");
        }
    }
}
