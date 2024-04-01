using AIGraph;
using Enemies;
using GTFO.API;
using LevelGeneration;
using Localization;
using SNetwork;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.GameScripts;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches.ActionClasses
{
    public class EnemyActions
    {
        public static int EnemyDeathCount, EnemyDeathCountOnCheckpoint;

        public static void SetupActions()
        {
            HuntingEnemiesPatches.OnEnemySetup += OnEnemySetup;
            ES_Dead_CommonEnter.OnCommonEnter += OnCommonEnter;
        }

        static void OnEnemySetup(EnemyAgent agent) 
        {
            if (!HuntEnemiesConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;
            HuntEnemyObjectiveConfig config = HuntEnemiesConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];

            if (config.EnemyID != agent.EnemyData.persistentID)
                return;

            if (config.UseOnBossDeathEvents)
                agent.add_OnDeadCallback((Action)(() => OnDeadCallEvents(agent, agent.GetCourseNode())));
        }

        private static void OnCommonEnter(ES_Dead dead)
        {
            if (!HuntEnemiesConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout) || !SNet.IsMaster)
                return;
            HuntEnemyObjectiveConfig config = HuntEnemiesConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];
            if (config.EnemyID != dead.m_enemyAgent.EnemyData.persistentID)
                return;

            int count = EnemyDeathCount + 1;
            SyncIncreaseObjective(count);
            NetworkAPI.InvokeEvent("Sync_HunterCount", count);
        }

        public static bool IsLayerCompleted(LG_LayerType layer)
        {
            bool layerComplete = false;
            switch (layer)
            {
                case LG_LayerType.MainLayer:
                    layerComplete = WardenObjectiveManager.CurrentState.main_status == eWardenObjectiveStatus.WardenObjectiveItemSolved;
                    break;
                case LG_LayerType.SecondaryLayer:
                    layerComplete = WardenObjectiveManager.CurrentState.second_status == eWardenObjectiveStatus.WardenObjectiveItemSolved;
                    break;
                case LG_LayerType.ThirdLayer:
                    layerComplete = WardenObjectiveManager.CurrentState.third_status == eWardenObjectiveStatus.WardenObjectiveItemSolved;
                    break;
            }

            return layerComplete;
        }

        public static void SyncIncreaseObjective(int newObjectiveCount)
        {
            EnemyDeathCount = newObjectiveCount;
            HuntEnemyObjectiveConfig config = HuntEnemiesConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout];

            if (IsLayerCompleted(config.TargetedObjectiveLayer))
                return;

            if (config.ShowCustomProgressionMessage)
                WardenObjectiveManager.UpdateSyncCustomSubObjective(config.ProgressionHeader, config.ProgressionBody);

            if (config.ShowWardenIntel)
                GuiManager.PlayerLayer.m_wardenIntel.ShowSubObjectiveMessage("", string.Format(config.MessageOnKill, EnemyDeathCount, config.NumberOfKillsNeeded), false, 200, 2.5f);

            if (config.EventsOnKill.Count > 0)
                for (int i = 0; i < config.EventsOnKill.Count; i++)
                    if (config.EventsOnKill[i].KillRequirement == EnemyDeathCount)
                        ExtraManager.CallWardenEventsFromList(config.EventsOnKill[i].Events);

            if (EnemyDeathCount >= config.NumberOfKillsNeeded && config.CompleteObjective) 
            {
                pWardenObjectiveInteraction interaction = new pWardenObjectiveInteraction() 
                {
                    type = eWardenObjectiveInteractionType.SolveWardenObjectiveItem,
                    inLayer = config.TargetedObjectiveLayer
                };
                WardenObjectiveManager.Current.AttemptInteract(interaction);
                LocalizedText blankText = new() { Id = 0 };
                WardenObjectiveManager.UpdateSyncCustomSubObjective(blankText, blankText);
                EnemyDeathCount = 0;
            }

            PluginSetup.LogSource.LogDebug($"Hunting Enemy Objective: Number of kill: {EnemyDeathCount} | Kills needed: {config.NumberOfKillsNeeded}");
        }

        public static void OnCheckpointStored() => EnemyDeathCountOnCheckpoint = EnemyDeathCount;

        public static void OnCheckpointReload() => EnemyDeathCount = EnemyDeathCountOnCheckpoint;

        static void OnDeadCallEvents(EnemyAgent __instance, AIG_CourseNode EnemyNode)
        {
            bool called = false;
            if (called)
                return;
            WardenObjectiveManager.CheckAndExecuteEventsOnTrigger(EnemyNode.m_zone.m_settings.m_zoneData.EventsOnBossDeath, GameData.eWardenObjectiveEventTrigger.None, true);
            called = true;
        }
    }
}
