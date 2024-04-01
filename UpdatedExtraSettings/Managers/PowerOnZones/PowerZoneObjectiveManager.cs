using UpdatedExtraSettings.PluginInfo;
using System.Collections;
using UpdatedExtraSettings.ConfigFiles;
using UnityEngine;
using LevelGeneration;
using AK;
using static UpdatedExtraSettings.ConfigFiles.Extras;
using BepInEx.Unity.IL2CPP.Utils;
using GTFO.API;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.Managers.PowerOnZones
{
    public class PowerZoneObjectiveManager : ICheckpointEvent
    {
        public static PowerZoneObjectiveManager? Current;

        public int AmountCompleted, AmountCompletedAtCheckpoint;
        public PowerAllZonesConfig? configData;
        public Dictionary<GlobalZoneIndex, PowerZoneManager> ZoneManagers = new ();
        private ElevatorPowerInfo? onElevatorDropInfo;
        private string formattedHeader, formattedSubObjective;
        private string ColoredAmountCompleted => $"<color=orange>{AmountCompleted}</color>";
        private string ColoredAmountNeeded => $"<color=orange>{configData?.AmountNeeded}</color>";
        public bool isReadyToUpdate;

        public void OnCheckpointReload()
        {
            AmountCompleted = AmountCompletedAtCheckpoint;
            foreach (KeyValuePair<GlobalZoneIndex, PowerZoneManager> managers in ZoneManagers)
                managers.Value.OnCheckpointReload();
        }

        public void OnCheckpointStored()
        {
            AmountCompletedAtCheckpoint = AmountCompleted;
            foreach (KeyValuePair<GlobalZoneIndex, PowerZoneManager> managers in ZoneManagers)
                managers.Value.OnCheckpointStored();
        }
        /*
        public void OnCheckpointSaved()
        {
            AmountCompletedAtCheckpoint = AmountCompleted;
            foreach (KeyValuePair<GlobalZoneIndex, PowerZoneManager> managers in ZoneManagers)
                managers.Value.OnCheckpointStored();
        }
        */
        public void SetData(PowerAllZonesConfig config)
        {
            onElevatorDropInfo = config.OnDrop;
            config.AmountNeeded = config.ZoneInfo.Count;
            configData = config;
            AmountCompleted = 0;
            AmountCompletedAtCheckpoint = 0;
            LevelAPI.OnEnterLevel += StartOnElevatorDrop;
            isReadyToUpdate = false;
            formattedHeader = string.Format(configData.ObjectiveHeader.ToUpper(), ColoredAmountCompleted, ColoredAmountNeeded);
            formattedSubObjective = string.Format(configData.SubObjectiveText.ToUpper(), ColoredAmountCompleted, ColoredAmountNeeded);
            PluginSetup.LogSource.LogDebug("PowerZoneObjectiveManager: Data has been set");
        }

        public void OnLevelCleanup()
        {
            DeregisterZones();
            onElevatorDropInfo = null;
            configData = null;
            isReadyToUpdate = false;
            LevelAPI.OnEnterLevel -= StartOnElevatorDrop;
        }

        public void RegisterZone(PowerZoneManager zoneManager)
        {
            ZoneManagers.Add(zoneManager.zoneIndex, zoneManager);
            PluginSetup.LogSource.LogDebug("Adding zone manager");
        }

        public void DeregisterZones()
        {
            ZoneManagers.Clear();
            PluginSetup.LogSource.LogDebug("Deregistering all zone managers");
        }

        public void OnWardenEventTrigger(ExtendedWardenData data)
        {
            PowerZoneManager manager = ZoneManagers[new GlobalZoneIndex(data.DimensionIndex, data.Layer, data.LocalIndex)];
            if (data.ExtraData.PowerZoneInfo.CountAsObjective)
                OnZonePowered(manager);
            manager.StartToggleMode(data.Enabled, true, true);
        }

        public void OnZonePowered(PowerZoneManager manager)
        {
            if (EnemyActions.IsLayerCompleted(configData.LayerToComplete))
                return;

            AmountCompleted++;
            GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", $"<color=orange>ZONE_{manager.TargetZone.NavInfo.Number}</color> HAS BEEN POWERED!");
            ExtraManager.SetSubAndMainObjective(formattedHeader, GuiManager.PlayerLayer.m_wardenObjective.StyleSubObjText(formattedSubObjective, PUI_GameObjectives.SubObjectiveStyleType.Help), configData.LayerToComplete);
            if (AmountCompleted == configData.AmountNeeded)
            {
                pWardenObjectiveInteraction interaction = new()
                {
                    type = eWardenObjectiveInteractionType.SolveWardenObjectiveItem,
                    inLayer = configData.LayerToComplete,
                    
                };
                WardenObjectiveManager.Current.AttemptInteract(interaction);
            }
        }

        public void StartOnElevatorDrop() => MonoBehaviourExtensions.StartCoroutine(WardenObjectiveManager.Current, OnElevatorDrop());
        public void StartDisplayWardenObjective() => MonoBehaviourExtensions.StartCoroutine(WardenObjectiveManager.Current, DisplayWardenObjective());

        public IEnumerator OnElevatorDrop()
        {
            if (configData.DisplayObjectiveSlowly)
                StartDisplayWardenObjective();
            else 
            {
                isReadyToUpdate = true;
                ExtraManager.SetSubAndMainObjective(formattedHeader, GuiManager.PlayerLayer.m_wardenObjective.StyleSubObjText(formattedSubObjective, PUI_GameObjectives.SubObjectiveStyleType.Help), configData.LayerToComplete);
            }

            PluginSetup.LogSource.LogWarning("OnElevatorDrop: Start of the shutdown");
            yield return new WaitForSeconds(onElevatorDropInfo.TimeTillShutdown);

            ElevatorShaftLanding.Current.m_sound.Post(EVENTS.LIGHTS_OFF_GLOBAL);
            foreach (KeyValuePair<GlobalZoneIndex, PowerZoneManager> manager in ZoneManagers)
                manager.Value.StartToggleMode(false, false, false);
            yield return new WaitForSeconds(2f);
            ElevatorShaftLanding.Current.m_sound.Post(EVENTS.DISTANT_EXPLOSION_SEQUENCE);

            yield return new WaitForSeconds(1f);

            if (onElevatorDropInfo.ExcludedTerminals.Count > 0)
                foreach (Placements terminalPlacement in onElevatorDropInfo.ExcludedTerminals)
                {
                    LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(terminalPlacement, terminalPlacement.GenTermIndex);
                    PowerZoneManager.ToggleTerminal(terminal, true);
                }

            yield return null;
        }

        public IEnumerator DisplayWardenObjective()
        {
            float timeToDisplayMainObjective = configData.TimeToDisplay / configData.ObjectiveHeader.Length;
            float timeToDisplaySubObjective = configData.TimeToDisplay / configData.SubObjectiveText.Length;

            string newString = "";
            string Header = configData.ObjectiveHeader;
            /*
            int amountCompletedIndex = Header.IndexOf("{0}");
            int amountNeededIndex = Header.IndexOf("{1}");
            for (int i = 0; i < Header.Length; i++)
            {
                if (i == amountCompletedIndex)
                {
                    newString = newString.Insert(i, ColoredAmountCompleted);
                    i += 2;
                }
                else if (i == amountNeededIndex)
                {
                    newString = newString.Insert(i, ColoredAmountNeeded);
                    i += 2;
                }
                else
                    newString += Header[i];
                ExtraManager.SetMainObjective(newString, configData.LayerToComplete);
                ElevatorShaftLanding.Current.m_sound.Post(EVENTS.TERMINAL_INPUT_3RD_PERSON);
                yield return new WaitForSeconds(timeToDisplayMainObjective);
            }
            */
            foreach (char character in configData.ObjectiveHeader)
            {
                newString += character;
                ExtraManager.SetMainObjective(newString, configData.LayerToComplete);
                ElevatorShaftLanding.Current.m_sound.Post(EVENTS.TERMINAL_INPUT_1ST_PERSON);
                yield return new WaitForSeconds(timeToDisplayMainObjective);
            }
            

            newString = "";
            Header = configData.SubObjectiveText;
            /*
            amountCompletedIndex = Header.IndexOf("{0}");
            //amountNeededIndex = Header.Replace("{0}", ColoredAmountCompleted).IndexOf("{1}");
            amountNeededIndex = Header.IndexOf("{1}");
            for (int i = 0; i < Header.Length; i++)
            {
                if (i == amountCompletedIndex)
                {
                    newString = newString.Insert(i, ColoredAmountCompleted);
                    //amountNeededIndex += ColoredAmountCompleted.Length;
                    //i += 2;
                    i += ColoredAmountCompleted.Length - 1;
                }
                else if (i == amountNeededIndex)
                {
                    newString = newString.Insert(i, ColoredAmountNeeded);
                    //i += 2;
                    i += ColoredAmountNeeded.Length - 1;
                }
                else
                    newString += Header[i];

                ExtraManager.SetSubObjective(newString, configData.LayerToComplete);
                ElevatorShaftLanding.Current.m_sound.Post(EVENTS.TERMINAL_INPUT_3RD_PERSON);
                yield return new WaitForSeconds(timeToDisplaySubObjective);
            }
            */
            foreach (char character in formattedSubObjective)
            {
                newString += character;
                ExtraManager.SetSubObjective(newString, configData.LayerToComplete);
                ElevatorShaftLanding.Current.m_sound.Post(EVENTS.TERMINAL_INPUT_1ST_PERSON);
                yield return new WaitForSeconds(timeToDisplaySubObjective);
            }
            
            isReadyToUpdate = true;
            yield return null;
        }

        public PowerZoneObjectiveManager() 
        {
            Current = this;
            ResetManager.CheckpointEvents.Add(this);
        }
    }
}
