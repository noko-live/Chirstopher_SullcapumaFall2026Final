using UnityEngine;

public class FishSpawn_Script : MonoBehaviour
{
    public static FishSpawn_Script Instance;
    public GameObject Fish_Prefab;
    public GameObject FishOnTable;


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
            FishOnTable = Instantiate(Fish_Prefab);
            FishOnTable.SetActive(false);
            FishOnTable.GetComponent<FishOnBoat_Script>().SetFishInformation(Chosen_Fish);
            FishOnTable.GetComponent<FishOnBoat_Script>().SetVideoClip();
            FishOnTable.name = Chosen_Fish.getName() + " [Boat]";
            FishOnTable.transform.position = this.gameObject.transform.position;
            FishOnTable.transform.rotation = this.gameObject.transform.rotation;

            FishOnTable.SetActive(true);


        }
    }



}
