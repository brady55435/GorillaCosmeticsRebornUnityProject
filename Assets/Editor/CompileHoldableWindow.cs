using UnityEditor;
using UnityEngine;

public class CompileHoldableWindow : EditorWindow
{
    private HoldableDescriptor[] items;
    public Vector2 scrollPosition = Vector2.zero;

    [MenuItem("Window/GorillaCosmetics/Holdable Exporter")]
    public static void ShowWindow()
    {
        GetWindow(typeof(CompileHoldableWindow), false, "Holdable Exporter", false);
    }

    private void OnFocus()
    {
        items = ExporterUtils.FindSceneObjects<HoldableDescriptor>();
    }

    private void CreateExampleHoldable()
    {
        GameObject root = new GameObject("NewHoldable");
        HoldableDescriptor desc = root.AddComponent<HoldableDescriptor>();
        desc.Name = "NewHoldable";
        desc.Author = "YourName";
        desc.Description = "";

        GameObject left = GameObject.CreatePrimitive(PrimitiveType.Cube);
        left.name = "LeftHand";
        left.transform.SetParent(root.transform, false);
        left.transform.localScale = Vector3.one * 0.1f;

        GameObject right = GameObject.CreatePrimitive(PrimitiveType.Cube);
        right.name = "RightHand";
        right.transform.SetParent(root.transform, false);
        right.transform.localScale = Vector3.one * 0.1f;

        GameObject previewRig = GameObject.Find("Preview");
        if (previewRig != null)
        {
            Transform palmL = previewRig.transform.Find("Armature/root/body/shoulder.L/upper_arm.L/forearm.L/hand.L");
            Transform palmR = previewRig.transform.Find("Armature/root/body/shoulder.R/upper_arm.R/forearm.R/hand.R");
            if (palmL != null) left.transform.position = palmL.position;
            if (palmR != null) right.transform.position = palmR.position;
        }

        desc.leftHandObject = left;
        desc.rightHandObject = right;

        Undo.RegisterCreatedObjectUndo(root, "Create Example Holdable");
        Selection.activeGameObject = root;
        OnFocus();
    }

    private void OnGUI()
    {
        if (items == null) OnFocus();

        float width = EditorGUIUtility.currentViewWidth - 36f;
        GUILayout.Label("Holdables (.holdable) — PC Only", EditorStyles.boldLabel);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh", GUILayout.Height(22))) OnFocus();
        if (GUILayout.Button("+ Create Example Holdable", GUILayout.Height(22))) CreateExampleHoldable();
        GUILayout.EndHorizontal();
        GUILayout.Space(8);

        if (items == null || items.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "No HoldableDescriptor found in the active scene.\nClick '+ Create Example Holdable' above or attach HoldableDescriptor to a GameObject.",
                MessageType.Info);
            return;
        }

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);
        foreach (HoldableDescriptor item in items)
        {
            if (item == null) continue;

            GUILayout.Label("GameObject: " + item.gameObject.name, EditorStyles.boldLabel);
            item.Author = EditorGUILayout.TextField("Author", item.Author, GUILayout.Width(width));
            item.Name = EditorGUILayout.TextField("Holdable Name", item.Name, GUILayout.Width(width));
            item.Description = EditorGUILayout.TextField("Description", item.Description, GUILayout.Width(width));
            item.leftHandObject = (GameObject)EditorGUILayout.ObjectField("Left Hand Object", item.leftHandObject, typeof(GameObject), true, GUILayout.Width(width));
            item.rightHandObject = (GameObject)EditorGUILayout.ObjectField("Right Hand Object", item.rightHandObject, typeof(GameObject), true, GUILayout.Width(width));
            item.customColours = EditorGUILayout.Toggle("Custom Colours", item.customColours, GUILayout.Width(width));

            string exportName = string.IsNullOrWhiteSpace(item.Name) ? item.gameObject.name : item.Name;
            if (GUILayout.Button("Export " + exportName + ".holdable", GUILayout.Width(width), GUILayout.Height(22)))
            {
                string path = EditorUtility.SaveFilePanel("Save holdable file", "", exportName + ".holdable", "holdable");
                if (!string.IsNullOrEmpty(path))
                {
                    EditorUtility.SetDirty(item);
                    GameObject clone = Instantiate(item.gameObject);
                    ExporterUtils.StripColliders(clone);

                    ExporterUtils.ExportStandaloneBundle(clone, path, "Holdable");
                    EditorUtility.DisplayDialog("Exportation Successful!", "Saved " + exportName + ".holdable", "OK");
                }
            }
            GUILayout.Space(12);
        }

        GUILayout.EndScrollView();
    }
}
