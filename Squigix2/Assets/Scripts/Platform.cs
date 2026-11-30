using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField]
    ExitPortal exitPortal;

    public void PlatformActionComplete()
    {
        exitPortal.FinalizeExit();
    }
}
