using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;
using System.Reflection;
using System.ComponentModel;
using UnityEditor.VersionControl;
using static UnityEngine.GraphicsBuffer;

public class ImportDePrefab : EditorWindow
{
    string inputFile = "Select a file...";
    bool disableImportButton = true;
    List<string> dependencyText = new() { "Select input script." };
    Dictionary<string, string> assetMap = new();
    Dictionary<string, TypeInfo> typeMap = new();

    Dictionary<string, GameObject> createdObjectMap = new();
    Dictionary<string, UnityEngine.Component> createdComponentMap = new();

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

        GUILayout.Label("Matched Assets");

        EditorGUI.BeginDisabledGroup(true);
        var assetsMapped = new List<string>();
        foreach (var asset in assetMap)
        {
            assetsMapped.Add($"{asset.Key} = {asset.Value.Replace("\\", "/")}");
        }
        foreach (var type in typeMap)
        {
            assetsMapped.Add($"MonoBehaviour {type.Key} = {type.Value.FullName}");
        }
        EditorGUILayout.TextArea(string.Join('\n', assetsMapped));
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(disableImportButton);
        if (GUILayout.Button("Rebuild") && !disableImportButton)
        {
            disableImportButton = true;
            DoPrefabRebuild();
        }
        EditorGUI.EndDisabledGroup();
    }

    private void DoPrefabRebuild()
    {
        // clean up any previous build.
        foreach (var go in createdObjectMap)
        {
            GameObject.DestroyImmediate(go.Value);
        }
        createdComponentMap = new();
        createdObjectMap = new();

        // 1. recreate the GameObject structure inside the currently-open scene. tag all GOs with the collection and path ID to easily find them later.
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabAsset>(File.ReadAllText(inputFile));
        CreateGameObjectRecursive(inputAsset, null);

        // 2. on each GO in the structure, add its components. if possible, tag the components with collection and path IDs.
        CreateComponentsRecursive(inputAsset);

        // 3. apply references and asset references as well as properties.
        ApplyComponentPropertiesRecursive(inputAsset);
    }

    private void ApplyComponentPropertiesRecursive(SerializedPrefabAsset asset)
    {
        foreach (var component in asset.components)
        {
            var sourceComponent = createdComponentMap[$"{component.collection}:{component.pathId}"];
            foreach (var property in component.propertyReprs)
            {
                // set a direct reference to a component or gameobject
                if (property.Value.StartsWith("ref("))
                {
                    var propertyTargets = property.Value[4..^1].Split(',');
                    // skip invalid.
                    if (propertyTargets.Length == 1 && propertyTargets[0] == "invalid") continue;
                    var targetID = $"{propertyTargets[0].Trim()}:{propertyTargets[1].Trim()}";

                    // GameObject ref
                    if (createdObjectMap.ContainsKey(targetID))
                    {
                        var targetType = RecursiveSetProperty(property.Key, sourceComponent, createdObjectMap[targetID]);
                        Debug.Log($"Successfully linked Component {targetType.FullName} on GameObject {asset.assetName} with target GameObject {createdObjectMap[targetID].name}.");
                    }

                    // Component ref
                    if (createdComponentMap.ContainsKey(targetID))
                    {
                        var targetType = RecursiveSetProperty(property.Key, sourceComponent, createdComponentMap[targetID]);
                        Debug.Log($"Successfully linked Component {targetType.FullName} on GameObject {asset.assetName} with target Component {createdComponentMap[targetID].GetType().FullName} on GameObject {createdComponentMap[targetID].gameObject.name}.");
                    }
                }
                // set a direct reference to a resource
                else if (property.Value.StartsWith("asset("))
                {
                    var propertyTarget = property.Value[6..^1];
                    if (propertyTarget == "invalid") continue;

                    var assetTarget = assetMap[propertyTarget][0..assetMap[propertyTarget].LastIndexOf('.')].Replace("\\", "/");

                    if (assetTarget.StartsWith("Assets/Resources/")) assetTarget = assetTarget[17..];
                    var assetLoaded = Resources.Load(assetTarget);
                    RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                    Debug.Log($"Successfully set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}.");
                }
            }
        }

        foreach (var child in asset.children)
        {
            ApplyComponentPropertiesRecursive(child);
        }
    }

    private Type RecursiveSetProperty(string propertyName, object target, object value)
    {
        var currentProperty = propertyName.Split('.');

        var targetType = target.GetType();
        Debug.Log($"Target type is {targetType.FullName}, attempt to set key {currentProperty[0]}");

        var memberInfo = targetType.GetField(currentProperty[0], BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        Debug.Log($"Target property is {memberInfo.Name}");

        if (currentProperty.Length > 1)
        {
            var subPropertyName = string.Join(".", currentProperty[1..]);
            Debug.Log($"Total property name is {propertyName}, recursing to handle sub-property {subPropertyName} on next type {memberInfo.GetValue(target).GetType().FullName}");
            RecursiveSetProperty(subPropertyName, memberInfo.GetValue(target), value);
        } else
        {
            memberInfo.SetValue(target, value);
        }
        return targetType;
    }

    private void CreateComponentsRecursive(SerializedPrefabAsset asset)
    {
        var did = $"{asset.collection}:{asset.pathId}";
        if (!createdObjectMap.ContainsKey(did))
        {
            throw new Exception($"No GameObject was created with ID {did}.");
        }

        foreach (var component in asset.components)
        {
            // GameObject gets a Transform for free, don't touch it here.
            var cdid = $"{component.collection}:{component.pathId}";
            if (component.className == "Transform")
            {
                createdComponentMap[cdid] = createdObjectMap[did].transform;
                continue;
            }

            if (!typeMap.ContainsKey(component.className))
            {
                throw new Exception($"No Type was found with name {component.className}.");
            }

            var newComponent = createdObjectMap[did].AddComponent(typeMap[component.className]);
            createdComponentMap[cdid] = newComponent;
        }

        foreach (var child in asset.children)
        {
            CreateComponentsRecursive(child);
        }
    }

    private void CreateGameObjectRecursive(SerializedPrefabAsset asset, GameObject parent)
    {
        var did = $"{asset.collection}:{asset.pathId}";
        if (createdObjectMap.ContainsKey(did))
        {
            throw new Exception($"A GameObject was already created with ID {did}.");
        }

        var gameObject = new GameObject
        {
            name = asset.assetName
        };
        createdObjectMap[did] = gameObject;

        if (parent != null) gameObject.transform.parent = parent.transform;

        foreach (var child in asset.children)
        {
            CreateGameObjectRecursive(child, gameObject);
        }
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
            RecursiveCheckAssets(inputAsset);
            RecursiveCheckScripts(inputAsset);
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
        foreach (var component in current.components)
        {
            foreach (var property in component.propertyReprs)
            {
                if (property.Value.StartsWith("ref("))
                {
                    var propertyValues = property.Value[4..^1].Split(',');
                    if (propertyValues.Length == 3 && !RecursiveFindReference(root, propertyValues[0].Trim(), propertyValues[1].Trim()))
                        dependencyText.Add($"Reference to component with name {propertyValues[2]} (Component={propertyValues[0]}, Path={propertyValues[1]}) was unresolved for object with name {current.assetName}.");
                    else if (propertyValues.Length != 3 && propertyValues[0] != "invalid")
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

    private bool FindAssetByFilename(string filename)
    {
        // TODO: this MUST consider the type of the asset.
        if (assetMap.ContainsKey(filename)) return true;

        foreach (string file in Directory.EnumerateFiles("Assets/Resources", "*.*", SearchOption.AllDirectories))
        {
            if (Path.GetFileNameWithoutExtension(file) == filename)
            {
                assetMap[filename] = file;
                return true;
            }
        }
        return false;
    }

    private void RecursiveCheckAssets(SerializedPrefabAsset current)
    {
        foreach (var component in current.components)
        {
            foreach (var property in component.propertyReprs)
            {
                if (property.Value.StartsWith("asset("))
                {
                    var propertyValue = property.Value[6..^1];
                    if (propertyValue != "invalid" && !FindAssetByFilename(propertyValue))
                        dependencyText.Add($"Asset reference to {property.Value} was unresolved for object with name {current.assetName}.");
                    else
                        Debug.Log($"Asset reference to {propertyValue} on {current.assetName} exists.");
                }
            }
        }

        foreach (var child in current.children)
        {
            RecursiveCheckAssets(child);
        }
    }

    private TypeInfo? SearchAssembliesForType(string className)
    {
        foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach(var type in assembly.DefinedTypes)
            {
                if (type.FullName.Split('.')[^1] == className) return type;
            }
        }
        return null;
    }

    private void RecursiveCheckScripts(SerializedPrefabAsset current)
    {
        foreach (var component in current.components)
        {
            // the UnityEngine.xyz check here is super fragile. the exporter in AssetRipper may eventually need to export namespaces alongside classnames, if possible.
            var maybeType = SearchAssembliesForType(component.className);
            if (maybeType == null)
                dependencyText.Add($"Script reference to {component.className} was unresolved for object with name {current.assetName}.");
            else
                typeMap[component.className] = maybeType;
        }

        foreach (var child in current.children)
        {
            RecursiveCheckScripts(child);
        }
    }

    [Serializable]
    public class SerializedPrefabComponent
    {
        public string className;
        public string collection;
        public string pathId;
        public bool builtin;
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