using AK;
using CellMenu;
using HarmonyLib;
using LevelGeneration;
using Localization;
using Player;
using SNetwork;
using TMPro;
using UnityEngine;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(CM_PageExpeditionSuccess), nameof(CM_PageExpeditionSuccess.OnEnable))]
    public static class PageExpeditionSuccess_OnEnable
    {
        public static bool Prefix(CM_PageExpeditionSuccess __instance)
        {
            if (!ToggleFakeEndScreen.FakeWinScreenActive)
                return true;

            for (int index = 0; index < __instance.m_playerReports.Length; index++)
                __instance.m_playerReports[index].SetVisible(false);
            //CellSound.StopAll();
            //CellSound.AllSoundsStoppedThisSession = true;
            CM_PageBase.PostSound(EVENTS.MUSIC_EXPEDITION_SUCCESSFUL);
            __instance.m_btnLeaveExpedition.gameObject.SetActive(false);
            __instance.m_lobbyButtonVisible = false;
            __instance.m_showLobbybuttonTimer = Clock.Time + __instance.m_time_btnGotoLobby;
            if (__instance.m_expeditionName != null && RundownManager.ActiveExpedition != null && RundownManager.ActiveExpedition.Descriptive != null)
            {
                string str1 = "???";
                string str2 = RundownManager.ActiveExpedition.GetShortName(RundownManager.GetActiveExpeditionData().expeditionIndex) + ":\"" + RundownManager.ActiveExpedition.Descriptive.PublicName + "\"" + "<color=#ccc><size=70%> - " + str1 + "</size></color>";
                __instance.m_expeditionName.text = str2;
            }
            int checkpointUsage = CheckpointManager.CheckpointUsage;
            __instance.m_checkpointUsage.gameObject.SetActive(false);
            /*
            if (__instance.m_checkpointUsage != null && checkpointUsage > 0) 
            {
                CoroutineManager.BlinkIn(__instance.m_checkpointUsage.gameObject, __instance.m_time_checkpointUsage);
                __instance.m_time_btnGotoLobby += 0.3f;
            }
            */
            if (SNet.Slots.PlayerSlots != null)
            {
                for (int index = 0; index < SNet.Slots.PlayerSlots.Length; index++)
                {
                    SNet_Slot playerSlot = SNet.Slots.PlayerSlots[index];
                    PluginSetup.LogSource.LogDebug($"Slot {index} {playerSlot} player: {playerSlot.player}");
                    if (playerSlot != null && playerSlot.player != null && playerSlot.player.IsInSlot)
                    {
                        Color col1 = new Color(0.3f, 0.3f, 0.3f, 0.4f);
                        Color col2 = new Color(1f, 1f, 1f, 0.65f);
                        __instance.m_playerReports[index].SetColor(col2);
                        __instance.m_playerReports[index].m_name.text = $"<color=red>{playerSlot.player.NickName}</color>";
                        PlayerBackpack backpack = PlayerBackpackManager.GetBackpack(playerSlot.player);
                        string str1 = "<size=150%><nobr>" + Text.Get(888U) + "</nobr></size>\n<color=white>";
                        if (backpack != null)
                        {
                            string name = "";
                            if (__instance.TryGetArchetypeName(backpack, InventorySlot.GearStandard, out name))
                                str1 = str1 + name + "\n";
                            if (__instance.TryGetArchetypeName(backpack, InventorySlot.GearSpecial, out name))
                                str1 = str1 + name + "\n";
                            if (__instance.TryGetArchetypeName(backpack, InventorySlot.GearClass, out name))
                                str1 = str1 + name + "\n";
                            if (__instance.TryGetArchetypeName(backpack, InventorySlot.GearMelee, out name))
                                str1 = str1 + name + "\n";
                        }
                        string str2 = str1 + "</color></size>";
                        PlayerAgent playerAgent = playerSlot.player.PlayerAgent.TryCast<PlayerAgent>();
                        string str3 = __instance.RandMedicalStatus();
                        if (playerAgent != null)
                        {
                            float healthRel = playerAgent.Damage.GetHealthRel();
                            if ((double)healthRel > 0.699999988079071)
                                str3 = Text.Get(889U);
                            else if ((double)healthRel > 0.5)
                                str3 = Text.Get(890U);
                            else if ((double)healthRel > 0.300000011920929)
                                str3 = Text.Get(891U);
                            else if ((double)healthRel > 0.0)
                            {
                                str3 = "<color=red>" + Text.Get(892U) + "</color>";
                            }
                            else
                            {
                                str3 = "<color=red>" + Text.Get(893U) + "</color>";
                                __instance.m_playerReports[index].SetColor(col1);
                            }
                        }
                        string str4 = __instance.RandAmount();
                        if (playerAgent != null)
                        {
                            float infection = playerAgent.Damage.Infection;
                            str4 = (double)infection <= 0.850000023841858 ? ((double)infection <= 0.5 ? ((double)infection <= 0.0 ? Text.Get(897U) : Text.Get(896U)) : Text.Get(895U)) : Text.Get(894U);
                        }
                        string str5 = "<size=150%><nobr>" + Text.Get(898U) + "</nobr></size>\n" + Text.Format(899U, "<color=white>" + str3 + "</color>\n") + Text.Format(900U, "<color=white>" + str4 + "</color>\n") + Text.Format(901U, "<color=white>" + __instance.RandMentalStatus() + "</color>\n") + Text.Format(915U, "<color=white>" + __instance.RandAmount() + "</color>\n");
                        __instance.m_playerReports[index].m_gear.text = str2;
                        __instance.m_playerReports[index].m_eval.text = str5;
                        CoroutineManager.BlinkIn(__instance.m_playerReports[index].gameObject, __instance.m_time_playerReports + index * 0.2f);
                    }
                }
            }
            CoroutineManager.BlinkIn(__instance.m_header, __instance.m_time_header);
            if (__instance.m_expeditionName != null)
                CoroutineManager.BlinkIn(__instance.m_expeditionName, __instance.m_time_expeditionName);
            bool placeIcon1 = true;
            bool placeIcon2 = RundownManager.HasSecondaryLayer(RundownManager.ActiveExpedition);
            bool placeIcon3 = RundownManager.HasThirdLayer(RundownManager.ActiveExpedition);
            bool cleared1 = WardenObjectiveManager.CurrentState.main_status == eWardenObjectiveStatus.WardenObjectiveItemSolved;
            bool cleared2 = false;
            bool cleared3 = false;
            int index1 = 0;
            float width = 400f;
            CoroutineManager.BlinkOut(__instance.m_sectorsWhiteBox, __instance.m_time_sectorBox);
            CoroutineManager.BlinkIn(__instance.m_sectorHeader, __instance.m_time_sectorHeader);
            if (placeIcon2)
                cleared2 = WardenObjectiveManager.CurrentState.second_status == eWardenObjectiveStatus.WardenObjectiveItemSolved;
            if (placeIcon3)
                cleared3 = WardenObjectiveManager.CurrentState.third_status == eWardenObjectiveStatus.WardenObjectiveItemSolved;
            PluginSetup.LogSource.LogDebug("CM_PageExpeditionSuccess.OnEnable, hasMain: " + placeIcon1.ToString() + " hasSecond: " + placeIcon2.ToString() + " hasThird: " + placeIcon3.ToString() + " clearMain: " + cleared1.ToString() + " clearSecond: " + cleared2.ToString() + " clearThird: " + cleared3.ToString());
            __instance.PlaceSectorIcon(__instance.m_sectorIconMain, LG_LayerType.MainLayer, placeIcon1, cleared1, width, ref index1);
            __instance.PlaceSectorIcon(__instance.m_sectorIconSecond, LG_LayerType.SecondaryLayer, placeIcon2, cleared2, width, ref index1);
            __instance.PlaceSectorIcon(__instance.m_sectorIconThird, LG_LayerType.ThirdLayer, placeIcon3, cleared3, width, ref index1);
            __instance.m_sectorIconAllCompleted.SetupAsFinishedAll(__instance.transform);
            __instance.m_sectorIconAllCompleted.SetPosition(new Vector2(index1 * width, 0.0f));
            if (cleared1 & cleared2 & cleared3 && checkpointUsage == 0)
                __instance.m_sectorIconAllCompleted.BlinkIn(__instance.m_time_allSectorsCleared);
            else
                __instance.m_sectorIconAllCompleted.SetVisible(false);
            return false;
        }
    }
}
