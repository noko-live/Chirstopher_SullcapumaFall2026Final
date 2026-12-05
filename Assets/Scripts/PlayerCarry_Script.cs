using UnityEngine;

public class PlayerCarry_Script : MonoBehaviour
{
    public static PlayerCarry_Script Instance;

    bool carryingObject = false;
    public GameObject HeldObject;
    bool isHoldingFish = false;

    [SerializeField] private Transform HeldFishTransform;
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
        }
    }


    public void CarryObject(GameObject Object)
    {
        carryingObject = true;
        HeldObject = Object;
        HeldObject.gameObject.GetComponent<Collider>().enabled = false;

        if (Object.CompareTag("Fish"))
        {
            isHoldingFish = true;
        }
    }

    public void ClearCarryObject()
    {
        carryingObject = false;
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
