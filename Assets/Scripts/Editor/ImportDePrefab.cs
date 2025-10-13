using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;
using System.Reflection;
using Unity.VisualScripting;
using System.Linq;
using System.Collections;

public class ImportDePrefab : EditorWindow
{
    string inputFile = "Select a file...";
    UnityEngine.Object rootObject = null;
    bool disableImportButton = true;
    List<string> dependencyText = new() { "Select input script." };
    Dictionary<string, string> assetMap = new();
    Dictionary<string, TypeInfo> typeMap = new();

    Dictionary<string, GameObject> createdObjectMap = new();
    Dictionary<string, UnityEngine.Component> createdComponentMap = new();

    [MenuItem("Assets / DePrefab / Import Prefab")]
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

        GUILayout.Space(5);

        EditorGUILayout.BeginHorizontal();
        rootObject = EditorGUILayout.ObjectField("Select Root", rootObject, typeof(GameObject), true);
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
            DoPrefabRebuild(rootObject as GameObject);
        }
        EditorGUI.EndDisabledGroup();
    }

    private void DoPrefabRebuild(GameObject rootObject = null)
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
        CreateGameObjectRecursive(inputAsset, rootObject);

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
                        Debug.Log($"Successfully linked Component {targetType.GetType().FullName} on GameObject {asset.assetName} with target GameObject {createdObjectMap[targetID].name}.");
                    }

                    // Component ref
                    if (createdComponentMap.ContainsKey(targetID))
                    {
                        var targetType = RecursiveSetProperty(property.Key, sourceComponent, createdComponentMap[targetID]);
                        Debug.Log($"Successfully linked Component {targetType.GetType().FullName} on GameObject {asset.assetName} with target Component {createdComponentMap[targetID].GetType().FullName} on GameObject {createdComponentMap[targetID].gameObject.name}.");
                    }
                }
                // set a direct reference to a resource
                else if (property.Value.StartsWith("asset("))
                {
                    var propertyTarget = property.Value[6..^1].Split(',')[0];
                    if (propertyTarget == "invalid") continue;

                    var assetTarget = assetMap[propertyTarget][0..assetMap[propertyTarget].LastIndexOf('.')].Replace("\\", "/");

                    if (assetTarget.StartsWith("Assets/Resources/")) assetTarget = assetTarget[17..];

                    // if a specific asset type was provided, we need to handle the type explicitly.
                    // this is for cases where e.g. 2 assets with the same name but different extensions exist (e.g. font.otf and font.prefab)
                    var explicitType = "";
                    if (property.Value[6..^1].Split(',').Length > 1)
                    {
                        explicitType = property.Value[6..^1].Split(',')[1].Trim();
                    }
                    switch(explicitType)
                    {
                        case "prefab":
                            {
                                var assetLoaded = Resources.Load<GameObject>(assetTarget);
                                RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                            }
                            break;
                        case "":
                            {
                                var assetLoaded = Resources.Load(assetTarget);
                                RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                            }
                            break;
                        default:
                            {
                                Debug.LogWarning($"Using default path to load asset with explicit type {explicitType}");
                                var assetLoaded = Resources.Load(assetTarget);
                                RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                            }
                            break;
                    }

                    Debug.Log($"Successfully set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}.");
                }
                else if (property.Value.StartsWith("int("))
                {
                    var propertyTarget = property.Value[4..^1];
                    if (int.TryParse(propertyTarget, out var intValue))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, intValue);
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTarget} to int.");
                    }
                }
                else if (property.Value.StartsWith("float("))
                {
                    var propertyTarget = property.Value[6..^1];
                    if (float.TryParse(propertyTarget, out var floatValue))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, floatValue);
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTarget} to float.");
                    }
                }
                else if (property.Value.StartsWith("bool("))
                {
                    var propertyTarget = property.Value[5..^1];
                    if (bool.TryParse(propertyTarget, out var boolValue))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, boolValue);
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTarget} to boolean.");
                    }
                }
                else if (property.Value.StartsWith("string("))
                {
                    var propertyTarget = property.Value[7..^1];
                    RecursiveSetProperty(property.Key, sourceComponent, propertyTarget);
                }
                else if (property.Value.StartsWith("vec2("))
                {
                    var propertyTargets = property.Value[5..^1].Split(',');
                    if (float.TryParse(propertyTargets[0].Trim(), out var x) && float.TryParse(propertyTargets[1].Trim(), out var y))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, new Vector2(x, y));
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTargets} to Vector2 values.");
                    }
                }
                else if (property.Value.StartsWith("vec3("))
                {
                    var propertyTargets = property.Value[5..^1].Split(',');
                    if (float.TryParse(propertyTargets[0].Trim(), out var x) && float.TryParse(propertyTargets[1].Trim(), out var y) && float.TryParse(propertyTargets[2].Trim(), out var z))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, new Vector3(x, y, z));
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTargets} to Vector3 values.");
                    }
                }
                else if (property.Value.StartsWith("vec4("))
                {
                    var propertyTargets = property.Value[5..^1].Split(',');
                    if (float.TryParse(propertyTargets[0].Trim(), out var x) && float.TryParse(propertyTargets[1].Trim(), out var y) && float.TryParse(propertyTargets[2].Trim(), out var z) && float.TryParse(propertyTargets[3].Trim(), out var w))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, new Vector4(x, y, z, w));
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTargets} to Vector4 values.");
                    }
                }
                else if (property.Value.StartsWith("rect("))
                {
                    var propertyTargets = property.Value[5..^1].Split(',');
                    if (float.TryParse(propertyTargets[0].Trim(), out var x) && float.TryParse(propertyTargets[1].Trim(), out var y) && float.TryParse(propertyTargets[2].Trim(), out var w) && float.TryParse(propertyTargets[3].Trim(), out var h))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, new Rect(x, y, w, h));
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTargets} to Rect values.");
                    }
                }
                else if (property.Value.StartsWith("color("))
                {
                    var propertyTargets = property.Value[6..^1].Split(',');
                    if (float.TryParse(propertyTargets[0].Trim(), out var r) && float.TryParse(propertyTargets[1].Trim(), out var g) && float.TryParse(propertyTargets[2].Trim(), out var b) && float.TryParse(propertyTargets[3].Trim(), out var a))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, new Color(r, g, b, a));
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTargets} to Color values.");
                    }
                }
                else if (property.Value.Length == 0)
                {
                    Debug.LogWarning($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: provided value is empty.");
                }
                else
                {
                    Debug.LogWarning($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not identify datatype from value {property.Value}.");
                }
            }
        }

        foreach (var child in asset.children)
        {
            ApplyComponentPropertiesRecursive(child);
        }
    }

    private object RecursiveSetProperty(string propertyName, object target, object value)
    {
        try
        {
            var currentProperty = propertyName.Split('.');

            // handle list writes.
            var innerPropertyName = currentProperty[0];
            var isListAccess = false;
            if (innerPropertyName.EndsWith("]"))
            {
                innerPropertyName = innerPropertyName[..innerPropertyName.IndexOf("[")];
                isListAccess = true;
            }

            var targetType = target.GetType();
            Debug.Log($"Target type is {targetType.FullName}, attempt to set key {innerPropertyName}");

            var memberInfo = targetType.GetField(innerPropertyName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            Debug.Log($"Target property is {memberInfo.Name}");
            
            if (currentProperty.Length > 1 && isListAccess)
            {
                var fieldValue = memberInfo.GetValue(target);
                if (fieldValue == null)
                {
                    throw new Exception($"List field {memberInfo.Name} was null at rebuild time.");
                }

                var startIndex = propertyName.IndexOf('[') + 1;
                var indexLen = propertyName.IndexOf(']') - startIndex;
                var fieldIndexStr = propertyName.Substring(startIndex, indexLen);
                if (!int.TryParse(fieldIndexStr, out var fieldNumber))
                {
                    throw new Exception($"List field {memberInfo.Name} references invalid field number {propertyName.Substring(propertyName.IndexOf('['), propertyName.IndexOf(']'))}.");
                }

                var genericType = fieldValue.GetType().GenericTypeArguments[0];
                if (fieldValue is not IList listValue)
                {
                    throw new Exception($"List field {memberInfo.Name} was null when converting to IList.");
                }
                while (listValue.Count < (fieldNumber + 1))
                {
                    dynamic newItem = Activator.CreateInstance(genericType);
                    listValue.Add(newItem);
                    Debug.Log($"Added new item to list {memberInfo.Name}.");
                }

                var subPropertyName = string.Join(".", currentProperty[1..]);
                Debug.Log($"Total property name is {propertyName}, property is list, target index is {fieldNumber}, recursing to handle sub-property {subPropertyName} on next type {listValue[fieldNumber].GetType().FullName}");

                listValue[fieldNumber] = RecursiveSetProperty(subPropertyName, listValue[fieldNumber], value);
                Debug.Log(listValue[fieldNumber]);
                return listValue[fieldNumber];
            }
            else if (currentProperty.Length > 1)
            {
                var subPropertyName = string.Join(".", currentProperty[1..]);
                Debug.Log($"Total property name is {propertyName}, recursing to handle sub-property {subPropertyName} on next type {memberInfo.GetValue(target).GetType().FullName}");
                return RecursiveSetProperty(subPropertyName, memberInfo.GetValue(target), value);
            }
            else
            {
                if (value is GameObject goValue && typeof(Component).IsAssignableFrom(memberInfo.FieldType))
                {
                    var componentTarget = goValue.GetComponent(memberInfo.FieldType);
                    memberInfo.SetValue(target, componentTarget);
                }
                else
                {
                    memberInfo.SetValue(target, value);
                }    
                Debug.Log($"Successfully set target property {memberInfo.Name} to new value {value}.");
                return target;
            }
        } catch (Exception e)
        {
            // attempt to set the value with SerializedObject instead.
            if (target is UnityEngine.Object unityObject)
            {
                Debug.Log($"Could not set field {propertyName} via reflection, will try with SerializedObject instead.");
                var serializedObject = new SerializedObject(unityObject);
                serializedObject.Update();
                var unityProperty = serializedObject.FindProperty(propertyName);
                if (unityProperty != null)
                {
                    switch (unityProperty.type)
                    {
                        case "int":
                        case "Enum":
                        case "LayerMask":
                            unityProperty.intValue = Convert.ToInt32(value);
                            break;
                        case "float":
                            unityProperty.floatValue = Convert.ToSingle(value);
                            break;
                        case "bool":
                            unityProperty.boolValue = Convert.ToBoolean(value); ;
                            break;
                        case "Vector2":
                            unityProperty.vector2Value = (Vector2)value;
                            break;
                        case "Vector3":
                            try
                            {
                                unityProperty.vector3Value = (Vector3)value;
                            } catch (InvalidCastException)
                            {
                                var vec2Value = (Vector2)value;
                                unityProperty.vector3Value = new Vector3(vec2Value.x, vec2Value.y);
                            }
                            break;
                        case "Vector4":
                            unityProperty.vector4Value = (Vector4)value;
                            break;
                        case "Quaternion":
                            if (value is Vector4 vec4Value)
                                unityProperty.quaternionValue = new Quaternion(vec4Value.x, vec4Value.y, vec4Value.z, vec4Value.w);
                            else
                                Debug.LogWarning($"Could not construct Quaternion value from input value {value}.");
                            break;
                        case "Rect":
                            unityProperty.rectValue = (Rect)value;
                            break;
                        case "Color":
                            unityProperty.colorValue = (Color)value;
                            break;
                        case "string":
                            unityProperty.stringValue = (string)value;
                            break;
                        case "vector":
                            // unityProperty is a list. add this value to the list.
                            if (unityProperty.isArray)
                            {
                                unityProperty.InsertArrayElementAtIndex(unityProperty.arraySize);
                                Debug.LogError("WARN: don't know how to handle List in reflection");
                            }
                            break;
                        default:
                            Debug.LogWarning($"Did not understand type of field {propertyName}: {unityProperty.type}.");
                            return null;
                    }

                    serializedObject.ApplyModifiedProperties();
                    Debug.Log($"Successfully set field {propertyName} via SerializedObject to value {value}.");
                    return serializedObject;
                } else
                {
                    Debug.LogWarning($"Could not set field {propertyName} via SerializedObject: field could not be found.");
                }
            }
            return null;
        }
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
        if (!asset.enabled) gameObject.SetActive(false);
        gameObject.layer = asset.layer;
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

    private bool FindAssetByFilename(string filename, string extension = null)
    {
        // TODO: this MUST consider the type of the asset.
        if (assetMap.ContainsKey(filename)) return true;

        foreach (string file in Directory.EnumerateFiles("Assets/Resources", extension != null ? $"*{extension}" : "*.*", SearchOption.AllDirectories))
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
                    var propertyValues = property.Value[6..^1].Split(',');
                    if (propertyValues[0] != "invalid" && !FindAssetByFilename(propertyValues[0], propertyValues.Length > 1 ? $".{propertyValues[1].Trim()}" : null))
                        dependencyText.Add($"Asset reference to {property.Value} was unresolved for object with name {current.assetName}.");
                    else
                        Debug.Log($"Asset reference to {propertyValues[0]} on {current.assetName} exists.");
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
        public bool enabled;
        public int layer;

        // child GameObjects attached to this asset
        public List<SerializedPrefabAsset> children;
        // components attached to this asset
        public List<SerializedPrefabComponent> components;
    }
}