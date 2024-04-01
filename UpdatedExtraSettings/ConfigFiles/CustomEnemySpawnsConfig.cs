using Agents;
using Enemies;
using UnityEngine;
using static UpdatedExtraSettings.ConfigFiles.Extras;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class CustomEnemySpawnsConfig
    {
        public GroupInfo GroupSpawns { get; set; }

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public CustomEnemySpawnsConfig() 
        {
            GroupSpawns = new GroupInfo();
            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
        }
    }

    public class GroupInfo
    {
        public List<GroupSpawnInfo> GroupSpawns = new List<GroupSpawnInfo>();

        public List<WaveSpawnInfo> EnemyWaveSpawnPoints = new List<WaveSpawnInfo>();

        public GroupInfo() 
        {
            GroupSpawns.Add(new GroupSpawnInfo());
            EnemyWaveSpawnPoints.Add(new WaveSpawnInfo());
        }
    }

    public class WaveSpawnInfo 
    {
        public Placements TargetZone { get; set; }
        public Vector3 spawnPosition { get; set; }

        public WaveSpawnInfo() 
        {
            TargetZone = new Placements();
            spawnPosition = new Vector3();
        }
    }

    public class GroupSpawnInfo 
    {
        public Placements? TargetZone { get; set; }
        public EnemyGroupType EnemyGroupType { get; set; }
        public eEnemyGroupSpawnType EnemyGroupSpawnType { get; set; }
        public uint EnemyGroupDataBlockID { get; set; }
        public AgentMode EnemyMode { get; set; }
        public bool SingleEnemy { get; set; }
        public bool RandomSpawn { get; set; }
        public int[] PossibleAreas = new int[0];
        public Vector3 spawnPosition { get; set; }
        public float PopulationScore { get; set; }
        public Vector3 SpawnOnLineVec { get; set; }

        public GroupSpawnInfo() 
        {
            TargetZone = new Placements();
            EnemyGroupType = EnemyGroupType.Hibernating;
            EnemyGroupSpawnType = eEnemyGroupSpawnType.Position;
            EnemyGroupDataBlockID = 0;
            SingleEnemy = false;
            spawnPosition = new Vector3();
            PopulationScore = -1;
            SpawnOnLineVec = new Vector3();
        }
    }
}
