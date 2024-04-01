
using GameData;
using GTFO.API.JSON.Converters;
using Il2CppJsonNet.Linq;
using InjectLib.JsonNETInjection.Handler;
using System.Text.Json;
using UpdatedExtraSettings.ConfigFiles.ExtraConfigInfo;

namespace UpdatedExtraSettings.PluginInfo
{
    internal class EventDataHandler : Il2CppJsonReferenceTypeHandler<WardenObjectiveEventData>
    {
        private readonly static JsonSerializerOptions _JsonOption;
        static EventDataHandler()
        {
            _JsonOption = new JsonSerializerOptions(GTFO.API.JSON.JsonSerializer.DefaultSerializerSettings);
            _JsonOption.IncludeFields = true;
            _JsonOption.Converters.Add(new LocalizedTextConverter());
        }

        public override void OnRead(in Il2CppSystem.Object result, in JToken jToken)
        {
            var data = result.Cast<WardenObjectiveEventData>();
            if (Enum.IsDefined((eCustomWardenEventType)data.Type))
            {
                var extData = GTFO.API.JSON.JsonSerializer.Deserialize<ExtendedWardenData>(jToken.ToString(), _JsonOption);
                data.PushData(extData);
            }
        }
    }

    internal class ItemDataHandler : Il2CppJsonReferenceTypeHandler<ItemDataBlock>
    {
        private readonly static JsonSerializerOptions _JsonOption;
        static ItemDataHandler()
        {
            _JsonOption = new JsonSerializerOptions(GTFO.API.JSON.JsonSerializer.DefaultSerializerSettings);
            _JsonOption.IncludeFields = true;
            _JsonOption.Converters.Add(new LocalizedTextConverter());
        }

        public override void OnRead(in Il2CppSystem.Object result, in JToken jToken)
        {
            var data = result.Cast<ItemDataBlock>();
            if (data.name.Contains("CONSUMABLE"))
            {
                var extData = GTFO.API.JSON.JsonSerializer.Deserialize<ItemDataBlockInfo>(jToken.ToString(), _JsonOption);
                data.PushData(extData);
            }
        }
    }
}
