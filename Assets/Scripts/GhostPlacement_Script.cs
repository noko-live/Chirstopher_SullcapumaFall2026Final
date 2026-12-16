using Unity.VisualScripting;
using UnityEngine;

public class GhostPlacement_Script : MonoBehaviour,IInteractable
{
    [SerializeField] private GameObject ReferenceObject;
    [SerializeField] private Vector3 PlacePos;
    [SerializeField] private Quaternion PlaceRot;
    [SerializeField] private AudioClip placeSoundEffect;
    [SerializeField] private AudioSource refobjAudioSource;




    PlayerCarry_Script _PlayerCarry_Script;


    void Start()
    {
        _PlayerCarry_Script = PlayerCarry_Script.Instance;
    }


    public void SetGhost(GameObject i)
    {
        ReferenceObject = i.transform.gameObject;
        PlacePos = ReferenceObject.transform.position;
        PlaceRot = ReferenceObject.transform.rotation;

        //Debug.Log("Ghost Position Set to: " + PlacePos);
        Hide();
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }
    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public void InteractLogic()
    {
        if(CanInteract())
        {
            _PlayerCarry_Script.GetHeldObject().transform.position = PlacePos;
            _PlayerCarry_Script.GetHeldObject().transform.rotation = PlaceRot;
            PlaySoundEffect(refobjAudioSource, .2f,placeSoundEffect);

            Hide();
            _PlayerCarry_Script.ClearCarryObject();

        }
    }


    public bool CanInteract()
    {
        if(ReferenceObject == _PlayerCarry_Script.GetHeldObject())
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void PlaySoundEffect(AudioSource audioSouce,float vol,AudioClip clip)
    {
        if(clip != null)
        {
            audioSouce.spatialBlend = 1f;
            audioSouce.volume = vol;
            audioSouce.PlayOneShot(clip);
        }
    }
}



