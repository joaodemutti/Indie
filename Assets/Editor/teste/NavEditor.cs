using UnityEditor;
using UnityEngine;

public class NavEditor : MonoBehaviour
{
    [MenuItem("Tools/Nav/Link All NavPoints")]
    public static void LinkAllNavPoints()
    {
        NavPoint[] allNavPoints = FindObjectsByType<NavPoint>(FindObjectsSortMode.None);

        int total = 0;
        foreach (NavPoint point in allNavPoints)
        {
            Debug.Log(point.name);
            Undo.RecordObject(point, "Link NavPoints");
            point.NavLink();
            EditorUtility.SetDirty(point);
            total++;
        }

        Debug.Log($"[NavLinkEditor] Linked {total} NavPoints.");
    }
}
