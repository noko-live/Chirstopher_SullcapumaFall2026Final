using UnityEngine;

public class PlayerCarry_Script : MonoBehaviour
{
    public static PlayerCarry_Script Instance;

    bool carryingObject = false;
    public GameObject HeldObject;
    bool isHoldingFish = false;

    [Header("Item Held Transforms")]
    [SerializeField] private Transform HeldFishTransform;
    [SerializeField] private Transform HeldBucketTransform;



    PlayerMove_Script playerMove;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        playerMove = PlayerMove_Script.Instance;
    }

    void Update()
    {
        if (carryingObject)
        {
            if (HeldObject.CompareTag("Fish"))
            {
                HeldObject.gameObject.transform.position = HeldFishTransform.position;
                HeldObject.gameObject.transform.rotation = HeldFishTransform.rotation;
            }
            else if (HeldObject.CompareTag("Bucket"))
            {
                HeldObject.gameObject.transform.position = HeldBucketTransform.position;
                HeldObject.gameObject.transform.rotation = HeldBucketTransform.rotation;
            }
        }
    }


    public void CarryObject(GameObject Object)
    {
        if (!carryingObject)
        {
            carryingObject = true;
            HeldObject = Object;
            HeldObject.gameObject.GetComponent<Collider>().enabled = false;
        }
    }

    public void ClearCarryObject()
    {
        carryingObject = false;
        HeldObject.gameObject.GetComponent<Collider>().enabled = true;
        HeldObject = null;

    }

    public bool IsHoldingObject()
    {
        return carryingObject;
    }


    public GameObject GetHeldObject()
    {
        return HeldObject;
    }


}
