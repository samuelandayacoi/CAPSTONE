using UnityEngine;

public class PCInteract : MonoBehaviour
{
    public void Interact()
    {
        if (PCSystem.Instance == null) return;
        if (!PCSystem.Instance.CanUsePC())
        {
            Debug.Log("PC Broken - go to PC Shop to repair (300 PHP)");
            return;
        }
        PCSystem.Instance.UsePCForTask();
        Debug.Log($"Used PC tier {PCSystem.Instance.currentTier} speed x{PCSystem.Instance.GetSpeedMultiplier()} Dur:{PCSystem.Instance.durability:0}%");
        // Open HTML Task UI here
        // HTMLTaskUI.Instance.OpenTask();
    }
}
