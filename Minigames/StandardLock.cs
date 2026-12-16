using System.Collections.Generic;
using ComplexLockPicking.Patches;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ComplexLockPicking.Minigames;

public class StandardLock : Minigame
{
    private const float LockTurnSpeed = 1;
    private float _lockProgress;
    private RectTransform _lockRect;

    public override void Start()
    {
        game.CreateModdedScreen("StandardLock");
        _lockRect = game.spawnedMiniGame.GetChild(0).GetComponent<RectTransform>();
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
        HandleLockRotation();
    }

    private void HandleLockRotation()
    {
        if (Input.GetKey(KeyBinds.GetBind("right")))
            _lockProgress -= Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else if (Input.GetKey(KeyBinds.GetBind("left")))
            _lockProgress += Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else
            _lockProgress =
                Mathf.MoveTowards(_lockProgress, 0f, Time.deltaTime * Mathf.Clamp(2f - LockTurnSpeed * 0.4f, 0.1f, 2f));

        _lockRect.eulerAngles = new Vector3(0f, 0f, _lockProgress * 180f);
    }

    public override HandSpriteType HandType()
    {
        return (HandSpriteType)CustomHands.VanillaPickUse;
    }

    public override float HandRotOffset()
    {
        return -115;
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