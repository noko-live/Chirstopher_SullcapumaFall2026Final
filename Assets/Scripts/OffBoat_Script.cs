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
        throw new System.NotImplementedException();
    }


    // Finish script

    bool CanInteract()
    {
        if(_PlayerCarry_Script.GetHeldObject().)
        return false;


    }
}
