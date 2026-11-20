using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TerrainUtils;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static WorldBossManager;
using static WorldBossManager.WorldBossMain.My_Info;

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

    public void SetInfo(bool APGGLDHPPLL)
    {
        GameInfo pGVar1;
        TableManager this_00;
        GameInfo this_01;
        List<StageStr> this_02;
        GameObject this_04;
        UIManager this_05;
        Transform pTVar4;
        StageStr LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;
        List<EventDelegate> pLVar7;
        ChapterStr[] pGVar8;
        StageStr GStack_3d8;
        StageStr GStack_2e0;
        ChapterStr GStack_1e8;
        ChapterStr GStack_160;

        pGVar1 = GameInfo.Instance;
        pGVar8 = this.NFJCHGNGFIG;
        var auStack_d8 = pGVar8[LEBLAOKLPNN];
        GStack_160 = auStack_d8;
        pGVar1.CurrentChapter = GStack_160;
        pGVar1 = GameInfo.Instance;
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_1e8 = this_01.CurrentChapter;
        this_02 = this_00.GetStageList(GStack_1e8.mID);
        GStack_2e0 = this_02[0];
        GStack_3d8 = GStack_2e0;
        LNENGBAHBKI = GStack_3d8;
        pGVar1.CurrentStage = LNENGBAHBKI;
        if (APGGLDHPPLL)
        {
            SoundHelper.Play("se_ui_worldboss_select", 0.0f);
            var didCallback = false;
            this_04 = this.ONDIAOJGJCL.gameObject;
            this_04.SetActive(true);
            this_05 = UIManager.Instance;
            this_05.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            pLVar7 = this.ONDIAOJGJCL.onFinished;
            EventDelegate.Set(pLVar7, () =>
            {
                UIManager this_00;
                TweenAlpha pTVar1;
                List<EventDelegate> this_01;

                if ((didCallback) != (false))
                {
                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    if ((didCallback) != (false))
                    {
                        return;
                    }
                }
                didCallback = true;
                this.ShowBoss();
                pTVar1 = this.ONDIAOJGJCL;
                this_01 = pTVar1.onFinished;
                this_01.Clear();
                pTVar1 = this.ONDIAOJGJCL;
                pTVar1.PlayReverse();
                return;
            });
            this.ONDIAOJGJCL.PlayForward();
        }
        else
        {
            this.ShowBoss();
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_MiddleDepth/SlideBase");
        var pUVar5 = pTVar4.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar5.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            bool bVar1;
            Vector3 AOBHAHKJLNJ;

            bVar1 = UtilityClass.GetMouseButtonDown();
            if (bVar1)
            {
                AOBHAHKJLNJ = UtilityClass.GetMousePosition();
                this.OnInputDown(AOBHAHKJLNJ);
                return;
            }
            return;
        });
        GKMEFHBPPKM = pUVar5.onDrag;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            Vector3 AOBHAHKJLNJ;

            bVar1 = UtilityClass.GetMouseButton();
            if (bVar1)
            {
                AOBHAHKJLNJ = UtilityClass.GetMousePosition();
                this.OnInput(AOBHAHKJLNJ);
                return;
            }
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_HighDepth/UI_WorldBoss_Btn_Help");
        var pUVar5_00 = pTVar4.GetComponent<UIButton>();
        pLVar7 = pUVar5_00.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x28c58, false, null);
            return;
        });
        return;
    }

    public int GetChapterIndex()
    {
        int iVar1;
        List<int> this_00;
        bool bVar2;
        int iVar3;
        GameInfo this_01;
        WorldBossManager pWVar4;
        TableManager this_02;
        List<StageStr> this_03;
        int uVar6;
        ChapterStr[] pGVar7;
        StageStr GStack_1d8;
        WorldBossManager.WorldBossMain WStack_e0;

        uVar6 = 0;
        while (true)
        {
            if ((this.NFJCHGNGFIG.Length) <= (uVar6))
            {
                break;
            }
            pGVar7 = this.NFJCHGNGFIG;
            iVar1 = pGVar7[uVar6].mID;
            this_01 = GameInfo.Instance;
            var GStack_1d8_00 = this_01.CurrentChapter;
            if ((iVar1) == (GStack_1d8_00.mID))
            {
                return uVar6;
            }
            uVar6 = (uVar6) + (1);
        }
        pWVar4 = WorldBossManager.Instance;
        var GStack_1d8_01 = pWVar4.mWorldBossMain;
        iVar3 = GStack_1d8_01.mSeason_info.mBoss_id.Count;
        if ((0) < (iVar3))
        {
            uVar6 = 0;
            while (true)
            {
                if ((this.NFJCHGNGFIG.Length) <= (uVar6))
                {
                    break;
                }
                pWVar4 = WorldBossManager.Instance;
                WStack_e0 = pWVar4.mWorldBossMain;
                this_00 = WStack_e0.mSeason_info.mBoss_id;
                this_02 = TableManager.Instance;
                pGVar7 = this.NFJCHGNGFIG;
                this_03 = this_02.GetStageList(pGVar7[uVar6].mID);
                GStack_1d8 = this_03[0];
                bVar2 = this_00.Contains(GStack_1d8.mID);
                if (bVar2)
                {
                    return uVar6;
                }
                uVar6 = (uVar6) + (1);
            }
        }
        return 0;
    }

    public void InitChat()
    {
        Transform pTVar2;
        UIManager this_01;
        UI_ChatBar this_02;
        GameObject pGVar3;
        SubscribeWhisperBadge this_03;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_HighDepth/Btn_chat");
        var this_00 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = this_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = this_00.transform;
        this_02.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pTVar2 = this_00.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Background/Badge");
            if ((pTVar2) != (null))
            {
                pGVar3 = pTVar2.gameObject;
                this.NELPNOHAGDB = pGVar3;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this.NELPNOHAGDB;
                this_03 = new(pGVar3);
                this.mIWhisper = this_03;
                return;
            }
        }
    }

    public void InitRank()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UISprite pUVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Label_Damage_Best");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss003");
        pUVar2.text = pSVar4;
        this.HHNFDHHAPCE.mType = 0;
        this.HHNFDHHAPCE.mLbDamage = null;
        this.HHNFDHHAPCE.mSpGrade = null;
        this.HHNFDHHAPCE.mLbRank = null;
        this.HHNFDHHAPCE.mSpRank = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Group_Rank/Icon_Rank");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.HHNFDHHAPCE.mSpRank = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Group_Rank/Label_Rank");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HHNFDHHAPCE.mLbRank = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Icon_Grade");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.HHNFDHHAPCE.mSpGrade = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Best/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HHNFDHHAPCE.mLbDamage = pUVar2;
        this.HHNFDHHAPCE.mType = 0;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Label_Damage_Total");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("worldboss004");
        pUVar2.text = pSVar4;
        this.MNOIPMCIMNI.mType = 0;
        this.MNOIPMCIMNI.mLbRank = null;
        this.MNOIPMCIMNI.mSpRank = null;
        this.MNOIPMCIMNI.mLbDamage = null;
        this.MNOIPMCIMNI.mSpGrade = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Group_Rank/Icon_Rank");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.MNOIPMCIMNI.mSpRank = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Group_Rank/Label_Rank");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MNOIPMCIMNI.mLbRank = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Icon_Grade");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.MNOIPMCIMNI.mSpGrade = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_HighDepth/UI_Record_Damage_Total/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MNOIPMCIMNI.mLbDamage = pUVar2;
        this.MNOIPMCIMNI.mType = eTYPE.SEASON;
        return;
    }

    public void InitButtons()
    {
        bool bVar2;
        Transform pTVar3;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        UIButton pUVar9;
        UIToggle[] pUVar10;
        UIToggle pUVar11;
        GameObject pGVar14;
        WorldBossManager this_01;
        List<EventDelegate> pLVar16;
        ChapterStr[] pGVar18;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Top/Btn_Back");
        var pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar16 = pUVar4.onClick;
        EventDelegate.Set(pLVar16, this.ClickBack);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_BossInfo");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_BossInfo");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss002");
        pUVar6.text = pSVar8;
        pLVar16 = pUVar4.onClick;
        EventDelegate.Set(pLVar16, () =>
        {
            TableManager this_00;
            GameInfo this_01;
            UIManager this_02;
            UI_Popup_EnemyInfo this_03;
            PlacementTableStr GVar4;
            CharacterPlacementTableStr GStack_510;
            CharacterPlacementTableStr GStack_398;
            StageStr GStack_220;
            StageStr GStack_128;

            this_00 = TableManager.Instance;
            this_01 = GameInfo.Instance;
            GStack_128 = this_01.CurrentStage;
            GStack_220 = GStack_128;
            GVar4 = this_00.GetPlacementTable(GStack_220, 0);
            this_02 = UIManager.Instance;
            this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Popup_EnemyInfo) as UI_Popup_EnemyInfo;
            GStack_398 = GVar4.mCharacterPlacementList[0];
            GStack_510 = GStack_398;
            this_03.Init(GStack_510, true);
            return;
        });
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_Tactics");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Tactics");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("cronous_tower_txt_05");
        pUVar6.text = pSVar8;
        pLVar16 = pUVar4.onClick;
        EventDelegate.Set(pLVar16, () =>
        {
            UIManager this_00;
            UI_WorldBoss_TacticsInfoPopup this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_TacticsInfoPopup) as UI_WorldBoss_TacticsInfoPopup;
            this_01.Set(ChapterType.World_Boss);
            return;
        });
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_Reward");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Reward");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("cronous_tower_txt_06");
        pUVar6.text = pSVar8;
        pLVar16 = pUVar4.onClick;
        EventDelegate.Set(pLVar16, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_RewardPopup);
            return;
        });
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_Ranking");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("UI_WorldBoss_Label_Ranking");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss006");
        pUVar6.text = pSVar8;
        if ((pUVar4) != (null))
        {
            pLVar16 = pUVar4.onClick;
            EventDelegate.Set(pLVar16, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_RankPopup);
                return;
            });
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_Record");
            pUVar4 = pTVar3.GetComponent<UIButton>();
            pTVar3 = pUVar4.transform;
            pTVar3 = pTVar3.Find("UI_WorldBoss_Label_Record");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("rankgame_0004");
            pUVar6.text = pSVar8;
            pLVar16 = pUVar4.onClick;
            EventDelegate.Set(pLVar16, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_RecordPopup);
                return;
            });
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_Shop");
            pUVar4 = pTVar3.GetComponent<UIButton>();
            pTVar3 = pUVar4.transform;
            pTVar3 = pTVar3.Find("UI_WorldBoss_Label_Shop");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("shop0076");
            pUVar6.text = pSVar8;
            if ((pUVar4) != (null))
            {
                pLVar16 = pUVar4.onClick;
                EventDelegate.Set(pLVar16, () =>
                {
                    UPSceneManager this_00;

                    this_00 = UPSceneManager.Instance;
                    this_00.BeginFade(() =>
                    {
                        UIManager this_00;
                        UI_Shop_Honor this_01;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
                        this_01.Set(UI_Shop_Honor.eTYPE.WORLD_BOSS, null);
                        return;
                    }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                    return;
                });
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Group_MiddleDepth/UI_WorldBoss_Btn_Start");
                pUVar9 = pTVar3.GetComponent<UIButton>();
                this.NMDGLPBHGNO = pUVar9;
                pLVar16 = pUVar9.onClick;
                EventDelegate.Set(pLVar16, () =>
                {
                    bool bVar3;
                    WorldBossManager pWVar4;
                    UIManager this_00;
                    UI_Ready_WorldBoss this_01;
                    ChapterStr[] pGVar8;

                    pWVar4 = WorldBossManager.Instance;
                    pGVar8 = this.NFJCHGNGFIG;
                    bVar3 = pWVar4.IsOpened(pGVar8[this.LEBLAOKLPNN].mID);
                    if (!(bVar3))
                    {
                        pWVar4 = WorldBossManager.Instance;
                        pWVar4.ShowNonSeason();
                        return;
                    }
                    pWVar4 = WorldBossManager.Instance;
                    bVar3 = pWVar4.IsEnoughGoods();
                    if (!(bVar3))
                    {
                        pWVar4 = WorldBossManager.Instance;
                        pWVar4.ShowNotEnoughPopup(() =>
                        {
                            UIManager this_00;
                            UI_TopInfo this_01;
                            eGOODS[] MKIHBKGJBNC;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                            MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                            if ((MKIHBKGJBNC.Length) != (0))
                            {
                                MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY;
                                this_01.ShowOtherType(MKIHBKGJBNC);
                                return;
                            }
                        });
                        return;
                    }
                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_WorldBoss) as UI_Ready_WorldBoss;
                    this_01.Init(UI_Ready_WorldBoss.eTYPE.WORLD_BOSS);
                    return;
                });
                pTVar3 = this.NMDGLPBHGNO.transform;
                pTVar3 = pTVar3.Find("Label_Start");
                pUVar6 = pTVar3.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                if ((pTVar7) != (null))
                {
                    pSVar8 = pTVar7.GetDescription("equip_dungeon_txt_05");
                    pUVar6.text = pSVar8;
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_MiddleDepth/UI_WorldBoss_Btn_Arrow1");
                    pUVar9 = pTVar3.GetComponent<UIButton>();
                    this.LGNHBDBIEDH = pUVar9;
                    pLVar16 = pUVar9.onClick;
                    EventDelegate.Set(pLVar16, () =>
                    {
                        if ((0) < (this.LEBLAOKLPNN))
                        {
                            this.LEBLAOKLPNN = (this.LEBLAOKLPNN) + (-(1));
                            this.SetInfo(true);
                            return;
                        }
                        return;
                    });
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find("Group_MiddleDepth/UI_WorldBoss_Btn_Arrow2");
                    pUVar9 = pTVar3.GetComponent<UIButton>();
                    this.INEBNLGMOMC = pUVar9;
                    pLVar16 = pUVar9.onClick;
                    EventDelegate.Set(pLVar16, () =>
                    {
                        if ((this.LEBLAOKLPNN) < ((this.NFJCHGNGFIG.Length) + (-(1))))
                        {
                            this.LEBLAOKLPNN = (this.LEBLAOKLPNN) + (1);
                            this.SetInfo(true);
                            return;
                        }
                        return;
                    });
                    pUVar10 = new UIToggle[3];
                    this.ICNCMHHMFJL = pUVar10;
                    var uVar19 = 0;
                    while (true)
                    {
                        pTVar3 = this.transform;
                        var uVar1 = (uVar19) + (1);
                        var uStack_64 = uVar1;
                        pSVar8 = UtilityClass.StrFormat("Group_HighDepth/UI_WorldBoss_Navigation/UI_WorldBoss_Navi_Btn{0}", uStack_64);
                        pTVar3 = pTVar3.Find(pSVar8);
                        pUVar4 = pTVar3.GetComponent<UIButton>();
                        var index = uVar19;
                        pLVar16 = pUVar4.onClick;
                        EventDelegate.Set(pLVar16, () =>
                        {
                            this.LEBLAOKLPNN = index;
                            this.SetInfo(true);
                            return;
                        });
                        pUVar10 = this.ICNCMHHMFJL;
                        pUVar11 = pUVar4.GetComponent<UIToggle>();
                        pUVar10[uVar19] = pUVar11;
                        pTVar3 = pUVar4.transform;
                        pTVar3 = pTVar3.Find("Background/Lock");
                        pGVar14 = pTVar3.gameObject;
                        this_01 = WorldBossManager.Instance;
                        pGVar18 = this.NFJCHGNGFIG;
                        if ((this_01) == (null))
                        {
                            break;
                        }
                        bVar2 = this_01.IsOpened(pGVar18[uVar19].mID);
                        pGVar14.SetActive(!bVar2);
                        uVar19 = uVar1;
                        if ((uVar1) == (3))
                        {
                            pTVar3 = this.transform;
                            pTVar3 = pTVar3.Find("Group_HighDepth/UI_WorldBoss_Btn_Pratice");
                            pUVar4 = pTVar3.GetComponent<UIButton>();
                            pGVar14 = pUVar4.gameObject;
                            if ((pGVar14) != (null))
                            {
                                pGVar14.SetActive(false);
                                return;
                            }
                        }
                    }
                }
            }
        }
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
                DVar3 = ServerTimeInfo.TempTimestampToDateTime(WStack_e8.mSeason_info.mNext_step_time);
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
                    DVar3 = ServerTimeInfo.TempTimestampToDateTime(WStack_e8.mSeason_info.mNext_step_time);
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
                    DVar3 = ServerTimeInfo.TempTimestampToDateTime(WStack_e8.mSeason_info.mNext_step_time);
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

    public void ClickBack()
    {
        ChatManager this_00;
        UIManager this_01;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        this_01 = UIManager.Instance;
        this_01.GoPrevMainUI();
        return;
    }

    public void ShowBoss()
    {
        int key;
        bool bVar1;
        GameObject pGVar3;
        UPResourceManager this_01;
        Transform this_04;
        Transform value;
        UI_WorldBoss_BossObject this_06;
        GameInfo this_07;
        WorldBossManager this_09;
        UITable pUVar6;
        int iVar7;
        UILabel this_10;
        UIToggle[] pUVar8;
        ChapterStr[] pGVar9;
        DamageInfo UStack_1c0;

        var pDStack_178 = this.EJPEPHCPHIE.GetEnumerator();
        var pDStack_70 = pDStack_178;
        var uVar2 = pDStack_70.MoveNext();
        while (uVar2)
        {
            var auVar10 = pDStack_70.Current;
            var auStack_80 = auVar10;
            var this_00 = auStack_80.Value;
            pGVar3 = this_00.gameObject;
            pGVar3.SetActive(false);
            uVar2 = pDStack_70.MoveNext();
        }
        pGVar9 = this.NFJCHGNGFIG;
        bVar1 = this.EJPEPHCPHIE.ContainsKey(pGVar9[this.LEBLAOKLPNN].mID);
        if (!(bVar1))
        {
            this_01 = UPResourceManager.Instance;
            pGVar9 = this.NFJCHGNGFIG;
            var this_02 = this_01.LoadResource<GameObject>(pGVar9[this.LEBLAOKLPNN].mMapResourceName, null, -(1), null, UPSoundManager.Type.None);
            var this_03 = this_02.AddComponent<UI_WorldBoss_BossObject>();
            this_04 = this_03.transform;
            value = this.transform;
            this_04.parent = value;
            pGVar9 = this.NFJCHGNGFIG;
            this.EJPEPHCPHIE.Add(pGVar9[this.LEBLAOKLPNN].mID, this_03);
        }
        pGVar9 = this.NFJCHGNGFIG;
        var this_05 = this.EJPEPHCPHIE[pGVar9[this.LEBLAOKLPNN].mID];
        pGVar3 = this_05.gameObject;
        pGVar3.SetActive(true);
        pGVar9 = this.NFJCHGNGFIG;
        key = pGVar9[this.LEBLAOKLPNN].mID;
        this_06 = this.EJPEPHCPHIE[key];
        this_06.Show();
        this_10 = this.LJGPIBIDCMC;
        this_07 = GameInfo.Instance;
        var pDStack_178_00 = this_07.CurrentStage;
        this_10.text = pDStack_178_00.mStage_NameStr;
        this.SetLockType();
        var WStack_190 = this.GetCurBossRecord(0);
        UStack_1c0 = this.HHNFDHHAPCE;
        this.SetRank(UStack_1c0, WStack_190.mRank, WStack_190.mBest_damage, eTYPE.BOSS);
        pUVar8 = this.ICNCMHHMFJL;
        pUVar8[this.LEBLAOKLPNN].value = true;
        pGVar3 = this.LGNHBDBIEDH.gameObject;
        pGVar3.SetActive(true);
        pGVar3 = this.INEBNLGMOMC.gameObject;
        pGVar3.SetActive(true);
        iVar7 = this.LEBLAOKLPNN;
        if ((iVar7) == (0))
        {
            pGVar3 = this.LGNHBDBIEDH.gameObject;
            pGVar3.SetActive(false);
            iVar7 = this.LEBLAOKLPNN;
        }
        if ((iVar7) == ((this.NFJCHGNGFIG.Length) + (-(1))))
        {
            pGVar3 = this.INEBNLGMOMC.gameObject;
            pGVar3.SetActive(false);
        }
        pGVar3 = this.DFFBJPFIEDJ.gameObject;
        this_09 = WorldBossManager.Instance;
        pGVar9 = this.NFJCHGNGFIG;
        bVar1 = this_09.IsOpened(pGVar9[this.LEBLAOKLPNN].mID);
        pGVar3.SetActive(bVar1);
        pUVar6 = this.EPPLFKHBPAM;
        pUVar6.Reposition();
        return;
    }

    public Boss_Record GetCurBossRecord(int IDMNGAEOCBB)
    {
        WorldBossManager this_00;
        WorldBossMain WStack_b0;

        this_00 = WorldBossManager.Instance;
        WStack_b0 = this_00.mWorldBossMain;
        return WStack_b0.mMy_info.mBoss_record.Find((Boss_Record LGMPNDOONNL) =>
        {
            int iVar1;
            TableManager this_00;
            List<StageStr> this_01;
            ChapterStr[] pGVar3;
            StageStr GStack_138;

            iVar1 = LGMPNDOONNL.mBoss_id;
            this_00 = TableManager.Instance;
            pGVar3 = this.NFJCHGNGFIG;
            this_01 = this_00.GetStageList(pGVar3[this.LEBLAOKLPNN].mID);
            GStack_138 = this_01[0];
            return (iVar1) == (GStack_138.mID);
        });
    }

    public void OnInput(Vector3 AOBHAHKJLNJ)
    {
        bool bVar1;
        UPTutorialManager this_00;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;
        float fVar3;
        float fVar4;
        Vector3 VVar5;
        float fStack_24;

        fStack_24 = AOBHAHKJLNJ.magnitude;
        bVar1 = Inlined.CompareFloat(fStack_24, 0.0f);
        if (bVar1)
        {
            return;
        }
        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            return;
        }
        fVar4 = this.HHFGJCLDPBG;
        fVar3 = Time.realtimeSinceStartup;
        if ((fVar4) < ((fVar3) - (this.AJKMBFNHHBM)))
        {
            return;
        }
        fVar3 = (AOBHAHKJLNJ.x) - (this.NKLGBADOLOA.x);
        if ((Mathf.Abs(fVar3)) <= (this.FFKCOBDDLAM))
        {
            return;
        }
        if ((fVar3) <= (0.0))
        {
            if ((0.0) <= (fVar3))
            {
                VVar5 = Vector3.zero;
                this.NKLGBADOLOA.x = VVar5.x;
                this.NKLGBADOLOA.y = VVar5.y;
                this.NKLGBADOLOA.z = VVar5.z;
                return;
            }
            pUVar2 = this.INEBNLGMOMC;
        }
        else
        {
            pUVar2 = this.LGNHBDBIEDH;
        }
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Execute(GKMEFHBPPKM);
        VVar5 = Vector3.zero;
        this.NKLGBADOLOA.x = VVar5.x;
        this.NKLGBADOLOA.y = VVar5.y;
        this.NKLGBADOLOA.z = VVar5.z;
        return;
    }

    public void OnInputDown(Vector3 AOBHAHKJLNJ)
    {
        bool bVar1;
        UPTutorialManager pUVar2;
        float fVar3;

        pUVar2 = UPTutorialManager.Instance;
        if ((pUVar2) != (null))
        {
            bVar1 = pUVar2.IsRunning;
            if (bVar1)
            {
                pUVar2 = UPTutorialManager.Instance;
                bVar1 = pUVar2.HasTarget;
                if (!(bVar1))
                {
                    return;
                }
            }
            this.NKLGBADOLOA.x = AOBHAHKJLNJ.x;
            this.NKLGBADOLOA.y = AOBHAHKJLNJ.y;
            this.NKLGBADOLOA.z = AOBHAHKJLNJ.z;
            fVar3 = Time.realtimeSinceStartup;
            this.AJKMBFNHHBM = fVar3;
            return;
        }
    }

    public void SetLockType()
    {
        bool bVar1;
        WorldBossManager pWVar2;
        GameObject pGVar4;
        ChapterStr[] pGVar5;
        WorldBossMain WStack_c0;

        pWVar2 = WorldBossManager.Instance;
        WStack_c0 = pWVar2.mWorldBossMain;
        pGVar4 = this.BBMIHHJDODE;
        if ((WStack_c0.mSeason_info.mCurrent_step) == eSTATE.SEASON)
        {
            pWVar2 = WorldBossManager.Instance;
            pGVar5 = this.NFJCHGNGFIG;
            bVar1 = pWVar2.IsOpened(pGVar5[this.LEBLAOKLPNN].mID);
            pGVar4.SetActive(!bVar1);
            pGVar4 = this.NMDGLPBHGNO.gameObject;
            pWVar2 = WorldBossManager.Instance;
            pGVar5 = this.NFJCHGNGFIG;
            bVar1 = pWVar2.IsOpened(pGVar5[this.LEBLAOKLPNN].mID);
            pGVar4.SetActive(bVar1);
            this.IDLGIIEICNJ.SetActive(true);
            pGVar4 = this.IDCMOFOBGNC;
            bVar1 = false;
        }
        else
        {
            pGVar4.SetActive(true);
            pGVar4 = this.NMDGLPBHGNO.gameObject;
            pGVar4.SetActive(false);
            this.IDLGIIEICNJ.SetActive(false);
            pGVar4 = this.IDCMOFOBGNC;
            bVar1 = true;
        }
        pGVar4.SetActive(bVar1);
        return;
    }
}