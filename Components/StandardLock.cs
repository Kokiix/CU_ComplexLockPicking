using ComplexLockPicking.Minigames;
using UnityEngine;

namespace ComplexLockPicking.Components;

public class StandardLock : MonoBehaviour
{
    private const float LockTurnSpeed = 1;
    private const float LockResetSlowness = 10f;
    [SerializeField] private RectTransform keyHole;
    [SerializeField] internal RectTransform lockBody;

    internal readonly bool InsideLock = true; // debug
    internal float LeftBound;
    internal float RightBound;
    private float _lockProgress;
    private Transform _tensionHand;
    internal StandardLockMinigame minigame;

    private void Start()
    {
        LeftBound = lockBody.localPosition.x - lockBody.rect.width / 2;
        RightBound = lockBody.localPosition.x + lockBody.rect.width / 2;

        // TODO: put tension hand into prefab
    }

    private void Update()
    {
        var lockTurnDirection = 0;
        if (Input.GetKey(KeyBinds.GetBind("right"))) lockTurnDirection = -1;
        else if (Input.GetKey(KeyBinds.GetBind("left"))) lockTurnDirection = 1;
        if (lockTurnDirection != 0)
            _lockProgress += lockTurnDirection * Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else if (!minigame.HasLockPick)
            _lockProgress =
                Mathf.MoveTowards(_lockProgress, 0f,
                    Time.deltaTime * Mathf.Clamp(2f - LockResetSlowness * 0.4f, 0.1f, 2f));

        keyHole.eulerAngles = new Vector3(0f, 0f, _lockProgress * 180f);
        if (Mathf.Abs(_lockProgress) >= 1f) minigame.End();
    }
}