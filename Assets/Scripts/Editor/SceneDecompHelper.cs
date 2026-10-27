using MiniJSON;
using Patch;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDecompHelper
{
    public static void LoadLightmaps(string lightmapPath, string body)
    {
        var content = Json.Deserialize(body) as Dictionary<string, object>;

        Debug.Log($"Writing lightmap data to path {lightmapPath}.");

        var sceneName = content["scene"] as string;
        EditorSceneManager.OpenScene($"Assets/Scenes/{sceneName}.unity");
        var scene = SceneManager.GetActiveScene();

        /*
        if (File.Exists($"{Application.dataPath}/Resources/scenes/battle/{sceneName}/Lightmap-0_comp_light.texture2d"))
        {
            AssetDatabase.DeleteAsset($"Assets/Resources/scenes/battle/{sceneName}/Lightmap-0_comp_light.texture2d");
        }
        */

        AssetDatabase.Refresh();

        if (!AssetDatabase.CopyAsset("Assets/Resources/scenes/LightingData.asset", $"Assets/Resources/{lightmapPath}"))
        {
            Debug.LogError("Failed to copy template light data asset.");
            return;
        }
        AssetDatabase.ImportAsset($"Assets/Resources/{lightmapPath}");

        LightingDataAsset clonedAsset = AssetDatabase.LoadAssetAtPath<LightingDataAsset>($"Assets/Resources/{lightmapPath}");
        if (clonedAsset == null)
        {
            throw new Exception($"Failed to clone lighting data asset to {lightmapPath}");
        }

        SerializedObject serializedAsset = new SerializedObject(clonedAsset);
        typeof(SerializedObject)
            .GetProperty("inspectorMode", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(serializedAsset, InspectorMode.DebugInternal);
        serializedAsset.Update();

        SerializedProperty lightmapsProp = serializedAsset.FindProperty("m_Lightmaps");
        if (lightmapsProp != null && lightmapsProp.isArray)
        {
            lightmapsProp.ClearArray();

            var index = 0;
            var lightmaps = content["lightmaps"] as List<object>;
            foreach (var map_ in lightmaps)
            {
                var map = map_ as Dictionary<string, object>;
                lightmapsProp.InsertArrayElementAtIndex(index);

                SerializedProperty element = lightmapsProp.GetArrayElementAtIndex(index++);

                SerializedProperty lightmapTex = element.FindPropertyRelative("m_Lightmap");
                Texture2D bakedTex = Resources.Load<Texture2D>(map["m_Lightmap"] as string);
                if (bakedTex == null)
                {
                    Debug.LogError($"Missing texture for lightmap path {map["m_Lightmap"]}");
                }
                else
                {
                    lightmapTex.objectReferenceValue = bakedTex;
                }

                if (map["m_DirLightmap"] != null)
                {
                    SerializedProperty lightmapDir = element.FindPropertyRelative("m_DirLightmap");
                    Texture2D dirTex = Resources.Load<Texture2D>(map["m_DirLightmap"] as string);
                    if (dirTex == null)
                    {
                        Debug.LogError($"Missing texture for lightmap path {map["m_DirLightmap"]}");
                    }
                    else
                    {
                        lightmapDir.objectReferenceValue = dirTex;
                    }
                }

                if (map["m_ShadowMask"] != null)
                {
                    SerializedProperty lightmapShadow = element.FindPropertyRelative("m_ShadowMask");
                    Texture2D shadowTex = Resources.Load<Texture2D>(map["m_ShadowMask"] as string);
                    if (shadowTex == null)
                    {
                        Debug.LogError($"Missing texture for lightmap path {map["m_ShadowMask"]}");
                    }
                    else
                    {
                        lightmapShadow.objectReferenceValue = shadowTex;
                    }
                }
            }
        }

        SerializedProperty probesProp = serializedAsset.FindProperty("m_LightProbes");
        if (probesProp != null && content["probes"] != null)
        {
            LightProbes probes = Resources.Load<LightProbes>(content["probes"] as string);
            probesProp.objectReferenceValue = probes;
        }

        SerializedProperty sceneProp = serializedAsset.FindProperty("m_Scene");
        if (sceneProp != null)
        {
            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);
            sceneProp.objectReferenceValue = sceneAsset;
        }

        serializedAsset.ApplyModifiedProperties();

        EditorUtility.SetDirty(clonedAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        SceneManager.SetActiveScene(scene);
        Lightmapping.lightingDataAsset = clonedAsset;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity");
    }
}