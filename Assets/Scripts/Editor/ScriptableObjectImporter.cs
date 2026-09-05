using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static ImportDePrefab;

public class ScriptableObjectImporter
{
    public static void Create_AnimationEffectScriptableObjectData_Internal(string inputFile)
    {
        var targetFile = inputFile.Split("ExportedPrefab/")[1].Replace(".json", "");
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));

        var obj = Resources.Load<AnimationEffectScriptableObjectData>(targetFile);
        if (obj == null)
        {
            obj = ScriptableObject.CreateInstance<AnimationEffectScriptableObjectData>();
            obj.mAnimationEffectDataList = new();
            AssetDatabase.CreateAsset(obj, $"Assets/Resources/{targetFile}.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            obj = Resources.Load<AnimationEffectScriptableObjectData>(targetFile);
        }
        foreach (var (key, value) in inputAsset.propertyReprs)
        {
            if (!key.StartsWith("mAnimationEffectDataList["))
            {
                Debug.LogWarning($"Unrecognized data key {key}");
                continue;
            }

            var index = int.Parse(key.Split('[')[1].Split(']')[0]);
            while (obj.mAnimationEffectDataList.Count <= index)
            {
                obj.mAnimationEffectDataList.Add(new());
            }

            switch (key.Split('.')[1])
            {
                case "mEventName":
                    obj.mAnimationEffectDataList[index].mEventName = GetString(value);
                    break;
                case "mPrefabObject":
                    obj.mAnimationEffectDataList[index].mPrefabObject = GetAsset(value);
                    break;
                case "mIsFollowOffsetByRotation":
                    obj.mAnimationEffectDataList[index].mIsFollowOffsetByRotation = GetBool(value);
                    break;
                case "mOffsetPosition":
                    obj.mAnimationEffectDataList[index].mOffsetPosition = GetVector(value);
                    break;
            }
        }

        EditorUtility.SetDirty(obj);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    public static void Create_SkillAttackEffectScriptableObjectData_Internal(string inputFile)
    {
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
        foreach (var (key, value) in inputAsset.propertyReprs)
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

        EditorUtility.SetDirty(obj);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    public static void Create_SkillDamageEffectScriptableObjectData_Internal(string inputFile)
    {
        var targetFile = inputFile.Split("ExportedPrefab/")[1].Replace(".json", "");
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));

        var obj = Resources.Load<SkillDamageEffectScriptableObjectData>(targetFile);
        if (obj == null)
        {
            obj = ScriptableObject.CreateInstance<SkillDamageEffectScriptableObjectData>();
            obj.mDamageEffectData = new();
            obj.mDamageDirectionData = new();
            obj.mDamageDirectionData.mMoveCurve = new();
            obj.mSkillDamageScreenFlash = new();
            AssetDatabase.CreateAsset(obj, $"Assets/Resources/{targetFile}.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            obj = Resources.Load<SkillDamageEffectScriptableObjectData>(targetFile);
        }
        foreach (var (key, value) in inputAsset.propertyReprs)
        {
            switch (key.Split('.')[0])
            {
                case "mDamageEffectData":
                    SetSDEEffectData(key.Split('.')[1], value, obj);
                    break;
                case "mDamageDirectionData":
                    SetSDEDirectionData(string.Join('.', key.Split('.')[1..]), value, obj);
                    break;
                case "mSkillDamageScreenFlash":
                    SetSDEFlashData(key.Split('.')[1], value, obj);
                    break;
                case "mHitCameraAnimEventName":
                    obj.mHitCameraAnimEventName = GetString(value);
                    break;
            }
        }

        EditorUtility.SetDirty(obj);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    public static void Create_ScreenFlashEffectScriptableObjectData_Internal(string inputFile)
    {
        var targetFile = inputFile.Split("ExportedPrefab/")[1].Replace(".json", "");
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));

        var obj = Resources.Load<ScreenFlashEffectScriptableObjectData>(targetFile);
        if (obj == null)
        {
            obj = ScriptableObject.CreateInstance<ScreenFlashEffectScriptableObjectData>();
            obj.mSkillDamageScreenFlash = new();
            AssetDatabase.CreateAsset(obj, $"Assets/Resources/{targetFile}.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            obj = Resources.Load<ScreenFlashEffectScriptableObjectData>(targetFile);
        }
        foreach (var (key, value) in inputAsset.propertyReprs)
        {
            switch (key.Split('.')[0])
            {
                case "mSkillDamageScreenFlash":
                    SetSFEFlashData(key.Split('.')[1], value, obj);
                    break;
            }
        }

        EditorUtility.SetDirty(obj);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    [MenuItem("CSDP/Objects/SkillAttackEffectScriptableObjectData")]

    public static void Create_SkillAttackEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets/ExportedPrefab", "json");
        Create_SkillAttackEffectScriptableObjectData_Internal(inputFile);
    }

    [MenuItem("CSDP/Objects/AnimationEffectScriptableObjectData")]

    public static void Create_AnimationEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets/ExportedPrefab", "json");
        Create_AnimationEffectScriptableObjectData_Internal(inputFile);
    }

    [MenuItem("CSDP/Objects/ScreenFlashEffectScriptableObjectData")]

    public static void Create_ScreenFlashEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets/ExportedPrefab", "json");
        Create_ScreenFlashEffectScriptableObjectData_Internal(inputFile);
    }

    [MenuItem("CSDP/Objects/SkillDamageEffectScriptableObjectData")]

    public static void Create_SkillDamageEffectScriptableObjectData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets/ExportedPrefab", "json");
        Create_SkillDamageEffectScriptableObjectData_Internal(inputFile); 

    }

    [MenuItem("CSDP/Objects/CameraShakeAssetSettingData")]

    public static void Create_CameraShakeAssetSettingData()
    {
        var inputFile = EditorUtility.OpenFilePanel("Select Object Script", "Assets/ExportedPrefab", "json");

        var targetFile = inputFile.Split("ExportedPrefab/")[1].Replace(".json", "");
        var inputAsset = JsonConvert.DeserializeObject<SerializedPrefabComponent>(File.ReadAllText(inputFile));

        var obj = Resources.Load<CameraShakeAssetSettingData>(targetFile);
        if (obj == null)
        {
            obj = ScriptableObject.CreateInstance<CameraShakeAssetSettingData>();
            obj.mCameraShakeAssetData = new();
            AssetDatabase.CreateAsset(obj, $"Assets/Resources/{targetFile}.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            obj = Resources.Load<CameraShakeAssetSettingData>(targetFile);
        }
        foreach (var (key, value) in inputAsset.propertyReprs)
        {
            switch (key.Split('.')[^1])
            {
                case "shakeType":
                    obj.mCameraShakeAssetData.shakeType = GetEnum<CameraShake.ShakeType>(value);
                    break;
                case "numberOfShakes":
                    obj.mCameraShakeAssetData.numberOfShakes = GetInt(value);
                    break;
                case "shakeAmount":
                    obj.mCameraShakeAssetData.shakeAmount = GetVector(value);
                    break;
                case "rotationAmount":
                    obj.mCameraShakeAssetData.rotationAmount = GetVector(value);
                    break;
                case "distance":
                    obj.mCameraShakeAssetData.distance = GetFloat(value);
                    break;
                case "speed":
                    obj.mCameraShakeAssetData.speed = GetFloat(value);
                    break;
                case "decay":
                    obj.mCameraShakeAssetData.decay = GetFloat(value);
                    break;
                case "uiShakeModifier":
                    obj.mCameraShakeAssetData.uiShakeModifier = GetFloat(value);
                    break;
                case "multiplyByTimeScale":
                    obj.mCameraShakeAssetData.multiplyByTimeScale = GetBool(value);
                    break;
            }
        }

        EditorUtility.SetDirty(obj);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    private static void SetSDEEffectData(string key, string value, SkillDamageEffectScriptableObjectData obj)
    {
        switch (key)
        {
            case "mPrefabObject":
                obj.mDamageEffectData.mPrefabObject = GetAsset(value);
                break;
            case "mOffsetPosition":
                obj.mDamageEffectData.mOffsetPosition = GetVector(value);
                break;
        }
    }

    private static void SetSDEDirectionData(string key, string value, SkillDamageEffectScriptableObjectData obj)
    {
        switch (key.Split('.')[0])
        {
            case "mVelocity_Up":
                obj.mDamageDirectionData.mVelocity_Up = GetFloat(value);
                break;
            case "mMaxHeight":
                obj.mDamageDirectionData.mMaxHeight = GetFloat(value);
                break;
            case "mDurationOfFlight":
                obj.mDamageDirectionData.mDurationOfFlight = GetFloat(value);
                break;
            case "mVelocity_Down":
                obj.mDamageDirectionData.mVelocity_Down = GetFloat(value);
                break;
            case "mIsActive":
                obj.mDamageDirectionData.mIsActive = GetBool(value);
                break;
            case "mIsApplyMe":
                obj.mDamageDirectionData.mIsApplyMe = GetBool(value);
                break;
            case "mLandingEffectPrefab":
                obj.mDamageDirectionData.mLandingEffectPrefab = GetAsset(value);
                break;
            case "mLandingEffectOffset":
                obj.mDamageDirectionData.mLandingEffectOffset = GetVector(value);
                break;
            case "mLandingCameraAnimEventName":
                obj.mDamageDirectionData.mLandingCameraAnimEventName = GetString(value);
                break;
            case "mMoveCurve":
                SetCurveProperty(obj.mDamageDirectionData.mMoveCurve, key.Replace("mMoveCurve.", ""), value);
                break;
        }
    }

    private static void SetCurveProperty(AnimationCurve curve, string key, string value)
    {
        if (key.StartsWith("keys["))
        {
            var index = int.Parse(key.Split('[')[1].Split(']')[0]);
            while (curve.keys.Length < index + 1)
            {
                var result = curve.AddKey(curve.keys.Length, 0);
                if (result == -1) throw new Exception("Can't add key");
            }

            var keyframe = curve.keys[index];

            switch (key.Split('.')[1])
            {
                case "m_Time":
                    keyframe.time = GetFloat(value);
                    break;
                case "m_Value":
                    keyframe.value = GetFloat(value);
                    break;
                case "m_InTangent":
                    keyframe.inTangent = GetFloat(value);
                    break;
                case "m_OutTangent":
                    keyframe.outTangent = GetFloat(value);
                    break;
                case "m_TangentMode":
                    keyframe.tangentMode = GetInt(value);
                    break;
                case "m_WeightedMode":
                    keyframe.weightedMode = (WeightedMode)GetInt(value);
                    break;
                case "m_InWeight":
                    keyframe.inWeight = GetFloat(value);
                    break;
                case "m_OutWeight":
                    keyframe.outWeight = GetFloat(value);
                    break;
            }

            curve.MoveKey(index, keyframe);
        }
        else
        {
            switch (key)
            {
                case "m_PreInfinity":
                    curve.preWrapMode = (WrapMode)GetInt(value);
                    break;
                case "m_PostInfinity":
                    curve.postWrapMode = (WrapMode)GetInt(value);
                    break;
            }
        }
    }

    private static void SetSDEFlashData(string key, string value, SkillDamageEffectScriptableObjectData obj)
    {
        switch (key)
        {
            case "mInTime":
                obj.mSkillDamageScreenFlash.mInTime = GetFloat(value);
                break;
            case "mKeepTime":
                obj.mSkillDamageScreenFlash.mKeepTime = GetFloat(value);
                break;
            case "mOutTime":
                obj.mSkillDamageScreenFlash.mOutTime = GetFloat(value);
                break;
            case "mColor":
                obj.mSkillDamageScreenFlash.mColor = GetColor(value);
                break;
            case "mSpriteName":
                obj.mSkillDamageScreenFlash.mSpriteName = GetString(value);
                break;
        }
    }

    private static void SetSFEFlashData(string key, string value, ScreenFlashEffectScriptableObjectData obj)
    {
        switch (key)
        {
            case "mInTime":
                obj.mSkillDamageScreenFlash.mInTime = GetFloat(value);
                break;
            case "mKeepTime":
                obj.mSkillDamageScreenFlash.mKeepTime = GetFloat(value);
                break;
            case "mOutTime":
                obj.mSkillDamageScreenFlash.mOutTime = GetFloat(value);
                break;
            case "mColor":
                obj.mSkillDamageScreenFlash.mColor = GetColor(value);
                break;
            case "mSpriteName":
                obj.mSkillDamageScreenFlash.mSpriteName = GetString(value);
                break;
        }
    }

    private static string GetString(string value)
    {
        if (!value.StartsWith("string("))
            return string.Empty;

        return value[7..^1];
    }

    private static float GetFloat(string value)
    {
        if (!value.StartsWith("float("))
            return 0;

        var result = float.Parse(value[6..^1]);
        return result;
    }

    private static int GetInt(string value)
    {
        if (!value.StartsWith("int("))
            return 0;

        return int.Parse(value[4..^1]);
    }

    private static GameObject GetAsset(string value)
    {
        if (!value.StartsWith("asset("))
            return null;

        var comp = value[6..^1].Split(',');
        if (comp[0] == "invalid") return null;
        var rsc = Resources.Load<GameObject>(comp[1].Trim());
        if (rsc == null)
        {
            Debug.LogError($"Prefab asset with path {comp[1]} was missing.");
        }
        return rsc;
    }

    private static Vector3 GetVector(string value)
    {
        if (!value.StartsWith("vec3("))
            return Vector3.zero;

        var comp = value[5..^1].Split(',').Select(x => x.Trim()).ToList();
        return new(float.Parse(comp[0]), float.Parse(comp[1]), float.Parse(comp[2]));
    }

    private static Color GetColor(string value)
    {
        if (!value.StartsWith("color("))
            return Color.white;

        var comp = value[6..^1].Split(',').Select(x => x.Trim()).ToList();
        return new(float.Parse(comp[0]), float.Parse(comp[1]), float.Parse(comp[2]), float.Parse(comp[3]));
    }

    private static T GetEnum<T>(string value)
        where T : Enum
    {
        if (!value.StartsWith("int("))
            return (T)Enum.ToObject(typeof(T), 0);

        return (T)Enum.ToObject(typeof(T), int.Parse(value[4..^1]));
    }

    private static bool GetBool(string value)
    {
        return value == "bool(true)";
    }
}