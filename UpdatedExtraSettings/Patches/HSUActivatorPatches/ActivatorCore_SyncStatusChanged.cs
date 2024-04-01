using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.GameScripts.WardenObjectives;
using UpdatedExtraSettings.Managers;

namespace UpdatedExtraSettings.Patches.HSUActivatorPatches
{
    [HarmonyPatch(typeof(LG_HSUActivator_Core), "SyncStatusChanged")]
    internal class ActivatorCore_SyncStatusChanged
    {
        public static bool Prefix(LG_HSUActivator_Core __instance, ref pHSUActivatorState newState, bool isRecall)
        {
            return true;
            if (__instance.m_isWardenObjective)
                return true;
            if (__instance.m_triggerExtractSequenceRoutine != null)
                __instance.StopCoroutine(__instance.m_triggerExtractSequenceRoutine);
            bool goingInVisible = __instance.m_goingInVisibleForPostCulling;
            bool comingOutVisible = __instance.m_comingOutVisibleForPostCulling;
            switch (newState.status)
            {
                case eHSUActivatorStatus.WaitingForInsert:
                    __instance.m_insertHSUInteraction.SetActive(true);
                    __instance.ResetItem(__instance.m_itemGoingInAlign, __instance.m_linkedItemGoingIn, false, false, true, ref goingInVisible);
                    __instance.ResetItem(__instance.m_itemComingOutAlign, __instance.m_linkedItemComingOut, false, false, true, ref comingOutVisible);
                    __instance.m_sequencerWaitingForItem.StartSequence();
                    __instance.m_sequencerInsertItem.StopSequence();
                    __instance.m_sequencerExtractItem.StopSequence();
                    __instance.m_sequencerExtractionDone.StopSequence();
                    break;
                case eHSUActivatorStatus.Inserting:
                    //HSUActivatorScript scriptInsert = __instance.GetComponent<HSUActivatorScript>();
                    __instance.m_insertHSUInteraction.SetActive(false);
                    __instance.ResetItem(__instance.m_itemGoingInAlign, __instance.m_linkedItemGoingIn, true, false, true, ref goingInVisible);
                    __instance.ResetItem(__instance.m_itemComingOutAlign, __instance.m_linkedItemComingOut, false, false, true, ref comingOutVisible);
                    __instance.m_sequencerWaitingForItem.StopSequence();
                    __instance.m_sequencerInsertItem.StartSequence();
                    __instance.m_sequencerExtractItem.StopSequence();
                    __instance.m_sequencerExtractionDone.StopSequence();
                    //scriptInsert.OnInsertComplete();
                    break;
                case eHSUActivatorStatus.Extracting:
                    __instance.m_insertHSUInteraction.SetActive(false);
                    __instance.ResetItem(__instance.m_itemGoingInAlign, __instance.m_linkedItemGoingIn, !__instance.m_showItemComingOut, false, true, ref goingInVisible);
                    __instance.ResetItem(__instance.m_itemComingOutAlign, __instance.m_linkedItemComingOut, __instance.m_showItemComingOut, false, true, ref comingOutVisible);
                    __instance.m_sequencerWaitingForItem.StopSequence();
                    __instance.m_sequencerInsertItem.StopSequence();
                    __instance.m_sequencerExtractItem.StartSequence();
                    __instance.m_sequencerExtractionDone.StopSequence();
                    break;
                case eHSUActivatorStatus.ExtractionDone:
                    HSUActivatorScript scriptExtract = __instance.gameObject.GetComponent<HSUActivatorScript>();
                    bool CanTakeOutLast = scriptExtract.EventScript.completedObjectives == scriptExtract.EventScript.configData.WaveInfo[scriptExtract.Index].AmountNeeded - 1;
                    __instance.m_insertHSUInteraction.SetActive(false);
                    __instance.ResetItem(__instance.m_itemGoingInAlign, __instance.m_linkedItemGoingIn, !__instance.m_showItemComingOut, false, true, ref goingInVisible);
                    __instance.ResetItem(__instance.m_itemComingOutAlign, __instance.m_linkedItemComingOut, scriptExtract.HSUInfo.CanUseAgainForWave? CanTakeOutLast : __instance.m_showItemComingOut, scriptExtract.HSUInfo.CanUseAgainForWave? CanTakeOutLast : scriptExtract.HSUInfo.CanTakeOutItem, false, ref comingOutVisible);
                    __instance.m_sequencerWaitingForItem.StopSequence();
                    __instance.m_sequencerInsertItem.StopSequence();
                    __instance.m_sequencerExtractItem.StopSequence();
                    __instance.m_sequencerExtractionDone.StartSequence();
                    scriptExtract.OnInsertComplete();
                    if (newState.isSequenceIncomplete)
                    {
                        //__instance.HSUInsertSequenceDone(); keep disabled?
                    }
                    break;
                default:
                    break;
            }
            return false;
        }
    }
}
