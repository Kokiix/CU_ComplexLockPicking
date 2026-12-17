using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ComplexLockPicking.Components
{
    public class StandardLock : MonoBehaviour
    {
        [SerializeField] private RectTransform keyHole;
        [SerializeField] internal RectTransform lockBody;
        [SerializeField] private Transform tensionHand;
    }

}
