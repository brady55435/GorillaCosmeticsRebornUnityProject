using UnityEditor;
using UnityEngine;

public class CompileShirtWindow : EditorWindow
{
    private GameObject selectedShirtRoot;
    private string shirtName = "NewShirt";

    [MenuItem("Window/GorillaCosmetics/Shirt Exporter")]
    public static void ShowWindow()
    {
        GetWindow(typeof(CompileShirtWindow), false, "Shirt Exporter", false);
    }

    private void CreateExampleShirt()
    {
        GameObject root = new GameObject("NewShirt");
        string[] boneParts = { "Body", "LeftUpper", "RightUpper", "LeftLower", "RightLower" };
        foreach (string partName in boneParts)
        {
            GameObject part = new GameObject(partName);
            part.transform.SetParent(root.transform, false);
        }

        GameObject torsoCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        torsoCube.name = "ShirtMesh";
        torsoCube.transform.SetParent(root.transform.Find("Body"), false);
        torsoCube.transform.localScale = new Vector3(0.35f, 0.35f, 0.25f);

        Undo.RegisterCreatedObjectUndo(root, "Create Example Shirt");
        Selection.activeGameObject = root;
        selectedShirtRoot = root;
        shirtName = root.name;
    }

    private void OnGUI()
    {
        float width = EditorGUIUtility.currentViewWidth - 36f;
        GUILayout.Label("Shirts (.gshirt) — PC Only", EditorStyles.boldLabel);
        if (GUILayout.Button("+ Create Example Shirt", GUILayout.Height(22)))
        {
            CreateExampleShirt();
        }
        GUILayout.Space(8);

        selectedShirtRoot = (GameObject)EditorGUILayout.ObjectField("Shirt Root Object", selectedShirtRoot, typeof(GameObject), true, GUILayout.Width(width));
        shirtName = EditorGUILayout.TextField("Shirt Name", shirtName, GUILayout.Width(width));
        GUILayout.Space(8);

        EditorGUILayout.HelpBox(
            "Put your meshes under child objects named: Body, Head, LeftUpper, RightUpper, LeftLower, RightLower, LeftHand, RightHand.",
            MessageType.Info);
        GUILayout.Space(8);

        if (GUILayout.Button("Export " + (string.IsNullOrWhiteSpace(shirtName) ? "Shirt" : shirtName) + ".gshirt", GUILayout.Width(width), GUILayout.Height(24)))
        {
            if (selectedShirtRoot == null)
            {
                EditorUtility.DisplayDialog("Exportation Failed!", "Assign a Shirt Root Object first (or click '+ Create Example Shirt').", "OK");
                return;
            }

            string exportName = string.IsNullOrWhiteSpace(shirtName) ? selectedShirtRoot.name : shirtName;
            string path = EditorUtility.SaveFilePanel("Save shirt file", "", exportName + ".gshirt", "gshirt");
            if (!string.IsNullOrEmpty(path))
            {
                GameObject clone = Instantiate(selectedShirtRoot);
                ExporterUtils.StripColliders(clone);
                ExporterUtils.ExportStandaloneBundle(clone, path, "Shirt");
                EditorUtility.DisplayDialog("Exportation Successful!", "Saved " + exportName + ".gshirt", "OK");
            }
        }
    }
}
