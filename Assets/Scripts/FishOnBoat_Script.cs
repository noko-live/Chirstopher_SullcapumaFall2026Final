using UnityEngine;

public class FishOnBoat_Script : MonoBehaviour, IInteractable
{
    PlayerInteract_Script _PlayerInteract_Script;
    PlayerCarry_Script _PlayerCarry_Script;
    FishClass FishInfo;

    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _PlayerInteract_Script = PlayerInteract_Script.Instance;
    }

    public void InteractLogic()
    {
        _PlayerCarry_Script.CarryObject(gameObject);
    }

    public void SetFishInformation(FishClass info)
    {
        FishInfo = info;
    }

    public FishClass GetFishInfo()
    {
        return FishInfo;
    }
}
