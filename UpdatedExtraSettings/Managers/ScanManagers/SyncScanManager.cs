using ChainedPuzzles;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.Managers.ScanManagers
{
    internal class SyncScanManager
    {
        public static SyncScanManager? Current;

        public Dictionary<ChainedPuzzleInstance, ClusterScanManager> ScanManagers = new Dictionary<ChainedPuzzleInstance, ClusterScanManager>();

        public void RegisterScanManager(ChainedPuzzleInstance instance, ClusterScanManager manager) => ScanManagers.Add(instance, manager);

        public void OnLevelCleanup() 
        {
            ScanManagers.Clear();
            ChainedPuzzleActions.CoresPerInstances.Clear();
        }

        public SyncScanManager() 
        {
            Current = this;
            BuilderActions.OnLevelCleanup += OnLevelCleanup;
        }
    }
}
