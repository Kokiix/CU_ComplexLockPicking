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
    private StandardLock _lock;

    public override void Start()
    {
        HasLockPick = (bool)game.currentItem;
        game.CreateModdedScreen("StandardLock");
        _lock = game.spawnedMiniGame.GetComponent<StandardLock>();
        _lock.minigame = this;
    }

    public void End()
    {
        _container?.health = 0f;
        game.EndMinigame();
        Sound.Play("unlock", game.body.transform.position, true, false);
    }

    public override void Update(List<RaycastResult> uiCasts)
    {
    }

    public override void PhysicsUpdate(float deltaTime)
    {
        if (_lock.InsideLock)
        {
            game.handPos.y = _lock.lockBody.localPosition.y;
            game.handPos.x = Mathf.Max(game.handPos.x, _lock.LeftBound);
            game.handPos.x = Mathf.Min(game.handPos.x, _lock.RightBound);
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