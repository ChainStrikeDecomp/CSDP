using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Result_Rival : Base_UI_Result
{
    private UIPlayTween KBAIKKALGIM; // 0x88
    private ParticleSystem[] GLODAFGNEEK; // 0x90
    private Info PHMAMCCLJGI; // 0x98
    private Info MPFDOFICBHK; // 0xC0
    private UILabel ELCLEEAKBDP; // 0xE8
    private UILabel FCDIOPONOKN; // 0xF0
    private UIButton PGDINMDGFLL; // 0xF8

    public struct Info
    {
        public UILabel mLbLevel; // 0x00
        public UILabel mLbName; // 0x08
        public GameObject mGoWin; // 0x10
        public GameObject mGoLose; // 0x18
        public Char[] mChars; // 0x20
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
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar5;
        return;
    }

    private void InitRewardPoint()
    {
        throw new System.NotImplementedException();
    }

    private void InitInfo()
    {
        throw new System.NotImplementedException();
    }

    private void InitButtons()
    {
        throw new System.NotImplementedException();
    }

    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        GameObject pGVar2;
        UIManager pUVar3;
        IEnumerator routine;
        Dictionary<string, object> GDCDAPAAKAG_00;

        pGVar2 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pUVar3 = UIManager.Instance;
        GDCDAPAAKAG_00 = null;
        bVar1 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar3 = UIManager.Instance;
            GDCDAPAAKAG_00 = null;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        this.SetInfo(ABGAJNCDLLL, GDCDAPAAKAG_00);
        this.SetRewards(ABGAJNCDLLL, GDCDAPAAKAG);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        pGVar2 = this.PGDINMDGFLL.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (ABGAJNCDLLL) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS));
        this.SetBackImageAndSoundByResult(ABGAJNCDLLL);
        return;
    }

    private void SetBackImageAndSoundByResult(EBATTLE_RESULT_TYPE aBGAJNCDLLL)
    {
        throw new System.NotImplementedException();
    }

    private IEnumerator StartEffect()
    {
        throw new System.NotImplementedException();
    }

    private void SetRewards(EBATTLE_RESULT_TYPE aBGAJNCDLLL, Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new System.NotImplementedException();
    }

    private void SetInfo(EBATTLE_RESULT_TYPE aBGAJNCDLLL, Dictionary<string, object> gDCDAPAAKAG_00)
    {
        throw new System.NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        bVar1 = this.CanUseBackFunction;
        if (bVar1)
        {
            this.ClickDungeon();
            return;
        }
        return;
    }
}