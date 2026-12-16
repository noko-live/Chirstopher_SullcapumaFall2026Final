using UnityEngine;

public class BoatCrane_SoundsScript : MonoBehaviour
{
    public static BoatCrane_SoundsScript Instance;
    FishingGameScript _FishingGameScript;

    [Header("BoatObjects")]
    [SerializeField] private GameObject trap;
    [SerializeField] private GameObject hookLine;
    [SerializeField] private GameObject craneMover;
    [SerializeField] private GameObject craneBase;
    [SerializeField] private GameObject craneRotater;
    [SerializeField] private GameObject remote;



    [Header("Sound Effects")]
    [SerializeField] private AudioClip HookDescending;
    [SerializeField] private AudioClip TrapWater_Descend;
    [SerializeField] private AudioClip TrapWater_Ascend;
    [SerializeField] private AudioClip Crane_PullAcrossTrap;
    [SerializeField] private AudioClip Crane_Spin;
    [SerializeField] private AudioClip Trap_Shake;
    [SerializeField] private AudioClip ButtonPress;


    private void Start()
    {
        Instance = this;
        _FishingGameScript = FishingGameScript.Instance;
    }


    public void Play_HookDescend() { PlaySoundAtObject(craneMover, HookDescending, 0.5f); }
    public void Play_TrapWater_Descend() { PlaySoundAtObject(hookLine, TrapWater_Descend, 0.5f); }
    public void Play_TrapWater_Ascend() { PlaySoundAtObject(hookLine, TrapWater_Ascend, 0.3f); }
    public void Play_Crane_PullAcrossTrap() { PlaySoundAtObject(craneRotater, Crane_PullAcrossTrap, 0.5f); }
    public void Play_Crane_Spin() { PlaySoundAtObject(craneBase, Crane_Spin, 0.5f); }
    public void Play_ButtonPress() { PlaySoundAtObject(remote, ButtonPress, 0.2f); }



    public void Play_Trap_Shake() 
    { 
        if(_FishingGameScript.Current_Catch != null)
        {
            GetAudioSource(trap).spatialBlend = 1f;
            GetAudioSource(trap).volume = .2f;
            GetAudioSource(trap).loop = true;
            GetAudioSource(trap).clip = Trap_Shake;
            GetAudioSource(trap).Play();

        }
    }


    public void PlaySoundAtObject(GameObject obj, AudioClip clip, float vol)
    {
        GetAudioSource(obj).spatialBlend = 1f;
        GetAudioSource(obj).volume = vol;
        GetAudioSource(obj).PlayOneShot(clip);

    }

    public void StopClipAtObject(GameObject obj)
    {

        GetAudioSource(obj).Stop();

    }
    public AudioSource GetAudioSource(GameObject obj)
    {
        return obj.GetComponent<AudioSource>();
    }
}
