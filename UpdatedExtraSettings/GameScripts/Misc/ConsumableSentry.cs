using AIGraph;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Gear;
using GTFO.API.Components;
using HarmonyLib;
using LevelGeneration;
using Player;
using PlayFab.ServerModels;
using SNetwork;
using System.Collections;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles.ExtraConfigInfo;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.GameScripts.Misc
{
    public class ConsumableSentry : ConsumableInstance
    {
        public ConsumableSentry(IntPtr hdl) : base(hdl)
        {
        }

        public GearIDRange SentryGunGear;
        private float StartingAmmo, MaxAmmo;
        private Rigidbody rigidBody;

        private void Start()
        {
            if (ItemDataBlockExtensions.TryGetData(ItemDataBlock, out ItemDataBlockInfo info))
            {
                StartingAmmo = info.StartingAmmo; MaxAmmo = info.MaxAmmo;
                SentryGunGear = new GearIDRange(info.GearIdForSentry);
                PluginSetup.LogSource.LogDebug("Got custom itemdatablock entry");
            }
            else
            {
                StartingAmmo = 500;
                MaxAmmo = 500;
                SentryGunGear = new GearIDRange("{\"Ver\":1,\"Name\":\"Mechatronic SGB3\",\"Packet\":{\"Comps\":{\"Length\":12,\"a\":{\"c\":1,\"v\":12},\"b\":{\"c\":2,\"v\":12},\"c\":{\"c\":3,\"v\":97},\"d\":{\"c\":4,\"v\":11},\"e\":{\"c\":5,\"v\":3},\"f\":{\"c\":12,\"v\":22},\"g\":{\"c\":16,\"v\":8},\"h\":{\"c\":27,\"v\":9},\"i\":{\"c\":39,\"v\":1},\"j\":{\"c\":40,\"v\":4},\"k\":{\"c\":42,\"v\":2}},\"MatTrans\":{\"tDecalA\":{\"scale\":0.1},\"tDecalB\":{\"scale\":0.1},\"tPattern\":{\"scale\":0.1}},\"publicName\":{\"data\":\"Mechatronic SGB3\"}}}");
                PluginSetup.LogSource.LogDebug("No datablock entry, defaulting");
            }
            rigidBody = GetComponent<Rigidbody>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint contact = collision.contacts[0];
            Vector3 point = contact.point;
            contact = collision.contacts[0];
            Quaternion rotation = Quaternion.Euler(PlayerManager.GetLocalPlayerAgent().transform.eulerAngles);
            DeploySentry(point, rotation);
        }

        private void DeploySentry(Vector3 position, Quaternion rotation)
        {
            if (!SNet.IsMaster)
                return;
            ItemReplicationManager.SpawnGear(SentryGunGear, null, ItemMode.Instance, position, rotation, PlayerManager.GetLocalPlayerAgent().CourseNode, Owner, StartingAmmo, MaxAmmo);
            ReplicationWrapper.Replicator.Despawn();
        }
    }

    
    [HarmonyPatch(typeof(SentryGunInstance), nameof(SentryGunInstance.Update))]
    public static class SentryGunInstance_Update
    {
        public static void Postfix(SentryGunInstance __instance)
        {
            if (!__instance.IsConsumableSentry())
                return;
            if (__instance.Ammo <= 1.0f)
            {
                __instance.Replicator.Despawn();
            }
        }
    }
    
    //Second Fix
    [HarmonyPatch(typeof(SentryGunInstance), nameof(SentryGunInstance.OnSpawn))]
    public static class SavingGrace
    {
        public static bool Prefix(ref pGearSpawnData spawnData, SentryGunInstance __instance)
        {
            if (__instance.IsConsumableSentry())
            {
                __instance.m_sync.OnSpawn(spawnData);
                AIG_CourseNode node = __instance.CourseNode;
                spawnData.courseNode.TryGet(out node);
                __instance.CourseNode = node;
                //Dimension.RegisterWarpable(__instance.TryCast<IWarpableObject>());
                __instance.m_belongsToBackpack = null;
                __instance.Owner = PlayerManager.GetLocalPlayerAgent();
                //__instance.CourseNode = PlayerManager.GetLocalPlayerAgent().CourseNode;
                PluginSetup.LogSource.LogDebug("SentryGun: OnSpawn Prefix");
                return false;
            }
            else
            {
                return true;
            }
        }

        public static void Postfix(SentryGunInstance __instance)
        {
            if (!__instance.IsConsumableSentry())
                return;
            PluginSetup.LogSource.LogDebug("SentryGun: OnSpawn Postfix");
            //__instance.m_navMarkerPlacer.UpdatePlayerColor(Color.blue);
            if (PlayerManager.GetLocalPlayerAgent() == __instance.Owner)
                CoroutineManager.StartCoroutine(SetupConsumableSentry(__instance).WrapToIl2Cpp());

            __instance.m_interactPickup.SetActive(false);
        }

        public static IEnumerator SetupConsumableSentry(SentryGunInstance instance) 
        {
            yield return new WaitForSeconds(1.5f);
            instance.m_navMarkerPlacer.UpdatePlayerColor(Color.blue);
            yield return new WaitForSeconds(1.5f);
            instance.m_navMarkerPlacer.SetMarkerVisible(false);
        }
    }
}
