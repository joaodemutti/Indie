using UnityEngine;
using UnityEditor;
using System;

public class RagDoll : MonoBehaviour
{
    [MenuItem("Tools/Ragdoll/Delete")]
    static void DeleteRagdoll()
    {
        foreach (var obj in Selection.gameObjects)
        {
            Undo.RegisterFullObjectHierarchyUndo(obj, "Deleted Ragdoll");

            foreach (var c in obj.GetComponentsInChildren<CharacterJoint>())
            {
                DestroyImmediate(c);
            }

            foreach (var c in obj.GetComponentsInChildren<Rigidbody>())
            {
                DestroyImmediate(c);
            }

            foreach (var c in obj.GetComponentsInChildren<Collider>())
            {
                DestroyImmediate(c);
            }

            // Mark the root object dirty too (in case it's a prefab instance)
            EditorUtility.SetDirty(obj);
        }

        // Save the changes to the scene
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Tools/Ragdoll/Loose CharacterJoints")]
    static void CharacterJoints()
    {
        foreach (var obj in Selection.gameObjects)
        {
            Undo.RegisterFullObjectHierarchyUndo(obj, "Loosen CharacterJoints");

            foreach (CharacterJoint joint in obj.GetComponentsInChildren<CharacterJoint>())
            {
                var swing1Limit = joint.swing1Limit;
                swing1Limit.limit = 360;
                joint.swing1Limit = swing1Limit;

                var swing2Limit = joint.swing2Limit;
                swing2Limit.limit = 360;
                joint.swing2Limit = swing2Limit;

                var lowTwistLimit = joint.lowTwistLimit;
                lowTwistLimit.limit = -360;
                joint.lowTwistLimit = lowTwistLimit;

                var highTwistLimit = joint.highTwistLimit;
                highTwistLimit.limit = 360;
                joint.highTwistLimit = highTwistLimit;

                joint.enableProjection = true;
                joint.projectionDistance = 5f; // meters
                joint.projectionAngle = 360f;

                // Mark the joint as dirty so Unity knows it was changed
                EditorUtility.SetDirty(joint);
            }

            // Mark the root object dirty too (in case it's a prefab instance)
            EditorUtility.SetDirty(obj);
        }

        // Save the changes to the scene
        AssetDatabase.SaveAssets();
    }
}
