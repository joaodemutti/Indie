    using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(NavPoint))]
public class NavPointEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        NavPoint navPoint = (NavPoint)target;

        if (GUILayout.Button("Find Nav Links"))
        {
            Debug.Log(navPoint.name);
            navPoint.NavLink();
            EditorUtility.SetDirty(navPoint); // Marca como modificado para salvar no scene/prefab
        }
    }
    
}