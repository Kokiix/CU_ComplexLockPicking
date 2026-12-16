using UnityEngine;

namespace ComplexLockPicking.Patches;

// not really a patch but shhh
public static class MinigameBaseExtension
{
    public static void CreateModdedScreen(this MinigameBase minigame, string assetName)
    {
        var go = (GameObject)ComplexLockPickingPlugin.Bundle.LoadAsset(assetName);
        go = Object.Instantiate(go, minigame.minigameScreen);
        go.transform.SetSiblingIndex(0);
        minigame.spawnedMiniGame = go.transform;
    }
}