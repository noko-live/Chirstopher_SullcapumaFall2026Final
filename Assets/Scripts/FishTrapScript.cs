using UnityEngine;

public class FishTrapScript : MonoBehaviour, IInteractable
{
    PlayerHandling_Script playerHandling;
    FishingGameScript _FishingGameScript;
    FishSpawn_Script _FishSpawnScript;

    void Start()
    {
        playerHandling = PlayerHandling_Script.Instance;
        _FishingGameScript = FishingGameScript.Instance;
        _FishSpawnScript = FishSpawn_Script.Instance;
    }

    public void InteractLogic()
    {
        if (!_FishSpawnScript.Check_IfFishOnTable())
        {
            _FishSpawnScript.SpawnFish(_FishingGameScript.GetCurrentCatch());
            _FishingGameScript.ClearCurrentCatch();
        }
    }


}
