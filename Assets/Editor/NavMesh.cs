using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class NavMesh : MonoBehaviour
{
    [MenuItem("Tools/NavMesh/Bake NavMesh in Open Scene")]
    public static void BakeAllSurfacesInOpenScene()
    {
        var surfaces = Object.FindObjectsByType<NavMeshSurface>(FindObjectsSortMode.None);

        if (surfaces.Length == 0)
        {
            Debug.LogWarning("No NavMeshSurface components found in the open scene.");
            return;
        }

        foreach (var surface in surfaces)
        {
            Debug.Log($"Baking NavMeshSurface on: {surface.gameObject.name}", surface);
            surface.BuildNavMesh();
        }

        Debug.Log("NavMesh baking complete for all surfaces in the open scene.");
    }

    [MenuItem("Tools/NavMesh/Clear NavMesh in Open Scene")]
    public static void ClearAllSurfacesInOpenScene()
    {
        var surfaces = Object.FindObjectsByType<NavMeshSurface>(FindObjectsSortMode.None);

        if (surfaces.Length == 0)
        {
            Debug.LogWarning("No NavMeshSurface components found in the open scene.");
            return;
        }

        foreach (var surface in surfaces)
        {
            Debug.Log($"Clear NavMeshSurface on: {surface.gameObject.name}", surface);
            surface.RemoveData();
        }

        Debug.Log("NavMesh clear complete for all surfaces in the open scene.");
    }
}
