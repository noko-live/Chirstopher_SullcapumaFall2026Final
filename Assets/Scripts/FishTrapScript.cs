using UnityEngine;

public class FishTrapScript : MonoBehaviour, IInteractable
{
    public static FishTrapScript Instance;

    PlayerCarry_Script _PlayerCarry_Script;
    FishingGameScript _FishingGameScript;
    FishSpawn_Script _FishSpawnScript;
    AudioManager_Script _AudioManager_Script;
    BoatCrane_SoundsScript _BoatCrane_SoundsScript;
    [SerializeField] private Animator BoatCrane_Animator;



    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _FishingGameScript = FishingGameScript.Instance;
        _FishSpawnScript = FishSpawn_Script.Instance;
        _AudioManager_Script = AudioManager_Script.Instance;
        _BoatCrane_SoundsScript = BoatCrane_SoundsScript.Instance;
    }

    public void InteractLogic()
    {
        if(CanInteract())
        { 
            if (_FishingGameScript.GetCurrentCatch() != null)
            {
                _AudioManager_Script.StopBellSounds();
                _FishSpawnScript.ShowFish();
                _BoatCrane_SoundsScript.StopClipAtObject(this.gameObject);

                _FishingGameScript.ClearCurrentCatch();
            }
        }
    }

    public bool CanInteract()
    {
        if(_FishingGameScript.GetCurrentCatch() != null)
        {
            if(BoatCrane_Animator.GetBool("IsAboveBoat"))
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
