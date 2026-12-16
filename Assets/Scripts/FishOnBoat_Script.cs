using UnityEngine;
using UnityEngine.Video;

public class FishOnBoat_Script : MonoBehaviour, IInteractable
{
    PlayerInteract_Script _PlayerInteract_Script;
    PlayerCarry_Script _PlayerCarry_Script;
    [SerializeField] FishClass FishInfo;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Material fishMaterial;
    [SerializeField] private RenderTexture fishRenderTexture;

    [Header("Audio")]
    [SerializeField] private AudioClip FishPickupSound;
    [SerializeField] private AudioSource FishOnBoatAudioSource;


    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _PlayerInteract_Script = PlayerInteract_Script.Instance;
        FishOnBoatAudioSource = GetComponent<AudioSource>();

    }

    public void InteractLogic()
    {
        PlaySoundEffect(FishOnBoatAudioSource, .3f, FishPickupSound);
        _PlayerCarry_Script.CarryObject(gameObject);
    }

    public void SetFishInformation(FishClass info)
    {
        FishInfo = info;
    }
    public void SetVideoClip()
    {
        videoPlayer.clip = FishInfo.getAnimClip();
    }

    public void SetRenderTexture()
    {
        fishMaterial.mainTexture = fishRenderTexture;
    }

    public void SetTexture2D()
    {
        fishMaterial.mainTexture = FishInfo.getTexture2D();
    }

    public FishClass GetFishInfo()
    {
        return FishInfo;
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

}
