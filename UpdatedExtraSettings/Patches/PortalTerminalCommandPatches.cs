using GameData;
using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts.TerminalPortal;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_DimensionPortal), "Setup")]
    internal class PortalTerminalCommandPatches
    {
        public static void Postfix(LG_DimensionPortal __instance)
        {
            PortalActivatorEventHandler.Portals.Add(new GlobalZoneIndex(__instance.SpawnNode.m_zone.DimensionIndex, __instance.SpawnNode.LayerType, __instance.SpawnNode.m_zone.LocalIndex), __instance);
            OnPortalSetup?.Invoke(__instance);
        }

        public static void PortalSetup(LG_DimensionPortal portal)
        {
            eLocalZoneIndex portalZoneIndex = portal.SpawnNode.m_zone.LocalIndex;
            LG_LayerType portalLayer = portal.OriginLayer;
            eDimensionIndex portalDimension = portal.SpawnNode.m_dimension.DimensionIndex;
            if (!TerminalPortalConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;
            List<PortalTerminalCommandSecondaryConfig> PortalList = TerminalPortalConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
            int count = PortalList.Count;
            for (int i = 0; i < count; i++)
            {
                if (ExtraManager.DoesObjectiveMatch(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(portalDimension, portalLayer, portalZoneIndex), new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(PortalList[i].PortalPlacement.DimensionIndex, PortalList[i].PortalPlacement.Layer, PortalList[i].PortalPlacement.ZoneIndex)))
                {
                    if (PortalList[i].AddCommandToTerminal)
                    {
                        ExtraManager.SyncGenerateRandomNumber(0, ExtraManager.GetMaxTerminalsInZone(PortalList[i].TerminalPlacement));
                        int terminalIndex = PortalList[i].TerminalPlacement.Random ? ExtraManager.SyncedNumber : PortalList[i].TerminalPlacement.GenTermIndex;
                        LG_ComputerTerminal Terminal = ExtraManager.GetTerminalFromIndex(PortalList[i].TerminalPlacement, terminalIndex);
                        Terminal.gameObject.AddComponent<TerminalPortalScript>().Setup(Terminal, portal, PortalList[i]);
                    }

                    portal.m_targetDimension = PortalList[i].TargetedDimension;
                    portal.m_targetZone = PortalList[i].TargetedLocalZone;
                    portal.m_portalEventData = new WardenObjectiveEventData()
                    {
                        ChainPuzzle = portal.PortalChainPuzzle,
                        UseStaticBioscanPoints = false,
                        Type = eWardenObjectiveEventType.DimensionWarpTeam,
                        DimensionIndex = portal.m_targetDimension,
                        LocalIndex = portal.m_targetZone,
                        Delay = portal.m_teleportDelay
                    };
                }
            }
        }
        public static Action<LG_DimensionPortal>? OnPortalSetup;
    }
}
