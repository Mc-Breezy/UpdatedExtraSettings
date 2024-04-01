using GameData;
using Il2CppInterop.Runtime.Injection;
using LevelGeneration;

namespace UpdatedExtraSettings.PluginInfo
{
    internal class CustomEnumsHandler
    {
        private static Dictionary<string, object> customEvents = new Dictionary<string, object>();
        private static Dictionary<string, object> customTerminalCommands = new Dictionary<string, object>(); //Experiment
        public static void Inject()
        {
            RegisterEvents();
            EnumInjector.InjectEnumValues<eWardenObjectiveEventType>(customEvents);
            EnumInjector.InjectEnumValues<TERM_Command>(customTerminalCommands);
            PluginSetup.LogSource.LogDebug("Injecting enums");
        }

        private static void RegisterEvents()
        {
            foreach (eCustomWardenEventType type in Enum.GetValues<eCustomWardenEventType>())
                customEvents.Add(type.ToString(), (int)type);
            foreach (eTERM_Custom_Command customCommandType in Enum.GetValues<eTERM_Custom_Command>())
                customTerminalCommands.Add(customCommandType.ToString(), (int)customCommandType);
        }
    }

    public enum eCustomWardenEventType
    {
        TogglePowerZone = 50,
        ActivatePortal,
        ToggleBlindPlayer, //Implemented (needs testing)
        StopPlayerMovement, //Implemented (needs testing)
        WarpSinglePlayer, //Implemented (needs testing)
        CreateNavMarker, //Implemented (needs testing)
        AddLogToTerminal, //Implemented (needs testing)
        LockSecurityDoor, //Implement
        CleanupEnemiesInZone, //Implemented (needs testing)
        AddTimeToTimedExpedition, //Implement
        ToggleCameraShake, //Implemented (needs testing)
        ToggleFakeEndScreen, //Implemented (needs testing)
        InstantLoss, //Implemented (needs testing)
        ToggleFadout, //Implemented (needs testing)
        ProperSubtitle, //Implemented (needs testing)
        ProperSubObjective, //Implemented (needs testing)
        ToggleTerminalCommand, //Implemented (needs testing)
        EditPlayerInventory, //Implemented (needs testing)
        ChangeSecurityDoorAlarm, //Implement
        TurnOffLightsInDimension, //Implemented (needs testing)
        LoopEvents, //Implement
        DisplayLocalWardenIntel //Implement
    }

    public enum eTERM_Custom_Command
    {
        Test = 50
    }
}
