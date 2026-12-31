using UnityEditor;
using UnityEngine;

public static class ReferenceRigHelper
{
    [MenuItem("Window/GorillaCosmetics/Spawn Reference Gorilla Rig")]
    public static void SpawnReferenceRig()
    {
        GameObject existing = GameObject.Find("ReferenceGorillaRig");
        if (existing != null)
        {
            Selection.activeGameObject = existing;
            SceneView.FrameLastActiveSceneView();
            return;
        }

        GameObject rig = new GameObject("ReferenceGorillaRig");

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "body";
        body.transform.SetParent(rig.transform, false);
        body.transform.localPosition = new Vector3(0f, 1.0f, 0f);
        body.transform.localScale = new Vector3(0.45f, 0.35f, 0.35f);

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "head";
        head.transform.SetParent(body.transform, false);
        head.transform.localPosition = new Vector3(0f, 1.15f, 0f);
        head.transform.localScale = new Vector3(0.7f, 0.85f, 0.85f);

        GameObject leftArm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        leftArm.name = "arm.L";
        leftArm.transform.SetParent(body.transform, false);
        leftArm.transform.localPosition = new Vector3(-0.9f, -0.1f, 0f);
        leftArm.transform.localRotation = Quaternion.Euler(0f, 0f, 25f);
        leftArm.transform.localScale = new Vector3(0.32f, 0.9f, 0.32f);

        GameObject leftPalm = new GameObject("palm.01.L");
        leftPalm.transform.SetParent(leftArm.transform, false);
        leftPalm.transform.localPosition = new Vector3(0f, -1.0f, 0f);

        GameObject rightArm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rightArm.name = "arm.R";
        rightArm.transform.SetParent(body.transform, false);
        rightArm.transform.localPosition = new Vector3(0.9f, -0.1f, 0f);
        rightArm.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
        rightArm.transform.localScale = new Vector3(0.32f, 0.9f, 0.32f);

        GameObject rightPalm = new GameObject("palm.01.R");
        rightPalm.transform.SetParent(rightArm.transform, false);
        rightPalm.transform.localPosition = new Vector3(0f, -1.0f, 0f);

        ExporterUtils.StripColliders(rig);
        Undo.RegisterCreatedObjectUndo(rig, "Spawn Reference Gorilla Rig");
        Selection.activeGameObject = rig;
        SceneView.FrameLastActiveSceneView();
    }
}
