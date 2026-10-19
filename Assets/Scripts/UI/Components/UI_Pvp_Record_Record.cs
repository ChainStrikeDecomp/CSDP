using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Record_Record : MonoBehaviour
{
    private Info_Prev IMFKMDBPCCF;
    private Info_Prev AACNKLLMOBO;
    private Info_Cur DINGNIONIFG;
    private Info_Cur ACPMBIBAHGA;
    private GameObject KHANLAKGJMP;

    public struct Info_Prev
    {
        public UILabel mLbGrade;
        public UILabel mLbScore;
        public UILabel mLbRank;
    }

    public struct Info_Cur
    {
        public UILabel mLbWin;
        public UILabel mLbLose;
        public UILabel mLbWinPer;
        public UILabel mLbDestroyNexus;
        public UILabel mLbKillEnemy;
        public GameObject mGoThis;
    }

    public void Init()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        GameObject pGVar6;
        Info_Cur UStack_d0;
        Info_Cur UStack_a0;
        Info_Prev UStack_70;
        Info_Prev UStack_58;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Info/Data00/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0020");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        var pUVar5_00 = pTVar1.Find("Scroll View/Info/Data00/Group_Data");
        UStack_58 = this.InitInfo_Prev(pUVar5_00);
        this.IMFKMDBPCCF.mLbRank = UStack_58.mLbRank;
        this.IMFKMDBPCCF.mLbScore = UStack_58.mLbScore;
        this.IMFKMDBPCCF.mLbGrade = UStack_58.mLbGrade;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Info/Data01/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0021");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pUVar5_00 = pTVar1.Find("Scroll View/Info/Data01/Group_Data");
        UStack_70 = this.InitInfo_Prev(pUVar5_00);
        this.AACNKLLMOBO.mLbRank = UStack_70.mLbRank;
        this.AACNKLLMOBO.mLbScore = UStack_70.mLbScore;
        this.AACNKLLMOBO.mLbGrade = UStack_70.mLbGrade;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Info/Data02/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("rankgame_0035");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pUVar5_00 = pTVar1.Find("Scroll View/Info/Data02/Group_Data");
        UStack_a0 = this.InitInfo_Cur(pUVar5_00);
        this.DINGNIONIFG.mGoThis = UStack_a0.mGoThis;
        this.DINGNIONIFG.mLbKillEnemy = UStack_a0.mLbKillEnemy;
        this.DINGNIONIFG.mLbDestroyNexus = UStack_a0.mLbDestroyNexus;
        this.DINGNIONIFG.mLbWinPer = UStack_a0.mLbWinPer;
        this.DINGNIONIFG.mLbLose = UStack_a0.mLbLose;
        this.DINGNIONIFG.mLbWin = UStack_a0.mLbWin;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Info/Data03/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("rankgame_0036");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pUVar5_00 = pTVar1.Find("Scroll View/Info/Data03/Group_Data");
        UStack_d0 = this.InitInfo_Cur(pUVar5_00);
        this.ACPMBIBAHGA.mGoThis = UStack_d0.mGoThis;
        this.ACPMBIBAHGA.mLbKillEnemy = UStack_d0.mLbKillEnemy;
        this.ACPMBIBAHGA.mLbDestroyNexus = UStack_d0.mLbDestroyNexus;
        this.ACPMBIBAHGA.mLbWinPer = UStack_d0.mLbWinPer;
        this.ACPMBIBAHGA.mLbLose = UStack_d0.mLbLose;
        this.ACPMBIBAHGA.mLbWin = UStack_d0.mLbWin;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Info");
        pGVar6 = pTVar1.gameObject;
        this.KHANLAKGJMP = pGVar6;
        return;
    }

    public Info_Cur InitInfo_Cur(Transform NFIPLOKHHHN)
    {
        GameObject pGVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UILabel pUVar4;
        UILabel pUVar5;
        UILabel pUVar6;
        UILabel pUVar7;
        UILabel pUVar8;
        TableManager pTVar9;
        string pSVar10;

        pGVar1 = NFIPLOKHHHN.gameObject;
        pTVar2 = NFIPLOKHHHN.Find("Label3/Label_Data");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Label4/Label_Data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Label5/Label_Data");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Label6/Label_Data");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Label7/Label_Data");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Label3");
        pUVar8 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("rankgame_0037");
        pUVar8.text = pSVar10;
        pTVar2 = NFIPLOKHHHN.Find("Label4");
        pUVar8 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("rankgame_0038");
        pUVar8.text = pSVar10;
        pTVar2 = NFIPLOKHHHN.Find("Label5");
        pUVar8 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("rankgame_0039");
        pUVar8.text = pSVar10;
        pTVar2 = NFIPLOKHHHN.Find("Label6");
        pUVar8 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("rankgame_0040");
        pUVar8.text = pSVar10;
        pTVar2 = NFIPLOKHHHN.Find("Label7");
        pUVar8 = pTVar2.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("rankgame_0041");
        pUVar8.text = pSVar10;
        var __return_storage_ptr__ = new Info_Cur
        {
            mLbWinPer = pUVar5,
            mLbDestroyNexus = pUVar6,
            mLbKillEnemy = pUVar7,
            mLbWin = pUVar3,
            mLbLose = pUVar4,
            mGoThis = pGVar1
        };
        return __return_storage_ptr__;
    }

    public Info_Prev InitInfo_Prev(Transform NFIPLOKHHHN)
    {
        Transform pTVar1;
        UILabel pUVar2;
        UILabel pUVar3;
        UILabel pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;

        pTVar1 = NFIPLOKHHHN.Find("Label_Grade/Label_Data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = NFIPLOKHHHN.Find("Label_Score/Label_Data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar1 = NFIPLOKHHHN.Find("Label_Rank/Label_Data");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar1 = NFIPLOKHHHN.Find("Label_Grade");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("rankgame_0044");
        pUVar5.text = pSVar7;
        pTVar1 = NFIPLOKHHHN.Find("Label_Score");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("rankgame_winpoint");
        pUVar5.text = pSVar7;
        pTVar1 = NFIPLOKHHHN.Find("Label_Rank");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("rankgame_0003");
        pUVar5.text = pSVar7;
        var __return_storage_ptr__ = new Info_Prev
        {
            mLbGrade = pUVar2,
            mLbScore = pUVar3,
            mLbRank = pUVar4
        };
        return __return_storage_ptr__;
    }

    public void SetData()
    {
        PvPManager pPVar1;
        GameObject this_01;
        TotalBattleStatsObj GStack_220;
        Info_Cur UStack_1f0;
        TotalBattleStatsObj GStack_1b8;
        TotalBattleStatsObj GStack_190;
        Info_Cur UStack_160;
        TotalBattleStatsObj GStack_128;
        Info_Prev UStack_100;
        Info_Prev UStack_e0;
        BattleInfo GStack_c8;

        pPVar1 = PvPManager.Instance;
        GStack_c8 = pPVar1.mBattleInfo;
        this_01 = this.KHANLAKGJMP;
        if ((GStack_c8.mTotalBattleStatsObjs) == (null))
        {
            this_01.SetActive(false);
        }
        else
        {
            this_01.SetActive(true);
            pPVar1 = PvPManager.Instance;
            GStack_c8 = pPVar1.mBattleInfo;
            UStack_e0.mLbRank = this.IMFKMDBPCCF.mLbRank;
            UStack_e0.mLbScore = this.IMFKMDBPCCF.mLbScore;
            UStack_e0.mLbGrade = this.IMFKMDBPCCF.mLbGrade;
            this.SetInfo(UStack_e0, GStack_c8.mBattleRankStatsObj.mPrev_score, GStack_c8.mBattleRankStatsObj.mPrev_rank);
            UStack_100.mLbRank = this.AACNKLLMOBO.mLbRank;
            UStack_100.mLbScore = this.AACNKLLMOBO.mLbScore;
            UStack_100.mLbGrade = this.AACNKLLMOBO.mLbGrade;
            this.SetInfo(UStack_100, GStack_c8.mBattleRankStatsObj.mTop_score, GStack_c8.mBattleRankStatsObj.mTop_rank);
            UStack_160.mGoThis = this.DINGNIONIFG.mGoThis;
            UStack_160.mLbKillEnemy = this.DINGNIONIFG.mLbKillEnemy;
            UStack_160.mLbDestroyNexus = this.DINGNIONIFG.mLbDestroyNexus;
            UStack_160.mLbWinPer = this.DINGNIONIFG.mLbWinPer;
            UStack_160.mLbLose = this.DINGNIONIFG.mLbLose;
            UStack_160.mLbWin = this.DINGNIONIFG.mLbWin;
            GStack_128 = this.GetBattleStatsObj(GStack_c8.mTotalBattleStatsObjs, true);
            GStack_190.mArmy_kill_count = GStack_128.mArmy_kill_count;
            GStack_190.mGain_honor_point = GStack_128.mGain_honor_point;
            GStack_190.mWin_count = GStack_128.mWin_count;
            GStack_190.mGain_score = GStack_128.mGain_score;
            GStack_190.mType = GStack_128.mType;
            GStack_190.mStart_score = GStack_128.mStart_score;
            GStack_190.mNexus_lose_count = GStack_128.mNexus_lose_count;
            GStack_190.mEnemy_kill_count = GStack_128.mEnemy_kill_count;
            GStack_190.mLose_count = GStack_128.mLose_count;
            GStack_190.mNexus_win_count = GStack_128.mNexus_win_count;
            this.SetInfo_1(UStack_160, GStack_190);
            UStack_1f0.mGoThis = this.ACPMBIBAHGA.mGoThis;
            UStack_1f0.mLbKillEnemy = this.ACPMBIBAHGA.mLbKillEnemy;
            UStack_1f0.mLbDestroyNexus = this.ACPMBIBAHGA.mLbDestroyNexus;
            UStack_1f0.mLbWinPer = this.ACPMBIBAHGA.mLbWinPer;
            UStack_1f0.mLbLose = this.ACPMBIBAHGA.mLbLose;
            UStack_1f0.mLbWin = this.ACPMBIBAHGA.mLbWin;
            GStack_1b8 = this.GetBattleStatsObj(GStack_c8.mTotalBattleStatsObjs, false);
            GStack_220.mArmy_kill_count = GStack_1b8.mArmy_kill_count;
            GStack_220.mGain_honor_point = GStack_1b8.mGain_honor_point;
            GStack_220.mWin_count = GStack_1b8.mWin_count;
            GStack_220.mGain_score = GStack_1b8.mGain_score;
            GStack_220.mType = GStack_1b8.mType;
            GStack_220.mStart_score = GStack_1b8.mStart_score;
            GStack_220.mNexus_lose_count = GStack_1b8.mNexus_lose_count;
            GStack_220.mEnemy_kill_count = GStack_1b8.mEnemy_kill_count;
            GStack_220.mLose_count = GStack_1b8.mLose_count;
            GStack_220.mNexus_win_count = GStack_1b8.mNexus_win_count;
            this.SetInfo_1(UStack_1f0, GStack_220);
        }
        return;
    }

    public TotalBattleStatsObj GetBattleStatsObj(List<TotalBattleStatsObj> CIBOIPMOLKE, bool APCAODIGGNK)
    {
        int iVar1;
        int index;
        TotalBattleStatsObj GStack_68;
        index = 0;
        do
        {
            iVar1 = CIBOIPMOLKE.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            if (APCAODIGGNK)
            {
                GStack_68 = CIBOIPMOLKE[index];
                if ((GStack_68.mType) == (2))
                {
                    return CIBOIPMOLKE[index];
                }
            }
            else
            {
                GStack_68 = CIBOIPMOLKE[index];
                if ((GStack_68.mType) == (1))
                {
                    return CIBOIPMOLKE[index];
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetInfo_1(Info_Cur PHCIOFDAIAM, TotalBattleStatsObj NCGKPPABCMD)
    {
        string pSVar1;
        UILabel pUVar2;
        UILabel this_00;
        TotalBattleStatsObj GStack_70;

        PHCIOFDAIAM.mGoThis.SetActive(true);
        pUVar2 = PHCIOFDAIAM.mLbWin;
        pSVar1 = Inlined.FUN_024e6208(NCGKPPABCMD.mWin_count, "N0");
        pUVar2.text = pSVar1;
        pUVar2 = PHCIOFDAIAM.mLbLose;
        pSVar1 = Inlined.FUN_024e6208(NCGKPPABCMD.mLose_count, "N0");
        pUVar2.text = pSVar1;
        GStack_70.mArmy_kill_count = NCGKPPABCMD.mArmy_kill_count;
        GStack_70.mGain_honor_point = NCGKPPABCMD.mGain_honor_point;
        this_00 = PHCIOFDAIAM.mLbWinPer;
        GStack_70.mNexus_lose_count = NCGKPPABCMD.mNexus_lose_count;
        GStack_70.mEnemy_kill_count = NCGKPPABCMD.mEnemy_kill_count;
        GStack_70.mLose_count = NCGKPPABCMD.mLose_count;
        GStack_70.mNexus_win_count = NCGKPPABCMD.mNexus_win_count;
        GStack_70.mWin_count = NCGKPPABCMD.mWin_count;
        GStack_70.mGain_score = NCGKPPABCMD.mGain_score;
        GStack_70.mType = NCGKPPABCMD.mType;
        GStack_70.mStart_score = NCGKPPABCMD.mStart_score;
        pSVar1 = this.GetWinningRate(GStack_70);
        this_00.text = pSVar1;
        pUVar2 = PHCIOFDAIAM.mLbDestroyNexus;
        pSVar1 = Inlined.FUN_024e6208(NCGKPPABCMD.mNexus_win_count, "N0");
        pUVar2.text = pSVar1;
        pUVar2 = PHCIOFDAIAM.mLbKillEnemy;
        pSVar1 = Inlined.FUN_024e6208(NCGKPPABCMD.mEnemy_kill_count, "N0");
        pUVar2.text = pSVar1;
        return;
    }

    public String GetWinningRate(TotalBattleStatsObj NCGKPPABCMD)
    {
        string pSVar1;
        float fVar2;
        float fStack_24;

        pSVar1 = "0%";
        if ((NCGKPPABCMD.mWin_count) != (0))
        {
            fVar2 = NCGKPPABCMD.mWin_count;
            fStack_24 = ((fVar2) / ((fVar2) + (NCGKPPABCMD.mLose_count))) * (100.0f);
            pSVar1 = UtilityClass.StrFormat("{0:F1}%", fStack_24);
        }
        return pSVar1;
    }

    public void SetInfo(Info_Prev PHCIOFDAIAM, int GAKNNNIAMLB, int EFJNFCBLEFK)
    {
        TableManager pTVar1;
        string pSVar2;
        UILabel pUVar3;
        PvpGrade GStack_60;
        int iStack_38;
        int iStack_34;

        iStack_38 = EFJNFCBLEFK;
        iStack_34 = GAKNNNIAMLB;
        pTVar1 = TableManager.Instance;
        GStack_60 = pTVar1.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, GAKNNNIAMLB);
        pUVar3 = PHCIOFDAIAM.mLbGrade;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(GStack_60.mDescription);
        pUVar3.text = pSVar2;
        pUVar3 = PHCIOFDAIAM.mLbScore;
        pSVar2 = Inlined.FUN_024e6208(iStack_34, "N0");
        pUVar3.text = pSVar2;
        pUVar3 = PHCIOFDAIAM.mLbRank;
        pSVar2 = Inlined.FUN_024e6208(iStack_38, "N0");
        pUVar3.text = pSVar2;
        return;
    }
}