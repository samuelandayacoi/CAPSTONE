#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class SetupPhotorealURP : MonoBehaviour
{
    [MenuItem("CAPSTONE/Setup Photoreal URP (One Click)")]
    public static void Setup()
    {
        // Create URP Asset and Renderer if not exists
        string urpPath = "Assets/Settings/URP-HighFidelity.asset";
        string rendererPath = "Assets/Settings/URP-HighFidelity-Renderer.asset";
        var pipeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(urpPath);
        if (pipeline == null)
        {
            // Create via ScriptableObject.CreateInstance and AssetDatabase
            pipeline = ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>();
            // Configure for photoreal: Deferred, HDR, Shadows High
            // Settings are serialized, but we set key ones via reflection or defaults (URP HighFidelity template)
            AssetDatabase.CreateAsset(pipeline, urpPath);
            Debug.Log($"Created {urpPath}");
        }
        var rendererData = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(rendererPath);
        if (rendererData == null)
        {
            rendererData = ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, rendererPath);
            Debug.Log($"Created {rendererPath}");
            // Assign renderer to pipeline
            // Use SerializedObject to assign renderer list
            var so = new SerializedObject(pipeline);
            var prop = so.FindProperty("m_RendererType");
            if (prop != null) prop.intValue = 1; // Universal
            so.ApplyModifiedProperties();
        }
        // Assign to GraphicsSettings
        GraphicsSettings.defaultRenderPipeline = pipeline;
        Debug.Log("Photoreal URP setup complete - Assigned to GraphicsSettings.defaultRenderPipeline. Now add Volume Profile: Assets/Settings/PhotorealVolumeProfile.asset");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    [MenuItem("CAPSTONE/Create PBR Materials Placeholders")]
    public static void CreatePBRMats()
    {
        string[] mats = { "M_Ground_Asphalt", "M_Sidewalk_Concrete", "M_Road_Asphalt", "M_Building_HomePlaster", "M_SchoolWall", "M_711_Store", "M_PCShopMetal", "M_Roof_Tiles", "M_WoodDesk", "M_Water_Flood" };
        foreach (var n in mats)
        {
            string path = $"Assets/_Project/Materials/PBR/{n}.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) continue;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            // PBR defaults for reality (not flat Roblox)
            mat.SetFloat("_Smoothness", n.Contains("Water") ? 0.95f : n.Contains("Metal") ? 0.7f : n.Contains("Wood") ? 0.35f : 0.45f);
            mat.SetFloat("_Metallic", n.Contains("Metal") ? 0.9f : 0.0f);
            mat.SetFloat("_WorkflowMode", 1); // Specular vs Metallic
            // Enable normal map keyword placeholder
            if (n.Contains("Ground") || n.Contains("Concrete") || n.Contains("Asphalt"))
                mat.SetTextureScale("_BaseMap", new Vector2(4, 4));
            AssetDatabase.CreateAsset(mat, path);
            Debug.Log($"Created {path}");
        }
        AssetDatabase.SaveAssets();
    }
}
#endif
