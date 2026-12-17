using System.Collections.Generic;
using ComplexLockPicking.Components;
using ComplexLockPicking.Patches;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ComplexLockPicking.Minigames;

public class StandardLockMinigame([CanBeNull] BuildingEntity container) : Minigame
{
    private readonly BuildingEntity _container = container;
    internal bool HasLockPick;
    private Vector2 _clickPosition;
    private bool _holdingClick;
    private StandardLock _lock;

    public override void Start()
    {
        HasLockPick = (bool)game.currentItem;
        game.CreateModdedScreen("StandardLock");
        _lock = game.spawnedMiniGame.GetComponent<StandardLock>();
        _lock.ParentMinigame = this;
    }

    public void End()
    {
        _container?.health = 0f;
        game.EndMinigame();
        Sound.Play("unlock", game.body.transform.position, true, false);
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
    }

    public override void PhysicsUpdate(float deltaTime)
    {
        game.handPos.y = _lock.LockY;
        game.handPos.x = Mathf.Clamp(game.handPos.x, _lock.LeftBound, _lock.RightBound);
        if (_holdingClick)
        {
            game.handVelocity = Vector2.zero;
            game.handPos = _clickPosition;
        }
    }

    public override HandSpriteType HandType()
    {
        return (HandSpriteType)(HasLockPick ? CustomHands.SinglePinPick : CustomHands.ClawPick);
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