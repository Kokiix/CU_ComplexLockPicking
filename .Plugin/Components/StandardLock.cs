using UnityEngine;

namespace ComplexLockPicking.Components;

public class StandardLock : MonoBehaviour
{
    [SerializeField] internal RectTransform keyHole;
    [SerializeField] internal RectTransform lockBody;
    [SerializeField] internal Transform tensionHand;
}
