using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UpdatedExtraSettings.ConfigFiles.ExtraConfigInfo;

namespace UpdatedExtraSettings.PluginInfo
{
    public static class SentryGunExtensions
    {
        public static bool IsConsumableSentry(this SentryGunInstance sentryGun)
        {
            if (ItemDataBlockExtensions.TryGetData(sentryGun.ItemDataBlock, out ItemDataBlockInfo data))
                return data.IsConsumableSentry;
            else
                return false;
        }
    }
}
