using UnityEngine;

/// <summary>
/// Ensures all managers exist even if scene is empty.
/// Attach to Bootstrap object.
/// </summary>
public class GameInitializer : MonoBehaviour
{
    void Awake()
    {
        // Ensure UIManager
        if (FindObjectOfType<UIManager>() == null)
        {
            var uiGO = new GameObject("UIManager");
            uiGO.AddComponent<UIManager>();
        }
        // Ensure WorkManager
        if (FindObjectOfType<WorkManager>() == null)
        {
            var wm = new GameObject("WorkManager");
            wm.AddComponent<WorkManager>();
        }
        // Ensure HTML managers (hidden)
        if (FindObjectOfType<HTMLQuizManager>() == null)
        {
            var q = new GameObject("HTMLQuizManager");
            q.AddComponent<HTMLQuizManager>();
            q.SetActive(false);
        }
        if (FindObjectOfType<PerformanceTaskManager>() == null)
        {
            var p = new GameObject("PerformanceTaskManager");
            p.AddComponent<PerformanceTaskManager>();
            p.SetActive(false);
        }
    }
}
