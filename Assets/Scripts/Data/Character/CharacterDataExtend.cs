using System.Collections.Generic;
using UnityEngine;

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
}