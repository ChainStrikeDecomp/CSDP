using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_WorldBoss : BaseMainUI
{
    private GameDefine.ChapterStr[] NFJCHGNGFIG;
    private UITable EPPLFKHBPAM;
    private UILabel LJGPIBIDCMC;
    private UILabel DFFBJPFIEDJ;
    private GameObject BBMIHHJDODE;
    private GameObject IDLGIIEICNJ;
    private GameObject IDCMOFOBGNC;
    private GameObject NELPNOHAGDB;
    private UILabel GIPNFBDPHPB;
    private UIButton LGNHBDBIEDH;
    private UIButton INEBNLGMOMC;
    private int LEBLAOKLPNN;
    private TweenAlpha ONDIAOJGJCL;
    private UIButton NMDGLPBHGNO;
    private UIToggle[] ICNCMHHMFJL;
    private Vector3 NKLGBADOLOA;
    private float AJKMBFNHHBM;
    private readonly float HHFGJCLDPBG;
    private readonly float FFKCOBDDLAM;
    private DamageInfo HHNFDHHAPCE;
    private DamageInfo MNOIPMCIMNI;
    private Dictionary<int, UI_WorldBoss_BossObject> EJPEPHCPHIE;

    public enum eTYPE
    {
        BOSS = 0,
        SEASON = 1
    }

    public struct DamageInfo
    {
        public UISprite mSpRank;
        public UILabel mLbRank;
        public UISprite mSpGrade;
        public UILabel mLbDamage;
        public eTYPE mType;
    }

    public void Init(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar2;
        int iVar3;
        UIManager pUVar4;
        UI_TopInfo this_00;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        WorldBossManager pWVar6;
        TableManager pTVar7;
        ChapterStr[] pGVar8;
        Transform pTVar9;
        UITable this_01;
        UILabel pUVar10;
        GameObject pGVar11;
        string pSVar12;
        TweenAlpha this_02;
        IEnumerator routine;
        GameInfo pGVar14;
        UPSceneManager pUVar15;
        UI_Ready_WorldBoss this_04;
        WorldBossManager pAVar20;
        WorldBossManager.WorldBossMain WStack_190;

        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pWVar6 = WorldBossManager.Instance;
        pWVar6.ParseWorldBossMain(KPKFOPLHEJN);
        pTVar7 = TableManager.Instance;
        pGVar8 = pTVar7.GetChapters(ChapterType.World_Boss);
        this.NFJCHGNGFIG = pGVar8;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_HighDepth/UI_WorldBoss_Title/Table");
        this_01 = pTVar9.GetComponent<UITable>();
        this.EPPLFKHBPAM = this_01;
        pTVar9 = this_01.transform;
        pTVar9 = pTVar9.Find("Label_Name");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar10;
        pTVar9 = this.EPPLFKHBPAM.transform;
        pTVar9 = pTVar9.Find("Label_RemainTime");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar10;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_MiddleDepth/Locked");
        pGVar11 = pTVar9.gameObject;
        this.BBMIHHJDODE = pGVar11;
        pGVar11 = pGVar11.gameObject;
        pGVar11.SetActive(false);
        pTVar9 = this.BBMIHHJDODE.transform;
        pTVar9 = pTVar9.Find("UI_WorldBoss_Label_Record");
        pGVar11 = pTVar9.gameObject;
        this.IDLGIIEICNJ = pGVar11;
        pUVar10 = pGVar11.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar12 = pTVar7.GetDescription("worldboss048");
        pUVar10.text = pSVar12;
        pTVar9 = this.BBMIHHJDODE.transform;
        pTVar9 = pTVar9.Find("Label_Remain_Time");
        pGVar11 = pTVar9.gameObject;
        this.IDCMOFOBGNC = pGVar11;
        pUVar10 = pGVar11.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar12 = pTVar7.GetDescription("guild_main_12");
        pUVar10.text = pSVar12;
        pTVar9 = this.IDCMOFOBGNC.transform;
        pTVar9 = pTVar9.Find("Label_RemainTime");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        this.GIPNFBDPHPB = pUVar10;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Dimmed");
        this_02 = pTVar9.GetComponent<TweenAlpha>();
        this.ONDIAOJGJCL = this_02;
        pGVar11 = this_02.gameObject;
        pGVar11.SetActive(false);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Group_Top/Label_Title");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        var pMVar13 = pTVar7.GetDescription("worldboss001");
        pUVar10.text = pMVar13;
        this.InitButtons();
        this.InitRank();
        this.InitChat();
        iVar3 = this.GetChapterIndex();
        this.LEBLAOKLPNN = iVar3;
        pMVar13 = null;
        this.SetInfo(false);
        routine = this.CheckTime();
        this.StartCoroutine(routine);
        var pUStack_110 = this.MNOIPMCIMNI;
        pWVar6 = WorldBossManager.Instance;
        WStack_190 = pWVar6.mWorldBossMain;
        var this_03 = WorldBossManager.Instance;
        var auStack_210 = this_03.mWorldBossMain;
        var auStack_240 = pUStack_110;
        this.SetRank(auStack_240, WStack_190.mMy_info.mSeason_record.mRank, auStack_210.mMy_info.mSeason_record.mSeason_damage, eTYPE.SEASON);
        pGVar14 = GameInfo.Instance;
        bVar2 = pGVar14.NeedOpenReady;
        if (bVar2)
        {
            pWVar6 = WorldBossManager.Instance;
            WStack_190 = pWVar6.mWorldBossMain;
            if ((WStack_190.mSeason_info.mCurrent_step) != WorldBossManager.eSTATE.SEASON_POST)
            {
                pWVar6 = WorldBossManager.Instance;
                WStack_190 = pWVar6.mWorldBossMain;
                if ((WStack_190.mSeason_info.mCurrent_step) != (0))
                {
                    pGVar14 = GameInfo.Instance;
                    pGVar14.NeedOpenReady = false;
                    pUVar15 = UPSceneManager.Instance;
                    pUVar15.EndFade(null, 0.5f);
                    pUVar4 = UIManager.Instance;
                    this_04 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Ready_WorldBoss) as UI_Ready_WorldBoss;
                    this_04.Init(UI_Ready_WorldBoss.eTYPE.WORLD_BOSS);
                    goto LAB_01cda6c8;
                }
            }
        }
        pUVar15 = UPSceneManager.Instance;
        pUVar15.EndFade(null, 0.5f);
    LAB_01cda6c8:
        pWVar6 = WorldBossManager.Instance;
        WStack_190 = pWVar6.mWorldBossMain;
        var auStack_e0 = WStack_190;
        var uVar18 = auStack_e0.mSeason_result.Equals(new WorldBossManager.WorldBossMain.Season_Result());
        if (!uVar18)
        {
            pUVar4 = UIManager.Instance;
            pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Worldboss_Season_End);
        }
        SoundHelper.Play("bgm_worldboss_ready", 0.0f);
        pAVar20 = WorldBossManager.Instance;
        if ((pAVar20.mVisit) != false)
        {
            pUVar4 = UIManager.Instance;
            pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_RankPopup);
        }
        return;
    }

    private void SetInfo(bool v)
    {
        throw new NotImplementedException();
    }

    private int GetChapterIndex()
    {
        throw new NotImplementedException();
    }

    private void InitChat()
    {
        throw new NotImplementedException();
    }

    private void InitRank()
    {
        throw new NotImplementedException();
    }

    private void InitButtons()
    {
        throw new NotImplementedException();
    }

    public UI_WorldBoss()
    {
        Dictionary<int, UI_WorldBoss_BossObject> this_00;

        this.HHFGJCLDPBG = 0.6f;
        this.FFKCOBDDLAM = 180.0f;
        this_00 = new();
        this.EJPEPHCPHIE = this_00;
        return;
    }

    public IEnumerator CheckTime()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        WorldBossManager pWVar2;
        DateTime DVar3;
        DateTime DVar4;
        TableManager pTVar5;
        string pSVar6;
        string pSVar10;
        string pSVar11;
        string BCAGOMIEDPN;
        WaitForSeconds this_00;
        UILabel this_01;
        UI_WorldBoss pUVar12;
        double dVar13;
        WorldBossManager.WorldBossMain WStack_e8;
        TimeSpan TStack_68;
        TimeSpan TStack_58;

        while (true)
        {
            if ((1) < (DKPPOLODFOJ))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            pUVar12 = this;
            pWVar2 = WorldBossManager.Instance;
            WStack_e8 = pWVar2.mWorldBossMain;
            if (WStack_e8.mSeason_info.mCurrent_step == WorldBossManager.eSTATE.CLOSING || WStack_e8.mSeason_info.mCurrent_step == WorldBossManager.eSTATE.SEASON_PRE)
            {
                pWVar2 = WorldBossManager.Instance;
                WStack_e8 = pWVar2.mWorldBossMain;
                DVar3 = ServerTimeInfo.GetTimeStamp(WStack_e8.mSeason_info.mNext_step_time, true);
                DVar4 = ServerTimeInfo.GetServerCurrentTime(true);
                TStack_68 = DVar3 - DVar4;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("expedition_0017");
                dVar13 = TStack_68.Ticks;
                this_01 = pUVar12.GIPNFBDPHPB;
                int uStack_e8;
                int uStack_ec;
                int uStack_f0;
                if ((dVar13) <= (0.0))
                {
                    uStack_e8 = 0;
                    uStack_ec = 0;
                    uStack_f0 = 0;
                }
                else
                {
                    uStack_e8 = Inlined.FUN_00fafb78(TStack_68);
                    uStack_ec = Inlined.FUN_00fafbc0(TStack_68);
                    uStack_f0 = Inlined.FUN_00fafc08(TStack_68);
                }
                pSVar6 = UtilityClass.StrFormat_2(pSVar6, uStack_e8, uStack_ec, uStack_f0);
            }
            else
            {
                if ((WStack_e8.mSeason_info.mCurrent_step) != WorldBossManager.eSTATE.SEASON)
                {
                    if ((WStack_e8.mSeason_info.mCurrent_step) != WorldBossManager.eSTATE.SEASON_POST)
                    {
                        this_00 = new(1.0f);
                        HNDLHAEMIJF = this_00;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    pWVar2 = WorldBossManager.Instance;
                    WStack_e8 = pWVar2.mWorldBossMain;
                    DVar3 = ServerTimeInfo.GetTimeStamp(WStack_e8.mSeason_info.mNext_step_time, true);
                    DVar4 = ServerTimeInfo.GetServerCurrentTime(true);
                    TStack_68 = DVar3 - DVar4;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("expedition_0017");
                    dVar13 = TStack_68.Ticks;
                    this_01 = pUVar12.GIPNFBDPHPB;
                    int uStack_e8_00;
                    int uStack_ec_00;
                    int uStack_f0_00;
                    if ((dVar13) <= (0.0))
                    {
                        uStack_e8_00 = 0;
                        uStack_ec_00 = 0;
                        uStack_f0_00 = 0;
                    }
                    else
                    {
                        uStack_e8_00 = Inlined.FUN_00fafb78(TStack_68);
                        uStack_ec_00 = Inlined.FUN_00fafbc0(TStack_68);
                        uStack_f0_00 = Inlined.FUN_00fafc08(TStack_68);
                    }
                    pSVar6 = UtilityClass.StrFormat_2(pSVar6, uStack_e8_00, uStack_ec_00, uStack_f0_00);
                }
                else
                {
                    pWVar2 = WorldBossManager.Instance;
                    WStack_e8 = pWVar2.mWorldBossMain;
                    DVar3 = ServerTimeInfo.GetTimeStamp(WStack_e8.mSeason_info.mNext_step_time, true);
                    DVar4 = ServerTimeInfo.GetServerCurrentTime(true);
                    TStack_58 = DVar3 - DVar4;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("common0043");
                    pTVar5 = TableManager.Instance;
                    pSVar10 = pTVar5.GetDescription("common0044");
                    pTVar5 = TableManager.Instance;
                    pSVar11 = pTVar5.GetDescription("common0045");
                    pTVar5 = TableManager.Instance;
                    BCAGOMIEDPN = pTVar5.GetDescription("common0046");
                    dVar13 = TStack_58.Ticks;
                    int uStack_e8;
                    int uStack_ec;
                    int uStack_f0;
                    if ((dVar13) <= (0.0))
                    {
                        this_01 = pUVar12.DFFBJPFIEDJ;
                        uStack_e8 = 0;
                        uStack_ec = 0;
                        uStack_f0 = 0;
                        pSVar6 = pSVar10;
                        pSVar10 = pSVar11;
                    }
                    else
                    {
                        iVar1 = Inlined.FUN_00fafb4c(TStack_58);
                        this_01 = pUVar12.DFFBJPFIEDJ;
                        if ((iVar1) < (1))
                        {
                            uStack_e8 = Inlined.FUN_00fafb78(TStack_58);
                            uStack_ec = Inlined.FUN_00fafbc0(TStack_58);
                            uStack_f0 = Inlined.FUN_00fafc08(TStack_58);
                            pSVar6 = pSVar10;
                            pSVar10 = pSVar11;
                        }
                        else
                        {
                            uStack_e8 = Inlined.FUN_00fafb4c(TStack_58);
                            uStack_ec = Inlined.FUN_00fafb78(TStack_58);
                            uStack_f0 = Inlined.FUN_00fafbc0(TStack_58);
                            BCAGOMIEDPN = pSVar11;
                        }
                    }
                    pSVar6 = UtilityClass.StrFormat_5("{0}{3} {1}{4} {2}{5}", uStack_e8, uStack_ec, uStack_f0, pSVar6, pSVar10, BCAGOMIEDPN);
                }
            }
            this_01.text = pSVar6;
            this_00 = new(1.0f);
            HNDLHAEMIJF = this_00;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void SetRank(DamageInfo GJLKJCLADJF, int EFJNFCBLEFK, long OHHLEPDKMCN, UI_WorldBoss.eTYPE EODEHPPLFGM)
    {
        long OHHLEPDKMCN_00;
        string pSVar1;
        GameObject pGVar2;
        string ppSVar3;
        UISprite pUVar4;
        UILabel pUVar5;
        long iStack_48;
        int iStack_34;

        iStack_48 = OHHLEPDKMCN;
        iStack_34 = EFJNFCBLEFK;
        pUVar5 = GJLKJCLADJF.mLbDamage;
        pSVar1 = Inlined.FUN_024e6d34(iStack_48, "N0");
        pUVar5.text = pSVar1;
        if ((EFJNFCBLEFK) == (3))
        {
            pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
            pGVar2.SetActive(true);
            pUVar4 = GJLKJCLADJF.mSpRank;
            ppSVar3 = "ui_guild_rank_icon03";
        }
        else if (EFJNFCBLEFK == 2)
        {
            pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
            pGVar2.SetActive(true);
            pUVar4 = GJLKJCLADJF.mSpRank;
            ppSVar3 = "ui_guild_rank_icon02";
        }
        else
        {
            if ((EFJNFCBLEFK) != (1))
            {
                pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
                pGVar2.SetActive(true);
                pUVar5 = GJLKJCLADJF.mLbRank;
                pSVar1 = "-";
                if ((iStack_34) != (0))
                {
                    pSVar1 = Inlined.FUN_024e61d4(iStack_34);
                }
                pUVar5.text = pSVar1;
                pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
                pGVar2.SetActive(false);
                OHHLEPDKMCN_00 = iStack_48;
                if ((EODEHPPLFGM) == (eTYPE.SEASON))
                {
                    pUVar4 = GJLKJCLADJF.mSpGrade;
                    UIUtilityClass.SetWorldBossGrade_Season(pUVar4, null, OHHLEPDKMCN_00);
                }
                else if (EODEHPPLFGM == eTYPE.BOSS)
                {
                    pUVar4 = GJLKJCLADJF.mSpGrade;
                    UIUtilityClass.SetWorldBossGrade_Boss(pUVar4, null, OHHLEPDKMCN_00);
                }
                return;
            }
            pGVar2 = GJLKJCLADJF.mLbRank.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = GJLKJCLADJF.mSpRank.gameObject;
            pGVar2.SetActive(true);
            pUVar4 = GJLKJCLADJF.mSpRank;
            ppSVar3 = "ui_guild_rank_icon01";
        }
        pUVar4.spriteName = ppSVar3;
        OHHLEPDKMCN_00 = iStack_48;
        if ((EODEHPPLFGM) == (eTYPE.SEASON))
        {
            pUVar4 = GJLKJCLADJF.mSpGrade;
            UIUtilityClass.SetWorldBossGrade_Season(pUVar4, null, OHHLEPDKMCN_00);
        }
        else if (EODEHPPLFGM == eTYPE.BOSS)
        {
            pUVar4 = GJLKJCLADJF.mSpGrade;
            UIUtilityClass.SetWorldBossGrade_Boss(pUVar4, null, OHHLEPDKMCN_00);
        }
        return;
    }
}