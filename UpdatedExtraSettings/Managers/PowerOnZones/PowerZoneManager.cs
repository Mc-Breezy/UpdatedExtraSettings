using AIGraph;
using AK;
using BepInEx.Unity.IL2CPP.Utils;
using LevelGeneration;
using Player;
using System.Collections;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts.PowerAllZones;
using UpdatedExtraSettings.Patches;

namespace UpdatedExtraSettings.Managers.PowerOnZones
{
    public class PowerZoneManager
    {
        public LG_Zone? TargetZone;
        public GlobalZoneIndex zoneIndex;
        private PowerZoneConfig? configData;

        private List<PowerZoneTerminalScript> terminalScripts = new List<PowerZoneTerminalScript>();
        private List<PowerZoneGeneratorScript> generatorScripts = new List<PowerZoneGeneratorScript>();

        private Il2CppSystem.Collections.Generic.List<LG_ComputerTerminal> terminalsInZone = new();
        private List<LG_Light> lightsInZone = new List<LG_Light>();
        private List<ValueTuple<GameObject, LG_DoorButton>> buttonsInZone = new();
        private List<LG_Gate> gatesInZone = new List<LG_Gate>();
        private int amountCompleted, amountCompletedOnCheckpoint;
        private bool isPowered, isPoweredAtCheckpoint;
        private int eventCompletionsNeeded;

        public void Setup(LG_Zone zone, PowerZoneConfig config)
        {
            TargetZone = zone;
            terminalsInZone = zone.TerminalsSpawnedInZone;
            configData = config;
            zoneIndex = new GlobalZoneIndex(zone.DimensionIndex, zone.Layer.m_type, zone.LocalIndex);

            foreach (AIG_CourseNode node in zone.m_courseNodes)
                foreach (LG_Light light in node.m_lightsInNode)
                    lightsInZone.Add(light);

            foreach (LG_Area areas in zone.m_areas)
                foreach (LG_Gate gates in areas.m_gates)
                {
                    if (gates && gates.SpawnedDoor != null)
                    {
                        gatesInZone.Add(gates);
                        switch (gates.SpawnedDoor.DoorType)
                        {
                            case eLG_DoorType.Weak:
                                LG_WeakDoor WeakDoor = gates.SpawnedDoor.TryCast<LG_WeakDoor>();
                                if (WeakDoor)
                                {
                                    LG_DoorButton[] Buttons = new LG_DoorButton[2] { WeakDoor.m_buttons[0], WeakDoor.m_buttons[1] };
                                    GameObject[] Panels = new GameObject[2] { Buttons[0].m_anim.gameObject, Buttons[1].m_anim.gameObject };
                                    buttonsInZone.Add(new(Panels[0], Buttons[0]));
                                    buttonsInZone.Add(new(Panels[1], Buttons[1]));
                                }
                                break;
                        }
                    }
                }
            PowerZoneObjectiveManager.Current.RegisterZone(this);

            if (config.TerminalPlacements.Count > 0)
            {
                foreach (var terminalLocation in config.TerminalPlacements)
                {
                    eventCompletionsNeeded++;
                    ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(terminalLocation.TerminalPlacement));
                    int terminalIndex = terminalLocation.TerminalPlacement.Random ? ExtraManager.SyncedNumber : terminalLocation.TerminalPlacement.GenTermIndex;
                    LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(terminalLocation.TerminalPlacement, terminalIndex);
                    terminal.gameObject.AddComponent<PowerZoneTerminalScript>().Setup(terminalLocation, terminal, this);
                }
            }
            if (config.GeneratorPlacements.Count > 0)
            {
                foreach (var genLocation in config.GeneratorPlacements)
                {
                    if (genLocation.isObjective)
                        eventCompletionsNeeded++;

                    ExtraManager.SyncGenerateRandomNumber(0, Generator_Core_Setup_PF.GenInfo[new(genLocation.GeneratorPlacement.DimensionIndex, genLocation.GeneratorPlacement.Layer, genLocation.GeneratorPlacement.ZoneIndex)].GenCores.Count);
                    int genIndex = genLocation.GeneratorPlacement.Random ? ExtraManager.SyncedNumber : genLocation.GeneratorPlacement.GenTermIndex;
                    LG_PowerGenerator_Core core = Generator_Core_Setup_PF.GetCoreByIndex(genLocation.GeneratorPlacement.DimensionIndex, genLocation.GeneratorPlacement.Layer, genLocation.GeneratorPlacement.ZoneIndex, genIndex);
                    core.gameObject.AddComponent<PowerZoneGeneratorScript>().Setup(core, genLocation, this);
                }
            }
        }

        public void OnCheckpointStored() 
        {
            amountCompletedOnCheckpoint = amountCompleted;
            isPoweredAtCheckpoint = isPowered;
            if (terminalScripts.Count > 0)
                foreach (var tScripts in terminalScripts)
                    tScripts.OnCheckpointStored();
            if (generatorScripts.Count > 0)
                foreach (var gScripts in generatorScripts)
                    gScripts.OnCheckpointStored();
        }

        public void OnCheckpointReload() 
        {
            amountCompleted = amountCompletedOnCheckpoint;
            isPowered = isPoweredAtCheckpoint;
            if (terminalScripts.Count > 0)
                foreach (var tScripts in terminalScripts)
                    tScripts.OnCheckpointReload();
            if (generatorScripts.Count > 0)
                foreach (var gScripts in generatorScripts)
                    gScripts.OnCheckpointReload();
        }

        public void OnEventSolve()
        {
            if (isPowered)
                return;

            amountCompleted++;
            if (amountCompleted == eventCompletionsNeeded) 
            {
                PowerZoneObjectiveManager.Current.OnZonePowered(this);
                if (configData.EventsOnZonePowered != null)
                    ExtraManager.CallWardenEventsFromList(configData.EventsOnZonePowered);
                StartToggleMode(true, true, true);
                isPowered = true;
            }
        }

        public void StartToggleMode(bool isPowered, bool playSound, bool bypassSlowLights) => MonoBehaviourExtensions.StartCoroutine(TargetZone, ToggleMode(isPowered, playSound, bypassSlowLights));

        private IEnumerator ToggleMode(bool isPowered, bool playSound, bool bypassSlowLights)
        {
            foreach (LG_ComputerTerminal terminal in terminalsInZone)
                ToggleTerminal(terminal, isPowered);

            foreach (ValueTuple<GameObject, LG_DoorButton> buttons in buttonsInZone)
                ToggleDoorButton(buttons.Item2, buttons.Item1, isPowered);

            if (configData.SlowLights && !bypassSlowLights)
                foreach (LG_Light light in lightsInZone)
                {
                    yield return new WaitForSeconds(configData.TimeBetweenLights);
                    light.SetEnabled(isPowered);
                }
            else
                EnvironmentStateManager.AttemptSetExpeditionLightModeInZone(zoneIndex, isPowered);

            if (configData.DisableConnectedSecurityDoors)
                foreach (var door in configData.DoorsToTarget)
                    ToggleSecurityDoor(ExtraManager.GetZone(door).m_sourceGate, isPowered);

            PlayerAgent localPlayer = PlayerManager.GetLocalPlayerAgent();

            if (localPlayer.CourseNode.m_zone == TargetZone && playSound)
            {
                uint soundID = isPowered ? EVENTS.LIGHTS_ON_INTENSITY_4 : EVENTS.LIGHTS_OFF_GLOBAL;
                CellSound.Post(soundID, localPlayer.Position);
            }

            yield return null;
        }

        public static void ToggleSecurityDoor(LG_Gate gate, bool isPowered)
        {
            if (!gate)
                return;

            bool isApexDoor = gate.SpawnedDoor.DoorType == eLG_DoorType.Apex;

            switch (gate.SpawnedDoor.DoorType)
            {
                case eLG_DoorType.Weak:
                    break;
                case eLG_DoorType.Apex:
                case eLG_DoorType.Security:
                    LG_SecurityDoor secDoor = gate.SpawnedDoor.TryCast<LG_SecurityDoor>();
                    LG_SecurityDoor_Locks secLock = secDoor.m_locks.TryCast<LG_SecurityDoor_Locks>();
                    LG_SecurityDoor_Anim secdoorAnim = secDoor.m_anim.Cast<LG_SecurityDoor_Anim>();

                    switch (secDoor.m_securityDoorType)
                    {
                        case eSecurityDoorType.Security:
                            Transform crossing = secDoor.gameObject.transform.FindChild("crossing");
                            Transform doorBladeCuller = crossing.GetChild(0);
                            Transform door = doorBladeCuller.GetChild(0);
                            crossing.FindChild("Lighting holder").GetChild(0).GetChild(3).gameObject.SetActive(isPowered); //Disable light

                            Transform bottomDoor = door.GetChild(0);
                            GameObject iconToTogle = null;

                            if (secLock.ChainedPuzzleToSolve && !secLock.ChainedPuzzleToSolve.IsSolved)
                                if (secLock.ChainedPuzzleToSolve.Data.TriggerAlarmOnActivate)
                                    iconToTogle = bottomDoor.GetChild(2).gameObject; //Disable screen (Alarm)
                                else
                                    iconToTogle = bottomDoor.GetChild(1).gameObject; //Disable screen (Locked)
                            else
                                iconToTogle = bottomDoor.GetChild(3).gameObject; //Disable screen (Unlocked)

                            iconToTogle.SetActive(isPowered);

                            bottomDoor.FindChild("InteractionInterface").GetChild(4).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered); //Disable handle lights
                            door.GetChild(1).gameObject.GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered); //Disable border lights
                            break;
                        case eSecurityDoorType.Apex:
                            Transform apexCrossing = secDoor.gameObject.transform.FindChild("crossing");
                            Transform apexDoorBladeCuller = apexCrossing.GetChild(0);
                            Transform apexDoor = apexDoorBladeCuller.GetChild(0);
                            apexCrossing.FindChild("Lighting holder").GetChild(0).GetChild(3).gameObject.SetActive(isPowered); //Disable light

                            Transform centerTop = apexDoor.GetChild(0).GetChild(0);
                            Transform centerLowerLeft = apexDoor.GetChild(1).GetChild(0);
                            Transform centerLowerRight = apexDoor.GetChild(2).GetChild(0);

                            centerTop.GetChild(3).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered);
                            centerLowerLeft.GetChild(3).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered);
                            centerLowerRight.GetChild(3).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered);
                            apexDoor.GetChild(0).GetChild(4).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered);
                            apexDoor.GetChild(1).GetChild(4).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered);
                            apexDoor.GetChild(2).GetChild(4).GetComponent<MeshRenderer>().material.SetKeywordEnabled("_EMISSION", isPowered);
                            break;
                        case eSecurityDoorType.Bulkhead:
                            //SMALL BULKHEADS ARE DIFFERENT THAN LARGE ONES!!!!!! (8x4 = large) (4x4 = small)
                            if (secDoor.gameObject.name.Contains("main"))
                            {
                                Transform bulkheadCrossing = secDoor.transform.GetChild(1);
                                Transform bulkheadDoor = bulkheadCrossing.GetChild(0).GetChild(0);
                                bulkheadCrossing.FindChild("Lighting holder").GetChild(0).GetChild(3).gameObject.SetActive(isPowered); //Disable light
                                bulkheadDoor.GetChild(1).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered); //Disable door frame
                                bulkheadDoor.GetChild(0).GetChild(10).GetChild(0).GetChild(1).gameObject.SetActive(isPowered); //Hazard screen
                            }
                            else
                            {
                                Transform bulkheadCrossing = secDoor.transform.FindChild("crossing");
                                Transform bulkheadDoorBladeCuller = bulkheadCrossing.FindChild("DoorBladeCuller");
                                Transform bulkheadDoor = secDoor.gameObject.name.Contains("8x4") ? bulkheadDoorBladeCuller.FindChild("Bulkhead_Door_8x4") : bulkheadDoorBladeCuller.FindChild("Bulkhead_Door_4x4");
                                bulkheadDoorBladeCuller.GetComponentInChildren<LG_SpotLightAmbient>().gameObject.SetActive(isPowered); //Disable light
                                bulkheadCrossing.FindChild("BulkheadDoor_Hazard_Screen").FindChild("hazard_screen").GetChild(1).gameObject.SetActive(isPowered); //Hazard screen
                                                                                                                      //Disabling the lockpins
                                foreach (var pin in secdoorAnim.m_bulkheadLockPins)
                                    pin.material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                                //bulkheadDoor.GetChild(1).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                                //bulkheadDoor.GetChild(2).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                                //bulkheadDoor.GetChild(5).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                                //bulkheadDoor.GetChild(6).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                                //bulkheadDoor.GetChild(7).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                                //bulkheadDoor.GetChild(8).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().material.SetKeywordEnabled("ENABLE_EMISSIVE", isPowered);
                            }
                            break;
                    }

                    switch (secDoor.m_sync.GetCurrentSyncState().status)
                    {
                        case eDoorStatus.Closed_LockedWithKeyItem:
                            secLock.m_intUseKeyItem.SetActive(isPowered);
                            break;
                        case eDoorStatus.Closed_LockedWithChainedPuzzle:
                        case eDoorStatus.Closed_LockedWithChainedPuzzle_Alarm:
                        case eDoorStatus.Unlocked:
                            secLock.m_intOpenDoor.SetActive(isPowered);
                            break;
                        case eDoorStatus.Closed_LockedWithPowerGenerator:
                        case eDoorStatus.Closed_LockedWithNoKey:
                        case eDoorStatus.Closed_LockedWithBulkheadDC:
                            secLock.m_intCustomMessage.SetActive(isPowered);
                            break;
                    }
                    break;
            }
        }

        public static void ToggleDoorButton(LG_DoorButton button, GameObject panel, bool isPowered)
        {
            button.enabled = isPowered;
            panel.SetActive(isPowered);
        }

        public static void ToggleTerminal(LG_ComputerTerminal terminal, bool isPowered)
        {
            terminal.OnProximityExit();

            var interact = terminal.GetComponentInChildren<Interact_ComputerTerminal>(true);
            if (interact) 
            {
                interact.enabled = isPowered;
                interact.SetActive(isPowered);
            }
            
            var guixSceneLink = terminal.GetComponent<GUIX_VirtualSceneLink>();
            if (guixSceneLink && guixSceneLink.m_virtualScene)
            {
                guixSceneLink.m_virtualScene.screenRenderer.enabled = isPowered;
                guixSceneLink.m_virtualScene.screenRenderer.gameObject.SetActive(isPowered);
                //var virtualCam = guixSceneLink.m_virtualScene.virtualCamera;
                //var nearClip = isPowered ? 0.3f : 0f;
                //var farClip = isPowered ? 1000f : 0;
                //virtualCam.SetFovAndClip(virtualCam.paramCamera.fieldOfView, nearClip, farClip);
            }
            
            if (terminal.m_text)
                terminal.m_text.enabled = isPowered;

            if (!isPowered)
            {
                var interactionSource = terminal.m_localInteractionSource;
                if (interactionSource && interactionSource.FPItemHolder.InTerminalTrigger)
                    terminal.ExitFPSView();
            }
        }
    }
}
