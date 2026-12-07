using HarmonyLib;
using MenuLib.API;

namespace MenuLib.Patches;

[HarmonyPatch(typeof(InterfaceFastMenu))]
public static class InterfaceFastMenuPatch
{
    [HarmonyPatch(nameof(InterfaceFastMenu.StartComponent))]
    [HarmonyPostfix]
    private static void StartComponentPatch(InterfaceFastMenu __instance)
    {
        PauseMenuManager.InjectIntoMenu(__instance);
    }
}
