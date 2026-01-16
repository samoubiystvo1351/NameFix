using HarmonyLib;

namespace BepInEx5.PluginTemplate
{
    [HarmonyPatch(typeof(PlayerName))]
    public class PlayerNamePatch
    {
        [HarmonyPatch("OnDestroy")]
        [HarmonyPrefix]
        public static bool OnDestroyPatch(PlayerName __instance)
        {
            bool isMine = __instance.m_photonView.isMine;
            return false;
        }
    }
}
