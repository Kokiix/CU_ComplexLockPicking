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

    // TODO: make not const
    private const int DebugNumChambers = 3;

    private const float LockResetSpeed = 0.1f;

    // pivot of vanilla hand's Image is behind fingertip
    private const float HandTipOffsetX = 100f;
    private readonly BuildingEntity _container = container;
    private Vector2 _anchorOffset;
    private Vector2? _clickPosition;
    private float _handMaxX;
    private float _handMinX;
    private float _handY;
    private bool _hasLockPick;
    private KeyCode _leftKeybind;
    private StandardLock _lock;
    private List<Transform> _pins = new(DebugNumChambers);
    private KeyCode _rightKeybind;
    private float _turnProgress;

    public override void Start()
    {
        game.CreateModdedScreen("StandardLock");
        _lock = game.spawnedMiniGame.GetComponent<StandardLock>();
        _hasLockPick = (bool)game.currentItem;
        _leftKeybind = KeyBinds.GetBind("left");
        _rightKeybind = KeyBinds.GetBind("right");

        GetHandBounds();
        GeneratePinChambers();
    }

    private void GeneratePinChambers()
    {
        var corners = new Vector3[4];
        _lock.lockBody.GetWorldCorners(corners);
        // var minLocal = game.spawnedMiniGame.InverseTransformPoint(corners[0]);
        // var maxLocal = game.spawnedMiniGame.InverseTransformPoint(corners[2]);

        var minX = _handMinX;
        var maxX = _handMaxX + HandTipOffsetX;
        var lockWidth = maxX - minX;
        var lockCenterY = _handY;

        var templateChamber = ComplexLockPickingPlugin.Bundle.LoadAsset<GameObject>("PinChamber");
        templateChamber.GetComponent<RectTransform>().GetWorldCorners(corners);
        var pinWidth = game.spawnedMiniGame.InverseTransformPoint(corners[2]).x
                       - game.spawnedMiniGame.InverseTransformPoint(corners[0]).x;
        var gap = (lockWidth - DebugNumChambers * pinWidth) / (DebugNumChambers + 1);

        for (var i = 0; i < DebugNumChambers; i++)
        {
            var chamber = Object.Instantiate(templateChamber, game.spawnedMiniGame).GetComponent<RectTransform>();

            var leftEdgeX = minX + gap + i * (pinWidth + gap);
            var posX = leftEdgeX + pinWidth * chamber.pivot.x;

            var localPos = chamber.localPosition;
            localPos.x = posX;
            localPos.y = lockCenterY;
            chamber.localPosition = localPos;
        }
    }

    private void GetHandBounds()
    {
        var handRect = game.handTransform;
        _anchorOffset = (Vector2)handRect.localPosition - handRect.anchoredPosition;

        var corners = new Vector3[4];
        _lock.lockBody.GetWorldCorners(corners);

        _handMinX = handRect.parent.InverseTransformPoint(corners[0]).x - _anchorOffset.x;
        _handMaxX = handRect.parent.InverseTransformPoint(corners[2]).x - _anchorOffset.x - HandTipOffsetX;
        _handY = handRect.parent.InverseTransformPoint(_lock.lockBody.position).y - _anchorOffset.y;
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
        if (game.handStartedClicking)
            _clickPosition = game.handPos;
        else if (game.handStoppedClicking) _clickPosition = null;

        HandleKeyholeRotation();
    }

    private void HandleKeyholeRotation()
    {
        var turnDirection = 0;
        if (Input.GetKey(_rightKeybind)) turnDirection = -1;
        else if (Input.GetKey(_leftKeybind)) turnDirection = 1;

        if (turnDirection != 0)
            _turnProgress += turnDirection * Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else if (!_hasLockPick)
            _turnProgress =
                Mathf.MoveTowards(_turnProgress, 0f,
                    Time.deltaTime * LockResetSpeed);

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
        game.handPos.y = _handY;
        game.handPos.x = Mathf.Clamp(game.handPos.x, _handMinX, _handMaxX);
        if (_clickPosition != null)
        {
            game.handVelocity = Vector2.zero;
            game.handPos = _clickPosition.Value;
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