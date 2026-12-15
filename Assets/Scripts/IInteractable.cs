using UnityEngine;

public interface IInteractable
{
    void InteractLogic();
    bool CanInteract() { return true; }
    
    bool isLengthyInteract() { return false; }
    bool HasHoverText() { return false; }
    string HoverText() { return "Not Set"; }
    
}
