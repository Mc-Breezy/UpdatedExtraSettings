using HarmonyLib;
using LevelGeneration;

namespace UpdatedExtraSettings.Patches.ActionClasses
{
    [HarmonyPatch(typeof(Builder), "BuildDone")]
    internal class Build_BuildDone_Pf
    {
        public static void Postfix()
        {
            BuilderActions.OnBuildDone?.Invoke();
        }
    }
}
