using LevelGeneration;
using Player;
using SNetwork;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UpdatedExtraSettings.ConfigFiles;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.GameScripts.Misc
{
    public class WorldInteractionCheckerScript : MonoBehaviour
    {
        private LG_InteractWorldEventTrigger? connectedTrigger;
        private WorldInteractionTriggerConfig? configData;
        public bool AllItemsAreRetrieved(List<WorldInteractionTriggerConfig.ItemInfo> infos)
        {
            bool allRequirementsMet = true;

            foreach (var info in infos)
            {
                int totalItemCount = 0;

                foreach (SNet_Player agent in SNet.Slots.SlottedPlayers)
                {
                    PlayerBackpack backpack = PlayerBackpackManager.GetBackpack(agent);
                    totalItemCount += backpack.CountPocketItem(info.ItemID);
                }

                if (totalItemCount < info.AmountNeeded)
                {
                    allRequirementsMet = false;
                    break;
                }
            }

            return allRequirementsMet;
        }

        public void Setup(WorldInteractionTriggerConfig data) 
        {
            configData = data;
            connectedTrigger = gameObject.GetComponent<LG_InteractWorldEventTrigger>();
            connectedTrigger.OnInteractionTriggered += (Action<PlayerAgent>)((agent) => OnInteraction(agent));
            PluginSetup.LogSource.LogDebug("Settings up WorldInteractionChecker");
        }

        private void Update()
        {
            if (!configData.CheckForItems)
                return;

            connectedTrigger.SetActive(AllItemsAreRetrieved(configData.ItemsToCheckFor));
        }

        private void OnInteraction(PlayerAgent agent)
        {
            foreach (var item in configData.ItemsToCheckFor)
            {
                int itemCount = PlayerBackpackManager.LocalBackpack.CountPocketItem(item.ItemID);
                for (int i = 0; i < itemCount; i++)
                    PlayerBackpackManager.LocalBackpack.RemovePocketItem(item.ItemID);
            }
            PlayerBackpackManager.UpdatePocketItemGUI();
        }
    }
}
