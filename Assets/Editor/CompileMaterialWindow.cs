using UnityEditor;
using UnityEngine;

public class CompileMaterialWindow : EditorWindow
{
    private MaterialDescriptor[] items;
    public Vector2 scrollPosition = Vector2.zero;

    [MenuItem("Window/GorillaCosmetics/Material Exporter")]
    public static void ShowWindow()
    {
        GetWindow(typeof(CompileMaterialWindow), false, "Material Exporter", false);
    }

    private void OnFocus()
    {
        items = ExporterUtils.FindSceneObjects<MaterialDescriptor>();
    }

    private void OnGUI()
    {
        if (items == null) OnFocus();

        float width = EditorGUIUtility.currentViewWidth - 36f;
        scrollPosition = GUILayout.BeginScrollView(scrollPosition);
        GUILayout.Label("Materials (.gmat) — PC Only", EditorStyles.boldLabel);
        GUILayout.Space(8);

        foreach (MaterialDescriptor item in items)
        {
            if (item == null) continue;

            GUILayout.Label("GameObject: " + item.gameObject.name, EditorStyles.boldLabel);
            item.Author = EditorGUILayout.TextField("Author", item.Author, GUILayout.Width(width));
            item.Name = EditorGUILayout.TextField("Material Name", item.Name, GUILayout.Width(width));
            item.Description = EditorGUILayout.TextField("Description", item.Description, GUILayout.Width(width));
            item.customColours = EditorGUILayout.Toggle("Custom Colours", item.customColours, GUILayout.Width(width));

            string exportName = string.IsNullOrWhiteSpace(item.Name) ? item.gameObject.name : item.Name;
            if (GUILayout.Button("Export " + exportName + ".gmat", GUILayout.Width(width), GUILayout.Height(22)))
            {
                Renderer srcRenderer = item.gameObject.GetComponentInChildren<Renderer>(true);
                if (srcRenderer == null || srcRenderer.sharedMaterial == null)
                {
                    EditorUtility.DisplayDialog("Exportation Failed!", "No Renderer/Material found on " + item.gameObject.name, "OK");
                    continue;
                }

                string path = EditorUtility.SaveFilePanel("Save material file", "", exportName + ".gmat", "gmat");
                if (!string.IsNullOrEmpty(path))
                {
                    EditorUtility.SetDirty(item);
                    GameObject tempMaterialObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    tempMaterialObject.GetComponent<MeshRenderer>().sharedMaterial = srcRenderer.sharedMaterial;
                    ExporterUtils.StripColliders(tempMaterialObject);

                    ExporterUtils.ExportPackage(tempMaterialObject, path, "Material", ExporterUtils.MaterialDescriptorToJSON(item));
                    EditorUtility.DisplayDialog("Exportation Successful!", "Saved " + exportName + ".gmat", "OK");
                }
            }
            GUILayout.Space(12);
        }

        GUILayout.EndScrollView();
    }
}
