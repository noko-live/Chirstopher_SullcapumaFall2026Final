using UnityEngine;
using System.Collections.Generic;


public class Mulch_Script : MonoBehaviour
{

    public static Mulch_Script Instance;
    FishingGameScript _FishingGameScript;
    [SerializeField] private List<FishClass> Collection_Of_Mulch_Fish;

    int epi_total;
    int meso_total;
    int bathy_total;
    int abyssal_total;
    int trench_total;


    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        _FishingGameScript = FishingGameScript.Instance;
    }
    public void AddFishToMulch(FishClass fish)
    {
        Collection_Of_Mulch_Fish.Add(fish);
    }

    public void EmptyMulch()
    {
        Collection_Of_Mulch_Fish.Clear();

        epi_total = 0;
        meso_total = 0;
        bathy_total = 0;
        abyssal_total = 0;
        trench_total = 0;
    }

    [ContextMenu("MulchToPool")]
    public void MulchToPool()
    {
        foreach(FishClass fish in Collection_Of_Mulch_Fish)
        {
            if(fish.getFishLevel() == FishClass.fishLevel.Epi)
            {
                epi_total += 1;
            }
            else if (fish.getFishLevel() == FishClass.fishLevel.Meso)
            {
                meso_total += 1;
            }
            else if (fish.getFishLevel() == FishClass.fishLevel.Bathy)
            {
                bathy_total += 1;
            }
            else if (fish.getFishLevel() == FishClass.fishLevel.Abyssal)
            {
                abyssal_total += 1;
            }
            else if (fish.getFishLevel() == FishClass.fishLevel.Trench)
            {
                trench_total += 1;
            }
        }

        Debug.Log("Total Count\n Epi: " + epi_total + "\nMeso: " + meso_total + "\nBathy: " + bathy_total + "\nAbyssal: " + abyssal_total + "\nTrench: " + trench_total);

        _FishingGameScript.CalculateFishPoolFromMulch(epi_total, meso_total, bathy_total, abyssal_total, trench_total);
        EmptyMulch();

    }

    [ContextMenu("AddEpi")]
    public void AddEpi()
    {
        FishClass fih = new FishClass();
        fih._fishLevel = FishClass.fishLevel.Epi;

        AddFishToMulch(fih);
    }
    [ContextMenu("AddMeso")]

    public void AddMeso()
    {
        FishClass fih = new FishClass();
        fih._fishLevel = FishClass.fishLevel.Meso;

        AddFishToMulch(fih);
    }
    [ContextMenu("AddBathy")]

    public void AddBathy()
    {
        FishClass fih = new FishClass();
        fih._fishLevel = FishClass.fishLevel.Bathy;

        AddFishToMulch(fih);
    }

    public int GetPoolTotal()
    {
        return Collection_Of_Mulch_Fish.Count;
    }


}
