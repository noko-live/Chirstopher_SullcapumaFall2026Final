using UnityEngine;

public class FishSpawn_Script : MonoBehaviour
{
    public static FishSpawn_Script Instance;
    [SerializeField] private GameObject Fish_VideoClip_Prefab;
    [SerializeField] private GameObject Fish_Sprite_Prefab;

    [SerializeField] private GameObject FishOnTable;

    [SerializeField] private Transform PreLoadPosition;


    private void Awake()
    {
        Instance = this;
    }

    public bool Check_IfFishOnTable()
    {
        if(FishOnTable == null)
        {
            return false;
        }
        else
        {
            return true;
        }    
    }

    public void SpawnFish(FishClass Chosen_Fish)
    {
        if (!Check_IfFishOnTable())
        {
            FishOnTable = Instantiate(Fish_VideoClip_Prefab);
            FishOnTable.GetComponent<FishOnBoat_Script>().SetFishInformation(Chosen_Fish);


            if (Chosen_Fish.getIsAnimated())
            {
                FishOnTable.GetComponent<FishOnBoat_Script>().SetRenderTexture();
                FishOnTable.GetComponent<FishOnBoat_Script>().SetVideoClip();
            }
            else
            {
                FishOnTable.GetComponent<FishOnBoat_Script>().SetTexture2D();
            }

            FishOnTable.name = Chosen_Fish.getName() + " [Boat]";
            FishOnTable.transform.position = PreLoadPosition.transform.position;
            FishOnTable.transform.rotation = PreLoadPosition.transform.rotation;

        }
    }

    public void ShowFish()
    {
        FishOnTable.transform.position = this.gameObject.transform.position;
        FishOnTable.transform.rotation = this.gameObject.transform.rotation;
    }


}
