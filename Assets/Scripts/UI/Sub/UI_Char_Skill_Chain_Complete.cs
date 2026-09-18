using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Skill_Chain_Complete : BaseSubUI
{
    public void Init(CharacterObj EANLOPNHBIE)
    {
        int NNNGFIEBEKP;
        UI_Char_Skill_Chain_Complete this_00;
        CharacterObj EANLOPNHBIE_00;
        CharacterObj GStack_1b0;
        CharacterObj GStack_f0;

        GStack_f0 = EANLOPNHBIE;
        EANLOPNHBIE_00 = GStack_f0;
        NNNGFIEBEKP = this.GetChainSkillId(EANLOPNHBIE_00);
        if ((0) < (NNNGFIEBEKP))
        {
            GStack_1b0 = EANLOPNHBIE;
            this.SetSkillInfo(GStack_1b0, NNNGFIEBEKP);
            this.SetEffect();
            this.SetBt();
            return;
        }
        this.End();
        return;
    }

    public void SetSkillInfo(CharacterObj EANLOPNHBIE, int NNNGFIEBEKP)
    {
        TableManager pTVar1;
        Transform pTVar2;
        string pSVar3;
        Transform pTVar4;
        UISprite AFGHGGHIJIN;
        UILabel pUVar5;
        GameObject this_00;
        SkillTableStr GStack_308;
        CharacterTableStr GStack_2a0;
        int iStack_1e4;
        SkillTableLevelDataStr GStack_1e0;
        SkillTableStr GStack_130;
        SkillTableStr GStack_c8;

        pTVar1 = TableManager.Instance;
        GStack_130 = pTVar1.GetSkillTable(NNNGFIEBEKP);
        GStack_c8 = GStack_130;
        pTVar2 = this.LOOBBJGDEEF.Find("Root_SkillLvUP/UI_Popup_Skill_Tooltip");
        pSVar3 = Inlined.FUN_01b28a60(GStack_c8, new());
        pTVar4 = pTVar2.Find("SkillChain/portrait");
        AFGHGGHIJIN = pTVar4.GetComponent<UISprite>();
        UIUtilityClass.SetSprite(pSVar3, AFGHGGHIJIN);
        pTVar4 = pTVar2.Find("Label-Name");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar3 = Inlined.FUN_01b28974(GStack_c8);
        pUVar5.text = pSVar3;
        pTVar1 = TableManager.Instance;
        GStack_1e0 = pTVar1.GetSkillTableLevelData(GStack_c8.mTableID, 1);
        pTVar4 = pTVar2.Find("Label-Cooltime");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("battle0039");
        iStack_1e4 = GStack_1e0.mCoolTime;
        pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_1e4);
        pUVar5.text = pSVar3;
        this_00 = pUVar5.gameObject;
        this_00.SetActive((0) < (GStack_1e0.mCoolTime));
        pTVar4 = pTVar2.Find("Label-Ap");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("common0004");
        pSVar3 = UtilityClass.StrFormat_1("[{0}{1}]", GStack_c8.mUseAP, pSVar3);
        pUVar5.text = pSVar3;
        pTVar1 = TableManager.Instance;
        GStack_2a0 = pTVar1.GetCharacterTable(EANLOPNHBIE.mID);
        pTVar2 = pTVar2.Find("Description");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        GStack_308 = GStack_c8;
        pSVar3 = UIUtilityClass.GetSkillDescription(GStack_2a0.mGrade, GStack_308, 1);
        pUVar5.text = pSVar3;
        pTVar2 = this.LOOBBJGDEEF.Find("Root_SkillLvUP/Label_Main");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("guardianmanage_0132");
        pUVar5.text = pSVar3;
        return;
    }

    public void SetEffect()
    {
        UIPlayTween this_00;

        this_00 = this.LOOBBJGDEEF.GetComponent<UIPlayTween>();
        this_00.Play(true);
        return;
    }

    public void SetBt()
    {
        UIButton pUVar1;
        List<EventDelegate> GKMEFHBPPKM;

        pUVar1 = this.LOOBBJGDEEF.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.End);
        return;
    }

    public int GetChainSkillId(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        pTVar3 = TableManager.Instance;
        var GStack_f8_00 = pTVar3.GetUltimateTable(EANLOPNHBIE.mUltimate_transcendence_level);
        if ((GStack_f8_00.mChain_skill) < (1))
        {
            iVar2 = 0;
        }
        else
        {
            pTVar3 = TableManager.Instance;
            GStack_f8 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
            iVar1 = EANLOPNHBIE.mUltimate_transcendence_level;
            GStack_1b0 = GStack_f8;
            iVar2 = UIUtilityClass.GetChainSkillId(GStack_1b0, (iVar1) + (-(1)));
        }
        return iVar2;
    }

    public void End()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Skill_Chain_Complete);
        return;
    }

}