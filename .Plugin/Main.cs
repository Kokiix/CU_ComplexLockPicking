using System;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace ComplexLockPicking;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ComplexLockPickingPlugin : BaseUnityPlugin
{
    internal static AssetBundle Bundle;
    private readonly Harmony _harmony = new(MyPluginInfo.PLUGIN_GUID);
    private KokiDebug _kokiDebugComponent;

    private void Awake()
    {
        Bundle = AssetBundle.LoadFromFile(
            Path.Combine(
                Path.GetDirectoryName(Info.Location) ?? "",
                "complex_lock_picking_assets")
        );
        if (!Bundle)
        {
            Logger.LogError("AssetBundle failed to load! Shutting down mod");
            return;
        }

        _harmony.PatchAll();

        if (Environment.CommandLine.Contains("--koki-debug"))
            _kokiDebugComponent = gameObject.AddComponent<KokiDebug>();
    }

    private void OnDestroy()
    {
        Destroy(_kokiDebugComponent);
        _harmony.UnpatchSelf();
        Bundle.Unload(true);
    }
}