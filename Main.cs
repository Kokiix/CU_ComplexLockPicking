using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace ComplexLockPicking;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ComplexLockPickingPlugin : BaseUnityPlugin
{
    private readonly Harmony _harmony = new(MyPluginInfo.PLUGIN_GUID);

    private void Awake()
    {
        _harmony.PatchAll();
        Debug.LogError("hello world");
    }

    // Debug
    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.V))
    //     {
    //     }
    // }
}
