using UnityEngine;
using TMPro;

/// <summary>
/// Lab Performance Task: timed HTML build drag-drop (simplified placeholder).
/// Player must assemble <h1><p><img> in order.
/// </summary>
public class PerformanceTaskManager : MonoBehaviour
{
    public static PerformanceTaskManager Instance;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI instructionText;
    public bool isActive = false;
    public float timeRemaining = 0f;
    private string[] correctSequence = new string[]{"<h1>", "<p>", "<img>"};
    private int currentStep = 0;

    void Awake(){ if(Instance==null) Instance=this; else Destroy(gameObject); }

    public void StartTask(float duration = 480f)
    {
        gameObject.SetActive(true);
        TimeManager.Instance.isPaused = true;
        isActive = true;
        timeRemaining = duration;
        currentStep = 0;
        if(instructionText!=null) instructionText.text = "Lab Task: Build Hello Page - Drag <h1> -> <p> -> <img> in order";
    }

    void Update()
    {
        if(!isActive) return;
        timeRemaining -= Time.deltaTime;
        if(timerText!=null) timerText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}s";
        if(timeRemaining<=0)
        {
            FailTask();
        }
        // Simulate via keys 1,2,3 for prototype
        if(Input.GetKeyDown(KeyCode.Alpha1)) TryPlace("<h1>");
        if(Input.GetKeyDown(KeyCode.Alpha2)) TryPlace("<p>");
        if(Input.GetKeyDown(KeyCode.Alpha3)) TryPlace("<img>");
    }

    void TryPlace(string tag)
    {
        if(correctSequence[currentStep]==tag)
        {
            currentStep++;
            if(instructionText!=null) instructionText.text = $"Good! {tag} placed {currentStep}/{correctSequence.Length}";
            if(currentStep >= correctSequence.Length)
            {
                CompleteTask();
            }
        }
        else
        {
            if(instructionText!=null) instructionText.text = $"Wrong! Need {correctSequence[currentStep]} not {tag}";
            GameManager.Instance.AddGrades(-1f);
        }
    }

    void CompleteTask()
    {
        isActive=false;
        float timeBonus = Mathf.Clamp(timeRemaining/480f, 0, 1) * 5f;
        GameManager.Instance.AddGrades(8f + timeBonus);
        if(instructionText!=null) instructionText.text = $"Perfect! Grade +{8+timeBonus:0}. PC speed x{PCSystem.Instance.GetSpeedMultiplier()} helped.";
        Invoke(nameof(Close), 2f);
    }

    void FailTask()
    {
        isActive=false;
        GameManager.Instance.AddGrades(-5f);
        if(instructionText!=null) instructionText.text = "Time up! Lab failed -5";
        Invoke(nameof(Close), 2f);
    }

    void Close()
    {
        gameObject.SetActive(false);
        TimeManager.Instance.isPaused=false;
        isActive=false;
    }
}
