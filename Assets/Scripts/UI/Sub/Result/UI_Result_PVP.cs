using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPResourceManager;
using static UPSceneManager;

[CanBack]
public class UI_Result_PVP : Base_UI_Result
{
    private UIPlayTween KBAIKKALGIM; // 0x88
    private ParticleSystem[] GLODAFGNEEK; // 0x90
    private Info PHMAMCCLJGI; // 0x98
    private Info MPFDOFICBHK; // 0xE0
    private UILabel KHHPMGDJALH; // 0x128
    private UILabel JOJCLCKLDDG; // 0x130
    private UILabel CNAGPHGOKIG; // 0x138
    private Daily MLELHAJKDOG; // 0x140
    private Action IIJDCKKAKBD; // 0x150
    private WaitForSeconds DLOCDCJCBEK; // 0x158
    private Action ICEOKCMKBKM; // 0x160

    public struct Info
    {
        public UILabel mLbLevel; // 0x00
        public UILabel mLbName; // 0x08
        public UILabel mLbSuccessive; // 0x10
        public GameObject mGoWin; // 0x18
        public GameObject mGoLose; // 0x20
        public UILabel mLbScore; // 0x28
        public UILabel mLbScore_plus; // 0x30
        public UILabel mLbScore_minus; // 0x38
        public Char[] mChars; // 0x40
    }

    public struct Char
    {
        public UISprite mSpChar; // 0x00
        public UISprite mSpRange; // 0x08
        public UILabel mLbLevel; // 0x10
        public UISprite[] mSpGrades; // 0x18
        public GameObject mGo; // 0x20
        public GameObject mGoLegendFrame; // 0x28
    }

    public struct Daily
    {
        public UIProgressBar mPb; // 0x00
        public Item[] mItems; // 0x08

        public struct Item
        {
            public GameObject mGoTaken; // 0x00
            public GameObject mGoCanGet; // 0x08
        }
    }

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pSVar3;
        UISprite pUVar5;
        ParticleSystem[] pPVar6;
        int uVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Player/Base/Win/Add_win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Enemy/Base/Win/Add_win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Flag/Result/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Player/Base/Lose");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Enemy/Base/Lose");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Player/Base/Win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Vs_Enemy/Base/Win");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Vs");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        pSVar3 = this.GetComponentsInChildren<ParticleSystem>(true);
        uVar7 = 0;
        this.GLODAFGNEEK = pSVar3;
        while (true)
        {
            if ((pSVar3.Length) <= (uVar7))
            {
                break;
            }
            pPVar6 = this.GLODAFGNEEK;
            pPVar6[uVar7].playOnAwake = false;
            pSVar3 = this.GLODAFGNEEK;
            uVar7 = (uVar7) + (1);
        }
        this.InitButtons();
        this.InitInfo();
        this.InitRewardPoint();
        this.InitDaily();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar5;
        return;
    }

    public void InitDaily()
    {
        Transform pTVar1;
        UIProgressBar pUVar2;
        Daily.Item[] pUVar3;
        GameObject pGVar4;
        UILabel pUVar7;
        string pSVar8;
        List<EventDelegate> pLVar10;
        int uVar11;
        int local_68;

        this.MLELHAJKDOG.mPb = null;
        this.MLELHAJKDOG.mItems = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Victory_Reward/Guage");
        pUVar2 = pTVar1.GetComponent<UIProgressBar>();
        this.MLELHAJKDOG.mPb = pUVar2;
        pUVar3 = new Daily.Item[3];
        this.MLELHAJKDOG.mItems = pUVar3;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar11))
            {
                break;
            }
            pTVar1 = this.transform;
            local_68 = (uVar11) + (1);
            pSVar8 = UtilityClass.StrFormat("Root/Group_Victory_Reward/Step{0}/Info", local_68);
            var this_01 = pTVar1.Find(pSVar8);
            var trRoot = this_01;
            pUVar3 = this.MLELHAJKDOG.mItems;
            pTVar1 = this_01.Find("Fx_ChapterReward");
            pGVar4 = pTVar1.gameObject;
            pUVar3[uVar11].mGoCanGet = pGVar4;
            pUVar3 = this.MLELHAJKDOG.mItems;
            pTVar1 = trRoot.Find("Clear");
            pGVar4 = pTVar1.gameObject;
            pUVar3[uVar11].mGoTaken = pGVar4;
            pTVar1 = trRoot.Find("ItemPortrait/Reward");
            var pUVar2_00 = pTVar1.GetComponent<UIEventTrigger>();
            pLVar10 = pUVar2_00.onPress;
            EventDelegate.Set(pLVar10, () =>
            {
                UIManager this_00;
                UI_Popup_Material_Tooltip this_01;
                TableManager pTVar2;
                string IBNNNEKJJJF;
                string MJIIKLLPGPJ;
                Transform CMHFMCLGHLB;
                UIManager this_02;
                Transform DMPCKJLPPBC;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                pTVar2 = TableManager.Instance;
                IBNNNEKJJJF = pTVar2.GetDescription("goods_21");
                pTVar2 = TableManager.Instance;
                MJIIKLLPGPJ = pTVar2.GetDescription("goods_description_21");
                CMHFMCLGHLB = trRoot.Find("ItemPortrait/Reward/Tooltip_Position");
                this_02 = UIManager.Instance;
                DMPCKJLPPBC = this_02.transform;
                this_01.Set_2(CMHFMCLGHLB, DMPCKJLPPBC, IBNNNEKJJJF, MJIIKLLPGPJ);
                return;
            });
            pLVar10 = pUVar2_00.onRelease;
            EventDelegate.Set(pLVar10, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                return;
            });
            pUVar3 = this.MLELHAJKDOG.mItems;
            uVar11 = (uVar11) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Victory_Reward/Step1/GoalCount");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        var local_64 = 3;
        pSVar8 = Inlined.FUN_024e61d4(local_64);
        pUVar7.text = pSVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Victory_Reward/Step2/GoalCount");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        local_64 = 5;
        pSVar8 = Inlined.FUN_024e61d4(local_64);
        pUVar7.text = pSVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Victory_Reward/Step3/GoalCount");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        local_64 = 10;
        pSVar8 = Inlined.FUN_024e61d4(local_64);
        pUVar7.text = pSVar8;
        return;
    }

    public void InitInfo()
    {
        Transform pTVar1;
        Transform pUVar2;
        Info UStack_b0;
        Info UStack_68;

        pTVar1 = this.transform;
        pUVar2 = pTVar1.Find("Root/Group_Vs_Player");
        UStack_68 = this.GetInfo(pUVar2);
        this.PHMAMCCLJGI = UStack_68;
        pTVar1 = this.transform;
        pUVar2 = pTVar1.Find("Root/Group_Vs_Enemy");
        UStack_b0 = this.GetInfo(pUVar2);
        this.MPFDOFICBHK = UStack_b0;
        return;
    }

    public void InitRewardPoint()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Reward/Label_Reward");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.CNAGPHGOKIG = pUVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleresult_0039");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Reward/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.JOJCLCKLDDG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Reward/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.KHHPMGDJALH = pUVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0093");
        pUVar2.text = pSVar4;
        return;
    }

    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG, Action PJHADGLDCNE)
    {
        bool bVar1;
        GameDefine.EPVP_STATE GVar2;
        int iVar3;
        GameObject BGPFPBHEKJL;
        UIManager pUVar4;
        PvPManager pPVar5;
        object pUVar6;
        IEnumerator routine;
        GameInfo this_00;
        UI_Battle pUVar7;
        EBATTLE_RESULT_TYPE ABGAJNCDLLL_00;
        Action method_01;

        method_01 = PJHADGLDCNE;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.ICEOKCMKBKM = PJHADGLDCNE;
        pUVar4 = UIManager.Instance;
        bVar1 = pUVar4.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        ABGAJNCDLLL_00 = ABGAJNCDLLL;
        this.SetInfo(ABGAJNCDLLL, GDCDAPAAKAG);
        this.SetRewardPoint(ABGAJNCDLLL_00, GDCDAPAAKAG);
        this.SetDaily(ABGAJNCDLLL, GDCDAPAAKAG);
        pPVar5 = PvPManager.Instance;
        GVar2 = pPVar5.mPvpState;
        if ((GVar2) == (GameDefine.EPVP_STATE.NORMAL))
        {
            pUVar6 = GDCDAPAAKAG["my_score"];
            var w22 = Convert.ToInt32(pUVar6);
            pUVar6 = GDCDAPAAKAG["my_rank"];
            iVar3 = Convert.ToInt32(pUVar6);
            var this_01 = UserInfo.Instance;
            var pGVar5 = this_01.Goods;
            var iVar1 = pGVar5.mHonorPoint;
            var pPVar6 = PvPManager.Instance;
            var uVar3 = pPVar6.mPrevHonorPoint;
            var iVar4 = this.GetDailyHonorCount(GDCDAPAAKAG);
            var pGVar7 = GameInfo.Instance;
            pGVar7.AddReward_RepeatBattle_1(0, 0, 0, 0, ABGAJNCDLLL == EBATTLE_RESULT_TYPE.SUCCESS ? 1 : 0, ABGAJNCDLLL != EBATTLE_RESULT_TYPE.SUCCESS ? 1 : 0, w22, iVar3, (iVar1 - uVar3) - iVar4);
        }
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        base.SetBackImageAndSoundByResult(ABGAJNCDLLL);
        pPVar5 = PvPManager.Instance;
        pPVar5.CheckRefreshList(ABGAJNCDLLL);
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsPlayingPvpSeriesBattle();
        if (!(bVar1))
        {
            return;
        }
        pUVar7 = UI_Battle.Instance;
        pUVar7.SetActive_RepeatBattleBlock(true);
        pUVar7 = UI_Battle.Instance;
        pUVar7.SetPanelDepth_RepeatBattle(0x3e9);
        return;
    }

    public int GetDailyHonorCount(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        List<RewardItemObj> this_01;
        Dictionary<string, object> GDCDAPAAKAG_00;
        int iVar4;
        int iVar5;
        int index;
        RewardItemObj GVar6;
        RewardItemObj.Item GStack_198;

        bVar2 = GDCDAPAAKAG.ContainsKey("battle_daily_reward_list");
        if (bVar2)
        {
            this_00 = GDCDAPAAKAG["battle_daily_reward_list"] as List<object>;
            if ((this_00) != (null))
            {
                this_01 = new();
                iVar5 = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (iVar5))
                    {
                        break;
                    }
                    GDCDAPAAKAG_00 = this_00[iVar5] as Dictionary<string, object>;
                    GVar6 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, false);
                    this_01.Add(GVar6);
                    iVar5 = (iVar5) + (1);
                }
                iVar3 = this_01.Count;
                if ((0) < (iVar3))
                {
                    iVar5 = 0;
                    iVar4 = 0;
                    do
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar5))
                        {
                            return iVar4;
                        }
                        GVar6 = this_01[iVar5];
                        if (GVar6.mItemType == EGAME_GOODS_TYPE.HONOR_POINT)
                        {
                            index = 0;
                            while (true)
                            {
                                GVar6 = this_01[iVar5];
                                iVar3 = GVar6.mReward_item_obj_list.Count;
                                if ((iVar3) <= (index))
                                {
                                    break;
                                }
                                GVar6 = this_01[iVar5];
                                GStack_198 = GVar6.mReward_item_obj_list[index];
                                index = (index) + (1);
                                iVar4 = (iVar4) + (GStack_198.mItemObj.mCount);
                            }
                        }
                        iVar5 = (iVar5) + (1);
                    } while (true);
                }
            }
        }
        return 0;
    }

    public void SetDaily(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar2;
        bool bVar3;
        bool bVar4;
        int iVar5;
        Dictionary<string, object> pDVar7;
        Transform pTVar8;
        List<object> this_00;
        object value;
        Action this_01;
        int iVar12;
        Daily.Item[] pUVar13;
        int uVar14;
        UIProgressBar this_02;
        GameObject pGVar15;
        float fVar16;
        float fVar17;
        RewardItemObj item;

        uVar14 = 0;
        while (true)
        {
            pUVar13 = this.MLELHAJKDOG.mItems;
            if ((pUVar13.Length) <= (uVar14))
            {
                break;
            }
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[uVar14].mGoCanGet;
            pGVar15.SetActive(false);
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[uVar14].mGoTaken;
            pGVar15.SetActive(false);
            uVar14 = (uVar14) + (1);
        }
        if (((GDCDAPAAKAG) == (null)) || !GDCDAPAAKAG.ContainsKey("battle_daily_mission_obj"))
        {
            pTVar8 = this.transform;
            pTVar8 = pTVar8.Find("Root/Group_Victory_Reward");
            pGVar15 = pTVar8.gameObject;
            pGVar15.SetActive(false);
            return;
        }
        pDVar7 = GDCDAPAAKAG["battle_daily_mission_obj"] as Dictionary<string, object>;
        var local_88 = ServerObjectParser.ParseBattleDailyMissionObj(pDVar7);
        var battleDailyMissionObj = local_88;
        iVar12 = battleDailyMissionObj.mBattle_win_count;
        if (battleDailyMissionObj.mBattle_win_count < (4))
        {
            fVar16 = ((iVar12) / (3.0f)) / (3.0f);
        }
        else
        {
            iVar2 = (iVar12) + (-(5));
            if (((iVar2) == (0)) || ((iVar12) < (5)))
            {
                fVar16 = 0.3333333f;
                iVar2 = (iVar12) + (-(3));
                fVar17 = 6.0f;
            }
            else
            {
                fVar16 = 0.6666667f;
                fVar17 = 15.0f;
            }
            fVar16 = ((iVar2) / (fVar17)) + (fVar16);
        }
        this_02 = this.MLELHAJKDOG.mPb;
        var pOVar10 = battleDailyMissionObj;
        this_02.value = fVar16;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[0].mGoCanGet;
            pGVar15.SetActive((pOVar10.mBattle_win_count) == (3));
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[1].mGoCanGet;
            pGVar15.SetActive((pOVar10.mBattle_win_count) == (5));
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[2].mGoCanGet;
            pGVar15.SetActive((pOVar10.mBattle_win_count) == (10));
        }
        pUVar13 = this.MLELHAJKDOG.mItems;
        pGVar15 = pUVar13[0].mGoTaken;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar15.SetActive((3) < (pOVar10.mBattle_win_count));
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[1].mGoTaken;
            pGVar15.SetActive((5) < (pOVar10.mBattle_win_count));
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[2].mGoTaken;
            iVar12 = pOVar10.mBattle_win_count;
            bVar3 = Inlined.SBORROW4(iVar12, 10);
            iVar2 = (iVar12) + (-(10));
            bVar4 = (iVar12) == (10);
        }
        else
        {
            pGVar15.SetActive((2) < (pOVar10.mBattle_win_count));
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[1].mGoTaken;
            pGVar15.SetActive((4) < (pOVar10.mBattle_win_count));
            pUVar13 = this.MLELHAJKDOG.mItems;
            pGVar15 = pUVar13[2].mGoTaken;
            iVar12 = pOVar10.mBattle_win_count;
            bVar3 = Inlined.SBORROW4(iVar12, 9);
            iVar2 = (iVar12) + (-(9));
            bVar4 = (iVar12) == (9);
        }
        pGVar15.SetActive((!(bVar4)) && (((iVar2) < (0)) == (bVar3)));
        bVar4 = GDCDAPAAKAG.ContainsKey("battle_daily_reward_list");
        if ((bVar4) && GDCDAPAAKAG["battle_daily_reward_list"] != null)
        {
            this_00 = GDCDAPAAKAG["battle_daily_reward_list"] as List<object>;
            var pOVar11 = new List<RewardItemObj>();
            var rewardItemObjs = pOVar11;
            iVar12 = 0;
            while (true)
            {
                iVar5 = this_00.Count;
                pOVar11 = rewardItemObjs;
                if ((iVar5) <= (iVar12))
                {
                    break;
                }
                pDVar7 = this_00[iVar12] as Dictionary<string, object>;
                item = ServerObjectParser.ParseRewardItemObj(pDVar7, false);
                pOVar11.Add(item);
                iVar12 = (iVar12) + (1);
            }
            iVar5 = pOVar11.Count;
            if ((0) < (iVar5))
            {
                var score = 0;
                bVar4 = GDCDAPAAKAG.ContainsKey("my_score");
                if (bVar4)
                {
                    value = GDCDAPAAKAG["my_score"];
                    iVar5 = Convert.ToInt32(value);
                    score = iVar5;
                }
                this.IIJDCKKAKBD = () =>
                {
                    this.ShowDailyReward(rewardItemObjs, 0, score, battleDailyMissionObj.mBattle_win_count);
                    return;
                };
            }
        }
        return;
    }

    public void SetRewardPoint(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        GameDefine.EPVP_STATE GVar2;
        int uVar3;
        int iVar4;
        PvPManager pPVar5;
        GameObject pGVar6;
        UserInfo this_00;
        UserGoodsObj pGVar7;
        string LNENGBAHBKI;
        UILabel this_01;
        int local_34;

        local_34 = 0;
        pPVar5 = PvPManager.Instance;
        GVar2 = pPVar5.mPvpState;
        if ((GVar2) != (EPVP_STATE.REVENGE))
        {
            if ((GVar2) == (EPVP_STATE.FRIEND))
            {
                pGVar6 = this.JOJCLCKLDDG.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                if ((this.CNAGPHGOKIG) != (null))
                {
                    pGVar6 = this.CNAGPHGOKIG.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, false);
                    if ((this.KHHPMGDJALH) != (null))
                    {
                        pGVar6 = this.KHHPMGDJALH.gameObject;
                        UtilityClass.SetActiveSafe(pGVar6, true);
                        return;
                    }
                }
            }
            if ((GVar2) != (EPVP_STATE.NORMAL))
            {
                return;
            }
        }
        pGVar6 = this.JOJCLCKLDDG.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pGVar6 = this.CNAGPHGOKIG.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pGVar6 = this.KHHPMGDJALH.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        this_00 = UserInfo.Instance;
        pGVar7 = this_00.Goods;
        iVar1 = pGVar7.mHonorPoint;
        pPVar5 = PvPManager.Instance;
        if ((pPVar5) != (null))
        {
            uVar3 = pPVar5.mPrevHonorPoint;
            iVar4 = this.GetDailyHonorCount(GDCDAPAAKAG);
            local_34 = ((iVar1) - (uVar3)) - (iVar4);
            this_01 = this.JOJCLCKLDDG;
            LNENGBAHBKI = Inlined.FUN_024e61d4(local_34);
            if ((this_01) != (null))
            {
                this_01.text = LNENGBAHBKI;
                return;
            }
        }
    }

    public void SetInfo(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        string BGJPPJGAGKJ;
        bool bVar2;
        GameDefine.EPVP_STATE GVar3;
        int iVar4;
        int iVar5;
        ECHAR_ATTACK_RANGE_TYPE GVar6;
        TableManager pTVar7;
        string pSVar8;
        UserInfo pUVar9;
        GameObject pGVar11;
        PvPManager pPVar12;
        Transform pTVar13;
        List<ArrangedChar> this_00;
        object pUVar14;
        string ppSVar18;
        int uVar19;
        UILabel pUVar20;
        int iVar21;
        Char[] pUVar22;
        UISprite[] pUVar23;
        UISprite pUVar24;
        int uVar25;

        pUVar20 = this.PHMAMCCLJGI.mLbLevel;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("battleready0021");
        pUVar9 = UserInfo.Instance;
        var local_838 = pUVar9.UserInfoObj;
        pSVar8 = UtilityClass.StrFormat(pSVar8, local_838.mLevel);
        pUVar20.text = pSVar8;
        pUVar20 = this.PHMAMCCLJGI.mLbName;
        pUVar9 = UserInfo.Instance;
        var local_948 = pUVar9.UserInfoObj;
        pSVar8 = local_948.mGameNickName.ToString();
        pUVar20.text = pSVar8;
        UtilityClass.SetActiveSafe(this.PHMAMCCLJGI.mGoLose, false);
        UtilityClass.SetActiveSafe(this.PHMAMCCLJGI.mGoWin, false);
        pUVar20 = this.PHMAMCCLJGI.mLbScore_minus;
        pGVar11 = pUVar20.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, false);
        pUVar20 = this.PHMAMCCLJGI.mLbScore_plus;
        pGVar11 = pUVar20.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, false);
        pPVar12 = PvPManager.Instance;
        GVar3 = pPVar12.mPvpState;
        if ((GVar3) == (EPVP_STATE.NORMAL))
        {
            bVar2 = GDCDAPAAKAG.ContainsKey("my_score");
            if (bVar2)
            {
                pUVar14 = GDCDAPAAKAG["my_score"];
                iVar4 = Convert.ToInt32(pUVar14);
                pUVar20 = this.PHMAMCCLJGI.mLbScore;
                pSVar8 = Inlined.FUN_024e6208(iVar4, "N0");
                pUVar20.text = pSVar8;
                bVar2 = GDCDAPAAKAG.ContainsKey("win_score");
                if (bVar2)
                {
                    pUVar14 = GDCDAPAAKAG["win_score"];
                    iVar4 = Convert.ToInt32(pUVar14);
                }
                else
                {
                    iVar4 = 0;
                }
                bVar2 = GDCDAPAAKAG.ContainsKey("lose_score");
                if (bVar2)
                {
                    pUVar14 = GDCDAPAAKAG["lose_score"];
                    iVar5 = Convert.ToInt32(pUVar14);
                }
                else
                {
                    iVar5 = 0;
                }
                if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                {
                    pGVar11 = this.PHMAMCCLJGI.mGoWin;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                    pUVar20 = this.PHMAMCCLJGI.mLbScore_plus;
                    pGVar11 = pUVar20.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                    pUVar20 = this.PHMAMCCLJGI.mLbScore_plus;
                    pSVar8 = UtilityClass.StrFormat("(+{0})", iVar4);
                }
                else
                {
                    pGVar11 = this.PHMAMCCLJGI.mGoLose;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                    pUVar20 = this.PHMAMCCLJGI.mLbScore_minus;
                    pGVar11 = pUVar20.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                    pUVar20 = this.PHMAMCCLJGI.mLbScore_minus;
                    pSVar8 = UtilityClass.StrFormat("({0})", iVar5);
                }
                pUVar20.text = pSVar8;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("successive");
            if (bVar2)
            {
                pUVar14 = GDCDAPAAKAG["successive"];
                iVar4 = Convert.ToInt32(pUVar14);
                pUVar20 = this.PHMAMCCLJGI.mLbSuccessive;
                if ((iVar4) < (2))
                {
                    pGVar11 = pUVar20.gameObject;
                    bVar2 = false;
                    UtilityClass.SetActiveSafe(pGVar11, bVar2);
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("battleresult0051");
                    pSVar8 = UtilityClass.StrFormat(pSVar8, iVar4);
                    pUVar20.text = pSVar8;
                    if ((iVar4) == (4))
                    {
                        Achievement.Clear(3);
                    }
                }
            }
        }
        else
        {
            pPVar12 = PvPManager.Instance;
            GVar3 = pPVar12.mPvpState;
            if ((GVar3) == (EPVP_STATE.FRIEND))
            {
                pUVar20 = this.PHMAMCCLJGI.mLbScore;
                pTVar13 = pUVar20.transform;
                pTVar13 = pTVar13.parent;
                pGVar11 = pTVar13.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, false);
                pUVar20 = this.PHMAMCCLJGI.mLbSuccessive;
                pGVar11 = pUVar20.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, false);
                if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                {
                    pGVar11 = this.PHMAMCCLJGI.mGoWin;
                }
                else
                {
                    pGVar11 = this.PHMAMCCLJGI.mGoLose;
                }
                bVar2 = true;
                UtilityClass.SetActiveSafe(pGVar11, bVar2);
            }
            else
            {
                pPVar12 = PvPManager.Instance;
                GVar3 = pPVar12.mPvpState;
                if ((GVar3) == (EPVP_STATE.REVENGE))
                {
                    bVar2 = GDCDAPAAKAG.ContainsKey("my_score");
                    if (bVar2)
                    {
                        pUVar14 = GDCDAPAAKAG["my_score"];
                        iVar4 = Convert.ToInt32(pUVar14);
                        pUVar20 = this.PHMAMCCLJGI.mLbScore;
                        pSVar8 = Inlined.FUN_024e6208(iVar4, "N0");
                        pUVar20.text = pSVar8;
                        bVar2 = GDCDAPAAKAG.ContainsKey("win_score");
                        if (bVar2)
                        {
                            pUVar14 = GDCDAPAAKAG["win_score"];
                            iVar4 = Convert.ToInt32(pUVar14);
                        }
                        else
                        {
                            iVar4 = 0;
                        }
                        bVar2 = GDCDAPAAKAG.ContainsKey("lose_score");
                        if (bVar2)
                        {
                            pUVar14 = GDCDAPAAKAG["lose_score"];
                            iVar5 = Convert.ToInt32(pUVar14);
                        }
                        else
                        {
                            iVar5 = 0;
                        }
                        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            pGVar11 = this.PHMAMCCLJGI.mGoWin;
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            pUVar20 = this.PHMAMCCLJGI.mLbScore_plus;
                            pGVar11 = pUVar20.gameObject;
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            pUVar20 = this.PHMAMCCLJGI.mLbScore_plus;
                            pSVar8 = UtilityClass.StrFormat("(+{0})", iVar4);
                        }
                        else
                        {
                            pGVar11 = this.PHMAMCCLJGI.mGoLose;
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            pUVar20 = this.PHMAMCCLJGI.mLbScore_minus;
                            pGVar11 = pUVar20.gameObject;
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            pUVar20 = this.PHMAMCCLJGI.mLbScore_minus;
                            pSVar8 = UtilityClass.StrFormat("({0})", iVar5);
                        }
                        pUVar20.text = pSVar8;
                        pUVar20 = this.PHMAMCCLJGI.mLbSuccessive;
                        pGVar11 = pUVar20.gameObject;
                        bVar2 = false;
                        UtilityClass.SetActiveSafe(pGVar11, bVar2);
                    }
                }
            }
        }
        pUVar9 = UserInfo.Instance;
        this_00 = pUVar9.LoadArrangedChars(false);
        iVar21 = 0;
        uVar19 = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (iVar21))
            {
                break;
            }
            var local_838_00 = this_00[iVar21];
            if ((local_838_00.mIsNexus) == (false))
            {
                pTVar7 = TableManager.Instance;
                local_838_00 = this_00[iVar21];
                var local_508 = pTVar7.GetCharacterTable(local_838_00.mCharObj.mID);
                var GStack_120 = local_508;
                var local_948_00 = this_00[iVar21];
                var auStack_258 = local_948_00;
                var local_530 = Inlined.FUN_01a25344(auStack_258.mCharObj);
                var local_150 = local_530;
                pUVar22 = this.PHMAMCCLJGI.mChars;
                pGVar11 = pUVar22[uVar19].mGo;
                UtilityClass.SetActiveSafe(pGVar11, true);
                var local_5e0 = local_150;
                CharRscTableStr auStack_5b8 = new();
                Inlined.FUN_01a25648(ref auStack_5b8, GStack_120, local_5e0);
                pSVar8 = auStack_5b8.mPortraitSprite;
                pUVar22 = this.PHMAMCCLJGI.mChars;
                pUVar24 = pUVar22[uVar19].mSpChar;
                UIUtilityClass.SetSprite(pSVar8, pUVar24);
                pUVar22 = this.PHMAMCCLJGI.mChars;
                pUVar24 = pUVar22[uVar19].mSpRange;
                pTVar7 = TableManager.Instance;
                GVar6 = pTVar7.GetAttackRangeType(GStack_120.mAttackRangeTableID);
                pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(GVar6, EPARTY_TYPE.USER, false);
                pUVar24.spriteName = pSVar8;
                pUVar22 = this.PHMAMCCLJGI.mChars;
                pUVar20 = pUVar22[uVar19].mLbLevel;
                var local_6e8 = this_00[iVar21];
                auStack_258 = local_6e8;
                pSVar8 = Inlined.FUN_024e61d4(auStack_258.mCharObj.mLevel);
                pUVar20.text = pSVar8;
                pUVar22 = this.PHMAMCCLJGI.mChars;
                UtilityClass.SetActiveSafe(pUVar22[uVar19].mGoLegendFrame, (GStack_120.mLegendType) != (0));
                if ((GStack_120.mGrade) != (0))
                {
                    uVar25 = 0;
                    do
                    {
                        pUVar22 = this.PHMAMCCLJGI.mChars;
                        pUVar23 = pUVar22[uVar19].mSpGrades;
                        pGVar11 = pUVar23[uVar25].gameObject;
                        UtilityClass.SetActiveSafe(pGVar11, true);
                        bVar2 = GStack_120.mIsAwaken;
                        pUVar22 = this.PHMAMCCLJGI.mChars;
                        pUVar23 = pUVar22[uVar19].mSpGrades;
                        pUVar24 = pUVar23[uVar25];
                        if (((GStack_120.mLegendType) == (0)) || ((GStack_120.mIsAwaken) == (false)))
                        {
                            pSVar8 = UIUtilityClass.GetSpriteName_Grade((bVar2) != (false));
                        }
                        else
                        {
                            pSVar8 = UIUtilityClass.GetSpriteName_GradeLegend(true);
                        }
                        pUVar24.spriteName = pSVar8;
                        uVar25 = (uVar25) + (1);
                    } while ((uVar25) < (GStack_120.mGrade));
                }
                uVar19 = (uVar19) + (1);
            }
            iVar21 = (iVar21) + (1);
        }
        pPVar12 = PvPManager.Instance;
        var local_838_01 = pPVar12.mSelectedEnemyBattleList;
        pUVar20 = this.MPFDOFICBHK.mLbLevel;
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("battleready0021");
        pSVar8 = UtilityClass.StrFormat(pSVar8, local_838_01.mLevel);
        pUVar20.text = pSVar8;
        pUVar20 = this.MPFDOFICBHK.mLbName;
        pUVar20.text = local_838_01.mGameNickName;
        UtilityClass.SetActiveSafe(this.MPFDOFICBHK.mGoLose, false);
        UtilityClass.SetActiveSafe(this.MPFDOFICBHK.mGoWin, false);
        pUVar20 = this.MPFDOFICBHK.mLbScore_minus;
        pGVar11 = pUVar20.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, false);
        pUVar20 = this.MPFDOFICBHK.mLbScore_plus;
        pGVar11 = pUVar20.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, false);
        pPVar12 = PvPManager.Instance;
        GVar3 = pPVar12.mPvpState;
        int puVar15;
        if ((GVar3) == (EPVP_STATE.NORMAL))
        {
            bVar2 = GDCDAPAAKAG.ContainsKey("battle_user_score");
            if (!(bVar2))
            {
                goto LAB_01da2c24;
            }
            pUVar14 = GDCDAPAAKAG["battle_user_score"];
            iVar4 = Convert.ToInt32(pUVar14);
            pUVar20 = this.MPFDOFICBHK.mLbScore;
            puVar15 = iVar4;
        }
        else
        {
            pPVar12 = PvPManager.Instance;
            GVar3 = pPVar12.mPvpState;
            if ((GVar3) == (EPVP_STATE.FRIEND))
            {
                pUVar20 = this.MPFDOFICBHK.mLbScore;
                pTVar13 = pUVar20.transform;
                pTVar13 = pTVar13.parent;
                pGVar11 = pTVar13.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, false);
                if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                {
                    pGVar11 = this.MPFDOFICBHK.mGoLose;
                }
                else
                {
                    pGVar11 = this.MPFDOFICBHK.mGoWin;
                }
                UtilityClass.SetActiveSafe(pGVar11, true);
                goto LAB_01da2c24;
            }
            pPVar12 = PvPManager.Instance;
            GVar3 = pPVar12.mPvpState;
            if ((GVar3) != (EPVP_STATE.REVENGE))
            {
                goto LAB_01da2c24;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("battle_user_score");
            if (!(bVar2))
            {
                goto LAB_01da2c24;
            }
            pUVar14 = GDCDAPAAKAG["battle_user_score"];
            iVar4 = Convert.ToInt32(pUVar14);
            pUVar20 = this.MPFDOFICBHK.mLbScore;
            puVar15 = iVar4;
        }
        pSVar8 = Inlined.FUN_024e6208(puVar15, "N0");
        pUVar20.text = pSVar8;
        bVar2 = GDCDAPAAKAG.ContainsKey("win_score");
        if (bVar2)
        {
            pUVar14 = GDCDAPAAKAG["win_score"];
            iVar4 = Convert.ToInt32(pUVar14);
        }
        else
        {
            iVar4 = 0;
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("lose_score");
        if (bVar2)
        {
            pUVar14 = GDCDAPAAKAG["lose_score"];
            iVar5 = Convert.ToInt32(pUVar14);
        }
        else
        {
            iVar5 = 0;
        }
        int pEVar10;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar11 = this.MPFDOFICBHK.mGoLose;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pUVar20 = this.MPFDOFICBHK.mLbScore_minus;
            pGVar11 = pUVar20.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pUVar20 = this.MPFDOFICBHK.mLbScore_minus;
            pEVar10 = iVar5;
            ppSVar18 = "({0})";
        }
        else
        {
            pGVar11 = this.MPFDOFICBHK.mGoWin;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pUVar20 = this.MPFDOFICBHK.mLbScore_plus;
            pGVar11 = pUVar20.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pUVar20 = this.MPFDOFICBHK.mLbScore_plus;
            pEVar10 = iVar4;
            ppSVar18 = "(+{0})";
        }
        pSVar8 = UtilityClass.StrFormat(ppSVar18, pEVar10);
        pUVar20.text = pSVar8;
    LAB_01da2c24:
        iVar21 = 0;
        uVar19 = 0;
        do
        {
            iVar4 = local_838_01.mCharacterInfos.Count;
            if ((iVar4) <= (iVar21))
            {
                return;
            }
            pTVar7 = TableManager.Instance;
            var local_838_02 = local_838_01.mCharacterInfos[iVar21];
            var local_6e8 = pTVar7.GetCharacterTable(local_838_02.mCharObj.mID);
            var GStack_318 = local_6e8;
            var local_948_01 = local_838_01.mCharacterInfos[iVar21];
            var auStack_450 = local_948_01;
            var local_508 = Inlined.FUN_01a25344(auStack_450.mCharObj);
            var local_340 = local_508;
            var uVar16 = Inlined.FUN_01a25b94(GStack_318);
            if (!uVar16)
            {
                pUVar22 = this.MPFDOFICBHK.mChars;
                pGVar11 = pUVar22[uVar19].mGo;
                UtilityClass.SetActiveSafe(pGVar11, true);
                var local_970 = local_340;
                CharRscTableStr local_948_00 = new();
                Inlined.FUN_01a25648(ref local_948_00, GStack_318, local_970);
                BGJPPJGAGKJ = local_948_00.mPortraitSprite;
                pUVar22 = this.MPFDOFICBHK.mChars;
                pUVar24 = pUVar22[uVar19].mSpChar;
                UIUtilityClass.SetSprite(BGJPPJGAGKJ, pUVar24);
                pUVar22 = this.MPFDOFICBHK.mChars;
                pUVar24 = pUVar22[uVar19].mSpRange;
                pTVar7 = TableManager.Instance;
                GVar6 = pTVar7.GetAttackRangeType(GStack_318.mAttackRangeTableID);
                pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(GVar6, EPARTY_TYPE.ENEMY, false);
                pUVar24.spriteName = pSVar8;
                pUVar22 = this.MPFDOFICBHK.mChars;
                pUVar20 = pUVar22[uVar19].mLbLevel;
                local_838_02 = local_838_01.mCharacterInfos[iVar21];
                auStack_450 = local_838_02;
                pSVar8 = Inlined.FUN_024e61d4(auStack_450.mCharObj.mLevel);
                pUVar20.text = pSVar8;
                pUVar22 = this.MPFDOFICBHK.mChars;
                UtilityClass.SetActiveSafe(pUVar22[uVar19].mGoLegendFrame, (GStack_318.mLegendType) != (0));
                if ((GStack_318.mGrade) != (0))
                {
                    uVar25 = 0;
                    do
                    {
                        pUVar22 = this.MPFDOFICBHK.mChars;
                        pUVar23 = pUVar22[uVar19].mSpGrades;
                        pGVar11 = pUVar23[uVar25].gameObject;
                        UtilityClass.SetActiveSafe(pGVar11, true);
                        bVar2 = GStack_318.mIsAwaken;
                        pUVar22 = this.MPFDOFICBHK.mChars;
                        pUVar23 = pUVar22[uVar19].mSpGrades;
                        pUVar24 = pUVar23[uVar25];
                        if (((GStack_318.mLegendType) == (0)) || ((GStack_318.mIsAwaken) == (false)))
                        {
                            pSVar8 = UIUtilityClass.GetSpriteName_Grade((bVar2) != (false));
                        }
                        else
                        {
                            pSVar8 = UIUtilityClass.GetSpriteName_GradeLegend(true);
                        }
                        pUVar24.spriteName = pSVar8;
                        uVar25 = (uVar25) + (1);
                    } while ((uVar25) < (GStack_318.mGrade));
                }
                uVar19 = (uVar19) + (1);
            }
            iVar21 = (iVar21) + (1);
        } while (true);
    }


    public override void CustomBackFunction()
    {
        bool bVar1;

        bVar1 = this.CanUseBackFunction;
        if (bVar1)
        {
            this.ClickBack();
            return;
        }
        return;
    }

    public void ClickBack()
    {
        SceneType UVar1;
        UPSceneManager this_00;
        UIManager this_01;

        if ((this.ICEOKCMKBKM) != (null))
        {
            this.ICEOKCMKBKM.Invoke();
        }
        this_00 = UPSceneManager.Instance;
        UVar1 = this_00.CurrentSceneType;
        if ((UVar1) != (UPSceneManager.SceneType.Lobby))
        {
            if ((UVar1) == (UPSceneManager.SceneType.Battle))
            {
                this.ClickDungeon();
                return;
            }
            return;
        }
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Result_PVP);
        return;
    }

    public UI_Result_PVP() : base()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.DLOCDCJCBEK = this_00;
        return;
    }

    public void InitButtons()
    {
        GameDefine.ESTAGE_TYPE GVar1;
        UPSceneManager.SceneType UVar2;
        GameDefine.EPVP_STATE GVar3;
        Transform pTVar4;
        UIButton this_00;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        TweenAlpha[] pTVar9;
        UIButton this_01;
        GameInfo this_02;
        UPSceneManager this_03;
        PvPManager pPVar11;
        GameObject pGVar12;
        object IPJKHGDPJFJ;
        List<EventDelegate> pLVar13;
        TweenAlpha pTVar14;
        uint uVar15;
        int local_64;

        local_64 = 0;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Root/Group_Btn/Button_Exit");
        this_00 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(this_00.onClick, this.ClickBack);
        this_00.CacheDefaultColor();
        pTVar4 = this_00.transform;
        pTVar4 = pTVar4.Find("Background/Label");
        pUVar6 = pTVar4.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        if ((pTVar7) != (null))
        {
            pSVar8 = pTVar7.GetDescription("battleresult_0033");
            pUVar6.text = pSVar8;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Root/Group_Btn/Button_Exit/Background");
            pTVar9 = pTVar4.GetComponents<TweenAlpha>();
            uVar15 = 0;
            while (true)
            {
                if ((pTVar9.Length) <= (uVar15))
                {
                    break;
                }
                pTVar14 = pTVar9[uVar15];
                if ((pTVar14.duration) != (0.0))
                {
                    pTVar14 = pTVar9[uVar15];
                    pLVar13 = pTVar14.onFinished;
                    EventDelegate.Set(pLVar13, this.OnFxFinished);
                }
                uVar15 = (uVar15) + (1);
            }
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Root/Group_Btn/Button_Regame");
            this_01 = pTVar4.GetComponent<UIButton>();
            pTVar4 = this_01.transform;
            if ((pTVar4) != (null))
            {
                pTVar4 = pTVar4.Find("Background/Label");
                pUVar6 = pTVar4.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("arena_0125");
                pUVar6.text = pSVar8;
                this_02 = GameInfo.Instance;
                GVar1 = this_02.GetStageType();
                if (GVar1 == ESTAGE_TYPE.PVP_STAGE)
                {
                    this_03 = UPSceneManager.Instance;
                    UVar2 = this_03.CurrentSceneType;
                    if ((UVar2) == (UPSceneManager.SceneType.Battle))
                    {
                        pPVar11 = PvPManager.Instance;
                        GVar3 = pPVar11.mPvpState;
                        if ((GVar3) == (GameDefine.EPVP_STATE.NORMAL))
                        {
                            pGVar12 = this_01.gameObject;
                            pGVar12.SetActive(true);
                            pTVar4 = this_01.transform;
                            if ((pTVar4) != (null))
                            {
                                pTVar4 = pTVar4.Find("Background/Icon/Label_Info");
                                pUVar6 = pTVar4.GetComponent<UILabel>();
                                pPVar11 = PvPManager.Instance;
                                if ((pPVar11) != (null))
                                {
                                    local_64 = pPVar11.GetNeedPvpTicket();
                                    IPJKHGDPJFJ = Inlined.FUN_024e61d4(local_64);
                                    pSVar8 = UtilityClass.StrFormat("-{0}", IPJKHGDPJFJ);
                                    if ((pUVar6) != (null))
                                    {
                                        pUVar6.text = pSVar8;
                                        if ((this_01) != (null))
                                        {
                                            EventDelegate.Set(this_01.onClick, () =>
                                            {
                                                bool bVar1;
                                                PvPManager pPVar2;

                                                pPVar2 = PvPManager.Instance;
                                                bVar1 = pPVar2.IsSeason();
                                                if (!(bVar1))
                                                {
                                                    pPVar2 = PvPManager.Instance;
                                                    pPVar2.ShowIsNotSeason(null);
                                                    return;
                                                }
                                                bVar1 = UIUtilityClass.IsEnoughTicket();
                                                if (!(bVar1))
                                                {
                                                    UIUtilityClass.ShowNotEnoughTicket(null);
                                                    return;
                                                }
                                                pPVar2 = PvPManager.Instance;
                                                pPVar2.SendRankBattleMatching(() =>
                                                {
                                                    this.ClickRetry();
                                                    return;
                                                });
                                                return;
                                            });
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                pGVar12 = this_01.gameObject;
                if ((pGVar12) != (null))
                {
                    pGVar12.SetActive(false);
                    return;
                }
            }
        }
    }

    public void OnFxFinished()
    {
        bool bVar1;
        EBATTLE_RESULT_TYPE LNENGBAHBKI;
        SceneType UVar2;
        GameDefine.EPVP_STATE GVar3;
        BattleRule this_00;
        UIManager this_01;
        UPSceneManager this_02;
        PvPManager this_03;
        GameInfo pGVar4;
        IEnumerator routine;
        UI_Battle this_04;

        this_00 = BattleRule.Instance;
        LNENGBAHBKI = this_00.GetBattleResultTypeEnum();
        Flag.EnumBattleResult = LNENGBAHBKI;
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        this.CanUseBackFunction = true;
        if ((this.IIJDCKKAKBD) != (null))
        {
            this.IIJDCKKAKBD.Invoke();
        }
        this_02 = UPSceneManager.Instance;
        UVar2 = this_02.CurrentSceneType;
        if ((UVar2) == (UPSceneManager.SceneType.Battle))
        {
            this_03 = PvPManager.Instance;
            GVar3 = this_03.mPvpState;
            if ((GVar3) == (EPVP_STATE.NORMAL))
            {
                pGVar4 = GameInfo.Instance;
                bVar1 = pGVar4.IsPlayingPvpSeriesBattle();
                if (bVar1)
                {
                    bVar1 = UIUtilityClass.IsEnoughTicket();
                    if (bVar1)
                    {
                        routine = this.StartDelayedSeriesBattle();
                        this.StartCoroutine(routine);
                        return;
                    }
                }
                bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.PVP_SERIES_BATTLE);
                if (bVar1)
                {
                    pGVar4 = GameInfo.Instance;
                    pGVar4.ShowPvpSeriesBattleReward();
                }
                this_04 = UI_Battle.Instance;
                this_04.SetActive_RepeatBattle(false);
                return;
            }
        }
        return;
    }

    public Info GetInfo(Transform NFIPLOKHHHN)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        GameObject pGVar4;
        UILabel pUVar5;
        UILabel pUVar6;
        UILabel pUVar7;
        UILabel pUVar8;
        UILabel pUVar9;
        UILabel pUVar10;
        TableManager this_00;
        string pSVar11;
        Char[] pUVar12;
        GameObject pGVar14;
        Transform pTVar16;
        UISprite pUVar17;
        UISprite[] pUVar18;
        UILabel pUVar20;
        UISprite[] ppUVar21;
        int uVar22;
        GameObject ppGVar23;
        int uVar24;
        int local_68;
        int local_64;

        pTVar2 = NFIPLOKHHHN.Find("Base/Label_WinningStreak");
        bVar1 = pTVar2 != null;
        pUVar20 = null;
        if (bVar1)
        {
            pUVar20 = pTVar2.GetComponent<UILabel>();
        }
        pTVar2 = NFIPLOKHHHN.Find("Base/Lose");
        pGVar3 = pTVar2.gameObject;
        pTVar2 = NFIPLOKHHHN.Find("Base/Win");
        pGVar4 = pTVar2.gameObject;
        pTVar2 = NFIPLOKHHHN.Find("Base/Group_Info/Label_Lv");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Base/Group_Info/Label_Name");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Base/Label_Point/Label_Score");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar2 = NFIPLOKHHHN.Find("Base/Label_Point/Label_Score_Minus");
        pUVar8 = pTVar2.GetComponent<UILabel>();
        if ((NFIPLOKHHHN) != (null))
        {
            pTVar2 = NFIPLOKHHHN.Find("Base/Label_Point/Label_Score_Plus");
            pUVar9 = pTVar2.GetComponent<UILabel>();
            pTVar2 = NFIPLOKHHHN.transform;
            pTVar2 = pTVar2.Find("Base/Label_Point/Label_Point");
            pUVar10 = pTVar2.GetComponent<UILabel>();
            this_00 = TableManager.Instance;
            pSVar11 = this_00.GetDescription("rankgame_winpoint");
            pUVar10.text = pSVar11;
            pUVar12 = new Char[5];
            uVar24 = 0;
            while (true)
            {
                if ((pUVar12.Length) <= (uVar24))
                {
                    var __return_storage_ptr__ = new Info
                    {
                        mLbLevel = pUVar5,
                        mLbName = pUVar6,
                        mLbSuccessive = pUVar20,
                        mGoWin = pGVar4,
                        mGoLose = pGVar3,
                        mLbScore = pUVar7,
                        mLbScore_plus = pUVar9,
                        mLbScore_minus = pUVar8,
                        mChars = pUVar12
                    };
                    return __return_storage_ptr__;
                }
                local_64 = uVar24;
                pSVar11 = UtilityClass.StrFormat("Base/Group_Info/Group_Character/Portrait{0}", local_64);
                pTVar2 = NFIPLOKHHHN.Find(pSVar11);
                pGVar14 = pTVar2.gameObject;
                pUVar12[uVar24].mGo = pGVar14;
                ppGVar23 = pUVar12[uVar24].mGo;
                pTVar16 = pTVar2.Find("base/Character/Image");
                pUVar17 = pTVar16.GetComponent<UISprite>();
                pUVar12[uVar24].mSpChar = pUVar17;
                pTVar16 = pTVar2.Find("base/Label_Lv");
                pUVar10 = pTVar16.GetComponent<UILabel>();
                pUVar12[uVar24].mLbLevel = pUVar10;
                pTVar16 = pTVar2.Find("base/Character/Area");
                pUVar17 = pTVar16.GetComponent<UISprite>();
                pUVar12[uVar24].mSpRange = pUVar17;
                pTVar16 = pTVar2.Find("Frame_Legend");
                pGVar14 = pTVar16.gameObject;
                if ((pUVar12.Length) <= (uVar24))
                {
                    break;
                }
                pUVar12[uVar24].mGoLegendFrame = pGVar14;
                UtilityClass.SetActiveSafe(pGVar14, false);
                pUVar18 = new UISprite[6];
                uVar22 = 0;
                pUVar12[uVar24].mSpGrades = pUVar18;
                ppUVar21 = pUVar12[uVar24].mSpGrades;
                while (true)
                {
                    if ((ppUVar21.Length) <= (uVar22))
                    {
                        break;
                    }
                    pUVar18 = ppUVar21;
                    local_68 = uVar22;
                    pSVar11 = UtilityClass.StrFormat("base/GradeGroup/Grade{0}", local_68);
                    pTVar16 = pTVar2.Find(pSVar11);
                    pUVar17 = pTVar16.GetComponent<UISprite>();
                    pUVar18[uVar22] = pUVar17;
                    pUVar18 = ppUVar21;
                    pGVar14 = pUVar18[uVar22].gameObject;
                    UtilityClass.SetActiveSafe(pGVar14, false);
                    uVar22 = (uVar22) + (1);
                }
                pGVar14 = ppGVar23;
                UtilityClass.SetActiveSafe(pGVar14, false);
                uVar24 = (uVar24) + (1);
            }
        }
        return new();
    }

    public IEnumerator StartDelayedSeriesBattle()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UIManager pUVar2;
        GameInfo pGVar3;
        PvPManager this_00;
        UI_Battle this_02;
        WaitForSeconds pWVar4;
        UI_Result_PVP this_03;

        while (true)
        {
            this_03 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_03.CanUseBackFunction = true;
                pUVar2 = UIManager.Instance;
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                pGVar3 = GameInfo.Instance;
                bVar1 = pGVar3.IsPlayingPvpSeriesBattle();
                if (bVar1)
                {
                    bVar1 = UIUtilityClass.IsValidPvpSeriesBattle();
                    if (bVar1)
                    {
                        pGVar3 = GameInfo.Instance;
                        bVar1 = pGVar3.IsEnablePvpSeriesBattleNext();
                        if (bVar1)
                        {
                            this_00 = PvPManager.Instance;
                            this_00.SendRankBattleMatching(() =>
                            {
                                UI_Battle this_00;

                                this_00 = UI_Battle.Instance;
                                this_00.SetActive_RepeatBattle(false);
                                this.ClickRetry();
                                return;
                            });
                            yield break;
                        }
                    }
                }
                pGVar3 = GameInfo.Instance;
                pGVar3.ShowPvpSeriesBattleReward();
                this_02 = UI_Battle.Instance;
                this_02.SetActive_RepeatBattle(false);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_03.CanUseBackFunction = false;
                pUVar2 = UIManager.Instance;
                pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                pWVar4 = this_03.DLOCDCJCBEK;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        ParticleSystem[] pPVar2;
        UI_Result_PVP pUVar3;
        int uVar4;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar3 = this;
                DKPPOLODFOJ = -(1);
                pUVar3.KBAIKKALGIM.Play(true);
                uVar4 = 0;
                while (true)
                {
                    if ((pUVar3.GLODAFGNEEK.Length) <= (uVar4))
                    {
                        break;
                    }
                    pPVar2 = pUVar3.GLODAFGNEEK;
                    pPVar2[uVar4].Play();
                    uVar4 = (uVar4) + (1);
                }
                SoundHelper.Play("se_ui_elevate_result_01", 35.0f);
                SoundHelper.Play("se_ui_elevate_result_01", 80.0f);
                SoundHelper.Play("se_ui_elevate_result_02", 130.0f);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void ShowDailyReward(List<RewardItemObj> AOJCOANICCJ, int IDMNGAEOCBB, int GAKNNNIAMLB, int AJNMENFGNGC)
    {
        UIManager this_01;
        UI_Popup_Reward this_02;
        TableManager pTVar2;
        string GAFAKDPMIEG;
        string pSVar3;
        string pSVar4;
        string IBCMBJBAJOD;
        List<RewardItemObj> this_04;
        RewardItemObj LDINNJBBFJJ;
        PvpGrade GStack_90;

        var score = GAKNNNIAMLB;
        var index = IDMNGAEOCBB;
        var rewardItemObj = AOJCOANICCJ;
        var winCount = AJNMENFGNGC;
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        pTVar2 = TableManager.Instance;
        GAFAKDPMIEG = pTVar2.GetDescription("pvp_daily_reward_04");
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("pvp_daily_reward_01");
        var uStack_64 = winCount;
        pSVar3 = UtilityClass.StrFormat(pSVar3, uStack_64);
        pTVar2 = TableManager.Instance;
        if ((pTVar2) != (null))
        {
            GStack_90 = pTVar2.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, score);
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription(GStack_90.mDescription);
            pTVar2 = TableManager.Instance;
            IBCMBJBAJOD = pTVar2.GetDescription("pvp_daily_reward_02");
            pSVar4 = UtilityClass.StrFormat_1("{0} {1}", pSVar4, IBCMBJBAJOD);
            this_04 = rewardItemObj;
            LDINNJBBFJJ = this_04[index];
            this_02.Init(GAFAKDPMIEG, pSVar4, LDINNJBBFJJ, () =>
            {
                int iVar1;
                int iVar2;
                GameObject pGVar5;

                iVar1 = index;
                iVar2 = rewardItemObj.Count;
                if (((iVar1) + (1)) < (iVar2))
                {
                    this.ShowDailyReward(rewardItemObj, (index) + (1), score, winCount);
                }
                iVar1 = winCount;
                if ((iVar1) == (10))
                {
                    var pUVar4_00 = this.MLELHAJKDOG.mItems;
                    pGVar5 = pUVar4_00[2].mGoCanGet;
                    pGVar5.SetActive(false);
                    pUVar4_00 = this.MLELHAJKDOG.mItems;
                    pGVar5 = pUVar4_00[2].mGoTaken;
                }
                else if (iVar1 == 5)
                {
                    var pUVar4_00 = this.MLELHAJKDOG.mItems;
                    pGVar5 = pUVar4_00[1].mGoCanGet;
                    pGVar5.SetActive(false);
                    pUVar4_00 = this.MLELHAJKDOG.mItems;
                    pGVar5 = pUVar4_00[1].mGoTaken;
                }
                else
                {
                    if ((iVar1) != (3))
                    {
                        return;
                    }
                    var pUVar4_00 = this.MLELHAJKDOG.mItems;
                    pGVar5 = pUVar4_00[0].mGoCanGet;
                    pGVar5.SetActive(false);
                    pUVar4_00 = this.MLELHAJKDOG.mItems;
                    pGVar5 = pUVar4_00[0].mGoTaken;
                }
                if ((pGVar5) != (null))
                {
                    pGVar5.SetActive(true);
                    return;
                }
            }, 0, pSVar3);
            return;
        }
    }
}