using System;
using System.Collections.Generic;
using System.Linq;
using ComplexLockPicking.Components;
using ComplexLockPicking.Patches;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ComplexLockPicking.Minigames;

public class StandardLockMinigame([CanBeNull] BuildingEntity container) : Minigame
{
    // TODO: vary chamber # to match intended container difficulty
    private const int DebugNumChambers = 3;
    private const float LockTurnSpeed = 50f;
    private const float LockResetSpeed = 5f;
    private const float DefaultPinSpeed = 120f;
    private const float SpaceBetweenKeyAndDriverPin = 0.02f;
    private const float MaxKeyholeTurnProgress = 5f;
    private const float MaxTensionHandTurnProgress = 30f;
    private readonly BuildingEntity _container = container;

    private readonly List<int> _cwPinOrdering = new(DebugNumChambers); // TODO: link ordering to container
    private readonly List<Transform> _fallingPins = [];
    private readonly List<Transform> _pinChambers = new(DebugNumChambers);
    private readonly int _pinProgress = 0;
    private Vector2? _clickPosition;
    private bool _hasLockPick;
    private float _keyholeTurnProgress;
    private KeyCode _leftKeybind;
    private Transform _liftedPin;
    private StandardLock _lock;
    private Bounds _lockBodyBounds;
    private Vector3 _origPinPos;
    private float _pinWidth;
    private KeyCode _rightKeybind;
    private float _tHandRelativeTurnProgress;
    private float _tensionHandTurnProgress = -45f;

    public override void Start()
    {
        game.CreateModdedScreen("StandardLock");
        _lock = game.spawnedMiniGame.GetComponent<StandardLock>();
        _hasLockPick = (bool)game.currentItem;
        _leftKeybind = KeyBinds.GetBind("left");
        _rightKeybind = KeyBinds.GetBind("right");
        _lockBodyBounds =
            RectTransformUtility.CalculateRelativeRectTransformBounds(game.minigameScreen, _lock.lockBody);

        InitPinChambers();
    }

    private void InitPinChambers()
    {
        var templateChamber = ComplexLockPickingPlugin.Bundle.LoadAsset<GameObject>("PinChamber").transform;

        _pinWidth =
            RectTransformUtility.CalculateRelativeRectTransformBounds(game.minigameScreen, templateChamber).size.x;
        var gap = (_lockBodyBounds.size.x - DebugNumChambers * _pinWidth) / (DebugNumChambers + 1);

        for (var i = 0; i < DebugNumChambers; i++)
        {
            var chamber = Object.Instantiate(templateChamber, game.spawnedMiniGame).GetComponent<RectTransform>();
            chamber.localPosition = new Vector3(
                _lockBodyBounds.min.x + gap + i * (_pinWidth + gap),
                _lockBodyBounds.center.y + _lockBodyBounds.size.y / 2,
                chamber.localPosition.z
            );

            var keyPin = (RectTransform)chamber.GetChild(0).GetChild(0);
            var driverPin = (RectTransform)chamber.GetChild(0).GetChild(1);
            var splitPoint = Random.Range(-0.75f, -0.3f);
            keyPin.anchorMax = new Vector2(splitPoint - SpaceBetweenKeyAndDriverPin, 1);
            driverPin.anchorMin = new Vector2(splitPoint + SpaceBetweenKeyAndDriverPin, 0);

            _pinChambers.Add(chamber);
            _cwPinOrdering.Add(i);
        }

        _cwPinOrdering.Shuffle(Random.Range(int.MinValue, int.MaxValue));
        _origPinPos = _pinChambers[0].GetChild(0).localPosition;
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
        if (game.handStartedClicking)
        {
            _clickPosition = game.GetMousePos();
            _liftedPin = _pinChambers.FirstOrDefault(chamber => _clickPosition?.x > chamber.localPosition.x
                                                                && _clickPosition?.x <
                                                                chamber.localPosition.x + _pinWidth)?.GetChild(0);
            if (_liftedPin && _fallingPins.Contains(_liftedPin))
                _fallingPins.Remove(_liftedPin);
        }
        else if (game.handStoppedClicking)
        {
            if (_liftedPin)
                _fallingPins.Add(_liftedPin);
            _liftedPin = null;
            _clickPosition = null;
        }

        UpdateKeyholeRotation();

        if (_liftedPin != null) MovePin(_liftedPin, 1);
        if (_fallingPins.Count > 0)
            for (var i = _fallingPins.Count - 1; i >= 0; i--)
            {
                var pin = _fallingPins[i];
                MovePin(pin, -1);
                if (pin.localPosition.x <= _origPinPos.x)
                {
                    pin.localPosition = _origPinPos;
                    _fallingPins.Remove(pin);
                }
            }
    }

    private void MovePin(Transform pin, int direction)
    {
        var frictionCoeff = 1f;
        if (_pinChambers[_cwPinOrdering[_pinProgress]].GetChild(0) == pin) // TODO: order by turn direction
            frictionCoeff = 1 - _tHandRelativeTurnProgress / MaxTensionHandTurnProgress;
        pin.localPosition += direction * frictionCoeff * Time.deltaTime * new Vector3(DefaultPinSpeed, 0, 0);
    }

    private void UpdateKeyholeRotation()
    {
        var turnDirection = 0;
        if (Input.GetKey(_rightKeybind)) turnDirection = -1;
        else if (Input.GetKey(_leftKeybind)) turnDirection = 1;

        if (turnDirection != 0)
        {
            _keyholeTurnProgress += turnDirection * Time.deltaTime * LockTurnSpeed;
            _tensionHandTurnProgress += turnDirection * Time.deltaTime * LockTurnSpeed;
            _tHandRelativeTurnProgress = Mathf.Abs(Mathf.Abs(_tensionHandTurnProgress) - 45);
        }
        else if (!_hasLockPick)
        {
            _tensionHandTurnProgress =
                Mathf.MoveTowards(_tensionHandTurnProgress, -45f,
                    Time.deltaTime * LockResetSpeed);
            if (_tHandRelativeTurnProgress <= Mathf.Abs(_keyholeTurnProgress))
                _keyholeTurnProgress =
                    Mathf.MoveTowards(_keyholeTurnProgress, 0f,
                        Time.deltaTime * LockResetSpeed);
        }

        _lock.tensionHand.eulerAngles = new Vector3(0f, 0f, _tensionHandTurnProgress);
        _lock.keyHole.eulerAngles = new Vector3(0f, 0f, _keyholeTurnProgress);

        if (Mathf.Abs(_keyholeTurnProgress) > MaxKeyholeTurnProgress)
            _keyholeTurnProgress = MaxKeyholeTurnProgress * Math.Sign(_keyholeTurnProgress);
        if (_tHandRelativeTurnProgress > MaxTensionHandTurnProgress)
            _tensionHandTurnProgress = -45f + MaxTensionHandTurnProgress * (_tensionHandTurnProgress > -45 ? 1 : -1);
        if (Mathf.Abs(_keyholeTurnProgress) >= 180f)
        {
            _container?.health = 0f;
            game.EndMinigame();
            Sound.Play("unlock", game.body.transform.position, true, false);
        }
    }

    public override void PhysicsUpdate(float deltaTime)
    {
        game.handPos.y = _lockBodyBounds.center.y;
        game.handPos.x = Mathf.Clamp(game.handPos.x, _lockBodyBounds.min.x, _lockBodyBounds.max.x);
        if (_clickPosition != null) game.handPos = new Vector2(_clickPosition.Value.x, _lockBodyBounds.center.y);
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