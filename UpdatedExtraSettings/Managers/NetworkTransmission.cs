using GTFO.API;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.Managers
{
    public class NetworkTransmission
    {
        public static Dictionary<int, NetworkVariable<bool>> NetworkBools = new Dictionary<int, NetworkVariable<bool>>();

        public static void SetupNetworkEvents()
        {
            NetworkAPI.RegisterEvent<Extras.DummyStruct>("Sync_Checkpoint_Reload", (senderId, packet) => OnCheckPointLoad.SyncInvoke());
            NetworkAPI.RegisterEvent<Extras.DummyStruct>("Sync_Checkpoint_Saved", (senderId, packet) => OnCheckPointSaved.SyncInvoke());
            NetworkAPI.RegisterEvent<int>("Sync_RandomNumber", (senderId, packet) => ExtraManager.SyncedNumber = packet);
            NetworkAPI.RegisterEvent<uint>("Sync_RandomUInt", (senderId, packet) => ExtraManager.SetSyncedUIntValue(packet));
            NetworkAPI.RegisterEvent<int>("Sync_HunterCount", (senderId, packet) => EnemyActions.SyncIncreaseObjective(packet));
            NetworkAPI.RegisterEvent<IntBool>("NetworkVariable_Sync_Bool", (senderId, packet) => NetworkBools[packet.ID].SyncVariable(packet.Value));

            BuilderActions.OnLevelCleanup += (Action)(() => { NetworkBools.Clear(); });
        }
    }

    public struct IntBool
    {
        public int ID { get; set; }
        public bool Value { get; set; }

        public IntBool(int id, bool value) 
        {
            ID = id;
            Value = value;
        }
    }
}
