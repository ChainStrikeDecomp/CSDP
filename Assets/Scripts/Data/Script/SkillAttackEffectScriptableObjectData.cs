using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Skill Attack Effect Data", order = 1)]
public class SkillAttackEffectScriptableObjectData : ScriptableObject
{
    public List<GameDefine.SkillAttackEffectData> mAttackEffectDataList;

    public void OnDestroy()
    {
        int iVar1;
        GameDefine.SkillAttackEffectData pDVar2;
        int index;
        List<GameDefine.SkillAttackEffectData> this_00;
        List<GameDefine.SkillAttackEffectData> this_01;
        this_00 = this.mAttackEffectDataList;
        if ((this_00) == (null))
        {
            return;
        }
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            this_01 = this.mAttackEffectDataList;
            if ((iVar1) <= (index))
            {
                this_01.Clear();
                return;
            }
            pDVar2 = this_01[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            pDVar2.mPrefabObject = null;
            this.mAttackEffectDataList[index] = null;
            this_00 = this.mAttackEffectDataList;
            index = (index) + (1);
        }
    }
}