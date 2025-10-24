using UnityEngine;

public class ScreenFlashEffectScriptableObjectData : ScriptableObject
{
    [SerializeField]
    public GameDefine.SkillDamageScreenFlash mSkillDamageScreenFlash;

    public void OnDestroy()
    {
        if ((this.mSkillDamageScreenFlash) != (null))
        {
            this.mSkillDamageScreenFlash = null;
        }
        return;
    }
}