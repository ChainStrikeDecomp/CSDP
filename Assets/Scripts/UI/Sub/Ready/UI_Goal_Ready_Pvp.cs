using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Goal_Ready_Pvp : BaseSubUI
{
    private Data[] DHCIFAOFEFL;

    public enum eTYPE
    {
        DEFAULT = 0,
        GUILD = 1,
        WORLDBOSS = 2,
        WORLDBOSS_ATTACK = 3,
        ONLYONEATTACKRANGE = 4
    }

    public struct Data
    {
        public UILabel mLbIng;
        public UILabel mLbClear;
        public UILabel mLbFail;
        public GameObject mGo;
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Init(UI_Goal_Ready_Pvp.eTYPE EODEHPPLFGM)
    {
        Vector3 value;
        Vector3 value_00;
        int iVar1;
        Data[] pUVar2;
        Transform pTVar3;
        string pSVar4;
        GameObject pGVar5;
        UILabel pUVar6;
        UIWidget pUVar7;
        Transform pTVar8;
        TableManager pTVar9;
        UITable[] pUVar10;
        WorldBossAttackManager pWVar12;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        string pSVar16;
        string ELOCFOGNIBA;
        UITable pUVar17;
        int uVar18;
        int fVar19;
        Vector3 VVar20;
        Vector3 VVar21;

        pUVar2 = new Data[2];
        this.DHCIFAOFEFL = pUVar2;
        fVar19 = 0;
        while (true)
        {
            if ((pUVar2.Length) <= (fVar19))
            {
                break;
            }
            pUVar2 = this.DHCIFAOFEFL;
            pTVar3 = this.transform;
            pSVar4 = UtilityClass.StrFormat("Parent/Grid/Goal/Goal{0}", fVar19);
            pTVar3 = pTVar3.Find(pSVar4);
            pGVar5 = pTVar3.gameObject;
            pUVar2[fVar19].mGo = pGVar5;
            pUVar2 = this.DHCIFAOFEFL;
            pGVar5 = pUVar2[fVar19].mGo;
            pTVar3 = pGVar5.transform;
            pTVar3 = pTVar3.Find("Ing");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            pUVar2[fVar19].mLbIng = pUVar6;
            pUVar2 = this.DHCIFAOFEFL;
            pGVar5 = pUVar2[fVar19].mGo;
            pTVar3 = pGVar5.transform;
            pTVar3 = pTVar3.Find("Clear");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            pUVar2[fVar19].mLbClear = pUVar6;
            pUVar2 = this.DHCIFAOFEFL;
            pGVar5 = pUVar2[fVar19].mGo;
            pTVar3 = pGVar5.transform;
            pTVar3 = pTVar3.Find("Fail");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            pUVar2[fVar19].mLbFail = pUVar6;
            pUVar2 = this.DHCIFAOFEFL;
            fVar19 = (fVar19) + (1);
        }
        switch (EODEHPPLFGM)
        {
            case eTYPE.DEFAULT:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Parent/Grid/Goal/Label_Goal");
                pUVar6 = pTVar3.GetComponent<UILabel>();
                pTVar9 = TableManager.Instance;
                pSVar4 = pTVar9.GetDescription("battleresult_0025");
                pUVar6.text = pSVar4;
                this.Refresh(false);
                pUVar10 = this.GetComponentsInChildren<UITable>();
                uVar18 = 0;
                while (true)
                {
                    if ((pUVar10.Length) <= (uVar18))
                    {
                        return;
                    }
                    pUVar17 = pUVar10[uVar18];
                    if ((pUVar17) == (null))
                    {
                        break;
                    }
                    pUVar17.Reposition();
                    uVar18 = (uVar18) + (1);
                }
                return;
            case eTYPE.GUILD:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Parent");
                pUVar7 = pTVar3.GetComponent<UIWidget>();
                pUVar7.enabled = false;
                pTVar3 = this.transform;
                pTVar8 = this.transform;
                VVar20 = pTVar8.localPosition;
                pTVar8 = this.transform;
                VVar21 = pTVar8.localPosition;
                var auStack_c0 = new Vector3(VVar20.x, 60.0f, VVar21.z);
                value = auStack_c0;
                pTVar3.localPosition = value;
                uVar18 = 0;
                while (true)
                {
                    pUVar2 = this.DHCIFAOFEFL;
                    if ((pUVar2.Length) <= (uVar18))
                    {
                        break;
                    }
                    pGVar5 = pUVar2[uVar18].mGo;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    uVar18 = (uVar18) + (1);
                }
                break;
            case eTYPE.WORLDBOSS:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Parent");
                pUVar7 = pTVar3.GetComponent<UIWidget>();
                pUVar7.enabled = false;
                pTVar3 = this.transform;
                pTVar8 = this.transform;
                VVar20 = pTVar8.localPosition;
                pTVar8 = this.transform;
                VVar21 = pTVar8.localPosition;
                auStack_c0 = new(VVar20.x, 60.0f, VVar21.z);
                value_00 = auStack_c0;
                pTVar3.localPosition = value_00;
                uVar18 = 0;
                while (true)
                {
                    pUVar2 = this.DHCIFAOFEFL;
                    if ((pUVar2.Length) <= (uVar18))
                    {
                        break;
                    }
                    pGVar5 = pUVar2[uVar18].mGo;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    uVar18 = (uVar18) + (1);
                }
                break;
            case eTYPE.WORLDBOSS_ATTACK:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Parent");
                pUVar7 = pTVar3.GetComponent<UIWidget>();
                pUVar7.enabled = false;
                pTVar3 = this.transform;
                pTVar8 = this.transform;
                VVar20 = pTVar8.localPosition;
                pTVar8 = this.transform;
                VVar21 = pTVar8.localPosition;
                auStack_c0 = new(VVar20.x, 60.0f, VVar21.z);
                VVar21 = auStack_c0;
                pTVar3.localPosition = VVar21;
                uVar18 = 0;
                while (true)
                {
                    pUVar2 = this.DHCIFAOFEFL;
                    if ((pUVar2.Length) <= (uVar18))
                    {
                        break;
                    }
                    pGVar5 = pUVar2[uVar18].mGo;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    uVar18 = (uVar18) + (1);
                }
                pGVar5 = pUVar2[0].mGo;
                UtilityClass.SetActiveSafe(pGVar5, true);
                pUVar2 = this.DHCIFAOFEFL;
                UtilityClass.SetActiveSafe(pUVar2[1].mGo, true);
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Parent/Grid/Goal/Label_Goal");
                pUVar6 = pTVar3.GetComponent<UILabel>();
                pTVar9 = TableManager.Instance;
                pSVar4 = pTVar9.GetDescription("guild_default_05");
                pUVar6.text = pSVar4;
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[0].mLbIng;
                pTVar9 = TableManager.Instance;
                pSVar4 = pTVar9.GetDescription("guild_notice_06_2");
                pUVar6.text = pSVar4;
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[0].mLbIng;
                pGVar5 = pUVar6.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, true);
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[0].mLbClear;
                pGVar5 = pUVar6.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[0].mLbFail;
                pGVar5 = pUVar6.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pWVar12 = WorldBossAttackManager.Instance;
                var auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                iVar1 = auStack_c0_00.mBanInfoList.Count;
                switch (iVar1)
                {
                    case 1:
                        pUVar2 = this.DHCIFAOFEFL;
                        pUVar6 = pUVar2[1].mLbIng;
                        pTVar9 = TableManager.Instance;
                        pSVar4 = pTVar9.GetDescription("worldboss_attack_0014_1");
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[0];
                        pSVar13 = pTVar9.GetCharacterName(iVar1);
                        pSVar4 = UtilityClass.StrFormat(pSVar4, pSVar13);
                        break;
                    case 2:
                        pUVar2 = this.DHCIFAOFEFL;
                        pUVar6 = pUVar2[1].mLbIng;
                        pTVar9 = TableManager.Instance;
                        pSVar4 = pTVar9.GetDescription("worldboss_attack_0014_2");
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[0];
                        pSVar13 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[1];
                        pSVar14 = pTVar9.GetCharacterName(iVar1);
                        pSVar4 = UtilityClass.StrFormat_1(pSVar4, pSVar13, pSVar14);
                        break;
                    case 3:
                        pUVar2 = this.DHCIFAOFEFL;
                        pUVar6 = pUVar2[1].mLbIng;
                        pTVar9 = TableManager.Instance;
                        pSVar4 = pTVar9.GetDescription("worldboss_attack_0014_3");
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[0];
                        pSVar13 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[1];
                        pSVar14 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[2];
                        pSVar15 = pTVar9.GetCharacterName(iVar1);
                        pSVar4 = UtilityClass.StrFormat_2(pSVar4, pSVar13, pSVar14, pSVar15);
                        break;
                    case 4:
                        pUVar2 = this.DHCIFAOFEFL;
                        pUVar6 = pUVar2[1].mLbIng;
                        pTVar9 = TableManager.Instance;
                        pSVar4 = pTVar9.GetDescription("worldboss_attack_0014_4");
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[0];
                        pSVar13 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[1];
                        pSVar14 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[2];
                        pSVar15 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[3];
                        pSVar16 = pTVar9.GetCharacterName(iVar1);
                        pSVar4 = UtilityClass.StrFormat_3(pSVar4, pSVar13, pSVar14, pSVar15, pSVar16);
                        break;
                    case 5:
                        pUVar2 = this.DHCIFAOFEFL;
                        pUVar6 = pUVar2[1].mLbIng;
                        pTVar9 = TableManager.Instance;
                        pSVar4 = pTVar9.GetDescription("worldboss_attack_0014_5");
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[0];
                        pSVar13 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[1];
                        pSVar14 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[2];
                        pSVar15 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[3];
                        pSVar16 = pTVar9.GetCharacterName(iVar1);
                        pTVar9 = TableManager.Instance;
                        pWVar12 = WorldBossAttackManager.Instance;
                        auStack_c0_00 = pWVar12.mWorldBossAttackSeasonObj;
                        iVar1 = auStack_c0_00.mBanInfoList[4];
                        ELOCFOGNIBA = pTVar9.GetCharacterName(iVar1);
                        pSVar4 = UtilityClass.StrFormat_4(pSVar4, pSVar13, pSVar14, pSVar15, pSVar16, ELOCFOGNIBA);
                        break;
                    default:
                        goto code_r0x01d91f58;
                }
                pUVar6.text = pSVar4;
            code_r0x01d91f58:
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[1].mLbIng;
                pGVar5 = pUVar6.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, true);
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[1].mLbClear;
                pGVar5 = pUVar6.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pUVar2 = this.DHCIFAOFEFL;
                pUVar6 = pUVar2[1].mLbFail;
                pGVar5 = pUVar6.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pUVar10 = this.GetComponentsInChildren<UITable>();
                uVar18 = 0;
                while (true)
                {
                    if ((pUVar10.Length) <= (uVar18))
                    {
                        return;
                    }
                    pUVar17 = pUVar10[uVar18];
                    if ((pUVar17) == (null))
                    {
                        break;
                    }
                    pUVar17.Reposition();
                    uVar18 = (uVar18) + (1);
                }
                return;
            case eTYPE.ONLYONEATTACKRANGE:
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Parent");
                pUVar7 = pTVar3.GetComponent<UIWidget>();
                pUVar7.enabled = false;
                pTVar3 = this.transform;
                pTVar8 = this.transform;
                VVar20 = pTVar8.localPosition;
                pTVar8 = this.transform;
                VVar21 = pTVar8.localPosition;
                auStack_c0 = new(VVar20.x, 60.0f, VVar21.z);
                VVar20 = auStack_c0;
                pTVar3.localPosition = VVar20;
                uVar18 = 0;
                while (true)
                {
                    pUVar2 = this.DHCIFAOFEFL;
                    if ((pUVar2.Length) <= (uVar18))
                    {
                        break;
                    }
                    pGVar5 = pUVar2[uVar18].mGo;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                    uVar18 = (uVar18) + (1);
                }
                break;
            default:
                pUVar10 = this.GetComponentsInChildren<UITable>();
                uVar18 = 0;
                while (true)
                {
                    if ((pUVar10.Length) <= (uVar18))
                    {
                        return;
                    }
                    pUVar17 = pUVar10[uVar18];
                    if ((pUVar17) == (null))
                    {
                        break;
                    }
                    pUVar17.Reposition();
                    uVar18 = (uVar18) + (1);
                }
                return;
        }
        pGVar5 = pUVar2[0].mGo;
        UtilityClass.SetActiveSafe(pGVar5, true);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Parent/Grid/Goal/Label_Goal");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("guild_default_05");
        pUVar6.text = pSVar4;
        pUVar2 = this.DHCIFAOFEFL;
        pUVar6 = pUVar2[0].mLbIng;
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("guild_notice_06");
        pUVar6.text = pSVar4;
        pUVar2 = this.DHCIFAOFEFL;
        pUVar6 = pUVar2[0].mLbIng;
        pGVar5 = pUVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        pUVar2 = this.DHCIFAOFEFL;
        pUVar6 = pUVar2[0].mLbClear;
        pGVar5 = pUVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pUVar2 = this.DHCIFAOFEFL;
        pUVar6 = pUVar2[0].mLbFail;
        pGVar5 = pUVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pUVar10 = this.GetComponentsInChildren<UITable>();
        uVar18 = 0;
        while (true)
        {
            if ((pUVar10.Length) <= (uVar18))
            {
                return;
            }
            pUVar17 = pUVar10[uVar18];
            if ((pUVar17) == (null))
            {
                break;
            }
            pUVar17.Reposition();
            uVar18 = (uVar18) + (1);
        }
        return;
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