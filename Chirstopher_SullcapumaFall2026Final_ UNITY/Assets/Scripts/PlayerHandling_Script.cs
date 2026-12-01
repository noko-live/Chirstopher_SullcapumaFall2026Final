using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Scripting;

public class PlayerHandling_Script : MonoBehaviour
{
    public static PlayerHandling_Script Instance;

    bool carryingObject = false;
    public Camera playerCam;
    KeyCode interactKey = KeyCode.E;
    public LayerMask interactable;
    public Ray ray;
    public GameObject pointer;

    PlayerMove_Script playerMove;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        playerMove = PlayerMove_Script.Instance;
    }

    void FixedUpdate()
    {
      
        RaycastHit hit;
        ray = new Ray(Camera.main.gameObject.transform.position, Camera.main.gameObject.transform.forward);
        if (Physics.Raycast(ray.origin, ray.direction, out hit, 1000, interactable))
        {
            Collider objectHit = hit.collider;
            //Debug.Log(objectHit);

            pointer.SetActive(true);

            if (!carryingObject)
            {
                if (objectHit.transform.gameObject.CompareTag("Interactable"))
                {
                    playerMove.SetIInstance(objectHit.transform.gameObject.GetComponent<IInteractable>());
                }
            }
        }
        else
        {
            pointer.SetActive(false);
            playerMove.ClearInstance();
        }

        DrawLinePOV();
    }

    void DrawLinePOV()
    {
        float q = 0.0f;
        Color color = new Color(q, q, 1.0f);
        Debug.DrawLine(ray.origin, ray.origin + (ray.direction * 1000f), color);
        q = q + 0.01f;

        if (q > 1.0f)
        {
            q = 0.0f;
        }
    }

}


