using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

public class UI_Dungeon_Event : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private Slot PLNGGHCJKIK;
    private Slot NHBOPMLKLEH;
    private GameObject NELPNOHAGDB;

    public class EnterCount_Event : EnterCount
    {
        public override void Awake()
        {
            Transform pTVar1;
            GameObject pGVar2;
            Transform pTVar3;
            UILabel pUVar4;
            UIButton pUVar5;
            UIButtonScale pUVar6;
            TableManager this_00;
            string LNENGBAHBKI;

            pTVar1 = this.transform;
            pGVar2 = this.gameObject;
            this.mGo = pGVar2;
            pTVar3 = pTVar1.Find("UI_Dungeon_Event_Group_EntranceCount_Label_Title");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this.mLbEnter = pUVar4;
            pTVar3 = pTVar1.Find("UI_Dungeon_Event_Group_EntranceCount_Label_Count");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this.mLbNum = pUVar4;
            pTVar3 = pTVar1.Find("UI_Dungeon_Event_Enter_Count_Btn_Add");
            pUVar5 = pTVar3.GetComponent<UIButton>();
            this.mBtAdd = pUVar5;
            pTVar1 = pTVar1.Find("UI_Dungeon_Event_Enter_Count_Btn_Add/Dim");
            pGVar2 = pTVar1.gameObject;
            this.mGoDim = pGVar2;
            pUVar6 = this.mBtAdd.GetComponent<UIButtonScale>();
            this.mButtonScale = pUVar6;
            pUVar4 = this.mLbEnter;
            this_00 = TableManager.Instance;
            LNENGBAHBKI = this_00.GetDescription("awaken_dungeon_txt_04");
            pUVar4.text = LNENGBAHBKI;
            return;
        }
    }

    public class Slot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private GameObject NPCOFAKAPFG;
        private GameObject BGMKCAHLFKD;
        private UIButton FCIMOFOGEMI;
        private EnterCount_Event KEJHEEBNHIM;
        private GameObject BALMJGLIKLB;

        public void Awake()
        {
            Transform pTVar1;
            GameObject pGVar2;
            UIButton pUVar3;
            EnterCount_Event pUVar4;
            UILabel this_00;
            TableManager this_01;
            string LNENGBAHBKI;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Open");
            pGVar2 = pTVar1.gameObject;
            this.NPCOFAKAPFG = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Locked");
            pGVar2 = pTVar1.gameObject;
            this.BGMKCAHLFKD = pGVar2;
            pUVar3 = this.JJMOAMBLDHO.GetComponent<UIButton>();
            this.FCIMOFOGEMI = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.parent;
            pTVar1 = pTVar1.Find("Bg/Group_EntranceCount");
            pGVar2 = pTVar1.gameObject;
            pUVar4 = pGVar2.AddComponent<EnterCount_Event>();
            this.KEJHEEBNHIM = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Open/Group_Fx");
            pGVar2 = pTVar1.gameObject;
            this.BALMJGLIKLB = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Open/Bar/UI_Dungeon_Event_Label_Open");
            this_00 = pTVar1.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("equip_dungeon_txt_05");
            this_00.text = LNENGBAHBKI;
            return;
        }

        public bool Set(ChapterStr PGMCCKBHNJN, Action HPKAGJKGDMC)
        {
            int iVar1;
            bool bVar4;
            System.DayOfWeek NDHDPAFBIAI;
            bool uVar5;
            TableManager pTVar6;
            UserInfo this_02;
            Transform pTVar11;
            UILabel pUVar12;
            string LNENGBAHBKI;
            bool LNENGBAHBKI_00;
            List<InnerDungeonLimitTalbeStr> this_03;
            string ppSVar14;
            int HNBCIIJEDDE;
            GameObject pGVar15;
            UIButton pUVar16;
            List<EventDelegate> GKMEFHBPPKM;
            EnterCount_Event x;
            EnterCount this_04;
            DungeonLimitTalbeStr GVar18;
            InnerDungeonLimitTalbeStr GStack_e8;
            SeasonalScheduleTable GStack_d0;

            var action = HPKAGJKGDMC;
            var DStack_68 = ServerTimeInfo.GetServerCurrentTime(true);
            pTVar6 = TableManager.Instance;
            iVar1 = PGMCCKBHNJN.mSeasonal_schedule;
            NDHDPAFBIAI = Inlined.FUN_013a5800(DStack_68);
            GStack_d0 = pTVar6.GetSeasonalScheduleByStartDay(iVar1, NDHDPAFBIAI);
            var lStack_a0 = GStack_d0;
            if ((lStack_a0.mId) == (PGMCCKBHNJN.mSeasonal_schedule))
            {
                uVar5 = !lStack_a0.Equals(new SeasonalScheduleTable());
            }
            else
            {
                uVar5 = false;
            }
            pGVar15 = this.NPCOFAKAPFG;
            LNENGBAHBKI_00 = uVar5;
            UtilityClass.SetActiveSafe(pGVar15, LNENGBAHBKI_00);
            UtilityClass.SetActiveSafe(this.BGMKCAHLFKD, !uVar5);
            pUVar16 = this.FCIMOFOGEMI;
            pUVar16.isEnabled = uVar5;
            if ((uVar5) != false)
            {
                GKMEFHBPPKM = this.FCIMOFOGEMI.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () => action.Invoke());
            }
            this.SetEffect(true);
            pTVar6 = TableManager.Instance;
            GVar18 = pTVar6.GetDungeonLimitTable(PGMCCKBHNJN.mDungeonLimitId);
            this_03 = GVar18.list;
            this_02 = UserInfo.Instance;
            var GStack_d0_00 = this_02.GetDungeonEnterLimitObj(GVar18.id);
            x = this.KEJHEEBNHIM;
            if ((GStack_d0_00.mId) == (0))
            {
                bVar4 = x != null;
                if (!(bVar4))
                {
                    goto LAB_01d2ad70;
                }
                var pOVar10 = this.KEJHEEBNHIM.gameObject;
                bVar4 = pOVar10 != null;
                if (!(bVar4))
                {
                    goto LAB_01d2ad70;
                }
                pGVar15 = this.KEJHEEBNHIM.gameObject;
                bVar4 = pGVar15.activeSelf;
                if (!(bVar4))
                {
                    goto LAB_01d2ad70;
                }
                this_04 = this.KEJHEEBNHIM;
                var GStack_d0_01 = this_03[0];
                iVar1 = GStack_d0_01.enterLimit;
                GStack_e8 = this_03[0];
                HNBCIIJEDDE = GStack_e8.enterLimit;
                this_04.Set(iVar1, HNBCIIJEDDE, () =>
                {
                    return;
                });
            }
            else
            {
                iVar1 = GStack_d0_00.mLimitCount;
                bVar4 = x != null;
                if (!(bVar4))
                {
                    goto LAB_01d2ad70;
                }
                var pOVar10 = this.KEJHEEBNHIM.gameObject;
                bVar4 = pOVar10 != null;
                if (!(bVar4))
                {
                    goto LAB_01d2ad70;
                }
                pGVar15 = this.KEJHEEBNHIM.gameObject;
                bVar4 = pGVar15.activeSelf;
                if (!(bVar4))
                {
                    goto LAB_01d2ad70;
                }
                this_04 = this.KEJHEEBNHIM;
                var GStack_d0_01 = this_03[0];
                HNBCIIJEDDE = GStack_d0_01.enterLimit;
                this_04.Set(iVar1, HNBCIIJEDDE, () =>
                {
                    return;
                });
            }
            pUVar16 = this.KEJHEEBNHIM.mBtAdd;
            pGVar15 = pUVar16.gameObject;
            UtilityClass.SetActiveSafe(pGVar15, false);
        LAB_01d2ad70:
            if ((PGMCCKBHNJN.mChapter_button) == (1))
            {
                pTVar11 = this.JJMOAMBLDHO.parent;
                pTVar11 = pTVar11.Find("Bg/UI_Dungeon_Event_Exp_Label_Title");
                pUVar12 = pTVar11.GetComponent<UILabel>();
                pUVar12.text = PGMCCKBHNJN.mTapNameStr;
                pTVar11 = this.JJMOAMBLDHO.Find("Locked/Dimd/UI_Dungeon_Event_Label_Locked");
                pUVar12 = pTVar11.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                ppSVar14 = "dungeon_event_005";
            }
            else
            {
                if ((PGMCCKBHNJN.mChapter_button) != (0))
                {
                    return LNENGBAHBKI_00;
                }
                pTVar11 = this.JJMOAMBLDHO.parent;
                pTVar11 = pTVar11.Find("Bg/UI_Dungeon_Event_Gold_Label_Title");
                pUVar12 = pTVar11.GetComponent<UILabel>();
                pUVar12.text = PGMCCKBHNJN.mTapNameStr;
                pTVar11 = this.JJMOAMBLDHO.Find("Locked/Dimd/UI_Dungeon_Event_Label_Locked");
                pUVar12 = pTVar11.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                ppSVar14 = "dungeon_event_004";
            }
            LNENGBAHBKI = pTVar6.GetDescription(ppSVar14);
            pUVar12.text = LNENGBAHBKI;
            return LNENGBAHBKI_00;
        }

        public void SetEffect(bool KFANMCOGEGM)
        {
            bool bVar1;
            GameObject BGPFPBHEKJL;

            bVar1 = this.NPCOFAKAPFG.activeSelf;
            if (bVar1)
            {
                BGPFPBHEKJL = this.BALMJGLIKLB;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, KFANMCOGEGM);
                return;
            }
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar2;
        UIButton pUVar3;
        GameObject pGVar5;
        UIManager this_00;
        UI_ChatBar this_01;
        Slot pUVar6;
        UILabel this_02;
        TableManager this_03;
        List<EventDelegate> pLVar8;

        base.Awake();
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Group_Top/Btn_Back");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar8 = pUVar3.onClick;
        EventDelegate.Set(pLVar8, () =>
        {
            ChatManager this_00;
            UIManager this_01;

            this_00 = ChatManager.Instance;
            this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
            this_01 = UIManager.Instance;
            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
            return;
        });
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Event_Btn_Guide");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar8 = pUVar3.onClick;
        EventDelegate.Set(pLVar8, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this.SetEffect(false);
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x2786c, false, () =>
            {
                this.SetEffect(true);
                return;
            });
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_chat");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar8 = pUVar3.onClick;
        EventDelegate.Set(pLVar8, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Background/Badge");
        pGVar5 = pTVar2.gameObject;
        this.NELPNOHAGDB = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, false);
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = pUVar3.transform;
        this_01.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Gold/UI_Dungeon_Event_Btn_Gold");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = pGVar5.AddComponent<Slot>();
        this.PLNGGHCJKIK = pUVar6;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Exp/UI_Dungeon_Event_Btn_Exp");
        pGVar5 = pTVar2.gameObject;
        pUVar6 = pGVar5.AddComponent<Slot>();
        this.NHBOPMLKLEH = pUVar6;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
            this_02 = pTVar2.GetComponent<UILabel>();
            this_03 = TableManager.Instance;
            if ((this_03) != (null))
            {
                if ((this_02) != (null))
                {
                    this_02.text = this_03.GetDescription("dungeon_event_001");
                    this.Init();
                    return;
                }
            }
        }
    }

    public void Init()
    {
        bool bVar2;
        TableManager this_01;
        ChapterStr[] pGVar3;
        UIManager pUVar6;
        UI_TopInfo this_02;
        eGOODS[] MKIHBKGJBNC;
        GameInfo pGVar7;
        UPSceneManager this_04;
        SubscribeWhisperBadge this_05;
        GameObject DFHNONAEDNG;
        Slot pUVar11;
        ChapterStr GStack_4e0;
        ChapterStr GStack_360;
        ChapterStr GStack_2d8;
        ChapterStr GStack_1c8;
        StageStr GStack_140;

        this_01 = TableManager.Instance;
        pGVar3 = this_01.GetChapters(ChapterType.Event);
        var chapters = pGVar3;
        if ((pGVar3.Length) < (2))
        {
            LogClass.DebugLogWarning("ì?´ë²¤í?¸ ë??ì ? ê´?ë ¨ dungeon_chapterí??ì?´ë¸? ì?¸í?? í??ì??", null);
            return;
        }
        pUVar11 = this.PLNGGHCJKIK;
        var GStack_458 = chapters[0];
        GStack_1c8 = GStack_458;
        pUVar11.Set(GStack_1c8, () =>
        {
            ChapterStr[] pGVar2;
            ChapterStr GStack_140;

            pGVar2 = chapters;
            var auStack_b8 = pGVar2[0];
            GStack_140 = auStack_b8;
            this.ClickEnter(GStack_140);
            return;
        });
        pUVar11 = this.NHBOPMLKLEH;
        var auStack_250 = chapters[1];
        GStack_2d8 = auStack_250;
        pUVar11.Set(GStack_2d8, () =>
        {
            ChapterStr[] pGVar2;
            ChapterStr GStack_140;

            pGVar2 = chapters;
            var auStack_b8 = pGVar2[1];
            GStack_140 = auStack_b8;
            this.ClickEnter(GStack_140);
            return;
        });
        pUVar6 = UIManager.Instance;
        this_02 = pUVar6.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_02 == null;
        if (bVar2)
        {
            pUVar6 = UIManager.Instance;
            this_02 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        this_02.ShowOtherType(MKIHBKGJBNC);
        pGVar7 = GameInfo.Instance;
        if ((pGVar7) != (null))
        {
            bVar2 = pGVar7.NeedOpenReady;
            if (bVar2)
            {
                pGVar7 = GameInfo.Instance;
                GStack_458 = pGVar7.CurrentChapter;
                GStack_360 = GStack_458;
                bVar2 = this.CheckValid(GStack_360);
                if (bVar2)
                {
                    pGVar7 = GameInfo.Instance;
                    pGVar7.NeedOpenReady = false;
                    pGVar7 = GameInfo.Instance;
                    GStack_458 = pGVar7.CurrentChapter;
                    if ((GStack_458.mType) == ChapterType.Event)
                    {
                        pGVar7 = GameInfo.Instance;
                        GStack_140 = pGVar7.CurrentStage;
                        var uVar8 = Inlined.FUN_01b28bac(GStack_140);
                        if (uVar8)
                        {
                            pGVar7 = GameInfo.Instance;
                            GStack_458 = pGVar7.CurrentChapter;
                            GStack_4e0 = GStack_458;
                            this.ClickEnter(GStack_4e0);
                        }
                    }
                }
            }
            this_04 = UPSceneManager.Instance;
            if ((this_04) != (null))
            {
                this_04.EndFade(null, 0.5f);
                DFHNONAEDNG = this.NELPNOHAGDB;
                this_05 = new(DFHNONAEDNG);
                this.mIWhisper = this_05;
                return;
            }
        }
    }

    public void ClickEnter(ChapterStr PGMCCKBHNJN)
    {
        bool bVar2;
        UserInfo this_01;
        TableManager pTVar3;
        List<StageStr> this_02;
        CommonMessageBox this_03;
        GameInfo pGVar4;
        UIManager this_04;
        UI_Ready_Cronous this_05;
        string NIALLLEJJJA;
        string ppSVar7;
        StageStr GStack_4d0;
        ChapterStr GStack_3d8;
        StageStr GStack_2c8;
        ChapterStr GStack_1d0;

        GStack_1d0 = PGMCCKBHNJN;
        bVar2 = this.CheckValid(GStack_1d0);
        if (bVar2)
        {
            this_01 = UserInfo.Instance;
            var GStack_2c8_00 = this_01.GetDungeonEnterLimitObj(PGMCCKBHNJN.mDungeonLimitId);
            if ((((GStack_2c8_00.mId) == (0)) || ((GStack_2c8_00.mId) == (10000))) || ((0) < (GStack_2c8_00.mLimitCount)))
            {
                pTVar3 = TableManager.Instance;
                this_02 = pTVar3.GetStageList(PGMCCKBHNJN.mID);
                GStack_2c8 = this_02[0];
                pTVar3 = TableManager.Instance;
                bVar2 = pTVar3.IsBlockedFunctionControlInt("Event_Dungeon_Detail", GStack_2c8.mID);
                if (!(bVar2))
                {
                    pGVar4 = GameInfo.Instance;
                    var auStack_350 = PGMCCKBHNJN;
                    GStack_3d8 = auStack_350;
                    pGVar4.CurrentChapter = GStack_3d8;
                    pGVar4 = GameInfo.Instance;
                    GStack_4d0 = GStack_2c8;
                    pGVar4.CurrentStage = GStack_4d0;
                    pGVar4 = GameInfo.Instance;
                    pGVar4.CurrentComplex = PGMCCKBHNJN.mGrade;
                    this.PLNGGHCJKIK.SetEffect(false);
                    this.NHBOPMLKLEH.SetEffect(false);
                    this_04 = UIManager.Instance;
                    this_05 = this_04.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Cronous) as UI_Ready_Cronous;
                    this_05.Init();
                    return;
                }
                this_03 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                ppSVar7 = "common_msg0052";
            }
            else
            {
                this_03 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                ppSVar7 = "dungeon_popup_txt_29";
            }
            NIALLLEJJJA = pTVar3.GetDescription(ppSVar7);
            this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public bool CheckValid(ChapterStr PGMCCKBHNJN)
    {
        int JCCKOJJLIHL;
        int iVar1;
        bool bVar3;
        System.DayOfWeek NDHDPAFBIAI;
        TableManager pTVar4;
        UPCrashReport this_00;
        string pSVar5;
        CommonMessageBox this_01;
        UIManager pUVar6;
        BaseSubUI x;
        SeasonalScheduleTable GStack_f0;
        SeasonalScheduleTable GStack_c0;

        var DStack_48 = ServerTimeInfo.GetServerCurrentTime(true);
        pTVar4 = TableManager.Instance;
        bVar3 = pTVar4.IsBlockedFunctionControl("407003");
        if ((!(bVar3)) && ((PGMCCKBHNJN.mSeasonal_schedule) == (0)))
        {
            this_00 = UPCrashReport.Instance;
            pSVar5 = UtilityClass.StrFormat_1("ì?´ë²¤í?¸ ë??ì ? ì?¤í??ì¤? ê°? : {0}, chapter id : {1}", PGMCCKBHNJN.mSeasonal_schedule, PGMCCKBHNJN.mID);
            this_00.RequestCrashReport(pSVar5);
        }
        pTVar4 = TableManager.Instance;
        JCCKOJJLIHL = PGMCCKBHNJN.mSeasonal_schedule;
        NDHDPAFBIAI = Inlined.FUN_013a5800(DStack_48);
        GStack_c0 = pTVar4.GetSeasonalScheduleByStartDay(JCCKOJJLIHL, NDHDPAFBIAI);
        iVar1 = GStack_c0.mId;
        if ((GStack_c0.mId) != (0))
        {
            pTVar4 = TableManager.Instance;
            GStack_f0 = GStack_c0;
            bVar3 = pTVar4.IsSeasonOpened_LocalTime(GStack_f0);
            if (!(bVar3))
            {
                this_01 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("cronous_tower_txt_20");
                this_01.ShowOk(pSVar5, string.Empty, string.Empty, null);
                pUVar6 = UIManager.Instance;
                if ((pUVar6) != (null))
                {
                    x = pUVar6.GetSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                    bVar3 = x != null;
                    if (bVar3)
                    {
                        pUVar6 = UIManager.Instance;
                        pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                    }
                    return false;
                }
            }
        }
        return true;
    }

    public void SetEffect(bool KFANMCOGEGM)
    {
        bool bVar1;
        Slot pUVar3;

        pUVar3 = this.PLNGGHCJKIK;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.PLNGGHCJKIK.SetEffect(KFANMCOGEGM);
        }
        pUVar3 = this.NHBOPMLKLEH;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.NHBOPMLKLEH.SetEffect(KFANMCOGEGM);
            return;
        }
        return;
    }
}