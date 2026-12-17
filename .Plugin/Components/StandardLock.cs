using ComplexLockPicking.Minigames;
using UnityEngine;

namespace ComplexLockPicking.Components;

public class StandardLock : MonoBehaviour
{
    private const float LockTurnSpeed = 1;

    private const float LockResetSlowness = 10f;

    // pivot of vanilla hand's Image is behind fingertip
    private const float HandTipOffsetX = 100f;

    [SerializeField] private RectTransform keyHole;
    [SerializeField] internal RectTransform lockBody;
    [SerializeField] private Transform tensionHand;

    internal float LeftBound;
    internal float LockY;
    internal StandardLockMinigame ParentMinigame;
    internal float RightBound;
    private Vector2 _anchorOffset;
    private float _turnProgress;

    private void Start()
    {
        var handRect = Minigame.game.handTransform;
        _anchorOffset = (Vector2)handRect.localPosition - handRect.anchoredPosition;

        var corners = new Vector3[4];
        lockBody.GetWorldCorners(corners);

        LeftBound = handRect.parent.InverseTransformPoint(corners[0]).x - _anchorOffset.x;
        RightBound = handRect.parent.InverseTransformPoint(corners[2]).x - _anchorOffset.x - HandTipOffsetX;
        LockY = handRect.parent.InverseTransformPoint(lockBody.position).y - _anchorOffset.y;
    }

    private void Update()
    {
        if (Minigame.game.handStartedClicking)
        {
        }

        HandleKeyholeRotation();
    }

    private void HandleKeyholeRotation()
    {
        var turnDirection = 0;
        if (Input.GetKey(KeyBinds.GetBind("right"))) turnDirection = -1;
        else if (Input.GetKey(KeyBinds.GetBind("left"))) turnDirection = 1;
        if (turnDirection != 0)
            _turnProgress += turnDirection * Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else if (!ParentMinigame.HasLockPick)
            _turnProgress =
                Mathf.MoveTowards(_turnProgress, 0f,
                    Time.deltaTime * Mathf.Clamp(2f - LockResetSlowness * 0.4f, 0.1f, 2f));

        tensionHand.eulerAngles = new Vector3(0f, 0f, _turnProgress * 180f);
        keyHole.eulerAngles = new Vector3(0f, 0f, _turnProgress * 180f);

        if (Mathf.Abs(_turnProgress) >= 1f) ParentMinigame.End();
    }
}