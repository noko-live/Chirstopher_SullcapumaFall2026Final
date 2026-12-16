using UnityEngine;

public class CraneButton_Script : MonoBehaviour, IInteractable
{
    public enum ButtonType
    {
        Hook_Return,
        Water_Line,
        Crane_Rotate

    }
    public ButtonType _buttonType;

    public Animator CraneAnimator;
    FishingGameScript _FishingGameScript;
    BoatCrane_SoundsScript _BoatCrane_SoundsScript;

    void Start()
    {
        _FishingGameScript = FishingGameScript.Instance;
        _BoatCrane_SoundsScript = BoatCrane_SoundsScript.Instance;
    }


    public void InteractLogic()
    {
        _BoatCrane_SoundsScript.Play_ButtonPress();

        switch (_buttonType)
        {
            case ButtonType.Hook_Return:
                if (!CraneAnimator.GetBool("IsInMotion") && !CraneAnimator.GetBool("IsInOcean"))
                {
                    CraneAnimator.SetTrigger("MoveHook");
                }
                break;
            case ButtonType.Water_Line:
                if (!CraneAnimator.GetBool("IsInMotion") && !CraneAnimator.GetBool("IsAboveBoat") && CraneAnimator.GetBool("IsAboveOcean"))
                {
                    CraneAnimator.SetTrigger("MoveLine");

                    if(CraneAnimator.GetBool("IsInOcean"))
                    {
                        _FishingGameScript.EndSearch();
                    }
                }
                break;
            case ButtonType.Crane_Rotate:
                if (!CraneAnimator.GetBool("IsInMotion") && !CraneAnimator.GetBool("IsInOcean"))
                {
                    CraneAnimator.SetTrigger("MoveBoat");
                }
                break;
        }

    }


    



}
