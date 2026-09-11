using Google.Protobuf.Reflection;
using hive;
using Newtonsoft.Json;
using NUnit.Framework.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using static ImportDeAtlas;
using static UnityEngine.GraphicsBuffer;

public class ImportDePrefab : EditorWindow
{
    string inputFile = "Select a file...";
    UnityEngine.Object rootObject = null;
    bool disableImportButton = true;
    List<string> dependencyText = new() { "Select input script." };
    Dictionary<string, string> assetMap = new();
    Dictionary<string, string> resourceMap = new();
    Dictionary<string, TypeInfo> typeMap = new();
    Dictionary<string, List<TypeInfo>> _typeDictionary = null;

    Dictionary<string, SerializedMaterialDependency> materialDeps = new();

    Dictionary<string, GameObject> createdObjectMap = new();
    Dictionary<string, UnityEngine.Component> createdComponentMap = new();

    Vector2 ScrollPos, ScrollPos2;

    private class MemberInfo
    {
        private FieldInfo field;
        private PropertyInfo property;

        public MemberInfo(string field, Type type)
        {
            this.field = type.GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            this.property = type.GetProperty(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        }

        public bool HasMember() => field != null || property != null;

        public void SetValue(object target, object value)
        {
            // handle specific conversions which can't be automatically handled.
            if (this.GetMemberType() == typeof(LayerMask))
            {
                value = new LayerMask() { value = (int)value };
            }
            if (this.GetMemberType() == typeof(UnityEngine.Font) && value is GameObject go)
            {
                value = go.GetComponent<UIFont>().dynamicFont;
            }

            if (this.field != null)
            {
                if (this.field.FieldType.IsEnum)
                {
                    value = Enum.ToObject(this.field.FieldType, value);
                }
                else
                {
                    try
                    {
                        value = Convert.ChangeType(value, this.field.FieldType);
                    }
                    catch (InvalidCastException) { }
                    catch (OverflowException)
                    {
                        value = Convert.ChangeType(value, typeof(int));
                        value = (uint)(int)value;
                    }
                }
                if (typeof(Component).IsAssignableFrom(this.field.FieldType))
                {
                    if (value is GameObject objectTarget)
                    {
                        value = objectTarget.GetComponent(this.field.FieldType);
                    }
                }
                this.field.SetValue(target, value);
            }
            if (this.property != null)
            {
                if (this.property.PropertyType.IsEnum)
                {
                    value = Enum.ToObject(this.property.PropertyType, value);
                }
                else
                {
                    try
                    {
                        value = Convert.ChangeType(value, this.property.PropertyType);
                    }
                    catch (InvalidCastException) { }
                    catch (OverflowException)
                    {
                        value = Convert.ChangeType(value, typeof(int));
                        value = (uint)(int)value;
                    }
                }
                if (typeof(Component).IsAssignableFrom(this.property.PropertyType))
                {
                    if (value is GameObject objectTarget)
                    {
                        value = objectTarget.GetComponent(this.property.PropertyType);
                    }
                }
                this.property.SetValue(target, value);
            }
        }

        public object GetValue(object target)
        {
            if (this.field != null)
            {
                return this.field.GetValue(target);
            }
            if (this.property != null)
            {
                return this.property.GetValue(target);
            }
            return null;
        }

        public Type GetMemberType()
        {
            if (this.field != null)
            {
                return this.field.FieldType;
            }
            if (this.property != null)
            {
                return this.property.PropertyType;
            }
            return null;
        }

        public Type GetBaseType()
        {
            if (this.field != null)
            {
                return this.field.FieldType.BaseType;
            }
            if (this.property != null)
            {
                return this.property.PropertyType.BaseType;
            }
            return null;
        }

        public string GetTypeName()
        {
            if (this.field != null)
            {
                return this.field.FieldType.Name;
            }
            if (this.property != null)
            {
                return this.property.PropertyType.Name;
            }
            return null;
        }
    }

    [MenuItem("Assets / DePrefab / Import Prefab")]
    public static void ShowImportWindow()
    {
        GetWindow(typeof(ImportDePrefab));
    }

    public void StartUnguided(string input, GameObject root)
    {
        inputFile = Path.GetFullPath(input);
        Debug.Log($"Start unguided asset deprefab with input path {inputFile}");

        if (!File.Exists(inputFile))
            throw new Exception($"Input file {input} for deprefab does not exist.");

        CheckDependencies();

        if (dependencyText.Count != 1 || dependencyText[0] != "No import errors!")
        {
            foreach(var line in dependencyText)
            {
                Debug.LogError(line);
            }
            throw new Exception($"Prefab {input} has unmet dependencies, unguided deprefab cannot proceed.");
        }

        var newObject = DoPrefabRebuild(root);

        var outputPath = string.Join("/", input.Replace("Assets/ExportedPrefab/", "Resources/").Split("/")[..^1]);
        Debug.Log($"Exporting prefab from {newObject.name} to path {outputPath}");

        // create any missing directories
        Directory.CreateDirectory(Application.dataPath + "/" + outputPath);
        //Debug.Log($"Created directories at path {Application.dataPath + "/" + outputPath}");

        // save prefab
        GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(newObject, $"Assets/{outputPath}/{newObject.name}.prefab", out var success);

        if (success)
        {
            //Debug.Log($"Prefab {outputPath}/{newObject.name} saved successfully.");
            Undo.DestroyObjectImmediate(newObject);
        }
        else
        {
            throw new Exception($"Failed to save prefab to {outputPath}/{newObject.name}.");
        }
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

        ScrollPos = EditorGUILayout.BeginScrollView(ScrollPos, GUILayout.Height(200));
        //EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.TextArea(string.Join('\n', dependencyText));
        //EditorGUI.EndDisabledGroup();
        EditorGUILayout.EndScrollView();

        GUILayout.Label("Matched Assets");

        ScrollPos2 = EditorGUILayout.BeginScrollView(ScrollPos2, GUILayout.Height(200));
        EditorGUI.BeginDisabledGroup(true);
        var assetsMapped = new List<string>();
        foreach (var asset in assetMap)
        {
            if (asset.Key.Contains(':'))
            {
                assetsMapped.Add($"{asset.Key.Split(':')[1]} {asset.Key.Split(':')[0]} = {asset.Value.Replace("\\", "/")}");
            }
            else
            {
                assetsMapped.Add($"{asset.Key} = {asset.Value.Replace("\\", "/")}");
            }
        }
        foreach (var type in typeMap)
        {
            assetsMapped.Add($"MonoBehaviour {type.Key} = {type.Value.FullName}");
        }
        foreach (var asset in resourceMap)
        {
            assetsMapped.Add($"{asset.Key} = {asset.Value.Replace("\\", "/")}");
        }
        EditorGUILayout.TextArea(string.Join('\n', assetsMapped));
        EditorGUI.EndDisabledGroup();
        EditorGUILayout.EndScrollView();

        EditorGUI.BeginDisabledGroup(disableImportButton);
        if (GUILayout.Button("Rebuild") && !disableImportButton)
        {
            disableImportButton = true;
            DoPrefabRebuild(rootObject as GameObject);
        }
        EditorGUI.EndDisabledGroup();
    }

    private GameObject DoPrefabRebuild(GameObject rootObject = null)
    {
        // clean up any previous build.
        foreach (var go in createdObjectMap)
        {
            GameObject.DestroyImmediate(go.Value);
        }
        createdComponentMap = new();
        createdObjectMap = new();

        // for any shader dependencies added to resourceMap, create them first.
        foreach (var dep in resourceMap)
        {
            if (dep.Key.StartsWith("Shader ") && dep.Value == "Create New")
            {
                var shader = materialDeps[dep.Key].shader;

                // create shader
                if (!Directory.Exists($"Assets/Resources/{shader.shaderPath}"))
                    Directory.CreateDirectory($"Assets/Resources/{shader.shaderPath}");
                string shaderPath = $"Assets/Resources/{shader.shaderPath}/{shader.shaderFileName}.shader";
                if (string.IsNullOrEmpty(shader.shaderPath))
                    shaderPath = EditorUtility.SaveFilePanel("Select Shader Output", $"Assets/Resources/{shader.shaderPath}", $"{shader.shaderFileName}.shader", "shader");
                if (shaderPath == "")
                {
                    //Debug.LogWarning("You must provide a path for the shader output.");
                    return null;
                }

                var propertyLines = new List<string>();
                foreach (var property in shader.shaderProperties)
                {
                    var propertyText = $"\t\t{property.Key}(\"{property.Key}\", {property.Value}) = ";

                    var propertyValue = property.Value.Split("(")[0];

                    switch (propertyValue)
                    {
                        case "Color":
                            propertyText += "(1, 1, 1, 1)";
                            break;
                        case "Int":
                        case "Integer":
                            propertyText += "1";
                            break;
                        case "Float":
                            propertyText += "1.0";
                            break;
                        case "2D":
                        case "2DArray":
                        case "3D":
                        case "Cube":
                        case "CubeArray":
                            propertyText += "\"\" {}";
                            break;
                        case "Vector":
                            propertyText += "(1, 1, 1, 1)";
                            break;
                        case "Range":
                            propertyText += property.Value.Split("(")[1].Split(",")[0];
                            break;
                        default:
                            //Debug.LogWarning($"Did not recognize shader property type {property.Value}.");
                            break;
                    }

                    propertyLines.Add(propertyText);
                }

                var shaderText = string.Format(ShaderTemplate, shader.shaderName, string.Join('\n', propertyLines)).Replace("\r\n", "\n");
                File.WriteAllText(shaderPath, shaderText);
            }
        }

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        // also handle any material dependencies.
        foreach (var dep in resourceMap)
        {
            if (dep.Key.StartsWith("Material ") && dep.Value == "Create New")
            {
                var material = materialDeps[dep.Key].material;
                var shader = materialDeps[dep.Key].shader;

                // create material
                if (!Directory.Exists($"Assets/Resources/{material.materialPath}"))
                    Directory.CreateDirectory($"Assets/Resources/{material.materialPath}");
                string materialPath = $"Assets/Resources/{material.materialPath}/{material.materialName}.mat";
                if (string.IsNullOrEmpty(material.materialPath))
                    materialPath = EditorUtility.SaveFilePanel("Select Material Output", $"Assets/Resources/{material.materialPath}", $"{material.materialName}.mat", "mat");
                if (materialPath == "")
                {
                    //Debug.LogWarning("You must provide a path for the material output.");
                    return null;
                }

                var shd = Shader.Find(shader.shaderName);
                if (shd == null)
                {
                    throw new Exception($"Shader {shader.shaderName} is missing for material {material.materialName}.");
                }
                Material newMaterial = new(shd);
                foreach (var property in material.materialOverrides)
                {
                    if (property.Value.StartsWith("texture("))
                    {
                        string[] textureValues = property.Value[8..^1].Split(',');
                        if (string.IsNullOrEmpty(textureValues[0])) continue;
                        Texture textureAsset = null;
                        if (assetMap[$"{textureValues[0]}:Texture"] == "unity default resources/white")
                        {
                            textureAsset = Texture2D.whiteTexture;
                        }
                        else
                        {
                            string texturePath = assetMap[$"{textureValues[0]}:Texture"].Substring(0, assetMap[$"{textureValues[0]}:Texture"].LastIndexOf('.')).Replace('\\', '/').Replace("Assets/Resources/", "");
                            textureAsset = Resources.Load<Texture>(texturePath);
                        }

                        newMaterial.SetTexture(property.Key, textureAsset);
                        newMaterial.SetTextureScale(property.Key, new Vector2(float.Parse(textureValues[1].Trim()), float.Parse(textureValues[2].Trim())));
                        newMaterial.SetTextureOffset(property.Key, new Vector2(float.Parse(textureValues[3].Trim()), float.Parse(textureValues[4].Trim())));
                    }
                    else if (property.Value.StartsWith("color("))
                    {
                        string[] colorValues = property.Value[6..^1].Split(',');
                        newMaterial.SetColor(property.Key, new Color(float.Parse(colorValues[0].Trim()), float.Parse(colorValues[1].Trim()), float.Parse(colorValues[2].Trim()), float.Parse(colorValues[3].Trim())));
                    }
                    else if (property.Value.StartsWith("float("))
                    {
                        newMaterial.SetFloat(property.Key, float.Parse(property.Value[6..^1]));
                    }
                    else
                    {
                        //Debug.LogWarning($"Could not determine how to assign value of {property.Value} to material override {property.Key}.");
                    }
                }

                AssetDatabase.CreateAsset(newMaterial, materialPath.Substring(materialPath.IndexOf("Assets/")));
                AssetDatabase.SaveAssets();
                //resourceMap[$"Material {material.materialName}"] = materialPath;
                assetMap[$"{material.materialName}:Material"] = materialPath.Substring(materialPath.IndexOf("Assets/"));
            }
        }

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        // 1. recreate the GameObject structure inside the currently-open scene. tag all GOs with the collection and path ID to easily find them later.
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabAsset>(File.ReadAllText(inputFile));
        var obj = CreateGameObjectRecursive(inputAsset, rootObject);

        // 2. on each GO in the structure, add its components. if possible, tag the components with collection and path IDs.
        CreateComponentsRecursive(inputAsset);

        // 3. apply references and asset references as well as properties.
        ApplyComponentPropertiesRecursive(inputAsset);

        // 4. reapply rotations to all Transform objects
        ApplyComponentRotations(inputAsset);

        return obj;
    }

    private void ApplyComponentRotations(SerializedPrefabAsset asset)
    {
        foreach (var component in asset.components)
        {
            var sourceComponent = createdComponentMap[$"{component.collection}:{component.pathId}"];

            if (component.className != "Transform" || sourceComponent is not Transform transformComponent) continue;
            var rotX = float.Parse(component.propertyReprs["m_LocalRotation.x"].Split('(')[1].Split(')')[0]);
            var rotY = float.Parse(component.propertyReprs["m_LocalRotation.y"].Split('(')[1].Split(')')[0]);
            var rotZ = float.Parse(component.propertyReprs["m_LocalRotation.z"].Split('(')[1].Split(')')[0]);
            var rotW = float.Parse(component.propertyReprs["m_LocalRotation.w"].Split('(')[1].Split(')')[0]);

            transformComponent.localRotation = new Quaternion(rotX, rotY, rotZ, rotW);
        }

        foreach (var child in asset.children)
        {
            ApplyComponentRotations(child);
        }
    }

    private void ApplyComponentPropertiesRecursive(SerializedPrefabAsset asset)
    {
        foreach (var component in asset.components)
        {
            var sourceComponent = createdComponentMap[$"{component.collection}:{component.pathId}"];
            foreach (var property in component.propertyReprs)
            {
                if (property.Key == "m_Mesh" && string.IsNullOrEmpty(property.Value[6..^1].Split(',')[0].Trim()) && string.IsNullOrEmpty(property.Value[6..^1].Split(',')[1].Trim()) && property.Value[6..^1].Split(',')[2].Trim() == "Mesh_2018_3")
                {
                    continue;
                }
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
                        //Debug.Log($"Successfully linked Component {targetType.GetType().FullName} on GameObject {asset.assetName} with target GameObject {createdObjectMap[targetID].name}.");
                    }

                    // Component ref
                    if (createdComponentMap.ContainsKey(targetID))
                    {
                        var targetType = RecursiveSetProperty(property.Key, sourceComponent, createdComponentMap[targetID]);
                        //Debug.Log($"Successfully linked Component {targetType.GetType().FullName} on GameObject {asset.assetName} with target Component {createdComponentMap[targetID].GetType().FullName} on GameObject {createdComponentMap[targetID].gameObject.name}.");
                    }
                }
                // set a direct reference to a resource
                else if (property.Value.StartsWith("asset("))
                {
                    var propertyTarget = property.Value[6..^1].Split(',')[0];
                    if (propertyTarget == "invalid") continue;
                    var propertyType = property.Value[6..^1].Split(',')[2].Trim();

                    if (!assetMap.ContainsKey($"{propertyTarget}:{propertyType}"))
                    {
                        // this is a special case to try and handle generated materials/shaders.
                        propertyType = propertyType.Split('_')[0];
                    }

                    if (assetMap[$"{propertyTarget}:{propertyType}"] == "unity default resources/Default-Material")
                    {
                        Material defaultStandard = new Material(Shader.Find("Standard"));
                        RecursiveSetProperty(property.Key, sourceComponent, defaultStandard);
                    }
                    else if (assetMap[$"{propertyTarget}:{propertyType}"] == "unity default resources/Default-Particle")
                    {
                        Material defaultParticleMat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
                        RecursiveSetProperty(property.Key, sourceComponent, defaultParticleMat);
                    }
                    else if (assetMap[$"{propertyTarget}:{propertyType}"].StartsWith("unity default resources/"))
                    {
                        var assetTarget = assetMap[$"{propertyTarget}:{propertyType}"];
                        var defaultResourceAssets = AssetDatabase.LoadAllAssetsAtPath("Library/unity default resources");
                        var defaultResource = defaultResourceAssets.First(x => x.name == assetTarget.Split('/')[1]);
                        if (defaultResource != null)
                        {
                            RecursiveSetProperty(property.Key, sourceComponent, defaultResource);
                        }
                        else
                        {
                            Debug.LogError($"Couldn't set default resource on {asset.assetName} to {assetTarget.Split('/')[1]}");
                        }
                    }
                    else
                    {
                        var assetTarget = assetMap[$"{propertyTarget}:{propertyType}"][0..assetMap[$"{propertyTarget}:{propertyType}"].LastIndexOf('.')].Replace("\\", "/");

                        if (assetTarget.StartsWith("Assets/Resources/")) assetTarget = assetTarget[17..];

                        // if a specific asset type was provided, we need to handle the type explicitly.
                        // this is for cases where e.g. 2 assets with the same name but different extensions exist (e.g. font.otf and font.prefab)
                        var explicitType = "";
                        if (property.Value[6..^1].Split(',').Length > 1)
                        {
                            explicitType = property.Value[6..^1].Split(',')[3].Trim();
                        }
                        if (explicitType == "prefab" && assetMap[$"{propertyTarget}:{propertyType}"].EndsWith(".asset"))
                        {
                            // ScriptableObject prefab/asset confusion
                            explicitType = "";
                        }
                        switch (explicitType)
                        {
                            case "prefab":
                                {
                                    var assetLoaded = Resources.Load<GameObject>(assetTarget);
                                    RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                                }
                                break;
                            case "controller":
                                {
                                    var assetLoaded = Resources.Load<RuntimeAnimatorController>(assetTarget);
                                    RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                                }
                                break;
                            case "":
                                {
                                    var assetLoaded = Resources.Load(assetTarget);
                                    if (assetLoaded == null)
                                    {
                                        var allExtraAssets = AssetDatabase.LoadAllAssetsAtPath("Library/unity default resources");
                                        if (allExtraAssets.Any(x => x.name == assetTarget))
                                        {
                                            assetLoaded = allExtraAssets.First(x => x.name == assetTarget);
                                        }
                                    }
                                    RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                                }
                                break;
                            default:
                                {
                                    //Debug.LogWarning($"Using default path to load asset with explicit type {explicitType}");
                                    var assetLoaded = Resources.Load(assetTarget);
                                    if (assetLoaded == null)
                                    {
                                        var allExtraAssets = AssetDatabase.LoadAllAssetsAtPath("Library/unity default resources");
                                        if (allExtraAssets.Any(x => x.name == assetTarget))
                                        {
                                            assetLoaded = allExtraAssets.First(x => x.name == assetTarget);
                                        }
                                    }
                                    RecursiveSetProperty(property.Key, sourceComponent, assetLoaded);
                                }
                                break;
                        }
                    }

                    //Debug.Log($"Successfully set property {property.Key} for target Component {sourceComponent?.GetType().FullName ?? "null?"} on GameObject {asset.assetName}.");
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
                else if (property.Value.StartsWith("uint("))
                {
                    var propertyTarget = property.Value[5..^1];
                    if (uint.TryParse(propertyTarget, out var intValue))
                    {
                        RecursiveSetProperty(property.Key, sourceComponent, intValue);
                    }
                    else
                    {
                        Debug.LogError($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not parse {propertyTarget} to uint.");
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
                    //Debug.LogWarning($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: provided value is empty.");
                }
                else
                {
                    //Debug.LogWarning($"Could not set property {property.Key} for target Component {sourceComponent.GetType().FullName} on GameObject {asset.assetName}: could not identify datatype from value {property.Value}.");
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
        //Debug.Log($"Attempt to set field {propertyName} with Reflection.");

        if (target == null)
        {
            //Debug.LogWarning("Component was null during property set.");
            return target;
        }

        var currentPropertyName = propertyName.Split('.')[0];
        var nextPropertyName = string.Join('.', propertyName.Split('.')[1..]);

        if (currentPropertyName.Contains('['))
        {
            var subPropertyName = currentPropertyName.Split('[')[0];
            var subPropertyIndex = int.Parse(currentPropertyName.Split('[')[1].Split(']')[0]);

            var targetType = target.GetType();
            var fieldInfo = new MemberInfo(subPropertyName, targetType);

            if (fieldInfo.HasMember())
            {
                var fieldValue = fieldInfo.GetValue(target);

                if (fieldInfo.GetBaseType() == typeof(Array))
                {
                    if (fieldValue is not Array arrayValue)
                    {
                        arrayValue = Array.CreateInstance(fieldInfo.GetMemberType().GetElementType(), 0);
                    }
                    if (arrayValue.Length < (subPropertyIndex + 1))
                    {
                        var newArrayValue = Array.CreateInstance(fieldInfo.GetMemberType().GetElementType(), subPropertyIndex + 1);
                        for (var index = 0; index < arrayValue.Length; index++)
                        {
                            newArrayValue.SetValue(arrayValue.GetValue(index), index);
                        }
                        // only need to create the instance if we are accessing a subproperty. if not accessing a subproperty we can just directly set the index later.
                        if (!string.IsNullOrEmpty(nextPropertyName))
                            newArrayValue.SetValue(Activator.CreateInstance(fieldInfo.GetMemberType().GetElementType()), newArrayValue.Length - 1);
                        arrayValue = newArrayValue;
                    }
                    if (!string.IsNullOrEmpty(nextPropertyName))
                    {
                        arrayValue.SetValue(RecursiveSetProperty(nextPropertyName, arrayValue.GetValue(subPropertyIndex), value), subPropertyIndex);
                    }
                    else
                    {
                        arrayValue.SetValue(value, subPropertyIndex);
                    }
                    fieldInfo.SetValue(target, arrayValue);
                }
                else if (fieldInfo.GetTypeName() == "List`1")
                {
                    if (fieldValue is not IList listValue)
                    {
                        listValue = (IList) Activator.CreateInstance(fieldInfo.GetMemberType());
                    }
                    var genericType = fieldInfo.GetMemberType().GenericTypeArguments[0];
                    while (listValue.Count < (subPropertyIndex + 1))
                    {
                        if (genericType == typeof(Transform))
                        {
                            listValue.Add(null);
                        }
                        else
                        {
                            dynamic newItem = Activator.CreateInstance(genericType);
                            listValue.Add(newItem);
                            if (newItem is GameObject newItemGo) DestroyImmediate(newItemGo);
                        }
                    }

                    if (!string.IsNullOrEmpty(nextPropertyName))
                    {
                        listValue[subPropertyIndex] = RecursiveSetProperty(nextPropertyName, listValue[subPropertyIndex], value);
                    }
                    else
                    {
                        listValue[subPropertyIndex] = value;
                    }
                    fieldInfo.SetValue(target, listValue);
                }
                else
                {
                    //Debug.LogWarning($"Expanded array type is not an array on property {nextPropertyName}.");
                }
            } 
            else 
            {
                // must be set by serialized object instead.
                if (target is UnityEngine.Object unityObject)
                {
                    //Debug.Log($"Could not set field {propertyName} via reflection, will try with SerializedObject instead.");
                    SetViaSerializedObject(propertyName, unityObject, value);
                }
            }
        }
        else
        {
            var targetType = target.GetType();
            var fieldInfo = new MemberInfo(currentPropertyName, targetType);

            if (fieldInfo.HasMember() && string.IsNullOrEmpty(nextPropertyName))
            {
                fieldInfo.SetValue(target, value);
            }
            else if (fieldInfo.HasMember())
            {
                if (fieldInfo.GetValue(target) == null)
                {
                    fieldInfo.SetValue(target, Activator.CreateInstance(fieldInfo.GetMemberType()));
                }
                fieldInfo.SetValue(target, RecursiveSetProperty(nextPropertyName, fieldInfo.GetValue(target), value));
            }
            else
            {
                // must be set by serialized object instead.
                if (target is UnityEngine.Object unityObject)
                {
                    //Debug.Log($"Could not set field {propertyName} via reflection, will try with SerializedObject instead.");
                    SetViaSerializedObject(propertyName, unityObject, value);
                }
            }
        }

        //Debug.Log($"Successfully set field {propertyName} via Reflection to value {value}.");
        return target;
    }

    private bool SetSerializedProperty(SerializedProperty unityProperty, object value, bool isArray, int targetIndex)
    {
        string unityPropertyNonGeneric = unityProperty.type.Split('<')[0];
        switch (unityPropertyNonGeneric)
        {
            case "int":
            case "short":
            case "byte":
            case "Enum":
            case "LayerMask":
                unityProperty.intValue = Convert.ToInt32(value);
                break;
            case "float":
                unityProperty.floatValue = Convert.ToSingle(value);
                break;
            case "bool":
                unityProperty.boolValue = Convert.ToBoolean(value);
                break;
            case "Vector2":
                unityProperty.vector2Value = (Vector2)value;
                break;
            case "Vector3":
                try
                {
                    unityProperty.vector3Value = (Vector3)value;
                }
                catch (InvalidCastException)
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
                else if (value is Quaternion quatValue)
                    unityProperty.quaternionValue = quatValue;
                //else
                    //Debug.LogWarning($"Could not construct Quaternion value from input value {value}.");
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
            case "uint":
                unityProperty.uintValue = Convert.ToUInt32(value);
                break;
            case "ushort":
                unityProperty.uintValue = Convert.ToUInt16(value);
                break;
            case "vector":
                // unityProperty is a list. add this value to the list.
                if (unityProperty.isArray && isArray)
                {
                    try
                    {
                        unityProperty.DeleteArrayElementAtIndex(targetIndex);
                    }
                    catch
                    {

                    }
                    unityProperty.InsertArrayElementAtIndex(targetIndex);
                    var inArrayProperty = unityProperty.GetArrayElementAtIndex(targetIndex);
                    SetSerializedProperty(inArrayProperty, value, false, 0);
                    //Debug.Log($"Successfully set in-array property for index {targetIndex} on {unityProperty.name}");
                }
                break;
            case "PPtr":
                unityProperty.objectReferenceValue = (UnityEngine.Object)value;
                break;
            default:
                //Debug.LogWarning($"Did not understand type of field {unityProperty.name}: {unityProperty.type}.");
                return false;
        }
        return true;
    }

    private object SetViaSerializedObject(string propertyName, UnityEngine.Object unityObject, object value)
    {
        var serializedObject = new SerializedObject(unityObject);
        serializedObject.Update();

        // propertyName will either be:
        // 1. a fully-qualified property name which we can feed into FindProperty directly (e.g. `m_LocalRotation.x`)
        // 2. an array-indexed property name which we need to index, potentially recursively

        if (!propertyName.Contains("["))
        {
            // fully-qualified name, handle normally
            var unityProperty = serializedObject.FindProperty(propertyName);
            if (unityProperty != null)
            {
                if (!SetSerializedProperty(unityProperty, value, false, 0)) return null;
                serializedObject.ApplyModifiedProperties();
                //Debug.Log($"Successfully set field {propertyName} via SerializedObject to value {value}.");
                return serializedObject;
            }
            else
            {
                //Debug.LogWarning($"Could not set field {propertyName} via SerializedObject: field could not be found.");
            }
        }
        else
        {
            // array-indexed name, need to either access or create at index + set directly
            // FOR NOW WE WILL ASSUME NO RECURSIVE ACCESS. likely need to fix later?
            var baseProperty = serializedObject.FindProperty(propertyName.Split('[')[0]);
            var targetIndex = int.Parse(propertyName.Split('[')[1].Split(']')[0]);
            if (!baseProperty.isArray)
            {
                //Debug.LogWarning("Attempted array access on a type which is not an array.");
                return null;
            }

            while (baseProperty.arraySize < targetIndex + 1)
            {
                baseProperty.InsertArrayElementAtIndex(baseProperty.arraySize);
            }

            var unityProperty = baseProperty.GetArrayElementAtIndex(targetIndex);
            if (!string.IsNullOrEmpty(propertyName.Split(']')[1]))
            {
                unityProperty = unityProperty.FindPropertyRelative(propertyName.Split(']')[1].Substring(1));
            }
            if (unityProperty != null)
            {
                if (!SetSerializedProperty(unityProperty, value, false, 0)) return null;
                serializedObject.ApplyModifiedProperties();
                //Debug.Log($"Successfully set field {propertyName} via SerializedObject to value {value}.");
                return serializedObject;
            }
            else
            {
                //Debug.LogWarning($"Could not set field {propertyName} via SerializedObject: field could not be found.");
                //Debug.LogWarning($"Array access details: base={propertyName.Split('[')[0]}, index={targetIndex}, inner={propertyName.Split(']')[1]}.");
            }
        }


        return null;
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
                Debug.LogError($"No Type was found with name {component.className}.");
                createdComponentMap[cdid] = null;
                continue;
            }

            var newComponent = createdObjectMap[did].AddComponent(typeMap[component.className]);
            if (newComponent == null)
            {
                try
                {
                    newComponent = createdObjectMap[did].GetComponent(typeMap[component.className]);
                }
                catch (ArgumentException)
                {
                    //Debug.LogWarning($"Type {typeMap[component.className].Name} could not be created or retrieved.");
                    continue;
                }
            }
            if (newComponent is Behaviour behaviour)
            {
                behaviour.enabled = component.enabled;
            }
            createdComponentMap[cdid] = newComponent;
        }

        foreach (var child in asset.children)
        {
            CreateComponentsRecursive(child);
        }
    }

    private GameObject CreateGameObjectRecursive(SerializedPrefabAsset asset, GameObject parent)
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
        if (asset.tag != "Untagged")
        {
            if (!InternalEditorUtility.tags.Contains(asset.tag))
            {
                InternalEditorUtility.AddTag(asset.tag);
                Debug.Log($"Successfully created tag: {asset.tag}");
            }
            gameObject.tag = asset.tag;
        }
        createdObjectMap[did] = gameObject;

        if (parent != null) gameObject.transform.parent = parent.transform;

        foreach (var child in asset.children)
        {
            CreateGameObjectRecursive(child, gameObject);
        }

        return gameObject;
    }

    private void CheckDependencies()
    {
        disableImportButton = true;
        dependencyText = new();

        try
        {
            var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabAsset>(File.ReadAllText(inputFile));
            if (!(inputAsset.wasAutoImported ?? false))
            {
                throw new Exception("Cannot proceed with de-prefab as auto-import has not been run yet.");
            }

            // 1. ensure all `ref` are referencing a valid object in the prefab
            // 2. ensure all `asset` are referencing an existing asset
            // 3. ensure all components exist

            //Debug.Log("checking references");
            RecursiveCheckReferences(inputAsset, inputAsset);
            RecursiveCheckAssets(inputAsset);
            RecursiveCheckScripts(inputAsset);
        }
        catch (Exception e)
        {
            dependencyText.Add("Cannot import due to exception while reading:");
            foreach (var line in e.Message.Split('\n'))
            {
                dependencyText.Add(line);
            }
            foreach (var line in e.StackTrace.Split('\n'))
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
                    //else
                        //Debug.Log($"Reference on {current.assetName} exists.");
                }
            }
        }

        foreach (var child in current.children)
        {
            RecursiveCheckReferences(child, root);
        }
    }

    private bool FindAssetByFilename(string filename, string assetType, string path = null, string extension = null)
    {
        // TODO: this MUST consider the type of the asset.
        if (assetMap.ContainsKey($"{filename}:{assetType}")) return true;

        if (filename == "unity default resources/Default-Material")
        {
            assetMap[$"{filename}:{assetType}"] = "unity default resources/Default-Material";
            return true;
        }

        if (filename == "unity default resources/Default-Particle")
        {
            assetMap[$"{filename}:{assetType}"] = "unity default resources/Default-Particle";
            return true;
        }

        if (filename.StartsWith("unity default resources/"))
        {
            var defaultResourceAssets = AssetDatabase.LoadAllAssetsAtPath("Library/unity default resources");
            var defaultResource = defaultResourceAssets.First(x => x.name == filename.Split('/')[1]);
            if (defaultResource != null)
            {
                assetMap[$"{filename}:{assetType}"] = filename;
                return true;
            }
        }

        if (extension == ".mat" && resourceMap.ContainsKey($"Material {filename}") && resourceMap[$"Material {filename}"] == "Create New") return true;
        if (extension == ".shader" && resourceMap.ContainsKey($"Shader {filename}") && resourceMap[$"Shader {filename}"] == "Create New") return true;

        if (path != null)
        {
            if (Path.GetFileNameWithoutExtension($"Assets/Resources/{path}") == filename && File.Exists($"Assets/Resources/{path}{extension}"))
            {
                //Debug.Log($"Found asset {filename} by direct reference {path}.");
                assetMap[$"{filename}:{assetType}"] = $"Assets/Resources/{path}{extension}";
                return true;
            }
            else if (assetType == "MonoBehaviour_2018_3" && Path.GetFileNameWithoutExtension($"Assets/Resources/{path}") == filename && File.Exists($"Assets/Resources/{path}.asset"))
            {
                //Debug.Log($"Found asset {filename} by direct reference {path}.");
                assetMap[$"{filename}:{assetType}"] = $"Assets/Resources/{path}.asset";
                return true;
            }
            else
            {
                //Debug.LogWarning($"Could not find asset {filename} with direct reference {path}{extension}.");
                return false;
            }
        }

        foreach (string file in Directory.EnumerateFiles("Assets/Resources", extension != null ? $"*{extension}" : "*.*", SearchOption.AllDirectories))
        {
            if (Path.GetFileNameWithoutExtension(file) == filename)
            {
                assetMap[$"{filename}:{assetType}"] = file;
                return true;
            }
        }
        // fallback: search for asset by name in default assets
        var allExtraAssets = AssetDatabase.LoadAllAssetsAtPath("Library/unity default resources");
        if (allExtraAssets.Any(x => x.name == filename))
        {
            var asset = allExtraAssets.First(x => x.name == filename);
            //Debug.Log($"Asset path for default asset: Library/unity default resources/{filename}");
            if (extension == null) extension = ".asset";
            assetMap[$"{filename}:{assetType}"] = $"{filename}{extension}";
            return true;
        }
        return false;
    }

    private void RecursiveCheckAssets(SerializedPrefabAsset current)
    {
        foreach (var dep in current.materialDeps)
        {
            var shader = Shader.Find(dep.shader.shaderName);
            var materialExists = FindAssetByFilename(dep.material.materialName, "Material", extension: ".mat");

            if (shader != null)
            {
                //Debug.Log($"Asset reference to shader {dep.shader.shaderName} on {current.assetName} exists.");
                assetMap[$"{dep.shader.shaderName}:Shader"] = shader.ToString();
            }

            if (materialExists)
            {
                //Debug.Log($"Found existing material {dep.material.materialName} for asset {current.assetName}.");
                //if (shader == null) //Debug.Log($"Material {current.assetName} exists, but required shader is missing.");
            }

            // check shader props
            if (shader != null)
            {
                foreach (var property in dep.shader.shaderProperties)
                {
                    if (shader.FindPropertyIndex(property.Key) == -1) dependencyText.Add($"Shader for atlas {current.assetName} exists, but required shader property {property.Key} is missing.");
                }
            }

            // map missing as NEW
            if (!materialExists)
            {
                resourceMap[$"Material {dep.material.materialName}"] = "Create New";
                materialDeps[$"Material {dep.material.materialName}"] = dep;
            }
            else
            {
                if (assetMap.ContainsKey($"{dep.material.materialName}:Material"))
                {
                    resourceMap[$"Material {dep.material.materialName}"] = assetMap[$"{dep.material.materialName}:Material"];
                }
                else if (resourceMap.ContainsKey($"Material {dep.material.materialName}"))
                {
                    //Debug.Log($"Material {dep.material.materialName} was already assigned to resource map.");
                }
                else
                {
                    throw new Exception($"Material {dep.material.materialName} reported to exist, but not found in resource or asset map.");
                }
            }

            if (shader == null)
            {
                resourceMap[$"Shader {dep.shader.shaderName}"] = "Create New";
                materialDeps[$"Shader {dep.shader.shaderName}"] = dep;
            }
            else
            {
                if (assetMap.ContainsKey($"{dep.shader.shaderName}:Shader"))
                {
                    resourceMap[$"Shader {dep.shader.shaderName}"] = assetMap[$"{dep.shader.shaderName}:Shader"];
                }
                else if (resourceMap.ContainsKey($"Shader {dep.shader.shaderName}"))
                {
                    //Debug.Log($"Shader {dep.shader.shaderName} was already assigned to resource map.");
                }
                else
                {
                    throw new Exception($"Shader {dep.shader.shaderName} reported to exist, but not found in resource or asset map.");
                }
            }

            foreach (var materialProperty in dep.material.materialOverrides)
            {
                if (materialProperty.Value.StartsWith("texture("))
                {
                    var texturePath = materialProperty.Value[8..].Split(',')[0];
                    if (string.IsNullOrEmpty(texturePath)) continue;
                    if (texturePath == "unity default resources/white")
                    {
                        resourceMap[$"Texture {texturePath}"] = "unity default resources/white";
                        assetMap[$"{texturePath}:Texture"] = "unity default resources/white";
                    }
                    else if (!FindAssetByFilename(texturePath, "Texture", extension: ".png"))
                    {
                        dependencyText.Add($"Texture {texturePath} for material {dep.material.materialName} does not exist.");
                    }
                    else
                    {
                        resourceMap[$"Texture {texturePath}"] = assetMap[$"{texturePath}:Texture"];
                    }
                }
            }
        }

        foreach (var component in current.components)
        {
            foreach (var property in component.propertyReprs)
            {
                if (property.Value.StartsWith("asset("))
                {
                    var propertyValues = property.Value[6..^1].Split(',');
                    if (propertyValues[0] != "invalid" && !FindAssetByFilename(propertyValues[0], propertyValues[2].Trim(), path: propertyValues[1].Trim(), extension: propertyValues.Length > 2 ? $".{propertyValues[3].Trim()}" : null))
                    {
                        if (propertyValues[2].Trim() == "Mesh_2018_3" && component.propertyReprs.ContainsKey("m_RenderMode") && component.propertyReprs["m_RenderMode"] == "int(0)")
                        {
                            continue;
                        }
                        else
                        {
                            dependencyText.Add($"Asset reference to {property.Value} was unresolved for object with name {current.assetName}.");
                        }
                    }
                    //else
                        //Debug.Log($"Asset reference to {propertyValues[0]} on {current.assetName} exists.");
                }
            }
        }

        foreach (var child in current.children)
        {
            RecursiveCheckAssets(child);
        }
    }

    private List<TypeInfo> SearchAssembliesForType(string className)
    {
        if (_typeDictionary == null)
        {
            _typeDictionary = new();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.DefinedTypes)
                {
                    var typeName = type.FullName.Split('.')[^1];
                    _typeDictionary.TryAdd(typeName, new());
                    _typeDictionary[typeName].Add(type);
                }
            }
        }

        return _typeDictionary.ContainsKey(className) ? _typeDictionary[className] : new();
    }

    private void RecursiveCheckScripts(SerializedPrefabAsset current)
    {
        foreach (var component in current.components)
        {
            // the UnityEngine.xyz check here is super fragile. the exporter in AssetRipper may eventually need to export namespaces alongside classnames, if possible.
            var maybeTypes = SearchAssembliesForType(component.className);
            if (maybeTypes.Count == 0)
                dependencyText.Add($"Script reference to {component.className} was unresolved for object with name {current.assetName}.");
            else if (maybeTypes.Count == 1)
                typeMap[component.className] = maybeTypes[0];
            else
            {
                foreach(var type in maybeTypes)
                {
                    if (typeof(Component).IsAssignableFrom(type.AsType()))
                    {
                        typeMap[component.className] = type;
                        break;
                    }
                }
            }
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
        public bool enabled;
        public Dictionary<string, string> propertyReprs;
    }

    [Serializable]
    public class SerializedMaterialDependency
    {
        public SerializedMaterial material;
        public SerializedShader shader;
    }

    [Serializable]
    public class SerializedPrefabAsset
    {
        public string assetName;
        public string collection;
        public string pathId;
        public bool enabled;
        public int layer;
        public string tag;
        public bool? wasAutoImported;

        // child GameObjects attached to this asset
        public List<SerializedPrefabAsset> children;
        // components attached to this asset
        public List<SerializedPrefabComponent> components;
        public List<SerializedMaterialDependency> materialDeps;
    }

    private static string ShaderTemplate = @"
Shader ""{0}""
{{
    Properties
    {{
{1}
    }}
    SubShader
    {{
        Pass
        {{
            CGPROGRAM

            #pragma vertex vert 
            #pragma fragment frag

            float4 vert(float4 vertexPos : POSITION) : SV_POSITION 
            {{
                return UnityObjectToClipPos(vertexPos);
            }}

            float4 frag(void) : COLOR
            {{
                return float4(1.0, 0.0, 0.0, 1.0); 
            }}

            ENDCG
        }}
    }}
}}
    ";
}