using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

[InitializeOnLoad]
public static class AutoProjectSetup
{
    private const string GorillaScenePath = "Assets/Scenes/Scene.unity";
    private const string UrpAssetPath = "Assets/Settings/GorillaURPAsset.asset";
    private const string UrpRendererPath = "Assets/Settings/GorillaURP_Renderer.asset";

    static AutoProjectSetup()
    {
        EditorApplication.delayCall += Setup;
    }

    private static void Setup()
    {
        EnsureUrpAssigned();
        FixBrokenMaterials();

        if (!SessionState.GetBool("GC_AutoOpenedScene", false))
        {
            SessionState.SetBool("GC_AutoOpenedScene", true);
            if (!EditorApplication.isPlayingOrWillChangePlaymode &&
                File.Exists(GorillaScenePath) &&
                EditorSceneManager.GetActiveScene().path != GorillaScenePath)
            {
                EditorSceneManager.OpenScene(GorillaScenePath, OpenSceneMode.Single);
            }
        }
    }

    private static void EnsureUrpAssigned()
    {
        if (GraphicsSettings.defaultRenderPipeline != null)
        {
            return;
        }

        RenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(UrpAssetPath);
        if (urpAsset == null)
        {
            Type urpAssetType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime");
            Type rendererDataType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRendererData, Unity.RenderPipelines.Universal.Runtime");
            if (urpAssetType == null || rendererDataType == null)
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Settings"))
            {
                AssetDatabase.CreateFolder("Assets", "Settings");
            }

            ScriptableObject rendererData = ScriptableObject.CreateInstance(rendererDataType);
            AssetDatabase.CreateAsset(rendererData, UrpRendererPath);

            MethodInfo createMethod = urpAssetType.GetMethod("Create", BindingFlags.Public | BindingFlags.Static, null, new[] { rendererDataType }, null);
            if (createMethod != null)
            {
                urpAsset = createMethod.Invoke(null, new object[] { rendererData }) as RenderPipelineAsset;
                if (urpAsset != null)
                {
                    AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
                    AssetDatabase.SaveAssets();
                }
            }
        }

        if (urpAsset != null)
        {
            GraphicsSettings.defaultRenderPipeline = urpAsset;
            QualitySettings.renderPipeline = urpAsset;
            EditorUtility.SetDirty(GraphicsSettings.GetGraphicsSettings());
            AssetDatabase.SaveAssets();
        }
    }

    private static void FixBrokenMaterials()
    {
        if (GraphicsSettings.defaultRenderPipeline == null) return;
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        bool changed = false;
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Materials" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            string sName = mat.shader != null ? mat.shader.name : "";
            bool needsFix = mat.shader == null ||
                            sName == "Hidden/InternalErrorShader" ||
                            !mat.shader.isSupported ||
                            sName == "Standard";
            if (!needsFix) continue;

            Texture tex = mat.HasProperty("_BaseMap") ? mat.GetTexture("_BaseMap")
                        : (mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null);
            Color col = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor")
                      : (mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white);

            mat.shader = urpLit;
            if (tex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            EditorUtility.SetDirty(mat);
            changed = true;
        }

        if (changed)
        {
            AssetDatabase.SaveAssets();
        }
    }
}
