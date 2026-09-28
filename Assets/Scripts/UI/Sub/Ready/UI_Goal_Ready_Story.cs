using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Goal_Ready_Story : BaseSubUI
{
    private Data[] DHCIFAOFEFL;
    private Data[] CFMPGJDHJFO;
    private UILabel AALLLKMGIGJ;
    private GameObject ODJLANBKOPJ;

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public UISprite mSpRange;
        public GameObject mGo;
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Init()
    {
        Data[] pUVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UISprite pUVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        uint uVar10;
        uint uStack_68;
        uint uStack_64;

        pUVar1 = new Data[2];
        this.DHCIFAOFEFL = pUVar1;
        uVar10 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar10))
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Parent/Grid/Rank");
                pGVar3 = pTVar2.gameObject;
                this.ODJLANBKOPJ = pGVar3;
                pUVar1 = new Data[2];
                this.CFMPGJDHJFO = pUVar1;
                uVar10 = 0;
                while (true)
                {
                    if ((pUVar1.Length) <= (uVar10))
                    {
                        pTVar2 = this.transform;
                        pTVar2 = pTVar2.Find("Parent/Grid/Goal/Label_Goal");
                        pUVar7 = pTVar2.GetComponent<UILabel>();
                        pTVar8 = TableManager.Instance;
                        pSVar9 = pTVar8.GetDescription("battleresult_0025");
                        pUVar7.text = pSVar9;
                        pTVar2 = this.transform;
                        pTVar2 = pTVar2.Find("Parent/Grid/Rank/Label_Rank");
                        pUVar7 = pTVar2.GetComponent<UILabel>();
                        this.AALLLKMGIGJ = pUVar7;
                        pTVar8 = TableManager.Instance;
                        pSVar9 = pTVar8.GetDescription("battleresult_0026");
                        pUVar7.text = pSVar9;
                        return;
                    }
                    pUVar1 = this.CFMPGJDHJFO;
                    pTVar2 = this.transform;
                    uStack_68 = uVar10;
                    pSVar9 = UtilityClass.StrFormat("Parent/Grid/Rank/Rank{0}", uStack_68.ToString());
                    pTVar2 = pTVar2.Find(pSVar9);
                    pGVar3 = pTVar2.gameObject;
                    pUVar1[uVar10].mGo = pGVar3;
                    pUVar1 = this.CFMPGJDHJFO;
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Ing");
                    pUVar7 = pTVar2.GetComponent<UILabel>();
                    pUVar1[uVar10].mLbIng = pUVar7;
                    pUVar1 = this.CFMPGJDHJFO;
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Clear");
                    pUVar7 = pTVar2.GetComponent<UILabel>();
                    pUVar1[uVar10].mLbClear = pUVar7;
                    pUVar1 = this.CFMPGJDHJFO;
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Fail");
                    pUVar7 = pTVar2.GetComponent<UILabel>();
                    pUVar1[uVar10].mLbFail = pUVar7;
                    pUVar1 = this.CFMPGJDHJFO;
                    if ((pUVar1.Length) <= (uVar10))
                    {
                        break;
                    }
                    pGVar3 = pUVar1[uVar10].mGo;
                    pTVar2 = pGVar3.transform;
                    pTVar2 = pTVar2.Find("Range");
                    pUVar6 = pTVar2.GetComponent<UISprite>();
                    pUVar1[uVar10].mSpRange = pUVar6;
                    pUVar1 = this.CFMPGJDHJFO;
                    uVar10 = (uVar10) + (1);
                }
            }
            pUVar1 = this.DHCIFAOFEFL;
            pTVar2 = this.transform;
            uStack_64 = uVar10;
            pSVar9 = UtilityClass.StrFormat("Parent/Grid/Goal/Goal{0}", uStack_64.ToString());
            pTVar2 = pTVar2.Find(pSVar9);
            pGVar3 = pTVar2.gameObject;
            pUVar1[uVar10].mGo = pGVar3;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar10].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Ing");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar10].mLbIng = pUVar7;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar10].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Clear");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            if ((pUVar1.Length) <= (uVar10))
            {
                break;
            }
            pUVar1[uVar10].mLbClear = pUVar7;
            pUVar1 = this.DHCIFAOFEFL;
            pGVar3 = pUVar1[uVar10].mGo;
            pTVar2 = pGVar3.transform;
            pTVar2 = pTVar2.Find("Fail");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pUVar1[uVar10].mLbFail = pUVar7;
            pUVar1 = this.DHCIFAOFEFL;
            uVar10 = (uVar10) + (1);
        }
    }

    public void SetData(bool NOPIEHJJNJD, bool FHAPGMJDPJK)
    {
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;
        UITable[] pUVar1;
        Transform pTVar3;
        UIWidget this_02;
        UITable pUVar4;
        int uVar5;
        Vector3 value;

        if (!(NOPIEHJJNJD))
        {
            this_00 = DungeonClearMissionManager.Instance;
            this_00.Init();
            this_01 = DungeonRankMissionManager.Instance;
            this_01.Init();
        }
        this.SetGoal(NOPIEHJJNJD);
        this.SetRanks(NOPIEHJJNJD, FHAPGMJDPJK);
        pUVar1 = this.GetComponentsInChildren<UITable>();
        uVar5 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar5))
            {
                break;
            }
            pUVar4 = pUVar1[uVar5];
            pUVar4.Reposition();
            uVar5 = (uVar5) + (1);
        }
        if (!(NOPIEHJJNJD))
        {
            return;
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Parent");
        this_02 = pTVar3.GetComponent<UIWidget>();
        this_02.enabled = false;
        pTVar3 = this.transform;
        value = Vector3.zero;
        pTVar3.localPosition = value;
        return;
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
        InnerDungeonClearMissionTableStr GStack_198;
        InnerDungeonClearMissionTableStr GStack_178;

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
                        pUVar9 = pUVar7[uVar6].mLbClear;
                        GStack_178 = this_02[index];
                        pUVar9.text = GStack_178.mDescriptionStr;
                        pUVar7 = this.DHCIFAOFEFL;
                        pUVar9 = pUVar7[uVar6].mLbFail;
                        GStack_198 = this_02[index];
                        pUVar9.text = GStack_198.mDescriptionStr;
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

    public void SetRanks(bool NOPIEHJJNJD, bool FHAPGMJDPJK)
    {
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        bool bVar2;
        int iVar3;
        GameObject pGVar4;
        DungeonRankMissionManager this_00;
        List<InnerDungeonRankMissionTableStr> this_01;
        string LNENGBAHBKI;
        string LNENGBAHBKI_00;
        int uVar6;
        Data[] pUVar7;
        UISprite pUVar8;
        UILabel pUVar9;
        InnerDungeonRankMissionTableStr GStack_e0;
        InnerDungeonRankMissionTableStr GStack_a0;

        uVar6 = 0;
        while (true)
        {
            if ((this.CFMPGJDHJFO.Length) <= (uVar6))
            {
                break;
            }
            pUVar7 = this.CFMPGJDHJFO;
            pGVar4 = pUVar7[uVar6].mGo;
            UtilityClass.SetActiveSafe(pGVar4, false);
            uVar6 = (uVar6) + (1);
        }
        pGVar4 = this.AALLLKMGIGJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        this_00 = DungeonRankMissionManager.Instance;
        this_01 = this_00.GetDungeonRankMissions();
        pGVar4 = this.ODJLANBKOPJ;
        if ((NOPIEHJJNJD) && (!(FHAPGMJDPJK)))
        {
            pGVar4.SetActive(false);
            return;
        }
        pGVar4.SetActive(true);
        uVar6 = 0;
        do
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (uVar6))
            {
                return;
            }
            pGVar4 = this.AALLLKMGIGJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
            pUVar7 = this.CFMPGJDHJFO;
            UtilityClass.SetActiveSafe(pUVar7[uVar6].mGo, true);
            GStack_a0 = this_01[uVar6];
            LNENGBAHBKI = GStack_a0.mReadyDescricptionStr;
            GStack_e0 = this_01[uVar6];
            if ((GStack_e0.mRankMissionTypeEnum) == EDungeonRankMissionType.CLEAR_INCLUDE_MOVE_TYPE_MEMBERS)
            {
                LNENGBAHBKI = UtilityClass.StrFormat("[ffffff00]....[-]{0}", LNENGBAHBKI);
                pUVar7 = this.CFMPGJDHJFO;
                pUVar8 = pUVar7[uVar6].mSpRange;
                GStack_a0 = this_01[uVar6];
                OMFLOJFMKNO = (ECHAR_ATTACK_RANGE_TYPE)GStack_a0.mValue_1;
                LNENGBAHBKI_00 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
                pUVar8.spriteName = LNENGBAHBKI_00;
                pUVar7 = this.CFMPGJDHJFO;
                pUVar8 = pUVar7[uVar6].mSpRange;
                pGVar4 = pUVar8.gameObject;
                bVar2 = true;
            }
            else
            {
                GStack_a0 = this_01[uVar6];
                if ((GStack_a0.mRankMissionTypeEnum) == EDungeonRankMissionType.CLEAR_NOT_INCLUDE_MOVE_TYPE_MEMBERS)
                {
                    LNENGBAHBKI = UtilityClass.StrFormat("[ffffff00]....[-]{0}", LNENGBAHBKI);
                    pUVar7 = this.CFMPGJDHJFO;
                    pUVar8 = pUVar7[uVar6].mSpRange;
                    GStack_a0 = this_01[uVar6];
                    OMFLOJFMKNO = (ECHAR_ATTACK_RANGE_TYPE)GStack_a0.mValue_1;
                    LNENGBAHBKI_00 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
                    pUVar8.spriteName = LNENGBAHBKI_00;
                    pUVar7 = this.CFMPGJDHJFO;
                    pUVar8 = pUVar7[uVar6].mSpRange;
                    pGVar4 = pUVar8.gameObject;
                    bVar2 = true;
                }
                else
                {
                    pUVar7 = this.CFMPGJDHJFO;
                    pUVar8 = pUVar7[uVar6].mSpRange;
                    pGVar4 = pUVar8.gameObject;
                    bVar2 = false;
                }
            }
            pGVar4.SetActive(bVar2);
            pUVar7 = this.CFMPGJDHJFO;
            pUVar9 = pUVar7[uVar6].mLbClear;
            pUVar9.text = LNENGBAHBKI;
            pUVar7 = this.CFMPGJDHJFO;
            pUVar9 = pUVar7[uVar6].mLbIng;
            pUVar9.text = LNENGBAHBKI;
            pUVar7 = this.CFMPGJDHJFO;
            pUVar9 = pUVar7[uVar6].mLbFail;
            pUVar9.text = LNENGBAHBKI;
            pUVar7 = this.CFMPGJDHJFO;
            pUVar9 = pUVar7[uVar6].mLbClear;
            pGVar4 = pUVar9.gameObject;
            if (NOPIEHJJNJD)
            {
                GStack_a0 = this_01[uVar6];
                var uVar1 = GStack_a0.mResultTypeEnum;
                UtilityClass.SetActiveSafe(pGVar4, (uVar1) == EDungeonRankMissionResultType.SUCCESS);
                pUVar7 = this.CFMPGJDHJFO;
                pUVar9 = pUVar7[uVar6].mLbIng;
                pGVar4 = pUVar9.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                pUVar7 = this.CFMPGJDHJFO;
                pUVar9 = pUVar7[uVar6].mLbFail;
                pGVar4 = pUVar9.gameObject;
                GStack_e0 = this_01[uVar6];
                bVar2 = (GStack_e0.mResultTypeEnum) != EDungeonRankMissionResultType.SUCCESS;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar4, false);
                pUVar7 = this.CFMPGJDHJFO;
                pUVar9 = pUVar7[uVar6].mLbIng;
                pGVar4 = pUVar9.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, true);
                pUVar7 = this.CFMPGJDHJFO;
                pUVar9 = pUVar7[uVar6].mLbFail;
                pGVar4 = pUVar9.gameObject;
                bVar2 = false;
            }
            UtilityClass.SetActiveSafe(pGVar4, bVar2);
            uVar6 = (uVar6) + (1);
        } while (true);
    }
}