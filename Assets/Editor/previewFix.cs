#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[InitializeOnLoad]
public static class UndoPreviewRefresh
{
    static UndoPreviewRefresh()
    {
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    private static void OnUndoRedo()
    {
        // Mark selected materials dirty (trigger preview updates more reliably)
        foreach (var obj in Selection.objects)
        {
            if (obj is Material mat)
                EditorUtility.SetDirty(mat);
        }

        InternalEditorUtility.RepaintAllViews();
        EditorApplication.QueuePlayerLoopUpdate();
        Debug.Log("refreash");
    }
}
#endif