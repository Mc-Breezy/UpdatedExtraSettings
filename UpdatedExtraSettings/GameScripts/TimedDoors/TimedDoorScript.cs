using ChainedPuzzles;
using GameData;
using LevelGeneration;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.GameScripts.TimedDoors
{
    public class TimedDoorScript : MonoBehaviour, ICheckpointEvent
    {
        private LG_ComputerTerminal? _terminal;
        private LG_SecurityDoor? securityDoor;
        private ChainedPuzzleInstance? puzzleInstance;
        private TimedDoorsSecondConfig? configData;
        private float remainingTimeOnCheckpoint, remainingTime;
        private int enemyWaveIndex = 0, enemyWaveIndexOnCheckpoint;
        private bool hasBeenReset, commandUsed, showTimer, isTimerBeingShownCheckpoint; //Are these needed?
        private string terminalTextWithDoor => $"<color=orange>MAINTENANCE CONTROL TERMINAL FOR SECDOOR_{securityDoor.m_serialNumber}</color>";
        public TERM_Command CommandSlot => configData.TerminalCommand.TerminalCommandSlot;

        public void Setup(LG_ComputerTerminal terminal, LG_SecurityDoor door, TimedDoorsSecondConfig config)
        {
            _terminal = terminal;
            securityDoor = door;
            configData = config;
            remainingTime = config.TimeUntilUnlock;
            //ResetManager.TimedDoorScripts.Add(this);
            ResetManager.CheckpointEvents.Add(this);

            uint puzzleID = config.TerminalCommand.ChainedPuzzleID != 0 ? config.TerminalCommand.ChainedPuzzleID : 4;
            ChainedPuzzleDataBlock block = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(puzzleID);
            puzzleInstance = ChainedPuzzleManager.CreatePuzzleInstance(block, terminal.SpawnNode.m_area, terminal.m_wardenObjectiveSecurityScanAlign.position, terminal.m_wardenObjectiveSecurityScanAlign);
            puzzleInstance.OnPuzzleSolved += (Action)(() =>
            {
                StartStopTimer(true);
            });
            commandUsed = false;
            StartStopTimer(false);
            door.SetupAsLockedNoKey(new Localization.LocalizedText() { UntranslatedText = string.Format(config.DoorText, terminal.PublicName) });
            terminal.AddLine(TerminalLineType.Normal, terminalTextWithDoor);
            terminal.AddLine("");
            terminal.m_command.AddCommand(config.TerminalCommand.TerminalCommandSlot, config.TerminalCommand.TerminalCommand, config.TerminalCommand.CommandDescription, TERM_CommandRule.OnlyOnce);
            PluginSetup.LogSource.LogDebug($"Setting up {terminal.PublicName} with SecDoor_{door.m_serialNumber}");
        }

        private void StartStopTimer(bool startTimer)
        {
            showTimer = startTimer;
            GuiManager.PlayerLayer.m_objectiveTimer.SetTimerActive(startTimer);
            GuiManager.PlayerLayer.m_objectiveTimer.SetTimerTextEnabled(startTimer);
        }

        public void OnCheckpointReload()
        {
            remainingTime = remainingTimeOnCheckpoint;
            showTimer = isTimerBeingShownCheckpoint;
            enemyWaveIndex = enemyWaveIndexOnCheckpoint;
            hasBeenReset = true;
            commandUsed = false;
        }

        public void OnCheckpointStored()
        {
            remainingTimeOnCheckpoint = remainingTime;
            isTimerBeingShownCheckpoint = showTimer;
            enemyWaveIndexOnCheckpoint = enemyWaveIndex;
        }

        private void HandleTimer()
        {
            float num1 = remainingTime -= 1f * Time.deltaTime;
            GuiManager.PlayerLayer.m_objectiveTimer.UpdateTimerTitle(configData.UIMessage);
            GuiManager.PlayerLayer.m_objectiveTimer.UpdateTimerText(num1, num1, Color.yellow);

            if (SNet.IsMaster && configData.EnemyWaves.Count > 0 && enemyWaveIndex < configData.EnemyWaves.Count)
            {
                if (configData.EnemyWaves[enemyWaveIndex].OverrideSpawnZone)
                {
                    LG_Zone targetZone = ExtraManager.GetZone(configData.EnemyWaves[enemyWaveIndex].SpawnSettings);
                    Mastermind.Current.TriggerSurvivalWave(targetZone.m_areas[configData.EnemyWaves[enemyWaveIndex].SpawnSettings.AreaIndex].m_courseNode, configData.EnemyWaves[enemyWaveIndex].SurvivalWaveSettingsID, configData.EnemyWaves[enemyWaveIndex].SurvivalWavePopulationID, out ushort _, configData.EnemyWaves[enemyWaveIndex].WaveSpawnType, configData.EnemyWaves[enemyWaveIndex].Delay, configData.EnemyWaves[enemyWaveIndex].AreaDistance, configData.EnemyWaves[enemyWaveIndex].PlayScreamOnSpawn);
                    PluginSetup.LogSource.LogDebug("Overriding settings for wave index " + enemyWaveIndex);
                }
                else
                    Mastermind.Current.TriggerSurvivalWave(_terminal.SpawnNode, configData.EnemyWaves[enemyWaveIndex].SurvivalWaveSettingsID, configData.EnemyWaves[enemyWaveIndex].SurvivalWavePopulationID, out ushort _, configData.EnemyWaves[enemyWaveIndex].WaveSpawnType, configData.EnemyWaves[enemyWaveIndex].Delay, configData.EnemyWaves[enemyWaveIndex].AreaDistance, configData.EnemyWaves[enemyWaveIndex].PlayScreamOnSpawn);
                enemyWaveIndex++;
            }

            if (remainingTime <= 0)
            {
                StartStopTimer(false);
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", WardenObjectiveManager.ReplaceFragmentsInString(configData.DoorLocation.Layer, 0, configData.OnDoorUnlockMessage));
                if (configData.OpenDoor)
                    securityDoor.m_sync.AttemptDoorInteraction(eDoorInteractionType.Open);
                else
                    securityDoor.AttemptOpenCloseInteraction(true); //securityDoor.m_sync.AttemptDoorInteraction(eDoorInteractionType.Unlock);
            }
        }

        private void Update()
        {
            if (GameStateManager.CurrentStateName == eGameStateName.ExpeditionFail)
                StartStopTimer(false);

            if (GameStateManager.CurrentStateName != eGameStateName.InLevel)
                return;

            if (hasBeenReset)
            {
                _terminal.AddLine(TerminalLineType.Normal, terminalTextWithDoor);
                _terminal.AddLine("");
                enemyWaveIndex = 0;
                hasBeenReset = false;
            }

            if (showTimer)
                HandleTimer();

            if (commandUsed || !_terminal.CommandIsUsed(CommandSlot))
                return;

            _terminal.m_command.AddOutputEmptyLine();
            _terminal.m_command.AddOutput(TerminalLineType.Normal, "Biometric Scan Needed", 1f);
            _terminal.m_command.AddOutput(TerminalLineType.ProgressWait, "Preparing Scan", 1f);
            _terminal.m_command.AddOutputEmptyLine();
            _terminal.m_command.OnEndOfQueue += (Action)(() =>
            {
                if (SNet.IsMaster)
                    puzzleInstance.AttemptInteract(eChainedPuzzleInteraction.Activate);
            });

            commandUsed = true;
        }
    }
}
