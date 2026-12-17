using System.Collections.Generic;
using ComplexLockPicking.Components;
using ComplexLockPicking.Patches;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ComplexLockPicking.Minigames;

public class StandardLockMinigame([CanBeNull] BuildingEntity container) : Minigame
{
    private const float LockTurnSpeed = 1;

    private const float LockResetSlowness = 10f;

    // pivot of vanilla hand's Image is behind fingertip
    private const float HandTipOffsetX = 100f;

    private readonly BuildingEntity _container = container;
    private Vector2 _anchorOffset;
    private Vector2 _clickPosition;
    private bool _hasLockPick;
    private bool _holdingClick;
    private float _leftBound;
    private KeyCode _leftKeybind;
    private StandardLock _lock;
    private float _lockY;
    private float _rightBound;

    private KeyCode _rightKeybind;
    private float _turnProgress;

    public override void Start()
    {
        _hasLockPick = (bool)game.currentItem;
        game.CreateModdedScreen("StandardLock");
        _lock = game.spawnedMiniGame.GetComponent<StandardLock>();

        _rightKeybind = KeyBinds.GetBind("right");
        _leftKeybind = KeyBinds.GetBind("left");
        GetHandBounds();
    }

    private void GetHandBounds()
    {
        var handRect = game.handTransform;
        _anchorOffset = (Vector2)handRect.localPosition - handRect.anchoredPosition;

        var corners = new Vector3[4];
        _lock.lockBody.GetWorldCorners(corners);

        _leftBound = handRect.parent.InverseTransformPoint(corners[0]).x - _anchorOffset.x;
        _rightBound = handRect.parent.InverseTransformPoint(corners[2]).x - _anchorOffset.x - HandTipOffsetX;
        _lockY = handRect.parent.InverseTransformPoint(_lock.lockBody.position).y - _anchorOffset.y;
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
        if (game.handStartedClicking)
        {
            _clickPosition = game.handPos;
            _holdingClick = true;
        }
        else if (game.handStoppedClicking)
        {
            _holdingClick = false;
        }

        var turnDirection = 0;
        if (Input.GetKey(_rightKeybind)) turnDirection = -1;
        else if (Input.GetKey(_leftKeybind)) turnDirection = 1;
        if (turnDirection != 0)
            _turnProgress += turnDirection * Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else if (!_hasLockPick)
            _turnProgress =
                Mathf.MoveTowards(_turnProgress, 0f,
                    Time.deltaTime * Mathf.Clamp(2f - LockResetSlowness * 0.4f, 0.1f, 2f));

        _lock.tensionHand.eulerAngles = new Vector3(0f, 0f, _turnProgress * 180f);
        _lock.keyHole.eulerAngles = new Vector3(0f, 0f, _turnProgress * 180f);

        if (Mathf.Abs(_turnProgress) >= 1f)
        {
            _container?.health = 0f;
            game.EndMinigame();
            Sound.Play("unlock", game.body.transform.position, true, false);
        }
    }

    public override void PhysicsUpdate(float deltaTime)
    {
        game.handPos.y = _lockY;
        game.handPos.x = Mathf.Clamp(game.handPos.x, _leftBound, _rightBound);
        if (_holdingClick)
        {
            game.handVelocity = Vector2.zero;
            game.handPos = _clickPosition;
        }
    }

    public override HandSpriteType HandType()
    {
        return (HandSpriteType)(_hasLockPick ? CustomHands.SinglePinPick : CustomHands.ClawPick);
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