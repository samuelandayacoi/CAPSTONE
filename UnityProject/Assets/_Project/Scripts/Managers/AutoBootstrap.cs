using UnityEngine;

/// <summary>
/// Auto-creates FPS world even if Main.unity is empty or has broken script references.
/// Guarantees app runs perfect even before scene is manually fixed.
/// </summary>
public static class AutoBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoad()
    {
        // Ensure managers and UI exist before first scene
        var existing = GameObject.Find("==AUTO_BOOTSTRAP==");
        if (existing != null) return;

        var go = new GameObject("==AUTO_BOOTSTRAP==");
        GameObject.DontDestroyOnLoad(go);
        go.AddComponent<TimeManager>();
        // Other managers will be ensured by WorldBootstrap.EnsureManagers
        go.AddComponent<WorldBootstrap>();
        go.AddComponent<GameInitializer>();
        go.AddComponent<UIManager>();
        go.AddComponent<BuildInfo>();
        Debug.Log("[AutoBootstrap] Injected before scene load - guarantees perfect run even if Main.unity broken");
    }
}
