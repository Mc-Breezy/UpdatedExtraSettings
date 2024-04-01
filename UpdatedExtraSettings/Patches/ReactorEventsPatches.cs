using GameData;
using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_WardenObjective_Reactor), "OnBuildDone")]
    internal class ReactorEventsPatches
    {
        public static void Postfix(LG_WardenObjective_Reactor __instance)
        {
            GlobalZoneIndex reactorIndex = new GlobalZoneIndex(__instance.SpawnNode.m_dimension.DimensionIndex, __instance.OriginLayer, __instance.SpawnNode.m_zone.LocalIndex);
            ToggleTerminalCommandEventHandler.Reactors.Add(reactorIndex, __instance);
            OnReactorBuildDone?.Invoke(__instance);
        }

        public static void ReactorEventSetup(LG_WardenObjective_Reactor reactor)
        {
            if (!ReactorWaveEventsConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;
            List<ReactorPlacementConfig> ReactorPlacements = ReactorWaveEventsConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
            int Count = ReactorPlacements.Count;
            for (int i = 0; i < Count; i++)
                if (ExtraManager.DoesObjectiveMatch(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(reactor.SpawnNode.m_dimension.DimensionIndex, reactor.OriginLayer, reactor.SpawnNode.m_zone.LocalIndex), new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(ReactorPlacements[i].ReactorPlacement.DimensionIndex, ReactorPlacements[i].ReactorPlacement.Layer, ReactorPlacements[i].ReactorPlacement.ZoneIndex)))
                    reactor.gameObject.AddComponent<ReactorEventScript>().Setup(reactor, ReactorPlacements[i]);
        }

        public static Action<LG_WardenObjective_Reactor>? OnReactorBuildDone;
    }

    [HarmonyPatch(typeof(LG_WardenObjective_Reactor), "OnBuildDone")]
    internal class ReactorShutdownFix
    {
        public static void Prefix(LG_WardenObjective_Reactor __instance)
        {
            if (!__instance.m_chainedPuzzleAlignMidObjective)
                __instance.m_chainedPuzzleAlignMidObjective = __instance.m_chainedPuzzleAlign;
        }
    }
}
