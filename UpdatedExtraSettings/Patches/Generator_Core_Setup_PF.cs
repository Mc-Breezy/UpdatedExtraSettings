using GameData;
using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(LG_PowerGenerator_Core), "Setup")]
    internal class Generator_Core_Setup_PF
    {
        public static void Postfix(LG_PowerGenerator_Core __instance) 
        {
            SortGenerator(__instance);
            OnGeneratorSetup?.Invoke(__instance);
            PluginSetup.LogSource.LogDebug($"{__instance.PublicName} is being setup");
        }

        private static void SortGenerator(LG_PowerGenerator_Core core) 
        {
            ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex> _Key = new(core.SpawnNode.m_dimension.DimensionIndex, core.OriginLayer, core.SpawnNode.m_zone.LocalIndex);
            if (GenInfo.ContainsKey(_Key))
                GenInfo[_Key].GenCores.Add(core);
            else
                GenInfo.Add(_Key, new Extras.GeneratorInfo(core.SpawnNode.m_zone, core));
        }

        public static LG_PowerGenerator_Core? GetCoreByIndex(LG_Zone genZone, int index) 
        {
            if (GenInfo.ContainsKey(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(genZone.DimensionIndex, genZone.Layer.m_type, genZone.LocalIndex)))
                return GenInfo[new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(genZone.DimensionIndex, genZone.Layer.m_type, genZone.LocalIndex)].GenCores[index];
            return null;
        }
        public static LG_PowerGenerator_Core? GetCoreByIndex(eDimensionIndex dimensionIndex, LG_LayerType layerType, eLocalZoneIndex zoneIndex, int index)
        {
            if (GenInfo.ContainsKey(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(dimensionIndex, layerType, zoneIndex)))
                return GenInfo[new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(dimensionIndex, layerType, zoneIndex)].GenCores[index];
            return null;
        }
        public static List<LG_PowerGenerator_Core>? GetCoresPerZone(LG_Zone genZone)
        {
            if (GenInfo.ContainsKey(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(genZone.DimensionIndex, genZone.Layer.m_type, genZone.LocalIndex)))
                return GenInfo[new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(genZone.DimensionIndex, genZone.Layer.m_type, genZone.LocalIndex)].GenCores;
            return null;
        }
        public static List<LG_PowerGenerator_Core>? GetCoresPerZone(eDimensionIndex dimensionIndex, LG_LayerType layerType, eLocalZoneIndex zoneIndex)
        {
            if (GenInfo.ContainsKey(new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(dimensionIndex, layerType, zoneIndex)))
                return GenInfo[new ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>(dimensionIndex, layerType, zoneIndex)].GenCores;
            return null;
        }

        public static Action<LG_PowerGenerator_Core>? OnGeneratorSetup;
        public static Dictionary<ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex>, Extras.GeneratorInfo> GenInfo = new ();
    }
}
