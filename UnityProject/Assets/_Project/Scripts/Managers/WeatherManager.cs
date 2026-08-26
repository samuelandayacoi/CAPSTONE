using UnityEngine;
using System;

/// <summary>
/// Heavy Rain 30% overall -> then 60% independent cancel for school/work.
/// At 6:00 AM roll. Controls particles + flood.
/// File: Assets/_Project/Scripts/Managers/WeatherManager.cs:35
/// </summary>
public enum WeatherType { Sunny, LightRain, HeavyRain }

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance;
    [Header("Weather State")]
    public WeatherType currentWeather = WeatherType.Sunny;
    public bool isFloodLevel1 = false; // LightRain
    public bool isFloodLevel2 = false; // HeavyRain
    public bool schoolCanceled = false;
    public bool workCanceled = false;

    [Header("Chances")]
    [Range(0,1)] public float heavyRainChance = 0.3f;
    [Range(0,1)] public float lightRainChance = 0.3f;
    [Range(0,1)] public float cancelChance = 0.6f; // independent

    [Header("VFX")]
    public GameObject rainParticlesLight; // GameObject with ParticleSystem (avoid module dependency)
    public GameObject rainParticlesHeavy;
    public GameObject floodWaterPlane; // raise Y for flood

    public event Action<WeatherType> OnWeatherChanged;
    public event Action<bool, bool> OnCancellationAnnounced; // school, work

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        if (TimeManager.Instance != null)
            TimeManager.Instance.On6AMCheck += RollWeather;
    }

    void OnDisable()
    {
        if (TimeManager.Instance != null)
            TimeManager.Instance.On6AMCheck -= RollWeather;
    }

    void Start()
    {
        RollWeather();
    }

    public void RollWeather()
    {
        float r = UnityEngine.Random.value;
        if (r < heavyRainChance)
            currentWeather = WeatherType.HeavyRain;
        else if (r < heavyRainChance + lightRainChance)
            currentWeather = WeatherType.LightRain;
        else
            currentWeather = WeatherType.Sunny;

        schoolCanceled = false;
        workCanceled = false;
        isFloodLevel1 = false;
        isFloodLevel2 = false;

        if (currentWeather == WeatherType.HeavyRain)
        {
            schoolCanceled = UnityEngine.Random.value < cancelChance;
            workCanceled = UnityEngine.Random.value < cancelChance;
            isFloodLevel2 = true;
        }
        else if (currentWeather == WeatherType.LightRain)
        {
            isFloodLevel1 = true;
        }

        ApplyVFX();
        OnWeatherChanged?.Invoke(currentWeather);
        OnCancellationAnnounced?.Invoke(schoolCanceled, workCanceled);

        // Phone notification (also update AnnouncementBannerUI)
        string msg = currentWeather == WeatherType.HeavyRain
            ? $"ANNOUNCEMENT 6AM: School {(schoolCanceled ? "CANCELED" : "OPEN")}  •  7/11 {(workCanceled ? "CANCELED" : "OPEN")}  (60% independent roll)"
            : currentWeather == WeatherType.LightRain
                ? "ANNOUNCEMENT: Classes OPEN • 7/11 OPEN • Gear: Umbrella OK"
                : "ANNOUNCEMENT: Sunny - No gear needed";
        Debug.Log(msg + $" | Weather: {currentWeather} FloodLv2:{isFloodLevel2}");
    }

    void ApplyVFX()
    {
        if (rainParticlesLight != null) rainParticlesLight.SetActive(currentWeather == WeatherType.LightRain);
        if (rainParticlesHeavy != null) rainParticlesHeavy.SetActive(currentWeather == WeatherType.HeavyRain);
        if (floodWaterPlane != null)
        {
            Vector3 pos = floodWaterPlane.transform.position;
            if (isFloodLevel2) pos.y = 0.2f;
            else if (isFloodLevel1) pos.y = -0.15f;
            else pos.y = -0.6f;
            floodWaterPlane.transform.position = pos;
            floodWaterPlane.SetActive(isFloodLevel1 || isFloodLevel2);
        }
    }

    public bool RequiresRaincoat()
    {
        return currentWeather == WeatherType.HeavyRain;
    }

    public bool RequiresUmbrella()
    {
        return currentWeather == WeatherType.LightRain || currentWeather == WeatherType.HeavyRain;
    }

    // Called by Player when trying to leave house
    public bool CanGoOutside(bool hasUmbrella, bool hasRaincoat)
    {
        if (currentWeather == WeatherType.HeavyRain)
            return hasRaincoat; // Umbrella insufficient -> would get Sick
        if (currentWeather == WeatherType.LightRain)
            return hasUmbrella;
        return true;
    }

    public string GetGearRequirementText()
    {
        if (currentWeather == WeatherType.HeavyRain) return "Gear: RAINCOAT REQUIRED • Umbrella = Sick";
        if (currentWeather == WeatherType.LightRain) return "Gear: Umbrella OK";
        return "Gear: No rain";
    }
}
