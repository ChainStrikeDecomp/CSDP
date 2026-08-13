using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;
using System;
using static GameDefine;

public class UI_Popup_Skill_Tooltip : BaseSubUI
{
    private UILabel LJGPIBIDCMC;
    private UILabel IDGPIDGNFGG;
    private UILabel CPJBNAHENGN;
    private UISprite GBACGFILNNI;
    private TweenAlpha CJFHKOCHLFA;
    private UILabel IEAGDBNLNAA;
    private UILabel KMJPGICCGAP;

    public void FadeOut()
    {
        bool bVar1;
        TweenAlpha x;

        x = this.CJFHKOCHLFA;
        bVar1 = x != null;
        if (bVar1)
        {
            this.CJFHKOCHLFA.PlayForward();
            return;
        }
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        UISprite pUVar3;
        TweenAlpha pTVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label-Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label-Ap");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IDGPIDGNFGG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("SkillArea");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.GBACGFILNNI = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label-Cooltime");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IEAGDBNLNAA = pUVar2;
        pTVar4 = this.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar4;
        EventDelegate.Set(pTVar4.onFinished, () =>
        {
            GameObject BGPFPBHEKJL;
            BGPFPBHEKJL = this.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP, GameDefine.BattlePawnSkillStr JLAEHBJFNMH)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        GameObject BGPFPBHEKJL;
        UISprite this_01;
        UILabel pUVar4;
        int local_49c;
        GameDefine.SkillTableStr GStack_498;
        GameDefine.SkillTableLevelDataStr local_430;
        GameDefine.SkillTableLevelDataStr local_2e0;
        GameDefine.SkillTableLevelDataStr local_248;
        GameDefine.SkillTableStr GStack_1c0;
        GameDefine.SkillTableLevelDataStr local_100;

        local_100 = new();
        this.CJFHKOCHLFA.ResetToBeginning();
        this.CJFHKOCHLFA.enabled = false;
        pTVar2 = TableManager.Instance;
        GStack_1c0 = pTVar2.GetSkillTable(JLAEHBJFNMH.mTableID);
        var local_100_sk = GStack_1c0;
        pTVar2 = TableManager.Instance;
        local_248 = pTVar2.GetSkillTableLevelData(JLAEHBJFNMH.mTableID, JLAEHBJFNMH.mLevel);
        local_100 = local_248;
        this_01 = this.GBACGFILNNI;
        iVar1 = IGBLBAECHJP.GetAttackRangeTableID();
        local_2e0 = local_100;
        local_430 = local_2e0;
        pSVar3 = UIUtilityClass.GetSpriteName_GetAttackRange(iVar1, GStack_1c0, local_430);
        this_01.spriteName = pSVar3;
        pUVar4 = this.LJGPIBIDCMC;
        pSVar3 = JLAEHBJFNMH.mNameStr;
        pUVar4.text = pSVar3;
        pUVar4 = this.CPJBNAHENGN;
        iVar1 = IGBLBAECHJP.GetGrade();
        GStack_498 = local_100_sk;
        pSVar3 = UIUtilityClass.GetSkillDescription(iVar1, GStack_498, JLAEHBJFNMH.mLevel);
        pUVar4.text = pSVar3;
        pUVar4 = this.IEAGDBNLNAA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("battle0039");
        local_49c = local_248.mCoolTime;
        pSVar3 = UtilityClass.StrFormat(pSVar3, local_49c.ToString());
        pUVar4.text = pSVar3;
        BGPFPBHEKJL = this.IEAGDBNLNAA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (0) < (local_248.mCoolTime));
        pUVar4 = this.IDGPIDGNFGG;
        pSVar3 = GetAp(local_100_sk);
        pUVar4.text = pSVar3;
        return;
    }

    public string GetAp(SkillTableStr MJKPKLFIFEJ)
    {
        TableManager pTVar1;
        string pSVar2;
        string ppSVar3;

        if ((MJKPKLFIFEJ.mIsPassive) == (false))
        {
            if ((MJKPKLFIFEJ.mIsLeaderSkill) == (false))
            {
                var local_24 = MJKPKLFIFEJ.mUseAP;
                pTVar1 = TableManager.Instance;
                pSVar2 = pTVar1.GetDescription("common0004");
                pSVar2 = UtilityClass.StrFormat("[{0}{1}]", local_24, pSVar2);
                return pSVar2;
            }
            pTVar1 = TableManager.Instance;
            ppSVar3 = "common2012";
        }
        else
        {
            pTVar1 = TableManager.Instance;
            ppSVar3 = "common2011";
        }
        pSVar2 = pTVar1.GetDescription(ppSVar3);
        return pSVar2;
    }


    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void SetData_1(CharacterTableStr HPFPEOIINDC, int DCPGMDBKOKK, SkillTableStr MJKPKLFIFEJ, int ABHFMFJJJKM)
    {
        byte bVar1;
        TableManager pTVar2;
        string pSVar3;
        GameObject BGPFPBHEKJL;
        UILabel pUVar4;
        UISprite this_01;
        SkillTableStr GStack_3a8;
        int iStack_33c;
        SkillTableStr GStack_338;

        this.CJFHKOCHLFA.ResetToBeginning();
        this.CJFHKOCHLFA.enabled = false;
        pTVar2 = TableManager.Instance;
        var auStack_e8 = pTVar2.GetSkillTableLevelData(MJKPKLFIFEJ.mTableID, ABHFMFJJJKM);
        this_01 = this.GBACGFILNNI;
        var auStack_150 = MJKPKLFIFEJ;
        var uStack_180 = auStack_e8;
        var GStack_240 = auStack_150;
        var auStack_2d0 = uStack_180;
        pSVar3 = UIUtilityClass.GetSpriteName_GetAttackRange(DCPGMDBKOKK, GStack_240, auStack_2d0);
        this_01.spriteName = pSVar3;
        pUVar4 = this.LJGPIBIDCMC;
        pSVar3 = Inlined.FUN_01b28974(MJKPKLFIFEJ);
        pUVar4.text = pSVar3;
        pUVar4 = this.CPJBNAHENGN;
        bVar1 = HPFPEOIINDC.mGrade;
        GStack_338 = MJKPKLFIFEJ;
        pSVar3 = UIUtilityClass.GetSkillDescription(bVar1, GStack_338, ABHFMFJJJKM);
        pUVar4.text = pSVar3;
        pUVar4 = this.IEAGDBNLNAA;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("battle0039");
        iStack_33c = auStack_e8.mCoolTime;
        pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_33c);
        pUVar4.text = pSVar3;
        BGPFPBHEKJL = this.IEAGDBNLNAA.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (0) < (auStack_e8.mCoolTime));
        pUVar4 = this.IDGPIDGNFGG;
        GStack_3a8 = MJKPKLFIFEJ;
        pSVar3 = this.GetAp(GStack_3a8);
        pUVar4.text = pSVar3;
        return;
    }
}