using GameData;
using LevelGeneration;
using Localization;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles.WardenEventInfo;

namespace UpdatedExtraSettings.PluginInfo
{
    public static class WardenEventExtensions
    {
        public static Dictionary<int, EventDataHolder> WardenEvents = new Dictionary<int, EventDataHolder>();
        public static Dictionary<eCustomWardenEventType, ICustomEventHandler> EventTypes = new Dictionary<eCustomWardenEventType, ICustomEventHandler>() 
        {
            { eCustomWardenEventType.TogglePowerZone, new PowerZoneEventHandler() },
            { eCustomWardenEventType.ActivatePortal, new PortalActivatorEventHandler() },
            { eCustomWardenEventType.ToggleCameraShake, new ToggleCameraShakeEventHandler() },
            { eCustomWardenEventType.ToggleFakeEndScreen, new ToggleFakeEndScreen() },
            { eCustomWardenEventType.InstantLoss, new ToggleInstantLoss() },
            { eCustomWardenEventType.CreateNavMarker, new ToggleNavMarker() },
            { eCustomWardenEventType.ToggleFadout, new ToggleFadout() },
            { eCustomWardenEventType.StopPlayerMovement, new TogglePlayerMovement() },
            { eCustomWardenEventType.ProperSubtitle, new ProperSubtitles() },
            { eCustomWardenEventType.ProperSubObjective, new ProperSubObjectives() },
            { eCustomWardenEventType.CleanupEnemiesInZone, new CleanupEnemiesInZoneEventHandler() },
            { eCustomWardenEventType.AddLogToTerminal, new AddLogToTerminalEventHandler() },
            { eCustomWardenEventType.ToggleTerminalCommand, new ToggleTerminalCommandEventHandler() },
            { eCustomWardenEventType.WarpSinglePlayer, new WarpSinglePlayerEventHandler() },
            { eCustomWardenEventType.EditPlayerInventory, new EditPlayerInventoryEventHandler() },
            { eCustomWardenEventType.TurnOffLightsInDimension, new TurnOffLightsInDimensionEventHandler() },
            { eCustomWardenEventType.ToggleBlindPlayer, new ToggleBlindPlayerEventHandler() }
        };
        static int _key = int.MinValue;

        public static void PushData(this WardenObjectiveEventData data, ExtendedWardenData extendedData)
        {
            WardenEvents[_key] = new EventDataHolder(data, extendedData);
            data.Count = _key;
            ++_key;
            PluginSetup.LogSource.LogDebug($"WardenEventExtensions: PushData has been called! \nType: {(eCustomWardenEventType)data.Type}\nHas Custom Data: {extendedData.ExtraData != null}");
        }

        public static bool TryGetData(WardenObjectiveEventData eventData, out ExtendedWardenData? extendedData)
        {
            EventDataHolder holder;
            if (WardenEvents.TryGetValue(eventData.Count, out holder))
            {
                extendedData = holder.extendedData;
                return extendedData != null;
            }
            extendedData = null;
            return false;
        }
    }

    public class ExtendedWardenData
    {
        public eCustomWardenEventType Type { get; set; }
        public WorldEventConditionPair Condition { get; set; } = new WorldEventConditionPair()
        {
            ConditionIndex = -1,
            IsTrue = false
        };
        //public uint ChainPuzzle { get; set; }
        //public bool UseStaticBioscanPoints { get; set; }
        //public eWardenObjectiveEventTrigger Trigger { get; set; }
        public eDimensionIndex DimensionIndex { get; set; }
        public LG_LayerType Layer { get; set; }
        public eLocalZoneIndex LocalIndex { get; set; }
        public int GenTermIndex { get; set; }
        public bool IsReactorTerminal { get; set; }
        public Vector3 Position { get; set; }
        public float Delay { get; set; }
        public float Duration { get; set; }
        public LocalizedText? WardenIntel { get; set; }
        public LocalizedText? CustomSubObjectiveHeader { get; set; }
        public LocalizedText? CustomSubObjective { get; set; }
        //public uint SoundID { get; set; }
        public LocalizedText? SoundSubtitle { get; set; }
        //public uint DialogueID { get; set; }
        public TERM_Command TerminalCommand { get; set; }
        public TERM_CommandRule TerminalCommandRule { get; set; }
        public bool Enabled { get; set; }
        public ExtraEventDataHeader? ExtraData { get; set; }
    }

    public class ExtraEventDataHeader
    {
        public PowerZoneWardenInfo? PowerZoneInfo { get; set; }
        public PortalWardenInfo? PortalInfo { get; set; }
        public CameraShakeInfo? CameraShakeInfo { get; set; }
        public NavMarkerInfo? NavMarkerInfo { get; set; }
        public TerminalLogInfo? TerminalLogInfo { get; set; }
        public WarpSinglePlayerInfo? SinglePlayerWarpInfo { get; set; }
        public PlayerInventoryEditInfo? InventoryEditInfo { get; set; }
    }

    public class EventDataHolder
    {
        public WardenObjectiveEventData? original;
        public ExtendedWardenData? extendedData;

        public EventDataHolder(WardenObjectiveEventData? original, ExtendedWardenData? extendedData)
        {
            this.original = original;
            this.extendedData = extendedData;
        }
    }
}
