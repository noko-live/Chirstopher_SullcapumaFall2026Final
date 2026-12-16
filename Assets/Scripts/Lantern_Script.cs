using UnityEngine;
using System.Collections.Generic;

public class Lantern_Script : MonoBehaviour, IInteractable
{
    [SerializeField] private Material LightOn_Mat;
    [SerializeField] private Material LightOff_Mat;
    [SerializeField] private Material lanternMat;

    [SerializeField] private List<Material> materials;
    public Light objectLight;
    public MeshRenderer meshRenderer;

    [Header("Audio")]
    [SerializeField] private AudioSource LanternAudioSource;
    [SerializeField] private AudioClip LightSwitch_Sound;


    enum lightStatus
    {
        On,
        Off
    }

    lightStatus _lightStatus = lightStatus.Off;

    private void Awake()
    {
        objectLight = GetComponent<Light>();
        meshRenderer = GetComponent<MeshRenderer>();


        meshRenderer.GetMaterials(materials);
    }

    public void InteractLogic()
    {
        PlaySoundEffect(LanternAudioSource, .18f, LightSwitch_Sound);
        switch (_lightStatus)
        {
            case lightStatus.On:
                TurnLightOff();
                break;
            case lightStatus.Off:
                TurnLightOn();
                break;
        }
    }


    public void TurnLightOn()
    {
        if (materials.Count > 0)
        {
            materials.Clear();
        }
        materials.Add(lanternMat);
        materials.Add(LightOn_Mat);
        objectLight.enabled = true;
        _lightStatus = lightStatus.On;

        meshRenderer.SetMaterials(materials);
    }

    public void TurnLightOff()
    {
        materials.Clear();
        materials.Add(lanternMat);
        materials.Add(LightOff_Mat);
        objectLight.enabled = false;
        _lightStatus = lightStatus.Off;
        meshRenderer.SetMaterials(materials);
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
