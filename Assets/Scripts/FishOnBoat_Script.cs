using UnityEngine;

public class FishOnBoat_Script : MonoBehaviour, IInteractable
{
    PlayerHandling_Script _PlayerHandling_Script;


    void Start()
    {
        _PlayerHandling_Script = PlayerHandling_Script.Instance;
    }

    public void InteractLogic()
    {
        _PlayerHandling_Script.CarryObject(gameObject);
    }
}
