

using UnityEngine;

namespace UpdatedExtraSettings.ConfigFiles.WardenEventInfo
{
    public class NavMarkerInfo
    {
        public bool ChangeExistingMarkerPosition { get; set; }
        public string? NavMarkerName { get; set; }
        public bool EnabledNavMarker { get; set; }
        public bool ChangeStyle { get; set; }
        public Color NavMarkerColor { get; set; } = Color.green;
        public eNavMarkerStyle NavMarkerStyle { get; set; } = eNavMarkerStyle.LocationBeacon;
    }
}
