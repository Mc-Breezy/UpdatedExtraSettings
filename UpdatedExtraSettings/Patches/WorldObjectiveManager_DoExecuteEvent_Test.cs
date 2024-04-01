using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameData;
using HarmonyLib;
using Localization;
using Player;
using System.Collections;
using UnityEngine;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{

    [HarmonyPatch(typeof(WorldEventManager))]
    [HarmonyPatch("ExecuteEvent")]
    public static class WorldEventManager_ExecuteEvent_Test
    {
        public static bool Prefix(WardenObjectiveEventData eData, ref float currentDuration) 
        {
            if (WardenEventExtensions.TryGetData(eData, out ExtendedWardenData extData)) 
            {
                eCustomWardenEventType type = (eCustomWardenEventType)eData.Type;
                CoroutineManager.StartCoroutine(ExecuteEvent(type, extData, currentDuration).WrapToIl2Cpp());
                //return false;
            }
            PluginSetup.LogSource.LogDebug("ExecuteEvent: Event Type: " + eData.Type);
            return true;
        }

        public static IEnumerator ExecuteEvent(eCustomWardenEventType type, ExtendedWardenData data, float currentDuration) 
        {
            float seconds = MathF.Max(data.Delay - currentDuration, 0);
            if (seconds > 0)
                yield return new WaitForSeconds(seconds);
            if (WorldEventManager.GetCondition(data.Condition.ConditionIndex) == data.Condition.IsTrue)
            {
                if (WardenEventExtensions.EventTypes.TryGetValue(type, out ICustomEventHandler handler))
                    handler.Trigger(data);

                /*
                WardenObjectiveManager.DisplayWardenIntel(data.Layer, data.WardenIntel);
                if (data.DialogueID > 0)
                    PlayerDialogManager.WantToStartDialog(data.DialogueID);
                if (data.SoundID > 0)
                {
                    int num = (int)WardenObjectiveManager.Current.m_sound.Post(data.SoundID);
                    GuiManager.PlayerLayer.ShowMultiLineSubtitle(data.SoundSubtitle.ToString());
                }
                */
            }
        }

        //[HarmonyTranspiler]
        //[HarmonyPatch(typeof(WorldEventManager), "DoExcecuteEvent", MethodType.Enumerator)]
        //static IEnumerator 
    }

    [HarmonyPatch(typeof(WorldEventManager))]
    [HarmonyPatch("ExecuteEvent_Internal")]
    public static class WorldEventManager_ExecuteEvent_Internal
    {
        public static void Prefix(WardenObjectiveEventData eData)
        {
            PluginSetup.LogSource.LogDebug("ExecuteEvent_Internal: EventType: " + eData.Type);
        }
    }
}
