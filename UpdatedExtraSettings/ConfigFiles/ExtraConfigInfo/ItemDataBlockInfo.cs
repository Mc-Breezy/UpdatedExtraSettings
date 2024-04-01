using GameData;
using UpdatedExtraSettings.PluginInfo;

namespace UpdatedExtraSettings.ConfigFiles.ExtraConfigInfo
{
    public class ItemDataBlockInfo
    {
        public string? GearIdForSentry { get; set; }
        public bool IsConsumableSentry { get; set; }
        public float StartingAmmo { get; set; }
        public float MaxAmmo { get; set; }
    }

    public static class ItemDataBlockExtensions
    {
        public static Dictionary<uint, ItemDataBlockHolder> CustomItemDataBlocks = new Dictionary<uint, ItemDataBlockHolder>();

        public static void PushData(this ItemDataBlock block, ItemDataBlockInfo extension)
        {
            if (extension == null)
            {
                PluginSetup.LogSource.LogDebug($"Block name: {block.name} does not contain custom content");
                return;
            }
            else
            {
                CustomItemDataBlocks.Add(block.persistentID, new ItemDataBlockHolder(block, extension));
            }
        }
        public static bool TryGetData(ItemDataBlock itemData, out ItemDataBlockInfo? extendedItemData)
        {
            ItemDataBlockHolder holder;
            if (CustomItemDataBlocks.TryGetValue(itemData.persistentID, out holder))
            {
                extendedItemData = holder.Extended;
                return extendedItemData != null;
            }
            extendedItemData = null;
            return false;
        }
    }

    public class ItemDataBlockHolder
    {
        public ItemDataBlock? Original { get; set; }
        public ItemDataBlockInfo? Extended { get; set; }

        public ItemDataBlockHolder(ItemDataBlock? original, ItemDataBlockInfo? extended)
        {
            Original = original;
            Extended = extended;
        }
    }
}
