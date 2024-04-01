using LevelGeneration;
using UnityEngine;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.PowerOnZones;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.GameScripts.PowerAllZones
{
    public class PowerZoneGeneratorScript : MonoBehaviour
    {
        private PowerZoneManager? zoneManager;
        private PowerAllZonesGeneratorConfig? configData;
        private LG_PowerGenerator_Core? _core;
        private bool needsPowered;

        public void Setup(LG_PowerGenerator_Core core, PowerAllZonesGeneratorConfig config, PowerZoneManager manager)
        {
            _core = core;
            configData = config;
            needsPowered = false;

            core.SetCanTakePowerCell(true);
        }

        public void OnCheckpointReload()
        {
            _core.SetCanTakePowerCell(needsPowered);
        }

        public void OnCheckpointStored()
        {
            needsPowered = _core.m_stateReplicator.m_currentState.status == ePowerGeneratorStatus.UnPowered;
        }

        public void OnPowered()
        {
            if(configData.isObjective)
                zoneManager.OnEventSolve();
            if (configData.PowerTerminal && configData.TerminalsToPower.Count > 0)
            {
                string wardenMessage = "";
                if (configData.TerminalsToPower.Count == 1)
                {
                    LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(configData.TerminalsToPower[0], configData.TerminalsToPower[0].GenTermIndex);
                    PowerZoneManager.ToggleTerminal(terminal, true);
                    wardenMessage += "<color=orange>" + terminal.PublicName + "</color>";
                }
                else
                {
                    foreach (Placements terminalLocation in configData.TerminalsToPower)
                    {
                        LG_ComputerTerminal terminal = ExtraManager.GetTerminalFromIndex(terminalLocation, terminalLocation.GenTermIndex);
                        PowerZoneManager.ToggleTerminal(terminal, true);
                        wardenMessage += "<color=orange>" + terminal.PublicName + "</color>, ";
                    }
                }

                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", string.Format(configData.MessageOnPower, wardenMessage));
            }
        }
    }
}
