using Newtonsoft.Json;
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static ImportDePrefab;

public class ScriptableObjectImporter
{
    [MenuItem("CSDP/Objects/SkillAttackEffectScriptableObjectData")]

    public static void Create_SkillAttackEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets/ExportedPrefab", "json");

        var targetFile = inputFile.Split("ExportedPrefab/")[1].Replace(".json", "");
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));

        var obj = Resources.Load<SkillAttackEffectScriptableObjectData>(targetFile);
        if (obj == null)
        {
            obj = ScriptableObject.CreateInstance<SkillAttackEffectScriptableObjectData>();
            obj.mAttackEffectDataList = new();
            AssetDatabase.CreateAsset(obj, $"Assets/Resources/{targetFile}.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            obj = Resources.Load<SkillAttackEffectScriptableObjectData>(targetFile);
        }
        foreach(var (key, value) in inputAsset.propertyReprs)
        {
            if (!key.StartsWith("mAttackEffectDataList["))
            {
                Debug.LogWarning($"Unrecognized data key {key}");
                continue;
            }

            var index = int.Parse(key.Split('[')[1].Split(']')[0]);
            while (obj.mAttackEffectDataList.Count <= index)
            {
                obj.mAttackEffectDataList.Add(new());
            }

            switch (key.Split('.')[1])
            {
                case "mEventName":
                    obj.mAttackEffectDataList[index].mEventName = GetString(value);
                    break;
                case "mPrefabObject":
                    obj.mAttackEffectDataList[index].mPrefabObject = GetAsset(value);
                    break;
                case "mBaseTransformPath":
                    obj.mAttackEffectDataList[index].mBaseTransformPath = GetString(value);
                    break;
                case "mOffsetPosition":
                    obj.mAttackEffectDataList[index].mOffsetPosition = GetVector(value);
                    break;
                case "mBasePositionTypeEnum":
                    obj.mAttackEffectDataList[index].mBasePositionTypeEnum = GetEnum<GameDefine.ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE>(value);
                    break;
            }
        }
    }

    [MenuItem("CSDP/Objects/AnimationEffectScriptableObjectData")]

    public static void Create_AnimationEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets", "json");
        var selection = Selection.activeObject;
        if (selection is AnimationEffectScriptableObjectData obj)
        {
            var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));
        }
        else
        {
            Debug.LogWarning($"Can only apply settings if selected object is an AnimationEffectScriptableObjectData.");
        }
    }

    [MenuItem("CSDP/Objects/ScreenFlashEffectScriptableObjectData")]

    public static void Create_ScreenFlashEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets", "json");
        var selection = Selection.activeObject;
        if (selection is ScreenFlashEffectScriptableObjectData obj)
        {
            var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));
        }
        else
        {
            Debug.LogWarning($"Can only apply settings if selected object is a ScreenFlashEffectScriptableObjectData.");
        }
    }

    [MenuItem("CSDP/Objects/SkillDamageEffectScriptableObjectData")]

    public static void Create_SkillDamageEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets", "json");
        var selection = Selection.activeObject;
        if (selection is SkillDamageEffectScriptableObjectData obj)
        {
            var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));
        }
        else
        {
            Debug.LogWarning($"Can only apply settings if selected object is a SkillDamageEffectScriptableObjectData.");
        }
    }

    private static string GetString(string value)
    {
        if (!value.StartsWith("string("))
            return string.Empty;

        return value[7..^1];
    }

    private static GameObject GetAsset(string value)
    {
        if (!value.StartsWith("asset("))
            return null;

        var comp = value[6..^1].Split(',');
        var rsc = Resources.Load<GameObject>(comp[1].Trim());
        if (rsc == null)
        {
            EditorUtility.DisplayDialog("Missing Asset", $"Prefab asset with path {comp[1]} was missing.", "OK");
        }
        return rsc;
    }

    private static Vector3 GetVector(string value)
    {
        if (!value.StartsWith("vec3("))
            return Vector3.zero;

        var comp = value[5..^1].Split(',');
        return new(float.Parse(comp[0]), float.Parse(comp[1]), float.Parse(comp[2]));
    }

    private static T GetEnum<T>(string value)
        where T : Enum
    {
        if (!value.StartsWith("int("))
            return (T)Enum.ToObject(typeof(T), 0);

        return (T)Enum.ToObject(typeof(T), int.Parse(value[4..^1]));
    }
}