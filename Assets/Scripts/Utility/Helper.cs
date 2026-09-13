using System;
using UnityEngine;
using static GameDefine;

public class Helper
{
    public static CharRscTableStr GetCharRscTable(int BPFMJAGIOGM, EquipmentCostumeStr CDFDNGMFLDD)
    {
        TableManager this_00;
        EquipmentCostumeStr local_1e0;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        CharRscTableStr result = new();

        GStack_f8 = new();
        this_00 = TableManager.Instance;
        GStack_1b0 = this_00.GetCharacterTable(BPFMJAGIOGM);
        GStack_f8 = GStack_1b0;
        local_1e0 = CDFDNGMFLDD;
        Inlined.FUN_01a25648(ref result, GStack_f8, local_1e0);
        return result;
    }


    public static string GetAIActionLog(int POALDBGOGKE, string BCLIJBDDECA)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        string arg0;
        GameDefine.AI_SkillTableStr GStack_d0;

        iVar2 = Mathf.FloorToInt((POALDBGOGKE) * (0.0001f));
        arg0 = string.Empty;
        if ((iVar2) == (1))
        {
            this_00 = TableManager.Instance;
            GStack_d0 = this_00.GetAIActionTable_Skill(POALDBGOGKE);
            var auStack_80 = GStack_d0;
            bVar1 = string.IsNullOrEmpty(BCLIJBDDECA);
            arg0 = auStack_80.mUseSkillType.ToString();
            if (!(bVar1))
            {
                arg0 = string.Format(BCLIJBDDECA, arg0);
            }
        }
        return arg0;
    }

    public static string GetDescription(string DACPJPKFMAG)
    {
        bool bVar1;
        TableManager this_00;
        string value;

        this_00 = TableManager.Instance;
        value = this_00.GetDescription(DACPJPKFMAG);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            DACPJPKFMAG = value;
        }
        return DACPJPKFMAG;
    }

    public static string GetCharPortraitSprite_1(CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        EquipmentCostumeStr local_c0;
        CharRscTableStr auStack_98 = new();

        local_c0 = CDFDNGMFLDD;
        Inlined.FUN_01a25648(ref auStack_98, HPFPEOIINDC, local_c0);
        return auStack_98.mPortraitSprite;
    }

    public static GameDefine.EEQUIPMENT_STAT_TYPE GetEquipmentStatType(ECHARACTER_STAT_TYPE ECICHKBBKHD)
    {
        GameDefine.EEQUIPMENT_STAT_TYPE GVar1;
        if (ECICHKBBKHD == ECHARACTER_STAT_TYPE.HP)
        {
            return EEQUIPMENT_STAT_TYPE.HP_RATE;
        }
        if (ECICHKBBKHD == ECHARACTER_STAT_TYPE.ATTACK)
        {
            return EEQUIPMENT_STAT_TYPE.ATTACK_RATE;
        }
        if (ECICHKBBKHD == ECHARACTER_STAT_TYPE.DEFENSE)
        {
            return EEQUIPMENT_STAT_TYPE.DEFENSE_RATE;
        }
        GVar1 = GameDefine.EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE;
        if (ECICHKBBKHD != ECHARACTER_STAT_TYPE.SUPPORT)
        {
            GVar1 = GameDefine.EEQUIPMENT_STAT_TYPE.HP;
        }
        return GVar1;
    }

}