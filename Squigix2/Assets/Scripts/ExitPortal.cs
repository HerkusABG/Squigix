using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitPortal : InitComponent
{
    [SerializeField]
    LevelEnd levelEnd;

    [SerializeField]
    Animator PlatformAnimator;

    [SerializeField]
    Animator HandleAnimator;
    public void UniqueInitialize()
    {
        ObjectList.exitPortal = this;
    }

    public void LeverExit()
    {
        HandleAnimator.SetBool("levelComplete", true);
        //PlatformAnimator.SetBool("levelComplete", true);
        //levelEnd.LoadLevelEnd();
        //SceneTracker.EndOfDemo();
    }

    public void PlatformExit()
    {
        PlatformAnimator.SetBool("levelComplete", true);
    }

    public void FinalizeExit()
    {
        levelEnd.LoadLevelEnd();
    }


}
