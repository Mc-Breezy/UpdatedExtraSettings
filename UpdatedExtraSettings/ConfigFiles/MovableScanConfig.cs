using UnityEngine;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class MovableScanConfig
    {
        public List<SecondaryMovableScansConfig> ScansInformation = new List<SecondaryMovableScansConfig>();

        public uint LevelID { get; set; }
        public string? internalName { get; set; }
        public bool internalEnabled { get; set; }

        public MovableScanConfig() 
        {
            LevelID = 0;
            internalName = "Test";
            internalEnabled = false;
            ScansInformation = new List<SecondaryMovableScansConfig>()
            {
                new SecondaryMovableScansConfig()
            };
        }
    }

    public class SecondaryMovableScansConfig
    {
        public List<IntAndVectorList> ScanPositions = new List<IntAndVectorList>();
        public uint ChainedPuzzleID { get; set; }

        public SecondaryMovableScansConfig() 
        {
            ScanPositions = new List<IntAndVectorList>()
            {
                new IntAndVectorList()
            };
            ChainedPuzzleID = 0;
        }
    }

    public class IntAndVectorList
    {
        public float ScanSpeed { get; set; }
        public int AmountOfPositions { get; set; }
        public int PuzzleIndex { get; set; }
        public int ClusterIndex { get; set; }
        public List<Vector3> ScanPoints = new List<Vector3>();

        public IntAndVectorList() 
        {
            ScanSpeed = 3f;
            AmountOfPositions = 24;
            ScanPoints = new List<Vector3>()
            {
                new Vector3()
            };
        }
    }
}
