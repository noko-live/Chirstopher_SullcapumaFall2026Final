using UnityEngine;

public class OffBoat_Script : MonoBehaviour, IInteractable
{

    PlayerCarry_Script _PlayerCarry_Script;
    Mulch_Script _Mulch_Script;

    void Start()
    {
        _Mulch_Script = Mulch_Script.Instance;
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
    }

    public void InteractLogic()
    {
        if (CanInteract())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
            {
                _Mulch_Script.EmptyMulch();

            }
        }
    }
    public bool CanInteract()
    {
        if (_PlayerCarry_Script.IsHoldingObject())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

}
