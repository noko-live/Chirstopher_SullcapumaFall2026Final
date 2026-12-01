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

    public void InteractLogic()
    {
        switch (_buttonType)
        {
            case ButtonType.Hook_Return:
                if (!CraneAnimator.GetBool("IsInMotion"))
                {
                    CraneAnimator.SetTrigger("MoveHook");
                }
                break;
            case ButtonType.Water_Line:
                if (!CraneAnimator.GetBool("IsInMotion"))
                {
                    CraneAnimator.SetTrigger("MoveLine");
                }
                break;
            case ButtonType.Crane_Rotate:
                if (!CraneAnimator.GetBool("IsInMotion"))
                {
                    CraneAnimator.SetTrigger("MoveBoat");
                }
                break;
        }

    }


    



}
