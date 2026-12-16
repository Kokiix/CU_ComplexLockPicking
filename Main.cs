using System.IO;
using BepInEx;
using ComplexLockPicking.Minigames;
using HarmonyLib;
using UnityEngine;

namespace ComplexLockPicking;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ComplexLockPickingPlugin : BaseUnityPlugin
{
    internal static AssetBundle Bundle;
    private readonly Harmony _harmony = new(MyPluginInfo.PLUGIN_GUID);

    private void Awake()
    {
        _harmony.PatchAll();

        Bundle = AssetBundle.LoadFromFile(
            Path.Combine(
                Path.GetDirectoryName(Info.Location) ?? "",
                "complex_lock_picking_assets")
        ) ?? AssetBundle.LoadFromFile(
            Paths.PluginPath +
            "dev\\DEVELOPMENT-BUILD-Complex Lock Picking\\complex_lock_picking_assets");
    }

    // Debug
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
            MinigameBase.main.StartMinigame(
                new StandardLock(),
                null
            );
    }

    private void OnDestroy()
    {
        _harmony.UnpatchSelf();
        if (Bundle)
            Bundle.Unload(true);
    }
}