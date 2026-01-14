#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class EmptyToolWindow : EditorWindow
{
    [MenuItem("Tools/TestTool")]
    public static void Open()
    {
        var window = GetWindow<EmptyToolWindow>();
        window.titleContent = new GUIContent("Empty Tool");
        window.minSize = new Vector2(300, 200);
        window.position = new Rect(0,0,300,300);
    }

    private void OnGUI()
    {
        GUILayout.Label("Hello EditorWindow"); //, EditorStyles.boldLabel
    }
}
#endif