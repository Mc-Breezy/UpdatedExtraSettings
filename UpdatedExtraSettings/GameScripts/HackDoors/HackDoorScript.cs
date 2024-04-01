using AIGraph;
using AK;
using ChainedPuzzles;
using GameData;
using LevelGeneration;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.GameScripts.HackDoors
{
    public class HackDoorScript : MonoBehaviour, ICheckpointEvent
    {
        private LG_SecurityDoor_Locks? _locks;
        private ChainedPuzzleDataBlock? puzzleData;
        private bool spawnWaves, hasBeenReset, canBypassScan;
        private uint waveID, popID;

        public void Setup(LG_SecurityDoor_Locks locks, HackDoorSecond data)
        {
            _locks = locks;
            puzzleData = GameDataBlockBase<ChainedPuzzleDataBlock>.GetBlock(data.ChainedPuzzleID);
            spawnWaves = data.SpawnEnemyWaveOnHackMiss;
            waveID = data.SurvivalWaveSettingsID;
            popID = data.SurvivalWavePopulationSetting;
            canBypassScan = data.BypassSecurityScan;
            //ResetManager.HackDoorScripts.Add(this);
            ResetManager.CheckpointEvents.Add(this);
            SetupHackLock();
            PluginSetup.LogSource.LogDebug($"Creating Hack on SecDoor_{locks.m_door.m_serialNumber}");
        }

        private void Update()
        {
            if (hasBeenReset && GameStateManager.CurrentStateName == eGameStateName.InLevel)
            {
                SetupHackLock();
                hasBeenReset = false;
            }
        }

        public void OnCheckPoint()
        {
            SetupHackLock();
            hasBeenReset = true;
        }

        private void SetupHackLock()
        {
            _locks.m_intOpenDoor.SetActive(false);
            _locks.m_intHack.SetActive(true);

            LG_GenericHackable? hackLock = _locks.gameObject.AddComponent<LG_GenericHackable>();
            CellSoundPlayer? soundPlayer = new(_locks.transform.position);

            if (canBypassScan)
                hackLock.add_OnHackSuccess((Action)(() =>
                {
                    _locks.m_door.m_sync.AttemptDoorInteraction(eDoorInteractionType.Unlock);
                    pChainedPuzzleState state = _locks.ChainedPuzzleToSolve.m_stateReplicator.State;
                    state.status = eChainedPuzzleStatus.Solved;
                    state.isSolved = true;
                    _locks.ChainedPuzzleToSolve.m_stateReplicator.SetStateUnsynced(state);
                }));
            else
                hackLock.add_OnHackSuccess(_locks.OnPuzzleHackIntroSolved);
            hackLock.add_OnHackSuccess((Action)(() => soundPlayer.Stop()));
            hackLock.Setup();
            hackLock.add_OnHackingMiss((Action<AIG_CourseNode>)(node =>
            {
                NoiseManager.MakeNoise(new NM_NoiseData() { noiseMaker = null, node = node, position = node.Position, radiusMin = 9, radiusMax = 12, yScale = 1, type = NM_NoiseType.Detectable, includeToNeightbourAreas = true, raycastFirstNode = false });
                soundPlayer.Post(EVENTS.HACKING_PUZZLE_LOCK_ALARM);
            }));

            _locks.m_intHack.Hackable = hackLock.Cast<iHackable>();

            if (_locks.m_hasAlarm)
                _locks.m_intHack.InteractionMessage = $"Security Bypass Needed <color=red>[Warning: {puzzleData.PublicAlarmName} detected]</color>";
            else if (_locks.m_intOpenDoor)
                _locks.m_intHack.InteractionMessage = "Security Bypass Needed";

            if (spawnWaves)
                hackLock.add_OnHackingMiss((Action<AIG_CourseNode>)(node =>
                {
                    soundPlayer.Post(EVENTS.APEX_PUZZLE_START_ALARM);
                    Mastermind.Current.TriggerSurvivalWave(node, waveID, popID, out ushort _);
                }));
        }

        public void OnCheckpointReload()
        {
            SetupHackLock();
            hasBeenReset = true;
        }

        public void OnCheckpointStored()
        {
            
        }
    }
}
