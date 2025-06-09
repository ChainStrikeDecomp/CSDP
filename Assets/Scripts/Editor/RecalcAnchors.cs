using UnityEditor;
using UnityEngine;

public class RecalcAnchors : EditorWindow
{
    UnityEngine.Object rootObject = null;

    [MenuItem("Assets / DePrefab / Recalculate Anchors")]
    public static void ShowImportWindow()
    {
        GetWindow(typeof(RecalcAnchors));
    }

    private void OnGUI()
    {
        GUILayout.Label("Recalculate Anchors", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        rootObject = EditorGUILayout.ObjectField("Select Root", rootObject, typeof(GameObject), true);

        EditorGUILayout.EndHorizontal();

        GUILayout.Space(5);

        EditorGUI.BeginDisabledGroup(rootObject == null);
        if (GUILayout.Button("Recalculate"))
        {
            Recalculate(rootObject as GameObject);
        }
        EditorGUI.EndDisabledGroup();
    }

    private void Recalculate(GameObject go)
    {
        foreach (UIWidget widget in go.GetComponents<UIWidget>())
        {
            Debug.Log($"Updating anchors on widget attached to {widget.gameObject.name}");
            widget.UpdateAnchors();
        }
    }

}