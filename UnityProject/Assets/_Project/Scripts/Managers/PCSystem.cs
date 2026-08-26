using UnityEngine;

/// <summary>
/// Potato Laptop -> Dual Monitor progression, durability, break, repair.
/// File: Assets/_Project/Scripts/Managers/PCSystem.cs:60
/// </summary>
public enum PCTier { PotatoLaptop, FixedLaptop, BudgetDesktop, StudySetupDual, DreamRGB }

[System.Serializable]
public class PCPartSO
{
    public string partName;
    public PCTier tier;
    public int cost = 1500;
    public float speedMultiplier = 1f;
    public float durability = 100f;
    public float breakChancePerUse = 0.1f;
    public string gradeBonus = "+0";
}

public class PCSystem : MonoBehaviour
{
    public static PCSystem Instance;
    [Header("Progression")]
    public PCTier currentTier = PCTier.PotatoLaptop;
    public PCPartSO[] shopCatalog;

    [Header("Durability")]
    public float durability = 100f;
    public bool isBroken = false;
    public int timesUsed = 0;

    [Header("Visuals")]
    public GameObject[] tierPrefabs; // assign in inspector: 0 potato, 1 fixed, 2 budget, 3 dual, 4 dream
    public Transform pcSpawnPoint;

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
        shopCatalog = new PCPartSO[]
        {
            new PCPartSO{ partName="Fix Laptop", tier=PCTier.FixedLaptop, cost=300, speedMultiplier=1.0f, gradeBonus="+0" },
            new PCPartSO{ partName="Budget Desktop Single", tier=PCTier.BudgetDesktop, cost=1500, speedMultiplier=1.3f, gradeBonus="+2" },
            new PCPartSO{ partName="Study Setup Dual + Mech", tier=PCTier.StudySetupDual, cost=3500, speedMultiplier=1.6f, gradeBonus="+5" },
            new PCPartSO{ partName="Dream RGB Setup", tier=PCTier.DreamRGB, cost=6000, speedMultiplier=2.0f, gradeBonus="+8" },
        };
    }

    void Start() { RefreshVisual(); }

    public bool CanUsePC()
    {
        return !isBroken && durability > 0;
    }

    public float GetSpeedMultiplier()
    {
        switch (currentTier)
        {
            case PCTier.PotatoLaptop: return 0.7f; // slow, lag
            case PCTier.FixedLaptop: return 1.0f;
            case PCTier.BudgetDesktop: return 1.3f;
            case PCTier.StudySetupDual: return 1.6f;
            case PCTier.DreamRGB: return 2.0f;
            default: return 1f;
        }
    }

    public void UsePCForTask()
    {
        if (isBroken) { Debug.LogWarning("PC Broken! Repair first at PC Shop"); return; }
        timesUsed++;
        durability -= 0.5f;
        if (durability < 20f && Random.value < 0.1f)
        {
            isBroken = true;
            Debug.LogError("PC BROKE! Keyboard/monitor failure. Go to PC Shop.");
        }
        if (durability < 0) durability = 0;
    }

    public bool TryUpgrade(PCTier target)
    {
        var item = System.Array.Find(shopCatalog, x => x.tier == target);
        if (item == null) return false;
        if ((int)target <= (int)currentTier) { Debug.Log("Already have better"); return false; }
        if (GameManager.Instance.Money < item.cost) { Debug.Log("Not enough money"); return false; }
        GameManager.Instance.AddMoney(-item.cost);
        currentTier = target;
        durability = 100f;
        isBroken = false;
        RefreshVisual();
        Debug.Log($"Upgraded to {target} for {item.cost} PHP. Speed x{GetSpeedMultiplier()}");
        return true;
    }

    public bool TryRepair()
    {
        if (!isBroken && durability > 50) return false;
        int cost = 300;
        if (GameManager.Instance.Money < cost) return false;
        GameManager.Instance.AddMoney(-cost);
        isBroken = false;
        durability = 100f;
        Debug.Log($"Repaired PC for {cost} PHP");
        return true;
    }

    void RefreshVisual()
    {
        if (pcSpawnPoint == null || tierPrefabs == null) return;
        foreach (Transform child in pcSpawnPoint) Destroy(child.gameObject);
        int idx = (int)currentTier;
        if (idx < tierPrefabs.Length && tierPrefabs[idx] != null)
            Instantiate(tierPrefabs[idx], pcSpawnPoint.position, pcSpawnPoint.rotation, pcSpawnPoint);
    }
}
