using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class CharacterDataExtend : MonoBehaviour
{
    public List<GameDefine.SpellShaderEffect> spellShaderEffectList;
    public List<GameDefine.CustomSpellResourceData> customSpellResDataList;
    public List<GameDefine.CustomPawnStateData> customPawnStateDataList;

    public CharacterDataExtend()
    {
        spellShaderEffectList = new();
        customSpellResDataList = new();
        customPawnStateDataList = new();
    }

    public SpellShaderEffect GetSpellShaderEffect(ESPELL_TYPE BCOMEAPPIDP, GameDefine.ESpellTimingForShaderEffect MOKODHJDIMO)
    {
        ESPELL_TYPE iVar1;
        int iVar2;
        SpellShaderEffect pDVar3;
        SpellShaderEffect pGVar4;
        int index;

        index = 0;
        while (true)
        {
            iVar2 = this.spellShaderEffectList.Count;
            if ((iVar2) <= (index))
            {
                return null;
            }
            pDVar3 = this.spellShaderEffectList[index];
            if ((pDVar3) == (null))
            {
                break;
            }
            iVar1 = (ESPELL_TYPE)pDVar3.mSpellType;
            pDVar3 = this.spellShaderEffectList[index];
            if ((iVar1) == (0))
            {
                iVar1 = (ESPELL_TYPE)pDVar3.mSpellTypeValue;
            }
            else
            {
                iVar1 = (ESPELL_TYPE)pDVar3.mSpellType;
            }
            if ((iVar1) == (BCOMEAPPIDP))
            {
                pDVar3 = this.spellShaderEffectList[index];
                if ((pDVar3.mTiming) == (MOKODHJDIMO))
                {
                    if ((this.spellShaderEffectList) != (null))
                    {
                        pGVar4 = this.spellShaderEffectList[index];
                        return pGVar4;
                    }
                }
            }
            index = (index) + (1);
        }
        return null;
    }

    public CustomPawnStateData GetCustomPawnStateData(EBATTLE_PAWN_STATE IKGONAGAGMB)
    {
        int iVar1;
        CustomPawnStateData pDVar2;
        int index;

        if (IKGONAGAGMB == EBATTLE_PAWN_STATE.NONE)
        {
            pDVar2 = null;
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar1 = this.customPawnStateDataList.Count;
                if ((iVar1) <= (index))
                {
                    return null;
                }
                pDVar2 = this.customPawnStateDataList[index];
                if ((pDVar2.mPawnState) == IKGONAGAGMB)
                {
                    break;
                }
                pDVar2 = this.customPawnStateDataList[index];
                if ((pDVar2.mPawnState2) == IKGONAGAGMB)
                {
                    break;
                }
                index = (index) + (1);
            }
            pDVar2 = this.customPawnStateDataList[index];
        }
        return pDVar2;
    }
}