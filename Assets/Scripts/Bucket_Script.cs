using UnityEngine;

public class Bucket_Script : MonoBehaviour, IInteractable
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
            _PlayerCarry_Script.CarryObject(gameObject);

            if(_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
            {
                //Add Mulch
            }
        }
        

    }


    public bool CanInteract()
    {
        if (_PlayerCarry_Script.IsHoldingObject())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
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
            return true;
        }
    }
}
