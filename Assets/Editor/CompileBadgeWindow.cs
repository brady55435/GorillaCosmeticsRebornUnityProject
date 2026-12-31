using UnityEditor;
using UnityEngine;

public class CompileBadgeWindow : EditorWindow
{
    private BadgeDescriptor[] items;
    public Vector2 scrollPosition = Vector2.zero;

    [MenuItem("Window/GorillaCosmetics/Badge Exporter")]
    public static void ShowWindow()
    {
        GetWindow(typeof(CompileBadgeWindow), false, "Badge Exporter", false);
    }

    private void OnFocus()
    {
        items = ExporterUtils.FindSceneObjects<BadgeDescriptor>();
    }

    private void OnGUI()
    {
        if (items == null) OnFocus();

        float width = EditorGUIUtility.currentViewWidth - 36f;
        scrollPosition = GUILayout.BeginScrollView(scrollPosition);
        GUILayout.Label("Badges (.badge) — PC Only", EditorStyles.boldLabel);
        GUILayout.Space(8);

        foreach (BadgeDescriptor item in items)
        {
            if (item == null) continue;

            GUILayout.Label("GameObject: " + item.gameObject.name, EditorStyles.boldLabel);
            item.Author = EditorGUILayout.TextField("Author", item.Author, GUILayout.Width(width));
            item.Name = EditorGUILayout.TextField("Badge Name", item.Name, GUILayout.Width(width));
            item.Description = EditorGUILayout.TextField("Description", item.Description, GUILayout.Width(width));
            item.customColours = EditorGUILayout.Toggle("Custom Colours", item.customColours, GUILayout.Width(width));

            string exportName = string.IsNullOrWhiteSpace(item.Name) ? item.gameObject.name : item.Name;
            if (GUILayout.Button("Export " + exportName + ".badge", GUILayout.Width(width), GUILayout.Height(22)))
            {
                string path = EditorUtility.SaveFilePanel("Save badge file", "", exportName + ".badge", "badge");
                if (!string.IsNullOrEmpty(path))
                {
                    EditorUtility.SetDirty(item);
                    GameObject clone = Instantiate(item.gameObject);
                    ExporterUtils.StripColliders(clone);

                    ExporterUtils.ExportStandaloneBundle(clone, path, "Badge");
                    EditorUtility.DisplayDialog("Exportation Successful!", "Saved " + exportName + ".badge", "OK");
                }
            }
            GUILayout.Space(12);
        }

        GUILayout.EndScrollView();
    }
}
