using CellMenu;
using GameData;
using GTFO.API;
using LevelGeneration;
using SNetwork;
using UpdatedExtraSettings.PluginInfo;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.Managers
{
    public class ExtraManager
    {
        public static DummyStruct DummyStruct = new DummyStruct();
        public static uint MainLevelLayout => RundownManager.ActiveExpedition.LevelLayoutData;
        public static int SyncedNumber;
        public static uint SyncedUInt;
        private static Random random = new Random();

        public static bool DoesObjectiveMatch(ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex> objectiveInfo, ValueTuple<eDimensionIndex, LG_LayerType, eLocalZoneIndex> configData)
        {
            return objectiveInfo == configData;
        }

        public static uint GetRandomID(List<WeightedItem> weightedItems)
        {
            float totalWeight = weightedItems.Sum(item => item.weight);
            float randomValue = (float)random.NextDouble() * totalWeight;

            float cumulativeWeight = 0;
            foreach (var item in weightedItems)
            {
                cumulativeWeight += item.weight;
                if (randomValue < cumulativeWeight) 
                {
                    SetSyncedUIntValue(item.puzzleID);
                    NetworkAPI.InvokeEvent("Sync_RandomUInt", item.puzzleID);
                    return item.puzzleID;
                }
            }

            // If no item is selected (e.g., all weights are zero), return -1 or any other default value.
            SyncedUInt = 0;
            return 0;
        }

        public static void SetSyncedUIntValue(uint value)
        {
            SyncedUInt = value;
            PluginSetup.LogSource.LogDebug("Syncing the uint value");
        }

        public static void CallWardenEventsFromList(List<WardenObjectiveEventData> events) 
        {
            if (events.Count == 0)
                return;
            foreach (WardenObjectiveEventData eventData in events)
                WardenObjectiveManager.CheckAndExecuteEventsOnTrigger(eventData, eWardenObjectiveEventTrigger.None, true);
        }

        public static void SyncGenerateRandomNumber(int min, int max)
        {
            if (!SNet.IsMaster)
                return;
            int Outcome = UnityEngine.Random.Range(min, max);
            SyncedNumber = Outcome;
            NetworkAPI.InvokeEvent("Sync_RandomNumber", Outcome);
            PluginSetup.LogSource.LogDebug("Generating Random Number!");
        }

        public static void SetSubAndMainObjective(string main, string sub, LG_LayerType layer) 
        {
            SetMainObjective(main, layer);
            SetSubObjective(sub, layer);
        }

        public static void SetMainObjective(string text, LG_LayerType layerType)
        {
            switch (layerType)
            {
                case LG_LayerType.MainLayer:
                    text = "[MAIN] " + text;
                    break;
                case LG_LayerType.SecondaryLayer:
                    text = "[SECONDARY] " + text;
                    break;
                case LG_LayerType.ThirdLayer:
                    text = "[OVERLOAD] " + text;
                    break;
            }
            GuiManager.PlayerLayer.m_wardenObjective.m_progressionObjectives[0].m_header.text = text;
            CM_PageObjectives objective = GuiManager.MainMenuLayer.m_pages[GuiManager.MainMenuLayer.m_pages.Count - 1].Cast<CM_PageObjectives>();
            objective.m_objectivePerLayer[layerType].m_progressionObjectives[0].m_header.text = text;
        }
        public static void SetSubObjective(string text, LG_LayerType layerType)
        {
            GuiManager.PlayerLayer.m_wardenObjective.m_progressionObjectives[0].m_text.text = text;
            CM_PageObjectives objective = GuiManager.MainMenuLayer.m_pages[GuiManager.MainMenuLayer.m_pages.Count - 1].Cast<CM_PageObjectives>();
            objective.m_objectivePerLayer[layerType].m_progressionObjectives[0].m_text.text = text;
        }

        public static LG_ComputerTerminal GetTerminalFromIndex(eDimensionIndex dimensionIndex, LG_LayerType layerType, eLocalZoneIndex zoneIndex, int terminalIndex)
        {
            LG_Zone terminalZone;
            Builder.CurrentFloor.TryGetZoneByLocalIndex(dimensionIndex, layerType, zoneIndex, out terminalZone);
            return terminalZone.TerminalsSpawnedInZone[terminalIndex];
        }

        public static LG_ComputerTerminal GetTerminalFromIndex(Placements placement, int terminalIndex)
        {
            LG_Zone terminalZone;
            Builder.CurrentFloor.TryGetZoneByLocalIndex(placement.DimensionIndex, placement.Layer, placement.ZoneIndex, out terminalZone);
            return terminalZone.TerminalsSpawnedInZone[terminalIndex];
        }

        public static LG_SecurityDoor GetDoorByPlacement(eDimensionIndex dimensionIndex, LG_LayerType layerType, eLocalZoneIndex zoneIndex)
        {
            Builder.CurrentFloor.TryGetZoneByLocalIndex(dimensionIndex, layerType, zoneIndex, out LG_Zone doorZone);
            return doorZone.m_sourceGate.SpawnedDoor.TryCast<LG_SecurityDoor>();
        }

        public static LG_SecurityDoor GetDoorByPlacement(Placements placement)
        {
            Builder.CurrentFloor.TryGetZoneByLocalIndex(placement.DimensionIndex, placement.Layer, placement.ZoneIndex, out LG_Zone doorZone);
            return doorZone.m_sourceGate.SpawnedDoor.TryCast<LG_SecurityDoor>();
        }

        public static LG_Zone GetZone(eDimensionIndex dimensionIndex, LG_LayerType layerType, eLocalZoneIndex zoneIndex)
        {
            Builder.CurrentFloor.TryGetZoneByLocalIndex(dimensionIndex, layerType, zoneIndex, out LG_Zone zone);
            return zone;
        }

        public static LG_Zone GetZone(Placements placement)
        {
            if (placement == null)
            {
                PluginSetup.LogSource.LogError("ERROR: PLACEMENT SETTINGS WERE NULL");
                return null;
            }
            Builder.CurrentFloor.TryGetZoneByLocalIndex(placement.DimensionIndex, placement.Layer, placement.ZoneIndex, out LG_Zone zone);
            return zone;
        }

        public static int GetMaxTerminalsInZone(eDimensionIndex dimensionIndex, LG_LayerType layerType, eLocalZoneIndex zoneIndex)
        {
            Builder.CurrentFloor.TryGetZoneByLocalIndex(dimensionIndex, layerType, zoneIndex, out LG_Zone Zone);
            return Zone.TerminalsSpawnedInZone.Count;
        }

        public static int GetMaxTerminalsInZone(Placements placement)
        {
            Builder.CurrentFloor.TryGetZoneByLocalIndex(placement.DimensionIndex, placement.Layer, placement.ZoneIndex, out LG_Zone Zone);
            return Zone.TerminalsSpawnedInZone.Count;
        }

        public static WardenObjectiveDataBlock GetWardenObjectiveDataForLayer(LG_LayerType layer, int objectiveIndex)
        {
            if (WardenObjectiveManager.TryGetWardenObjectiveDataForLayer(layer, objectiveIndex, out WardenObjectiveDataBlock block))
                return block;
            return null;
        }

        public static WardenObjectiveDataBlock GetWardenObjectiveDataForLayer(LG_LayerType layer)
        {
            if (WardenObjectiveManager.TryGetWardenObjectiveDataForLayer(layer, WardenObjectiveManager.CurrentState.GetChainIndexForLayer(layer), out WardenObjectiveDataBlock block))
                return block;
            return null;
        }

        public static bool IsSinglePlayer() 
        {
            List<bool> bots = new List<bool>();
            foreach (var player in SNet.Slots.PlayerSlots)
                if (player.player.IsBot)
                    bots.Add(true);
            return bots.Count == SNet.Slots.PlayerSlots.Length - 1;
        }
    }
}
