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
    KeyCode journalKey = KeyCode.J;


    KeyCode interactKey = KeyCode.E;
    public bool interactLock = false;
    public bool journalLock = false;

    [Header("Holding")]
    [SerializeField] private float holdTimer = 0;
    [SerializeField] private bool isHolding;
    [SerializeField] private bool canHold;
    [SerializeField] private float holdDuration;

    [Header("Audio")]
    [SerializeField] private AudioSource PlayerWalk_AudioSource;
    [SerializeField] private List<AudioClip> Footsteps;
    [SerializeField] private bool isWalking;
    [SerializeField] private Animator PlayerWalkAnimator;

    [Header("Journal")]
    [SerializeField] private JournalManager _JournalManager;

    private void Awake()
    {
        Instance = this;

        myRB = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _PlayerInteract_Script = PlayerInteract_Script.Instance;

        if(_PlayerCarry_Script == null)
        {
            _PlayerCarry_Script = PlayerCarry_Script.Instance; 
        }

        _JournalManager = JournalManager.Instance;
    }

    void Update()
    {
        if(Input.GetKey(journalKey) && !journalLock)
        {
            journalLock = true;
            StartCoroutine(JournalRoutine());
        }

        float moveX = 0f;
        float moveZ = 0f;

        if (!_JournalManager.GetIsJournalOpen())
        {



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

            if (Input.GetKey(forwardKey) || Input.GetKey(backKey) || Input.GetKey(leftKey) || Input.GetKey(rightKey))
            {
                isWalking = true;
                PlayerWalkAnimator.SetBool("IsWalking", true);

            }
            else
            {
                isWalking = true;
                PlayerWalkAnimator.SetBool("IsWalking", false);
            }



            if (_PlayerInteract_Script.GetIInstance() != null)
            {

                if (_PlayerInteract_Script.GetIInstance().isHoldInteract() && Input.GetKey(interactKey))
                {
                    holdTimer += Time.deltaTime;

                    if (CheckHold())
                    {
                        isHolding = true;
                    }
                }
            }


            if (Input.GetKeyUp(interactKey))
            {
                isHolding = false;
                holdTimer = 0f;
            }

            if (Input.GetKey(interactKey) && !interactLock)
            {
                interactLock = true;
                StartCoroutine(Interact());
            }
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

            if (_PlayerInteract_Script.GetIInstance().isHoldInteract())
            {
                if (holdTimer >= _PlayerInteract_Script.GetIInstance().getHoldDuration())
                {
                    isHolding = false;
                    _PlayerInteract_Script.GetIInstance().InteractLogic();
                }
            }
            else
            {
                _PlayerInteract_Script.GetIInstance().InteractLogic();
            }

        }


        yield return new WaitForSeconds(0.3f);

        interactLock = false;

    }

    IEnumerator JournalRoutine()
    {
        if (_JournalManager.GetIsJournalOpen())
        {
            _JournalManager.CloseJournal();
        }
        else
        {
            _JournalManager.OpenJournal();
        }



        yield return new WaitForSeconds(0.3f);

        journalLock = false;
    }

    public bool CheckHold()
    {
        if(holdTimer >= .5f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public float GetHoldTimer()
    {
        return holdTimer;
    }

    public void PlaySoundEffect(AudioSource audioSouce, float vol, AudioClip clip)
    {
        if (clip != null)
        {
            audioSouce.spatialBlend = 1f;
            audioSouce.volume = vol;
            audioSouce.PlayOneShot(clip);
        }

    }

    public void PlayFootStep()
    {
        PlayerWalk_AudioSource.spatialBlend = 1f;
        PlayerWalk_AudioSource.volume = .1f;
        PlayerWalk_AudioSource.PlayOneShot(Footsteps[Random.Range(0,Footsteps.Count)]);

    }
}
