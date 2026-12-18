using ComplexLockPicking.Minigames;
using UnityEngine;

namespace ComplexLockPicking;

public class KokiDebug : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            PlayerCamera.main.body.FindByIdThorough("lockpickingkit", out var pickingKit);
            MinigameBase.main.StartMinigame(
                new StandardLockMinigame(null),
                pickingKit
            );
        }
        // else if (Input.GetKeyDown(KeyCode.Alpha2))
        // {
        //     PlayerCamera.main.body.FindByIdThorough("lockpickingkit", out var pickingKit);
        //     MinigameBase.main.StartMinigame(
        //         new StandardLockMinigame(null),
        //         pickingKit
        //     );
        // }
    }
}