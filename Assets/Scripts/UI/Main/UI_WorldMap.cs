using Goto;
using Holoville.HOTween;
using Holoville.HOTween.Plugins;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

public class UI_WorldMap : BaseMainUI
{
    public float LIMITED_TIME;
    public float VALID_MOVE_GAP;
    private const float JIBFBJEHGEI = 10000f;
    private const int CMKCOEKKIAB = 3;
    private UIProgressBar BIFIAJFKGKG;
    private RewardStep[] BGAGOALNGIP;
    private Transform LOOBBJGDEEF;
    private bool FCPIPJBNIFG;
    private bool BFAOPFMLCBC;
    private Light IKPNOOJOFLG;
    private float AJKMBFNHHBM;
    private GameObject ACKOHCKEBDN;
    private GameObject ODBJPKEKFPE;
    private GameObject DDFHHCMFGNI;
    private UILabel JGKHDJPEOJD;
    private Vector3 NKLGBADOLOA;
    private Vector3[] GJOEFJPJIJO;
    private Vector3[] IAKNKOFCOLL;
    private Dictionary<GameDefine.ChapterIndex, UIToggle> CNPJEFELDME;
    private Dictionary<GameDefine.ComplexType, UIToggle> BABBEKLOLHF;
    private UI_WorldMap_Planet[] CHAFHPKJEEJ;
    private UI_WorldMap_Element PEAOEJANHII;
    private GameDefine.ChapterIndex NGANLKDILAF;
    private NotifyElement mEvents;
    private UI_ChatBar ILMJFPBPIMB;
    private UI_WorldMap_ClearReward CJJMCEOMJIC;
    private GameObject NELPNOHAGDB;
    private Camera _IBJCBODKMOO_k__BackingField;
    private Transform _NCJMJBGDLNF_k__BackingField;

    private delegate void NotifyElement(EventType OMFLOJFMKNO, int LNENGBAHBKI = 0, int GLENGJKOJPD = 0, Action EGKMHCDECKE = null);

    public enum EventType
    {
        Update_Previous = 0,
        Update = 1,
        MapFx_Change_Complex = 2,
        MapFx_Move_Chapter = 3
    }

    public struct RewardStep
    {
        public GameObject mGoRoot;
        public UILabel mLb_Count;
        public GameObject mGo_Clear;
        public GameObject mGo_ClearFx;
        public UIEventTrigger mEtRewardItem;
        public UISprite mSp_Reward;
        public UILabel mLb_RewardCount;
        public Transform mTrTooltipPos;
    }

    public override void Awake()
    {
        int uVar1;
        float fVar3;
        float fVar4;
        bool bVar9;
        GameDefine.ChapterGroup GVar10;
        ChapterIndex GVar12;
        ComplexType GVar13;
        int iVar14;
        LoadingTimeProfiler pLVar15;
        object[] pGVar16;
        string pSVar17;
        TableManager pTVar18;
        GameInfo pGVar19;
        UI_WorldMap_Planet[] pUVar20;
        Transform pTVar21;
        UIManager pUVar22;
        UI_TopInfo this_00;
        eGOODS[] MKIHBKGJBNC;
        UIButton pUVar24;
        Light pTVar25;
        GameObject pGVar27;
        Transform pTVar29;
        UIToggle pOVar30;
        UI_WorldMap_Planet pUVar32;
        int lVar33;
        UILabel pUVar35;
        UI_ChatBar pUVar36;
        UIToggle this_01;
        RewardStep[] pUVar37;
        UISprite pUVar38;
        UIEventTrigger pUVar39;
        UI_WorldMap_Element pUVar40;
        int uVar41;
        GameInfo this_03;
        UPTutorialManager this_04;
        UI_WorldMap_ClearReward pUVar42;
        List<EventDelegate> pLVar48;
        Vector3[] pVVar49;
        Vector3[] pVVar51;
        Dictionary<ChapterIndex, UIToggle> pDVar53;
        Vector3 VVar54;
        StageStr GStack_490;
        ChapterStr GStack_398;
        ChapterStr GStack_310;
        ChapterStr GStack_288;
        StageStr GStack_200;
        ChapterStr GStack_108;
        UIToggle pUVar24_u;

        GStack_108 = new();
        pLVar15 = LoadingTimeProfiler.Instance;
        pGVar16 = Array.Empty<object>();
        pSVar17 = UtilityClass.StrFormat("UI_WorldMap Awake", pGVar16);
        pLVar15.ProfilingLoad(pSVar17);
        pTVar18 = TableManager.Instance;
        pGVar19 = GameInfo.Instance;
        GVar10 = pGVar19.CurrentChapterGroup;
        var IVar11 = pTVar18.GetChapterMaxCount(GVar10);
        pUVar20 = new UI_WorldMap_Planet[IVar11 + (1)];
        this.CHAFHPKJEEJ = pUVar20;
        pTVar21 = this.transform;
        pTVar21 = pTVar21.Find("UIRoot/Group_Reward/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar21);
        base.Awake();
        pUVar22 = UIManager.Instance;
        this_00 = pUVar22.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pUVar22 = UIManager.Instance;
        pUVar22.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        pTVar21 = this.transform;
        this.LOOBBJGDEEF = pTVar21;
        pTVar21 = pTVar21.Find("MapRoot/MapCamera");
        var pUVar24_c = pTVar21.GetComponent<Camera>();
        this._IBJCBODKMOO_k__BackingField = pUVar24_c;
        pTVar21 = pUVar24_c.transform;
        this._NCJMJBGDLNF_k__BackingField = pTVar21;
        pTVar25 = this.LOOBBJGDEEF.GetComponentInChildren<Light>();
        this.IKPNOOJOFLG = pTVar25;
        pUVar22 = UIManager.Instance;
        pUVar22.SetFovForMoreRatio(this._IBJCBODKMOO_k__BackingField);
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar18 = TableManager.Instance;
            bVar9 = pTVar18.IsBlockedFunctionControl("season2map");
            if (bVar9)
            {
                IVar11 = 1;
                do
                {
                    ChapterIndex paramIndex = (ChapterIndex)IVar11;
                    pSVar17 = UtilityClass.StrFormat("UIRoot/Group_NavigationMap/Toggle_{0}", IVar11);
                    pTVar21 = this.transform;
                    pTVar21 = pTVar21.Find(pSVar17);
                    bVar9 = pTVar21 != null;
                    if (bVar9)
                    {
                        pDVar53 = this.CNPJEFELDME;
                        pUVar24_u = pTVar21.GetComponent<UIToggle>();
                        pDVar53[paramIndex] = pUVar24_u;
                        pOVar30 = this.CNPJEFELDME[paramIndex];
                        var pOVar52 = pOVar30.onChange;
                        EventDelegate.Add(pOVar52, () =>
                        {
                            bool bVar1;
                            UIToggle this_00;
                            Dictionary<ChapterIndex, UIToggle> this_01;

                            this_01 = this.CNPJEFELDME;
                            this_00 = this_01[paramIndex];
                            bVar1 = this_00.value;
                            if (!(bVar1))
                            {
                                return;
                            }
                            this.OnNavigation(paramIndex);
                            return;
                        });
                    }
                    IVar11 = (IVar11) + (1);
                } while ((IVar11) != (9));
                // TODO: lvar33 here was weird. might be wrong.
                lVar33 = 5;
                do
                {
                    pGVar19 = GameInfo.Instance;
                    iVar14 = pGVar19.MaxChapterCount;
                    if ((iVar14) < (lVar33 - 4))
                    {
                        break;
                    }
                    pUVar20 = this.CHAFHPKJEEJ;
                    pUVar32 = this.LoadMap((ChapterIndex)(lVar33 - 4));
                    pUVar20[lVar33 - 4] = pUVar32;
                    lVar33 = (lVar33) + (1);
                } while ((lVar33) != 17);
            }
            else
            {
                pTVar18 = TableManager.Instance;
                pGVar19 = GameInfo.Instance;
                GVar10 = pGVar19.CurrentChapterGroup;
                GVar12 = pTVar18.GetStartChapterIndex(GVar10);
                if ((0) < (IVar11))
                {
                    var IVar47 = 0;
                    do
                    {
                        var IVar2 = (GVar12) + (IVar47);
                        var paramIndex = IVar2;
                        IVar47 = (IVar47) + (1);
                        pSVar17 = UtilityClass.StrFormat("UIRoot/Group_NavigationMap/Toggle_{0}", IVar47);
                        pTVar21 = this.transform;
                        pTVar21 = pTVar21.Find(pSVar17);
                        bVar9 = pTVar21 != null;
                        if (bVar9)
                        {
                            pDVar53 = this.CNPJEFELDME;
                            pUVar24_u = pTVar21.GetComponent<UIToggle>();
                            pDVar53[IVar2] = pUVar24_u;
                            pOVar30 = this.CNPJEFELDME[paramIndex];
                            var pOVar52 = pOVar30.onChange;
                            EventDelegate.Add(pOVar52, () =>
                            {
                                bool bVar1;
                                UIToggle this_00;
                                Dictionary<ChapterIndex, UIToggle> this_01;

                                this_01 = this.CNPJEFELDME;
                                this_00 = this_01[paramIndex];
                                bVar1 = this_00.value;
                                if (!(bVar1))
                                {
                                    return;
                                }
                                this.OnNavigation(paramIndex);
                                return;
                            });
                        }
                    } while ((IVar11) != (IVar47));
                    if ((0) < (IVar11))
                    {
                        uVar41 = 0;
                        do
                        {
                            pUVar20 = this.CHAFHPKJEEJ;
                            pUVar32 = this.LoadMap((GVar12) + (uVar41));
                            uVar1 = (uVar41) + (1);
                            pUVar20[(uVar41) + (1)] = pUVar32;
                            uVar41 = uVar1;
                        } while ((IVar11) != (uVar1));
                    }
                }
            }
        }
        else
        {
            var IVar47 = 1;
            do
            {
                pSVar17 = UtilityClass.StrFormat("UIRoot/Group_NavigationMap/Toggle_{0}", IVar47);
                pTVar21 = this.transform;
                pTVar21 = pTVar21.Find(pSVar17);
                pGVar27 = pTVar21.gameObject;
                pGVar27.SetActive(false);
                IVar47 = (IVar47) + (1);
            } while ((IVar47) != (9));
            pTVar18 = TableManager.Instance;
            pGVar19 = GameInfo.Instance;
            GVar10 = pGVar19.CurrentChapterGroup;
            GVar12 = pTVar18.GetStartChapterIndex(GVar10);
            if ((0) < (IVar11))
            {
                IVar47 = 0;
                do
                {
                    var IVar2 = (GVar12) + (IVar47);
                    var paramIndex = IVar2;
                    IVar47 = (IVar47) + (1);
                    pSVar17 = UtilityClass.StrFormat("UIRoot/Group_NavigationMap/Toggle_{0}", IVar47);
                    pTVar21 = this.transform;
                    pTVar21 = pTVar21.Find(pSVar17);
                    bVar9 = pTVar21 != null;
                    if (bVar9)
                    {
                        pTVar29 = this.transform;
                        pTVar29 = pTVar29.Find(pSVar17);
                        pGVar27 = pTVar29.gameObject;
                        pGVar27.SetActive(true);
                        pDVar53 = this.CNPJEFELDME;
                        pUVar24_u = pTVar21.GetComponent<UIToggle>();
                        pDVar53[IVar2] = pUVar24_u;
                        pOVar30 = this.CNPJEFELDME[paramIndex];
                        var pOVar52 = pOVar30.onChange;
                        EventDelegate.Add(pOVar52, () =>
                        {
                            bool bVar1;
                            UIToggle this_00;
                            Dictionary<ChapterIndex, UIToggle> this_01;

                            this_01 = this.CNPJEFELDME;
                            this_00 = this_01[paramIndex];
                            bVar1 = this_00.value;
                            if (!(bVar1))
                            {
                                return;
                            }
                            this.OnNavigation(paramIndex);
                            return;
                        });
                    }
                } while ((IVar11) != (IVar47));
                if ((0) < (IVar11))
                {
                    uVar41 = 0;
                    do
                    {
                        pUVar20 = this.CHAFHPKJEEJ;
                        pUVar32 = this.LoadMap((GVar12) + (uVar41));
                        uVar1 = (uVar41) + (1);
                        pUVar20[(uVar41) + (1)] = pUVar32;
                        uVar41 = uVar1;
                    } while ((IVar11) != (uVar1));
                }
            }
        }
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Top");
        pTVar29 = pTVar21.Find("Label_Title");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("lobby_0006");
        pUVar35.text = pSVar17;
        pTVar21 = pTVar21.Find("Btn_Back");
        pUVar24 = pTVar21.GetComponent<UIButton>();
        pLVar48 = pUVar24.onClick;
        EventDelegate.Set(pLVar48, this.CustomBackFunction);
        pTVar21 = this.transform;
        pTVar21 = pTVar21.Find("UIRoot/Btn_chat");
        pGVar27 = pTVar21.gameObject;
        pGVar27.SetActive(true);
        pTVar21 = this.transform;
        pTVar21 = pTVar21.Find("UIRoot/Btn_chat");
        pUVar24 = pTVar21.GetComponent<UIButton>();
        pLVar48 = pUVar24.onClick;
        EventDelegate.Set(pLVar48, () =>
        {
            ChatManager this_00;
            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar21 = pUVar24.transform;
        pTVar21 = pTVar21.Find("Background/Badge");
        pGVar27 = pTVar21.gameObject;
        this.NELPNOHAGDB = pGVar27;
        UtilityClass.SetActiveSafe(pGVar27, false);
        pUVar22 = UIManager.Instance;
        pUVar36 = pUVar22.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        this.ILMJFPBPIMB = pUVar36;
        pTVar21 = pUVar24.transform;
        pUVar36.Init_1(pTVar21, UI_ChatBar.eCHAT_TYPE.TYPE_C);
        pUVar36 = this.ILMJFPBPIMB;
        pTVar21 = this.transform;
        pTVar21 = pTVar21.Find("UIRoot/Group_Complex/Button_Story");
        pUVar36.SetLeftAnchor(pTVar21, UI_ChatBar.eCHAT_TYPE.TYPE_C, 1);
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Complex");
        pTVar29 = pTVar21.Find("Toggle_Easy/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0001");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Toggle_Easy/CheckMark/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0001");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Toggle_Easy");
        var pOVar52_1 = pTVar29.GetComponent<UIToggle>();
        // binds pOVar52_1
        EventDelegate.Set(pOVar52_1.onChange, () =>
        {
            bool bVar1;

            bVar1 = pOVar52_1.value;
            if (bVar1)
            {
                this.ChangeComplex(GameDefine.ComplexType.NORMAL, false);
                return;
            }
            return;
        });
        this.BABBEKLOLHF[ComplexType.NORMAL] = pOVar52_1;
        pTVar29 = pTVar21.Find("Toggle_Normal/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0002");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Toggle_Normal/CheckMark/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0002");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Toggle_Normal");
        pUVar24_u = pTVar29.GetComponent<UIToggle>();
        pLVar48 = pUVar24_u.onChange;
        EventDelegate.Set(pLVar48, () =>
        {
            bool bVar1;

            bVar1 = pUVar24_u.value;
            if (bVar1)
            {
                this.ChangeComplex(GameDefine.ComplexType.HARD, false);
                return;
            }
            return;
        });
        this.BABBEKLOLHF[ComplexType.HARD] = pUVar24_u;
        pTVar29 = pTVar21.Find("Toggle_Hard/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0003");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Toggle_Hard/CheckMark/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0003");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Toggle_Hard");
        var pOVar52_2 = pTVar29.GetComponent<UIToggle>();
        EventDelegate.Set(pOVar52_2.onChange, () =>
        {
            bool bVar1;

            bVar1 = pOVar52_2.value;
            if (bVar1)
            {
                this.ChangeComplex(GameDefine.ComplexType.HELL, false);
                return;
            }
            return;
        });
        this.BABBEKLOLHF[ComplexType.HELL] = pOVar52_2;
        pTVar29 = pTVar21.Find("Button_Story");
        pUVar24 = pTVar29.GetComponent<UIButton>();
        pTVar29 = pTVar21.Find("Button_Story/Text");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        this.JGKHDJPEOJD = pUVar35;
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("scenario_replay_btn");
        pUVar35.text = pSVar17;
        pLVar48 = pUVar24.onClick;
        EventDelegate.Set(pLVar48, this.OnStory);
        pGVar27 = pUVar24.gameObject;
        this.ACKOHCKEBDN = pGVar27;
        UtilityClass.SetActiveSafe(pGVar27, true);
        pTVar29 = pTVar21.Find("Button_Story/Dimd");
        pGVar27 = pTVar29.gameObject;
        this.ODBJPKEKFPE = pGVar27;
        UtilityClass.SetActiveSafe(pGVar27, true);
        pTVar29 = pTVar21.Find("Button_Story_Repeat");
        pGVar27 = pTVar29.gameObject;
        this.DDFHHCMFGNI = pGVar27;
        UtilityClass.SetActiveSafe(pGVar27, true);
        pTVar29 = pTVar21.Find("Button_Story_Repeat/Toggle");
        this_01 = pTVar29.GetComponent<UIToggle>();
        var toStoryRepeat = this_01;
        pGVar19 = GameInfo.Instance;
        bVar9 = pGVar19.IsRepeatStory;
        this_01.value = bVar9;
        pLVar48 = toStoryRepeat.onChange;
        EventDelegate.Set(pLVar48, () =>
        {
            bool bVar1;
            GameInfo pGVar2;

            pGVar2 = GameInfo.Instance;
            bVar1 = toStoryRepeat.value;
            pGVar2.IsRepeatStory = bVar1;
            pGVar2 = GameInfo.Instance;
            bVar1 = pGVar2.IsRepeatStory;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.WORLDMAP_REPEAT_STORY, bVar1);
            return;
        });
        pTVar29 = pTVar21.Find("Button_Story_Repeat/Toggle/Checkmark/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0988");
        pUVar35.text = pSVar17;
        pTVar29 = pTVar21.Find("Button_Story_Repeat/Toggle/Background/Label");
        pUVar35 = pTVar29.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("selectstage_0988");
        pUVar35.text = pSVar17;
        pTVar21 = pTVar21.Find("Button_Reward");
        pUVar24 = pTVar21.GetComponent<UIButton>();
        pLVar48 = pUVar24.onClick;
        EventDelegate.Add(pLVar48, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldMap_RewardPopup);
            return;
        });
        pTVar21 = pUVar24.transform;
        pTVar21 = pTVar21.Find("Label_Text");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar17 = pTVar18.GetDescription("cronous_tower_txt_06");
        pUVar35.text = pSVar17;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Guage");
        var pUVar24_2 = pTVar21.GetComponent<UIProgressBar>();
        this.BIFIAJFKGKG = pUVar24_2;
        pUVar37 = new RewardStep[4];
        this.BGAGOALNGIP = pUVar37;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1");
        pGVar27 = pTVar21.gameObject;
        pUVar37[1].mGoRoot = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/GoalCount");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pUVar37[1].mLb_Count = pUVar35;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/Info/Clear");
        pGVar27 = pTVar21.gameObject;
        pUVar37[1].mGo_Clear = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/Info/Fx_ChapterReward");
        pGVar27 = pTVar21.gameObject;
        pUVar37[1].mGo_ClearFx = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/Info/ItemPortrait/Reward/Item");
        pUVar38 = pTVar21.GetComponent<UISprite>();
        pUVar37[1].mSp_Reward = pUVar38;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/Info/ItemPortrait/Reward/Label_Info");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pUVar37[1].mLb_RewardCount = pUVar35;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/Info/ItemPortrait/Reward");
        pUVar39 = pTVar21.GetComponent<UIEventTrigger>();
        pUVar37[1].mEtRewardItem = pUVar39;
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[1].mEtRewardItem;
        pLVar48 = pUVar39.onClick;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardStep(GameDefine.ChapterStr.RewardRankStep.Step1);
        });
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[1].mEtRewardItem;
        pLVar48 = pUVar39.onPress;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardInfo(GameDefine.ChapterStr.RewardRankStep.Step1, true);
        });
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[1].mEtRewardItem;
        pLVar48 = pUVar39.onRelease;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardInfo(GameDefine.ChapterStr.RewardRankStep.Step1, false);
        });
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step1/Info/ItemPortrait/Reward/Tooltip_Position");
        pUVar37[1].mTrTooltipPos = pTVar21;
        pUVar37 = this.BGAGOALNGIP;
        Inlined.FUN_01695794(pUVar37[1]);
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2");
        pGVar27 = pTVar21.gameObject;
        pUVar37[2].mGoRoot = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/GoalCount");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pUVar37[2].mLb_Count = pUVar35;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/Info/Clear");
        pGVar27 = pTVar21.gameObject;
        pUVar37[2].mGo_Clear = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/Info/Fx_ChapterReward");
        pGVar27 = pTVar21.gameObject;
        pUVar37[2].mGo_ClearFx = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/Info/ItemPortrait/Reward/Item");
        pUVar38 = pTVar21.GetComponent<UISprite>();
        pUVar37[2].mSp_Reward = pUVar38;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/Info/ItemPortrait/Reward/Label_Info");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pUVar37[2].mLb_RewardCount = pUVar35;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/Info/ItemPortrait/Reward");
        pUVar39 = pTVar21.GetComponent<UIEventTrigger>();
        pUVar37[2].mEtRewardItem = pUVar39;
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[2].mEtRewardItem;
        pLVar48 = pUVar39.onClick;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardStep(GameDefine.ChapterStr.RewardRankStep.Step2);
        });
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[2].mEtRewardItem;
        pLVar48 = pUVar39.onPress;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardInfo(GameDefine.ChapterStr.RewardRankStep.Step2, true);
        });
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[2].mEtRewardItem;
        pLVar48 = pUVar39.onRelease;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardInfo(GameDefine.ChapterStr.RewardRankStep.Step2, false);
        });
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step2/Info/ItemPortrait/Reward/Tooltip_Position");
        pUVar37[2].mTrTooltipPos = pTVar21;
        pUVar37 = this.BGAGOALNGIP;
        Inlined.FUN_01695794(pUVar37[2]);
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3");
        pGVar27 = pTVar21.gameObject;
        pUVar37[3].mGoRoot = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/GoalCount");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pUVar37[3].mLb_Count = pUVar35;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/Info/Clear");
        pGVar27 = pTVar21.gameObject;
        pUVar37[3].mGo_Clear = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/Info/Fx_ChapterReward");
        pGVar27 = pTVar21.gameObject;
        pUVar37[3].mGo_ClearFx = pGVar27;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/Info/ItemPortrait/Reward/Item");
        pUVar38 = pTVar21.GetComponent<UISprite>();
        pUVar37[3].mSp_Reward = pUVar38;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/Info/ItemPortrait/Reward/Label_Info");
        pUVar35 = pTVar21.GetComponent<UILabel>();
        pUVar37[3].mLb_RewardCount = pUVar35;
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/Info/ItemPortrait/Reward");
        pUVar39 = pTVar21.GetComponent<UIEventTrigger>();
        pUVar37[3].mEtRewardItem = pUVar39;
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[3].mEtRewardItem;
        pLVar48 = pUVar39.onClick;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardStep(GameDefine.ChapterStr.RewardRankStep.Step3);
        });
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[3].mEtRewardItem;
        pLVar48 = pUVar39.onPress;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardInfo(GameDefine.ChapterStr.RewardRankStep.Step3, true);
        });
        pUVar37 = this.BGAGOALNGIP;
        pUVar39 = pUVar37[3].mEtRewardItem;
        pLVar48 = pUVar39.onRelease;
        EventDelegate.Set(pLVar48, () =>
        {
            this.OnRewardInfo(GameDefine.ChapterStr.RewardRankStep.Step3, false);
        });
        pUVar37 = this.BGAGOALNGIP;
        pTVar21 = this.LOOBBJGDEEF.Find("UIRoot/Group_Reward/Step3/Info/ItemPortrait/Reward/Tooltip_Position");
        pUVar37[3].mTrTooltipPos = pTVar21;
        pUVar37 = this.BGAGOALNGIP;
        Inlined.FUN_01695794(pUVar37[3]);
        pUVar22 = UIManager.Instance;
        pUVar40 = pUVar22.CreateSubUI(UIManager.eSUB_UI.UI_WorldMap_Element) as UI_WorldMap_Element;
        this.PEAOEJANHII = pUVar40;
        pUVar40.Init(this.OnNavigation);
        pUVar40 = this.PEAOEJANHII;
        this.mEvents += pUVar40.OnEventHandler;
        pTVar21 = this.LOOBBJGDEEF.Find("MapRoot/Preset");
        bVar9 = pTVar21 != null;
        if (bVar9)
        {
            pVVar51 = this.GJOEFJPJIJO;
            pTVar29 = pTVar21.GetChild(0);
            VVar54 = pTVar29.position;
            pVVar51[0].x = VVar54.x;
            pVVar51[0].y = VVar54.y;
            pVVar51[0].z = VVar54.z;
            pVVar51 = this.GJOEFJPJIJO;
            pTVar29 = pTVar21.GetChild(1);
            VVar54 = pTVar29.position;
            pVVar51[1].x = VVar54.x;
            pVVar51[1].y = VVar54.y;
            pVVar51[1].z = VVar54.z;
            pVVar51 = this.GJOEFJPJIJO;
            pTVar21 = pTVar21.GetChild(2);
            VVar54 = pTVar21.position;
            pVVar51[2].x = VVar54.x;
            pVVar51[2].y = VVar54.y;
            pVVar51[2].z = VVar54.z;
            pVVar49 = this.GJOEFJPJIJO;
            pVVar51 = this.IAKNKOFCOLL;
            fVar3 = pVVar49[2].y;
            fVar4 = pVVar49[2].z;
            pVVar51[0].x = pVVar49[2].x;
            pVVar51[0].y = fVar3;
            pVVar51[0].z = fVar4;
            pVVar49 = this.GJOEFJPJIJO;
            pVVar51 = this.IAKNKOFCOLL;
            fVar3 = pVVar49[1].y;
            fVar4 = pVVar49[1].z;
            pVVar51[1].x = pVVar49[1].x;
            pVVar51[1].y = fVar3;
            pVVar51[1].z = fVar4;
            pVVar49 = this.GJOEFJPJIJO;
            pVVar51 = this.IAKNKOFCOLL;
            fVar3 = pVVar49[0].y;
            fVar4 = pVVar49[0].z;
            pVVar51[2].x = pVVar49[0].x;
            pVVar51[2].y = fVar3;
            pVVar51[2].z = fVar4;
        }
        ToMove.Clear();
        pGVar19 = GameInfo.Instance;
        GStack_108 = pGVar19.CurrentChapter;
        bool uVar41_1 = Inlined.FUN_01a25100(GStack_108);
        if (uVar41_1)
        {
            pGVar19 = GameInfo.Instance;
            var GStack_200_1 = pGVar19.CurrentChapter;
            if ((GStack_200_1.mType) == ChapterType.NormalBattle)
            {
                pGVar19 = GameInfo.Instance;
                GVar13 = pGVar19.CurrentComplex;
                if ((GVar13) != (GameDefine.ComplexType.NONE))
                {
                    pGVar19 = GameInfo.Instance;
                    var GStack_200_3 = pGVar19.CurrentChapter;
                    pGVar19 = GameInfo.Instance;
                    GVar13 = pGVar19.CurrentComplex;
                    this.SetFirstPage((ChapterIndex)GStack_200_3.mChapter_button, GVar13);
                    this_04 = UPTutorialManager.Instance;
                    if ((this_04) != (null))
                    {
                        this_04.CheckRefill();
                        pLVar15 = LoadingTimeProfiler.Instance;
                        pGVar16 = Array.Empty<object>();
                        pSVar17 = UtilityClass.StrFormat("UI_WorldMap Awake", pGVar16);
                        pLVar15.ProfilingLoad(pSVar17);
                        pTVar21 = this.transform;
                        pTVar21 = pTVar21.Find("UIRoot/Btn_Clear_Reward");
                        pGVar27 = pTVar21.gameObject;
                        pUVar42 = pGVar27.AddComponent<UI_WorldMap_ClearReward>();
                        this.CJJMCEOMJIC = pUVar42;
                        return;
                    }
                    return;
                }
            }
        }
        pGVar19 = GameInfo.Instance;
        iVar14 = pGVar19.EnterStageIDForWorldMap;
        pTVar18 = TableManager.Instance;
        GStack_200 = pTVar18.GetStage_1(iVar14);
        var GVar12_1 = GStack_200.mChapter_id;
        pGVar19 = GameInfo.Instance;
        pTVar18 = TableManager.Instance;
        GStack_288 = pTVar18.GetChapter_1(GVar12_1);
        GStack_310 = GStack_288;
        pGVar19.CurrentChapter = GStack_310;
        pGVar19 = GameInfo.Instance;
        GStack_398 = pGVar19.CurrentChapter;
        ChapterStr GStack_200_2 = new();
        if ((GStack_398.mType) == ChapterType.NormalBattle)
        {
            GVar13 = (ComplexType) LocalPlayerData.GetInt(LocalPlayerData.Type.LAST_WORLD_MAP_COMPLEX);
            if ((GVar13) == (GameDefine.ComplexType.NONE))
            {
                this_03 = GameInfo.Instance;
                pGVar19 = GameInfo.Instance;
                GStack_200_2 = pGVar19.CurrentChapter;
                GVar13 = GStack_200_2.mGrade;
            }
            this_03 = GameInfo.Instance;
        }
        else
        {
            this_03 = GameInfo.Instance;
            pGVar19 = GameInfo.Instance;
            GStack_200_2 = pGVar19.CurrentChapter;
            GVar13 = GStack_200_2.mGrade;
        }
        this_03.CurrentComplex = GVar13;
        pGVar19 = GameInfo.Instance;
        GStack_200 = new();
        GStack_490 = GStack_200;
        pGVar19.CurrentStage = GStack_490;
        pGVar19 = GameInfo.Instance;
        GStack_200_2 = pGVar19.CurrentChapter;
        pGVar19 = GameInfo.Instance;
        GVar13 = pGVar19.CurrentComplex;
        this.SetFirstPage((ChapterIndex)GStack_200_2.mChapter_button, GVar13);
        this_04 = UPTutorialManager.Instance;
        if ((this_04) != (null))
        {
            this_04.CheckRefill();
            pLVar15 = LoadingTimeProfiler.Instance;
            pGVar16 = Array.Empty<object>();
            pSVar17 = UtilityClass.StrFormat("UI_WorldMap Awake", pGVar16);
            pLVar15.ProfilingLoad(pSVar17);
            pTVar21 = this.transform;
            pTVar21 = pTVar21.Find("UIRoot/Btn_Clear_Reward");
            pGVar27 = pTVar21.gameObject;
            pUVar42 = pGVar27.AddComponent<UI_WorldMap_ClearReward>();
            this.CJJMCEOMJIC = pUVar42;
            return;
        }
        return;
    }


    public IEnumerator Start()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UPSceneManager this_00;
        SubscribeWhisperBadge this_01;
        UI_WorldMap this_02;
        GameObject DFHNONAEDNG;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_02 = this;
                DKPPOLODFOJ = -(1);
                this_02.UpdateContents();
                this_00 = UPSceneManager.Instance;
                this_00.EndFade(null, 0.5f);
                DFHNONAEDNG = this_02.NELPNOHAGDB;
                this_01 = new(DFHNONAEDNG);
                bVar1 = false;
                this_02.mIWhisper = this_01;
            }
            else if (DKPPOLODFOJ == 0)
            {
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }


    public void OnDestroy()
    {
        UIManager this_00;
        this.StopAllCoroutines();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }


    public void Update()
    {
        bool bVar1;
        Vector3 VVar2;

        bVar1 = UtilityClass.GetMouseButtonDown();
        if (bVar1)
        {
            VVar2 = UtilityClass.GetMousePosition();
            this.OnInputDown(VVar2);
        }
        bVar1 = UtilityClass.GetMouseButtonUp();
        if (bVar1)
        {
            VVar2 = UtilityClass.GetMousePosition();
            this.OnInputUp(VVar2);
            return;
        }
        return;
    }


    public override void CustomBackFunction()
    {
        GameInfo pGVar1;
        UIManager this_00;
        StageStr GStack_330;
        ChapterStr GStack_140;

        pGVar1 = GameInfo.Instance;
        GStack_140 = new();
        pGVar1.CurrentChapter = GStack_140;
        pGVar1 = GameInfo.Instance;
        GStack_330 = new();
        pGVar1.CurrentStage = GStack_330;
        pGVar1 = GameInfo.Instance;
        pGVar1.CurrentComplex = GameDefine.ComplexType.NONE;
        this_00 = UIManager.Instance;
        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
        return;
    }


    public UI_WorldMap()
    {
        Vector3[] pVVar1;
        Dictionary<ChapterIndex, UIToggle> this_00;
        Dictionary<ComplexType, UIToggle> this_01;

        this.LIMITED_TIME = 0.6f;
        this.VALID_MOVE_GAP = 60.0f;
        pVVar1 = new Vector3[3];
        this.GJOEFJPJIJO = pVVar1;
        pVVar1 = new Vector3[3];
        this.IAKNKOFCOLL = pVVar1;
        this_00 = new();
        this.CNPJEFELDME = this_00;
        this_01 = new();
        this.BABBEKLOLHF = this_01;
        return;
    }

    public UI_WorldMap_Planet LoadMap(ChapterIndex IDMNGAEOCBB)
    {
        Vector3 value;
        bool bVar2;
        TableManager this_00;
        bool uVar3;
        UPResourceManager this_01;
        GameObject x;
        Transform pTVar4;
        Transform value_00;
        Transform this_02;
        UI_WorldMap_Parameter JPJMAICOPIE;
        UI_WorldMap_Planet this_03;
        Vector3 VVar7;
        Quaternion value_01;
        ChapterStr GStack_170;
        ChapterStr GStack_e8;

        GStack_e8 = new();
        this_00 = TableManager.Instance;
        GStack_170 = this_00.GetChapter(GameDefine.ChapterType.NormalBattle, IDMNGAEOCBB, GameDefine.ComplexType.NORMAL);
        GStack_e8 = GStack_170;
        uVar3 = Inlined.FUN_01a25100(GStack_e8);
        if (!uVar3)
        {
            LogClass.DebugLogWarning("ë§µ ë¡?ë??ì?? ì±?í?° ì ?ë³´ ì?´ì??", null);
        }
        this_01 = UPResourceManager.Instance;
        x = this_01.LoadResource<GameObject>(GStack_e8.mMapResourceName, null, -(1), null, UPSoundManager.Type.None);
        bVar2 = x != null;
        this_03 = null;
        if (bVar2)
        {
            pTVar4 = x.transform;
            value_00 = this.LOOBBJGDEEF.Find("MapRoot/MapObjects");
            pTVar4.parent = value_00;
            this_02 = x.transform;
            VVar7.x = this.CalcMapCameraOffset(IDMNGAEOCBB);
            value = new(VVar7.x, 0, 0);
            this_02.localPosition = value;
            pTVar4 = x.transform;
            value_01 = Quaternion.identity;
            pTVar4.localRotation = value_01;
            pTVar4 = x.transform;
            VVar7 = Vector3.one;
            VVar7 = VVar7 * 640.0f;
            pTVar4.localScale = VVar7;
            this_03 = x.AddComponent<UI_WorldMap_Planet>();
            JPJMAICOPIE = x.GetComponent<UI_WorldMap_Parameter>();
            this_03.SetData(IDMNGAEOCBB, this._IBJCBODKMOO_k__BackingField, JPJMAICOPIE);
            this.mEvents += this_03.OnEventHandler;
        }
        return this_03;
    }

    public void OnInputDown(Vector3 AOBHAHKJLNJ)
    {
        bool bVar1;
        UPTutorialManager pUVar2;
        float fVar3;

        bVar1 = UICamera.isOverUI;
        if (!(bVar1))
        {
            pUVar2 = UPTutorialManager.Instance;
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
        }
        return;
    }

    public void OnInputUp(Vector3 AOBHAHKJLNJ)
    {
        ChapterIndex GKMBPABFCML;
        bool bVar1;
        ComplexType LNIJFEPBLEF;
        UPTutorialManager this_00;
        GameInfo pGVar2;
        GameInfo this_01;
        GameDefine.ChapterGroup FKNEFHFIEGN;
        int iVar3;
        float fVar4;
        Vector3 VVar5;
        float fStack_54;

        fStack_54 = AOBHAHKJLNJ.magnitude;
        bVar1 = Inlined.CompareFloat(fStack_54, 0.0f);
        if (!bVar1 && this.FCPIPJBNIFG == false && this.BFAOPFMLCBC == false)
        {
            this_00 = UPTutorialManager.Instance;
            bVar1 = this_00.IsRunning;
            if ((!(bVar1)) && Time.realtimeSinceStartup - this.AJKMBFNHHBM < this.LIMITED_TIME)
            {
                fVar4 = (AOBHAHKJLNJ.x) - (this.NKLGBADOLOA.x);
                if ((this.VALID_MOVE_GAP) < (Mathf.Abs(fVar4)))
                {
                    pGVar2 = GameInfo.Instance;
                    if ((pGVar2) != (null))
                    {
                        FKNEFHFIEGN = GameDefine.ChapterGroup.NONE;
                        // ????
                        //FKNEFHFIEGN = pGVar2.CurrentChapterGroup;
                        iVar3 = -(1);
                        if ((fVar4) < (0.0))
                        {
                            iVar3 = 1;
                        }
                        this.MoveChapter(FKNEFHFIEGN, (this.NGANLKDILAF) + (iVar3), true);
                        return;
                    }
                }
            }
            pGVar2 = GameInfo.Instance;
            GKMBPABFCML = this.NGANLKDILAF;
            this_01 = GameInfo.Instance;
            LNIJFEPBLEF = this_01.CurrentComplex;
            bVar1 = pGVar2.IsValidChapter(GKMBPABFCML, LNIJFEPBLEF);
            if (bVar1)
            {
                this.RayToButton(AOBHAHKJLNJ);
            }
            VVar5 = Vector3.zero;
            this.NKLGBADOLOA.x = VVar5.x;
            this.NKLGBADOLOA.y = VVar5.y;
            this.NKLGBADOLOA.z = VVar5.z;
            this.AJKMBFNHHBM = 0.0f;
        }
        return;
    }

    public void OnNavigation(ChapterIndex GKMBPABFCML)
    {
        bool bVar1;
        TableManager this_00;
        GameInfo this_01;
        GameDefine.ChapterGroup FKNEFHFIEGN;

        if ((LocalPlayerData.mSeason2) == (false))
        {
            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("season2map");
            // ???? FKNEFHFIEGN = pSVar2;
            FKNEFHFIEGN = GameDefine.ChapterGroup.NONE;
            if (bVar1)
            {
                this.MoveChapter(FKNEFHFIEGN, GKMBPABFCML, false);
                return;
            }
        }
        this_01 = GameInfo.Instance;
        FKNEFHFIEGN = GameDefine.ChapterGroup.NONE;
        // ????
        //FKNEFHFIEGN = this_01.CurrentChapterGroup;
        this.MoveChapter(FKNEFHFIEGN, GKMBPABFCML, false);
        return;
    }

    public void OnStory()
    {
        bool bVar1;
        GameInfo this_00;
        ChapterStr GStack_a8;

        bVar1 = this.ODBJPKEKFPE.activeSelf;
        if (!(bVar1))
        {
            this_00 = GameInfo.Instance;
            GStack_a8 = this_00.CurrentChapter;
            Story.Manager.ShowDirect((GStack_a8.mID) * (10), Story.Enum.MainType.ChapterStory, null);
        }
        return;
    }

    public void SelectStage(ChapterStr PGMCCKBHNJN, StageStr KGLIBNHAPHA, ComplexType LNIJFEPBLEF)
    {
        int uVar1;
        int iVar2;
        bool bVar3;
        GameDefine.ChapterGroup HKOKDPMCGKH;
        ChapterIndex GVar4;
        TableManager pTVar5;
        GameInfo this_00;
        UI_WorldMap_Planet ppUVar7;
        UI_WorldMap_Planet[] pUVar8;
        int iVar9;

        iVar2 = PGMCCKBHNJN.mChapter_button;
        this.NGANLKDILAF = (ChapterIndex)iVar2;
        if ((iVar2) == (0))
        {
            LogClass.DebugLogError("focus chapter is none!!", null);
            return;
        }
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar5 = TableManager.Instance;
            bVar3 = pTVar5.IsBlockedFunctionControl("season2map");
            if (bVar3)
            {
                pUVar8 = this.CHAFHPKJEEJ;
                ppUVar7 = pUVar8[(int)this.NGANLKDILAF];
                // note: unsure if correct, this was previously `ppUVar7[4]` which i applied as `pUVar8[uVar1]` directly
                if ((ppUVar7) != (null))
                {
                    ppUVar7.HitResult(KGLIBNHAPHA.mStage_button);
                    return;
                }
                return;
            }
            iVar9 = (int)this.NGANLKDILAF;
        }
        else
        {
            iVar9 = (int)this.NGANLKDILAF;
        }
        pTVar5 = TableManager.Instance;
        this_00 = GameInfo.Instance;
        HKOKDPMCGKH = this_00.CurrentChapterGroup;
        GVar4 = pTVar5.GetStartChapterIndex(HKOKDPMCGKH);
        pUVar8 = this.CHAFHPKJEEJ;
        uVar1 = ((iVar9) - ((int)GVar4)) + (1);
        ppUVar7 = pUVar8[uVar1];
        // note: unsure if correct, this was previously `ppUVar7[4]` which i applied as `pUVar8[uVar1]` directly
        if ((ppUVar7) != (null))
        {
            ppUVar7.HitResult(KGLIBNHAPHA.mStage_button);
            return;
        }
        return;
    }

    public void SetFirstPage(ChapterIndex LEOPLJIKEPI, ComplexType GEEGHNBBNDO)
    {
        Vector3 b;
        bool bVar2;
        GameDefine.ChapterGroup GVar3;
        ChapterIndex GVar4;
        ChapterIndex GVar5;
        int iVar6;
        int iVar7;
        ComplexType GEEGHNBBNDO_00;
        TableManager pTVar8;
        GameInfo pGVar9;
        Transform this_00;
        UIToggle this_01;
        Transform this_02;
        Vector3 VVar11;
        Vector3 other;
        ChapterStr GStack_338;
        ChapterStr GStack_2b0;
        Vector3 VStack_1a0;
        ChapterStr GStack_190;

        this.NGANLKDILAF = 0;
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar8 = TableManager.Instance;
            bVar2 = pTVar8.IsBlockedFunctionControl("season2map");
            if (bVar2)
            {
                GVar5 = GameDefine.ChapterIndex.Chapter1;
                GVar4 = GameDefine.ChapterIndex.Chapter8;
            }
            else
            {
                pTVar8 = TableManager.Instance;
                pGVar9 = GameInfo.Instance;
                GVar3 = pGVar9.CurrentChapterGroup;
                GVar4 = pTVar8.GetEndChapterIndex(GVar3);
                pTVar8 = TableManager.Instance;
                pGVar9 = GameInfo.Instance;
                GVar3 = pGVar9.CurrentChapterGroup;
                GVar5 = pTVar8.GetStartChapterIndex(GVar3);
            }
            iVar6 = Mathf.Min((int)GVar4, (int)LEOPLJIKEPI);
            iVar6 = Mathf.Max((int)GVar5, iVar6);
            pGVar9 = GameInfo.Instance;
            GStack_190 = pGVar9.CurrentChapter;
            if ((GStack_190.mType) == ChapterType.NormalBattle)
            {
                iVar7 = LocalPlayerData.GetInt(LocalPlayerData.Type.LAST_WORLD_MAP_CHAPTER);
                if ((iVar7) != (0))
                {
                    this.NGANLKDILAF = (ChapterIndex)iVar7;
                    pTVar8 = TableManager.Instance;
                    pGVar9 = GameInfo.Instance;
                    GVar3 = pGVar9.CurrentChapterGroup;
                    GVar4 = pTVar8.GetEndChapterIndex(GVar3);
                    if ((iVar7) <= ((int)GVar4))
                    {
                        this.PEAOEJANHII.Hide(false);
                        this_02 = this._NCJMJBGDLNF_k__BackingField;
                        this_00 = this_02;
                        VVar11 = this_02.localPosition;
                        other.x = this.CalcMapCameraOffset(this.NGANLKDILAF);
                        VStack_1a0 = new(other.x, 0, 0);
                        b.z = VStack_1a0.z;
                        b.x = VStack_1a0.x;
                        b.y = VStack_1a0.y;
                        VVar11 = VVar11 + b;
                        this_02.localPosition = VVar11;
                        this.ChangeLightValues(false);
                        pGVar9 = GameInfo.Instance;
                        pGVar9.CurrentComplex = GEEGHNBBNDO;
                        this.mEvents.Invoke(UI_WorldMap.EventType.MapFx_Change_Complex, (int)this.NGANLKDILAF, (int)GEEGHNBBNDO, null);
                        pTVar8 = TableManager.Instance;
                        GVar4 = this.NGANLKDILAF;
                        pGVar9 = GameInfo.Instance;
                        GEEGHNBBNDO_00 = pGVar9.CurrentComplex;
                        GStack_190 = pTVar8.GetChapter(GameDefine.ChapterType.NormalBattle, GVar4, GEEGHNBBNDO_00);
                        var auStack_108_1 = GStack_190;
                        pGVar9 = GameInfo.Instance;
                        var auStack_228_1 = auStack_108_1;
                        GStack_2b0 = auStack_228_1;
                        pGVar9.CurrentChapter = GStack_2b0;
                        GStack_338 = auStack_108_1;
                        this.UpdateReward(GStack_338);
                        this_01 = this.BABBEKLOLHF[GEEGHNBBNDO];
                        this_01.value = true;
                        return;
                    }
                }
            }
        }
        else
        {
            pTVar8 = TableManager.Instance;
            pGVar9 = GameInfo.Instance;
            GVar3 = pGVar9.CurrentChapterGroup;
            GVar4 = pTVar8.GetEndChapterIndex(GVar3);
            pTVar8 = TableManager.Instance;
            pGVar9 = GameInfo.Instance;
            GVar3 = pGVar9.CurrentChapterGroup;
            GVar5 = pTVar8.GetStartChapterIndex(GVar3);
            iVar6 = Mathf.Min((int)GVar4, (int)LEOPLJIKEPI);
            iVar6 = Mathf.Max((int)GVar5, iVar6);
            pGVar9 = GameInfo.Instance;
            GStack_190 = pGVar9.CurrentChapter;
            if ((GStack_190.mType) == ChapterType.NormalBattle)
            {
                iVar7 = LocalPlayerData.GetInt(LocalPlayerData.Type.LAST_WORLD_MAP_CHAPTER);
                bVar2 = true;
                if ((((int)GVar5) <= (iVar7)) && ((iVar7) != (0)))
                {
                    bVar2 = (((int)GVar4) - (iVar7)) < (0);
                }
                if ((bVar2) == (((((int)GVar5) <= (iVar7)) && ((iVar7) != (0))) && (Inlined.SBORROW4((int)GVar4, iVar7))))
                {
                    iVar6 = iVar7;
                }
            }
        }
        this.NGANLKDILAF = (ChapterIndex)iVar6;
        this.PEAOEJANHII.Hide(false);
        this_02 = this._NCJMJBGDLNF_k__BackingField;
        this_00 = this_02;
        VVar11 = this_02.localPosition;
        other.x = this.CalcMapCameraOffset(this.NGANLKDILAF);
        VStack_1a0 = new(other.x, 0, 0);
        b.z = VStack_1a0.z;
        b.x = VStack_1a0.x;
        b.y = VStack_1a0.y;
        VVar11 = VVar11 + b;
        this_02.localPosition = VVar11;
        this.ChangeLightValues(false);
        pGVar9 = GameInfo.Instance;
        pGVar9.CurrentComplex = GEEGHNBBNDO;
        this.mEvents.Invoke(UI_WorldMap.EventType.MapFx_Change_Complex, (int)this.NGANLKDILAF, (int)GEEGHNBBNDO, null);
        pTVar8 = TableManager.Instance;
        GVar4 = this.NGANLKDILAF;
        pGVar9 = GameInfo.Instance;
        GEEGHNBBNDO_00 = pGVar9.CurrentComplex;
        GStack_190 = pTVar8.GetChapter(GameDefine.ChapterType.NormalBattle, GVar4, GEEGHNBBNDO_00);
        var auStack_108 = GStack_190;
        pGVar9 = GameInfo.Instance;
        var auStack_228 = auStack_108;
        GStack_2b0 = auStack_228;
        pGVar9.CurrentChapter = GStack_2b0;
        GStack_338 = auStack_108;
        this.UpdateReward(GStack_338);
        this_01 = this.BABBEKLOLHF[GEEGHNBBNDO];
        this_01.value = true;
        return;
    }

    public void UpdateContents()
    {
        int iVar1;
        int uVar2;
        bool bVar3;
        ComplexType GVar4;
        ComplexType LNIJFEPBLEF;
        GameDefine.ChapterGroup HKOKDPMCGKH;
        ChapterIndex GVar5;
        TableManager pTVar6;
        GameInfo pGVar7;
        UIToggle this_00;
        GameInfo this_01;
        string pSVar8;
        Transform pTVar9;
        Vector3[] ALDEEDKDKOK;
        UIManager this_02;
        int iVar11;
        NotifyElement this_03;
        UI_WorldMap_Element pUVar12;
        UI_WorldMap_Planet[] pUVar13;
        GameObject pGVar14;
        UILabel this_04;
        UI_ChatBar this_05;

        pTVar6 = TableManager.Instance;
        GVar5 = this.NGANLKDILAF;
        pGVar7 = GameInfo.Instance;
        GVar4 = pGVar7.CurrentComplex;
        var auStack_170 = pTVar6.GetChapter(GameDefine.ChapterType.NormalBattle, GVar5, GVar4);
        var uStack_a0 = auStack_170;
        pGVar7 = GameInfo.Instance;
        var uStack_1b0 = uStack_a0;
        var auStack_280 = uStack_1b0;
        pGVar7.CurrentChapter = auStack_280;
        this_03 = this.mEvents;
        iVar11 = (int)this.NGANLKDILAF;
        pGVar7 = GameInfo.Instance;
        GVar4 = pGVar7.CurrentComplex;
        this_03.Invoke(UI_WorldMap.EventType.Update, iVar11, (int)GVar4, null);
        this_00 = this.CNPJEFELDME[this.NGANLKDILAF];
        this_00.Set(true, true);
        pGVar7 = GameInfo.Instance;
        GVar4 = pGVar7.CurrentComplex;
        if ((GVar4) == (GameDefine.ComplexType.NORMAL))
        {
            pGVar7 = GameInfo.Instance;
            GVar5 = this.NGANLKDILAF;
            this_01 = GameInfo.Instance;
            LNIJFEPBLEF = this_01.CurrentComplex;
            bVar3 = pGVar7.IsAllClear(GVar5, LNIJFEPBLEF);
            pGVar14 = this.ODBJPKEKFPE;
            UtilityClass.SetActiveSafe(pGVar14, !bVar3);
            if ((!bVar3) == (false))
            {
                this_04 = this.JGKHDJPEOJD;
                pTVar6 = TableManager.Instance;
                pSVar8 = pTVar6.GetDescription("scenario_replay_btn");
                pSVar8 = UtilityClass.StrFormat(pSVar8, (int)this.NGANLKDILAF);
                this_04.text = pSVar8;
            }
        }
        pGVar14 = this.ACKOHCKEBDN;
        UtilityClass.SetActiveSafe(pGVar14, (GVar4) == (GameDefine.ComplexType.NORMAL));
        UtilityClass.SetActiveSafe(this.DDFHHCMFGNI, (GVar4) == (GameDefine.ComplexType.NORMAL));
        this_05 = this.ILMJFPBPIMB;
        pTVar9 = this.transform;
        if ((GVar4) == (GameDefine.ComplexType.NORMAL))
        {
            pTVar9 = pTVar9.Find("UIRoot/Group_Complex/Button_Story");
            iVar11 = 1;
        }
        else
        {
            pTVar9 = pTVar9.Find("UIRoot/Group_Complex/Button_Reward");
            iVar11 = 0;
        }
        this_05.SetLeftAnchor(pTVar9, UI_ChatBar.eCHAT_TYPE.TYPE_C, iVar11);
        var auStack_310 = uStack_a0;
        this.UpdateReward(auStack_310);
        pUVar12 = this.PEAOEJANHII;
        pGVar7 = GameInfo.Instance;
        GVar4 = pGVar7.CurrentComplex;
        pUVar12.SetTitle(auStack_310.mChapter_NameStr, GVar4);
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar6 = TableManager.Instance;
            bVar3 = pTVar6.IsBlockedFunctionControl("season2map");
            if (bVar3)
            {
                pUVar13 = this.CHAFHPKJEEJ;
                pUVar12 = this.PEAOEJANHII;
                uVar2 = (int) this.NGANLKDILAF;
                ALDEEDKDKOK = pUVar13[uVar2].GetUIPositions();
                pUVar12.BatchMarks(ALDEEDKDKOK);
                this.PEAOEJANHII.Show();
                this_02 = UIManager.Instance;
                if ((this_02) != (null))
                {
                    this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    this.FCPIPJBNIFG = false;
                    if ((this.CJJMCEOMJIC) != (null))
                    {
                        this.CJJMCEOMJIC.Refresh();
                        return;
                    }
                }
                return;
            }
        }
        iVar1 = (int)this.NGANLKDILAF;
        pTVar6 = TableManager.Instance;
        pGVar7 = GameInfo.Instance;
        HKOKDPMCGKH = pGVar7.CurrentChapterGroup;
        GVar5 = pTVar6.GetStartChapterIndex(HKOKDPMCGKH);
        pUVar13 = this.CHAFHPKJEEJ;
        pUVar12 = this.PEAOEJANHII;
        uVar2 = ((iVar1) - ((int)GVar5)) + (1);
        ALDEEDKDKOK = pUVar13[uVar2].GetUIPositions();
        pUVar12.BatchMarks(ALDEEDKDKOK);
        this.PEAOEJANHII.Show();
        this_02 = UIManager.Instance;
        if ((this_02) != (null))
        {
            this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            this.FCPIPJBNIFG = false;
            if ((this.CJJMCEOMJIC) != (null))
            {
                this.CJJMCEOMJIC.Refresh();
                return;
            }
        }
        return;
    }

    public float CalcMapCameraOffset(ChapterIndex GKMBPABFCML)
    {
        int uVar1;
        int uVar2;

        uVar2 = ((int)GKMBPABFCML) - 1;
        uVar1 = ((int)GKMBPABFCML) + 6;
        if ((-(1)) < (uVar2))
        {
            uVar1 = uVar2;
        }
        if ((LocalPlayerData.mSeason2) != (false))
        {
            //uVar2 = (uVar2) - ((uVar1) & (0xfffffff8));
            // idk what this is really doing.
        }
        return (uVar2) * (10000.0f);
    }

    public void ChangeComplex(ComplexType OMFLOJFMKNO, bool EDFDEMIKLFO)
    {
        int uVar1;
        int GLENGJKOJPD;
        bool bVar2;
        int iVar3;
        ComplexType GVar4;
        GameDefine.ChapterGroup HKOKDPMCGKH;
        ChapterIndex GVar5;
        object this_00;
        GameInfo pGVar6;
        TableManager pTVar7;
        IEnumerator routine;
        UIManager this_01;
        Transform pTVar9;
        Action this_02;
        UI_WorldMap_Planet[] pUVar10;
        GameObject BGPFPBHEKJL;
        UI_ChatBar this_03;
        NotifyElement this_04;
        object pOVar11;

        var type = OMFLOJFMKNO;
        if ((this.FCPIPJBNIFG) != (false))
        {
            return;
        }
        iVar3 = (int)type;
        iVar3 = Mathf.Min(3, iVar3);
        iVar3 = Mathf.Max(1, iVar3);
        type = (ComplexType)iVar3;
        pGVar6 = GameInfo.Instance;
        GVar4 = pGVar6.CurrentComplex;
        if (((GVar4) == type) && (!(EDFDEMIKLFO)))
        {
            return;
        }
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar7 = TableManager.Instance;
            bVar2 = pTVar7.IsBlockedFunctionControl("season2map");
            if (bVar2)
            {
                pUVar10 = this.CHAFHPKJEEJ;
                uVar1 = (int)this.NGANLKDILAF;
                if ((uVar1) < (pUVar10.Length))
                {
                    routine = this.TweenningMapEnvironmentValues(pUVar10[uVar1].mParameter, type);
                    this.StartCoroutine(routine);
                    this_01 = UIManager.Instance;
                    this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    this.PEAOEJANHII.Hide(true);
                    this.FCPIPJBNIFG = true;
                    BGPFPBHEKJL = this.ACKOHCKEBDN;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                    UtilityClass.SetActiveSafe(this.DDFHHCMFGNI, false);
                    this_03 = this.ILMJFPBPIMB;
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("UIRoot/Group_Complex/Button_Reward");
                    this_03.SetLeftAnchor(pTVar9, UI_ChatBar.eCHAT_TYPE.TYPE_C, 0);
                    this_04 = this.mEvents;
                    iVar3 = (int)this.NGANLKDILAF;
                    GLENGJKOJPD = (int)type;
                    this_04.Invoke(UI_WorldMap.EventType.MapFx_Change_Complex, iVar3, GLENGJKOJPD, () =>
                    {
                        GameInfo this_00;
                        UIToggle this_01;
                        Dictionary<ComplexType, UIToggle> this_02;

                        this_00 = GameInfo.Instance;
                        this_00.CurrentComplex = type;
                        this.UpdateContents();
                        this_02 = this.BABBEKLOLHF;
                        this_01 = this_02[type];
                        this_01.value = true;
                        return;
                    });
                    SoundHelper.Play("se_ui_dungeon 02_standby_01", 0.0f);
                    return;
                }
                // throw an exception?
                return;
            }
            iVar3 = (int)this.NGANLKDILAF;
        }
        else
        {
            iVar3 = (int)this.NGANLKDILAF;
        }
        pTVar7 = TableManager.Instance;
        pGVar6 = GameInfo.Instance;
        HKOKDPMCGKH = pGVar6.CurrentChapterGroup;
        GVar5 = pTVar7.GetStartChapterIndex(HKOKDPMCGKH);
        pUVar10 = this.CHAFHPKJEEJ;
        uVar1 = ((iVar3) - ((int)GVar5)) + (1);
        if ((uVar1) < (pUVar10.Length))
        {
            routine = this.TweenningMapEnvironmentValues(pUVar10[uVar1].mParameter, type);
            this.StartCoroutine(routine);
            this_01 = UIManager.Instance;
            this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this.PEAOEJANHII.Hide(true);
            this.FCPIPJBNIFG = true;
            BGPFPBHEKJL = this.ACKOHCKEBDN;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.DDFHHCMFGNI, false);
            this_03 = this.ILMJFPBPIMB;
            pTVar9 = this.transform;
            pTVar9 = pTVar9.Find("UIRoot/Group_Complex/Button_Reward");
            this_03.SetLeftAnchor(pTVar9, UI_ChatBar.eCHAT_TYPE.TYPE_C, 0);
            this_04 = this.mEvents;
            iVar3 = (int)this.NGANLKDILAF;
            GLENGJKOJPD = (int)type;
            this_04.Invoke(UI_WorldMap.EventType.MapFx_Change_Complex, iVar3, GLENGJKOJPD, () =>
            {
                GameInfo this_00;
                UIToggle this_01;
                Dictionary<ComplexType, UIToggle> this_02;

                this_00 = GameInfo.Instance;
                this_00.CurrentComplex = type;
                this.UpdateContents();
                this_02 = this.BABBEKLOLHF;
                this_01 = this_02[type];
                this_01.value = true;
                return;
            });
            SoundHelper.Play("se_ui_dungeon 02_standby_01", 0.0f);
            return;
        }
    }

    public void ChangeLightValues(bool FPJBONBCIJJ)
    {
        int uVar1;
        Vector3 VVar2;
        bool bVar3;
        GameDefine.ChapterGroup HKOKDPMCGKH;
        ChapterIndex GVar4;
        ComplexType GVar5;
        TableManager pTVar6;
        GameInfo pGVar7;
        Transform pTVar9;
        TweenParms pTVar10;
        IEnumerator routine;
        UI_WorldMap_Parameter.ComplexValue pUVar12;
        Light pLVar13;
        UI_WorldMap_Planet[] pUVar14;
        UI_WorldMap_Planet x;
        UI_WorldMap_Parameter pUVar15;
        int iVar16;
        Quaternion QVar17;

        pLVar13 = this.IKPNOOJOFLG;
        bVar3 = pLVar13 == null;
        if (!(bVar3))
        {
            if ((LocalPlayerData.mSeason2) == (false))
            {
                pTVar6 = TableManager.Instance;
                bVar3 = pTVar6.IsBlockedFunctionControl("season2map");
                if (bVar3)
                {
                    pUVar14 = this.CHAFHPKJEEJ;
                    x = pUVar14[(int)this.NGANLKDILAF];
                    bVar3 = x == null;
                    if (bVar3)
                    {
                        LogClass.DebugLogError("todo: light null", null);
                        return;
                    }
                    if (!(FPJBONBCIJJ))
                    {
                        pTVar9 = this.IKPNOOJOFLG.transform;
                        VVar2 = x.mParameter.mLight_LookAt;
                        QVar17 = Quaternion.Euler(VVar2);
                        pTVar9.localRotation = QVar17;
                        pLVar13 = this.IKPNOOJOFLG;
                        pUVar15 = x.mParameter;
                        pGVar7 = GameInfo.Instance;
                        GVar5 = pGVar7.CurrentComplex;
                        pUVar12 = pUVar15.GetValue(GVar5);
                        pLVar13.intensity = pUVar12.intensity;
                        pLVar13 = this.IKPNOOJOFLG;
                        pUVar15 = x.mParameter;
                        pGVar7 = GameInfo.Instance;
                        GVar5 = pGVar7.CurrentComplex;
                        pUVar12 = pUVar15.GetValue(GVar5);
                        if ((pLVar13) != (null))
                        {
                            pLVar13.color = pUVar12.color;
                            return;
                        }
                        return;
                    }
                    this.BFAOPFMLCBC = true;
                    pTVar9 = this.IKPNOOJOFLG.transform;
                    pTVar10 = new();
                    pUVar14 = this.CHAFHPKJEEJ;
                    pUVar15 = pUVar14[(int)this.NGANLKDILAF].mParameter;
                    var uStack_90 = pUVar15.mLight_LookAt;
                    pTVar10 = pTVar10.Prop("rotation", uStack_90, false);
                    pTVar10 = pTVar10.Ease(EaseType.Linear);
                    HOTween.To(pTVar9, 0.6f, pTVar10);
                    pUVar15 = x.mParameter;
                    pGVar7 = GameInfo.Instance;
                    if ((pGVar7) != (null))
                    {
                        GVar5 = pGVar7.CurrentComplex;
                        routine = this.TweenningMapEnvironmentValues(pUVar15, GVar5);
                        this.StartCoroutine(routine);
                        return;
                    }
                    return;
                }
                iVar16 = (int)this.NGANLKDILAF;
            }
            else
            {
                iVar16 = (int)this.NGANLKDILAF;
            }
            pTVar6 = TableManager.Instance;
            pGVar7 = GameInfo.Instance;
            HKOKDPMCGKH = pGVar7.CurrentChapterGroup;
            GVar4 = pTVar6.GetStartChapterIndex(HKOKDPMCGKH);
            pUVar14 = this.CHAFHPKJEEJ;
            uVar1 = ((iVar16) - ((int)GVar4)) + (1);
            x = pUVar14[uVar1];
            bVar3 = x == null;
            if (!(bVar3))
            {
                if (!(FPJBONBCIJJ))
                {
                    pTVar9 = this.IKPNOOJOFLG.transform;
                    VVar2 = x.mParameter.mLight_LookAt;
                    QVar17 = Quaternion.Euler(VVar2);
                    pTVar9.localRotation = QVar17;
                    pLVar13 = this.IKPNOOJOFLG;
                    pUVar15 = x.mParameter;
                    pGVar7 = GameInfo.Instance;
                    GVar5 = pGVar7.CurrentComplex;
                    pUVar12 = pUVar15.GetValue(GVar5);
                    pLVar13.intensity = pUVar12.intensity;
                    pLVar13 = this.IKPNOOJOFLG;
                    pUVar15 = x.mParameter;
                    pGVar7 = GameInfo.Instance;
                    GVar5 = pGVar7.CurrentComplex;
                    pUVar12 = pUVar15.GetValue(GVar5);
                    if ((pLVar13) != (null))
                    {
                        pLVar13.color = pUVar12.color;
                        return;
                    }
                }
                this.BFAOPFMLCBC = true;
                pTVar9 = this.IKPNOOJOFLG.transform;
                pTVar10 = new();
                pUVar14 = this.CHAFHPKJEEJ;
                pUVar15 = pUVar14[uVar1].mParameter;
                var uStack_90 = pUVar15.mLight_LookAt;
                pTVar10 = pTVar10.Prop("rotation", uStack_90, false);
                pTVar10 = pTVar10.Ease(EaseType.Linear);
                HOTween.To(pTVar9, 0.6f, pTVar10);
                pUVar15 = x.mParameter;
                pGVar7 = GameInfo.Instance;
                if ((pGVar7) != (null))
                {
                    GVar5 = pGVar7.CurrentComplex;
                    routine = this.TweenningMapEnvironmentValues(pUVar15, GVar5);
                    this.StartCoroutine(routine);
                    return;
                }
                return;
            }
        }
        LogClass.DebugLogError("todo: light null", null);
        return;
    }

    public void MoveChapter(GameDefine.ChapterGroup FKNEFHFIEGN, ChapterIndex IDMNGAEOCBB, bool LKDBCIIJLKM)
    {
        Vector3[] ppVVar1;
        string p_propName;
        bool bVar4;
        GameDefine.ChapterGroup GVar5;
        ChapterIndex GVar6;
        ChapterIndex a;
        int b;
        ComplexType GEEGHNBBNDO;
        TableManager pTVar7;
        GameInfo pGVar8;
        bool uVar9;
        UIManager pUVar13;
        TweenParms pTVar14;
        PlugVector3Path this_01;
        Transform p_target;
        Vector3[] p_path;

        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar7 = TableManager.Instance;
            bVar4 = pTVar7.IsBlockedFunctionControl("season2map");
            if (bVar4)
            {
                a = GameDefine.ChapterIndex.Chapter1;
                GVar6 = GameDefine.ChapterIndex.Chapter8;
            }
            else
            {
                pTVar7 = TableManager.Instance;
                pGVar8 = GameInfo.Instance;
                GVar5 = pGVar8.CurrentChapterGroup;
                GVar6 = pTVar7.GetEndChapterIndex(GVar5);
                pTVar7 = TableManager.Instance;
                pGVar8 = GameInfo.Instance;
                GVar5 = pGVar8.CurrentChapterGroup;
                a = pTVar7.GetStartChapterIndex(GVar5);
            }
        }
        else
        {
            pTVar7 = TableManager.Instance;
            pGVar8 = GameInfo.Instance;
            GVar5 = pGVar8.CurrentChapterGroup;
            GVar6 = pTVar7.GetEndChapterIndex(GVar5);
            pTVar7 = TableManager.Instance;
            pGVar8 = GameInfo.Instance;
            GVar5 = pGVar8.CurrentChapterGroup;
            a = pTVar7.GetStartChapterIndex(GVar5);
        }
        b = Mathf.Min((int)GVar6, (int)IDMNGAEOCBB);
        GVar6 = (ChapterIndex)Mathf.Max((int)a, b);
        pTVar7 = TableManager.Instance;
        pGVar8 = GameInfo.Instance;
        GEEGHNBBNDO = pGVar8.CurrentComplex;
        var GStack_1f8 = pTVar7.GetChapter(GameDefine.ChapterType.NormalBattle, GVar6, GEEGHNBBNDO);
        var GStack_e8 = GStack_1f8;
        uVar9 = Inlined.FUN_01a25100(GStack_e8);
        if (uVar9)
        {
            pGVar8 = GameInfo.Instance;
            GStack_1f8 = pGVar8.CurrentChapter;
            var auStack_170 = GStack_1f8;
            var auStack_280 = GStack_e8;
            uVar9 = auStack_170.Equals(auStack_280);
            if (!uVar9 && ((this.FCPIPJBNIFG) == (false)))
            {
                this.NGANLKDILAF = GVar6;
                this.FCPIPJBNIFG = true;
                this.PEAOEJANHII.Hide(false);
                pUVar13 = UIManager.Instance;
                pUVar13.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                this.mEvents.Invoke(UI_WorldMap.EventType.Update_Previous, (int)this.NGANLKDILAF, 0, null);
                pGVar8 = GameInfo.Instance;
                GStack_1f8 = pGVar8.CurrentChapter;
                var amount = (GStack_1f8.mChapter_button) - (GVar6);
                if (!(LKDBCIIJLKM))
                {
                    pUVar13 = UIManager.Instance;
                    if ((pUVar13) != (null))
                    {
                        var pOVar15 = pUVar13.CreateSubUI(UIManager.eSUB_UI.UI_Fade) as UI_Fade;
                        var f = pOVar15;
                        pOVar15.Init();
                        if ((pOVar15) != (null))
                        {
                            pOVar15.DoFadeOut(() =>
                            {
                                Vector3 b;
                                IEnumerator routine;
                                Transform this_00;
                                Transform this_02;
                                Vector3 VVar3;
                                Vector3 other;
                                Vector3 VStack_50;

                                this_00 = _NCJMJBGDLNF_k__BackingField;
                                this_02 = _NCJMJBGDLNF_k__BackingField;
                                VVar3 = this_02.localPosition;
                                other.x = ((int)amount) * (-(10000.0f));
                                VStack_50 = new(other.x, 0, 0);
                                b.z = VStack_50.z;
                                b.x = VStack_50.x;
                                b.y = VStack_50.y;
                                VVar3 = VVar3 + b;
                                this_00.localPosition = VVar3;
                                this.ChangeLightValues(false);
                                this.OnCompleteFX();
                                routine = this.StartFadeIn(f);
                                this.StartCoroutine(routine);
                                return;
                            });
                            return;
                        }
                    }
                }
                p_target = this._NCJMJBGDLNF_k__BackingField;
                pTVar14 = new();
                p_propName = "position";
                ppVVar1 = this.GJOEFJPJIJO;
                if ((-(1)) < (int)amount)
                {
                    ppVVar1 = this.IAKNKOFCOLL;
                }
                p_path = ppVVar1;
                this_01 = new(p_path, true, PathType.Curved);
                pTVar14 = pTVar14.Prop(p_propName, this_01);
                pTVar14 = pTVar14.Ease(EaseType.EaseOutCubic);
                pTVar14 = pTVar14.OnStepComplete(this.OnCompleteFX);
                HOTween.To(p_target, 0.7f, pTVar14);
                this.ChangeLightValues(true);
            }
        }
        return;
    }

    public void OnRewardInfo(ChapterStr.RewardRankStep BCNHBNINJPN, bool EHBAEIFKANF)
    {
        TableManager this_00;
        GameInfo this_01;
        UIManager pUVar3;
        UI_Popup_Material_Tooltip this_02;
        UIManager this_03;
        Transform DMPCKJLPPBC;
        Transform CMHFMCLGHLB;
        RewardStep[] pUVar4;
        PackageRscStr GStack_190;
        ChapterStr GStack_d8;

        if (!(EHBAEIFKANF))
        {
            pUVar3 = UIManager.Instance;
            if ((pUVar3) != (null))
            {
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                return;
            }
        }
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_d8 = this_01.CurrentChapter;
        GStack_190 = this_00.GetPackageRscTable(GStack_d8.mStepRewardIDs[(int)BCNHBNINJPN]);
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            this_02 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
            pUVar4 = this.BGAGOALNGIP;
            CMHFMCLGHLB = pUVar4[(int)BCNHBNINJPN].mTrTooltipPos;
            this_03 = UIManager.Instance;
            DMPCKJLPPBC = this_03.transform;
            this_02.Set_2(CMHFMCLGHLB, DMPCKJLPPBC, GStack_190.mNameDescription, GStack_190.mDescription);
            return;
        }
    }

    public void OnRewardStep(ChapterStr.RewardRankStep BCNHBNINJPN)
    {
        int iVar1;
        int AMINIGLMCIB;
        bool bVar2;
        bool uVar3;
        GameInfo pGVar4;
        bool uVar5;
        TableManager this_01;
        NetworkManager this_02;
        UserInfo this_03;
        HttpData_GetDungeonChapterStarReward this_04;
        StageIndex AGIPMJPHLMJ;
        int iVar12;

        var step = BCNHBNINJPN;
        pGVar4 = GameInfo.Instance;
        var GStack_220 = pGVar4.CurrentChapter;
        var chapter = GStack_220;
        uVar5 = Inlined.FUN_01a25100(chapter);
        if (uVar5 && chapter.mStepGoalCounts.Length != 0)
        {
            pGVar4 = GameInfo.Instance;
            var pMVar10 = chapter.mStepGoalCounts;
            bVar2 = pGVar4.IsAcquire_ChapterReward(chapter.mID, pMVar10[(int)step]);
            if (!(bVar2))
            {
                iVar12 = 0;
                AGIPMJPHLMJ = GameDefine.StageIndex.Stage1;
                do
                {
                    this_01 = TableManager.Instance;
                    pGVar4 = GameInfo.Instance;
                    var GStack_128 = pGVar4.CurrentChapter;
                    var GStack_220_1 = this_01.GetStage(GStack_128.mID, AGIPMJPHLMJ);
                    iVar1 = GStack_220_1.mID;
                    pGVar4 = GameInfo.Instance;
                    var auStack_258 = pGVar4.GetStageInProgress(iVar1);
                    var pSStack_a0 = auStack_258;
                    uVar3 = pSStack_a0.mRank.Equals(BattleRank.S);
                    AGIPMJPHLMJ = (AGIPMJPHLMJ) + 1;
                    iVar12 = (iVar12) + ((uVar3) ? 1 : 0);
                } while ((AGIPMJPHLMJ) != (GameDefine.StageIndex.MAX));
                pMVar10 = chapter.mStepGoalCounts;
                if (pMVar10[(int)step] <= (iVar12))
                {
                    this_02 = NetworkManager.Instance;
                    this_03 = UserInfo.Instance;
                    var GStack_220_2 = this_03.UserInfoObj;
                    iVar1 = chapter.mID;
                    pMVar10 = chapter.mStepGoalCounts;
                    AMINIGLMCIB = pMVar10[(int)step];
                    this_04 = new(GStack_220_2.mUserId, iVar1, AMINIGLMCIB);
                    this_02.SendPacket<HttpData_GetDungeonChapterStarReward>(this_04, (LNENGBAHBKI) =>
                    {
                        EGAME_GOODS_TYPE uVar1;
                        int iVar2;
                        int iVar5;
                        GameInfo this_00;
                        List<object> this_01;
                        Dictionary<string, object> GDCDAPAAKAG;
                        UserInfo pUVar7;
                        CommonMessageBox this_02;
                        List<RewardItemObj.Item> this_03;
                        int index;
                        int[] pIVar8;
                        RewardItemObj item;
                        DungeonChapterStarRewardObj FBACEKGDGIF;
                        EquipmentObj GStack_360;
                        CharacterObj GStack_318;

                        iVar5 = chapter.mID;
                        pIVar8 = chapter.mStepGoalCounts;
                        iVar2 = pIVar8[(int)step];
                        this_00 = GameInfo.Instance;
                        FBACEKGDGIF.mRankCount = iVar2;
                        FBACEKGDGIF.mChapterID = iVar5;
                        FBACEKGDGIF.mRewardPackageID = 0;
                        this_00.AddChapterReward(FBACEKGDGIF);
                        if (((LNENGBAHBKI) != (null)) && LNENGBAHBKI.ContainsKey("reward_item_list"))
                        {
                            this_01 = LNENGBAHBKI["reward_item_list"] as List<object>;
                            var method_00 = new List<RewardItemObj>();
                            iVar5 = this_01.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    GDCDAPAAKAG = this_01[index] as Dictionary<string, object>;
                                    item = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                                    this_03 = item.mReward_item_obj_list;
                                    method_00.Add(item);
                                    uVar1 = item.mItemType;
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar7 = UserInfo.Instance;
                                        var auStack_198 = this_03[0];
                                        GStack_360 = auStack_198.mEquipObj;
                                        pUVar7.AddNewEquip(GStack_360);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar7 = UserInfo.Instance;
                                        var auStack_198 = this_03[0];
                                        pUVar7.AddItemObj(auStack_198.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar7 = UserInfo.Instance;
                                        var auStack_198 = this_03[0];
                                        var auStack_258 = auStack_198;
                                        GStack_318 = auStack_258.mCharObj;
                                        pUVar7.AddNewChar(GStack_318);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_01.Count;
                                } while ((index) < (iVar5));
                            }
                            this.ShowRewardPopup(method_00, 0);
                            this.UpdateContents();
                            return;
                        }
                        this_02 = CommonMessageBox.Instance;
                        if ((this_02) != (null))
                        {
                            this_02.ShowDebug("HttpData_GetDungeonChapterStarReward ì??ë?µ ì?¤ë¥?", "ê°?ì?´ nullì?´ê±°ë?? reward_item_list í?¤ê°?ì?´ ì??ë?¤.");
                            return;
                        }
                    }, true);
                }
            }
        }
        return;
    }

    public void RayToButton(Vector3 AOBHAHKJLNJ)
    {
        int uVar1;
        bool bVar2;
        int iVar3;
        GameDefine.ChapterGroup HKOKDPMCGKH;
        ChapterIndex GVar4;
        Camera pCVar5;
        Camera[] pCVar6;
        UnityEngine.Component pOVar7;
        string pSVar8;
        string this_00;
        UPTutorialManager pUVar9;
        TableManager pTVar10;
        GameInfo this_01;
        UI_WorldMap_Planet ppUVar12;
        UI_WorldMap_Planet[] pUVar13;
        Ray RStack_e0;
        Ray RStack_c0;
        int iStack_a4;
        RaycastHit RStack_a0;

        bVar2 = UICamera.isOverUI;
        if (bVar2)
        {
            return;
        }
        pCVar5 = Camera.main;
        bVar2 = pCVar5 != null;
        if (bVar2)
        {
            pCVar5 = Camera.main;
        }
        else
        {
            pCVar6 = Camera.allCameras;
            pCVar5 = pCVar6[0];
        }
        RStack_c0 = pCVar5.ScreenPointToRay(AOBHAHKJLNJ);
        var uStack_70 = RStack_c0;
        RStack_e0 = RStack_c0;
        bVar2 = Physics.Raycast(RStack_e0, out RStack_a0, 1000.0f);
        if (!(bVar2))
        {
            return;
        }
        pOVar7 = Inlined.FUN_0161ee04(RStack_a0);
        bVar2 = pOVar7 != null;
        if (!(bVar2))
        {
            return;
        }
        pOVar7 = Inlined.FUN_0161ee04(RStack_a0);
        pSVar8 = pOVar7.name;
        pOVar7 = Inlined.FUN_0161ee04(RStack_a0);
        this_00 = pOVar7.name;
        iVar3 = this_00.Length;
        pSVar8 = pSVar8.Substring((iVar3) + (-(2)), 2);
        bVar2 = int.TryParse(pSVar8, out iStack_a4);
        if (!(bVar2))
        {
            return;
        }
        pUVar9 = UPTutorialManager.Instance;
        pOVar7 = Inlined.FUN_0161ee04(RStack_a0);
        pSVar8 = pOVar7.name;
        bVar2 = pUVar9.IsInputType(Tutorial.Enum.InputType.Click, pSVar8);
        if (!(bVar2))
        {
            pOVar7 = Inlined.FUN_0161ee04(RStack_a0);
            if ((pOVar7) != (null))
            {
                pSVar8 = pOVar7.name;
                pSVar8 = UtilityClass.StrFormat("í??í? ë¦¬ì?¼ ì??ë ¥ í??ì?? ì²?ë¦¬ ì?¤í?¨({0})", pSVar8);
                LogClass.DebugLogError(pSVar8, null);
                return;
            }
        }
        pUVar9 = UPTutorialManager.Instance;
        pUVar9.CheckToInput(Tutorial.Enum.InputType.Click);
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar10 = TableManager.Instance;
            bVar2 = pTVar10.IsBlockedFunctionControl("season2map");
            if (bVar2)
            {
                pUVar13 = this.CHAFHPKJEEJ;
                ppUVar12 = pUVar13[(int)this.NGANLKDILAF];
                if ((ppUVar12) != (null))
                {
                    ppUVar12.HitResult(iStack_a4);
                    return;
                }
                return;
            }
            iVar3 = (int)this.NGANLKDILAF;
        }
        else
        {
            iVar3 = (int)this.NGANLKDILAF;
        }
        pTVar10 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        HKOKDPMCGKH = this_01.CurrentChapterGroup;
        GVar4 = pTVar10.GetStartChapterIndex(HKOKDPMCGKH);
        pUVar13 = this.CHAFHPKJEEJ;
        uVar1 = ((iVar3) - ((int)GVar4)) + (1);
        ppUVar12 = pUVar13[uVar1];
        if ((ppUVar12) != (null))
        {
            ppUVar12.HitResult(iStack_a4);
            return;
        }
        return;
    }

    public void UpdateReward(ChapterStr PGMCCKBHNJN)
    {
        int iVar2;
        int DKFIDMMMPEN;
        bool bVar3;
        bool uVar4;
        TableManager this_00;
        GameInfo pGVar5;
        int[] pIVar10;
        int lVar11;
        StageIndex AGIPMJPHLMJ;
        RewardStep[] pUVar12;
        int uVar13;
        int iVar14;
        long lVar15;

        iVar14 = 0;
        AGIPMJPHLMJ = GameDefine.StageIndex.Stage1;
        do
        {
            this_00 = TableManager.Instance;
            pGVar5 = GameInfo.Instance;
            var GStack_168 = pGVar5.CurrentChapter;
            var GStack_260 = this_00.GetStage(GStack_168.mID, AGIPMJPHLMJ);
            DKFIDMMMPEN = GStack_260.mID;
            pGVar5 = GameInfo.Instance;
            var auStack_298 = pGVar5.GetStageInProgress(DKFIDMMMPEN);
            var pSStack_a0 = auStack_298;
            uVar4 = pSStack_a0.mRank.Equals(BattleRank.S);
            AGIPMJPHLMJ = (AGIPMJPHLMJ) + 1;
            iVar14 = (iVar14) + ((uVar4) ? 1 : 0);
        } while ((AGIPMJPHLMJ) != (GameDefine.StageIndex.MAX));
        pIVar10 = PGMCCKBHNJN.mStepGoalCounts;
        this.BIFIAJFKGKG.value = (iVar14) / ((float)pIVar10[3]);
        lVar11 = 9;
        lVar15 = 1;
        while (true)
        {
            pIVar10 = PGMCCKBHNJN.mStepGoalCounts;
            uVar13 = (lVar11) - (8);
            iVar2 = pIVar10[(lVar11) + (-(8))];
            pUVar12 = this.BGAGOALNGIP;
            if ((pUVar12.Length) <= (uVar13))
            {
                break;
            }
            // NOT confident in this, original math for lVar15 was a disaster
            var puVar1 = pUVar12[lVar15];
            var uStack_e0 = puVar1;
            Inlined.FUN_01695820(uStack_e0, true);
            Inlined.FUN_0169589c(uStack_e0, iVar2);
            if ((0) < (iVar2))
            {
                var auStack_328 = PGMCCKBHNJN;
                Inlined.FUN_01695a70(uStack_e0, auStack_328, (lVar11) + (-(8)));
            }
            pGVar5 = GameInfo.Instance;
            pIVar10 = PGMCCKBHNJN.mStepGoalCounts;
            bVar3 = pGVar5.IsAcquire_ChapterReward(PGMCCKBHNJN.mID, pIVar10[(lVar11) + (-(8))]);
            if (bVar3)
            {
                Inlined.FUN_016958f0(uStack_e0);
            }
            else if (iVar14 < iVar2)
            {
                Inlined.FUN_016959f0(uStack_e0);
            }
            else
            {
                Inlined.FUN_01695970(uStack_e0);
            }
            lVar11 = (lVar11) + (1);
            lVar15 = (lVar15) + 1;
            if ((lVar11) == (0xc))
            {
                return;
            }
        }
    }

    public void OnCompleteFX()
    {
        UIManager this_00;

        this.FCPIPJBNIFG = false;
        this.UpdateContents();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }

    public IEnumerator TweenningMapEnvironmentValues(UI_WorldMap_Parameter parameter, ComplexType cType)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        ComplexType JFJENMNBEAN;
        UI_WorldMap_Parameter.ComplexValue pUVar2;
        UI_WorldMap_Parameter this_00;
        UI_WorldMap pUVar3;
        float fVar4;
        Color CVar5;

        float OIGOPEGEPPP = 0;
        float DGKADFNNLAI = 0;
        Color MGFGNLKICFA = Color.white;
        UI_WorldMap_Parameter.ComplexValue JHKLCGLDJKF = null;
        float EEBJFMKOHFD = 0;
        bool BFCGIPOAJHI = false;
        bool FCDDJJPAELA = false;

        while (true)
        {
            pUVar3 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                OIGOPEGEPPP = 1.4f;
                fVar4 = pUVar3.IKPNOOJOFLG.intensity;
                DGKADFNNLAI = fVar4;
                CVar5 = pUVar3.IKPNOOJOFLG.color;
                this_00 = parameter;
                JFJENMNBEAN = cType;
                MGFGNLKICFA = CVar5;
                pUVar2 = this_00.GetValue(JFJENMNBEAN);
                JHKLCGLDJKF = pUVar2;
                EEBJFMKOHFD = 0.0f;
                BFCGIPOAJHI = false;
                FCDDJJPAELA = false;
            }
            var unaff_s8 = pUVar3.IKPNOOJOFLG.intensity;
            var unaff_s9 = JHKLCGLDJKF.intensity;

            // FUN_01f07008
            if (Mathf.Approximately(unaff_s8, unaff_s9))
            {
                BFCGIPOAJHI = true;
            }
            var CVar12 = IKPNOOJOFLG.color;
            if (CVar12 == JHKLCGLDJKF.color)
            {
                FCDDJJPAELA = true;
            }
            var uVar2 = false;
            if (BFCGIPOAJHI == false || FCDDJJPAELA == false)
            {
                var pLVar3 = IKPNOOJOFLG;
                var fVar8 = DGKADFNNLAI;
                var fVar9 = JHKLCGLDJKF.intensity;
                var fVar10 = EEBJFMKOHFD;
                var fVar11 = OIGOPEGEPPP;
                fVar8 = Mathf.Lerp(fVar8, fVar9, fVar10 * fVar11);
                pLVar3.intensity = fVar8;
                CVar12 = Color.Lerp(MGFGNLKICFA, JHKLCGLDJKF.color, EEBJFMKOHFD * OIGOPEGEPPP);
                pLVar3.color = CVar12;
                fVar9 = EEBJFMKOHFD;
                fVar8 = Time.deltaTime;
                HNDLHAEMIJF = null;
                EEBJFMKOHFD = fVar9 + fVar8;
                DKPPOLODFOJ = 1;
                uVar2 = true;
            }
            else
            {
                IKPNOOJOFLG.intensity = JHKLCGLDJKF.intensity;
                IKPNOOJOFLG.color = JHKLCGLDJKF.color;
                uVar2 = false;
                BFAOPFMLCBC = false;
            }

            if (uVar2)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public void ShowRewardPopup(List<RewardItemObj> DOKENLMDLFF, int FGNBLEPEEJI)
    {
        int iVar2;
        UIManager this_01;
        UI_Popup_Reward this_02;
        TableManager pTVar3;
        string GAFAKDPMIEG;
        string JOPFAMBEBEI;
        List<RewardItemObj> this_04;
        RewardItemObj LDINNJBBFJJ;

        var nIndex = FGNBLEPEEJI;
        var rewardItemObjs = DOKENLMDLFF;
        iVar2 = DOKENLMDLFF.Count;
        if ((iVar2) <= (FGNBLEPEEJI))
        {
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        pTVar3 = TableManager.Instance;
        GAFAKDPMIEG = pTVar3.GetDescription("selectstage_0011");
        pTVar3 = TableManager.Instance;
        JOPFAMBEBEI = pTVar3.GetDescription("battleresult_0047");
        this_04 = rewardItemObjs;
        LDINNJBBFJJ = this_04[nIndex];
        this_02.Init(GAFAKDPMIEG, JOPFAMBEBEI, LDINNJBBFJJ, () => this.ShowRewardPopup(rewardItemObjs, (nIndex) + (1)), 0, string.Empty);
        this_02.Show(true, null);
        return;
    }

    public IEnumerator StartFadeIn(UI_Fade uiFade)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                uiFade.DoFadeIn(null);
                bVar1 = false;
            }
            else if (DKPPOLODFOJ == 0)
            {
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }

    }
}