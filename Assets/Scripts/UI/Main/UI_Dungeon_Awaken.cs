using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

public class UI_Dungeon_Awaken : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private UIButton[] FCIMOFOGEMI;
    private UIButton[] CCIHLJKIGFG;
    private GameObject[] AABICKPKEFK;
    private GameObject[] JJABDMDFLLO;
    private GameObject[] PNJLPMCJPFL;
    private GameObject KNJMNFFJENK;
    private GameObject[] FBGIBFDMLBO;
    private GameDefine.ChapterStr DLOCLEDHCED;
    private GameDefine.DungeonLimitTalbeStr MCMGJNIGGKO;
    private List<GameDefine.StageStr> JDDKHGAKNBH;
    private bool[] NMGMPOKLOCI;
    private EnterCount KEJHEEBNHIM;
    private GameObject KLILFDIPAHP;
    private GameObject NELPNOHAGDB;

    public enum Type
    {
        EASY = 0,
        NORMAL = 1,
        HARD = 2
    }

    public override void Awake()
    {
        UPResourceManager this_00;
        Transform pTVar2;
        UIButton[] pUVar3;
        UIButton pUVar4;
        GameObject[] pGVar7;
        GameObject pGVar8;
        EnterCount pEVar9;
        UIButton pUVar10;
        UILabel pUVar12;
        TableManager pTVar13;
        ChapterStr[] pGVar14;
        string pSVar15;
        UIManager this_01;
        UI_ChatBar this_02;
        List<EventDelegate> pLVar18;
        GameTableDataStr GVar19;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pUVar3 = new UIButton[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Easy");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pUVar3[0] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Normal");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pUVar3[1] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Hard");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pUVar3[2] = pUVar4;
        this.FCIMOFOGEMI = pUVar3;
        pUVar3 = new UIButton[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Easy");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pUVar3[0] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Normal_Dim");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pUVar3[1] = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Hard_Dim");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pUVar3[2] = pUVar4;
        this.CCIHLJKIGFG = pUVar3;
        pGVar7 = new GameObject[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Easy");
        pGVar8 = pTVar2.gameObject;
        pGVar7[0] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Normal");
        pGVar8 = pTVar2.gameObject;
        pGVar7[1] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Hard");
        pGVar8 = pTVar2.gameObject;
        pGVar7[2] = pGVar8;
        this.AABICKPKEFK = pGVar7;
        pGVar7 = new GameObject[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Easy");
        pGVar8 = pTVar2.gameObject;
        pGVar7[0] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Normal_Dim");
        pGVar8 = pTVar2.gameObject;
        pGVar7[1] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Hard_Dim");
        pGVar8 = pTVar2.gameObject;
        pGVar7[2] = pGVar8;
        this.JJABDMDFLLO = pGVar7;
        pGVar7 = new GameObject[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Easy");
        pGVar8 = pTVar2.gameObject;
        pGVar7[0] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Normal");
        pGVar8 = pTVar2.gameObject;
        pGVar7[1] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Hard");
        pGVar8 = pTVar2.gameObject;
        pGVar7[2] = pGVar8;
        this.PNJLPMCJPFL = pGVar7;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_FX");
        pGVar8 = pTVar2.gameObject;
        this.KNJMNFFJENK = pGVar8;
        pGVar7 = new GameObject[3];
        pTVar2 = this.JJMOAMBLDHO.Find("Group_FX/fx_1");
        pGVar8 = pTVar2.gameObject;
        pGVar7[0] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_FX/fx_2");
        pGVar8 = pTVar2.gameObject;
        pGVar7[1] = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_FX/fx_3");
        pGVar8 = pTVar2.gameObject;
        pGVar7[2] = pGVar8;
        this.FBGIBFDMLBO = pGVar7;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/d_hades10_awake");
        pGVar8 = pTVar2.gameObject;
        this.KLILFDIPAHP = pGVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Enter_Count");
        pGVar8 = pTVar2.gameObject;
        pEVar9 = pGVar8.AddComponent<EnterCount>();
        this.KEJHEEBNHIM = pEVar9;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Right_Btn/Btn_Tactics");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        pLVar18 = pUVar10.onClick;
        EventDelegate.Set(pLVar18, this.ClickTactics);
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Right_Btn/Btn_Reward");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        pLVar18 = pUVar10.onClick;
        EventDelegate.Set(pLVar18, this.ClickReward);
        pUVar3 = this.FCIMOFOGEMI;
        pLVar18 = pUVar3[0].onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            this.ClickEnter(Type.EASY);
            return;
        });
        pUVar3 = this.FCIMOFOGEMI;
        pLVar18 = pUVar3[1].onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            this.ClickEnter(Type.NORMAL);
            return;
        });
        pUVar3 = this.FCIMOFOGEMI;
        pLVar18 = pUVar3[2].onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            this.ClickEnter(Type.HARD);
            return;
        });
        pUVar3 = this.CCIHLJKIGFG;
        pLVar18 = pUVar3[1].onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            this.ClickEnter(Type.NORMAL);
            return;
        });
        pUVar3 = this.CCIHLJKIGFG;
        pLVar18 = pUVar3[2].onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            this.ClickEnter(Type.HARD);
            return;
        });
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        pLVar18 = pUVar10.onClick;
        EventDelegate.Set(pLVar18, this.ClickBack);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pGVar14 = pTVar13.GetChapters(ChapterType.Awaken_Material);
        pUVar12.text = pGVar14[0].mChapter_NameStr;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Right_Btn/Btn_Tactics/Label_Tactics");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("cronous_tower_txt_05");
        pUVar12.text = pSVar15;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Right_Btn/Btn_Reward/Label_No");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("cronous_tower_txt_06");
        pUVar12.text = pSVar15;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Easy/Label_Easy");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("awaken_dungeon_txt_01");
        pUVar12.text = pSVar15;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Normal/Label_Normal");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("awaken_dungeon_txt_02");
        pUVar12.text = pSVar15;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Hard/Label_Hard");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("awaken_dungeon_txt_03");
        pUVar12.text = pSVar15;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Normal_Dim/Label_Normal");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("awaken_dungeon_txt_02");
        pUVar12.text = pSVar15;
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Class/Btn_Hard_Dim/Label_Hard");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pUVar12.text = pTVar13.GetDescription("awaken_dungeon_txt_03");
        this.Init();
        pTVar2 = this.JJMOAMBLDHO.Find("Dungeon_Panel/Group_Right_Btn/Btn_Tactics");
        pGVar8 = pTVar2.gameObject;
        pTVar13 = TableManager.Instance;
        GVar19 = pTVar13.GetGameInfo(0x927e6, 0);
        UtilityClass.SetActiveSafe(pGVar8, (GVar19.mValue01) == (1));
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Dungeon_Panel/Btn_chat");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        pLVar18 = pUVar10.onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar2 = pUVar10.transform;
        pTVar2 = pTVar2.Find("Background/Badge");
        pGVar8 = pTVar2.gameObject;
        this.NELPNOHAGDB = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = pUVar10.transform;
        this_02.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        this_02.SetPanelDepth(4);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Dungeon_Panel/UI_Dungeon_Awaken_Btn_Material");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar10.transform;
        pTVar2 = pTVar2.Find("Label_Tactics");
        pUVar12 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar15 = pTVar13.GetDescription("guardianmanage_0103");
        pUVar12.text = pSVar15;
        pLVar18 = pUVar10.onClick;
        EventDelegate.Set(pLVar18, () =>
        {
            Vector3 value;
            bool bVar2;
            UIManager this_00;
            UI_Dungeon_Awaken_MaterialPopup x;
            Transform this_01;
            Vector3 VStack_30;

            this_00 = UIManager.Instance;
            x = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Awaken_MaterialPopup) as UI_Dungeon_Awaken_MaterialPopup;
            this.SetActiveFx(false, false);
            bVar2 = x != null;
            if (bVar2)
            {
                this_01 = x.transform;
                VStack_30 = new(0.0f, 0.0f, -(40.0f));
                value.z = VStack_30.z;
                value.x = VStack_30.x;
                value.y = VStack_30.y;
                this_01.localPosition = value;
            }
            return;
        });
        return;
    }

    public void Init()
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        ChapterStr[] pGVar5;
        List<StageStr> pLVar7;
        GameInfo this_00;
        UIManager pUVar8;
        UI_TopInfo this_01;
        eGOODS[] MKIHBKGJBNC;
        UserInfo this_02;
        int uVar11;
        GameObject[] pGVar12;
        GameObject pGVar13;
        EnterCount this_04;
        List<InnerDungeonLimitTalbeStr> pLVar14;
        bool[] pBVar16;
        GameObject[] pGVar17;
        DungeonLimitTalbeStr GVar18;
        InnerDungeonLimitTalbeStr GStack_170;
        StageStr GStack_158;
        bool cVar15;

        pTVar4 = TableManager.Instance;
        pGVar5 = pTVar4.GetChapters(ChapterType.Awaken_Material);
        this.DLOCLEDHCED = pGVar5[0];
        pTVar4 = TableManager.Instance;
        pLVar7 = pTVar4.GetStageList(this.DLOCLEDHCED.mID);
        this.JDDKHGAKNBH = pLVar7;
        pTVar4 = TableManager.Instance;
        GVar18 = pTVar4.GetDungeonLimitTable(this.DLOCLEDHCED.mDungeonLimitId);
        this.MCMGJNIGGKO = GVar18;
        uVar11 = 0;
        while (true)
        {
            iVar3 = this.JDDKHGAKNBH.Count;
            if ((iVar3) <= (uVar11))
            {
                break;
            }
            pBVar16 = this.NMGMPOKLOCI;
            this_00 = GameInfo.Instance;
            GStack_158 = this.JDDKHGAKNBH[uVar11];
            bVar2 = this_00.IsClearedStage(GStack_158.mOpen_condition, true);
            pBVar16[uVar11] = bVar2;
            pGVar12 = this.AABICKPKEFK;
            pGVar13 = pGVar12[uVar11];
            if ((uVar11) == (0))
            {
                cVar15 = true;
            }
            else
            {
                pBVar16 = this.NMGMPOKLOCI;
                cVar15 = pBVar16[uVar11];
            }
            UtilityClass.SetActiveSafe(pGVar13, (cVar15) != false);
            if ((uVar11) != (0))
            {
                pGVar12 = this.JJABDMDFLLO;
                pGVar17 = this.AABICKPKEFK;
                pGVar13 = pGVar12[uVar11];
                bVar2 = pGVar17[uVar11].activeSelf;
                UtilityClass.SetActiveSafe(pGVar13, !bVar2);
            }
            uVar11 = (uVar11) + (1);
        }
        this.SetActiveFx(true, false);
        uVar11 = 0;
        while (true)
        {
            pGVar12 = this.PNJLPMCJPFL;
            if ((2) < (uVar11))
            {
                break;
            }
            pGVar13 = pGVar12[uVar11];
            UtilityClass.SetActiveSafe(pGVar13, false);
            pGVar12 = this.FBGIBFDMLBO;
            UtilityClass.SetActiveSafe(pGVar12[uVar11], false);
            uVar11 = (uVar11) + (1);
        }
        pGVar13 = pGVar12[2];
        UtilityClass.SetActiveSafe(pGVar13, true);
        pGVar12 = this.FBGIBFDMLBO;
        UtilityClass.SetActiveSafe(pGVar12[0], true);
        pUVar8 = UIManager.Instance;
        this_01 = pUVar8.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_01 == null;
        if (bVar2)
        {
            pUVar8 = UIManager.Instance;
            this_01 = pUVar8.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        this_01.ShowOtherType(MKIHBKGJBNC);
        this_02 = UserInfo.Instance;
        if ((this_02) != (null))
        {
            var GStack_158_00 = this_02.GetDungeonEnterLimitObj(this.MCMGJNIGGKO.id);
            iVar3 = GStack_158_00.mLimitCount;
            this_04 = this.KEJHEEBNHIM;
            pLVar14 = this.MCMGJNIGGKO.list;
            if ((GStack_158_00.mId) == (0))
            {
                var GStack_158_01 = pLVar14[0];
                pLVar14 = this.MCMGJNIGGKO.list;
                GStack_170 = pLVar14[0];
                iVar3 = GStack_158_01.enterLimit;
                this_04.Set(iVar3, GStack_170.enterLimit, this.BuyDungeonEnterLimit);
                return;
            }
            else
            {
                var GStack_158_01 = pLVar14[0];
                this_04.Set(iVar3, GStack_158_01.enterLimit, this.BuyDungeonEnterLimit);
                return;
            }
        }
    }

    public void Start()
    {
        bool bVar1;
        GameInfo pGVar2;
        UPSceneManager this_00;
        SubscribeWhisperBadge this_01;
        GameObject DFHNONAEDNG;

        pGVar2 = GameInfo.Instance;
        bVar1 = pGVar2.NeedOpenReady;
        if (bVar1)
        {
            pGVar2 = GameInfo.Instance;
            pGVar2.NeedOpenReady = false;
            this.SetStage();
        }
        this_00 = UPSceneManager.Instance;
        this_00.EndFade(null, 0.5f);
        DFHNONAEDNG = this.NELPNOHAGDB;
        this_01 = new(DFHNONAEDNG);
        this.mIWhisper = this_01;
        return;
    }

    public UI_Dungeon_Awaken()
    {
        bool[] pBVar1;

        pBVar1 = new bool[3];
        this.NMGMPOKLOCI = pBVar1;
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

    public void ClickReward()
    {
        Vector3 value;
        bool bVar2;
        UIManager this_00;
        UI_Dungeon_Awaken_RewardPopup x;
        Transform this_01;
        Vector3 VStack_30;

        this_00 = UIManager.Instance;
        x = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Awaken_RewardPopup) as UI_Dungeon_Awaken_RewardPopup;
        this.SetActiveFx(false, false);
        bVar2 = x != null;
        if (bVar2)
        {
            this_01 = x.transform;
            VStack_30 = new(0.0f, 0.0f, -(40.0f));
            value.z = VStack_30.z;
            value.x = VStack_30.x;
            value.y = VStack_30.y;
            this_01.localPosition = value;
        }
        return;
    }

    public void ClickTactics()
    {
        Vector3 value;
        bool bVar2;
        UIManager this_00;
        UI_Dungeon_TacticsInfoPopup this_01;
        Transform this_02;
        Vector3 VStack_30;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_TacticsInfoPopup) as UI_Dungeon_TacticsInfoPopup;
        this.SetActiveFx(false, false);
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.Set(ChapterType.Awaken_Material);
            this_02 = this_01.transform;
            VStack_30 = new(0.0f, 0.0f, -(40.0f));
            value.z = VStack_30.z;
            value.x = VStack_30.x;
            value.y = VStack_30.y;
            this_02.localPosition = value;
        }
        return;
    }

    public void SetActiveFx(bool KFANMCOGEGM, bool JHIJGFDAJBB)
    {
        bool bVar1;
        GameObject pOVar2;
        GameObject pGVar3;

        pOVar2 = this.KNJMNFFJENK;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            pGVar3 = this.KNJMNFFJENK;
            UtilityClass.SetActiveSafe(pGVar3, KFANMCOGEGM);
        }
        if (JHIJGFDAJBB)
        {
            pOVar2 = this.KLILFDIPAHP;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                pGVar3 = this.KLILFDIPAHP;
                UtilityClass.SetActiveSafe(pGVar3, KFANMCOGEGM);
                return;
            }
        }
        return;
    }

    public void SetStage()
    {
        GameInfo pGVar1;
        StageStr GStack_230;
        StageStr GStack_138;

        pGVar1 = GameInfo.Instance;
        var GStack_230_00 = pGVar1.CurrentChapter;
        if ((GStack_230_00.mType) == ChapterType.Awaken_Material)
        {
            pGVar1 = GameInfo.Instance;
            GStack_230 = pGVar1.CurrentStage;
            GStack_138 = GStack_230;
            var uVar2 = Inlined.FUN_01b28bac(GStack_138);
            if (uVar2)
            {
                pGVar1 = GameInfo.Instance;
                GStack_230 = pGVar1.CurrentStage;
                this.ClickEnter((Type)(GStack_230.mStage_button - 1));
            }
        }
        return;
    }

    public void BuyDungeonEnterLimit()
    {
        int iVar1;
        int iVar2;
        UserInfo this_01;
        TableManager pTVar3;
        string pSVar4;
        List<InnerDungeonLimitTalbeStr> pLVar6;
        int iStack_94;
        InnerDungeonLimitTalbeStr GStack_90;
        int iStack_58;
        int iStack_54;

        this_01 = UserInfo.Instance;
        var auStack_78 = this_01.GetDungeonEnterLimitObj(this.MCMGJNIGGKO.id);
        var limitObj = auStack_78;
        iVar1 = limitObj.mPurchaseCount;
        pLVar6 = this.MCMGJNIGGKO.list;
        iVar2 = pLVar6.Count;
        if ((iVar1) < (iVar2))
        {
            var listIndex = limitObj.mPurchaseCount;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_04");
            pLVar6 = this.MCMGJNIGGKO.list;
            var auStack_78_00 = pLVar6[listIndex];
            iStack_54 = auStack_78_00.enterLimit;
            pLVar6 = this.MCMGJNIGGKO.list;
            GStack_90 = pLVar6[listIndex];
            iStack_58 = GStack_90.price;
            pLVar6 = this.MCMGJNIGGKO.list;
            iVar2 = pLVar6.Count;
            iStack_94 = (iVar2) - limitObj.mPurchaseCount;
            pSVar4 = UtilityClass.StrFormat_2(pSVar4, iStack_54, iStack_58, iStack_94);
            this.ShowCommonMessageBoxYesNo(pSVar4, () =>
            {
                bool bVar2;
                NetworkManager this_00;
                HttpData_SetDungeonEnterLimitReset this_01;
                List<InnerDungeonLimitTalbeStr> pLVar3;
                List<StageStr> this_02;
                InnerDungeonLimitTalbeStr GStack_58;

                pLVar3 = this.MCMGJNIGGKO.list;
                var auStack_150 = pLVar3[listIndex];
                var bVar1 = auStack_150.goodsType;
                pLVar3 = this.MCMGJNIGGKO.list;
                GStack_58 = pLVar3[listIndex];
                bVar2 = UIUtilityClass.IsEnoughGoods(bVar1, GStack_58.price);
                if (bVar2)
                {
                    this_00 = NetworkManager.Instance;
                    this_02 = this.JDDKHGAKNBH;
                    var auStack_150_00 = this_02[0];
                    this_01 = new(auStack_150_00.mID);
                    this_00.SendPacket<HttpData_SetDungeonEnterLimitReset>(this_01, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        int HFLBOOGDAIF;
                        UserInfo pUVar1;
                        EnterCount this_00;
                        List<InnerDungeonLimitTalbeStr> pLVar3;
                        InnerDungeonLimitTalbeStr GStack_60;
                        InnerDungeonLimitTalbeStr GStack_48;

                        pUVar1 = UserInfo.Instance;
                        pUVar1.AddDungeonEnterLimit(KPKFOPLHEJN);
                        pUVar1 = UserInfo.Instance;
                        var GStack_48_00 = pUVar1.GetDungeonEnterLimitObj(this.MCMGJNIGGKO.id);
                        limitObj = GStack_48_00;
                        this_00 = this.KEJHEEBNHIM;
                        if ((limitObj.mId) == (0))
                        {
                            pLVar3 = this.MCMGJNIGGKO.list;
                            GStack_48 = pLVar3[0];
                            pLVar3 = this.MCMGJNIGGKO.list;
                            GStack_60 = pLVar3[0];
                            HFLBOOGDAIF = GStack_48.enterLimit;
                        }
                        else
                        {
                            HFLBOOGDAIF = limitObj.mLimitCount;
                            pLVar3 = this.MCMGJNIGGKO.list;
                            GStack_48 = pLVar3[0];
                            GStack_60.enterLimit = GStack_48.enterLimit;
                        }
                        this_00.Set_1(HFLBOOGDAIF, GStack_60.enterLimit);
                        return;
                    }, true);
                }
                else
                {
                    pLVar3 = this.MCMGJNIGGKO.list;
                    auStack_150 = pLVar3[listIndex];
                    UIUtilityClass.ShowNotEnoughGoodsPopup(auStack_150.goodsType, null, null);
                }
                return;
            });
        }
        else
        {
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_23");
            this.ShowCommonMessageBoxOk(pSVar4);
        }
        return;
    }

    public void ClickEnter(UI_Dungeon_Awaken.Type OMFLOJFMKNO)
    {
        TableManager this_00;
        string NNAHIDHNOAG;
        bool[] pBVar2;

        pBVar2 = this.NMGMPOKLOCI;
        if ((pBVar2[(int)OMFLOJFMKNO]) != (false))
        {
            this.EnterReady(OMFLOJFMKNO);
            return;
        }
        this_00 = TableManager.Instance;
        NNAHIDHNOAG = this_00.GetDescription("dungeon_popup_txt_00");
        this.ShowCommonMessageBoxOk(NNAHIDHNOAG);
        return;
    }

    public void ShowCommonMessageBoxOk(string NNAHIDHNOAG)
    {
        bool bVar2;
        CommonMessageBox this_00;
        UIManager this_02;
        UI_MessageBox x;
        Transform this_03;
        Transform this_04;
        Vector3 VVar3;
        Vector3 VVar4;
        Vector3 VStack_50;

        this.SetActiveFx(false, false);
        this_00 = CommonMessageBox.Instance;
        this_00.ShowOk(NNAHIDHNOAG, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
        {
            bool bVar2;
            UIManager this_00;
            UI_MessageBox x;
            Transform this_01;
            Transform this_02;
            Vector3 VVar3;
            Vector3 VVar4;
            Vector3 VStack_40;

            this_00 = UIManager.Instance;
            x = this_00.GetSubUI(UIManager.eSUB_UI.UI_MessageBox) as UI_MessageBox;
            bVar2 = x != null;
            if (bVar2)
            {
                this_01 = x.transform;
                this_02 = x.transform;
                VVar3 = this_01.localPosition;
                VVar4 = this_01.localPosition;
                VStack_40 = new(VVar3.x, VVar4.y, 0.0f);
                VVar3.z = VStack_40.z;
                VVar3.x = VStack_40.x;
                VVar3.y = VStack_40.y;
                this_02.localPosition = VVar3;
            }
            this.SetActiveFx(true, false);
            return;
        });
        this_02 = UIManager.Instance;
        x = this_02.GetSubUI(UIManager.eSUB_UI.UI_MessageBox) as UI_MessageBox;
        bVar2 = x != null;
        if (bVar2)
        {
            this_03 = x.transform;
            this_04 = x.transform;
            VVar3 = this_03.localPosition;
            VVar4 = this_03.localPosition;
            VStack_50 = new(VVar3.x, VVar4.y, -(10.0f));
            VVar3.z = VStack_50.z;
            VVar3.x = VStack_50.x;
            VVar3.y = VStack_50.y;
            this_04.localPosition = VVar3;
        }
        return;
    }

    public void ShowCommonMessageBoxYesNo(string NNAHIDHNOAG, Action IHJNPBMCGIO)
    {
        bool bVar2;
        CommonMessageBox this_01;
        UIManager this_03;
        UI_MessageBox x;
        Transform this_04;
        Transform this_05;
        Vector3 VVar3;
        Vector3 VVar4;
        Vector3 VStack_50;
        
        var yesAction = IHJNPBMCGIO;
        this.SetActiveFx(false, false);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowYesNo(NNAHIDHNOAG, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
        {
            bool bVar2;
            UIManager this_00;
            UI_MessageBox x;
            Transform this_01;
            Transform this_02;
            Vector3 VVar3;
            Vector3 VVar4;
            Vector3 VStack_50;

            this_00 = UIManager.Instance;
            x = this_00.GetSubUI(UIManager.eSUB_UI.UI_MessageBox) as UI_MessageBox;
            bVar2 = x != null;
            if (bVar2)
            {
                this_01 = x.transform;
                this_02 = x.transform;
                VVar3 = this_01.localPosition;
                VVar4 = this_01.localPosition;
                VStack_50 = new(VVar3.x, VVar4.y, 0.0f);
                VVar3.z = VStack_50.z;
                VVar3.x = VStack_50.x;
                VVar3.y = VStack_50.y;
                this_02.localPosition = VVar3;
            }
            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
            {
                yesAction.Invoke();
            }
            this.SetActiveFx(true, false);
            return;
        });
        this_03 = UIManager.Instance;
        x = this_03.GetSubUI(UIManager.eSUB_UI.UI_MessageBox) as UI_MessageBox;
        bVar2 = x != null;
        if (bVar2)
        {
            this_04 = x.transform;
            this_05 = x.transform;
            VVar3 = this_04.localPosition;
            VVar4 = this_04.localPosition;
            VStack_50 = new(VVar3.x, VVar4.y, -(10.0f));
            VVar3.z = VStack_50.z;
            VVar3.x = VStack_50.x;
            VVar3.y = VStack_50.y;
            this_05.localPosition = VVar3;
        }
        return;
    }

    public void EnterReady(UI_Dungeon_Awaken.Type OMFLOJFMKNO)
    {
        int DACPJPKFMAG;
        bool bVar2;
        UserInfo this_00;
        TableManager pTVar3;
        CommonMessageBox this_01;
        string NIALLLEJJJA;
        GameInfo pGVar4;
        UIManager this_02;
        UI_Ready this_03;

        this_00 = UserInfo.Instance;
        DACPJPKFMAG = this.MCMGJNIGGKO.id;
        var GStack_150 = this_00.GetDungeonEnterLimitObj(DACPJPKFMAG);
        if ((((GStack_150.mId) == (0)) || ((GStack_150.mId) == (10000))) || ((0) < (GStack_150.mLimitCount)))
        {
            pTVar3 = TableManager.Instance;
            var GStack_150_00 = this.JDDKHGAKNBH[(int)OMFLOJFMKNO];
            bVar2 = pTVar3.IsBlockedFunctionControlInt("DungeonAwakenDetail", GStack_150_00.mID);
            if (bVar2)
            {
                this_01 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
                this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            }
            else
            {
                pGVar4 = GameInfo.Instance;
                var auStack_1d8 = this.DLOCLEDHCED;
                var GStack_260 = auStack_1d8;
                pGVar4.CurrentChapter = GStack_260;
                pGVar4 = GameInfo.Instance;
                GStack_150_00 = this.JDDKHGAKNBH[(int)OMFLOJFMKNO];
                var GStack_358 = GStack_150_00;
                pGVar4.CurrentStage = GStack_358;
                pGVar4 = GameInfo.Instance;
                pGVar4.CurrentComplex = this.DLOCLEDHCED.mGrade;
                this_02 = UIManager.Instance;
                this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
                this_03.Init();
                this_03.DoCloser = () =>
                {
                    this.SetActiveFx(true, true);
                    return;
                };
                this.SetActiveFx(false, true);
            }
        }
        else
        {
            this.BuyDungeonEnterLimit();
        }
        return;
    }
}