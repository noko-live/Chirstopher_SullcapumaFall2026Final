using UnityEngine;

public interface IInteractable
{
    void InteractLogic();
    bool CanInteract() { return true; }
    
    bool isHoldInteract() { return false; }
    float getHoldDuration() { return 0f; }
    bool HasHoverText() { return false; }
    string HoverText() { return "Not Set"; }
    
}
