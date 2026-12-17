using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class FPSCamera_Script : MonoBehaviour
{
    public float sensX;
    public float sensY;

    public Transform orientation;
    float xRotation;
    float yRotation;
    float minViewDistance = 70;
    [SerializeField] private Camera playerCamera;
    PlayerCarry_Script _PlayerCarry_Script;
    JournalManager _JournalManager;


    [Header("Zoom Parameters")]
    [SerializeField] private float timeToZoom = 0.3f;
    [SerializeField] private float zoomFOV = 30;
    private float defaultFOV;
    private Coroutine zoomRoutine;
    [SerializeField] private KeyCode zoomkey = KeyCode.Mouse1;

    private void Awake()
    {
        defaultFOV = playerCamera.fieldOfView; 
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (_PlayerCarry_Script == null)
        {
            _PlayerCarry_Script = PlayerCarry_Script.Instance;
        }

        _JournalManager = JournalManager.Instance;

    }

    void Update()
    {
        if (!_JournalManager.GetIsJournalOpen())
        {
            float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
            float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

            yRotation += mouseX;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -85f, minViewDistance);

            //rotate cam and rotation   
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
            orientation.rotation = Quaternion.Euler(0, yRotation, 0);

            HandleZoom();
        }
    }

    void HandleZoom()
    {
        if (Input.GetKeyDown(zoomkey) && !_PlayerCarry_Script.IsHoldingObject())
        {
            if(zoomRoutine !=null)
            {
                StopCoroutine(zoomRoutine);
                zoomRoutine = null;
            }
            zoomRoutine = StartCoroutine(ToggleZoom(true));
        }

        if (Input.GetKeyUp(zoomkey))
        {
            if (zoomRoutine != null)
            {
                StopCoroutine(zoomRoutine);
                zoomRoutine = null;
            }
            zoomRoutine = StartCoroutine(ToggleZoom(false));
        }
    }
    private IEnumerator ToggleZoom(bool isEnter)
    {
        float targetFOV = isEnter ? zoomFOV : defaultFOV;
        float startingFOV = playerCamera.fieldOfView;
        float timeElapsed = 0;

        while(timeElapsed < timeToZoom)
        {
            playerCamera.fieldOfView = Mathf.Lerp(startingFOV, targetFOV, timeElapsed / timeToZoom);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        playerCamera.fieldOfView = targetFOV;
        zoomRoutine = null;

        yield return new WaitForSeconds(0f);
    }

}
