using LevelGeneration;
using UpdatedExtraSettings.GameScripts.PowerAllZones;
using UpdatedExtraSettings.GameScripts.ReactorEvents;

namespace UpdatedExtraSettings.Patches.ActionClasses
{
    public class GeneratorActions
    {
        public static void ReactorGenCheck(LG_PowerGenerator_Core core, pPowerGeneratorState state)
        {
            ReactorGenScript GenScript = core.gameObject.GetComponent<ReactorGenScript>();
            if (!GenScript || state.status != ePowerGeneratorStatus.Powered || GenScript.Reactor.m_currentState.status == eReactorStatus.Inactive_Idle)
                return;
            GenScript.OnPowered();
        }

        public static void PowerZoneGenCheck(LG_PowerGenerator_Core core, pPowerGeneratorState state)
        {
            PowerZoneGeneratorScript script = core.gameObject.GetComponent<PowerZoneGeneratorScript>();
            if (!script || state.status != ePowerGeneratorStatus.Powered)
                return;
            script.OnPowered();
        }
    }
}
