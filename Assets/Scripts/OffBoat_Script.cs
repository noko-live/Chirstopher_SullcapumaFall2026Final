using UnityEngine;

public class OffBoat_Script : MonoBehaviour, IInteractable
{

    PlayerCarry_Script _PlayerCarry_Script;
    Mulch_Script _Mulch_Script;
    Bucket_Script _Bucket_Script;


    [SerializeField] private AudioClip splashSound;
    [SerializeField] private AudioSource offBoatAudioSource;

    void Start()
    {
        _Mulch_Script = Mulch_Script.Instance;
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _Bucket_Script = Bucket_Script.Instance;
    }

    public void InteractLogic()
    {
        if (CanInteract())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
            {
                //Dump mulch into ocean;
                Debug.Log("Mulch Dumped");
                _Bucket_Script.PlayMulchSound();
                _Mulch_Script.MulchToPool();
                //_Mulch_Script.EmptyMulch();

            }
                else if (_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
            {
                //Release Fish into ocean
                Destroy(_PlayerCarry_Script.GetHeldObject());
                PlaySoundEffect(offBoatAudioSource, .3f, splashSound);
                _PlayerCarry_Script.ClearCarryObject();
            }
        }
    }
    public bool CanInteract()
    {
        if (_PlayerCarry_Script.IsHoldingObject())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
            {
                if (_Mulch_Script.GetPoolTotal() >= 3)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if(_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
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
        if (CanInteract())
        {
            if(_PlayerCarry_Script.IsHoldingObject())
            {
                if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
                {
                    if (_Mulch_Script.GetPoolTotal() >= 3)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
                {
                    return true;
                }
            }
            else
            {
                return false;
            }    
        }
        {
            return false;

        }
    }
    public string HoverText()
    {
        if (_PlayerCarry_Script.IsHoldingObject())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
            {
                if (_Mulch_Script.GetPoolTotal() >= 3)
                {
                    return "Dump Mulch [Hold]";
                }
                else
                {
                    return "Not enough Mulch";
                }
            }
            else if (_PlayerCarry_Script.GetHeldObject().CompareTag("Fish"))
            {
                return "Release Fish";
            }
            else
            {
                return "";
            }
        }
        else
        {
            return "";
        }
       
    }
    public bool isHoldInteract()
    {
        if (_PlayerCarry_Script.IsHoldingObject())
        {
            if (_PlayerCarry_Script.GetHeldObject().CompareTag("Bucket"))
            {
                return true;
            }
            else
            {
                return false;

            }
        }
        else return false;
    }

    public float getHoldDuration() { return 5f; }

    public void PlaySoundEffect(AudioSource audioSouce, float vol, AudioClip clip)
    {
        if (clip != null)
        {
            audioSouce.spatialBlend = 1f;
            audioSouce.volume = vol;
            audioSouce.PlayOneShot(clip);
        }
    }

}
