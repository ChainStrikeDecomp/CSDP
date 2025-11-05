using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Screen Flash Effect Data", order = 1)]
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