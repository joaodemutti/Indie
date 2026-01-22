using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public class Animation : EditorWindow
{
    private AnimationClip clipToModify;

    [MenuItem("Tools/Animation/Editor")]
    private static void ShowWindow()
    {
        GetWindow<Animation>("Rename Animation Paths");
    }

    private void OnGUI()
    {
        GUILayout.Label("Select Animation Clip", EditorStyles.boldLabel);
        clipToModify = (AnimationClip)EditorGUILayout.ObjectField("Animation Clip", clipToModify, typeof(AnimationClip), false);

        if (GUILayout.Button("Process Animation Clip"))
        {
            if (clipToModify == null)
            {
                Debug.LogWarning("No AnimationClip selected.");
                return;
            }

            ProcessClip(clipToModify);
        }

        if (GUILayout.Button("Adjust Spine X Rotation -80"))
        {
            if (clipToModify == null)
            {
                Debug.LogWarning("No AnimationClip selected.");
                return;
            }

            AdjustSpineXRotation(clipToModify);
        }

        if (GUILayout.Button("Adjust Legs Rotations"))
        {
            if (clipToModify == null)
            {
                Debug.LogWarning("No AnimationClip selected.");
                return;
            }

            AdjustLegsRotations(clipToModify);
        }

        if (GUILayout.Button("Debug"))
        {
            if (clipToModify == null)
            {
                Debug.LogWarning("No AnimationClip selected.");
                return;
            }

            foreach (var binding in AnimationUtility.GetCurveBindings(clipToModify))
            {
                Debug.Log($"Binding: Path={binding.path}, Property={binding.propertyName}");
            }
        }
    }

    private void ProcessClip(AnimationClip originalClip)
    {
        string path = AssetDatabase.GetAssetPath(originalClip);
        string newPath = Path.GetDirectoryName(path) + "/" + originalClip.name + "_renamed.anim";

        // Duplicate the clip so we don’t overwrite the original
        AnimationClip newClip = new AnimationClip();
        EditorUtility.CopySerialized(originalClip, newClip);
        AssetDatabase.CreateAsset(newClip, newPath);

        var bindings = AnimationUtility.GetCurveBindings(newClip);

        foreach (var binding in bindings)
        {
            var curve = AnimationUtility.GetEditorCurve(newClip, binding);
            string newPathBinding = RewritePath(binding.path);
            if (newPathBinding != binding.path)
            {
                AnimationUtility.SetEditorCurve(newClip, binding, null); // Remove old curve
                var newBinding = binding;
                newBinding.path = newPathBinding;
                AnimationUtility.SetEditorCurve(newClip, newBinding, curve); // Add new curve
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Animation paths updated and saved to: " + newPath);
    }

    private string RewritePath(string path)
    {
        // Replace "mixamorig:" with empty and prepend "Female/"
        string[] parts = path.Split('/');
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Replace("mixamorig:", "");
        }

        return "Female/" + string.Join("/", parts);
    }

    private void AdjustSpineXRotation(AnimationClip clip)
    {
        AdjustRotation(clip, "Female/Hips/Spine", euler => {
            euler.x -= 80;
            return euler;
        });
    }

    private void AdjustLegsRotations(AnimationClip clip)
    {
        Func<Vector3, Vector3> adjust = (euler) =>
        {
            euler.x += 90f;
            euler.z += 180f;
            return euler;
        };

        AdjustRotation(clip, "Female/Hips/LeftUpLeg", adjust);
        AdjustRotation(clip, "Female/Hips/RightUpLeg", adjust);
    }

    private void AdjustRotation(AnimationClip clip, string path, Func<Vector3, Vector3> adjust)
{
    var bindingX = new EditorCurveBinding { path = path, type = typeof(Transform), propertyName = "m_LocalRotation.x" };
    var bindingY = bindingX; bindingY.propertyName = "m_LocalRotation.y";
    var bindingZ = bindingX; bindingZ.propertyName = "m_LocalRotation.z";
    var bindingW = bindingX; bindingW.propertyName = "m_LocalRotation.w";

    var curveX = AnimationUtility.GetEditorCurve(clip, bindingX);
    var curveY = AnimationUtility.GetEditorCurve(clip, bindingY);
    var curveZ = AnimationUtility.GetEditorCurve(clip, bindingZ);
    var curveW = AnimationUtility.GetEditorCurve(clip, bindingW);

    if (curveX == null || curveY == null || curveZ == null || curveW == null)
    {
        Debug.LogWarning($"Rotation curves not found for path: {path}");
        return;
    }

    int keyCount = curveX.length;
    var keysX = new Keyframe[keyCount];
    var keysY = new Keyframe[keyCount];
    var keysZ = new Keyframe[keyCount];
    var keysW = new Keyframe[keyCount];

    for (int i = 0; i < keyCount; i++)
    {
        float time = curveX.keys[i].time;

        var originalRotation = new Quaternion(
            curveX.Evaluate(time),
            curveY.Evaluate(time),
            curveZ.Evaluate(time),
            curveW.Evaluate(time)
        );

        // Convert to euler, apply adjustment, convert back
        Vector3 originalEuler = originalRotation.eulerAngles;
        Vector3 adjustedEuler = adjust(originalEuler);
        Quaternion newRotation = Quaternion.Euler(adjustedEuler);

        keysX[i] = new Keyframe(time, newRotation.x);
        keysY[i] = new Keyframe(time, newRotation.y);
        keysZ[i] = new Keyframe(time, newRotation.z);
        keysW[i] = new Keyframe(time, newRotation.w);
    }

    AnimationUtility.SetEditorCurve(clip, bindingX, new AnimationCurve(keysX));
    AnimationUtility.SetEditorCurve(clip, bindingY, new AnimationCurve(keysY));
    AnimationUtility.SetEditorCurve(clip, bindingZ, new AnimationCurve(keysZ));
    AnimationUtility.SetEditorCurve(clip, bindingW, new AnimationCurve(keysW));

    AssetDatabase.SaveAssets();
    Debug.Log($"Adjusted Quaternion rotation on: {path}");
}

}
