using UnityEngine;
using TMPro;

/// <summary>
/// Digital Casio watch HUD + world wrist watch.
/// File: Assets/_Project/Scripts/UI/WatchUI.cs:80
/// </summary>
public class WatchUI : MonoBehaviour
{
    public TextMeshProUGUI timeText; // 10:24:37
    public TextMeshProUGUI dateText; // TUE 09/12
    public TextMeshProUGUI nextText; // NEXT: Lecture 10:30 (6m)
    public TextMeshProUGUI announcementText;
    public GameObject floodIcon;
    public GameObject enlargePanel; // TAB to enlarge

    void OnEnable()
    {
        if (TimeManager.Instance != null) TimeManager.Instance.OnTimeChanged += UpdateTime;
        if (WeatherManager.Instance != null) WeatherManager.Instance.OnCancellationAnnounced += UpdateAnnouncement;
    }

    void UpdateTime(int hour, int minute)
    {
        if (timeText != null) timeText.text = TimeManager.Instance.GetTimeString();
        if (dateText != null) dateText.text = $"{TimeManager.Instance.dayOfWeek}  Day {TimeManager.Instance.currentDay}";
        var next = AcademicManager.Instance != null ? AcademicManager.Instance.GetNextClass() : null;
        if (next != null && nextText != null)
        {
            int mins = TimeManager.Instance.MinutesUntil(next.startHour, next.startMinute);
            string status = mins < 0 ? "NOW!" : $"{mins}m";
            nextText.text = $"NEXT: {next.type} {next.startHour:00}:{next.startMinute:00} ({status})";
            nextText.color = mins < 0 && mins > -5 ? Color.green : (mins < 5 ? Color.yellow : Color.white);
        }
        if (floodIcon != null) floodIcon.SetActive(WeatherManager.Instance != null && WeatherManager.Instance.isFloodLevel2);
    }

    void UpdateAnnouncement(bool schoolCanceled, bool workCanceled)
    {
        if (announcementText == null) return;
        string s = schoolCanceled ? "CANCELED" : "OPEN";
        string w = workCanceled ? "CANCELED" : "OPEN";
        announcementText.text = $"ANNOUNCEMENT 6AM: School {s}  •  7/11 {w}  (60% independent)";
        announcementText.color = (schoolCanceled || workCanceled) ? Color.red : Color.black;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && enlargePanel != null)
            enlargePanel.SetActive(!enlargePanel.activeSelf);

        // Live seconds for casio effect
        if (timeText != null)
        {
            int sec = Mathf.FloorToInt(Time.time) % 60;
            string baseTime = TimeManager.Instance.GetTimeString();
            timeText.text = baseTime.Split('•')[0].Trim() + $":{sec:00}";
        }
    }
}
