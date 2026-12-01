using UnityEngine;

public class AudioManager_Script : MonoBehaviour
{
    public static AudioManager_Script Instance;

    [Header("Bell")]
    [SerializeField] private GameObject Bell;
    [SerializeField] private AudioClip Bell_Sound;



    void Awake()
    {
        Instance = this;
    }    

    public void PlayBellSound()
    {
        Bell.GetComponent<AudioSource>().loop = true;

        Bell.GetComponent<AudioSource>().Play();
    }
    public void StopBellSounds()
    {
        Bell.GetComponent<AudioSource>().loop = false;
    }

}
