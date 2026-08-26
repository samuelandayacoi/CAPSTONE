using UnityEngine;
using System;

/// <summary>
/// Manages 10-minute day cycle (6AM-10PM = 960 game minutes in 600 real seconds).
/// 1 real sec = 1.6 game minutes (96x speed). Pauses in UI.
/// File: Assets/_Project/Scripts/Managers/TimeManager.cs:20
/// </summary>
public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;
    [Header("10min Day Config")]
    public float dayLengthRealSeconds = 600f; // 10 min = 600s
    public int dayStartHour = 6;
    public int dayEndHour = 22; // 10PM
    public float gameMinutesPerRealSecond = 1.6f; // 960 / 600

    [Header("State")]
    public float currentGameMinutes = 360f; // 6:00 AM start
    public int currentDay = 1;
    public string dayOfWeek = "TUE";
    private string[] weekDays = { "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" };
    private int dayIndex = 1;
    public bool isPaused = false;
    public float timeScale = 1f; // for UI pause

    public event Action<int, int> OnTimeChanged; // hour, minute
    public event Action OnDayChanged;
    public event Action On6AMCheck; // for weather roll

    private float lastMinute = -1;

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
        currentGameMinutes = dayStartHour * 60f;
    }

    void Update()
    {
        if (isPaused) return;
        float delta = Time.deltaTime * timeScale;
        currentGameMinutes += delta * gameMinutesPerRealSecond;

        int totalMinutes = Mathf.FloorToInt(currentGameMinutes);
        int hour = (totalMinutes / 60) % 24;
        int minute = totalMinutes % 60;

        if (minute != lastMinute)
        {
            lastMinute = minute;
            OnTimeChanged?.Invoke(hour, minute);
            // 6:00 AM check
            if (hour == 6 && minute == 0)
                On6AMCheck?.Invoke();
        }

        // Day end -> sleep to next day 6AM
        if (currentGameMinutes >= dayEndHour * 60f)
        {
            SleepToNextDay();
        }
    }

    public void SleepToNextDay()
    {
        currentDay++;
        dayIndex = (dayIndex + 1) % 7;
        dayOfWeek = weekDays[dayIndex];
        currentGameMinutes = dayStartHour * 60f;
        OnDayChanged?.Invoke();
        On6AMCheck?.Invoke();
    }

    public void AddGameMinutes(float minutes) // for Bus teleport 15m, Walk 45m
    {
        currentGameMinutes += minutes;
    }

    public string GetTimeString()
    {
        int total = Mathf.FloorToInt(currentGameMinutes);
        int hour = (total / 60) % 24;
        int minute = total % 60;
        string ampm = hour >= 12 ? "PM" : "AM";
        int displayHour = hour % 12; if (displayHour == 0) displayHour = 12;
        return $"{displayHour:00}:{minute:00} {ampm}  •  {dayOfWeek}";
    }

    public bool IsLate(int scheduledHour, int scheduledMinute, int graceMinutes = 5)
    {
        int now = Mathf.FloorToInt(currentGameMinutes);
        int scheduled = scheduledHour * 60 + scheduledMinute;
        return now > scheduled + graceMinutes;
    }

    public bool IsEarlyOrOnTime(int scheduledHour, int scheduledMinute, int earlyWindow = 10)
    {
        int now = Mathf.FloorToInt(currentGameMinutes);
        int scheduled = scheduledHour * 60 + scheduledMinute;
        return now >= scheduled - earlyWindow && now <= scheduled + 5;
    }

    public int MinutesUntil(int hour, int minute)
    {
        int target = hour * 60 + minute;
        return target - Mathf.FloorToInt(currentGameMinutes);
    }
}
