using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public void FootstepEvent()
    {
        SFXPlayer.PlaySFX("Footstep");
    }
}
