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
    private const int TempNumChambers = 3;
    private const float LockTurnSpeed = 50f;
    private const float LockResetSpeed = 5f;
    private const float DefaultPinSpeed = 120f;
    private const float SpaceBetweenKeyAndDriverPin = 0.01f;
    private const float MaxTensionHandAngle = 30f;

    private readonly HashSet<Transform> _boundChambers = [];
    private readonly BuildingEntity _container = container;
    private readonly List<int> _cwPinOrdering = new(TempNumChambers); // TODO: link ordering to container
    private readonly List<Transform> _fallingPins = [];
    private readonly List<Transform> _pinChambers = new(TempNumChambers);
    private Vector2? _clickPosition;
    private bool _hasLockPick;
    private float _keyholeAngle;
    private KeyCode _leftKeybind;
    private Transform _liftedPin;
    private StandardLock _lock;
    private Bounds _lockBodyBounds;
    private Vector3 _origPinPos;
    private int _pinProgress;
    private float _pinWidth;
    private KeyCode _rightKeybind;
    private float _tensionHandAngle = -45f;

    private Transform BindingPin
    {
        get
        {
            int directionBasedProgress;
            if (_tensionHandAngle + 45 > 0)
                directionBasedProgress = _pinProgress;
            else
                directionBasedProgress = TempNumChambers - _pinProgress - 1;
            return _pinChambers[_cwPinOrdering[directionBasedProgress]].GetChild(0);
        }
    }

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
        var gap = (_lockBodyBounds.size.x - TempNumChambers * _pinWidth) / (TempNumChambers + 1);

        for (var i = 0; i < TempNumChambers; i++)
        {
            var chamber = Object.Instantiate(templateChamber, game.spawnedMiniGame).GetComponent<RectTransform>();
            chamber.localPosition = new Vector3(
                _lockBodyBounds.min.x + gap + i * (_pinWidth + gap),
                _lockBodyBounds.center.y + _lockBodyBounds.size.y / 2, // TODO: fix gap/scaling
                chamber.localPosition.z
            );

            var bothPins = chamber.GetChild(0);
            var keyPin = (RectTransform)bothPins.GetChild(0);
            var driverPin = (RectTransform)bothPins.GetChild(1);
            var splitPoint = Random.Range(-0.45f, -0.1f);
            keyPin.anchorMax = new Vector2(0.8f, splitPoint - SpaceBetweenKeyAndDriverPin);
            driverPin.anchorMin = new Vector2(0.2f, splitPoint + SpaceBetweenKeyAndDriverPin);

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
            _liftedPin = _pinChambers.FirstOrDefault(chamber =>
                _clickPosition?.x > chamber.localPosition.x
                && _clickPosition?.x < chamber.localPosition.x + _pinWidth
                && !_boundChambers.Contains(chamber))?.GetChild(0);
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
                if (pin.localPosition.y <= _origPinPos.y)
                {
                    pin.localPosition = _origPinPos;
                    _fallingPins.Remove(pin);
                }
            }
    }

    private void MovePin(Transform pin, int direction)
    {
        var prevPos = pin.localPosition.y;
        var frictionCoeff = 1f;
        if (BindingPin == pin)
            frictionCoeff = 1 - Mathf.Abs(_tensionHandAngle + 45) / MaxTensionHandAngle;
        pin.localPosition += direction * frictionCoeff * Time.deltaTime * new Vector3(0, DefaultPinSpeed, 0);

        var pinSplitPoint = -1 * pin.GetChild(0).localPosition.y;
        if (pin == BindingPin &&
            frictionCoeff <= 0.25f &&
            ((prevPos < pinSplitPoint && pin.localPosition.y > pinSplitPoint) ||
             (prevPos > pinSplitPoint && pin.localPosition.y < pinSplitPoint)))
        {
            _fallingPins.Remove(pin);
            _liftedPin = null;
            _boundChambers.Add(pin.parent);
            _pinProgress++;
        }
    }

    private void UpdateKeyholeRotation()
    {
        var turnDirection = 0;
        if (Input.GetKey(_rightKeybind)) turnDirection = -1;
        else if (Input.GetKey(_leftKeybind)) turnDirection = 1;

        if (turnDirection != 0)
        {
            _keyholeAngle += turnDirection * Time.deltaTime * LockTurnSpeed;
            _tensionHandAngle += turnDirection * Time.deltaTime * LockTurnSpeed;
        }
        else if (!_hasLockPick)
        {
            _tensionHandAngle =
                Mathf.MoveTowards(_tensionHandAngle, -45f,
                    Time.deltaTime * LockResetSpeed);
            if (Mathf.Abs(_tensionHandAngle + 45) <= Mathf.Abs(_keyholeAngle))
            {
                _keyholeAngle =
                    Mathf.MoveTowards(_keyholeAngle, 0f,
                        Time.deltaTime * LockResetSpeed);
                if (Mathf.Abs(_keyholeAngle) < _pinProgress * 4 + 4 && _pinProgress >= 1)
                {
                    _pinProgress--;
                    _boundChambers.Remove(BindingPin.parent);
                    _fallingPins.Add(BindingPin);
                }
            }
        }

        if (Mathf.Abs(_keyholeAngle) > _pinProgress * 4 + 4)
            _keyholeAngle = (_pinProgress * 4 + 4) * Math.Sign(_keyholeAngle);
        if (Mathf.Abs(_tensionHandAngle + 45) > MaxTensionHandAngle)
            _tensionHandAngle = -45f + MaxTensionHandAngle * (_tensionHandAngle > -45 ? 1 : -1);
        if (Mathf.Abs(_keyholeAngle) >= 180f)
        {
            _container?.health = 0f;
            game.EndMinigame();
            Sound.Play("unlock", game.body.transform.position, true, false);
        }

        _lock.tensionHand.eulerAngles = new Vector3(0f, 0f, _tensionHandAngle);
        _lock.keyHole.eulerAngles = new Vector3(0f, 0f, _keyholeAngle);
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