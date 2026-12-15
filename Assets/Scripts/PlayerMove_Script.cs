using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class PlayerMove_Script : MonoBehaviour
{
    //Variables
    public static PlayerMove_Script Instance;
    public PlayerInteract_Script _PlayerInteract_Script;
    public PlayerCarry_Script _PlayerCarry_Script;


    public Rigidbody myRB;
    [SerializeField] private float playerSpeed =  3.5f;
    //float basePlayerSpeed = 4f;
    Vector3 moveDirection;

    public Transform orientation;

    KeyCode forwardKey = KeyCode.W;
    KeyCode backKey = KeyCode.S;
    KeyCode leftKey = KeyCode.A;
    KeyCode rightKey = KeyCode.D;

    KeyCode interactKey = KeyCode.E;
    public bool interactLock = false;

    private void Awake()
    {
        Instance = this;

        myRB = GetComponent<Rigidbody>();
        //playerSpeed = basePlayerSpeed;
    }

    private void Start()
    {
        _PlayerInteract_Script = PlayerInteract_Script.Instance;

        if(_PlayerCarry_Script == null)
        {
            _PlayerCarry_Script = PlayerCarry_Script.Instance; 
        }
    }

    void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(forwardKey))
        {
            moveZ += 1f;
        }
        if (Input.GetKey(backKey))
        {
            moveZ -= 1f;
        }
        if (Input.GetKey(leftKey))
        {
            moveX -= 1f;
        }
        if (Input.GetKey(rightKey))
        {
            moveX += 1f;
        }

        if (Input.GetKey(interactKey) && !interactLock)
        {
            interactLock = true;
            StartCoroutine(Interact());
        }


        moveDirection = orientation.forward * moveZ + orientation.right * moveX;

        moveDirection = moveDirection.normalized;

    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        float finalSpeed = playerSpeed;

        if (_PlayerCarry_Script.IsHoldingObject())
        {
            finalSpeed = playerSpeed - 1.2f;
        }


        Vector3 targetVeloctiy = moveDirection * finalSpeed;
        myRB.linearVelocity = new Vector3(targetVeloctiy.x, myRB.linearVelocity.y, targetVeloctiy.z);
    }


    IEnumerator Interact()
    {
        Debug.Log("Interact pressed");

        if (_PlayerInteract_Script.GetIInstance() != null)
        {
            _PlayerInteract_Script.GetIInstance().InteractLogic();
        }


        yield return new WaitForSeconds(0.1f);

        interactLock = false;


    }



}
