using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

public class CheckSkillData
{
    [MenuItem("CSDP/Check All Skill Data")]
    public static void Check()
    {
        var directory = Application.dataPath + "/Resources/skilldata";
        foreach(var file in Directory.GetFiles(directory))
        {
            if (file.EndsWith(".asset"))
            {
                var fname = $"skilldata/{file.Split('\\')[^1].Split('.')[0]}";
                var attack = Resources.Load<SkillAttackEffectScriptableObjectData>(fname);
                if (attack != null)
                {
                    foreach(var eff in attack.mAttackEffectDataList)
                    {
                        if (eff.mPrefabObject == null)
                        {
                            Debug.LogError($"Attack skilldata {fname} has missing prefab object.");
                        }
                    }
                }
                else
                {
                    var hit = Resources.Load<SkillDamageEffectScriptableObjectData>(fname);
                    if (hit != null)
                    {
                        if (hit.mDamageEffectData.mPrefabObject == null && hit.mDamageDirectionData.mLandingEffectPrefab == null)
                        {
                            Debug.LogError($"Damage skilldata {fname} has missing prefab objects.");
                        }
                    }
                }
            }
        }
    }
}