using GameData;
using LevelGeneration;
using UnityEngine;
using UpdatedExtraSettings.Patches;
using UpdatedExtraSettings.PluginInfo;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.GameScripts.ReactorEvents
{
    public class ReactorGenScript : MonoBehaviour
    {
        private LG_PowerGenerator_Core? genCore;
        public LG_WardenObjective_Reactor? Reactor;
        private ReactorEventScript? eventScript;
        private int waveNumberActive, _index;
        public List<List<WardenObjectiveEventData>> EventsOnComplete = new ();

        public void Setup(LG_PowerGenerator_Core core, LG_WardenObjective_Reactor reactor, ReactorEventScript script, int waveNumber, int index, List<List<WardenObjectiveEventData>> events)
        {
            genCore = core;
            Reactor = reactor;
            eventScript = script;
            waveNumberActive = waveNumber;
            _index = index;
            EventsOnComplete = events;

            core.SetCanTakePowerCell(true);
            script.GeneratorScripts.Add(this);
            PluginSetup.LogSource.LogDebug($"{core.PublicName} has been setup with {reactor.PublicName} for Wave {waveNumber}");
        }

        public void OnCheckPoint()
        {
            genCore.SetCanTakePowerCell(true);
        }

        private void Update()
        {
            bool IsCurrentWave = Reactor.m_currentWaveCount == waveNumberActive;
            genCore.SetCanTakePowerCell(IsCurrentWave);
        }

        public void OnPowered()
        {
            eventScript.OnEventComplete(_index, EventsOnComplete);
            PluginSetup.LogSource.LogDebug($"{genCore.PublicName} has been powered!");
        }
    }
}
