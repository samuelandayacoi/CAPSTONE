using UnityEngine;

[CreateAssetMenu(fileName = "Quiz_HTML_", menuName = "CAPSTONE/HTML Quiz")]
public class QuizQuestionSO : ScriptableObject
{
    public string question = "Which tag creates a heading?";
    public string[] options = new string[]{"<p>", "<h1>", "<div>", "<img>"};
    public int correctIndex = 1;
    public string explanation = "<h1> to <h6> are headings";
    public int gradeValue = 5;
}
