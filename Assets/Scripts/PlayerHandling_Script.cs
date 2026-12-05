using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Scripting;

public class PlayerHandling_Script : MonoBehaviour
{
    //public static PlayerHandling_Script Instance;

    //bool carryingObject = false;
    //public GameObject HeldObject;
    //bool isHoldingFish = false;
    

    //public Camera playerCam;
    //public LayerMask interactable;
    //public Ray ray;
    //public GameObject pointer;

    //public float camDistance = 3.0f;

    //PlayerMove_Script playerMove;

    //private void Awake()
    //{
    //    Instance = this;
    //}

    //private void Start()
    //{
    //    playerMove = PlayerMove_Script.Instance;
    //}

    //private void Update()
    //{
        
    //    if(carryingObject)
    //    {
    //        HeldObject.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward, Camera.main.transform.up);
    //        HeldObject.transform.position = Camera.main.gameObject.transform.position + Camera.main.gameObject.transform.forward * camDistance ;
    //    }
        
    //}

    //void FixedUpdate()
    //{
      
    //    RaycastHit hit;
    //    ray = new Ray(Camera.main.gameObject.transform.position, Camera.main.gameObject.transform.forward);
    //    if (Physics.Raycast(ray.origin, ray.direction, out hit, 100, interactable))
    //    {
    //        Collider objectHit = hit.collider;
    //        //Debug.Log(objectHit);

            
    //        pointer.SetActive(true);

    //        if (!carryingObject)
    //        {
    //            playerMove.SetIInstance(objectHit.transform.gameObject.GetComponent<IInteractable>());


    //        }
    //    }
    //    else
    //    {
    //        pointer.SetActive(false);
    //        playerMove.ClearInstance();
    //    }

    //    DrawLinePOV();
    //}

    //public void CarryObject(GameObject Object)
    //{
    //    carryingObject = true;
    //    HeldObject = Object;
    //    HeldObject.gameObject.GetComponent<Collider>().enabled = false;

    //    if(Object.CompareTag("Fish"))
    //    {
    //        isHoldingFish = true;
    //    }

    //}
    
    //public GameObject GetHeldObject()
    //{
    //    return HeldObject;
    //}



    //void DrawLinePOV()
    //{
    //    float q = 0.0f;
    //    Color color = new Color(q, q, 1.0f);
    //    Debug.DrawLine(ray.origin, ray.origin + (ray.direction * 1000f), color);
    //    q = q + 0.01f;

    //    if (q > 1.0f)
    //    {
    //        q = 0.0f;
    //    }
    //}

}


