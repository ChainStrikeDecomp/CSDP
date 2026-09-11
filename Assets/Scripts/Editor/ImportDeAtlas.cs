using System.Collections.Generic;
using System;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;
using System.IO;
using MiniJSON;

public class ImportDeAtlas : EditorWindow
{
    string inputFile = "Select a file...";
    bool disableImportButton = true;
    List<string> dependencyText = new() { "Select input script." };
    Dictionary<string, string> assetMap = new();
    Dictionary<string, string> resourceMap = new();

    [MenuItem("Assets / DePrefab / Import Atlas")]
    public static void ShowImportWindow()
    {
        GetWindow(typeof(ImportDeAtlas));
    }

    private void OnGUI()
    {
        GUILayout.Label("Import DeAtlas Script", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Select DeAtlas Script", GUILayout.ExpandWidth(false), GUILayout.Width(100));

        EditorGUI.BeginDisabledGroup(true);
        inputFile = EditorGUILayout.TextField(inputFile, GUILayout.ExpandWidth(true), GUILayout.Width(12 * inputFile.Length));
        EditorGUI.EndDisabledGroup();

        if (GUILayout.Button("Select"))
        {
            inputFile = EditorUtility.OpenFilePanel("Select DeAtlas Script", "Assets", "json");
            // 2 things: check if shader exists, if not, mark for creation; check if material exists, if not, mark for creation
            // if material exists but shader does not, show a dependency error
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
        foreach (var asset in resourceMap)
        {
            assetsMapped.Add($"{asset.Key} = {asset.Value.Replace("\\", "/")}");
        }
        EditorGUILayout.TextArea(string.Join('\n', assetsMapped));
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(disableImportButton);
        if (GUILayout.Button("Rebuild") && !disableImportButton)
        {
            disableImportButton = true;
            DoAtlasRebuild();
        }
        EditorGUI.EndDisabledGroup();
    }

    private void DoAtlasRebuild(bool skipConfirm = false, string targetPath = "")
    {
        var inputAsset = JsonConvert.DeserializeObject<SerializedAtlasAsset>(File.ReadAllText(inputFile));

        if (resourceMap[$"Shader {inputAsset.shader.shaderName}"] == "Create New")
        {
            // create shader
            string shaderPath = $"Assets/Resources/{inputAsset.shader.shaderPath}/{inputAsset.shader.shaderFileName}.shader";
            if (!skipConfirm)
                shaderPath = EditorUtility.SaveFilePanel("Select Shader Output", $"Assets/Resources/{inputAsset.shader.shaderPath}", $"{inputAsset.shader.shaderFileName}.shader", "shader");

            if (shaderPath == "")
            {
                Debug.LogWarning("You must provide a path for the shader output.");
                return;
            }

            var propertyLines = new List<string>();
            foreach(var property in inputAsset.shader.shaderProperties)
            {
                var propertyText = $"\t\t{property.Key}(\"{property.Key}\", {property.Value}) = ";

                switch(property.Value)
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
                    default:
                        Debug.LogWarning($"Did not recognize shader property type {property.Value}.");
                        break;
                }

                propertyLines.Add(propertyText);
            }

            var shaderText = string.Format(ShaderTemplate, inputAsset.shader.shaderName, string.Join('\n', propertyLines)).Replace("\r\n", "\n");
            File.WriteAllText(shaderPath, shaderText);
        }

        // reload
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        var shader = Shader.Find(inputAsset.shader.shaderName);

        if (resourceMap[$"Material {inputAsset.material.materialName}"] == "Create New")
        {
            // create material
            string materialPath = $"Assets/Resources/{inputAsset.material.materialPath}/{inputAsset.material.materialName}.mat";
            if (!skipConfirm)
                materialPath = EditorUtility.SaveFilePanel("Select Material Output", $"Assets/Resources/{inputAsset.material.materialPath}", $"{inputAsset.material.materialName}.mat", "mat");
            if (materialPath == "")
            {
                Debug.LogWarning("You must provide a path for the material output.");
                return;
            }

            Material newMaterial = new(shader);
            foreach (var property in inputAsset.material.materialOverrides)
            {
                if (property.Value.StartsWith("texture("))
                {
                    string[] textureValues = property.Value[8..^1].Split(',');
                    string texturePath = assetMap[textureValues[0]].Substring(0, assetMap[textureValues[0]].LastIndexOf('.')).Replace('\\', '/').Replace("Assets/Resources/", "");
                    var textureAsset = Resources.Load<Texture>(texturePath);

                    newMaterial.SetTexture(property.Key, textureAsset);
                    newMaterial.SetTextureScale(property.Key, new Vector2(float.Parse(textureValues[1].Trim()), float.Parse(textureValues[2].Trim())));
                    newMaterial.SetTextureOffset(property.Key, new Vector2(float.Parse(textureValues[3].Trim()), float.Parse(textureValues[4].Trim())));
                }
                else if (property.Value.StartsWith("color("))
                {
                    string[] colorValues = property.Value[6..^1].Split(',');
                    newMaterial.SetColor(property.Key, new Color(float.Parse(colorValues[0].Trim()), float.Parse(colorValues[1].Trim()), float.Parse(colorValues[2].Trim()), float.Parse(colorValues[3].Trim())));
                }
                else
                {
                    Debug.LogWarning($"Could not determine how to assign value of {property.Value} to material override {property.Key}.");
                }
            }

            AssetDatabase.CreateAsset(newMaterial, materialPath.Substring(materialPath.IndexOf("Assets/")));
            AssetDatabase.SaveAssets();
            resourceMap[$"Material {inputAsset.material.materialName}"] = materialPath;
        }

        // reload
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        // load material
        var astMaterialPath = "";
        if (assetMap.ContainsKey(inputAsset.material.materialName))
            astMaterialPath = assetMap[inputAsset.material.materialName].Substring(0, assetMap[inputAsset.material.materialName].LastIndexOf('.')).Replace('\\', '/').Replace("Assets/Resources/", "");
        else if (assetMap.ContainsKey($"{inputAsset.material.materialPath}/{inputAsset.material.materialName}"))
            astMaterialPath = assetMap[$"{inputAsset.material.materialPath}/{inputAsset.material.materialName}"].Substring(0, assetMap[$"{inputAsset.material.materialPath}/{inputAsset.material.materialName}"].LastIndexOf('.')).Replace('\\', '/').Replace("Assets/Resources/", "");
        var materialResource = Resources.Load<Material>(astMaterialPath);

        // create atlas
        string atlasPath = $"Assets/Resources/{inputAsset.material.materialPath}/{inputAsset.assetName}.prefab";
        if (!string.IsNullOrEmpty(targetPath))
            atlasPath = $"Assets/Resources/{targetPath}/{inputAsset.assetName}.prefab";
        if (!skipConfirm)
            atlasPath = EditorUtility.SaveFilePanel("Select Atlas Output", $"Assets/Resources/{inputAsset.material.materialPath}", $"{inputAsset.assetName}.prefab", "prefab");
        if (atlasPath == "")
        {
            Debug.LogWarning("You must provide a path for the atlas output.");
            return;
        }

        var tempObject = new GameObject() { name = inputAsset.assetName };
        var atlasResource = tempObject.AddComponent<UIAtlas>();
        atlasResource.name = inputAsset.assetName;
        atlasResource.pixelSize = inputAsset.pixelSize;
        // unsupported: atlasResource.mCoordinates = inputAsset.coordinates;
        atlasResource.spriteMaterial = materialResource;

        var spriteList = new List<UISpriteData>();
        foreach(var sprite in inputAsset.sprites)
        {
            spriteList.Add(new()
            {
                name = sprite.name,
                x = sprite.x,
                y = sprite.y,
                width = sprite.width,
                height = sprite.height,
                borderBottom = sprite.borderBottom,
                borderLeft = sprite.borderLeft,
                borderRight = sprite.borderRight,
                borderTop = sprite.borderTop,
                paddingBottom = sprite.paddingBottom,
                paddingLeft = sprite.paddingLeft,
                paddingRight = sprite.paddingRight,
                paddingTop = sprite.paddingTop
            });
        }
        atlasResource.spriteList = spriteList;
        atlasResource.MarkSpriteListAsChanged();

        PrefabUtility.SaveAsPrefabAsset(tempObject, atlasPath);
        DestroyImmediate(tempObject);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    private void CheckDependencies()
    {
        // search for material first
        disableImportButton = true;
        dependencyText = new();

        try
        {
            var inputAsset = JsonConvert.DeserializeObject<SerializedAtlasAsset>(File.ReadAllText(inputFile));

            // 1. search for shader
            // 2. search for material
            // 3. if material exists but not shader, error
            // 4. check material override textures

            Debug.Log("checking references");

            var shader = Shader.Find(inputAsset.shader.shaderName);
            var materialExists = FindAssetByFilename($"{inputAsset.material.materialPath}/{inputAsset.material.materialName}", ".mat");

            if (shader != null)
            {
                assetMap[inputAsset.shader.shaderName] = shader.ToString();
                Debug.Log($"Found existing shader {assetMap[inputAsset.shader.shaderName]} for asset {inputAsset.assetName}.");
            }

            if (materialExists)
            {
                Debug.Log($"Found existing material {assetMap[inputAsset.material.materialName]} for asset {inputAsset.assetName}.");

                if (shader == null) dependencyText.Add($"Material for atlas {inputAsset.assetName} exists, but required shader is missing.");
            }

            // check shader props
            if (shader != null)
            {
                foreach (var property in inputAsset.shader.shaderProperties)
                {
                    if (shader.FindPropertyIndex(property.Key) == -1) dependencyText.Add($"Shader for atlas {inputAsset.assetName} exists, but required shader property {property.Key} is missing.");
                }
            }

            // map missing as NEW
            if (!materialExists) 
                resourceMap[$"Material {inputAsset.material.materialName}"] = "Create New";
            else
                resourceMap[$"Material {inputAsset.material.materialName}"] = assetMap[inputAsset.material.materialName];

            if (shader == null) 
                resourceMap[$"Shader {inputAsset.shader.shaderName}"] = "Create New";
            else
                resourceMap[$"Shader {inputAsset.shader.shaderName}"] = assetMap[inputAsset.shader.shaderName];

            foreach (var materialProperty in inputAsset.material.materialOverrides)
            {
                if (materialProperty.Value.StartsWith("texture("))
                {
                    var texturePath = materialProperty.Value[8..].Split(',')[0];
                    if (!FindAssetByFilename(texturePath, ".png"))
                    {
                        dependencyText.Add($"Texture {texturePath} for material {inputAsset.material.materialName} does not exist.");
                    }
                    else
                    {
                        resourceMap[$"Texture {texturePath}"] = assetMap[texturePath];
                    }
                }
            }
        }
        catch (Exception e)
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

    private bool FindAssetByFilename(string filename, string extension = null)
    {
        if (assetMap.ContainsKey(filename)) return true;

        foreach (string file in Directory.EnumerateFiles("Assets/Resources", extension != null ? $"*{extension}" : "*.*", SearchOption.AllDirectories))
        {
            if (Path.GetFileNameWithoutExtension(file) == filename)
            {
                assetMap[filename] = file;
                return true;
            }
            if (file.Replace("\\", "/").Replace("Assets/Resources/", "").Split(".")[0] == filename)
            {
                assetMap[filename] = file;
                return true;
            }
        }
        return false;
    }

    public void StartUnguided(string input, string options = "{}")
    {
        inputFile = Path.GetFullPath(input);
        var opts = Json.Deserialize(options) as Dictionary<string, object>;
        var targetPath = "";
        if (opts.ContainsKey("path"))
        {
            targetPath = opts["path"] as string;
        }
        Debug.Log($"Start unguided deatlas with input path {inputFile} and target path {targetPath}.");

        if (!File.Exists(inputFile))
            throw new Exception("Input file for deatlas does not exist.");

        CheckDependencies();

        if (dependencyText.Count != 1 || dependencyText[0] != "No import errors!")
        {
            foreach (var line in dependencyText)
            {
                Debug.LogWarning(line);
            }
            throw new Exception("Atlas has unmet dependencies, unguided deatlas cannot proceed.");
        }

        DoAtlasRebuild(true, targetPath);
    }

    [Serializable]
    public class SerializedAtlasSprite
    {
        public string name;
        public int x;
        public int y;
        public int width;
        public int height;
        public int borderLeft;
        public int borderRight;
        public int borderTop;
        public int borderBottom;
        public int paddingLeft;
        public int paddingRight;
        public int paddingTop;
        public int paddingBottom;
    }

    [Serializable]
    public class SerializedShader
    {
        public string shaderName;
        public string shaderFileName;
        public string shaderPath;
        public Dictionary<string, string> shaderProperties;
    }

    [Serializable]
    public class SerializedMaterial
    {
        public string materialName;
        public string materialPath;
        public Dictionary<string, string> materialOverrides;
    }

    [Serializable]
    public class SerializedAtlasAsset
    {
        public string assetName;
        public float pixelSize;
        public int coordinates;

        public SerializedMaterial material;
        public SerializedShader shader;

        public List<SerializedAtlasSprite> sprites;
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