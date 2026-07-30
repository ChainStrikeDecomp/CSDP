using System;
using UnityEngine;

public class Helper
{
    internal static GameDefine.CharRscTableStr GetCharRscTable(int BPFMJAGIOGM, GameDefine.EquipmentCostumeStr CDFDNGMFLDD)
    {
        throw new NotImplementedException();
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

}