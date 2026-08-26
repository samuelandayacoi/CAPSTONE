using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public void BuyUmbrella()
    {
        if (InventoryManager.Instance.BuyUmbrella())
            Debug.Log("Bought Umbrella 150 PHP");
        else
            Debug.LogWarning("Cannot buy Umbrella");
    }

    public void BuyRaincoat()
    {
        if (InventoryManager.Instance.BuyRaincoat())
            Debug.Log("Bought Raincoat 400 PHP (includes boots)");
        else
            Debug.LogWarning("Cannot buy Raincoat");
    }

    public void RepairPC()
    {
        if (PCSystem.Instance.TryRepair())
            Debug.Log("PC Repaired");
    }

    public void UpgradeToDual()
    {
        PCSystem.Instance.TryUpgrade(PCTier.StudySetupDual);
    }

    public void UpgradeToDream()
    {
        PCSystem.Instance.TryUpgrade(PCTier.DreamRGB);
    }
}
