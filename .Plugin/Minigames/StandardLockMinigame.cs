using System.Collections.Generic;
using ComplexLockPicking.Components;
using ComplexLockPicking.Patches;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = System.Random;

namespace ComplexLockPicking.Minigames;

public class StandardLockMinigame([CanBeNull] BuildingEntity container) : Minigame
{
    // TODO: make not const
    private const int DebugNumChambers = 3;

    private const float LockTurnSpeed = 1;
    private const float LockResetSpeed = 0.1f;

    private readonly BuildingEntity _container = container;
    private Vector2? _clickPosition;
    private bool _hasLockPick;
    private KeyCode _leftKeybind;
    private StandardLock _lock;
    private Bounds _lockBodyBounds;
    private readonly List<Transform> _pins = new(DebugNumChambers);
    private KeyCode _rightKeybind;
    private float _turnProgress;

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
        var pinWidth =
            RectTransformUtility.CalculateRelativeRectTransformBounds(game.minigameScreen, templateChamber).size.x;
        var gap = (_lockBodyBounds.size.x - DebugNumChambers * pinWidth) / (DebugNumChambers + 1);

        for (var i = 0; i < DebugNumChambers; i++)
        {
            var chamber = Object.Instantiate(templateChamber, game.spawnedMiniGame).GetComponent<RectTransform>();
            chamber.localPosition = new Vector3(
                _lockBodyBounds.min.x + gap + i * (pinWidth + gap),
                _lockBodyBounds.center.y,
                chamber.localPosition.z
            );
            _pins[i] = chamber.GetChild(0);
        }

        _pins.Shuffle(new Random().Next(int.MinValue, int.MaxValue));
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
        if (game.handStartedClicking)
            _clickPosition = game.handPos;
        else if (game.handStoppedClicking) _clickPosition = null;

        UpdateKeyholeRotation();
    }

    private void UpdateKeyholeRotation()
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
        game.handPos.y = _lockBodyBounds.center.y;
        game.handPos.x = Mathf.Clamp(game.handPos.x, _lockBodyBounds.min.x, _lockBodyBounds.max.x);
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