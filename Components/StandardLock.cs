using ComplexLockPicking.Minigames;
using UnityEngine;

namespace ComplexLockPicking.Components;

public class StandardLock : MonoBehaviour
{
    private const float LockTurnSpeed = 1;
    private const float LockResetSlowness = 10f;
    [SerializeField] private RectTransform keyHole;
    [SerializeField] internal RectTransform lockBody;
    [SerializeField] private Transform tensionHand;

    internal float LeftBound;
    internal StandardLockMinigame Minigame;
    internal float RightBound;
    private float _turnProgress;

    private void Start()
    {
        LeftBound = lockBody.localPosition.x - lockBody.rect.width / 2;
        RightBound = lockBody.localPosition.x + lockBody.rect.width / 2;
    }

    private void Update()
    {
        var turnDirection = 0;
        if (Input.GetKey(KeyBinds.GetBind("right"))) turnDirection = -1;
        else if (Input.GetKey(KeyBinds.GetBind("left"))) turnDirection = 1;
        if (turnDirection != 0)
            _turnProgress += turnDirection * Time.deltaTime * (0.66f + LockTurnSpeed * 0.065f);
        else if (!Minigame.HasLockPick)
            _turnProgress =
                Mathf.MoveTowards(_turnProgress, 0f,
                    Time.deltaTime * Mathf.Clamp(2f - LockResetSlowness * 0.4f, 0.1f, 2f));

        tensionHand.eulerAngles = new Vector3(0f, 0f, _turnProgress * 180f);
        keyHole.eulerAngles = new Vector3(0f, 0f, _turnProgress * 180f);

        if (Mathf.Abs(_turnProgress) >= 1f) Minigame.End();
    }
}