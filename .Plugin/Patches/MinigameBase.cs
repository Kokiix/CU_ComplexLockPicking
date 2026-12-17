using HarmonyLib;
using UnityEngine;

namespace ComplexLockPicking.Patches;

// not really a patch but shhh
public static class CreateMinigameScreenExtension
{
    public static void CreateModdedScreen(this MinigameBase minigame, string assetName)
    {
        var go = ComplexLockPickingPlugin.Bundle.LoadAsset<GameObject>(assetName);
        go = Object.Instantiate(go, minigame.minigameScreen);
        go.transform.SetSiblingIndex(0);
        minigame.spawnedMiniGame = go.transform;
    }
}

[HarmonyPatch(typeof(MinigameBase), "UpdateHandSprite")]
public static class CreatedModdedHands
{
    public static void Postfix(MinigameBase __instance)
    {
        // don't create modded hand if player is amputee
        if (__instance.handSprite.sprite == __instance.handSprites[10]) return;

        var spriteName = __instance.currentMinigame.HandType() switch
        {
            (Minigame.HandSpriteType)CustomHands.SinglePinPick => "SinglePinPick",
            (Minigame.HandSpriteType)CustomHands.ClawPick => "ClawPick",
            _ => ""
        };
        if (spriteName.Length == 0) return;
        __instance.handSprite.sprite = ComplexLockPickingPlugin.Bundle.LoadAsset<Sprite>(spriteName);
    }
}