using UnityEngine;

public class OffBoat_Script : MonoBehaviour, IInteractable
{

    PlayerCarry_Script _PlayerCarry_Script;


    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
    }

    public void InteractLogic()
    {
        if (CanInteract())
        {
            Debug.Log("Pour mulch");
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
