using UnityEngine;

namespace UpdatedExtraSettings.ConfigFiles
{
    public class MiscConfig
    {
        public List<SyncScansConfig> SyncScans = new List<SyncScansConfig>();

        public List<WorldInteractionTriggerConfig> WorldObjectInteractions = new List<WorldInteractionTriggerConfig>();

        public uint LevelID { get;set; }
        public bool internalEnabled { get; set; }
        public string internalName { get; set; }

        public MiscConfig() 
        {
            internalName = "";
            SyncScans.Add(new SyncScansConfig());
            WorldObjectInteractions.Add(new WorldInteractionTriggerConfig());
        }
    }

    public class WorldInteractionTriggerConfig
    {
        public string? WorldObjectName { get; set; }
        public bool CheckForItems { get; set; }
        public List<ItemInfo> ItemsToCheckFor = new List<ItemInfo>();

        public class ItemInfo
        {
            public uint ItemID { get; set; }
            public int AmountNeeded { get; set; }
        }

        public WorldInteractionTriggerConfig()
        {
            WorldObjectName = "";
            ItemsToCheckFor.Add(new ItemInfo());
        }
    }

    public class SyncScansConfig
    {
        public uint ChainedPuzzleID { get; set; }
        public int TargetChainedPuzzleInstanceIndex { get; set; }

        public List<List<BioscanInfo>> ConnectedScans = new ();

        public SyncScansConfig() 
        {
            ConnectedScans.Add(new List<BioscanInfo>() { new BioscanInfo() });
        }
    }

    public class BioscanInfo
    {
        public uint TargetChainedPuzzleIndex { get; set; }
        public int TargetChainedPuzzleInstanceIndex { get; set; }
        public int Index { get; set; }
        public int ClusterIndex { get; set; }
    }
}
