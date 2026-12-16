using System.Collections.Generic;
using ComplexLockPicking.Patches;
using UnityEngine.EventSystems;

namespace ComplexLockPicking.Minigames;

public class StandardLock : Minigame
{
    public override void Start()
    {
        game.CreateModdedScreen("StandardLock");
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
    }

    public override HandSpriteType HandType()
    {
        return (HandSpriteType)CustomHands.VanillaPickUse;
    }

    public override float HandRotOffset()
    {
        return -90f;
    }

    public override string GuideLocaleString()
    {
        return "lockpickMinigameGuide";
    }

    public override bool NeedsItem()
    {
        return false;
    }
}