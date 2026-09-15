using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Enchant_SkillLvUp : BaseSubUI
{
    private GameDefine.CharacterObj HENMCELDHDI;
    private GameDefine.CharacterObj PNCOAOKCCCL;
    private UILabel KJIOHHHLPHB;
    private UILabel KOLPCEPMFKE;
    private UILabel EGNGJEAJJPL;
    private UILabel FHIIBKGKHFL;
    private UILabel LJGPIBIDCMC;
    private UIPlayTween KBAIKKALGIM;
    private UISprite PHLKOKIHKLC;

    public void SetData(CharacterObj PHHLDMDNDKP, CharacterObj KBHAFLOBAFI)
    {
        bool bVar1;
        UIManager this_01;
        UIPlayTween pUVar2;
        Transform pTVar3;
        UISprite pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        List<EventDelegate> GKMEFHBPPKM;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        this.HENMCELDHDI = PHHLDMDNDKP;
        this.PNCOAOKCCCL = KBHAFLOBAFI;
        GStack_110 = this.HENMCELDHDI;
        GStack_1d0 = this.PNCOAOKCCCL;
        bVar1 = this.IsEqual(GStack_110, GStack_1d0);
        if (bVar1)
        {
            this_01 = UIManager.Instance;
            this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp);
            this.ShowRelicSlotOpen();
            if ((this.PNCOAOKCCCL.mEnchant_level) == (5))
            {
                Flag.IsEndPowerup = true;
                return;
            }
            return;
        }
        pUVar2 = this.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Slot_Skill/Icon");
        pUVar4 = pTVar3.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Lv_Before/Label_Lv Data");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.KJIOHHHLPHB = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Lv_Before/Label_Lv Data (1)");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.KOLPCEPMFKE = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Lv/Label_Lv Data");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.EGNGJEAJJPL = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Lv/Label_Lv Data (1)");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.FHIIBKGKHFL = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Lv_Before");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battleready0040");
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Lv");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battleready0040");
        pUVar5.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Name");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root_SkillLvUP/Label_Main");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0131");
        pUVar5.text = pSVar7;
        var pUVar2_1 = this.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2_1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.DoClick);
        this.Play();
        SoundHelper.Play("se_ui_evolve_01", 0.0f);
        return;
    }

    public void DoClick()
    {
        bool bVar1;
        UIManager this_01;
        CharacterObj JIPDPMIGEON;
        CharacterObj GStack_1b0;
        CharacterObj GStack_f0;

        GStack_f0 = this.HENMCELDHDI;
        GStack_1b0 = this.PNCOAOKCCCL;
        JIPDPMIGEON = GStack_f0;
        bVar1 = this.IsEqual(JIPDPMIGEON, GStack_1b0);
        if (!(bVar1))
        {
            this.Play();
            return;
        }
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant_SkillLvUp);
        this.ShowRelicSlotOpen();
        if ((this.PNCOAOKCCCL.mEnchant_level) == (5))
        {
            Flag.IsEndPowerup = true;
            return;
        }
        return;
    }

    public bool IsEqual(CharacterObj JIPDPMIGEON, CharacterObj KBDEHIMOEMB)
    {
        int uVar2;
        int lVar3;
        int[] pIVar5;
        int[] pIVar6;
        int lVar4;

        if ((JIPDPMIGEON.mSkill_leader_level) == (KBDEHIMOEMB.mSkill_leader_level))
        {
            uVar2 = 0;
            do
            {
                if ((JIPDPMIGEON.mSkillLevels.Length) <= (uVar2))
                {
                    return true;
                }
                pIVar5 = JIPDPMIGEON.mSkillLevels;
                pIVar6 = KBDEHIMOEMB.mSkillLevels;
                lVar3 = uVar2;
                lVar4 = uVar2;
                uVar2 = (uVar2) + (1);
            } while ((pIVar5[lVar3]) == (pIVar6[lVar4]));
        }
        return false;
    }

    public void Play()
    {
        string pSVar1;
        UISprite AFGHGGHIJIN;
        UILabel pUVar3;
        int iStack_d8;
        int iStack_d4;
        SkillTableStr GStack_a8;

        this.KBAIKKALGIM.Play(true);
        GStack_a8 = new();
        var uStack_38_4 = 0;
        this.GetLvUpSkill(ref GStack_a8, ref uStack_38_4);
        pSVar1 = Inlined.FUN_01b28a60(GStack_a8, new());
        AFGHGGHIJIN = this.PHLKOKIHKLC;
        UIUtilityClass.SetSprite(pSVar1, AFGHGGHIJIN);
        pUVar3 = this.KOLPCEPMFKE;
        iStack_d4 = GStack_a8.mMaxLevel;
        pSVar1 = UtilityClass.StrFormat("/{0}", iStack_d4);
        pUVar3.text = pSVar1;
        pUVar3 = this.KJIOHHHLPHB;
        pSVar1 = Inlined.FUN_024e61d4(uStack_38_4 - 1);
        pUVar3.text = pSVar1;
        pUVar3 = this.FHIIBKGKHFL;
        iStack_d8 = GStack_a8.mMaxLevel;
        pSVar1 = UtilityClass.StrFormat("/{0}", iStack_d8);
        pUVar3.text = pSVar1;
        pUVar3 = this.EGNGJEAJJPL;
        pSVar1 = Inlined.FUN_024e61d4(uStack_38_4);
        pUVar3.text = pSVar1;
        this.LJGPIBIDCMC.text = GStack_a8.mNameStr;
        return;
    }

    public void ShowRelicSlotOpen()
    {
        TableManager this_00;
        UIManager this_01;
        CharacterTableStr GStack_e8;

        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(this.PNCOAOKCCCL.mID);
        if ((((GStack_e8.mGrade) == (6)) && ((this.PNCOAOKCCCL.mEnchant_level) == (5))) && ((this.HENMCELDHDI.mEnchant_level) != (5)))
        {
            this_01 = UIManager.Instance;
            this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Relic);
        }
        return;
    }

    public void GetLvUpSkill(ref SkillTableStr MJKPKLFIFEJ, ref int ABHFMFJJJKM)
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        int[] pIVar5;
        int[] pIVar6;
        int lVar7;
        int uVar8;
        CharacterTableStr GStack_1d0;
        CharacterTableStr GStack_118;

        GStack_118 = new();
        pTVar3 = TableManager.Instance;
        GStack_1d0 = pTVar3.GetCharacterTable(this.PNCOAOKCCCL.mID);
        GStack_118 = GStack_1d0;
        iVar2 = this.HENMCELDHDI.mSkill_leader_level;
        if ((iVar2) == (this.PNCOAOKCCCL.mSkill_leader_level))
        {
            lVar7 = 8;
            do
            {
                pIVar5 = this.HENMCELDHDI.mSkillLevels;
                uVar8 = (lVar7) - (8);
                pIVar6 = this.PNCOAOKCCCL.mSkillLevels;
                if ((pIVar5[(lVar7) + (-(8))]) != (pIVar6[(lVar7) + (-(8))]))
                {
                    pIVar5 = this.HENMCELDHDI.mSkillLevels;
                    pIVar5[(lVar7) + (-(8))] = (pIVar5[(lVar7) + (-(8))]) + (1);
                    pTVar3 = TableManager.Instance;
                    iVar2 = Inlined.FUN_01a259a0(GStack_118, (lVar7) + (-(8)), out var _);
                    var GStack_1d0_1 = pTVar3.GetSkillTable(iVar2);
                    MJKPKLFIFEJ = GStack_1d0_1;
                    pIVar5 = this.HENMCELDHDI.mSkillLevels;
                    iVar1 = pIVar5[(lVar7) + (-(8))];
                    ABHFMFJJJKM = iVar1;
                    return;
                }
                lVar7 = (lVar7) + (1);
            } while ((uVar8) < (6));
        }
        else
        {
            this.HENMCELDHDI.mSkill_leader_level = (iVar2) + (1);
            pTVar3 = TableManager.Instance;
            iVar1 = Inlined.FUN_01a257f8(GStack_118);
            var GStack_1d0_1 = pTVar3.GetSkillTable(iVar1);
            MJKPKLFIFEJ = GStack_1d0_1;
            iVar1 = this.HENMCELDHDI.mSkill_leader_level;
            ABHFMFJJJKM = iVar1;
        }
        return;
    }

}