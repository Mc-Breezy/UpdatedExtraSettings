using ChainedPuzzles;
using GameData;
using LevelGeneration;
using Localization;
using SNetwork;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Patches.HSUActivatorPatches;
using UpdatedExtraSettings.PluginInfo;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.GameScripts.WardenObjectives;
using UpdatedExtraSettings.GameScripts.TimedDoors;
using GTFO.API;
using UnityEngine;
using UpdatedExtraSettings.Managers.PowerOnZones;
using Enemies;
using UpdatedExtraSettings.GameScripts.Misc;

namespace UpdatedExtraSettings.Patches.ActionClasses
{
    internal class LevelGenActions
    {
        public static void SetupActions()
        {
            ReactorEventsPatches.OnReactorBuildDone += ReactorEventsPatches.ReactorEventSetup;
            HackSecurityDoorPatches.OnChainedPuzzleSetup += HackSecurityDoorPatches.SetupHackLocks;
            PortalTerminalCommandPatches.OnPortalSetup += PortalTerminalCommandPatches.PortalSetup;
            GeneratorCore_SyncStatus_PF.OnSyncStatusChanged += OnGenStatusChange;
            ActivatorCore_SetupFromCustomGeomorph_PF.OnSetupFromCustomGeomorph += OnActivatorSetupFromGeomorph;
            BuilderActions.OnBuildDone += SetupTimedDoors;
            BuilderActions.OnBuildDone += PowerAllZonesSetup;
            BuilderActions.OnBuildDone += SetupWorldInteractions;
            BuilderActions.OnBuild += ResetValues;
            LevelAPI.OnEnterLevel += SpawnCustomEnemyGroups;
        }

        static void ResetValues()
        {
            EnemyActions.EnemyDeathCount = 0;
            EnemyActions.EnemyDeathCountOnCheckpoint = 0;
            ChainedPuzzleActions.ScanCreationIndex = 0;
            CustomTScansPatches.ScanCreationIndex = 0;
        }

        static void SetupWorldInteractions()
        {
            if (!MiscConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            List<WorldInteractionTriggerConfig> configs = MiscConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].WorldObjectInteractions;
            for (int i = 0; i < configs.Count; i++)
            {
                LG_WorldEventObject worldObject = WorldEventManager.Current.m_uniqueWorldEventObjectMap[configs[i].WorldObjectName];
                worldObject.gameObject.AddComponent<WorldInteractionCheckerScript>().Setup(configs[i]);
            }
        }

        static void PowerAllZonesSetup()
        {
            if (!PowerAllZonesConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            BuilderActions.OnLevelCleanup += PowerZoneObjectiveManager.Current.OnLevelCleanup;
            PowerZoneObjectiveManager.Current.SetData(PowerAllZonesConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout]);
            List<PowerZoneConfig> zoneInfo = PowerAllZonesConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].ZoneInfo;
            for (int i = 0; i < zoneInfo.Count; i++)
            {
                Builder.CurrentFloor.TryGetZoneByLocalIndex(zoneInfo[i].TargetZone.DimensionIndex, zoneInfo[i].TargetZone.Layer, zoneInfo[i].TargetZone.ZoneIndex, out LG_Zone targetZone);
                PowerZoneManager manager = new PowerZoneManager();
                manager.Setup(targetZone, zoneInfo[i]);
            }
        }

        static void SpawnCustomEnemyGroups()
        {
            if (!CustomEnemySpawnsConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            GroupInfo info = CustomEnemySpawnsConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
            for (int i = 0; i < info.GroupSpawns.Count; i++)
            {
                GroupSpawnInfo spawnInfo = info.GroupSpawns[i];
                LG_Zone targetZone = ExtraManager.GetZone(spawnInfo.TargetZone);
                int areaIndex = spawnInfo.TargetZone.AreaIndex;
                LG_Area targetArea = targetZone.m_areas[areaIndex];
                Vector3 position = spawnInfo.spawnPosition;
                if (spawnInfo.RandomSpawn)
                {
                    ExtraManager.SyncGenerateRandomNumber(0, spawnInfo.PossibleAreas.Length);
                    areaIndex = ExtraManager.SyncedNumber;
                    targetArea = targetZone.m_areas[areaIndex];
                    position = targetArea.m_courseNode.GetRandomPositionInside();
                }
                if (spawnInfo.SingleEnemy)
                    EnemyAgent.SpawnEnemy(spawnInfo.EnemyGroupDataBlockID, position, targetArea.m_courseNode, spawnInfo.EnemyMode);
                else
                {
                    EnemyGroupDataBlock block = GameDataBlockBase<EnemyGroupDataBlock>.GetBlock(spawnInfo.EnemyGroupDataBlockID);
                    Mastermind.Current.SpawnGroup(position, targetArea.m_courseNode, spawnInfo.EnemyGroupType, spawnInfo.EnemyGroupSpawnType, block, spawnInfo.PopulationScore, spawnInfo.SpawnOnLineVec);
                }
                PluginSetup.LogSource.LogDebug($"Spawning an enemy group with groupID: {spawnInfo.EnemyGroupDataBlockID}");
            }
            for (int i = 0; i < info.EnemyWaveSpawnPoints.Count; i++)
            {
                LG_Zone targetZone = ExtraManager.GetZone(info.EnemyWaveSpawnPoints[i].TargetZone);
                LG_Area targetArea = targetZone.m_areas[info.EnemyWaveSpawnPoints[i].TargetZone.AreaIndex];
                GameObject spawnPoint = new GameObject($"SpawnPoint_{targetZone.AliasName}_{i}_{(int)targetZone.DimensionIndex}");
                spawnPoint.transform.parent = targetArea.transform;
                spawnPoint.transform.position = new Vector3(info.EnemyWaveSpawnPoints[i].spawnPosition.x, info.EnemyWaveSpawnPoints[i].spawnPosition.y, info.EnemyWaveSpawnPoints[i].spawnPosition.z);
                LG_WorldEventObject worldObject = spawnPoint.AddComponent<LG_WorldEventObject>();
                worldObject.Setup(targetArea);
                WorldEventManager.RegisterWorldEventObject(worldObject);
                targetArea.RegisterEnemySpawnPoint(spawnPoint.transform);
                PluginSetup.LogSource.LogDebug($"Created a spawnpoint for {targetArea.name}");
            }
        }

        static void SetupTimedDoors()
        {
            if (!TimedDoorsConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            for (int i = 0; i < TimedDoorsConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count; i++)
            {
                TimedDoorsSecondConfig config = TimedDoorsConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i];
                LG_SecurityDoor secDoor = ExtraManager.GetDoorByPlacement(config.DoorLocation);
                ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(config.TerminalPlacement));
                int terminalIndex = config.TerminalPlacement.Random ? ExtraManager.SyncedNumber : config.TerminalPlacement.GenTermIndex;
                LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(config.TerminalPlacement, terminalIndex);
                terminal.gameObject.AddComponent<TimedDoorScript>().Setup(terminal, secDoor, config);
            }
        }

        static void OnActivatorSetupFromGeomorph(LG_HSUActivator_Core core)
        {
            return;
            if (core.m_isWardenObjective)
                return;
            core.gameObject.AddComponent<HSUActivatorScript>().Setup(core);
            uint[] ItemIds = new uint[2] { 137, 141 };
            uint ChainedPuzzleID = 0;
            UnityEngine.Vector3 Position = UnityEngine.Vector3.zeroVector;
            ChainedPuzzleInstance? chainedPuzzleOnActivate = null;
            bool addItemToScan = false;
            bool canTakeOutItem = false;
            eCarryItemInsertTargetType targetType = eCarryItemInsertTargetType.SmallHSU;
            if (ReactorWaveEventsConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout)) 
            {
                List<ReactorPlacementConfig> ReactorPlacements = ReactorWaveEventsConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
                int Count = ReactorPlacements.Count;
                for (int i = 0; i < Count; i++)
                    for (int h = 0; h < ReactorPlacements[i].ActivatorInfo.Count; h++)
                        if (ExtraManager.DoesObjectiveMatch(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(core.SpawnNode.m_dimension.DimensionIndex, core.OriginLayer, core.SpawnNode.m_zone.LocalIndex), new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(ReactorPlacements[i].ActivatorInfo[h].ActivatorPlacement.DimensionIndex, ReactorPlacements[i].ActivatorInfo[h].ActivatorPlacement.Layer, ReactorPlacements[i].ActivatorInfo[h].ActivatorPlacement.ZoneIndex)))
                        {
                            ItemIds = ReactorPlacements[i].ActivatorInfo[h].ItemIDsForActivator;
                            ChainedPuzzleID = ReactorPlacements[i].ActivatorInfo[h].ChainedPuzzleID;
                            Position = ReactorPlacements[i].ActivatorInfo[h].ScanPosition;
                            addItemToScan = ReactorPlacements[i].ActivatorInfo[h].RequireItemInExitScan;
                            canTakeOutItem = ReactorPlacements[i].ActivatorInfo[h].CanTakeOutItem;
                            HSUActivatorScript script = core.gameObject.GetComponent<HSUActivatorScript>();
                            script.HSUInfo = ReactorPlacements[i].ActivatorInfo[h];
                            targetType = ReactorPlacements[i].ActivatorInfo[h].TargetType;
                        }
            }
            if (ChainedPuzzleID != 0)
            {
                ChainedPuzzleDataBlock block = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(ChainedPuzzleID);
                if (Position == UnityEngine.Vector3.zeroVector)
                    Position = core.m_itemGoingInAlign.position;
                chainedPuzzleOnActivate = ChainedPuzzleManager.CreatePuzzleInstance(block, core.SpawnNode.m_area, Position, core.SpawnNode.m_area.transform);
            }
            core.m_linkedItemGoingIn = core.SpawnPickupItemOnAlign(ItemIds[0], core.m_itemGoingInAlign, false, -1);
            core.m_linkedItemComingOut = core.SpawnPickupItemOnAlign(ItemIds[1], core.m_itemComingOutAlign, false, -1);
            LG_LevelInteractionManager.DeregisterTerminalItem(core.m_linkedItemGoingIn.GetComponentInChildren<iTerminalItem>());
            LG_LevelInteractionManager.DeregisterTerminalItem(core.m_linkedItemComingOut.GetComponentInChildren<iTerminalItem>());
            core.m_linkedItemGoingIn.SetPickupInteractionEnabled(false);
            core.m_linkedItemComingOut.SetPickupInteractionEnabled(false);
            core.m_insertHSUInteractionTargetComp.gameObject.GetComponent<LG_GenericCarryItemInteractionTarget>().m_insertType = targetType;
            //core.m_insertHSUInteraction.OnInteractionSelected = (Action<PlayerAgent>)((player) => { });
            core.m_sequencerInsertItem.OnSequenceDone = (Action)(() =>
            {
                pHSUActivatorState state = core.m_stateReplicator.State;
                if (!state.isSequenceIncomplete)
                {
                    PluginSetup.LogSource.LogError("Activator sequence was completed already");
                }
                state.isSequenceIncomplete = false;
                core.m_stateReplicator.SetStateUnsynced(state);
                PluginSetup.LogSource.LogError("HSUInsertSequenceDone");
                if (core.m_triggerExtractSequenceRoutine != null)
                    core.StopCoroutine(core.m_triggerExtractSequenceRoutine);
                //SNET.IsMaster check???
                if (SNet.IsMaster)
                {
                    core.m_triggerExtractSequenceRoutine = core.StartCoroutine(core.TriggerRemoveSequence());

                    if (!chainedPuzzleOnActivate)
                    {
                        core.m_triggerExtractSequenceRoutine = core.StartCoroutine(core.TriggerRemoveSequence());
                        return;
                    }
                    chainedPuzzleOnActivate.OnPuzzleSolved += (Action)(() =>
                    {
                        core.StartCoroutine(core.TriggerRemoveSequence());
                    });
                    chainedPuzzleOnActivate.AttemptInteract(eChainedPuzzleInteraction.Activate);
                }
            });

            core.m_sequencerExtractItem.OnSequenceDone = (Action)(() =>
            {
                SNet_StateReplicator<pHSUActivatorState, pHSUActivatorInteraction> stateReplicator = core.m_stateReplicator;
                pHSUActivatorState state = core.m_stateReplicator.State;
                state.isSequenceIncomplete = true;
                stateReplicator.SetStateUnsynced(state);
                if (SNet.IsMaster)
                {
                    pHSUActivatorInteraction pHSUActivatorInteraction = default;
                    pHSUActivatorInteraction.type = eHSUActivatorInteractionType.SetExtractDone;
                    core.AttemptInteract(pHSUActivatorInteraction);
                }
            });

            if (addItemToScan)
            {
                core.m_sequencerExtractionDone.OnSequenceDone += (Action)(() =>
                {
                    core.LinkedItemComingOut.m_navMarkerPlacer.SetMarkerVisible(true);

                    WardenObjectiveManager.AddObjectiveItemAsRequiredForExitScan(true, new iWardenObjectiveItem[]
                    {
                        new iWardenObjectiveItem(core.m_linkedItemComingOut.Pointer)
                    });
                    PluginSetup.LogSource.LogDebug("Requring item for exit scan");
                });
            }
            if (canTakeOutItem)
            {
                core.m_sequencerExtractionDone.OnSequenceDone += (Action)(() =>
                {
                    core.LinkedItemComingOut.m_navMarkerPlacer.SetMarkerVisible(true);
                    core.LinkedItemComingOut.m_itemCuller.EnableRendering(true);
                    PluginSetup.LogSource.LogDebug("Can Take Out Item");
                });
            }
        }

        public static void OnGenStatusChange(LG_PowerGenerator_Core core, pPowerGeneratorState state)
        {
            GeneratorActions.ReactorGenCheck(core, state);
            GeneratorActions.PowerZoneGenCheck(core, state);
        }

        public static void BuildUplinkTerminals(Extras.Placements terminalPlacement, Extras.UplinkInfo uplinkInfo, Extras.Placements? receiverPlacement = default)
        {
            LG_Zone terminalZone;
            Builder.CurrentFloor.TryGetZoneByLocalIndex(terminalPlacement.DimensionIndex, terminalPlacement.Layer, terminalPlacement.ZoneIndex, out terminalZone);
            LG_ComputerTerminal uplinkTerminal = terminalZone.TerminalsSpawnedInZone[terminalPlacement.GenTermIndex];
            if (!uplinkTerminal)
                return;
            if (uplinkTerminal.m_isWardenObjective && uplinkTerminal.UplinkPuzzle != null)
                return;

            if (uplinkInfo.IsCorrupted)
            {
                //LG_Zone receiverZone;
                //Builder.CurrentFloor.TryGetZoneByLocalIndex(receiverPlacement.DimensionIndex, receiverPlacement.Layer, receiverPlacement.ZoneIndex, out receiverZone);
                ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(receiverPlacement));
                int terminalIndex = uplinkInfo.RandomReceiver ? ExtraManager.SyncedNumber : receiverPlacement.GenTermIndex;
                LG_ComputerTerminal receiverTerminal = ExtraManager.GetTerminalFromIndex(receiverPlacement, terminalIndex);
                //LG_ComputerTerminal receiverTerminal = receiverZone.TerminalsSpawnedInZone[receiverPlacement.TerminalIndex];
                if (!receiverTerminal)
                    return;
                if (receiverTerminal.Pointer == uplinkTerminal.Pointer)
                    return;
                uplinkTerminal.CorruptedUplinkReceiver = receiverTerminal;
                receiverTerminal.CorruptedUplinkReceiver = uplinkTerminal;
            }
            uplinkTerminal.UplinkPuzzle = new TerminalUplinkPuzzle();
            SetupUplinkPuzzle(uplinkTerminal.UplinkPuzzle, uplinkTerminal, uplinkInfo);
            uplinkTerminal.m_command.AddCommand(!uplinkTerminal.CorruptedUplinkReceiver ? TERM_Command.TerminalUplinkConnect : TERM_Command.TerminalCorruptedUplinkConnect, "UPLINK_CONNECT", new LocalizedText()
            {
                UntranslatedText = Text.Get(3914968919U),
                Id = 3914968919U
            }, TERM_CommandRule.Normal);
            uplinkTerminal.m_command.AddCommand(TERM_Command.TerminalUplinkVerify, "UPLINK_VERIFY", new LocalizedText()
            {
                UntranslatedText = Text.Get(1728022075U),
                Id = 1728022075U
            }, TERM_CommandRule.Normal);

            if (uplinkInfo.ChainedPuzzleToStart != 0)
            {
                ChainedPuzzleDataBlock chainedPuzzle = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(uplinkInfo.ChainedPuzzleToStart);
                uplinkTerminal.m_chainPuzzleForWardenObjective = ChainedPuzzleManager.CreatePuzzleInstance(chainedPuzzle, uplinkTerminal.SpawnNode.m_area, uplinkTerminal.m_wardenObjectiveSecurityScanAlign.position, uplinkTerminal.transform);
            }
        }

        public static void BuildUplinkTerminals(LG_ComputerTerminal terminal, Extras.UplinkInfo uplinkInfo, Extras.Placements? receiverPlacement = default)
        {
            if (!terminal)
                return;
            if (terminal.m_isWardenObjective && terminal.UplinkPuzzle != null)
                return;

            if (uplinkInfo.IsCorrupted)
            {
                //LG_Zone receiverZone;
                //Builder.CurrentFloor.TryGetZoneByLocalIndex(receiverPlacement.DimensionIndex, receiverPlacement.Layer, receiverPlacement.ZoneIndex, out receiverZone);
                ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(receiverPlacement));
                int terminalIndex = uplinkInfo.RandomReceiver ? ExtraManager.SyncedNumber : receiverPlacement.GenTermIndex;
                LG_ComputerTerminal receiverTerminal = ExtraManager.GetTerminalFromIndex(receiverPlacement, terminalIndex);
                //LG_ComputerTerminal receiverTerminal = receiverZone.TerminalsSpawnedInZone[receiverPlacement.TerminalIndex];
                if (!receiverTerminal)
                    return;
                if (receiverTerminal.Pointer == terminal.Pointer)
                    return;
                terminal.CorruptedUplinkReceiver = receiverTerminal;
                receiverTerminal.CorruptedUplinkReceiver = terminal;
            }
            terminal.UplinkPuzzle = new TerminalUplinkPuzzle();
            SetupUplinkPuzzle(terminal.UplinkPuzzle, terminal, uplinkInfo);
            terminal.m_command.AddCommand(!terminal.CorruptedUplinkReceiver ? TERM_Command.TerminalUplinkConnect : TERM_Command.TerminalCorruptedUplinkConnect, "UPLINK_CONNECT", new LocalizedText()
            {
                UntranslatedText = Text.Get(3914968919U),
                Id = 3914968919U
            }, TERM_CommandRule.Normal);
            terminal.m_command.AddCommand(TERM_Command.TerminalUplinkVerify, "UPLINK_VERIFY", new LocalizedText()
            {
                UntranslatedText = Text.Get(1728022075U),
                Id = 1728022075U
            }, TERM_CommandRule.Normal);

            if (uplinkInfo.ChainedPuzzleToStart != 0)
            {
                ChainedPuzzleDataBlock chainedPuzzle = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(uplinkInfo.ChainedPuzzleToStart);
                terminal.m_chainPuzzleForWardenObjective = ChainedPuzzleManager.CreatePuzzleInstance(chainedPuzzle, terminal.SpawnNode.m_area, terminal.m_wardenObjectiveSecurityScanAlign.position, terminal.transform);
            }
        }

        static void SetupUplinkPuzzle(TerminalUplinkPuzzle puzzle, LG_ComputerTerminal terminal, Extras.UplinkInfo uplinkInfo)
        {
            puzzle.m_rounds = new Il2CppSystem.Collections.Generic.List<TerminalUplinkPuzzleRound>();
            puzzle.TerminalUplinkIP = SerialGenerator.GetIpAddress();
            puzzle.m_roundIndex = 0;
            puzzle.m_lastRoundIndexToUpdateGui = -1;
            puzzle.m_position = terminal.transform.position;
            puzzle.IsCorrupted = uplinkInfo.IsCorrupted && terminal.CorruptedUplinkReceiver;
            puzzle.m_terminal = terminal;
            uint num = Math.Max(uplinkInfo.NumberOfRounds, 1U);
            int num2 = 0;
            while (num2 < num)
            {
                int num3 = 6;
                TerminalUplinkPuzzleRound terminalUplinkPuzzleRound = new TerminalUplinkPuzzleRound()
                {
                    CorrectIndex = Builder.SessionSeedRandom.Range(0, num3),
                    Prefixes = new string[num3],
                    Codes = new string[num3]
                };
                for (int i = 0; i < num3; i++)
                {
                    terminalUplinkPuzzleRound.Codes[i] = SerialGenerator.GetCodeWord();
                    terminalUplinkPuzzleRound.Prefixes[i] = SerialGenerator.GetCodeWordPrefix();
                }
                puzzle.m_rounds.Add(terminalUplinkPuzzleRound);
                num2++;
            }
        }
    }
}
