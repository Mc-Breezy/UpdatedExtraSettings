using Player;

namespace UpdatedExtraSettings.ConfigFiles.WardenEventInfo
{
    public class PlayerInventoryEditInfo
    {
        public bool IsSinglePlayer { get; set; }
        public int PlayerIndex { get; set; }
        public bool RemoveSlot { get; set; }
        public bool EquipSlot { get; set; }
        public bool ChangeWeapon { get; set; }
        public int GearID { get; set; }
        public int Ammo { get; set; }
        public InventorySlot TargetSlot { get; set; }
        public List<WeaponCondition> Conditions { get; set; }
    }

    public class WeaponCondition
    {
        public InventorySlot InventorySlot { get; set; }
        public int GearID { get; set; }
    }
}
