using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public bool hasUmbrella = false;
    public bool hasRaincoat = false;
    public bool hasBoots = false;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); DontDestroyOnLoad(gameObject); }

    public bool HasUmbrella() => hasUmbrella;
    public bool HasRaincoat() => hasRaincoat;

    public bool BuyUmbrella()
    {
        if (hasUmbrella) return false;
        if (GameManager.Instance.Money < 150) return false;
        GameManager.Instance.AddMoney(-150);
        hasUmbrella = true;
        return true;
    }
    public bool BuyRaincoat()
    {
        if (hasRaincoat) return false;
        if (GameManager.Instance.Money < 400) return false;
        GameManager.Instance.AddMoney(-400);
        hasRaincoat = true;
        hasBoots = true;
        return true;
    }
}
