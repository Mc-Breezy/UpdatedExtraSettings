using HarmonyLib;
using LevelGeneration;
using UpdatedExtraSettings.Patches.ActionClasses;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(Builder), "Build")]
    internal class Builder_Build_PF
    {
        public static void Postfix() 
        {
            BuilderActions.OnBuild?.Invoke();
        }
    }
}
