using Enemies;
using HarmonyLib;

namespace UpdatedExtraSettings.Patches
{
    [HarmonyPatch(typeof(EnemyAgent), "Setup")]
    internal class HuntingEnemiesPatches
    {
        public static void Postfix(EnemyAgent __instance)
        {
            OnEnemySetup?.Invoke(__instance);
        }

        public static Action<EnemyAgent>? OnEnemySetup;
    }

    [HarmonyPatch(typeof(ES_Dead), "CommonEnter")]
    internal class ES_Dead_CommonEnter 
    {
        public static void Postfix(ES_Dead __instance)
        {
            OnCommonEnter?.Invoke(__instance);
        }

        public static Action<ES_Dead>? OnCommonEnter;
    }
}
