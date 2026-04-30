using HarmonyLib;
using UnityEngine;

namespace ShowLuLu2;

public class ShowLuLu2 : SimpleModBehaviour
{
    private const string HarmonyId = "lonelylok.showlulu2";
    private Harmony _harmony;

    public override void OnModLoaded()
    {
        _harmony = new Harmony(HarmonyId);
        _harmony.PatchAll(typeof(ShowLuLu2).Assembly);
        Debug.Log("[ShowLuLu2] Loaded and patched.");
    }

    public override void OnModUnloaded()
    {
        _harmony?.UnpatchAll(HarmonyId);
        _harmony = null;
        Debug.Log("[ShowLuLu2] Unloaded and unpatched.");
    }
}

[HarmonyPatch(typeof(UIWindowLuLu), "OnLuLuClicked")]
public static class LuLuClickPatch
{
    private static readonly AccessTools.FieldRef<UIWindowLuLu, int> ClickNumCount =
        AccessTools.FieldRefAccess<UIWindowLuLu, int>("clickNumCount");

    public static void Prefix(UIWindowLuLu __instance)
    {
        ref int clickNumCount = ref ClickNumCount(__instance);

        if (clickNumCount >= 1)
        {
            clickNumCount = 10;
        }
    }
}
