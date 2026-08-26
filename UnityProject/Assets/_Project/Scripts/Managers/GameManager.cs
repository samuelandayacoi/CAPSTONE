using UnityEngine;

/// <summary>
/// Core save: Money, Grades, Energy. Grade minus on late.
/// File: Assets/_Project/Scripts/Managers/GameManager.cs:15
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Stats")]
    public int Money = 1250;
    public float Grades = 87f; // B+
    public float Energy = 75f;
    public int lateCount = 1;
    public int maxLateBeforeFail = 3;

    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        Money = Mathf.Max(0, Money);
    }

    public void AddGrades(float delta)
    {
        Grades = Mathf.Clamp(Grades + delta, 0, 100);
    }

    public void AddEnergy(float delta)
    {
        Energy = Mathf.Clamp(Energy + delta, 0, 100);
    }

    public void OnLateForClass()
    {
        if (WeatherManager.Instance != null && WeatherManager.Instance.schoolCanceled) return; // no penalty if canceled
        AddGrades(-5f);
        lateCount++;
        Debug.Log($"LATE! Grade -5 -> {Grades} Late {lateCount}/{maxLateBeforeFail}");
        if (lateCount >= maxLateBeforeFail)
            Debug.LogWarning("Too many lates - risk failing!");
    }

    public void OnCompleteSale(int pay = 75)
    {
        AddMoney(pay);
        AddEnergy(-5);
    }

    public string GetGradeLetter()
    {
        if (Grades >= 90) return "A";
        if (Grades >= 80) return "B+";
        if (Grades >= 70) return "B";
        if (Grades >= 60) return "C";
        return "F";
    }
}
