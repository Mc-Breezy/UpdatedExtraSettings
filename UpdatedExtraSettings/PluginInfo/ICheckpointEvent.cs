namespace UpdatedExtraSettings.PluginInfo
{
    public interface ICheckpointEvent
    {
        public void OnCheckpointReload();
        public void OnCheckpointStored();
    }
}
