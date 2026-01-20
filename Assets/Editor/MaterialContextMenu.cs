#if UNITY_EDITOR
using System;
using Codice.CM.Client.Differences;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public static class MaterialContextMenu
{




    [MenuItem("Assets/Time", false, 100)]
    private static void time(MenuCommand command)
    {
        DateTime currentTime = DateTime.Now;
        Debug.Log("Current Date and Time: " + currentTime);
        EditorDialog.DisplayAlertDialog(
       "Time",
       "Datetime:  " + DateTime.Now,
       "ok",
       DialogIconType.Info);
        string matPathAndName = "Assets/alriksMat.mat";

        //Shader s = Shader.Find("Universal Render Pipeline/Lit");
        Shader s = AssetDatabase.LoadAssetAtPath<Shader>(
            "Assets/Shaders/MyShaderGraph.shadergraph"
        );

        string prefix = "M_";
        Material mat = new Material(s);
        AssetDatabase.CreateAsset(mat, "Assets/alriksMat.mat");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }


    [MenuItem("Assets/Move", false, 100)]
    private static void moveToSusFolder(MenuCommand command)
    {
        string oldPath = AssetDatabase.GetAssetPath(Selection.objects[0]);
        if (string.IsNullOrEmpty(oldPath)) return;
        
        string fileName = System.IO.Path.GetFileName(oldPath);  // hittar bara namnet
        string newPath = $"Assets/Sus/{fileName}";

        newPath = AssetDatabase.GenerateUniqueAssetPath(newPath);

        string error = AssetDatabase.MoveAsset(oldPath, newPath);
        if (!string.IsNullOrEmpty(error))
            Debug.LogError(error);
    }


    [MenuItem("CONTEXT/Material/Link all textures to Material")]
    private static void LinkTextures(MenuCommand command)
    {
        Material mat = command.context as Material;
        EditorGUIUtility.PingObject(mat);

        if (mat == null) return;

        Debug.Log($"  Material: {mat.name}, Shader: {mat.shader.name}");
    }

    [MenuItem("CONTEXT/Material/Unlink all textures to Material")]
    private static void UnlinkTextures(MenuCommand command)
    {
        Material mat = command.context as Material;
        EditorGUIUtility.PingObject(mat);

        if (mat == null) return;

        Debug.Log($"  Material: {mat.name}, Shader: {mat.shader.name}");
    }

    [MenuItem("CONTEXT/Material/Unlink all textures to Material",true,100)]
    private static bool UnlinkTextures_Validate(MenuCommand command)
    {
        return Selection.activeObject is Material ||command.context is Material;
    }

    [MenuItem("Assets/Timearchitect/Print Selected Asset Paths", false, 9999999)]
    private static void PrintSelectedPaths()
    {
        foreach (var obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            Debug.Log(path);
        }
    }

    // Validation: show only if something is selected in Project
    [MenuItem("Assets/Timearchitect/Print Selected Asset Paths", true)]
    private static bool PrintSelectedPaths_Validate()
    {
        return Selection.objects != null && Selection.objects.Length > 0;
    }

    [MenuItem("Assets/Timearchitect/Do Something With Material", false, 2000)]
    private static void DoSomething()
    {
        Material mat = Selection.activeObject as Material;
        if (mat == null) return;

        Debug.Log($"Material selected: {mat.name}");
    }

    [MenuItem("Assets/Timearchitect/Do Something With Material", true)]  // blir ut gråad
    private static bool DoSomething_Validate()
    {
        return Selection.activeObject is Material;
    }



    [MenuItem("Assets/Timearchitect/Materials/Clear ALL Texture Links (Selected)")]
    private static void ClearSelectedMaterials()
    {
        var mats = Selection.objects;
        if (mats == null || mats.Length == 0) return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();

        int clearedCount = 0;

        foreach (var obj in mats)
        {
            if (obj is not Material mat) continue;

            Undo.RecordObject(mat, "Clear Material Textures");
            EditorUtility.SetDirty(mat);
            var shader = mat.shader;
            int propCount = shader.GetPropertyCount();

            for (int i = 0; i < propCount; i++)
            {
                if (shader.GetPropertyType(i) == UnityEngine.Rendering.ShaderPropertyType.Texture)
                {
                    string propName = shader.GetPropertyName(i);
                    mat.SetTexture(propName, null);
                }
            }

            if (mat.HasProperty("_EmissionColor"))         // Extra: stäng emission om du vill tll svart :) 
                mat.SetColor("_EmissionColor", Color.black);
            mat.DisableKeyword("_EMISSION");

            EditorUtility.SetDirty(mat);
            clearedCount++;
        }

        Undo.CollapseUndoOperations(group);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Cleared textures on {clearedCount} material(s).");
    }

    [MenuItem("Assets/Timearchitect/Materials/Clear ALL Texture Links (Selected)", true)]
    private static bool ClearSelectedMaterials_Validate()
    {

        foreach (var obj in Selection.objects)
        {
            if (obj is Material)
                return true;
        }

        return false;
    }


}
#endif