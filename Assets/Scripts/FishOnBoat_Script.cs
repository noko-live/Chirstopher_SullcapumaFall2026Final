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
    
    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
        _PlayerInteract_Script = PlayerInteract_Script.Instance;


    }

    public void InteractLogic()
    {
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
}
