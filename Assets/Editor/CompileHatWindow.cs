using UnityEditor;
using UnityEngine;

public class CompileHatWindow : EditorWindow
{
    private HatDescriptor[] items;
    public Vector2 scrollPosition = Vector2.zero;

    [MenuItem("Window/GorillaCosmetics/Hat Exporter")]
    public static void ShowWindow()
    {
        GetWindow(typeof(CompileHatWindow), false, "Hat Exporter", false);
    }

    private void OnFocus()
    {
        items = ExporterUtils.FindSceneObjects<HatDescriptor>();
    }

    private void CreateExampleHat()
    {
        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cube);
        root.name = "NewHat";
        root.transform.localScale = Vector3.one * 0.25f;
        HatDescriptor desc = root.AddComponent<HatDescriptor>();
        desc.Name = "NewHat";
        desc.Author = "YourName";
        Undo.RegisterCreatedObjectUndo(root, "Create Example Hat");
        Selection.activeGameObject = root;
        OnFocus();
    }

    private void OnGUI()
    {
        if (items == null) OnFocus();

        float width = EditorGUIUtility.currentViewWidth - 36f;
        GUILayout.Label("Hats (.hat) — PC Only", EditorStyles.boldLabel);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh", GUILayout.Height(22))) OnFocus();
        if (GUILayout.Button("+ Create Example Hat", GUILayout.Height(22))) CreateExampleHat();
        GUILayout.EndHorizontal();
        GUILayout.Space(8);

        if (items == null || items.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "No HatDescriptor found in the active scene.\nClick '+ Create Example Hat' above or attach HatDescriptor to a GameObject.",
                MessageType.Info);
            return;
        }

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);
        foreach (HatDescriptor item in items)
        {
            if (item == null) continue;

            GUILayout.Label("GameObject: " + item.gameObject.name, EditorStyles.boldLabel);
            item.Author = EditorGUILayout.TextField("Author", item.Author, GUILayout.Width(width));
            item.Name = EditorGUILayout.TextField("Hat Name", item.Name, GUILayout.Width(width));
            item.Description = EditorGUILayout.TextField("Description", item.Description, GUILayout.Width(width));
            item.customColours = EditorGUILayout.Toggle("Custom Colours", item.customColours, GUILayout.Width(width));

            string exportName = string.IsNullOrWhiteSpace(item.Name) ? item.gameObject.name : item.Name;
            if (GUILayout.Button("Export " + exportName + ".hat", GUILayout.Width(width), GUILayout.Height(22)))
            {
                string path = EditorUtility.SaveFilePanel("Save hat file", "", exportName + ".hat", "hat");
                if (!string.IsNullOrEmpty(path))
                {
                    EditorUtility.SetDirty(item);
                    GameObject clone = Instantiate(item.gameObject);
                    ExporterUtils.StripColliders(clone);
                    HatDescriptor clonedDesc = clone.GetComponent<HatDescriptor>();
                    if (clonedDesc != null) DestroyImmediate(clonedDesc);

                    ExporterUtils.ExportPackage(clone, path, "Hat", ExporterUtils.HatDescriptorToJSON(item));
                    EditorUtility.DisplayDialog("Exportation Successful!", "Saved " + exportName + ".hat", "OK");
                }
            }
            GUILayout.Space(12);
        }

        GUILayout.EndScrollView();
    }
}
