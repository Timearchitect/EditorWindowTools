
#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using System.Linq;
using UnityEditor.ShortcutManagement;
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
            if (GUILayout.Button("TextSize change + GameObjects"))
            {
                TextSizeChange();
            }
            //Repaint();
        }
    }


    [Shortcut("Timearchitect/Bookmarks/hello", KeyCode.H, ShortcutModifiers.Alt)]
    private static void HelloWorld()
    {
        Debug.Log("Hello");
    }


    [Shortcut("Tools/test2/Hello", KeyCode.F)]
    private static void asd() => HelloWorld();


    [Shortcut("Timearchitect/Bookmarks/TextSizeChange", KeyCode.KeypadPlus, ShortcutModifiers.Alt)]
    private static void TextSizeChange()
    {
        {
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
                    EditorUtility.SetDirty(gbs[i].GetComponent<TMP_Text>());
                    //EditorGUIUtility.PingObject(gbs[i]);
                    PingWithDelay(gbs[i] as GameObject, 0.01f * i); // 500 ms

                }
            }
            Selection.objects = current.Distinct().ToArray();

        }
    }

    static double startTime;

    static void PingWithDelay(GameObject go, float delaySeconds)
    {
        startTime = EditorApplication.timeSinceStartup;

        EditorApplication.update += Update;

        void Update()
        {
            if (EditorApplication.timeSinceStartup - startTime >= delaySeconds)
            {
                EditorApplication.update -= Update;
                EditorGUIUtility.PingObject(go);
            }
        }
    }
}
#endif