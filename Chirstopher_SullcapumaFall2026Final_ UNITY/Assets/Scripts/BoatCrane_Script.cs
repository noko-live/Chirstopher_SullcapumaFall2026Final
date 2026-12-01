using UnityEngine;

public class BoatCrane_Script : MonoBehaviour
{

    public Animator CraneAnimator;

    FishingGameScript _FishingGameScript;

    void Start()
    {
        _FishingGameScript = FishingGameScript.Instance;
    }

    public void StartFishSearch()
    {
        _FishingGameScript.SearchForFish();
    }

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

    public void SetIsInOcean()
    {
        CraneAnimator.SetBool("IsInOcean", true);
    }
    public void SetNOTInOcean()
    {
        CraneAnimator.SetBool("IsInOcean", false);
    }
    public void SetAboveOcean()
    {
        CraneAnimator.SetBool("IsAboveOcean", true);
    }
    public void SetNOTAboveOcean()
    {
        CraneAnimator.SetBool("IsAboveOcean", false);
    }

}
