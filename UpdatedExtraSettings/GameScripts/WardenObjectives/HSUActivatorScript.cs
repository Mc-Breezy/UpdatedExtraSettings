using ChainedPuzzles;
using GameData;
using LevelGeneration;
using Player;
using SNetwork;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts.ReactorEvents;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.GameScripts.WardenObjectives
{
    public class HSUActivatorScript : MonoBehaviour
    {
        public LG_HSUActivator_Core? Core;
        public ReactorEventScript? EventScript;
        private ChainedPuzzleInstance? chainedPuzzleOnActivate;
        public Extras.HSUActivatorPlacement? HSUInfo;
        private LG_WardenObjective_Reactor _reactor => EventScript.Reactor;
        public int WaveNumberActive, Index;
        private List<List<WardenObjectiveEventData>> eventsOnComplete = new List<List<WardenObjectiveEventData>>();

        public void Setup(LG_HSUActivator_Core core, List<WardenObjectiveEventData>? events = null)
        {
            Core = core;
            ResetManager.HSUActivatorScripts.Add(this);
            PluginSetup.LogSource.LogDebug($"Adding script to {core.PublicName}");
        }

        public void OnCheckpoint()
        {

        }

        private void Update()
        {
            if (!EventScript)
                return;
            if (Core.m_stateReplicator.m_currentState.status != eHSUActivatorStatus.WaitingForInsert)
                return;
            Core.m_insertHSUInteraction.SetActive(WaveNumberActive == _reactor.m_currentWaveCount);
        }

        public void OnInsertComplete()
        {
            if (EventScript)
            {
                EventScript.OnEventComplete(Index, eventsOnComplete);
                //To-DO: Implement reuse feature 
                if (HSUInfo.CanUseAgainForWave)
                {
                    pHSUActivatorState state = Core.m_stateReplicator.State;
                    state.status = eHSUActivatorStatus.WaitingForInsert;
                    state.isSequenceIncomplete = true;
                    Core.SyncStatusChanged(ref state, true);
                }
                PluginSetup.LogSource.LogDebug("HSUActivator activated for reactor");
            }
            else //TO-DO: Implement for non-reactor events
            {

            }
        }

        private void ConfigureChainedPuzzles(Extras.HSUActivatorPlacement placement)
        {
            if (placement.RequireItemInExitScan)
            {
                Core.m_sequencerExtractionDone.OnSequenceDone += (Action)(() =>
                {
                    Core.LinkedItemComingOut.m_navMarkerPlacer.SetMarkerVisible(true);

                    WardenObjectiveManager.AddObjectiveItemAsRequiredForExitScan(true, new iWardenObjectiveItem[]
                    {
                        new iWardenObjectiveItem(Core.m_linkedItemComingOut.Pointer)
                    });
                    PluginSetup.LogSource.LogDebug("Requring item for exit scan");
                });
            }
            if (placement.ChainedPuzzleID != 0)
            {
                ChainedPuzzleDataBlock block = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(placement.ChainedPuzzleID);
                Vector3 scanPosition = placement.ScanPosition;
                if (scanPosition == Vector3.zeroVector)
                    scanPosition = Core.m_itemGoingInAlign.position;
                chainedPuzzleOnActivate = ChainedPuzzleManager.CreatePuzzleInstance(block, Core.SpawnNode.m_area, scanPosition, Core.SpawnNode.m_area.transform);
            }
        }

        public void SetupFromReactorEvent(ReactorEventScript script, LG_WardenObjective_Reactor reactor, List<List<WardenObjectiveEventData>> events, int waveNumber, int index)
        {
            EventScript = script;
            WaveNumberActive = waveNumber;
            Index = index;
            eventsOnComplete = events;

            /*
            Core.m_linkedItemGoingIn = Core.SpawnPickupItemOnAlign(HSUInfo.BigItemGoingIn, Core.m_itemGoingInAlign, false, -1);
            Core.m_linkedItemComingOut = Core.SpawnPickupItemOnAlign(HSUInfo.BigItemGoingOut, Core.m_itemComingOutAlign, false, -1);
            LG_LevelInteractionManager.DeregisterTerminalItem(Core.m_linkedItemGoingIn.GetComponentInChildren<iTerminalItem>());
            LG_LevelInteractionManager.DeregisterTerminalItem(Core.m_linkedItemComingOut.GetComponentInChildren<iTerminalItem>());
            Core.m_linkedItemGoingIn.SetPickupInteractionEnabled(false);
            Core.m_linkedItemComingOut.SetPickupInteractionEnabled(false);
            ConfigureChainedPuzzles(HSUInfo);
            Core.m_insertHSUInteraction.OnInteractionSelected = (Action<PlayerAgent>)((player) => { });
            Core.m_sequencerInsertItem.OnSequenceDone = (Action)(() =>
            {
                pHSUActivatorState state = Core.m_stateReplicator.State;
                if (!state.isSequenceIncomplete)
                {
                    PluginSetup.LogSource.LogError("Activator sequence was completed already");
                }
                state.isSequenceIncomplete = false;
                Core.m_stateReplicator.SetStateUnsynced(state);
                PluginSetup.LogSource.LogError("HSUInsertSequenceDone");
                if (Core.m_triggerExtractSequenceRoutine != null)
                    Core.StopCoroutine(Core.m_triggerExtractSequenceRoutine);
                if (SNet.IsMaster)
                {
                    if (!chainedPuzzleOnActivate)
                    {
                        Core.m_triggerExtractSequenceRoutine = Core.StartCoroutine(Core.TriggerRemoveSequence());
                        return;
                    }
                    chainedPuzzleOnActivate.OnPuzzleSolved += (Action)(() =>
                    {
                        Core.StartCoroutine(Core.TriggerRemoveSequence());
                    });
                    chainedPuzzleOnActivate.AttemptInteract(eChainedPuzzleInteraction.Activate);
                }
            });

            Core.m_sequencerExtractItem.OnSequenceDone = (Action)(() =>
            {
                SNet_StateReplicator<pHSUActivatorState, pHSUActivatorInteraction> stateReplicator = Core.m_stateReplicator;
                pHSUActivatorState state = Core.m_stateReplicator.State;
                state.isSequenceIncomplete = true;
                stateReplicator.SetStateUnsynced(state);
                if (SNet.IsMaster)
                {
                    pHSUActivatorInteraction pHSUActivatorInteraction = default;
                    pHSUActivatorInteraction.type = eHSUActivatorInteractionType.SetExtractDone;
                    Core.AttemptInteract(pHSUActivatorInteraction);
                }
            });
            */
            PluginSetup.LogSource.LogDebug($"Setting up {Core.PublicName} with {reactor.PublicName} for Wave {waveNumber}");
        }
    }
}
