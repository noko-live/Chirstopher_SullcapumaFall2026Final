using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class FishingGameScript : MonoBehaviour
{
    public static FishingGameScript Instance;
    AudioManager_Script _AudioManager_Script;
    FishSpawn_Script _FishSpawn_Script;

    public List<FishClass> Epi_Fish;
    public List<FishClass> Meso_Fish;
    public List<FishClass> Bathy_Fish;
    public List<FishClass> Abyssal_Fish;
    public List<FishClass> Trench_Fish;
    public List<FishClass> Misc_Collection;

    public List<float> Active_FishingPool = new List<float>();
    public FishClass Current_Catch;

    bool fishingTimer = false;
    bool cancelSearch = false;

    public void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _AudioManager_Script = AudioManager_Script.Instance;
        _FishSpawn_Script = FishSpawn_Script.Instance;


        Set_Level0_FishPool();
    }

    [ContextMenu("Set FishingPool to 0")]
    public void Set_Level0_FishPool()
    {
        SetFishingPool(100, 0, 0, 0, 0,0);
    }

    [ContextMenu("Set FishingPool to 2")]
    public void Set_LevelWack_FishPool()
    {
        SetFishingPool(40, 30, 10, 0, 0,0);
    }

    public FishClass GetCurrentCatch()
    {
        return Current_Catch;
    }
    public void ClearCurrentCatch()
    {
        Current_Catch = null;
    }

    public void SearchForFish()
    {
        if(!fishingTimer)
        {
            StartCoroutine(FishSearchTime());
        }
        
    }

    IEnumerator FishSearchTime()
    {
        fishingTimer = true;
        Debug.Log("Searching for Fish");

        float time = Random.Range(10f, 15f);


        yield return new WaitForSeconds(time);

        if(!cancelSearch)
        {
            //Fish Succesfully Caught
            Current_Catch = GetRandomFishFromPool();
            _AudioManager_Script.PlayBellSound();
            _FishSpawn_Script.SpawnFish(Current_Catch);
        }
        else
        {
            cancelSearch = false;
        }
    }

    public void EndSearch() 
    {
        fishingTimer = false; 
        if(Current_Catch == null)
        {
            Debug.Log("Search Canceled");
            cancelSearch = true;
            _AudioManager_Script.StopBellSounds();
        }


    }

    public void CalculateFishPoolFromMulch(int epi, int meso, int bathy, int abyssal, int trench)
    {
        //Number is 33 because there is only 3 slots in the bucket
        float epi_base = epi * 33;
        float meso_total = meso * 33;
        float bathy_total = bathy * 33;
        float abyssal_total = abyssal * 33;
        float misc_total = 25f;


        if (bathy_total > 0f)
        {
            abyssal_total += Mathf.Round(bathy_total * 0.25f);
        }

        if (meso_total > 0f)
        {
            bathy_total += Mathf.Round(meso_total * 0.25f);
        }

        float epi_total = 0f;
        if (epi_base > 0f)
        {
            meso_total += Mathf.Round(epi_base * 0.50f);
            epi_total = Mathf.Round(epi_base * 0.70f);
        }

        SetFishingPool(epi_total, meso_total, bathy_total, abyssal_total, 0f, misc_total);
    }


    public void SetFishingPool(float Epi_Chance, float Meso_Chance, float Bathy_Chance, float Abyssal_Chance, float Trench_Chance, float Misc_Chance)
    {
        float Total_Odds = Epi_Chance + Meso_Chance + Bathy_Chance + Abyssal_Chance + Trench_Chance + Misc_Chance;


        List<float> chanceList = new List<float>();

        chanceList.Add(Epi_Chance);
        chanceList.Add(Meso_Chance);
        chanceList.Add(Bathy_Chance);
        chanceList.Add(Abyssal_Chance);
        chanceList.Add(Trench_Chance);
        chanceList.Add(Misc_Chance);



        Active_FishingPool = chanceList;
    }

    [ContextMenu("GetRandomFishFromPool")]
    public FishClass GetRandomFishFromPool()
    {

        float totalpool = 0f;
        for (int i = 0; i < Active_FishingPool.Count; i++)
        {
            if (Active_FishingPool[i] > 0f)
            {
                totalpool += Active_FishingPool[i];
            }
        }


        float randomDigit = Random.Range(0f, totalpool);
        float fishSearch = 0f;
        int finalType = 0;
        int lastNonZeroIndex = -1;

        for (int i = 0; i < Active_FishingPool.Count; i++)
        {

            fishSearch += Active_FishingPool[i];

            lastNonZeroIndex = i;

            if (randomDigit <= fishSearch)
            {
                finalType = i;
                break; 
            }

        }

        if (finalType == -1)
        {
            finalType = lastNonZeroIndex;
        }


        FishClass caughtF = null;

        switch (finalType)
        {
            case 0:
                caughtF = GetRandom_Epi();
                Debug.Log(caughtF.getName() + " (Epi) " + "["+randomDigit+"]," +  " fish pulled" );

                break;
            case 1:
                caughtF = GetRandom_Meso();
                Debug.Log(caughtF.getName() + " (Meso) " + "["+randomDigit+"]," +  " fish pulled");
                break;
            case 2:
                caughtF = GetRandom_Bathy();
                Debug.Log(caughtF.getName() + " (Bathy) " + "["+randomDigit+"]," +   " fish pulled");
                break;
            case 3:
                caughtF = GetRandom_Abyssal();
                Debug.Log(caughtF.getName() + " (Abyssal) " + "["+randomDigit+"]," +   " fish pulled");
                break;
            case 4:
                caughtF = GetRandom_Trench();
                Debug.Log(caughtF.getName() + " (Trench) " + "["+randomDigit+"]," +   " fish pulled");
                break;
            case 5:
                caughtF = GetRandom_Misc();
                Debug.Log(caughtF.getName() + " (Misc) " + "[" + randomDigit + "]," + " misc pulled");
                break;
            default:
                Debug.Log("Fail to catch");
                break;
        }

        return caughtF;

    }

    #region Random Fish Type Grabber
    FishClass GetRandom_Epi() { return Epi_Fish[Random.Range(0, Epi_Fish.Count)]; }
    FishClass GetRandom_Meso() { return Meso_Fish[Random.Range(0,Meso_Fish.Count)];}
    FishClass GetRandom_Bathy() { return Bathy_Fish[Random.Range(0, Bathy_Fish.Count)]; }
    FishClass GetRandom_Abyssal() { return Abyssal_Fish[Random.Range(0, Abyssal_Fish.Count)]; }
    FishClass GetRandom_Trench() { return Trench_Fish[Random.Range(0, Trench_Fish.Count)]; }
    FishClass GetRandom_Misc() { return Misc_Collection[Random.Range(0, Misc_Collection.Count)]; }

    #endregion


    /*

    totalOdds;


    fish1 = 30f
    fish2 = 6f

    36;

    30/36 = #
    6/36 = #


    
    */




}
