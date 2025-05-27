using UnityEngine;

public class SkillDamageEffectScriptableObjectData : ScriptableObject
{
    [SerializeField]
    public GameDefine.SkillDamageEffectData mDamageEffectData;
    [SerializeField]
    public GameDefine.SkillDamageDirectionData mDamageDirectionData;
    [SerializeField]
    public GameDefine.SkillDamageScreenFlash mSkillDamageScreenFlash;
    public string mHitCameraAnimEventName;

    public void OnDestroy()
    {
        if ((this.mDamageEffectData) != (null))
        {
            this.mDamageEffectData.mPrefabObject = null;
            this.mDamageEffectData = null;
        }
        if ((this.mDamageDirectionData) != (null))
        {
            this.mDamageDirectionData = null;
        }
        if ((this.mSkillDamageScreenFlash) != (null))
        {
            this.mSkillDamageScreenFlash = null;
        }
        return;
    }

}