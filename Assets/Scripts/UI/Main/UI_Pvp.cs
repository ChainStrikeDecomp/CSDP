using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UI_TopInfo;

public class UI_Pvp : BaseMainUI
{
    private List<GameObject> KLHJMCIJAFN;
    private UILabel OEEBKFALDBH;
    private UILabel PCEANLHIDFD;
    private UISprite BCOELJHJLHC;
    private UILabel KHFLALBJNGK;
    private UILabel COHGOPFOMPL;
    private Daily MLELHAJKDOG;
    private GameDefine.BattleInfo FJAAKEKOLEL;
    private GameDefine.SeasonObj BLFNDBABPGJ;
    private bool MHBLCLAHCCH;
    private GameObject NELPNOHAGDB;
    private eSTATE _NKHBHBLILCE_k__BackingField;

    public eSTATE mCurState { get => _NKHBHBLILCE_k__BackingField; set => _NKHBHBLILCE_k__BackingField = value; }

    public struct Daily
    {
        public GameObject[] mGoPoints;
        public GameObject[] mGoCheckPoints;
    }

    public enum eSTATE
    {
        BATTLE = 0,
        RIVAL = 1,
        RANK = 2,
        RECORD = 3,
        DEFENSE = 4,
        NONE = 5
    }

    public override void Awake()
    {
        bool bVar2;
        int iVar3;
        GameDefine.EPVP_STATE GVar4;
        Transform pTVar5;
        UIManager pUVar6;
        UI_TopInfo this_00;
        eGOODS[] MKIHBKGJBNC;
        UIButton pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UserInfo pUVar14;
        GameObject pGVar15;
        UISprite this_01;
        GameInfo this_02;
        UPSceneManager this_03;
        PvPManager pPVar16;
        List<BattleDeckObj> this_04;
        UI_ChatBar this_05;
        SubscribeWhisperBadge this_06;
        eSTATE DJGCFHHJPLL;
        ChapterStr LNENGBAHBKI;
        int uVar18;
        List<EventDelegate> pLVar21;
        ActionPack TVar22;
        ChapterStr GStack_328;
        ChapterStr GStack_2a0;
        UserInfoObj GStack_218;
        int iStack_14c;
        UserInfoObj GStack_148;
        ActionPack TStack_80;
        ActionPack TStack_70;

        base.Awake();
        pTVar5 = this.transform;
        UtilityClass.ChangeLayersRecursively(pTVar5, "UI_Pvp");
        this._NKHBHBLILCE_k__BackingField = eSTATE.NONE;
        pUVar6 = UIManager.Instance;
        this_00 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        uVar18 = MKIHBKGJBNC.Length;
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVP;
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.HONOR;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Top/Btn_Back");
        pUVar8 = pTVar5.GetComponent<UIButton>();
        pLVar21 = pUVar8.onClick;
        EventDelegate.Set(pLVar21, this.ClickClose);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Btn_Nexus");
        pUVar8 = pTVar5.GetComponent<UIButton>();
        pLVar21 = pUVar8.onClick;
        EventDelegate.Set(pLVar21, this.ClickNexus);
        pTVar5 = pUVar8.transform;
        pTVar5 = pTVar5.Find("Label_Nexus");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("battle0028");
        pUVar10.text = pSVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Btn_Shop");
        pUVar8 = pTVar5.GetComponent<UIButton>();
        pLVar21 = pUVar8.onClick;
        EventDelegate.Set(pLVar21, this.ClickShop);
        pTVar5 = pUVar8.transform;
        pTVar5 = pTVar5.Find("Label_Shop");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        var pMVar13 = pTVar11.GetDescription("lobby_0004");
        pUVar10.text = pMVar13;
        this.InitButtons();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Top/Label_Title");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("chapter_name_0104");
        pUVar10.text = pSVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Label_Name");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common0027");
        pUVar14 = UserInfo.Instance;
        GStack_148 = pUVar14.UserInfoObj;
        iStack_14c = GStack_148.mLevel;
        pSVar12 = UtilityClass.StrFormat(pSVar12, iStack_14c);
        pUVar14 = UserInfo.Instance;
        GStack_218 = pUVar14.UserInfoObj;
        pSVar12 = UtilityClass.StrFormat_1("{0} {1}", pSVar12, GStack_218.mGameNickName);
        pUVar10.text = pSVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Data_Point/Label_Point");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("rankgame_winpoint");
        pUVar10.text = pSVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Data_Point/Label_Point-data");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        this.OEEBKFALDBH = pUVar10;
        pGVar15 = pUVar10.gameObject;
        pGVar15.SetActive(false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Data_Ranking/Label_Point");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("rankgame_0003");
        pUVar10.text = pSVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Data_Ranking/Label_Point-data");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        this.PCEANLHIDFD = pUVar10;
        pGVar15 = pUVar10.gameObject;
        pGVar15.SetActive(false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Group_Rank/Mark");
        this_01 = pTVar5.GetComponent<UISprite>();
        this.BCOELJHJLHC = this_01;
        pGVar15 = this_01.gameObject;
        pGVar15.SetActive(false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Group_Rank/Label_League");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        this.KHFLALBJNGK = pUVar10;
        pGVar15 = pUVar10.gameObject;
        pGVar15.SetActive(false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Data_Season/Label_Season");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("rankgame_0010");
        pUVar10.text = pSVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Profile/Data_Season/Label_Point-data");
        pUVar10 = pTVar5.GetComponent<UILabel>();
        this.COHGOPFOMPL = pUVar10;
        pTVar5 = pUVar10.transform;
        pTVar5 = pTVar5.parent;
        pGVar15 = pTVar5.gameObject;
        pGVar15.SetActive(false);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Pvp_Bottom/Tab_1/Badge");
        pGVar15 = pTVar5.gameObject;
        UIUtilityClass.SetPlayableRival(pGVar15);
        this_02 = GameInfo.Instance;
        pTVar11 = TableManager.Instance;
        GStack_2a0 = pTVar11.GetChapter(ChapterType.PVP, ChapterIndex.None, ComplexType.NONE);
        GStack_328 = GStack_2a0;
        LNENGBAHBKI = GStack_328;
        this_02.CurrentChapter = LNENGBAHBKI;
        bVar2 = ToMove.IsOpenPVPShop;
        if (!(bVar2))
        {
            this_03 = UPSceneManager.Instance;
            this_03.EndFade(null, 0.5f);
        }
        this.InitDaily();
        pPVar16 = PvPManager.Instance;
        var GStack_148_00 = pPVar16.GetCurSeason();
        this.BLFNDBABPGJ = GStack_148_00;
        pPVar16 = PvPManager.Instance;
        this_04 = pPVar16.GetBattleDeckObjs();
        iVar3 = this_04.Count;
        if ((iVar3) == (0))
        {
            this.SetState(eSTATE.DEFENSE, true);
            ToMove.IsOpenPVPShop = false;
            UPSceneManager.Instance.EndFade(null, 0.5f);
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Btn_chat");
            pUVar8 = pTVar5.GetComponent<UIButton>();
            pLVar21 = pUVar8.onClick;
            EventDelegate.Set(pLVar21, () =>
            {
                ChatManager this_00;

                this_00 = ChatManager.Instance;
                this_00.OpenMainUI();
                return;
            });
            pUVar6 = UIManager.Instance;
            if ((pUVar6) != (null))
            {
                this_05 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
                pTVar5 = pUVar8.transform;
                this_05.Init_1(pTVar5, UI_ChatBar.eCHAT_TYPE.TYPE_C);
                this_05.SetPanelDepth(4);
                pTVar5 = this.transform;
                pTVar5 = pTVar5.Find("UI_Pvp_Profile/Group_Rank/Base");
                this_05.SetLeftAnchor(pTVar5, UI_ChatBar.eCHAT_TYPE.TYPE_C, 1);
                pTVar5 = pUVar8.transform;
                if ((pTVar5) != (null))
                {
                    pTVar5 = pTVar5.Find("Background/Badge");
                    if ((pTVar5) != (null))
                    {
                        pGVar15 = pTVar5.gameObject;
                        this.NELPNOHAGDB = pGVar15;
                        this_06 = new(pGVar15);
                        this.mIWhisper = this_06;
                        return;
                    }
                }
            }
            return;
        }
        pPVar16 = PvPManager.Instance;
        bVar2 = pPVar16.IsSeason();
        if (bVar2)
        {
            pPVar16 = PvPManager.Instance;
            bVar2 = pPVar16.IsChangedSeason();
            if (!(bVar2))
            {
                bVar2 = ToMove.IsOpenPVPShop;
                if (bVar2)
                {
                    ToMove.IsOpenPVPShop = false;
                    this.ClickShop();
                }
                TVar22 = ToMove.GetData();
                TStack_80 = TVar22;
                var uVar17 = Inlined.FUN_01c25044(TStack_80);
                if (!uVar17)
                {
                    bVar2 = true;
                    DJGCFHHJPLL = eSTATE.BATTLE;
                }
                else
                {
                    if ((TVar22.mValue2) == (2))
                    {
                        DJGCFHHJPLL = eSTATE.RANK;
                    }
                    else
                    {
                        if (((TVar22.mValue1) != (3000)) && ((TVar22.mValue1) != (0)))
                        {
                            DJGCFHHJPLL = eSTATE.RIVAL;
                            bVar2 = true;
                            goto LAB_01a62090;
                        }
                        pPVar16 = PvPManager.Instance;
                        GVar4 = pPVar16.mPvpState;
                        if ((GVar4) != (EPVP_STATE.REVENGE))
                        {
                            bVar2 = true;
                            DJGCFHHJPLL = eSTATE.BATTLE;
                            goto LAB_01a62090;
                        }
                        DJGCFHHJPLL = eSTATE.RECORD;
                    }
                    bVar2 = false;
                }
                goto LAB_01a62090;
            }
            DJGCFHHJPLL = eSTATE.RECORD;
        }
        else
        {
            TVar22 = ToMove.GetData();
            TStack_70 = TVar22;
            var uVar17 = Inlined.FUN_01c25044(TStack_70);
            if (!uVar17 || ((TVar22.mValue1) == (0)) || (TVar22.mValue1) == (3000))
            {
                DJGCFHHJPLL = eSTATE.RANK;
            }
            else
            {
                DJGCFHHJPLL = eSTATE.RIVAL;
            }
        }
        bVar2 = true;
    LAB_01a62090:
        this.SetState(DJGCFHHJPLL, bVar2);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_chat");
        pUVar8 = pTVar5.GetComponent<UIButton>();
        pLVar21 = pUVar8.onClick;
        EventDelegate.Set(pLVar21, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pUVar6 = UIManager.Instance;
        if ((pUVar6) != (null))
        {
            this_05 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
            pTVar5 = pUVar8.transform;
            this_05.Init_1(pTVar5, UI_ChatBar.eCHAT_TYPE.TYPE_C);
            this_05.SetPanelDepth(4);
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("UI_Pvp_Profile/Group_Rank/Base");
            this_05.SetLeftAnchor(pTVar5, UI_ChatBar.eCHAT_TYPE.TYPE_C, 1);
            pTVar5 = pUVar8.transform;
            if ((pTVar5) != (null))
            {
                pTVar5 = pTVar5.Find("Background/Badge");
                if ((pTVar5) != (null))
                {
                    pGVar15 = pTVar5.gameObject;
                    this.NELPNOHAGDB = pGVar15;
                    this_06 = new(pGVar15);
                    this.mIWhisper = this_06;
                    return;
                }
            }
        }
    }

    public void Update()
    {
        var uVar3 = this.FJAAKEKOLEL.Equals(new BattleInfo());
        if (!uVar3)
        {
            this.CheckRemainTime();
        }
        return;
    }

    public void OnDestroy()
    {
        PvPManager this_00;
        IWhisperBadge pIVar6;

        this_00 = PvPManager.Instance;
        this_00.mShowRefreshList = false;
        pIVar6 = this.mIWhisper;
        if ((pIVar6) == (null))
        {
            return;
        }
        pIVar6.Unsubscribe();
        return;
    }

    public override void CustomBackFunction()
    {
        var uVar3 = this.FJAAKEKOLEL.Equals(new BattleInfo());
        if (!uVar3)
        {
            this.ClickClose();
        }
        return;
    }

    public void CheckRemainTime()
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        string BCAGOMIEDPN;
        PvPManager this_00;
        Transform pTVar7;
        GameObject pGVar8;
        long INDNKFEEBAG;
        UILabel this_01;
        TimeSpan TStack_48;
        int uStack_54;
        int uStack_58;
        int uStack_5c;

        INDNKFEEBAG = this.BLFNDBABPGJ.mEnd_time;
        TStack_48 = ServerTimeInfo.TempGetRemainTimeSpan(INDNKFEEBAG);
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0043");
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("common0044");
        pTVar3 = TableManager.Instance;
        pSVar6 = pTVar3.GetDescription("common0045");
        pTVar3 = TableManager.Instance;
        BCAGOMIEDPN = pTVar3.GetDescription("common0046");
        this_00 = PvPManager.Instance;
        bVar1 = this_00.IsSeason();
        if (bVar1)
        {
            iVar2 = Inlined.FUN_00fafb4c(TStack_48);
            pTVar7 = this.COHGOPFOMPL.transform;
            pTVar7 = pTVar7.parent;
            pGVar8 = pTVar7.gameObject;
            pGVar8.SetActive(true);
            this_01 = this.COHGOPFOMPL;
            if ((iVar2) < (1))
            {
                uStack_54 = Inlined.FUN_00fafb78(TStack_48);
                uStack_58 = Inlined.FUN_00fafbc0(TStack_48);
                uStack_5c = Inlined.FUN_00fafc08(TStack_48);
                pSVar4 = pSVar5;
                pSVar5 = pSVar6;
            }
            else
            {
                uStack_54 = Inlined.FUN_00fafb4c(TStack_48);
                uStack_58 = Inlined.FUN_00fafb78(TStack_48);
                uStack_5c = Inlined.FUN_00fafbc0(TStack_48);
                BCAGOMIEDPN = pSVar6;
            }
            pSVar4 = UtilityClass.StrFormat_5("{0}{3}{1}{4}{2}{5}", uStack_54, uStack_58, uStack_5c, pSVar4, pSVar5, BCAGOMIEDPN);
            this_01.text = pSVar4;
        }
        else
        {
            pTVar7 = this.COHGOPFOMPL.transform;
            pTVar7 = pTVar7.parent;
            pGVar8 = pTVar7.gameObject;
            pGVar8.SetActive(false);
        }
        return;
    }

    public void ClickClose()
    {
        bool bVar1;
        PvPManager pPVar2;
        UIManager this_00;
        IWhisperBadge pIVar8;

        if ((this._NKHBHBLILCE_k__BackingField) == eSTATE.DEFENSE)
        {
            pPVar2 = PvPManager.Instance;
            bVar1 = pPVar2.IsNotPlacement();
            if (bVar1)
            {
                this.ShowPlacementPopup();
                return;
            }
        }
        pIVar8 = this.mIWhisper;
        if ((pIVar8) != (null))
        {
            pIVar8.Unsubscribe();
        }
        pPVar2 = PvPManager.Instance;
        pPVar2.SaveBattleDeck();
        this_00 = UIManager.Instance;
        this_00.GoPrevMainUI();
        return;
    }

    public void ClickNexus()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("PVPDetail", "Nexus");
        if (!(bVar1))
        {
            this_01 = UIManager.Instance;
            this_01.CreateSubUI(UIManager.eSUB_UI.UI_Nexus_Setting);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ClickShop()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        IEnumerator routine;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("PVPDetail", "Shop");
        if (!(bVar1))
        {
            if ((this.MHBLCLAHCCH) != (false))
            {
                return;
            }
            this.MHBLCLAHCCH = true;
            routine = this.StartShowShop();
            this.StartCoroutine(routine);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void InitButtons()
    {
        bool bVar1;
        int iVar2;
        List<UIButton> this_00;
        Transform pTVar3;
        string pSVar4;
        UIButton item;
        List<GameObject> this_03;
        GameObject pGVar5;
        PvPManager pPVar6;
        UIButton pDVar7;
        UILabel pUVar8;
        TableManager pTVar9;
        List<EventDelegate> GKMEFHBPPKM;
        int iVar10;
        int iStack_64;

        this_00 = new();
        iVar10 = 0;
        do
        {
            pTVar3 = this.transform;
            iStack_64 = iVar10;
            pSVar4 = UtilityClass.StrFormat("UI_Pvp_Bottom/Tab_{0}", iStack_64);
            pTVar3 = pTVar3.Find(pSVar4);
            item = pTVar3.GetComponent<UIButton>();
            var nIndex = iVar10;
            GKMEFHBPPKM = item.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                this.SetState((eSTATE)nIndex, false);
                return;
            });
            this_00.Add(item);
            iVar10 = (iVar10) + (1);
        } while ((iVar10) != (5));
        this_03 = new();
        this.KLHJMCIJAFN = this_03;
        iVar10 = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (iVar10))
            {
                break;
            }
            pDVar7 = this_00[iVar10];
            pTVar3 = pDVar7.transform;
            pTVar3 = pTVar3.Find("Checkmark");
            var pDVar7_00 = pTVar3.gameObject;
            UtilityClass.SetActiveSafe(pDVar7_00, false);
            this.KLHJMCIJAFN.Add(pDVar7_00);
            iVar10 = (iVar10) + (1);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Pvp_Bottom/Tab_0/Lock");
        pGVar5 = pTVar3.gameObject;
        pPVar6 = PvPManager.Instance;
        bVar1 = pPVar6.IsSeason();
        pGVar5.SetActive(!bVar1);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Pvp_Bottom/Tab_3/Lock");
        pGVar5 = pTVar3.gameObject;
        pPVar6 = PvPManager.Instance;
        bVar1 = pPVar6.IsSeason();
        pGVar5.SetActive(!bVar1);
        pDVar7 = this_00[0];
        pTVar3 = pDVar7.transform;
        pTVar3 = pTVar3.Find("Label_Fight");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("rankgame_0002");
        pUVar8.text = pSVar4;
        pDVar7 = this_00[1];
        pTVar3 = pDVar7.transform;
        pTVar3 = pTVar3.Find("Label_Fight");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("rankgame_0005");
        pUVar8.text = pSVar4;
        pDVar7 = this_00[2];
        pTVar3 = pDVar7.transform;
        pTVar3 = pTVar3.Find("Label_Fight");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("rankgame_0003");
        pUVar8.text = pSVar4;
        pDVar7 = this_00[3];
        pTVar3 = pDVar7.transform;
        pTVar3 = pTVar3.Find("Label_Fight");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("rankgame_0004");
        pUVar8.text = pSVar4;
        pDVar7 = this_00[4];
        pTVar3 = pDVar7.transform;
        pTVar3 = pTVar3.Find("Label_Fight");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar4 = pTVar9.GetDescription("rankgame_0006");
        pUVar8.text = pSVar4;
        return;
    }

    public void InitDaily()
    {
        bool bVar1;
        GameObject[] pGVar2;
        GameObject pGVar4;
        Transform pTVar7;
        UIButton pUVar8;
        UILabel this_01;
        TableManager this_02;
        string pSVar9;
        List<EventDelegate> GKMEFHBPPKM;
        Daily pUVar10;
        int uVar11;
        int uStack_68;
        int uStack_64;

        pUVar10 = this.MLELHAJKDOG;
        pUVar10.mGoPoints = null;
        this.MLELHAJKDOG.mGoCheckPoints = null;
        pGVar2 = new GameObject[10];
        pUVar10.mGoPoints = pGVar2;
        pGVar2 = new GameObject[10];
        this.MLELHAJKDOG.mGoCheckPoints = pGVar2;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar10.mGoPoints.Length) <= (uVar11))
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("UI_Pvp_Profile/Data_DailyReward/UI_Pvp_Btn_Reward");
                pUVar8 = pTVar7.GetComponent<UIButton>();
                GKMEFHBPPKM = pUVar8.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.ClickReward);
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("UI_Pvp_Profile/Data_DailyReward/Label_Season");
                this_01 = pTVar7.GetComponent<UILabel>();
                this_02 = TableManager.Instance;
                pSVar9 = this_02.GetDescription("arena_0083");
                this_01.text = pSVar9;
                return;
            }
            pGVar2 = this.MLELHAJKDOG.mGoPoints;
            pTVar7 = this.transform;
            uStack_64 = uVar11;
            pSVar9 = UtilityClass.StrFormat("UI_Pvp_Profile/Data_DailyReward/Group_Check/0{0}", uStack_64);
            pTVar7 = pTVar7.Find(pSVar9);
            pGVar4 = pTVar7.gameObject;
            pGVar2[uVar11] = pGVar4;
            pGVar2 = pUVar10.mGoPoints;
            UtilityClass.SetActiveSafe(pGVar2[uVar11], false);
            pGVar2 = pUVar10.mGoPoints;
            if ((pGVar2[uVar11]) == (null))
            {
                break;
            }
            pTVar7 = pGVar2[uVar11].transform;
            pTVar7 = pTVar7.parent;
            uStack_68 = uVar11;
            pSVar9 = UtilityClass.StrFormat("Point0{0}", uStack_68);
            pTVar7 = pTVar7.Find(pSVar9);
            pGVar2 = this.MLELHAJKDOG.mGoCheckPoints;
            bVar1 = pTVar7 != null;
            pGVar4 = null;
            if (bVar1)
            {
                pGVar4 = pTVar7.gameObject;
            }
            pGVar2[uVar11] = pGVar4;
            uVar11 = (uVar11) + (1);
        }
    }

    public void SettingChatBar()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_ChatBar this_00;
        Transform pTVar4;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_chat");
        if ((this_00) != (null))
        {
            this_00.Init_1(pTVar4, UI_ChatBar.eCHAT_TYPE.TYPE_C);
            return;
        }
    }

    public void SetState(eSTATE DJGCFHHJPLL, bool FHMBOCNGFDA)
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        string pSVar6;
        CommonMessageBox this_00;
        PvPManager pPVar8;
        UIManager pUVar9;
        GameObject pDVar10;
        UI_Pvp_Battle this_01;
        UI_Pvp_Defense this_02;
        Transform pTVar12;
        List<BattleDeckObj> GHAIBEDAPGN;
        UI_Pvp_Rank this_03;
        UI_Pvp_Record this_04;
        BaseSubUI pBVar16;
        Transform pTVar17;
        int index;
        List<GameObject> this_05;
        eSTATE UStack_64;

        UStack_64 = DJGCFHHJPLL;
        pTVar4 = TableManager.Instance;
        pSVar6 = UStack_64.ToString();
        bVar2 = pTVar4.IsBlockedFunctionControlIntString("PVPDetail", pSVar6);
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            if ((pTVar4) != (null))
            {
                pSVar6 = pTVar4.GetDescription("common_msg0052");
                if ((this_00) != (null))
                {
                    this_00.ShowOk(pSVar6, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        if (((this._NKHBHBLILCE_k__BackingField) == (UStack_64)) && (!(FHMBOCNGFDA)))
        {
            return;
        }
        if ((this._NKHBHBLILCE_k__BackingField) == (eSTATE.DEFENSE))
        {
            pPVar8 = PvPManager.Instance;
            bVar2 = pPVar8.IsNotPlacement();
            if (bVar2)
            {
                if (FHMBOCNGFDA)
                {
                    return;
                }
                this.ShowPlacementPopup();
                return;
            }
        }
        pPVar8 = PvPManager.Instance;
        bVar2 = pPVar8.IsSeason();
        if ((!(bVar2)) && (((UStack_64) == (eSTATE.RECORD)) || ((UStack_64) == (eSTATE.BATTLE))))
        {
            pPVar8 = PvPManager.Instance;
            if ((pPVar8) != (null))
            {
                pPVar8.ShowIsNotSeason(null);
                return;
            }
        }
        if ((this._NKHBHBLILCE_k__BackingField) == eSTATE.DEFENSE)
        {
            pPVar8 = PvPManager.Instance;
            pPVar8.SaveBattleDeck();
        }
        if ((UStack_64) == (eSTATE.BATTLE))
        {
            pUVar9 = UIManager.Instance;
            pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rank);
            if ((UStack_64) != (eSTATE.RECORD))
            {
                pUVar9 = UIManager.Instance;
                pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Record);
                if ((UStack_64) != (eSTATE.RIVAL))
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rival);
                    if ((UStack_64) != (eSTATE.DEFENSE))
                    {
                        pUVar9 = UIManager.Instance;
                        pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                    }
                }
                else
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                }
            }
            else
            {
                pUVar9 = UIManager.Instance;
                pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rival);
                if ((UStack_64) != (eSTATE.DEFENSE))
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                }
            }
        }
        else
        {
            pUVar9 = UIManager.Instance;
            pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Battle);
            if ((UStack_64) != (eSTATE.RANK))
            {
                pUVar9 = UIManager.Instance;
                pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rank);
                if ((UStack_64) != (eSTATE.RECORD))
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Record);
                    if ((UStack_64) != (eSTATE.RIVAL))
                    {
                        pUVar9 = UIManager.Instance;
                        pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rival);
                        if ((UStack_64) != (eSTATE.DEFENSE))
                        {
                            pUVar9 = UIManager.Instance;
                            pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                        }
                    }
                    else
                    {
                        pUVar9 = UIManager.Instance;
                        pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                    }
                }
                else
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rival);
                    if ((UStack_64) != (eSTATE.DEFENSE))
                    {
                        pUVar9 = UIManager.Instance;
                        pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                    }
                }
            }
            else
            {
                pUVar9 = UIManager.Instance;
                pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Record);
                if ((UStack_64) != (eSTATE.RIVAL))
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Rival);
                    if ((UStack_64) != (eSTATE.DEFENSE))
                    {
                        pUVar9 = UIManager.Instance;
                        pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                    }
                }
                else
                {
                    pUVar9 = UIManager.Instance;
                    pUVar9.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Defense);
                }
            }
        }
        index = 0;
        while (true)
        {
            iVar3 = this.KLHJMCIJAFN.Count;
            this_05 = this.KLHJMCIJAFN;
            if ((iVar3) <= (index))
            {
                break;
            }
            pDVar10 = this_05[index];
            UtilityClass.SetActiveSafe(pDVar10, false);
            index = (index) + (1);
        }
        pDVar10 = this_05[(int)UStack_64];
        UtilityClass.SetActiveSafe(pDVar10, true);
        switch (UStack_64)
        {
            case eSTATE.BATTLE:
                pUVar9 = UIManager.Instance;
                this_01 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Battle) as UI_Pvp_Battle;
                bVar2 = this_01 == null;
                if (bVar2)
                {
                    pUVar9 = UIManager.Instance;
                    this_01 = pUVar9.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Battle) as UI_Pvp_Battle;
                    pTVar17 = this_01.transform;
                    pTVar12 = this.transform;
                    pTVar17.parent = pTVar12;
                }
                var uStack_120 = this.FJAAKEKOLEL.mMyRank;
                var GStack_90 = uStack_120;
                this_01.SetData(GStack_90, this.FJAAKEKOLEL.mBattleListDatas);
                break;
            case eSTATE.RIVAL:
                pUVar9 = UIManager.Instance;
                pBVar16 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Rival) as UI_Pvp_Rival;
                bVar2 = pBVar16 == null;
                if (bVar2)
                {
                    pUVar9 = UIManager.Instance;
                    pBVar16 = pUVar9.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Rival) as UI_Pvp_Rival;
                    pTVar17 = pBVar16.transform;
                    pTVar12 = this.transform;
                    pTVar17.parent = pTVar12;
                }
                break;
            case eSTATE.RANK:
                pUVar9 = UIManager.Instance;
                this_03 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Rank) as UI_Pvp_Rank;
                bVar2 = this_03 == null;
                if (bVar2)
                {
                    pUVar9 = UIManager.Instance;
                    this_03 = pUVar9.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Rank) as UI_Pvp_Rank;
                    pTVar17 = this_03.transform;
                    pTVar12 = this.transform;
                    pTVar17.parent = pTVar12;
                }
                this_03.SetData();
                break;
            case eSTATE.RECORD:
                pUVar9 = UIManager.Instance;
                this_04 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Record) as UI_Pvp_Record;
                bVar2 = this_04 == null;
                if (bVar2)
                {
                    pUVar9 = UIManager.Instance;
                    this_04 = pUVar9.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Record) as UI_Pvp_Record;
                    pTVar17 = this_04.transform;
                    pTVar12 = this.transform;
                    pTVar17.parent = pTVar12;
                }
                this_04.SetData();
                var uVar14 = this.FJAAKEKOLEL.Equals(new BattleInfo());
                if (!uVar14)
                {
                    pPVar8 = PvPManager.Instance;
                    bVar2 = pPVar8.IsChangedSeason();
                    if (bVar2)
                    {
                        pUVar9 = UIManager.Instance;
                        var _ = pUVar9.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_NewSeason) as UI_Pvp_Popup_NewSeason;
                    }
                }
                break;
            case eSTATE.DEFENSE:
                pUVar9 = UIManager.Instance;
                this_02 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Defense) as UI_Pvp_Defense;
                bVar2 = this_02 == null;
                if (bVar2)
                {
                    pUVar9 = UIManager.Instance;
                    this_02 = pUVar9.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Defense) as UI_Pvp_Defense;
                    this_02.Init();
                    pTVar17 = this_02.transform;
                    pTVar12 = this.transform;
                    pTVar17.parent = pTVar12;
                }
                pPVar8 = PvPManager.Instance;
                GHAIBEDAPGN = pPVar8.GetBattleDeckObjs();
                this_02.SetData(GHAIBEDAPGN);
                break;
        }
        this._NKHBHBLILCE_k__BackingField = UStack_64;
        pTVar17 = this.transform;
        UtilityClass.ChangeLayersRecursively(pTVar17, "UI_Pvp");
        return;
    }

    public void ClickReward()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_DailyVictoryReward);
        return;
    }

    public void ShowPlacementPopup()
    {
        TableManager this_00;
        string NIALLLEJJJA;
        CommonMessageBox this_01;

        this_00 = TableManager.Instance;
        NIALLLEJJJA = this_00.GetDescription("rankgame_def00");
        this_01 = CommonMessageBox.Instance;
        this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public IEnumerator StartShowShop()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        UIManager this_01;
        UI_Shop_Honor this_02;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
                this_02.Set(UI_Shop_Honor.eTYPE.HONOR, () =>
                {
                    this.MHBLCLAHCCH = false;
                    return;
                });
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.3f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void SetData(BattleInfo OCIMCLKAHPF)
    {
        this.FJAAKEKOLEL = OCIMCLKAHPF;
        this.SetState(this._NKHBHBLILCE_k__BackingField, true);
        this.SetInfos();
        var auStack_a8 = OCIMCLKAHPF;
        var auStack_c0 = auStack_a8.mBattleDailMissionObj;
        this.SetDaily(auStack_c0);
        return;
    }

    public void SetDaily(BattleDailyMissionObj AFECKGCGAMB)
    {
        int iVar1;
        bool bVar2;
        GameObject BGPFPBHEKJL;
        GameObject x;
        GameObject[] pGVar4;
        int uVar5;

        uVar5 = 0;
        while (true)
        {
            pGVar4 = this.MLELHAJKDOG.mGoPoints;
            if ((pGVar4.Length) <= (uVar5))
            {
                return;
            }
            pGVar4 = this.MLELHAJKDOG.mGoPoints;
            if ((pGVar4.Length) <= (uVar5))
            {
                break;
            }
            BGPFPBHEKJL = pGVar4[uVar5];
            iVar1 = AFECKGCGAMB.mBattle_win_count;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar5) < (iVar1));
            pGVar4 = this.MLELHAJKDOG.mGoCheckPoints;
            x = pGVar4[uVar5];
            bVar2 = x != null;
            if (bVar2)
            {
                pGVar4 = this.MLELHAJKDOG.mGoCheckPoints;
                pGVar4[uVar5].SetActive((AFECKGCGAMB.mBattle_win_count) <= (uVar5));
            }
            uVar5 = (uVar5) + (1);
        }
    }

    public void SetInfos()
    {
        int piVar1;
        string pSVar2;
        GameObject pGVar3;
        TableManager pTVar4;
        UILabel pUVar5;
        UISprite this_00;
        PvpGrade GStack_68;

        pUVar5 = this.OEEBKFALDBH;
        piVar1 = this.FJAAKEKOLEL.mMyRank.mScore;
        pSVar2 = Inlined.FUN_024e6208(piVar1, "N0");
        pUVar5.text = pSVar2;
        pGVar3 = this.OEEBKFALDBH.gameObject;
        pGVar3.SetActive(true);
        pUVar5 = this.PCEANLHIDFD;
        pSVar2 = Inlined.FUN_024e6208(this.FJAAKEKOLEL.mMyRank.mRank, "N0");
        pUVar5.text = pSVar2;
        pGVar3 = this.PCEANLHIDFD.gameObject;
        pGVar3.SetActive(true);
        pTVar4 = TableManager.Instance;
        GStack_68 = pTVar4.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
        this_00 = this.BCOELJHJLHC;
        pSVar2 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_68.mPvp_grade);
        this_00.spriteName = pSVar2;
        pGVar3 = this.BCOELJHJLHC.gameObject;
        pGVar3.SetActive(true);
        pUVar5 = this.KHFLALBJNGK;
        pTVar4 = TableManager.Instance;
        pSVar2 = pTVar4.GetDescription(GStack_68.mDescription);
        pUVar5.text = pSVar2;
        pGVar3 = this.KHFLALBJNGK.gameObject;
        pGVar3.SetActive(true);
        return;
    }
}