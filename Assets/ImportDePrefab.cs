using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;

public class ImportDePrefab : EditorWindow
{
    string inputFile = "Select a file...";
    bool disableImportButton = true;
    List<string> dependencyText = new() { "Select input script." };

    [MenuItem("Assets / DePrefab")]
    public static void ShowImportWindow()
    {
        GetWindow(typeof(ImportDePrefab));
    }

    private void OnGUI()
    {
        GUILayout.Label("Import DePrefab Script", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Select DePrefab Script", GUILayout.ExpandWidth(false), GUILayout.Width(100));

        EditorGUI.BeginDisabledGroup(true);
        inputFile = EditorGUILayout.TextField(inputFile, GUILayout.ExpandWidth(true), GUILayout.Width(12 * inputFile.Length));
        EditorGUI.EndDisabledGroup();

        if (GUILayout.Button("Select"))
        {
            inputFile = EditorUtility.OpenFilePanel("Select DePrefab Script", "Assets", "json");
            CheckDependencies();
        }

        EditorGUILayout.EndHorizontal();

        GUILayout.Space(10);

        GUILayout.Label("Unmet Dependencies");

        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.TextArea(string.Join('\n', dependencyText));
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(disableImportButton);
        GUILayout.Button("Import");
        EditorGUI.EndDisabledGroup();
    }

    private void CheckDependencies()
    {
        disableImportButton = true;
        dependencyText = new();

        try
        {
            var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabAsset>(File.ReadAllText(inputFile));

            // 1. ensure all `ref` are referencing a valid object in the prefab
            // 2. ensure all `asset` are referencing an existing asset
            // 3. ensure all components exist

            Debug.Log("checking references");
            RecursiveCheckReferences(inputAsset, inputAsset);
            RecursiveCheckAssets(inputAsset, inputAsset);
        } catch (Exception e)
        {
            dependencyText.Add("Cannot import due to exception while reading:");
            foreach (var line in e.Message.Split('\n'))
            {
                dependencyText.Add(line);
            }
        }

        if (dependencyText.Count == 0)
        {
            dependencyText.Add("No import errors!");
            disableImportButton = false;
        }
    }

    private bool RecursiveFindReference(SerializedPrefabAsset current, string collection, string path)
    {
        if (current.collection == collection && current.pathId == path) return true;
        foreach (var component in current.components)
        {
            if (component.collection == collection && component.pathId == path) return true;
        }

        foreach (var child in current.children)
        {
            if (RecursiveFindReference(child, collection, path)) return true;
        }

        return false;
    }

    private void RecursiveCheckReferences(SerializedPrefabAsset current, SerializedPrefabAsset root)
    {
        foreach(var component in current.components)
        {
            foreach(var property in component.propertyReprs)
            {
                if (property.Value.StartsWith("ref("))
                {
                    var propertyValues = property.Value[4..^1].Split(',');
                    if (propertyValues.Length == 3 && !RecursiveFindReference(root, propertyValues[0].Trim(), propertyValues[1].Trim()))
                        dependencyText.Add($"Reference to component with name {propertyValues[2]} (Component={propertyValues[0]}, Path={propertyValues[1]}) was unresolved for object with name {current.assetName}.");
                    else if(propertyValues.Length != 3 && propertyValues[0] != "invalid")
                        dependencyText.Add($"Invalid reference {property.Value} was unresolved for object with name {current.assetName}.");
                    else
                        Debug.Log($"Reference on {current.assetName} exists.");
                }
            }
        }

        foreach (var child in current.children)
        {
            RecursiveCheckReferences(child, root);
        }
    }

    [Serializable]
    public class SerializedPrefabComponent
    {
        public string className;
        public string collection;
        public string pathId;
        public Dictionary<string, string> propertyReprs;
    }

    [Serializable]
    public class SerializedPrefabAsset
    {
        public string assetName;
        public string collection;
        public string pathId;

        // child GameObjects attached to this asset
        public List<SerializedPrefabAsset> children;
        // components attached to this asset
        public List<SerializedPrefabComponent> components;
    }
}
