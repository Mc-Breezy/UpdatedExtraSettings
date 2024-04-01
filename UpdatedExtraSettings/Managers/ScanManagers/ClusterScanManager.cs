using ChainedPuzzles;

namespace UpdatedExtraSettings.Managers.ScanManagers
{
    internal class ClusterScanManager
    {
        public List<CP_Bioscan_Core> BioscanCores = new List<CP_Bioscan_Core>();
        private ChainedPuzzleInstance _instance;

        public void RegisterBioscanCore(CP_Bioscan_Core core) => BioscanCores.Add(core);

        public bool AreAllScansActive() => BioscanCores.All(core => core.State.status == eBioscanStatus.Scanning);

        public ClusterScanManager(ChainedPuzzleInstance instance) 
        {
            _instance = instance;
            SyncScanManager.Current.RegisterScanManager(instance, this);
        }
    }
}
