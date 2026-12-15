using UnityEngine;

public class Bucket_Script : MonoBehaviour, IInteractable
{
    PlayerCarry_Script _PlayerCarry_Script;
    [SerializeField] private GhostPlacement_Script bucketGhost;
    Mulch_Script _Mulch_Script;

    void Start()
    {
        if(_Mulch_Script == null)
        {
            _Mulch_Script = Mulch_Script.Instance;
        }

        if(_PlayerCarry_Script == null)
        {
           _PlayerCarry_Script = PlayerCarry_Script.Instance;
        }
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
                    _Mulch_Script.AddFishToMulch(_PlayerCarry_Script.GetHeldObject().GetComponent<FishOnBoat_Script>().GetFishInfo());
                    Destroy(_PlayerCarry_Script.GetHeldObject());
                    _PlayerCarry_Script.ClearCarryObject();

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
