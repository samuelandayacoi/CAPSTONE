using UnityEngine;

/// <summary>
/// Pay + Teleport bus (50 PHP, 15 game minutes) vs Walk (free, 45 game minutes).
/// File: Assets/_Project/Scripts/Managers/TransportManager.cs:40
/// </summary>
public class TransportManager : MonoBehaviour
{
    public static TransportManager Instance;
    [Header("Costs")]
    public int busCost = 50;
    public float busTimeCost = 15f; // game minutes
    public float walkTimeCost = 45f; // game minutes
    public float walkSpeedMultiplierInFloodWithoutGear = 0.6f;

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    public bool TryTakeBus(Transform busStop, Transform school, Transform home)
    {
        if (GameManager.Instance.Money < busCost)
        {
            Debug.Log("Not enough money for bus!");
            return false;
        }
        GameManager.Instance.AddMoney(-busCost);
        // Time advance + fade
        TimeManager.Instance.AddGameMinutes(busTimeCost);
        // Teleport with fade (call FadeManager if exists)
        if (FadeManager.Instance != null)
            FadeManager.Instance.FadeTeleport(busStop, school);
        else
            busStop.position = school.position; // fallback
        Debug.Log($"Took BUS: -{busCost} PHP, +{busTimeCost} mins -> Arrive {TimeManager.Instance.GetTimeString()}");
        return true;
    }

    public void WalkTo(Transform from, Transform to)
    {
        TimeManager.Instance.AddGameMinutes(walkTimeCost);
        from.position = to.position;
        Debug.Log($"Walked: +{walkTimeCost} mins -> Arrive {TimeManager.Instance.GetTimeString()}");

        // Flood slow if no gear
        if ((WeatherManager.Instance.isFloodLevel1 || WeatherManager.Instance.isFloodLevel2)
            && !InventoryManager.Instance.HasRaincoat())
        {
            Debug.Log("Flood slow! Wet and Sick risk.");
            GameManager.Instance.AddEnergy(-10);
        }
    }

    public string GetArrivalPrediction(int scheduledHour, int scheduledMinute, bool viaBus)
    {
        float cost = viaBus ? busTimeCost : walkTimeCost;
        int now = Mathf.FloorToInt(TimeManager.Instance.currentGameMinutes);
        int arrival = now + Mathf.RoundToInt(cost);
        int scheduled = scheduledHour * 60 + scheduledMinute;
        int diff = arrival - scheduled;
        if (diff <= 5 && diff >= -10) return $"Arrive {arrival/60:00}:{arrival%60:00} (EARLY)";
        if (diff > 5) return $"Arrive {arrival/60:00}:{arrival%60:00} (LATE -5 Grade)";
        return $"Arrive {arrival/60:00}:{arrival%60:00}";
    }
}
