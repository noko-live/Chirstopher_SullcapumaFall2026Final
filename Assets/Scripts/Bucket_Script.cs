using UnityEngine;

public class Bucket_Script : MonoBehaviour, IInteractable
{
    public static Bucket_Script Instance;

    PlayerCarry_Script _PlayerCarry_Script;
    [SerializeField] private GhostPlacement_Script bucketGhost;
    Mulch_Script _Mulch_Script;
    [SerializeField] private AudioSource BucketAudioSource;
    [SerializeField] private AudioClip BucketSound;
    [SerializeField] private AudioClip mulchSound;


    void Awake()
    {
        Instance = this;
    }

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
                    PlaySoundEffect(BucketAudioSource, .3f, mulchSound);
                    Destroy(_PlayerCarry_Script.GetHeldObject());
                    _PlayerCarry_Script.ClearCarryObject();

                }
            }
            else
            {
                _PlayerCarry_Script.CarryObject(gameObject);
                PlaySoundEffect(BucketAudioSource, .3f, BucketSound);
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


    public bool HasHoverText() { return true; }

    public string HoverText()
    {
        int mulchNum = 0;

        if(_Mulch_Script.GetPoolTotal() != 0)
        {
            mulchNum = _Mulch_Script.GetPoolTotal();
        }


            return mulchNum.ToString() + "/3";
    }


    public void PlaySoundEffect(AudioSource audioSouce, float vol, AudioClip clip)
    {
        if (clip != null)
        {
            audioSouce.spatialBlend = 1f;
            audioSouce.volume = vol;
            audioSouce.PlayOneShot(clip);
        }
    }

    public void PlayMulchSound()
    {
        PlaySoundEffect(BucketAudioSource, .3f, mulchSound);
    }

}
