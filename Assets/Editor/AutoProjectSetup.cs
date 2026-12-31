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
}
