using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(Builder), "OnLevelCleanup")]
    internal class BuilderCleanup
    {
        public static void Postfix()
        {
            BuilderActions.OnLevelCleanup?.Invoke();
        }
    }
}
