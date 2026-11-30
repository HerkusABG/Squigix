using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField]
    ExitPortal exitPortal;

    public void LeverActionComplete()
    {
        exitPortal.PlatformExit();
    }

    public void PlayLeverSound()
    {
        SFXPlayer.PlaySFX("Lever");
    }
}
