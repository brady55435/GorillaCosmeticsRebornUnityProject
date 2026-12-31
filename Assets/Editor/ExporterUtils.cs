using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ExporterUtils
{
    public static PackageJSON MaterialDescriptorToJSON(MaterialDescriptor materialDescriptor)
    {
        return new PackageJSON
        {
            descriptor = new Descriptor
            {
                author = materialDescriptor.Author,
                objectName = materialDescriptor.Name,
                description = materialDescriptor.Description
            },
            config = new Config
            {
                customColors = materialDescriptor.customColours,
                disableInPublicLobbies = false
            }
        };
    }

    public static PackageJSON HatDescriptorToJSON(HatDescriptor hatDescriptor)
    {
        return new PackageJSON
        {
            descriptor = new Descriptor
            {
                author = hatDescriptor.Author,
                objectName = hatDescriptor.Name,
                description = hatDescriptor.Description
            },
            config = new Config
            {
                customColors = hatDescriptor.customColours,
                disableInPublicLobbies = false
            }
        };
    }

    public static PackageJSON HoldableDescriptorToJSON(HoldableDescriptor holdableDescriptor)
    {
        return new PackageJSON
        {
            descriptor = new Descriptor
            {
                author = holdableDescriptor.Author,
                objectName = holdableDescriptor.Name,
                description = holdableDescriptor.Description
            },
            config = new Config
            {
                customColors = holdableDescriptor.customColours,
                disableInPublicLobbies = false
            }
        };
    }

    public static PackageJSON BadgeDescriptorToJSON(BadgeDescriptor badgeDescriptor)
    {
        return new PackageJSON
        {
            descriptor = new Descriptor
            {
                author = badgeDescriptor.Author,
                objectName = badgeDescriptor.Name,
                description = badgeDescriptor.Description
            },
            config = new Config
            {
                customColors = badgeDescriptor.customColours,
                disableInPublicLobbies = false
            }
        };
    }

    public static T[] FindSceneObjects<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
        return Object.FindObjectsOfType<T>();
#endif
    }

    public static void StripColliders(GameObject root)
    {
        if (root == null) return;
        foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
        {
            Object.DestroyImmediate(collider);
        }
    }

    /// <summary>
    /// Exports a PC-only zipped cosmetic package (.hat / .gmat) containing the PC AssetBundle and package.json.
    /// </summary>
    public static void ExportPackage(GameObject gameObject, string path, string typeName, PackageJSON packageJSON)
    {
        string folderPath = Path.GetDirectoryName(path);
        string pcFileName = Path.GetFileNameWithoutExtension(path) + "_pc";
        string prefabPath = $"Assets/_{typeName}.prefab";

        if (gameObject.scene.IsValid())
        {
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
            EditorSceneManager.SaveScene(gameObject.scene);
        }

        PrefabUtility.SaveAsPrefabAsset(gameObject, prefabPath);
        AssetBundleBuild assetBundleBuild = new AssetBundleBuild
        {
            assetNames = new[] { prefabPath },
            assetBundleName = pcFileName
        };

        BuildPipeline.BuildAssetBundles(
            Application.temporaryCachePath,
            new[] { assetBundleBuild },
            BuildAssetBundleOptions.None,
            BuildTarget.StandaloneWindows64);

        EditorPrefs.SetString("currentBuildingAssetBundlePath", folderPath);

        packageJSON.androidFileName = pcFileName;
        packageJSON.pcFileName = pcFileName;
        string jsonPath = Path.Combine(Application.temporaryCachePath, "package.json");
        File.WriteAllText(jsonPath, JsonUtility.ToJson(packageJSON, true));
        AssetDatabase.DeleteAsset(prefabPath);

        string tempZip = Path.Combine(Application.temporaryCachePath, "tempZip.zip");
        if (File.Exists(tempZip))
        {
            File.Delete(tempZip);
        }

        string pcBundlePath = Path.Combine(Application.temporaryCachePath, pcFileName);
        CreateZipFile(tempZip, new List<string> { pcBundlePath, jsonPath });

        if (File.Exists(path))
        {
            File.Delete(path);
        }
        File.Move(tempZip, path);
        Object.DestroyImmediate(gameObject);
        AssetDatabase.Refresh();
    }

    /// <summary>
    /// Exports a PC-only standalone AssetBundle (.holdable / .badge) preserving its CustomCosmetics.dll descriptor.
    /// </summary>
    public static void ExportStandaloneBundle(GameObject gameObject, string path, string typeName)
    {
        string folderPath = Path.GetDirectoryName(path);
        string bundleName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant() + "_pc";
        string prefabPath = $"Assets/_{typeName}.prefab";

        if (gameObject.scene.IsValid())
        {
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
            EditorSceneManager.SaveScene(gameObject.scene);
        }

        PrefabUtility.SaveAsPrefabAsset(gameObject, prefabPath);
        AssetBundleBuild assetBundleBuild = new AssetBundleBuild
        {
            assetNames = new[] { prefabPath },
            assetBundleName = bundleName
        };

        BuildPipeline.BuildAssetBundles(
            Application.temporaryCachePath,
            new[] { assetBundleBuild },
            BuildAssetBundleOptions.None,
            BuildTarget.StandaloneWindows64);

        EditorPrefs.SetString("currentBuildingAssetBundlePath", folderPath);
        AssetDatabase.DeleteAsset(prefabPath);

        string builtBundlePath = Path.Combine(Application.temporaryCachePath, bundleName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        File.Copy(builtBundlePath, path, true);
        Object.DestroyImmediate(gameObject);
        AssetDatabase.Refresh();
    }

    public static void CreateZipFile(string fileName, IEnumerable<string> files)
    {
        using ZipArchive zip = ZipFile.Open(fileName, ZipArchiveMode.Create);
        foreach (string file in files)
        {
            if (File.Exists(file))
            {
                zip.CreateEntryFromFile(file, Path.GetFileName(file), System.IO.Compression.CompressionLevel.Optimal);
            }
        }
    }
}
