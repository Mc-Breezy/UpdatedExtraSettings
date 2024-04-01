using BepInEx.Unity.IL2CPP.Utils.Collections;
using CellMenu;
using Enemies;
using FluffyUnderware.DevTools.Extensions;
using GameData;
using Gear;
using GTFO.API;
using LevelGeneration;
using Player;
using System.Collections;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles.WardenEventInfo;
using UpdatedExtraSettings.GameScripts;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.PowerOnZones;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.PluginInfo
{
    public interface ICustomEventHandler
    {
        public void Trigger(ExtendedWardenData data);
    }

    public class PowerZoneEventHandler : ICustomEventHandler
    {
        public void Trigger(ExtendedWardenData data)
        {
            PowerZoneObjectiveManager.Current.OnWardenEventTrigger(data);
            PluginSetup.LogSource.LogDebug("PowerZoneEventHandler: Triggered");
        }

        public PowerZoneEventHandler() => PluginSetup.LogSource.LogDebug($"{nameof(PowerZoneEventHandler)} has been created");
    }

    public class PortalActivatorEventHandler : ICustomEventHandler
    {
        public static Dictionary<GlobalZoneIndex, LG_DimensionPortal> Portals = new Dictionary<GlobalZoneIndex, LG_DimensionPortal>();

        public void Trigger(ExtendedWardenData data)
        {
            LG_Zone targetZone = ExtraManager.GetZone(data.DimensionIndex, data.Layer, data.LocalIndex);
            LG_DimensionPortal portal = Portals[new GlobalZoneIndex(targetZone.DimensionIndex, targetZone.Layer.m_type, targetZone.LocalIndex)];
            if (!portal) 
            {
                PluginSetup.LogSource.LogWarning("WARNING: The portal does not exist!");
                return;
            }
            portal.m_targetDimension = data.ExtraData.PortalInfo.TargetDimensionIndex;
            portal.m_targetZone = data.ExtraData.PortalInfo.TargetZoneIndex;
            portal.m_portalEventData = new WardenObjectiveEventData()
            {
                ChainPuzzle = portal.PortalChainPuzzle,
                UseStaticBioscanPoints = false,
                Type = eWardenObjectiveEventType.DimensionWarpTeam,
                DimensionIndex = portal.m_targetDimension,
                LocalIndex = portal.m_targetZone,
                Delay = portal.m_teleportDelay
            };
            PluginSetup.LogSource.LogDebug($"Targeting dimension: {portal.m_targetDimension} | Zone: {portal.m_targetZone}");
            pDimensionPortalState state = portal.m_stateReplicator.State;
            state.isSequenceIncomplete = false;
            state.status = eDimensionPortalStatus.Inserting;
            portal.m_stateReplicator.State = state;
            pItemData_Custom itemData = new pItemData_Custom();
            portal.SetPortalKeyInserted(ref itemData);
            PluginSetup.LogSource.LogDebug("Activating portal");
        }

        private static void OnLevelCleanup() 
        {
            Portals.Clear();
            Portals.TrimExcess();
        }

        public PortalActivatorEventHandler()
        {
            BuilderActions.OnLevelCleanup += OnLevelCleanup;
            PluginSetup.LogSource.LogDebug($"{nameof(PortalActivatorEventHandler)} has been created");
        }
    }

    public class ToggleCameraShakeEventHandler : ICustomEventHandler
    {
        public GameObject? CameraShake = null;

        public ToggleCameraShakeEventHandler()
        {
            BuilderActions.OnLevelCleanup += OnLevelCleanup;
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleCameraShakeEventHandler)} has been created");
        }

        public void OnLevelCleanup() 
        {

        }

        public void Trigger(ExtendedWardenData data)
        {
            PluginSetup.LogSource.LogDebug("Triggering CameraShakeEffect Event | Duration: " + data.ExtraData.CameraShakeInfo.Duration);
            CameraShakeInfo info = data.ExtraData.CameraShakeInfo;
            if (!CameraShake)
            {
                CameraShake = new GameObject("CameraShake_Player");
                CameraShake.transform.parent = PlayerManager.GetLocalPlayerAgent().transform;
                CameraShake.transform.localPosition = new Vector3(0, 0, 0);
                CameraShakeEffect shakeEffect = CameraShake.AddComponent<CameraShakeEffect>();
            }

            CameraShakeEffect Effect = CameraShake.GetComponent<CameraShakeEffect>();
            Effect.Radius = info.Radius;
            Effect.Duration = info.Duration;
            Effect.Amplitude = info.Amplitude;
            Effect.Frequency = info.Frequency;
            Effect.PlayOnEnable = info.PlayOnEnable;
            Effect.directional = info.Directional;
            Effect.Play();
        }
    }

    public class ToggleFakeEndScreen : ICustomEventHandler //Might be needing other patches (buggy)
    {
        public static bool FakeWinScreenActive;

        public ToggleFakeEndScreen()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleCameraShakeEventHandler)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            if (data.Enabled)
                CoroutineManager.StartCoroutine(PlaySequence(data.Duration).WrapToIl2Cpp());
            else
                CoroutineManager.StartCoroutine(ToggleLobbyFix().WrapToIl2Cpp());
        }

        public IEnumerator PlaySequence(float timeToWaitBeforeFlashBack)
        {
            FakeWinScreenActive = true;
            FocusStateManager.EnterMenu(eCM_MenuPage.CMP_EXPEDITION_SUCCESS, true);
            FocusStateManager.MapToggleAllowed = false;
            FocusStateManager.MenuToggleAllowed = false;
            yield return new WaitForSeconds(timeToWaitBeforeFlashBack);
            FocusStateManager.ExitMenu();
            FocusStateManager.ChangeState(eFocusState.FPS, true);
            FocusStateManager.MapToggleAllowed = true;
            FocusStateManager.MenuToggleAllowed = true;
            FakeWinScreenActive = false;
        }

        public IEnumerator ToggleLobbyFix()
        {
            FocusStateManager.EnterMenu(eCM_MenuPage.CMP_LOADOUT, true);
            yield return new WaitForSeconds(0.1f);
            FocusStateManager.ExitMenu();
        }
    }

    public class ToggleInstantLoss : ICustomEventHandler
    {
        public ToggleInstantLoss()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleInstantLoss)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            GameStateManager.ChangeState(eGameStateName.ExpeditionFail);
        }
    }
    public class ToggleNavMarker : ICustomEventHandler
    {
        private Dictionary<string, LG_WorldEventNavMarker> navMarkers = new ();

        public ToggleNavMarker()
        {
            BuilderActions.OnLevelCleanup += OnLevelCleanup;
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleNavMarker)} has been created");
        }

        public void OnLevelCleanup()
        {
            foreach (var item in navMarkers)
                item.Value.gameObject.Destroy();
            navMarkers.Clear();
        }

        public void Trigger(ExtendedWardenData data)
        {
            NavMarkerInfo info = data.ExtraData.NavMarkerInfo;
            if (navMarkers.ContainsKey(info.NavMarkerName))
            {
                LG_WorldEventNavMarker marker = navMarkers[info.NavMarkerName];
                Dimension.GetDimension(data.DimensionIndex, out Dimension dim);
                marker.m_placeNavMarkerOnGo.m_marker.TrackingDimension = dim;
                if (!marker) 
                {
                    PluginSetup.LogSource.LogError("ERROR: NAVE MARKER COMPONENET WAS NULL!");
                    return;
                }

                if (info.ChangeExistingMarkerPosition)
                    marker.transform.position = data.Position;

                if (info.ChangeStyle)
                {
                    marker.m_placeNavMarkerOnGo.UpdatePlayerColor(info.NavMarkerColor);
                    marker.m_placeNavMarkerOnGo.m_marker.SetStyle(info.NavMarkerStyle);
                }

                if (info.EnabledNavMarker)
                    marker.ShowMarker();
                else
                    marker.HideMarker();
            }
            else
            {
                GameObject navMarker = new GameObject(info.NavMarkerName);
                navMarker.transform.position = data.Position;
                LG_WorldEventNavMarker marker = navMarker.AddComponent<LG_WorldEventNavMarker>();
                marker.SetupWorldEventComponent();
                Dimension.GetDimension(data.DimensionIndex, out Dimension dim);
                marker.m_placeNavMarkerOnGo.m_marker.TrackingDimension = dim;
                navMarkers.Add(info.NavMarkerName, marker);
                if (info.ChangeStyle)
                {
                    marker.m_placeNavMarkerOnGo.UpdatePlayerColor(info.NavMarkerColor);
                    marker.m_placeNavMarkerOnGo.m_marker.SetStyle(info.NavMarkerStyle);
                }
                if (info.EnabledNavMarker)
                    marker.ShowMarker();
                else
                    marker.HideMarker();
            }
        }
    }

    public class ToggleFadout : ICustomEventHandler 
    {
        public GameObject PreScreenWinPrefab, PreScreenWin;
        public CM_PreSuccessScreen_FadeOut FadeoutSuccess;

        public ToggleFadout()
        {
            AssetAPI.OnAssetBundlesLoaded += (() =>
            {
                PreScreenWinPrefab = AssetAPI.GetLoadedAsset<GameObject>("Assets/MyPrefabs/CM_PreSuccessScreen_Fadeout.prefab");
                PreScreenWin = GameObject.Instantiate<GameObject>(PreScreenWinPrefab);
                PreScreenWin.layer = LayerManager.LAYER_UI;
                FadeoutSuccess = PreScreenWin.GetComponent<CM_PreSuccessScreen_FadeOut>();
                FadeoutSuccess.enabled = false;
            });
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleFadout)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            FadeoutSuccess.enabled = true;
            FadeoutSuccess.m_time = data.Duration;
            FadeoutSuccess.Awake();
        }
    }

    public class TogglePlayerMovement : ICustomEventHandler
    {
        public TogglePlayerMovement()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(TogglePlayerMovement)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            PlayerAgent Agent = PlayerManager.GetLocalPlayerAgent();
            Agent.Locomotion.gameObject.SetActive(data.Enabled);
            PlayerCharacterController controller = Agent.GetComponent<PlayerCharacterController>();
            controller.gameObject.SetActive(data.Enabled);
        }
    }
    public class ProperSubtitles : ICustomEventHandler
    {
        public ProperSubtitles()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(ProperSubtitles)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            string TextToShow = data.SoundSubtitle.ToString();
            float duration = data.Duration;
            GuiManager.PlayerLayer.m_subtitles.ShowMultiLineSubtitle(TextToShow, duration);
        }
    }
    public class ProperSubObjectives : ICustomEventHandler
    {
        public ProperSubObjectives()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(ProperSubObjectives)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            string CustomSubObjectiveHeader = data.CustomSubObjectiveHeader.ToString();
            string CustomSubObjective = data.CustomSubObjective.ToString();
            PUI_GameObjectives gameObjectives = GuiManager.PlayerLayer.m_wardenObjective;
            PUI_ProgressionObjective objective;
            int ID = (int)data.Duration;
            if (gameObjectives.m_progressionObjectiveMap.ContainsKey(ID) && !data.Enabled)
                gameObjectives.RemoveProgressionObjective(ID);
            if (!gameObjectives.m_progressionObjectiveMap.ContainsKey(ID) && data.Enabled)
            {
                objective = GameObject.Instantiate<PUI_ProgressionObjective>(gameObjectives.m_progressionObjectivePrefab, gameObjectives.m_progressionObjectivesParent);
                gameObjectives.m_progressionObjectives.Add(objective);
                gameObjectives.m_progressionObjectiveMap[ID] = objective;
                gameObjectives.m_progressionObjectivePriorityMap[objective] = 1;
                objective.m_header.text = gameObjectives.StyleMainObjText(WardenObjectiveManager.ReplaceFragmentsInString(data.Layer, WardenObjectiveManager.GetCurrentChainIndex(data.Layer), CustomSubObjectiveHeader), false);
                objective.m_text.text = gameObjectives.StyleSubObjText(WardenObjectiveManager.ReplaceFragmentsInString(data.Layer, WardenObjectiveManager.GetCurrentChainIndex(data.Layer), CustomSubObjective), PUI_GameObjectives.SubObjectiveStyleType.Normal);
                objective.ResizeAccordingToText();
                CoroutineManager.BlinkIn(objective.gameObject);
                CoroutineManager.BlinkIn(objective.Header, 0.1f);
                CoroutineManager.BlinkIn(objective.SubObjective, 0.5f);
            }
            if (gameObjectives.m_progressionObjectiveMap.ContainsKey(ID) && data.Enabled)
            {
                objective = gameObjectives.m_progressionObjectiveMap[ID];
                objective.m_header.text = gameObjectives.StyleMainObjText(WardenObjectiveManager.ReplaceFragmentsInString(data.Layer, WardenObjectiveManager.GetCurrentChainIndex(data.Layer), CustomSubObjectiveHeader), false);
                objective.m_text.text = gameObjectives.StyleSubObjText(WardenObjectiveManager.ReplaceFragmentsInString(data.Layer, WardenObjectiveManager.GetCurrentChainIndex(data.Layer), CustomSubObjective), PUI_GameObjectives.SubObjectiveStyleType.Normal);
                objective.ResizeAccordingToText();
                CoroutineManager.BlinkIn(objective.Header, 0.1f);
                CoroutineManager.BlinkIn(objective.SubObjective, 0.5f);
            }
        }
    }
    public class CleanupEnemiesInZoneEventHandler : ICustomEventHandler
    {
        public CleanupEnemiesInZoneEventHandler()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(CleanupEnemiesInZoneEventHandler)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            LG_Zone targetZone = ExtraManager.GetZone(data.DimensionIndex, data.Layer, data.LocalIndex);
            foreach (var node in targetZone.m_courseNodes)
            {
                if (node.m_enemiesInNode.Count == 0)
                    continue;
                KillEnemies(node.m_enemiesInNode, data.Enabled, data.Duration);
            }
        }

        private void KillEnemies(Il2CppSystem.Collections.Generic.List<EnemyAgent> enemiesToKill, bool despawn, float duration)
        {
            if (duration == 0)
                for (int i = 0; i < enemiesToKill.Count; i++)
                    if (despawn)
                        enemiesToKill[i].OnDeSpawn();
                    else
                        enemiesToKill[i].Damage.MeleeDamage(enemiesToKill[i].Damage.HealthMax, null, Vector3.zero, Vector3.forward);
            else
                CoroutineManager.StartCoroutine(KillEnemiesDelayed(enemiesToKill, despawn, duration).WrapToIl2Cpp());
        }

        private IEnumerator KillEnemiesDelayed(Il2CppSystem.Collections.Generic.List<EnemyAgent> enemiesToKill, bool despawn, float duration)
        {
            for (int i = 0; i < enemiesToKill.Count; i++)
            {
                if (despawn)
                    enemiesToKill[i].OnDeSpawn();
                else
                    enemiesToKill[i].Damage.MeleeDamage(enemiesToKill[i].Damage.HealthMax, null, Vector3.zero, Vector3.forward);
                yield return new WaitForSeconds(duration);
            }
        }
    }
    public class AddLogToTerminalEventHandler : ICustomEventHandler
    {
        public AddLogToTerminalEventHandler()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(AddLogToTerminalEventHandler)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            TerminalLogInfo info = data.ExtraData.TerminalLogInfo;
            LG_ComputerTerminal targetTerminal = ExtraManager.GetTerminalFromIndex(data.DimensionIndex, data.Layer, data.LocalIndex, data.GenTermIndex);
            if (data.Enabled)
                targetTerminal.AddLocalLog(info.LogData, true);
            else
                targetTerminal.RemoveLocalLog(info.LogData.FileName);
            PluginSetup.LogSource.LogDebug($"Adding log {info.LogData.FileName} to {targetTerminal.PublicName}");
        }
    }
    public class ToggleTerminalCommandEventHandler : ICustomEventHandler
    {
        public static Dictionary<GlobalZoneIndex, LG_WardenObjective_Reactor> Reactors = new ();

        public ToggleTerminalCommandEventHandler()
        {
            LevelAPI.OnLevelCleanup += OnLevelCleanup;
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleTerminalCommandEventHandler)} has been created");
        }

        private static void OnLevelCleanup()
        {
            Reactors.Clear();
            Reactors.TrimExcess();
        }
        private void RemoveCommand(ref pComputerTerminalState state, TERM_Command cmd) 
        {
            for (int i = 0; i < state.RemovedCommands.Length; i++)
            {
                if (state.RemovedCommands[i] == 0)
                {
                    state.RemovedCommands[i] = cmd; break;
                }
                if (state.RemovedCommands[i] == cmd)
                {
                    PluginSetup.LogSource.LogError($"Attempting to remove a command {cmd.ToString()} that is already removed!");
                    break;
                }
            }
        }
        private void AddCommand(ref pComputerTerminalState state, TERM_Command cmd)
        {
            for (int i = 0; i < state.RemovedCommands.Length; i++)
            {
                if (state.RemovedCommands[i] == cmd)
                {
                    state.RemovedCommands[i] = 0;
                    PluginSetup.LogSource.LogDebug($"Removing {cmd.ToString()} from removed commands");
                    break;
                }
            }
        }

        public void Trigger(ExtendedWardenData data)
        {
            GlobalZoneIndex index = new GlobalZoneIndex(data.DimensionIndex, data.Layer, data.LocalIndex);
            LG_ComputerTerminal targetTerminal = data.IsReactorTerminal ? Reactors[index].m_terminal : ExtraManager.GetTerminalFromIndex(data.DimensionIndex, data.Layer, data.LocalIndex, data.GenTermIndex);
            targetTerminal.TrySyncSetCommandRule(data.TerminalCommand, data.TerminalCommandRule);
            if (data.Enabled)
            {
                var state = targetTerminal.m_stateReplicator.State;
                AddCommand(ref state, data.TerminalCommand);
                targetTerminal.TrySyncSetCommandShow(data.TerminalCommand);
                targetTerminal.m_stateReplicator.State = state;
                //targetTerminal.m_stateReplicator.State.TryAddUsedCommand(data.TerminalCommand);
            }
            else 
            {
                targetTerminal.TrySyncSetCommandHidden(data.TerminalCommand);
                var state = targetTerminal.m_stateReplicator.State;
                RemoveCommand(ref state, data.TerminalCommand);
                targetTerminal.m_stateReplicator.State = state;
            }
        }
    }
    public class WarpSinglePlayerEventHandler : ICustomEventHandler
    {
        public WarpSinglePlayerEventHandler()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(WarpSinglePlayerEventHandler)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            WarpSinglePlayerInfo warpInfo = data.ExtraData.SinglePlayerWarpInfo;
            int playerIndexToWarp = data.ExtraData.SinglePlayerWarpInfo.RandomPlayer ? Builder.SessionSeedRandom.Range(0, PlayerManager.AlivePlayerAgentsInLevel) : warpInfo.PlayerIndex;
            PlayerAgent targetAgent = PlayerManager.PlayerAgentsInLevel[playerIndexToWarp];
            PluginSetup.LogSource.LogDebug($"Attempting to warp {targetAgent.Owner.NickName}");
            if (Dimension.GetDimension(data.DimensionIndex, out Dimension targetDim))
            {
                (Vector3 position, Vector3 lookDirection) warpPoint = new();
                if (warpInfo.RandomWarpPoint && targetDim.CourseGraph != null)
                {
                    for (int i = 0; i < targetDim.CourseGraph.m_nodes.Count; i++)
                        if (targetDim.CourseGraph.m_nodes[i].IsValid)
                        {
                            warpPoint.position = targetDim.CourseGraph.m_nodes[i].GetRandomPositionInside();
                            break;
                        }
                }
                else if (data.Position == Vector3.zeroVector)
                    warpPoint.position = targetDim.DimensionLevel.GetRandomSpawnPoint().position;
                else
                    warpPoint.position = data.Position;
                warpPoint.lookDirection = UnityEngine.Random.onUnitSphere;
                targetAgent.TryWarpTo(targetDim.DimensionIndex, warpPoint.position, warpPoint.lookDirection, warpInfo.IncludeBots);
            }
            else
                PluginSetup.LogSource.LogWarning("Could not get valid dimension to warp to :(");
        }
    }
    public class EditPlayerInventoryEventHandler : ICustomEventHandler
    {
        //private Dictionary<InventorySlot, List<GearIDRange>> RangesForSlot = new Dictionary<InventorySlot, List<GearIDRange>>();
        //private List<(InventorySlot slot, BackpackItem weapon)> playerInventory = new();
        private List<InventorySlot> gearSlots = new List<InventorySlot>()
        {
            InventorySlot.GearMelee,
            InventorySlot.GearStandard,
            InventorySlot.GearSpecial,
            InventorySlot.GearClass
        };

        public EditPlayerInventoryEventHandler()
        {
            //LevelAPI.OnLevelCleanup += OnLevelCleanup;
            //LevelAPI.OnEnterLevel += RefreshEquipment;
            PluginSetup.LogSource.LogDebug($"{nameof(EditPlayerInventoryEventHandler)} has been created");
        }

        private void RefreshEquipment() 
        {
            //playerInventory.Add((InventorySlot.GearMelee, PlayerBackpackManager.GetLocalItem(InventorySlot.GearMelee)));
            //playerInventory.Add((InventorySlot.GearStandard, PlayerBackpackManager.GetLocalItem(InventorySlot.GearStandard)));
            //playerInventory.Add((InventorySlot.GearSpecial, PlayerBackpackManager.GetLocalItem(InventorySlot.GearSpecial)));
            //playerInventory.Add((InventorySlot.GearClass, PlayerBackpackManager.GetLocalItem(InventorySlot.GearClass)));
            //RangesForSlot.Add(InventorySlot.GearMelee, GearManager.GetAllGearForSlot(InventorySlot.GearMelee).ToList());
            //RangesForSlot.Add(InventorySlot.GearStandard, GearManager.GetAllGearForSlot(InventorySlot.GearStandard).ToList());
            //RangesForSlot.Add(InventorySlot.GearSpecial, GearManager.GetAllGearForSlot(InventorySlot.GearSpecial).ToList());
            //RangesForSlot.Add(InventorySlot.GearClass, GearManager.GetAllGearForSlot(InventorySlot.GearClass).ToList());
        }
        private void OnLevelCleanup()
        {
            //playerInventory.Clear();
            //RangesForSlot.Clear();
        }
        private void RemoveSlot(InventorySlot slot) => PlayerBackpackManager.ClearLocalSlot(slot);
        private GearIDRange GetGearIDRange(InventorySlot slot, int index) => GearManager.GetAllGearForSlot(slot)[index];
        private bool AreConditionsMet(List<WeaponCondition> conditions) 
        {
            if (conditions == null)
                return true;
            List<bool> con = new List<bool>();
            if (conditions.Count == 0)
                return true;

            foreach (var condition in conditions)
                for (int i = 0; i < gearSlots.Count; i++)
                    con.Add(DoWeaponConditionsMatch(condition, gearSlots[i]));
            return !con.Contains(false);
        }
        private bool DoWeaponConditionsMatch(WeaponCondition condition, InventorySlot slot) => GetGearIDRange(condition.InventorySlot, condition.GearID) == PlayerBackpackManager.GetLocalItem(slot).GearIDRange;
        private void ChangeWeapon(InventorySlot slot, int id) 
        {
            RemoveSlot(slot);
            PlayerBackpackManager.LocalBackpack.SpawnAndEquipGearAsync(slot, GetGearIDRange(slot, id));
            GuiManager.PlayerLayer.Inventory.UpdateAllSlots(PlayerManager.GetLocalPlayerAgent().Owner);
        }

        public void Trigger(ExtendedWardenData data)
        {
            PlayerInventoryEditInfo editInfo = data.ExtraData.InventoryEditInfo;
            if (editInfo.IsSinglePlayer)
                EvaluateData(editInfo, editInfo.PlayerIndex);
            else
                EvaluateData(editInfo);
        }

        private void EvaluateData(PlayerInventoryEditInfo data) 
        {
            if (data.RemoveSlot)
                RemoveSlot(data.TargetSlot);

            if (data.ChangeWeapon && AreConditionsMet(data.Conditions))
                ChangeWeapon(data.TargetSlot, data.GearID);
            if (data.EquipSlot)
                PlayerBackpackManager.EquipLocalGear(PlayerBackpackManager.GetLocalItem(data.TargetSlot).GearIDRange);
        }
        private void EvaluateData(PlayerInventoryEditInfo data, int playerIndex) 
        {
            if (PlayerManager.GetLocalPlayerAgent().PlayerSlotIndex != playerIndex)
                return;

            if (data.RemoveSlot)
                RemoveSlot(data.TargetSlot);

            if (data.ChangeWeapon && AreConditionsMet(data.Conditions))
                ChangeWeapon(data.TargetSlot, data.GearID); 
            if (data.EquipSlot)
                PlayerBackpackManager.EquipLocalGearAsync(data.TargetSlot, PlayerBackpackManager.GetLocalItem(data.TargetSlot).GearIDRange, null);
        }
    }
    public class TurnOffLightsInDimensionEventHandler : ICustomEventHandler
    {
        public TurnOffLightsInDimensionEventHandler()
        {
            PluginSetup.LogSource.LogDebug($"{nameof(TurnOffLightsInDimensionEventHandler)} has been created");
        }

        public void Trigger(ExtendedWardenData data)
        {
            if (Dimension.GetDimension(data.DimensionIndex, out Dimension dim)) 
            {
                foreach (LG_Layer layer in dim.Layers)
                    foreach (LG_Zone zone in layer.m_zones)
                        zone.SetLightsInZone(data.Enabled);
            }
        }
    }
    public class ToggleBlindPlayerEventHandler : ICustomEventHandler
    {
        public ToggleBlindPlayerEventHandler()
        {
            blindObject = new GameObject("GetBlinded");
            blindScript = blindObject.AddComponent<BlindScript>();
            blindObject.SetActive(false);
            PluginSetup.LogSource.LogDebug($"{nameof(ToggleBlindPlayerEventHandler)} has been created");
        }

        private GameObject blindObject;
        private BlindScript blindScript;

        public void Trigger(ExtendedWardenData data)
        {
            blindObject.SetActive(true);
            blindScript.Trigger(data.Enabled, data.Duration);
        }
    }
}
