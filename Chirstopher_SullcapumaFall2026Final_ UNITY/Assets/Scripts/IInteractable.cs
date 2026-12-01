using UnityEngine;

public interface IInteractable
{
    void InteractLogic();
    bool CanInteract() { return true; }
}
