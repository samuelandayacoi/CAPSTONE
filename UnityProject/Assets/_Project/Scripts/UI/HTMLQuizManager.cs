using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Simple HTML Quiz: Lecture quizzes. Uses ScriptableObjects.
/// </summary>
public class HTMLQuizManager : MonoBehaviour
{
    public static HTMLQuizManager Instance;
    public QuizQuestionSO[] quizzes;
    public TextMeshProUGUI questionText;
    public Button[] optionButtons;
    public TextMeshProUGUI feedbackText;
    private int currentIndex = 0;
    private int score = 0;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }

    void Start()
    {
        // Fallback quizzes if none assigned
        if (quizzes == null || quizzes.Length == 0)
        {
            Debug.Log("[Quiz] No SO assigned, using fallback");
            // Will create via code if needed
            return;
        }
        ShowQuestion(0);
    }

    public void ShowQuiz()
    {
        gameObject.SetActive(true);
        TimeManager.Instance.isPaused = true;
        ShowQuestion(0);
    }

    void ShowQuestion(int idx)
    {
        if (idx >= quizzes.Length) { FinishQuiz(); return; }
        currentIndex = idx;
        var q = quizzes[idx];
        if (questionText != null) questionText.text = q.question;
        for (int i = 0; i < optionButtons.Length && i < q.options.Length; i++)
        {
            int captured = i;
            var btn = optionButtons[i];
            btn.GetComponentInChildren<TextMeshProUGUI>().text = q.options[i];
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => Answer(captured));
            btn.gameObject.SetActive(true);
        }
        if (feedbackText != null) feedbackText.text = $"Question {idx + 1}/{quizzes.Length}";
    }

    void Answer(int idx)
    {
        var q = quizzes[currentIndex];
        bool correct = idx == q.correctIndex;
        if (correct)
        {
            score += q.gradeValue;
            GameManager.Instance.AddGrades(2f);
            if (feedbackText != null) feedbackText.text = "Correct! " + q.explanation;
            feedbackText.color = Color.green;
        }
        else
        {
            if (feedbackText != null) feedbackText.text = "Wrong! Correct: " + q.options[q.correctIndex];
            feedbackText.color = Color.red;
        }
        Invoke(nameof(NextQuestion), 1.2f);
    }

    void NextQuestion()
    {
        if (currentIndex + 1 < quizzes.Length) ShowQuestion(currentIndex + 1);
        else FinishQuiz();
    }

    void FinishQuiz()
    {
        Debug.Log($"[Quiz] Finished score {score} Grade now {GameManager.Instance.Grades}");
        TimeManager.Instance.isPaused = false;
        gameObject.SetActive(false);
    }
}
