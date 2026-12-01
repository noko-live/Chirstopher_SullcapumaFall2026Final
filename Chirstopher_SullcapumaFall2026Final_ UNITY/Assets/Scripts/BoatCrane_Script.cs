using UnityEngine;

public class BoatCrane_Script : MonoBehaviour
{

    public Animator CraneAnimator;

    public void SetCraneAboveBoat()
    {
        CraneAnimator.SetBool("IsAboveBoat", true);
    }
    public void SetCraneAboveOcean()
    {
        CraneAnimator.SetBool("IsAboveBoat", false);
    }

    public void SetInMotion()
    {
        CraneAnimator.SetBool("IsInMotion", true);
    }
    public void SetNOTInMotion()
    {
        CraneAnimator.SetBool("IsInMotion", false);
    }
}
