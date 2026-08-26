using UnityEngine;

/// <summary>
/// 7-11 Shift 16:00-18:00, scan minigame, +75 per sale.
/// File: Assets/_Project/Scripts/Managers/WorkManager.cs
/// </summary>
public class WorkManager : MonoBehaviour
{
    public static WorkManager Instance;
    public bool isOnShift = false;
    public float shiftStart = 16 * 60; // 960
    public float shiftEnd = 18 * 60; // 1080
    public int salesCompleted = 0;
    public int salesRequired = 10;
    public int payPerSale = 75;

    public GameObject customerPrefab;
    public Transform customerSpawn;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); DontDestroyOnLoad(gameObject); }

    void Update()
    {
        if (TimeManager.Instance == null) return;
        float now = TimeManager.Instance.currentGameMinutes % (24 * 60);
        bool shouldBeOnShift = now >= shiftStart && now < shiftEnd && (WeatherManager.Instance == null || !WeatherManager.Instance.workCanceled);

        if (shouldBeOnShift && !isOnShift)
            StartShift();
        else if (!shouldBeOnShift && isOnShift)
            EndShift();
    }

    void StartShift()
    {
        isOnShift = true;
        salesCompleted = 0;
        Debug.Log($"[Work] Shift START 16:00 - Need {salesRequired} sales @ {payPerSale} PHP");
        SpawnCustomer();
    }

    void EndShift()
    {
        isOnShift = false;
        int total = salesCompleted * payPerSale;
        Debug.Log($"[Work] Shift END 18:00 - Completed {salesCompleted}/{salesRequired} -> Earned {total} PHP");
        if (salesCompleted < salesRequired) Debug.LogWarning("Shift incomplete - penalty?");
    }

    public void OnSaleCompleted()
    {
        if (!isOnShift) return;
        salesCompleted++;
        GameManager.Instance.AddMoney(payPerSale);
        GameManager.Instance.AddEnergy(-4);
        Debug.Log($"[Work] Sale {salesCompleted}/{salesRequired} +{payPerSale} PHP = {GameManager.Instance.Money}");
        if (salesCompleted < salesRequired)
            SpawnCustomer();
        else
            Debug.Log("[Work] All sales done! Shift complete early.");
    }

    void SpawnCustomer()
    {
        if (customerPrefab != null && customerSpawn != null)
            Instantiate(customerPrefab, customerSpawn.position, customerSpawn.rotation);
        else
        {
            // Fallback: create cube customer
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Customer";
            Vector3 pos = customerSpawn != null ? customerSpawn.position : new Vector3(14, 1.1f, 17);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1, 1, 1);
            var r = go.GetComponent<Renderer>(); if (r != null) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = new Color(0.1f, 0.13f, 0.5f); r.material = m; }
            go.AddComponent<CustomerInteract>();
            // Ensure collider is trigger?
        }
    }
}
