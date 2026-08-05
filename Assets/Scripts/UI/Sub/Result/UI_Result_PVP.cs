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
            pGVar7.AddReward_RepeatBattle_1(0, 0, 0, 0, ABGAJNCDLLL == EBATTLE_RESULT_TYPE.SUCCESS, ABGAJNCDLLL != EBATTLE_RESULT_TYPE.SUCCESS, w22, iVar3, (iVar1 - uVar3) - iVar4);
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


    public UI_Result_PVP() : base()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.DLOCDCJCBEK = this_00;
        return;
    }

}