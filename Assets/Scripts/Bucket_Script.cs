using UnityEngine;

public class Bucket_Script : MonoBehaviour, IInteractable
{
    PlayerHandling_Script _PlayerHandling_Script;


    void Start()
    {
        _PlayerHandling_Script = PlayerHandling_Script.Instance;
    }


    public void InteractLogic()
    {
        Debug.Log("test");

        if (_PlayerHandling_Script.GetHeldObject().transform.gameObject.CompareTag("Fish"))
        {
            Debug.Log("Place Fih");
            Destroy(_PlayerHandling_Script.GetHeldObject());
            _PlayerHandling_Script.GetHeldObject().layer = 1;
        }

    }
}
