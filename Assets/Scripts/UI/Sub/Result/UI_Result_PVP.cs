using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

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

    private void InitDaily()
    {
        throw new NotImplementedException();
    }

    private void InitInfo()
    {
        throw new NotImplementedException();
    }

    private void InitRewardPoint()
    {
        throw new NotImplementedException();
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
        this.SetBackImageAndSoundByResult(ABGAJNCDLLL);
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

    private void SetBackImageAndSoundByResult(EBATTLE_RESULT_TYPE aBGAJNCDLLL)
    {
        throw new NotImplementedException();
    }

    private IEnumerator StartEffect()
    {
        throw new NotImplementedException();
    }

    private int GetDailyHonorCount(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetDaily(EBATTLE_RESULT_TYPE aBGAJNCDLLL, Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetRewardPoint(EBATTLE_RESULT_TYPE aBGAJNCDLLL_00, Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetInfo(EBATTLE_RESULT_TYPE aBGAJNCDLLL, Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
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

    private void ClickBack()
    {
        throw new NotImplementedException();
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
                                            // UI_Result_PVP__InitButtons_b__25_0
                                            EventDelegate.Set(this_01.onClick, () =>
                                            {
                                                throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}