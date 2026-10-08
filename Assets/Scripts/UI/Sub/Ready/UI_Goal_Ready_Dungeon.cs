using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Goal_Ready_Dungeon : BaseSubUI
{
    private Data[] DHCIFAOFEFL;
    private Info JHKHEGDLCAG;
    private GameObject KHANLAKGJMP;

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public GameObject mGo;
    }

    public struct Info
    {
        public UILabel mLbInfo;
        public UISprite mSpRange;
    }

    public void Init()
    {
        Data[] pUVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        UISprite pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UITable[] pUVar8;
        UITable pUVar10;
        uint uVar11;
        uint uStack_64;

        pUVar1 = new Data[2];
        this.DHCIFAOFEFL = pUVar1;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar11))
            {
                this.JHKHEGDLCAG.mLbInfo = null;
                this.JHKHEGDLCAG.mSpRange = null;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info");
                pGVar3 = pTVar2.gameObject;
                this.KHANLAKGJMP = pGVar3;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info/Info0/Label");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                this.JHKHEGDLCAG.mLbInfo = pUVar4;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info/Info0/Label/Mark");
                pUVar5 = pTVar2.GetComponent<UISprite>();
                this.JHKHEGDLCAG.mSpRange = pUVar5;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Goal/Label_Goal");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("battleresult_0025");
                pUVar4.text = pSVar7;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Info/Label_Info");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("battleready0037");
                pUVar4.text = pSVar7;
                this.Refresh(false);
                pUVar8 = this.GetComponentsInChildren<UITable>();
                uVar11 = 0;
                while (true)
                {
                    if ((pUVar8.Length) <= (uVar11))
                    {
                        return;
                    }
                    pUVar10 = pUVar8[uVar11];
                    if ((pUVar10) == (null))
                    {
                        break;
                    }
                    pUVar10.Reposition();
                    uVar11 = (uVar11) + (1);
                }
            }
            pUVar1 = this.DHCIFAOFEFL;
            pTVar2 = this.transform;
            uStack_64 = uVar11;
            pSVar7 = UtilityClass.StrFormat("Parent/Grid/Goal/Goal{0}", uStack_64.ToString());
            pTVar2 = pTVar2.Find(pSVar7);
            pGVar3 = pTVar2.gameObject;
            pUVar1[uVar11].mGo = pGVar3;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar11].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Ing");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar11].mLbIng = pUVar4;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar11].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Clear");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            if ((pUVar1.Length) <= (uVar11))
            {
                break;
            }
            pUVar1[uVar11].mLbClear = pUVar4;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar11].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Fail");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar11].mLbFail = pUVar4;
            pUVar1 = this.DHCIFAOFEFL;
            uVar11 = (uVar11) + (1);
        }
    }

    public void Refresh(bool NOPIEHJJNJD)
    {
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;

        if (!(NOPIEHJJNJD))
        {
            this_00 = DungeonClearMissionManager.Instance;
            this_00.Init();
            this_01 = DungeonRankMissionManager.Instance;
            this_01.Init();
        }
        this.SetGoal(NOPIEHJJNJD);
        this.SetInfo(false);
        return;
    }


    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void SetInfoData()
    {
        this.SetInfo(false);
        return;
    }

    public void SetInfo(bool NOPIEHJJNJD)
    {
        GameInfo pGVar2;
        TableManager pTVar3;
        string pSVar4;
        UISprite this_00;
        GameDefine.ESKILL_TARGET_TYPE OMFLOJFMKNO;
        GameObject pGVar5;
        UILabel pUVar6;
        SkillTableLevelDataStr GStack_1c0;
        StageStr GStack_138;

        pGVar2 = GameInfo.Instance;
        GStack_138 = pGVar2.CurrentStage;
        if ((GStack_138.mStageSkillTableID) < (1))
        {
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            pGVar5 = this.KHANLAKGJMP;
            if ((GStack_138.mCompulsoryAttackRange) == (0))
            {
                UtilityClass.SetActiveSafe(pGVar5, false);
                return;
            }
            UtilityClass.SetActiveSafe(pGVar5, true);
            pUVar6 = this.JHKHEGDLCAG.mLbInfo;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("guild_notice_06_1");
            pUVar6.text = pSVar4;
            this_00 = this.JHKHEGDLCAG.mSpRange;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            OMFLOJFMKNO = (ESKILL_TARGET_TYPE)((GStack_138.mCompulsoryAttackRange) + (900));
        }
        else
        {
            pGVar5 = this.KHANLAKGJMP;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar3 = TableManager.Instance;
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            GStack_1c0 = pTVar3.GetSkillTableLevelData(GStack_138.mStageSkillTableID, 1);
            OMFLOJFMKNO = GStack_1c0.mTargetTypeEnum;
            pUVar6 = this.JHKHEGDLCAG.mLbInfo;
            pUVar6.text = GStack_1c0.mDescriptionStr;
            this_00 = this.JHKHEGDLCAG.mSpRange;
        }
        pSVar4 = UIUtilityClass.GetSpriteName_Pattern_1(OMFLOJFMKNO);
        if ((this_00) != (null))
        {
            this_00.spriteName = pSVar4;
            return;
        }
    }

    public void SetGoal(bool NOPIEHJJNJD)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        GameInfo this_00;
        DungeonClearMissionManager this_01;
        List<InnerDungeonClearMissionTableStr> this_02;
        int uVar6;
        int NIAOLDPKEHA;
        int index;
        Data[] pUVar7;
        GameObject pGVar8;
        UILabel pUVar9;
        InnerDungeonClearMissionTableStr GStack_178;
        List<int> pLStack_108;

        uVar6 = 0;
        while (true)
        {
            if ((this.DHCIFAOFEFL.Length) <= (uVar6))
            {
                break;
            }
            pUVar7 = this.DHCIFAOFEFL;
            pGVar8 = pUVar7[uVar6].mGo;
            UtilityClass.SetActiveSafe(pGVar8, false);
            uVar6 = (uVar6) + (1);
        }
        this_00 = GameInfo.Instance;
        var auStack_158 = this_00.CurrentStage;
        iVar3 = auStack_158.mRoundTableIDList.Count;
        if ((0) < (iVar3))
        {
            uVar6 = 0;
            NIAOLDPKEHA = 0;
            do
            {
                this_01 = DungeonClearMissionManager.Instance;
                this_02 = this_01.GetDungeonClearMissions(NIAOLDPKEHA);
                index = 0;
                while (true)
                {
                    iVar4 = this_02.Count;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    var auStack_158_00 = this_02[index];
                    bVar2 = string.IsNullOrEmpty(auStack_158_00.mDescriptionStr);
                    if (!(bVar2))
                    {
                        pUVar7 = this.DHCIFAOFEFL;
                        pGVar8 = pUVar7[uVar6].mGo;
                        UtilityClass.SetActiveSafe(pGVar8, true);
                        pUVar7 = this.DHCIFAOFEFL;
                        pUVar9 = pUVar7[uVar6].mLbIng;
                        auStack_158_00 = this_02[index];
                        pUVar9.text = auStack_158_00.mDescriptionStr;
                        pUVar7 = this.DHCIFAOFEFL;
                        pUVar9 = pUVar7[uVar6].mLbIng;
                        pGVar8 = pUVar9.gameObject;
                        if (NOPIEHJJNJD)
                        {
                            UtilityClass.SetActiveSafe(pGVar8, false);
                            pUVar7 = this.DHCIFAOFEFL;
                            pUVar9 = pUVar7[uVar6].mLbClear;
                            pGVar8 = pUVar9.gameObject;
                            auStack_158_00 = this_02[index];
                            UtilityClass.SetActiveSafe(pGVar8, auStack_158_00.mIsClear);
                            pUVar7 = this.DHCIFAOFEFL;
                            pUVar9 = pUVar7[uVar6].mLbFail;
                            pGVar8 = pUVar9.gameObject;
                            GStack_178 = this_02[index];
                            bVar2 = (GStack_178.mIsClear) == (false);
                        }
                        else
                        {
                            UtilityClass.SetActiveSafe(pGVar8, true);
                            pUVar7 = this.DHCIFAOFEFL;
                            pUVar9 = pUVar7[uVar6].mLbClear;
                            pGVar8 = pUVar9.gameObject;
                            UtilityClass.SetActiveSafe(pGVar8, false);
                            pUVar7 = this.DHCIFAOFEFL;
                            pUVar9 = pUVar7[uVar6].mLbFail;
                            pGVar8 = pUVar9.gameObject;
                            bVar2 = false;
                        }
                        UtilityClass.SetActiveSafe(pGVar8, bVar2);
                        uVar6 = (uVar6) + (1);
                    }
                    index = (index) + (1);
                }
                NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
            } while ((NIAOLDPKEHA) != (iVar3));
        }
        return;
    }
}