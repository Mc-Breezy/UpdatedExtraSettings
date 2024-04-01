using ChainedPuzzles;
using GameData;
using GTFO.API;
using LevelGeneration;
using Player;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.GameScripts.TerminalPortal
{
    public class TerminalPortalScript : MonoBehaviour, ICheckpointEvent
    {
        private LG_DimensionPortal? _portal;
        private LG_ComputerTerminal? _terminal;
        private ChainedPuzzleInstance? puzzleInstance;
        private ChainedPuzzleDataBlock? puzzleData;
        private bool commandUsed = false, hasBeenReset = false; //Are these needed?
        public TERM_Command CommandSlot;
        public NetworkVariable<bool> commandUsedNV = new NetworkVariable<bool>(false);

        public void Setup(LG_ComputerTerminal terminal, LG_DimensionPortal portal, PortalTerminalCommandSecondaryConfig data)
        {
            _portal = portal;
            _terminal = terminal;
            CommandSlot = data.TerminalCommandInfo.TerminalCommandSlot;
            uint ID = data.TerminalCommandInfo.ChainedPuzzleID != 0 ? data.TerminalCommandInfo.ChainedPuzzleID : 4;
            puzzleData = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(ID);
            puzzleInstance = ChainedPuzzleManager.CreatePuzzleInstance(puzzleData, terminal.SpawnNode.m_area, terminal.m_wardenObjectiveSecurityScanAlign.position, terminal.transform);
            //ResetManager.TerminalPortalScripts.Add(this);
            ResetManager.CheckpointEvents.Add(this);
            puzzleInstance.add_OnPuzzleSolved((Action)(() =>
            {
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", $"<color=orange>PORTAL_{portal.m_serialNumber}</color><color=red> IS STARTING UP IN</color><color=orange> ZONE_{portal.SpawnNode.m_zone.NavInfo.Number}</color>", false, 200, 4.5f);
                pDimensionPortalState state = portal.m_stateReplicator.State;
                state.isSequenceIncomplete = false;
                state.status = eDimensionPortalStatus.Inserting;
                portal.m_stateReplicator.State = state;
                pItemData_Custom itemData = new pItemData_Custom();
                portal.SetPortalKeyInserted(ref itemData);
                ExtraManager.CallWardenEventsFromList(data.OnCommandInput);
            }));
            terminal.m_command.AddCommand(data.TerminalCommandInfo.TerminalCommandSlot, data.TerminalCommandInfo.TerminalCommand, data.TerminalCommandInfo.CommandDescription, TERM_CommandRule.OnlyOnce);
            terminal.AddLine($"<color=orange>MAINTENANCE TERMINAL FOR PORTAL_{portal.m_serialNumber}</color>");
            terminal.AddLine("");
            PluginSetup.LogSource.LogDebug($"Setting up Terminal Portal Command on {terminal.PublicName} and {portal.PublicName}");

            commandUsedNV.OnValueChanged += ((value) =>
            {
                NetworkAPI.InvokeEvent<IntBool>("NetworkVariable_Sync_Bool", new (commandUsedNV.syncID, value));
                PluginSetup.LogSource.LogDebug("Network Variable has been changed!");
            });
        }

        public void OnCheckPoint()
        {
            commandUsed = false;
            hasBeenReset = true;
        }

        private void Update()
        {
            if (hasBeenReset && GameStateManager.CurrentStateName == eGameStateName.InLevel)
            {
                _terminal.AddLine($"<color=orange>MAINTENANCE TERMINAL FOR PORTAL_{_portal.m_serialNumber}</color>");
                _terminal.AddLine("");
                hasBeenReset = false;
            }

            if (commandUsed || !_terminal.CommandIsUsed(CommandSlot))
                return;

            _terminal.m_command.AddOutput(TerminalLineType.ProgressWait, "Connecting to Portal...", 3.5f);
            _terminal.m_command.AddOutputEmptyLine();
            _terminal.m_command.AddOutput(TerminalLineType.Warning, "BIOMETRIC SCAN NEEDED", 2f);
            _terminal.m_command.OnEndOfQueue = (Action)(() =>
            {
                if (SNet.IsMaster)
                    puzzleInstance.AttemptInteract(eChainedPuzzleInteraction.Activate);
                PluginSetup.LogSource.LogDebug("Starting ChainedPuzzle");
            });
            //commandUsedNV.Value = true;
            commandUsed = true;
        }

        public void OnCheckpointReload()
        {
            commandUsed = false;
            hasBeenReset = true;
        }

        public void OnCheckpointStored()
        {
            
        }
    }
}
