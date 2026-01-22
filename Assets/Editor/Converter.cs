using UnityEngine;
using UnityEditor;
using System;

public class Converter : MonoBehaviour
{

    [MenuItem("Tools/Converter/LowMan Prefab")]
    static void ConvertLowManPrefab()
    {
        foreach (var obj in Selection.gameObjects)
        {
            Action<Transform> recursively = null;
            recursively = (Transform child) => {
                if (child.name.Contains("LowMan"))  
                {
                    string newName = child.name.Replace("LowMan", "");
                    child.name = newName;
                    Debug.Log($"Renaming {child.name} → {newName}");
                }
                else
                {
                    Debug.Log($"{child.name}");
                }
                 foreach (Transform t in child)
                    recursively(t);
            };
            Debug.Log(obj.name);
            foreach (Transform child in obj.transform)
                recursively(child);
        }
    }

    [MenuItem("Tools/Converter/Converter Legacy Diffuse para URP Lit (com textura)")]
    static void ConvertMaterials()
    {
        string[] materialGUIDs = AssetDatabase.FindAssets("t:Material");

        int count = 0;
        foreach (string guid in materialGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat.shader.name == "Legacy Shaders/Diffuse")
            {
                Texture mainTex = mat.GetTexture("_MainTex");
                Color color = mat.GetColor("_Color");

                Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
                if (urpShader != null)
                {
                    mat.shader = urpShader;

                    // Aplicar a textura e cor no shader URP
                    if (mainTex != null)
                        mat.SetTexture("_BaseMap", mainTex);
                    
                    mat.SetColor("_BaseColor", color);

                    Debug.Log($"Convertido com textura: {path}");
                    count++;
                }
                else
                {
                    Debug.LogError("Shader URP não encontrado!");
                }
            }
            if (mat.shader.name == "Standard")
            {
                // Get the color and texture from the Standard shader
                Color color = mat.GetColor("_Color");
                Texture albedoTex = mat.GetTexture("_MainTex");

                // Find the URP Lit shader
                Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
                if (urpShader != null)
                {
                    // Assign the URP shader
                    mat.shader = urpShader;

                    // Set the color and texture in the URP shader
                    mat.SetColor("_BaseColor", color);
                    if (albedoTex != null)
                    {
                        mat.SetTexture("_BaseMap", albedoTex);
                    }

                    Debug.Log($"Convertido com textura: {path}");
                    count++;
                }
                else
                {
                    Debug.LogError("Shader URP não encontrado!");
                }
            }

        }

        Debug.Log($"Conversão concluída: {count} materiais atualizados com texturas.");
    }
}
