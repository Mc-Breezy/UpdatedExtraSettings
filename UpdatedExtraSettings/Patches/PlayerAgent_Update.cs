using HarmonyLib;
using Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.PowerOnZones;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(PlayerAgent), "Update")]
    internal class PlayerAgent_Update
    {
        private static float _cooldown = 2.5f;

        public static void Postfix(PlayerAgent __instance)
        {
            if (!__instance.IsLocallyOwned)
                return;

            if (_cooldown >= 0)
                _cooldown -= 1f * Time.deltaTime;
            if (Input.GetKeyInt(KeyCode.Alpha9) && _cooldown <= 0f)
            {
                PluginSetup.LogSource.LogDebug($"\nCURRENT PLAYER POSITION: \nPOSITION: {__instance.transform.position}\nROTATION: {__instance.transform.rotation}\nEULER ANGLES: {__instance.transform.eulerAngles}\nLOOK DIRECTION: {__instance.TargetLookDir}");
                _cooldown = 2.5f;
            }

            if (PowerZoneObjectiveManager.Current.configData == null || GameStateManager.CurrentStateName != eGameStateName.InLevel)
                return;

            if (PowerZoneObjectiveManager.Current.configData.LayerToComplete == __instance.CourseNode.LayerType && PowerZoneObjectiveManager.Current.isReadyToUpdate)
            {
                string formattedHeader = string.Format(PowerZoneObjectiveManager.Current.configData.ObjectiveHeader.ToUpper(), PowerZoneObjectiveManager.Current.AmountCompleted, PowerZoneObjectiveManager.Current.configData.AmountNeeded);
                string formattedSubObjective = string.Format(PowerZoneObjectiveManager.Current.configData.SubObjectiveText.ToUpper(), $"<color=orange>{PowerZoneObjectiveManager.Current.AmountCompleted}</color>", $"<color=orange>{PowerZoneObjectiveManager.Current.configData.AmountNeeded}</color>");
                ExtraManager.SetSubAndMainObjective(formattedHeader, GuiManager.PlayerLayer.m_wardenObjective.StyleSubObjText(formattedSubObjective, PUI_GameObjectives.SubObjectiveStyleType.Help), PowerZoneObjectiveManager.Current.configData.LayerToComplete);
            }
        }
    }
}
