using UnityEngine;

public class FishTrapScript : MonoBehaviour, IInteractable
{
    PlayerHandling_Script playerHandling;
    FishingGameScript _FishingGameScript;

    void Start()
    {
        playerHandling = PlayerHandling_Script.Instance;
        _FishingGameScript = FishingGameScript.Instance;
    }

    public void InteractLogic()
    {
        _FishingGameScript.GetRandomFish();


        throw new System.NotImplementedException();
    }


}
