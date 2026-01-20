
#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using System.Linq;
using System.IO;
using UnityEditor.ShortcutManagement;
using System;
using System.Text.RegularExpressions;
using Unity.Mathematics;
using Unity.VisualScripting;
public class AlrikTestTool : EditorWindow
{
    [MenuItem("Tools/test2")]

    public static void Open()
    {
        AlrikTestTool window = GetWindow<AlrikTestTool>();
        //window.minSize= new Vector2(300,200);
        //window.position = new Rect(0,0,500,800);

        EditorDialog.DisplayAlertDialog(
               "FRÅGA",
               "TEST",
               "CLICK HERE!!!",
               DialogIconType.Warning);
    }


    [MenuItem("CONTEXT/Material/test")]
    public static void test2()
    {
        EditorDialog.DisplayAlertDialog(
               "CONTEXT PÅ MAT",
               "TEST",
               "k",
               DialogIconType.Info);
    }

    [MenuItem("Assets/Material/test")]
    public static void test3()
    {
        EditorDialog.DisplayAlertDialog(
               "CONTEXT Asset",
               "TEST",
               "k",
               DialogIconType.Info);
    }

    bool toogle = false;
    // Update is called once per frame
    private void OnGUI()
    {

        bool isClicked = GUILayout.Button("CLICK HERE FÖR ERROR ALERTBOX");

        if (isClicked)
        {
            EditorDialog.DisplayAlertDialog(
            "FRÅGA",
            "TEST",
            "CLICK HERE!!!",
            DialogIconType.Error);
        }
        GUILayout.Space(21);
        EditorGUILayout.LabelField("TESTEST");
        EditorGUIUtility.DrawColorSwatch(new Rect(100, 30, 20, 20), Color.red);
        bool isDropped = EditorGUILayout.DropdownButton(new GUIContent("dropdown", EditorGUIUtility.IconContent("d_Profiler.Video").image as Texture2D), FocusType.Passive);

        if (isDropped)
            toogle = !toogle;

        if (toogle)
        {
            //Debug.Log("DROPPED");
            if (GUILayout.Button("rename GameObjects !!!"))
            {
                GameObject[] gbs = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
                for (int i = 0; i < gbs.Length; i++)
                {
                    Undo.RecordObject(gbs[i], "change name");
                    string newName = "GameObject:!!!!!!" + i;
                    gbs[i].name = newName;

                    Debug.Log(newName);
                    EditorUtility.SetDirty(gbs[i]);
                }

            }
            if (GUILayout.Button("Delete Empty GameObjcts"))
            {
                {
                    GameObject[] gbs = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
                    for (int i = gbs.Length - 1; i >= 0; i--)
                    {
                        Debug.Log(gbs[i].GetComponentCount());
                        if (gbs[i].GetComponentCount() <= 1)  // transform räknas
                        {
                            Debug.LogError("deleted" + gbs[i].name);
                            Undo.DestroyObjectImmediate(gbs[i]);   // denna har undo   // DestroyImmediate(gbs[i]);
                        }

                    }

                }
            }
            using (var horizontalScope = new GUILayout.HorizontalScope("box"))
            {
                if (GUILayout.Button("open file!!", GUILayout.Height(100)))
                {
                    string path = EditorUtility.OpenFilePanel("ÖPPNA en fil", "Assets", "");
                    EditorDialog.DisplayAlertDialog(
                        "FRÅGA",
                        path,
                        "CLICK HERE!!!",
                        DialogIconType.Info);
                }




                if (GUILayout.Button("open file with filters!!", GUILayout.Height(100)))
                {
                    string path = EditorUtility.OpenFilePanelWithFilters("ÖPPNA en fil with filters", "Assets", new string[]
                    {
                        "3d related files:","fbx,obj",
                        "texture related files:","jpeg,jpg,png,tiff,bmp,pdf,gif,tga,svg"
                    });

                    // mapp/sdasdasd.png
                    path.LastIndexOf(".");
                    path.LastIndexOf("/");

                    Debug.Log("filename " + System.IO.Path.GetFileName(path));
                    Debug.Log("extension " + System.IO.Path.GetExtension(path));
                    Debug.Log("dir " + System.IO.Path.GetDirectoryName(path));
                }


                if (GUILayout.Button("open file with filters!!", GUILayout.Height(100)))
                {
                    Shader shader = Shader.Find("Unlit/Color");
                    Material mat2 = new Material(shader);
                    AssetDatabase.CreateAsset(mat2, "Assets/alriksmaterial2.mat");
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();

                }


                if (GUILayout.Button("open folder", GUILayout.Height(100)))
                {
                    string path = EditorUtility.OpenFolderPanel("ÖPPNA en fil with filters", "", "");
                    String[] filesPathsOfFiles = Directory.GetFiles(path);

                    foreach (var item in filesPathsOfFiles)
                    {
                        Debug.Log(item);
                    }

                }


                if (GUILayout.Button("MOVE to SUS folder!!"))
                {
                    Debug.Log(Selection.objects[0].name); // det man selectar i Unity

                    string oldpath = AssetDatabase.GetAssetPath(Selection.objects[0]);
                    string fileName = System.IO.Path.GetFileName(oldpath);


                    string newPath = $"Assets/Sus/M_{fileName}";

                    newPath = AssetDatabase.GenerateUniqueAssetPath(newPath);
                    AssetDatabase.MoveAsset(oldpath, newPath);
                }
                if (GUILayout.Button("load folder", GUILayout.Height(50)))
                {
                    string folderPath = EditorUtility.OpenFolderPanel("Load Material folder", "Assets", "");
                    string assetPath = ToAssetPath(folderPath);
                    string folderName = folderPath.Substring(folderPath.LastIndexOf('/') + 1);
                    Debug.LogWarning(folderName + "foldername");
                    String[] filesPathsOfFiles = Directory.GetFiles(folderPath);
                    Texture2D albedo = null, metallic = null, smoothness = null, normal = null, height = null, emissive = null, roughness = null, ambientOcclusion = null;
                    for (int i = 0; i < filesPathsOfFiles.Length; i++)
                    {

                        string filePath = filesPathsOfFiles[i];
                        string fileAssetPath = ToAssetPath(filePath);

                        int lastDash = filePath.LastIndexOf('\\') + 1;
                        int lastDot = filePath.LastIndexOf('.') + 1;

                        string fileExtention = filePath.Substring(lastDot);
                        bool isMetaFile = fileExtention.Equals("meta");
                        string fileNameExtention = filePath.Substring(lastDash);
                        string fileName = fileNameExtention.Split('.')[0];
                        Debug.Log(fileName + " : " + fileExtention.ToString() + " " + isMetaFile);


                        if (!isMetaFile && Regex.IsMatch(fileName,
                            @"(^|[_-])(ao|occlusion|ambientocclusion)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            Debug.LogWarning("AO : " + fileName);
                            ambientOcclusion = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(ambientOcclusion);
                        }

                        if (!isMetaFile && Regex.IsMatch(fileName,
                             @"(^|[_-])(albedo|basecolor|diffuse)([_-].*)?(\.|$)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            Debug.LogWarning("ALBEDO : " + fileName);
                            albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(albedo);
                        }

                        if (!isMetaFile && Regex.IsMatch(fileName,
                             @"(^|[_-])(normal|nrm)([_-].*)?(\.|$)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            EnsureNormalImport(fileAssetPath);  //kollar normal asset
                            Debug.LogWarning("NORMAL : " + fileName);
                            normal = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(normal);
                        }
                        if (!isMetaFile && Regex.IsMatch(fileName,
                             @"(^|[_-])(height|heightmap|parallaxmap|parallax)([_-].*)?(\.|$)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            Debug.LogWarning("NORMAL : " + fileName);
                            height = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(height);
                        }
                        if (!isMetaFile && Regex.IsMatch(fileName,
                             @"(^|[_-])(metal|metallic|mtl)(\.|$)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            Debug.LogWarning("METALIC : " + fileName);
                            metallic = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(metallic);
                        }

                        if (!isMetaFile && Regex.IsMatch(fileName,
                             @"(^|[_-])(rough|roughness|smooth|smoothness)([_-].*)?(\.|$)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            Debug.LogWarning("roughness : " + fileName);
                            roughness = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(roughness);
                        }

                        if (!isMetaFile && Regex.IsMatch(fileName,
                             @"(^|[_-])(emission|emissive|emit)([_-].*)?(\.|$)",
                            RegexOptions.IgnoreCase
                        ))
                        {
                            Debug.LogWarning("Emissive : " + fileName);
                            emissive = AssetDatabase.LoadAssetAtPath<Texture2D>(fileAssetPath);
                            Debug.Log(emissive);
                        }
                    }

                    Shader s = Shader.Find("Universal Render Pipeline/Lit");
                    string prefix = "M_";
                    Material mat = new Material(s);
                    //mat.name = folderName;
                    if (albedo)
                    {
                        mat.mainTexture = albedo;

                        if (mat.HasProperty("_BaseMap"))          // URP / HDRP
                            mat.SetTexture("_BaseMap", albedo);
                        else if (mat.HasProperty("_MainTex"))     // Standard
                            mat.SetTexture("_MainTex", albedo);
                        mat.EnableKeyword("_BASEMAP");
                    }
                    if (normal)
                    {
                        if (mat.HasProperty("_NormalMap"))          // HDRP
                            mat.SetTexture("_NormalMap", normal);
                        else if (mat.HasProperty("_BumpMap"))    // Standard + URP
                            mat.SetTexture("_BumpMap", normal);
                        mat.EnableKeyword("_NORMALMAP");

                    }
                    if (height) // Standard
                    {
                        if (mat.HasProperty("_ParallaxMap"))
                            mat.SetTexture("_ParallaxMap", height);

                        if (mat.HasProperty("_Parallax"))
                            mat.SetFloat("_Parallax", 0.02f); // låg & säker
                    }
                    if (height)// HDRP
                    {
                        if (mat.HasProperty("_HeightMap"))
                            mat.SetTexture("_HeightMap", height);

                        if (mat.HasProperty("_HeightAmplitude"))
                            mat.SetFloat("_HeightAmplitude", 0.02f);
                    }



                    if (metallic)
                    {
                        if (mat.HasProperty("_MetallicGlossMap"))  // Standard + URP
                            mat.SetTexture("_MetallicGlossMap", metallic);

                        mat.EnableKeyword("_METALLICGLOSSMAP");
                    }
                    if (ambientOcclusion)
                    {
                        if (mat.HasProperty("_OcclusionMap"))      // Standard + URP
                            mat.SetTexture("_OcclusionMap", ambientOcclusion);
                        else if (mat.HasProperty("_OcclusionTexture")) // vissa HDRP
                            mat.SetTexture("_OcclusionTexture", ambientOcclusion);
                    }
                    if (smoothness)
                    {
                        if (mat.HasProperty("_MetallicGlossMap"))
                            mat.SetTexture("_MetallicGlossMap", smoothness);
                    }
                    if (roughness)
                    {
                        Debug.LogWarning(
                            "Roughness detected. Unity expects Smoothness. " +
                            "You must invert roughness → smoothness or pack it."
                        );
                    }
                    if (emissive)
                    {

                        if (mat.HasProperty("_EmissionMap"))          // Standard / URP / HDRP
                            mat.SetTexture("_EmissionMap", emissive);

                        if (mat.HasProperty("_EmissionColor"))      // Set emission color (Får inte vara svart) tydligen
                            mat.SetColor("_EmissionColor", Color.white);

                        // Enable emission keyword
                        mat.EnableKeyword("_EMISSION");
                    }

                    // Save material asset next to folder
                    string matPath = AssetDatabase.GenerateUniqueAssetPath($"{assetPath}/{prefix}{folderName}.mat");
                    AssetDatabase.CreateAsset(mat, matPath);
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();

                    Selection.activeObject = mat;
                    EditorGUIUtility.PingObject(mat);

                    string ToAssetPath(string absolutePath)
                    {
                        absolutePath = absolutePath.Replace("\\", "/");
                        string dataPath = Application.dataPath.Replace("\\", "/");

                        if (!absolutePath.StartsWith(dataPath))
                            return null; // pathen ligger inte i Assets

                        return "Assets" + absolutePath.Substring(dataPath.Length);
                    }

                    if (folderPath.Length != 0)
                    {
                        var fileContent = File.ReadAllBytes(folderPath);
                        //Object folder = AssetDatabase.LoadAssetAtPath<Object>(folderPath);
                    }

                    var paths = EditorUtility.OpenFilePanelWithFilters("Load Material file", "Assets", new string[] { "Image files", "jpeg,jpg,bmp,tiff,tga,svg" });

                }
            }
            if (GUILayout.Button("TextSize change + GameObjects"))
            {
                TextSizeChange();
            }
            //Repaint();
        }
    }
    void EnsureNormalImport(string path)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null && importer.textureType != TextureImporterType.NormalMap) //checkar om path inte funkar
        {
            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }
    }

    [Shortcut("Timearchitect/Bookmarks/hello", KeyCode.H, ShortcutModifiers.Alt)]
    private static void HelloWorld()
    {
        Debug.Log("Hello");
    }


    [Shortcut("Tools/test2/Hello", KeyCode.H, ShortcutModifiers.Alt | ShortcutModifiers.Shift)]
    private static void asd() => HelloWorld();


    [Shortcut("Timearchitect/Bookmarks/TextSizeChange", KeyCode.KeypadPlus, ShortcutModifiers.Alt)]
    private static void TextSizeChange()
    {
        {
            Selection.objects = null;
            GameObject[] gbs = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.InstanceID);
            var current = Selection.gameObjects.ToList();

            for (int i = gbs.Length - 1; i >= 0; i--)
            {
                if (gbs[i].GetComponent<TMP_Text>())  // true when it has it
                {
                    current.Add(gbs[i]);
                    Selection.SetActiveObjectWithContext(gbs[i], gbs[i].GetComponent<TMP_Text>());
                    Undo.RecordObject(gbs[i].GetComponent<TMP_Text>(), "change font size");
                    gbs[i].GetComponent<TMP_Text>().fontSize = gbs[i].GetComponent<TMP_Text>().fontSize + 1;
                    //EditorGUIUtility.PingObject(gbs[i]);
                    PingWithDelay(gbs[i].GetComponent<TMP_Text>(), 0.01f * i); // 500 ms
                    UnityEditorInternal.InternalEditorUtility.SetIsInspectorExpanded(gbs[i].GetComponent<TMP_Text>(), false);
                    UnityEditorInternal.InternalEditorUtility.SetIsInspectorExpanded(gbs[i].GetComponent<TMP_Text>(), true);
                    EditorUtility.SetDirty(gbs[i].GetComponent<TMP_Text>());
                    UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
                    /* EditorApplication.delayCall += () =>
                         {
                             UnityEditorInternal.InternalEditorUtility.SetIsInspectorExpanded(gbs[i].GetComponent<TMP_Text>(), true);
                             UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
                         };*/
                }
            }

            Selection.objects = current.Distinct().ToArray();

        }
    }



    static double startTime;

    static void PingWithDelay(UnityEngine.Object o, float delaySeconds)
    {
        startTime = EditorApplication.timeSinceStartup;

        EditorApplication.update += Update;

        void Update()
        {
            if (EditorApplication.timeSinceStartup - startTime >= delaySeconds)
            {

                EditorApplication.update -= Update;
                //UnityEditorInternal.InternalEditorUtility.SetIsInspectorExpanded(o, true);
                EditorGUIUtility.PingObject(o);
            }
        }
    }


    private void skapaFIler()
    {
        string path = "Assets/Data/config.json";
        System.IO.File.WriteAllText(path, "{}");
        AssetDatabase.Refresh();
    }
}
#endif