using UnityEngine;

public class Bucket_Script : MonoBehaviour, IInteractable
{
    PlayerCarry_Script _PlayerCarry_Script;
    [SerializeField] private GhostPlacement_Script bucketGhost;


    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        bucketGhost.SetGhost(this.gameObject);
    }


    public void InteractLogic()
    {
        if (CanInteract())
        {

            if (_PlayerCarry_Script.IsHoldingObject())
            {
                if (_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
                {
                    //Add Mulch
                }
            }
            else
            {
                _PlayerCarry_Script.CarryObject(gameObject);
                bucketGhost.Show();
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
