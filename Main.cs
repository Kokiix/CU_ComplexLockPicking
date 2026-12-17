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
    internal static bool ModDebugEnabled;
    private readonly Harmony _harmony = new(MyPluginInfo.PLUGIN_GUID);

    private void Awake()
    {
        _harmony.PatchAll();

        Bundle = AssetBundle.LoadFromFile(
            Path.Combine(
                Path.GetDirectoryName(Info.Location) ?? "",
                "complex_lock_picking_assets")
        );
        if (Bundle) return;

        Bundle = AssetBundle.LoadFromFile(
            Paths.PluginPath +
            @"dev\DEVELOPMENT-BUILD-Complex Lock Picking\complex_lock_picking_assets");
        if (Bundle) ModDebugEnabled = true;
        else OnDestroy();
    }

    // Debug
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            PlayerCamera.main.body.FindByIdThorough("lockpickingkit", out var pickingKit);
            MinigameBase.main.StartMinigame(
                new StandardLockMinigame(null),
                pickingKit
            );
        }
        // else if (Input.GetKeyDown(KeyCode.B))
        // {
        //     PlayerCamera.main.body.FindByIdThorough("lockpickingkit", out var pickingKit);
        //     MinigameBase.main.StartMinigame(
        //         new StandardLockMinigame(null),
        //         pickingKit
        //     );
        // }
    }

    private void OnDestroy()
    {
        _harmony.UnpatchSelf();
        Bundle?.Unload(true);
    }
}