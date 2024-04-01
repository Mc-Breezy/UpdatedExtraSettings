using ChainedPuzzles;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Managers;
using UpdatedExtraSettings.Managers.ScanManagers;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.Patches.ActionClasses
{
    public class ChainedPuzzleActions
    {
        //static Dictionary<ChainedPuzzleInstance, List<CoreInfo>> coresPerInstance = new Dictionary<ChainedPuzzleInstance, List<CoreInfo>>();
        public static Dictionary<uint, Dictionary<ChainedPuzzleInstance, List<CoreInfo>>> CoresPerInstances = new ();
        public static int ScanCreationIndex;

        public static void SetupActions()
        {
            CP_Cluster_Setup.OnClusterSetup += SetupClusterTScan;
            CP_Cluster_Setup.OnClusterSetup += ClusterScanSetup;
            CP_Bioscan_Core_Setup.OnBioscanCoreSetup += BioscanCoreSetup;
            BuilderActions.OnBuildDone += OnBuildDone;
        }

        static void OnBuildDone()
        {
            if (!MiscConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            List<SyncScansConfig> configs = MiscConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].SyncScans;
            for (int i = 0; i < configs.Count; i++)
            {
                if (CoresPerInstances.ContainsKey(configs[i].ChainedPuzzleID)) 
                {
                    List<ChainedPuzzleInstance> instances = CoresPerInstances[configs[i].ChainedPuzzleID].Keys.ToList();
                    for (int h = 0; h < configs[i].ConnectedScans.Count; h++)
                    {
                        ClusterScanManager manager = new ClusterScanManager(instances[configs[i].TargetChainedPuzzleInstanceIndex]);
                        for (int j = 0; j < configs[i].ConnectedScans[h].Count; j++)
                        {
                            BioscanInfo info = configs[i].ConnectedScans[h][j];
                            CoresPerInstances.TryGetValue(info.TargetChainedPuzzleIndex, out Dictionary<ChainedPuzzleInstance, List<CoreInfo>> value);
                            List<ChainedPuzzleInstance> childInstances = value.Keys.ToList();
                            manager.RegisterBioscanCore(value[childInstances[info.TargetChainedPuzzleInstanceIndex]][info.Index].cores[info.ClusterIndex]);
                        }
                    }
                }
            }
        }
        /*
        static void OnChainedPuzzleSetup()
        {
            if (!MiscConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            foreach (KeyValuePair<ChainedPuzzleInstance, List<CoreInfo>> instances in coresPerInstance)
            {
                List<SyncScansConfig> Scans = MiscConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].SyncScans;
                for (int i = 0; i < Scans.Count; i++)
                {
                    if (Scans[i].ChainedPuzzleID == instances.Key.Data.persistentID)
                    {
                        for (int h = 0; h < Scans[i].ConnectedScans.Count; h++)
                        {
                            ClusterScanManager manager = new ClusterScanManager(instances.Key);
                            for (int j = 0; j < Scans[i].ConnectedScans[h].Count; j++)
                            {
                                CP_Bioscan_Core core = instances.Value[Scans[i].ConnectedScans[h][j].Index].cores[Scans[i].ConnectedScans[h][j].ClusterIndex];
                                manager.RegisterBioscanCore(core);
                            }
                        }
                    }
                }
            }
        }
        */
        static void BioscanCoreSetup(CP_Bioscan_Core __instance)
        {
            if (!MiscConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            ChainedPuzzleInstance instance = __instance.m_owner.Cast<ChainedPuzzleInstance>();
            List<CP_Bioscan_Core> coreList = new List<CP_Bioscan_Core>() { __instance };
            if (CoresPerInstances.TryGetValue(instance.Data.persistentID, out Dictionary<ChainedPuzzleInstance, List<CoreInfo>> value))
            {
                if (value.ContainsKey(instance))
                    value[instance].Add(new CoreInfo(coreList));
                else
                    value.Add(instance, new List<CoreInfo>() { new CoreInfo(coreList) });
            }
            else
            {
                Dictionary<ChainedPuzzleInstance, List<CoreInfo>> newDictionary = new()
                {
                    { instance, new List<CoreInfo> { new CoreInfo(coreList) } }
                };
                CoresPerInstances.Add(instance.Data.persistentID, newDictionary);
            }
        }

        static void ClusterScanSetup(CP_Cluster_Core __instance) 
        {
            if (!MiscConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            ChainedPuzzleInstance instance = __instance.m_owner.Cast<ChainedPuzzleInstance>();

            List<CP_Bioscan_Core> coreList = __instance.m_childCores.ToList().Cast<CP_Bioscan_Core>().ToList();
            /*
            foreach (iChainedPuzzleCore cores in __instance.m_childCores)
            {
                //CP_Bioscan_Core core = new CP_Bioscan_Core(cores.Pointer);
                coreList.Add(cores.Cast<CP_Bioscan_Core>());
            }
            */
            if (CoresPerInstances.TryGetValue(instance.Data.persistentID, out Dictionary<ChainedPuzzleInstance, List<CoreInfo>> value)) 
            {
                if (value.ContainsKey(instance))
                    value[instance].Add(new CoreInfo(coreList));
                else
                    value.Add(instance, new List<CoreInfo>() { new CoreInfo(coreList) });
            }
            else
            {
                Dictionary<ChainedPuzzleInstance, List<CoreInfo>> newDictionary = new()
                {
                    { instance, new List<CoreInfo> { new CoreInfo(coreList) } }
                };
                CoresPerInstances.Add(instance.Data.persistentID, newDictionary);
            }
            /*
            if (coresPerInstance.ContainsKey(instance))
                coresPerInstance[instance].Add(new CoreInfo(coreList));
            else
                coresPerInstance.Add(instance, new List<CoreInfo>() { new CoreInfo(coreList) });
            */
        }

        private static void SetupClusterTScan(CP_Cluster_Core __instance)
        {
            if (!CustomTScansConfigSetup.EnabledConfigs.ContainsKey(ExtraManager.MainLevelLayout))
                return;

            ChainedPuzzleInstance puzzleInstance = __instance.m_owner.Cast<ChainedPuzzleInstance>();
            SecondaryMovableScansConfig configData = null;
            if (CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][ScanCreationIndex].ChainedPuzzleID == puzzleInstance.Data.persistentID)
                configData = CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][ScanCreationIndex];
            /*
            for (int i = 0; i < CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count; i++)
                if (CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i].ChainedPuzzleID == puzzleInstance.Data.persistentID)
                    configData = CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout][i];
            */
            if (configData == null)
            {
                if (ScanCreationIndex < CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count)
                    ScanCreationIndex++;
                return;
            }
            for (int i = 0; i < configData.ScanPositions.Count; i++)
            {
                if (configData.ScanPositions[i].PuzzleIndex == __instance.m_puzzleIndex)
                {
                    iChainedPuzzleCore core = __instance.m_childCores[configData.ScanPositions[i].ClusterIndex];
                    if (core.IsMovable)
                    {
                        //CP_Bioscan_Core bioscanCore = new CP_Bioscan_Core(core.Pointer);
                        CP_Bioscan_Core bioscanCore = core.Cast<CP_Bioscan_Core>();
                        bioscanCore.m_movingComp.ScanPositions.Clear();
                        bioscanCore.m_revealWithHoloPath = false;
                        if (bioscanCore.m_movingComp.UsingStaticBioscanPoints)
                        {
                            if (configData.ScanPositions[i].ClusterIndex == bioscanCore.m_puzzleIndex)
                            {
                                foreach (Vector3 position in configData.ScanPositions[i].ScanPoints)
                                    bioscanCore.m_movingComp.ScanPositions.Add(position);
                                bioscanCore.m_movingComp.m_amountOfPositions = configData.ScanPositions[i].AmountOfPositions;
                                if (configData.ScanPositions[i].ScanSpeed != 0)
                                    bioscanCore.m_movingComp.m_movementSpeed = configData.ScanPositions[i].ScanSpeed;
                            }
                        }

                        PluginSetup.LogSource.LogDebug("Setting up T scan Cluster with ChainedPuzzleID: " + puzzleInstance.Data.persistentID);
                    }
                }
            }

            if (ScanCreationIndex < CustomTScansConfigSetup.EnabledConfigs[ExtraManager.MainLevelLayout].Count)
                ScanCreationIndex++;
        }

        public class CoreInfo
        {
            public List<CP_Bioscan_Core> cores = new List<CP_Bioscan_Core>();

            public CoreInfo(List<CP_Bioscan_Core> cores)
            {
                this.cores = cores;
            }
        }
    }
}
