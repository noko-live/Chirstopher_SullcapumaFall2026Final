using UnityEngine;

public class FishTrapScript : MonoBehaviour, IInteractable
{
    PlayerCarry_Script _PlayerCarry_Script;
    FishingGameScript _FishingGameScript;
    FishSpawn_Script _FishSpawnScript;
    AudioManager_Script _AudioManager_Script;

    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _FishingGameScript = FishingGameScript.Instance;
        _FishSpawnScript = FishSpawn_Script.Instance;
        _AudioManager_Script = AudioManager_Script.Instance;
    }

    public void InteractLogic()
    {
 
            if (_FishingGameScript.GetCurrentCatch() != null)
            {
                _AudioManager_Script.StopBellSounds();
                _FishSpawnScript.ShowFish();
                _FishingGameScript.ClearCurrentCatch();
            }
    }

    public bool CanInteract()
    {
        if(_FishingGameScript.GetCurrentCatch() != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool HasHoverText() 
    {
        if(CanInteract())
        {
            return true;
        }
        {
            return false;

        }
    }
    public string HoverText() { return "Open [Hold]"; }
    public bool isHoldInteract() { return true; }
    public float getHoldDuration() { return 2f; }
}
