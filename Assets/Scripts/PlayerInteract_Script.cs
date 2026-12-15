using UnityEngine;

public class PlayerInteract_Script : MonoBehaviour
{
    public static PlayerInteract_Script Instance;


    public Camera playerCam;
    public LayerMask interactable;
    public Ray ray;
    public GameObject pointer;

    public float camDistance = 3.0f;

    PlayerMove_Script playerMove;

    [SerializeField] private IInteractable interactableInstance;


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
        if (Physics.Raycast(ray.origin, ray.direction, out hit, 100, interactable))
        {
            Collider objectHit = hit.collider;
            //Debug.Log(objectHit);

            SetIInstance(objectHit.transform.gameObject.GetComponent<IInteractable>());

            if (GetIInstance() != null)
            {
                if (GetIInstance().CanInteract() == true)
                {
                    pointer.SetActive(true);
                }
            }
        }
        else
        {
            pointer.SetActive(false);
            ClearInstance();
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


    public void SetIInstance(IInteractable interactable)
    {
        if (interactable != interactableInstance)
        {
            Debug.Log("Set Interact instance to: " + interactableInstance);
        }

        interactableInstance = interactable;
    }

    public IInteractable GetIInstance()
        { return interactableInstance; }

    public void ClearInstance()
    {
        interactableInstance = null;
    }




}
