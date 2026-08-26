using UnityEngine;

/// <summary>
/// Distinguishes Lecture (Quiz) vs Laboratory (Timed HTML Build) vs TakeHome (Home PC).
/// File: Assets/_Project/Scripts/Managers/AcademicManager.cs:50
/// </summary>
public enum ClassType { Lecture, Laboratory, TakeHome }

[System.Serializable]
public class ScheduleEntry
{
    public string day; // MON, TUE...
    public ClassType type;
    public int startHour;
    public int startMinute;
    public int durationMinutes = 90;
    public string room = "Room 101";
}

public class AcademicManager : MonoBehaviour
{
    public static AcademicManager Instance;
    public ScheduleEntry[] weeklySchedule = new ScheduleEntry[]
    {
        new ScheduleEntry{ day="MON", type=ClassType.Lecture, startHour=10, startMinute=30, room="Lecture Hall" },
        new ScheduleEntry{ day="TUE", type=ClassType.Laboratory, startHour=13, startMinute=0, room="Lab Com-2" },
        new ScheduleEntry{ day="WED", type=ClassType.Lecture, startHour=10, startMinute=30 },
        new ScheduleEntry{ day="THU", type=ClassType.Laboratory, startHour=13, startMinute=0 },
        new ScheduleEntry{ day="FRI", type=ClassType.TakeHome, startHour=19, startMinute=0, room="Home PC" },
    };

    public bool isInClass = false;
    public float labTimer = 0f; // for Lab timed task (8 mins real -> 480s or 8 game mins scaled)
    public bool labTimedTaskActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    public ScheduleEntry GetNextClass()
    {
        string today = TimeManager.Instance.dayOfWeek;
        int now = Mathf.FloorToInt(TimeManager.Instance.currentGameMinutes);
        foreach (var s in weeklySchedule)
        {
            if (s.day != today) continue;
            int sched = s.startHour * 60 + s.startMinute;
            if (sched >= now) return s;
        }
        return null;
    }

    public void TryAttendClass()
    {
        var next = GetNextClass();
        if (next == null) { Debug.Log("No class now"); return; }

        // Check if within window
        int now = Mathf.FloorToInt(TimeManager.Instance.currentGameMinutes);
        int sched = next.startHour * 60 + next.startMinute;
        bool late = now > sched + 5;
        bool early = now >= sched - 10;

        if (late)
        {
            GameManager.Instance.OnLateForClass();
        }

        if (next.type == ClassType.Lecture)
        {
            // Open Quiz UI
            Debug.Log($"Attending LECTURE at {sched/60}:{sched%60:00} Early:{early} Late:{late}");
            // QuizManager.Instance.ShowQuiz();
            GameManager.Instance.AddGrades(2f); // small bonus for attending early
        }
        else if (next.type == ClassType.Laboratory)
        {
            Debug.Log($"Starting LABORATORY timed task (8 real mins)");
            labTimedTaskActive = true;
            labTimer = 480f; // 8*60 real seconds
            // LabUIManager.Instance.StartBuildTask();
        }
        else if (next.type == ClassType.TakeHome)
        {
            // Requires Home PC durability check
            if (PCSystem.Instance != null && !PCSystem.Instance.CanUsePC())
            {
                Debug.LogWarning("PC Broken! Cannot do TakeHome - Repair at PC Shop first");
                GameManager.Instance.AddGrades(-8f);
                return;
            }
            Debug.Log("Doing TakeHome on Home PC - speed depends on PC tier");
            float timeMult = PCSystem.Instance != null ? PCSystem.Instance.GetSpeedMultiplier() : 1f;
            // Task completion time = base / multiplier
        }
    }

    void Update()
    {
        if (labTimedTaskActive)
        {
            labTimer -= Time.deltaTime;
            if (labTimer <= 0)
            {
                labTimedTaskActive = false;
                Debug.Log("Lab time up! Submit");
                // Auto-grade
                GameManager.Instance.AddGrades(-3f); // if not submitted
            }
        }
    }
}
