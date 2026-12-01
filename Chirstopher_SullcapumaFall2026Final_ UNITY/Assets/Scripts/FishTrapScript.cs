using UnityEngine;

public class FishTrapScript : MonoBehaviour, IInteractable
{
    PlayerCarry_Script _PlayerCarry_Script;
    FishingGameScript _FishingGameScript;
    FishSpawn_Script _FishSpawnScript;

    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _FishingGameScript = FishingGameScript.Instance;
        _FishSpawnScript = FishSpawn_Script.Instance;
    }

    public void InteractLogic()
    {
        if (!_FishSpawnScript.Check_IfFishOnTable())
        {
            if (_FishingGameScript.GetCurrentCatch() != null)
            {
                _FishSpawnScript.SpawnFish(_FishingGameScript.GetCurrentCatch());
                _FishingGameScript.ClearCurrentCatch();
            }
        }
    }


}
