using BepInEx;
using ComplexLockPicking.Minigames;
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
    }
}