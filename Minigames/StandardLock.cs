using System.Collections.Generic;
using ComplexLockPicking.Patches;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ComplexLockPicking.Minigames;

public class StandardLock([CanBeNull] BuildingEntity container) : Minigame
{
    private const float LockTurnSpeed = 1;
    private const float LockResetSlowness = 10f;

    private readonly BuildingEntity _container = container;
    private readonly bool _insideLock = true; // debug
    private bool _hasLockPick;
    private Transform _leftBound;
    private float _lockProgress;
    private RectTransform _lockRect;
    private Transform _rightBound;
    private Transform _tensionHand;

    public override void Start()
    {
        game.CreateModdedScreen("StandardLock");
        _lockRect = game.spawnedMiniGame.GetChild(0).GetComponent<RectTransform>();
        _leftBound = game.spawnedMiniGame.GetChild(1);
        _rightBound = game.spawnedMiniGame.GetChild(2);
        _hasLockPick = (bool)game.currentItem;

        _tensionHand = Object.Instantiate(ComplexLockPickingPlugin.Bundle.LoadAsset<GameObject>("Hand"),
            game.spawnedMiniGame).transform;
        _tensionHand.position = _lockRect.position;
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
        HandleLockRotation();
    }

    // magic coefficients borrowed from vanilla code, might substitute for more meaningful numbers later
    private void HandleLockRotation()
    {
        var mult = 0;
        if (Input.GetKey(KeyBinds.GetBind("right"))) mult = -1;
        else if (Input.GetKey(KeyBinds.GetBind("left"))) mult = 1;
        if (mult != 0)
            _lockProgress += mult * Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else
            _lockProgress =
                Mathf.MoveTowards(_lockProgress, 0f,
                    Time.deltaTime * Mathf.Clamp(2f - LockResetSlowness * 0.4f, 0.1f, 2f));
        if (!_hasLockPick)
            _lockRect.eulerAngles = new Vector3(0f, 0f, _lockProgress * 180f);
        if (Mathf.Abs(_lockProgress) >= 1f)
        {
            _container?.health = 0f;
            game.EndMinigame();
            Sound.Play("unlock", game.body.transform.position, true, false);
        }
    }

    public override void PhysicsUpdate(float deltaTime)
    {
        if (_insideLock)
        {
            game.handPos.y = _leftBound.localPosition.y;
            game.handPos.x = Mathf.Max(game.handPos.x, _leftBound.localPosition.x);
            game.handPos.x = Mathf.Min(game.handPos.x, _rightBound.localPosition.x);
        }
    }

    public override HandSpriteType HandType()
    {
        return (HandSpriteType)(_hasLockPick ? CustomHands.ClawPick : CustomHands.SinglePinPick);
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