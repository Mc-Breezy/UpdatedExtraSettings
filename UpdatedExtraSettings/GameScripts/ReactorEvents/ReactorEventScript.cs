using GameData;
using LevelGeneration;
using Player;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts.ReactorEvents;
using UpdatedExtraSettings.GameScripts.WardenObjectives;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Patches;
using UpdatedExtraSettings.PluginInfo;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.GameScripts
{
    //TO-DO: Implement better checkpoint support
    public class ReactorEventScript : MonoBehaviour, ICheckpointEvent
    {
        public LG_WardenObjective_Reactor? Reactor;
        public ReactorPlacementConfig? configData;
        private float malfunctionTimer;
        private bool showTimer, startMalfunction, canChangeLights, canTriggerVerifyAction;
        public int completedObjectives;
        private Queue<Action> onVerifyDone = new Queue<Action>();

        public List<TerminalBackdoorScript> BackdoorScripts = new List<TerminalBackdoorScript>();
        public List<ReactorGenScript> GeneratorScripts = new List<ReactorGenScript>();
        public List<UplinkScript> UplinkScripts = new List<UplinkScript>();

        //TO-DO: Implement fallback feature for random events to check if object already has script
        public void Setup(LG_WardenObjective_Reactor reactor, ReactorPlacementConfig config)
        {
            Reactor = reactor;
            configData = config;
            malfunctionTimer = config.ReactorMalfunctionTimer;
            startMalfunction = config.Malfunction;
            showTimer = startMalfunction;
            canChangeLights = config.ChangeLights;
            //ResetManager.ReactorEventScripts.Add(this);
            ResetManager.CheckpointEvents.Add(this);
            for (int i = 0; i < config.WaveInfo.Count; i++)
            {
                switch (config.WaveInfo[i].EventType)
                {
                    case eReactorEventType.Generator:
                        for (int G = 0; G < config.WaveInfo[i].GeneratorPlacements.Count; G++)
                        {
                            ReactorGenPlacement GenPlacement = config.WaveInfo[i].GeneratorPlacements[G];
                            ExtraManager.SyncGenerateRandomNumber(0, Generator_Core_Setup_PF.GenInfo[new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(GenPlacement.GenPlacement.DimensionIndex, GenPlacement.GenPlacement.Layer, GenPlacement.GenPlacement.ZoneIndex)].GenCores.Count);
                            int GenIndex = GenPlacement.GenPlacement.Random ? ExtraManager.SyncedNumber : GenPlacement.GenPlacement.GenTermIndex;
                            LG_PowerGenerator_Core selectedCore = Generator_Core_Setup_PF.GetCoreByIndex(GenPlacement.GenPlacement.DimensionIndex, GenPlacement.GenPlacement.Layer, GenPlacement.GenPlacement.ZoneIndex, GenIndex);
                            selectedCore.gameObject.AddComponent<ReactorGenScript>().Setup(selectedCore, Reactor, this, config.WaveInfo[i].WaveNumber, i, GenPlacement.EventsOnComplete);
                        }
                        break;
                    case eReactorEventType.InsertBigPickup:
                        for (int IBPi = 0; IBPi < config.WaveInfo[i].HSUActivatorPlacements.Count; IBPi++)
                        {
                            HSUPlacement placement = config.WaveInfo[i].HSUActivatorPlacements[IBPi];
                            foreach (HSUActivatorScript script in ResetManager.HSUActivatorScripts)
                                if (ExtraManager.DoesObjectiveMatch(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(script.Core.SpawnNode.m_dimension.DimensionIndex, script.Core.SpawnNode.LayerType, script.Core.SpawnNode.m_zone.LocalIndex), new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(placement.ActivatorPlacement.DimensionIndex, placement.ActivatorPlacement.Layer, placement.ActivatorPlacement.ZoneIndex)))
                                    script.SetupFromReactorEvent(this, reactor, placement.EventsOnComplete, config.WaveInfo[i].WaveNumber, i);
                        }
                        break;
                    case eReactorEventType.TerminalUplink:
                        for (int U = 0; U < config.WaveInfo[i].TerminalPlacements.Count; U++)
                        {
                            ReactorTerminalSettings terminalSettings = config.WaveInfo[i].TerminalPlacements[U];
                            ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(terminalSettings.TerminalPlacement));
                            int terminalIndex = terminalSettings.TerminalPlacement.Random ? ExtraManager.SyncedNumber : terminalSettings.TerminalPlacement.GenTermIndex;
                            LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(terminalSettings.TerminalPlacement, terminalIndex);
                            terminal.gameObject.AddComponent<UplinkScript>().Setup(terminal, terminalSettings.TerminalPlacement, terminalSettings.UplinkInfo, terminalSettings.EventsOnComplete, this, i, config.WaveInfo[i].WaveNumber);
                        }
                        break;
                    case eReactorEventType.BackdoorCommand:
                        ReactorTerminalSettings TerminalPlacement = config.WaveInfo[i].TerminalPlacements[0];
                        TerminalPlacement.TerminalSetup = eTerminalSetup.BackdoorCommand;
                        ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(TerminalPlacement.TerminalPlacement));
                        int TerminalIndex = TerminalPlacement.TerminalPlacement.Random ? ExtraManager.SyncedNumber : TerminalPlacement.TerminalPlacement.GenTermIndex;
                        LG_ComputerTerminal Terminal = ExtraManager.GetTerminalFromIndex(TerminalPlacement.TerminalPlacement, TerminalIndex);
                        Terminal.gameObject.AddComponent<TerminalBackdoorScript>().Setup(Terminal, reactor, this, TerminalPlacement, config.WaveInfo[i].WaveNumber, i);
                        break;
                    case eReactorEventType.TerminalGather:
                        for (int TG = 0; TG < config.WaveInfo[i].TerminalPlacements.Count; TG++)
                        {
                            ReactorTerminalSettings terminalSettings = config.WaveInfo[i].TerminalPlacements[TG];
                            terminalSettings.TerminalSetup = eTerminalSetup.TerminalGather;
                            ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(terminalSettings.TerminalPlacement));
                            int terminalIndex = terminalSettings.TerminalPlacement.Random ? ExtraManager.SyncedNumber : terminalSettings.TerminalPlacement.GenTermIndex;
                            LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(terminalSettings.TerminalPlacement, terminalIndex);
                            terminal.gameObject.AddComponent<TerminalBackdoorScript>().Setup(terminal, reactor, this, terminalSettings, config.WaveInfo[i].WaveNumber, i);
                        }
                        break;
                    default:
                        break;
                }
            }

            PluginSetup.LogSource.LogDebug($"Setting up {Reactor.PublicName}");
        }

        public void OnCheckPoint()
        {
            completedObjectives = 0;
            if (GeneratorScripts.Count > 0)
                for (int i = 0; i < GeneratorScripts.Count; i++)
                    GeneratorScripts[i].OnCheckPoint();
            if (UplinkScripts.Count > 0)
                for (int US = 0; US < UplinkScripts.Count; US++)
                    UplinkScripts[US].OnCheckpoint();
        }
        //TO-DO: Implement queue feature for events that are not completed on verify phase! (Completed? Needs testing)
        public void OnEventComplete(int waveIndex, List<List<WardenObjectiveEventData>> wardenEvents)
        {
            if (!Reactor.ReadyForVerification)
            {
                onVerifyDone.Enqueue((Action)(() => 
                {
                    OnEventComplete(waveIndex, wardenEvents);
                }));
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", "<color=red>WARNING: EVENT WAS COMPLETED OUT OF SEQUENCE!</color>", false, 200, 2f);
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", "<color=red>EVENT WILL TRIGGER DURING NEXT VERIFICATION!</color>", false, 200, 2f);
                PluginSetup.LogSource.LogWarning("WARNING: EVENT WAS COMPLETED BEFORE VERIFICATION PHASE! QUEUEING ACTIVATION");
                return;
            }

            switch (configData.WaveInfo[waveIndex].EventType)
            {
                case eReactorEventType.Generator:
                case eReactorEventType.TerminalUplink:
                case eReactorEventType.InsertBigPickup:
                case eReactorEventType.TerminalGather:
                    completedObjectives++;
                    string formattedString = string.Format(configData.WaveInfo[waveIndex].CompletedObjectiveMessage, completedObjectives, configData.WaveInfo[waveIndex].AmountNeeded);
                    GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", formattedString, false, 200, 4f);
                    if (completedObjectives == configData.WaveInfo[waveIndex].AmountNeeded) 
                    {
                        if (SNet.IsMaster)
                            Reactor.OnTerminalStartupSequenceVerify();
                        completedObjectives = 0;
                    }
                    if (wardenEvents.Count > 0)
                        ExtraManager.CallWardenEventsFromList(wardenEvents[completedObjectives - 1]);
                    break;
                case eReactorEventType.BackdoorCommand:
                    GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", configData.WaveInfo[waveIndex].CompletedObjectiveMessage, false, 200, 4f);
                    if (SNet.IsMaster)
                        Reactor.OnTerminalStartupSequenceVerify();
                    if (wardenEvents.Count > 0)
                        ExtraManager.CallWardenEventsFromList(wardenEvents[0]);
                    break;
                default:
                    break;
            }
        }

        private void Update() 
        {
            if (Reactor.m_currentState.status == eReactorStatus.Inactive_Idle || GameStateManager.CurrentStateName != eGameStateName.InLevel)
                return;
            for (int WaveIndex = 0; WaveIndex < configData.WaveInfo.Count; WaveIndex++)
            {
                if (configData.WaveInfo[WaveIndex].WaveNumber == Reactor.m_currentWaveCount) 
                {
                    if (configData.WaveInfo[WaveIndex].GoToState)
                        Reactor.AttemptInteract(configData.WaveInfo[WaveIndex].TargetState);

                    VerifyChecks(configData.WaveInfo[WaveIndex].EventType, configData.WaveInfo[WaveIndex]);
                    canTriggerVerifyAction = Reactor.ReadyForVerification && onVerifyDone.Count > 0;
                    if (Reactor.m_currentState.verifyFailed)
                        VerifyFailChecks(configData.WaveInfo[WaveIndex]);
                }
            }

            if (Reactor.m_currentState.status != eReactorStatus.Active_Idle || !startMalfunction)
                return;
            float num1 = malfunctionTimer -= 1f * Time.deltaTime;
            GuiManager.PlayerLayer.m_objectiveTimer.UpdateTimerTitle(configData.ReactorMalfunctionGUI);
            GuiManager.PlayerLayer.m_objectiveTimer.UpdateTimerText(num1, num1, Color.yellow);
            if (showTimer)
            {
                GuiManager.PlayerLayer.m_objectiveTimer.SetTimerActive(true);
                GuiManager.PlayerLayer.m_objectiveTimer.SetTimerTextEnabled(true);
                showTimer = false;
            }
            if (canChangeLights)
            {
                foreach (CollectedLight light in Reactor.m_lightCollection.collectedLights)
                {
                    light.light.ChangeColor(configData.lightOptions.LightColor);
                    light.light.ChangeIntensity(configData.lightOptions.LightIntensity);
                }
                canChangeLights = false;
            }
            Reactor.m_lightCollection.UpdateRandomMode(configData.lightOptions.LightBlink);
            if (malfunctionTimer <= 0) 
            {
                PlayerManager.Current.m_localPlayerAgentInLevel.Damage.ExplosionDamage(100f, Reactor.transform.position, new Vector3());
                startMalfunction = false;
            }
        }

        private void VerifyChecks(eReactorEventType eventType, ReactorEventsConfig data)
        {
            if (!Reactor.ReadyForVerification)
                return;

            if (onVerifyDone.Count > 0 && canTriggerVerifyAction)
            {
                for (int i = 0; i < onVerifyDone.Count; i++)
                {
                    Action currentAction = onVerifyDone.Dequeue();
                    currentAction?.Invoke();
                }
                canTriggerVerifyAction = false;
                return;
            }

            if (data.AutoVerify)
            {
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", data.CompletedObjectiveMessage, false, 200, 4f);
                if (SNet.IsMaster)
                    Reactor.OnTerminalStartupSequenceVerify();
            }

            switch (eventType)
            {
                case eReactorEventType.Generator:
                case eReactorEventType.TerminalUplink:
                case eReactorEventType.InsertBigPickup:
                case eReactorEventType.TerminalGather:
                    string formattedString = string.Format(data.GuiMessage, completedObjectives, data.AmountNeeded);
                    Reactor.SetGUIMessage(true, formattedString, ePUIMessageStyle.Bioscan);
                    break;
                case eReactorEventType.BackdoorCommand:
                    Reactor.SetGUIMessage(true, data.GuiMessage, ePUIMessageStyle.Bioscan);
                    break;
            }
        }

        private void VerifyFailChecks(ReactorEventsConfig data)
        {
            if (GameStateManager.CurrentStateName != eGameStateName.InLevel)
                return;
            if (data.EndGameOnVerifyFail)
                PlayerManager.Current.m_localPlayerAgentInLevel.Damage.ExplosionDamage(100f, new Vector3(), new Vector3());
        }

        public void OnCheckpointReload()
        {
            completedObjectives = 0;
            if (GeneratorScripts.Count > 0)
                for (int i = 0; i < GeneratorScripts.Count; i++)
                    GeneratorScripts[i].OnCheckPoint();
            if (UplinkScripts.Count > 0)
                for (int US = 0; US < UplinkScripts.Count; US++)
                    UplinkScripts[US].OnCheckpoint();
        }

        public void OnCheckpointStored()
        {
            
        }
    }
}
