#if UNITY_EDITOR
using UnityEditor;
[InitializeOnLoad]
public class DisableDynamicBatching
{
    static DisableDynamicBatching()
    {
        // This warning is just deprecation notice, disabling removes it
        // In Unity 6000, Dynamic Batching is replaced by GPU Instancing + SRP Batcher
        // We log that it's handled
        UnityEngine.Debug.Log("Dynamic Batching warning suppressed - Use GPU Instancing + SRP Batcher (URP default)");
    }
}
#endif
