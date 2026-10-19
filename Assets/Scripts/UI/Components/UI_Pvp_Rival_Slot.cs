using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Pvp_Rival_Slot : MonoBehaviour
{
    private UILabel LJGPIBIDCMC;
    private UILabel BJNDBCKDEMC;
    private UILabel NFCBCMGMBLC;
    private UI_PortraitInfo[] CIOICHDIEAK;
    private UIButton JHENLFLHMDE;
    private UILabel FOFNOFCGMGF;
    private GameDefine.StageStr BMLIHKIJGII;

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameObject this_00;
        UI_PortraitInfo pUVar3;
        UIButton pUVar6;
        TableManager pTVar7;
        string pSVar8;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar9;
        UI_PortraitInfo[] pUVar10;
        int uStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Reward/Reward1/Label_Point");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BJNDBCKDEMC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Reward/Reward2/Label_Point");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.NFCBCMGMBLC = pUVar2;
        uVar9 = 0;
        while (true)
        {
            if ((this.CIOICHDIEAK.Length) <= (uVar9))
            {
                break;
            }
            pUVar10 = this.CIOICHDIEAK;
            pTVar1 = this.transform;
            uStack_64 = uVar9;
            pSVar8 = UtilityClass.StrFormat("Group_Character/{0}", uStack_64);
            pTVar1 = pTVar1.Find(pSVar8);
            this_00 = pTVar1.gameObject;
            pUVar3 = this_00.AddComponent<UI_PortraitInfo>();
            pUVar10[uVar9] = pUVar3;
            pUVar10 = this.CIOICHDIEAK;
            pUVar10[uVar9].Init();
            uVar9 = (uVar9) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Btn_Fight");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.JHENLFLHMDE = pUVar6;
        GKMEFHBPPKM = pUVar6.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            GameInfo pGVar1;
            TableManager this_00;
            PvPManager this_01;
            UIManager this_02;
            StageStr GStack_340;
            ChapterStr GStack_150;
            ChapterStr GStack_c8;

            pGVar1 = GameInfo.Instance;
            this_00 = TableManager.Instance;
            GStack_c8 = this_00.GetChapter_1(this.BMLIHKIJGII.mChapter_id);
            GStack_150 = GStack_c8;
            pGVar1.CurrentChapter = GStack_150;
            pGVar1 = GameInfo.Instance;
            var auStack_248 = this.BMLIHKIJGII;
            GStack_340 = auStack_248;
            pGVar1.CurrentStage = GStack_340;
            this_01 = PvPManager.Instance;
            this_01.mPvpState = EPVP_STATE.NORMAL;
            this_02 = UIManager.Instance;
            var _ = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Pvp) as UI_Ready_Pvp;
            return;
        });
        pTVar1 = this.JHENLFLHMDE.transform;
        pTVar1 = pTVar1.Find("Label_Fight");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("rankgame_battle");
        pUVar2.text = pSVar8;
        pTVar1 = this.transform;
        if ((pTVar1) != (null))
        {
            pTVar1 = pTVar1.Find("Group_Btn/Btn_Cooltime/Label_Cooltime");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.FOFNOFCGMGF = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Btn/Btn_Cooltime/Label_Text");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            if ((pTVar7) != (null))
            {
                pSVar8 = pTVar7.GetDescription("rankgame_riv03");
                if ((pUVar2) != (null))
                {
                    pUVar2.text = pSVar8;
                    return;
                }
            }
        }
    }

    public void Update()
    {
        StageStr GStack_118;

        GStack_118 = this.BMLIHKIJGII;
        this.SetCoolTime(GStack_118);
        return;
    }

    public UI_Pvp_Rival_Slot()
    {
        UI_PortraitInfo[] pUVar1;

        pUVar1 = new UI_PortraitInfo[4];
        this.CIOICHDIEAK = pUVar1;
        return;
    }

    public void SetCoolTime(StageStr KGLIBNHAPHA)
    {
        long PNPKHMBMAOD;
        bool bVar2;
        GameInfo this_00;
        TableManager this_01;
        DateTime t1;
        DateTime t2;
        Transform pTVar3;
        GameObject pGVar4;
        string LNENGBAHBKI;
        UILabel this_02;
        double dVar6;
        GameTableDataStr GVar7;
        TimeSpan TStack_38;

        this_00 = GameInfo.Instance;
        var iStack_78 = this_00.GetStageInProgress(KGLIBNHAPHA.mID);
        this_01 = TableManager.Instance;
        GVar7 = this_01.GetGameInfo(0x31128, KGLIBNHAPHA.mID);
        PNPKHMBMAOD = (iStack_78.mEndTime) + (GVar7.mValue01);
        t1 = ServerTimeInfo.TempGetServerTime();
        t2 = ServerTimeInfo.TempTimestampToDateTime(PNPKHMBMAOD);
        bVar2 = t1 < t2;
        pTVar3 = this.FOFNOFCGMGF.transform;
        pTVar3 = pTVar3.parent;
        pGVar4 = pTVar3.gameObject;
        if (bVar2)
        {
            UtilityClass.SetActiveSafe(pGVar4, true);
            pGVar4 = this.JHENLFLHMDE.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            TStack_38 = ServerTimeInfo.TempGetRemainTimeSpan(PNPKHMBMAOD);
            this_02 = this.FOFNOFCGMGF;
            dVar6 = Inlined.FUN_00fafc6c(TStack_38);
            var iStack_78_00 = (int)dVar6;
            var uStack_7c = Inlined.FUN_00fafbc0(TStack_38);
            var uStack_80 = Inlined.FUN_00fafc08(TStack_38);
            LNENGBAHBKI = UtilityClass.StrFormat_2("{0}:{1:D2}:{2:D2}", iStack_78_00, uStack_7c, uStack_80);
            this_02.text = LNENGBAHBKI;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = this.JHENLFLHMDE.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
        }
        return;
    }

    public void SetData(StageStr KGLIBNHAPHA)
    {
        bool bVar2;
        int iVar3;
        Transform pTVar4;
        UIButton this_01;
        GameObject BGPFPBHEKJL;
        GameInfo this_03;
        TableManager this_04;
        List<EventDelegate> GKMEFHBPPKM;
        PlacementTableStr GVar6;
        StageStr GStack_528;
        StageStr GStack_430;
        StageStr GStack_338;

        var auStack_148 = KGLIBNHAPHA;
        var stage = KGLIBNHAPHA;
        var ppMVar1 = stage;
        this.BMLIHKIJGII = ppMVar1;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Dimmed");
        this_01 = pTVar4.GetComponent<UIButton>();
        GKMEFHBPPKM = this_01.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            StageStr GStack_210;

            var auStack_118 = stage;
            GStack_210 = auStack_118;
            this.ClickDimmed(GStack_210);
            return;
        });
        BGPFPBHEKJL = this_01.gameObject;
        this_03 = GameInfo.Instance;
        bVar2 = this_03.IsClearedStage(stage.mOpen_condition, true);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar2);
        this_04 = TableManager.Instance;
        var auStack_240 = ppMVar1;
        iVar3 = stage.mRoundTableIDList.Count;
        GStack_338 = auStack_240;
        GVar6 = this_04.GetPlacementTable(GStack_338, (iVar3) - 1);
        this.SetName(GVar6.mCharacterPlacementList);
        this.SetPortraits(GVar6.mCharacterPlacementList);
        GStack_430 = ppMVar1;
        this.SetReward(GStack_430);
        GStack_528 = ppMVar1;
        this.SetCoolTime(GStack_528);
        return;
    }

    public void SetName(List<CharacterPlacementTableStr> PKAFNDKDBJE)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        UILabel this_00;
        int index;
        int iVar4;
        int iStack_1bc;
        CharacterPlacementTableStr GStack_1b8;

        index = 0;
        do
        {
            iVar1 = PKAFNDKDBJE.Count;
            if ((iVar1) <= (index))
            {
                iVar1 = 0;
                iVar4 = 0;
                pTVar2 = TableManager.Instance;
                var GStack_1b8_00 = pTVar2.GetCharacterTable(iVar1);
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("battleready0021");
                iStack_1bc = iVar4;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_1bc);
                this_00 = this.LJGPIBIDCMC;
                pSVar3 = UtilityClass.StrFormat_1("{0} {1}", pSVar3, GStack_1b8_00.mCharNameStr);
                this_00.text = pSVar3;
                return;
            }
            GStack_1b8 = PKAFNDKDBJE[index];
            if ((GStack_1b8.mIsActiveLeaderSkill) != (false))
            {
                GStack_1b8 = PKAFNDKDBJE[index];
                iVar1 = GStack_1b8.mCharacterTableID;
                iVar4 = GStack_1b8.mLevel;
                pTVar2 = TableManager.Instance;
                var GStack_1b8_00 = pTVar2.GetCharacterTable(iVar1);
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("battleready0021");
                iStack_1bc = iVar4;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_1bc);
                this_00 = this.LJGPIBIDCMC;
                pSVar3 = UtilityClass.StrFormat_1("{0} {1}", pSVar3, GStack_1b8_00.mCharNameStr);
                this_00.text = pSVar3;
                return;
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetPortraits(List<CharacterPlacementTableStr> PKAFNDKDBJE)
    {
        int iVar1;
        GameObject pGVar3;
        TableManager this_00;
        int uVar4;
        UI_PortraitInfo[] pUVar5;
        UI_PortraitInfo this_01;
        int iVar6;

        uVar4 = 0;
        while (true)
        {
            if ((this.CIOICHDIEAK.Length) <= (uVar4))
            {
                break;
            }
            pUVar5 = this.CIOICHDIEAK;
            pGVar3 = pUVar5[uVar4].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar4 = (uVar4) + (1);
        }
        iVar6 = 0;
        uVar4 = 0;
        do
        {
            iVar1 = PKAFNDKDBJE.Count;
            if ((iVar1) <= (iVar6))
            {
                return;
            }
            var GStack_290 = PKAFNDKDBJE[uVar4];
            if ((GStack_290.mPartyTypeEnum) == EPARTY_TYPE.ENEMY)
            {
                pUVar5 = this.CIOICHDIEAK;
                pGVar3 = pUVar5[uVar4].gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                this_00 = TableManager.Instance;
                GStack_290 = PKAFNDKDBJE[uVar4];
                var GStack_348 = this_00.GetCharacterTable(GStack_290.mCharacterTableID);
                var auStack_118 = GStack_348;
                pUVar5 = this.CIOICHDIEAK;
                this_01 = pUVar5[uVar4];
                var auStack_400 = auStack_118;
                var GStack_578 = PKAFNDKDBJE[uVar4];
                iVar1 = GStack_578.mLevel;
                var GStack_658 = auStack_400;
                this_01.SetData_1(GStack_658, EPARTY_TYPE.ENEMY, iVar1, new());
                uVar4 = (uVar4) + (1);
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public void SetReward(StageStr KGLIBNHAPHA)
    {
        TableManager pTVar1;
        List<RewardTableStr> pLVar2;
        string pSVar3;
        UILabel pUVar4;

        pUVar4 = this.BJNDBCKDEMC;
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetRewardTable(KGLIBNHAPHA.mAdditional_reward_1);
        var auStack_a8 = pLVar2[0];
        var uStack_80 = auStack_a8;
        pSVar3 = Inlined.FUN_024e6208(uStack_80.mReward_value, "N0");
        pUVar4.text = pSVar3;
        pUVar4 = this.NFCBCMGMBLC;
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetRewardTable(KGLIBNHAPHA.mWin_elyon);
        var auStack_d0 = pLVar2[0];
        uStack_80 = auStack_d0;
        pSVar3 = Inlined.FUN_024e6208(uStack_80.mReward_value, "N0");
        pUVar4.text = pSVar3;
        return;
    }

    public void ClickDimmed(StageStr KGLIBNHAPHA)
    {
        TableManager pTVar1;
        TableManager this_00;
        string pSVar2;
        CommonMessageBox this_01;
        ChapterStr GStack_1c0;
        StageStr GStack_138;
        int iStack_34;

        pTVar1 = TableManager.Instance;
        this_00 = TableManager.Instance;
        GStack_138 = this_00.GetStage_1(KGLIBNHAPHA.mOpen_condition);
        GStack_1c0 = pTVar1.GetChapter_1(GStack_138.mChapter_id);
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("rankgame_riv07");
        iStack_34 = GStack_1c0.mChapter_button;
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_34);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowOk(pSVar2, string.Empty, string.Empty, null);
        return;
    }

}