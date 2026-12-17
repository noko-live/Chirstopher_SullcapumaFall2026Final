using NUnit.Framework;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "Fish Name Here ", menuName = "Fish Object")]
[System.Serializable]
public class FishClass : ScriptableObject
{
    //Fish info
    public string fish_name = "N/A";
    public string fish_description = "Description not set";

    public Sprite fish_sprite;
    public VideoClip animClip;
    public bool isAnimated;
    public Texture2D fish_texture2D;

    //Catching info
    float chance_to_catch = 0f;
    public enum fishLevel
    {
        Epi,
        Meso,
        Bathy,
        Abyssal,
        Trench,
        Misc
    }

    public fishLevel _fishLevel = fishLevel.Epi;



    //Setters and Getters
    #region Set/Get Functions

    public void setName(string input) { fish_name = input; }
    public void setDescription(string input) { fish_description = input; }
    public void setChanceToCatch(float input) { chance_to_catch = input; }
    public void setAnimClip(VideoClip input) { animClip = input; }

    public string getName() { return fish_name; }
    public string getDescription() { return fish_description; }
    public float getChanceToCatch() { return chance_to_catch; }
    public Sprite getSprite() { return fish_sprite; }
    public fishLevel getFishLevel() { return _fishLevel; }
    public VideoClip getAnimClip() { return animClip; }
    public bool getIsAnimated() { return isAnimated; }
    public Texture2D getTexture2D() {return fish_texture2D;}

    #endregion



}
