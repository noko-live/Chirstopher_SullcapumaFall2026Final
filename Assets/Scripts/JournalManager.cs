using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditorInternal.ReorderableList;

public class JournalManager : MonoBehaviour
{

    public static JournalManager Instance;

    [SerializeField] private GameObject Journal_Canvas;
    [SerializeField] private Image JournalBack;
    [SerializeField] private Image DrawingImage;
    [SerializeField] private bool isJournalOpen = false;
    [SerializeField] private GameObject backgroundDim;
    [SerializeField] private List<Sprite> Pages_Library;
    [SerializeField] private List<Sprite> PlayerJournral_Library;

    [SerializeField] private int currentPageNum = 0;
    [SerializeField] private GameObject journalObject;


    [Header("Buttons")]
    [SerializeField] private GameObject ForwardButton;
    [SerializeField] private GameObject BackButton;

    [Header("Animator Parameters")]
    [SerializeField] private float timeToMove = 0.3f;
    [SerializeField] private float outOfScreen = -800f;
    private float defaultPosition;
    private Coroutine journalMove_Routine;
    bool isActive = false;


    private void Awake()
    {
        Instance = this;
        defaultPosition = journalObject.GetComponent<RectTransform>().anchoredPosition.y;
    }

    private void Start()
    {
        CloseJournal();
        JournalBack.sprite = PlayerJournral_Library[0];
        CheckButtons();
    }


    public void OpenJournal()
    {
        ForwardButton.SetActive(false);
        BackButton.SetActive(false);

        CheckButtons();

        HandleJournalMove();
        //Journal_Canvas.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isJournalOpen = true;
        backgroundDim.SetActive(true);

    }

    public void CloseJournal()
    {
        ForwardButton.SetActive(false);
        BackButton.SetActive(false);

        HandleJournalMove();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isJournalOpen = false;
        backgroundDim.SetActive(false);
    }

    public bool GetIsJournalOpen()
    {
        return isJournalOpen;
    }

    public void NextPage()
    {
        if (currentPageNum < PlayerJournral_Library.Count - 1)
        {
            currentPageNum++;
            JournalBack.sprite = PlayerJournral_Library[currentPageNum];
            CheckButtons();
        }
    }

    public void PreviousPage()
    {
        if (currentPageNum > 0)
        {
            currentPageNum--;
            JournalBack.sprite = PlayerJournral_Library[currentPageNum];
            CheckButtons();
        }
    }

    public void CheckButtons()
    {
        BackButton.SetActive(false);
        ForwardButton.SetActive(false);

        if (currentPageNum > 0)
        {
            BackButton.SetActive(true);
        }
        if (currentPageNum < PlayerJournral_Library.Count - 1)
        {
            ForwardButton.SetActive(true);
        }
    }

    public void GetNewRandomPage()
    {
        PlayerJournral_Library.Add(Pages_Library[Random.Range(0, Pages_Library.Count)]);
    }

    void HandleJournalMove()
    {
        if (isActive == true)
        {
            if (journalMove_Routine != null)
            {
                StopCoroutine(journalMove_Routine);
                journalMove_Routine = null;
            }
            isActive = false;
            journalMove_Routine = StartCoroutine(MoveJournalIntoView(false));

        }
        else
        {
            if (journalMove_Routine != null)
            {
                StopCoroutine(journalMove_Routine);
                journalMove_Routine = null;
            }
            isActive = true;
            journalMove_Routine = StartCoroutine(MoveJournalIntoView(true));
        }

    }

    IEnumerator MoveJournalIntoView(bool isExit)
    {
        if (!isExit)
        {
            Journal_Canvas.SetActive(true);
        }

            float targetPos = isExit ? outOfScreen : defaultPosition;
        float startingPos = journalObject.GetComponent<RectTransform>().anchoredPosition.y;
        float timeElapsed = 0;

        while (timeElapsed < timeToMove)
        {
            journalObject.GetComponent<RectTransform>().anchoredPosition = new Vector3(0,Mathf.Lerp(startingPos, targetPos, timeElapsed / timeToMove),0f);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        journalObject.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f,targetPos,0f);
        
        if(isExit)
        {
            Journal_Canvas.SetActive(false);
        }

        journalMove_Routine = null;

        

        yield return new WaitForSeconds(0f);


    }


}
