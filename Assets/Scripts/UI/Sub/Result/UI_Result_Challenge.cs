using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Result_Challenge : Base_UI_Result
{
    private UI_Result_Char[] OAKJLFHJBNI; // 0x88
    private UIPlayTween KBAIKKALGIM; // 0x90
    private ParticleSystem[] GLODAFGNEEK; // 0x98
    private UIButton FHOHJFMKHBD; // 0xA0
    private UIButton OFEPBEENNJC; // 0xA8
    private UIButton FLLPCPGCEPF; // 0xB0
    private UIButton PGDINMDGFLL; // 0xB8
    private UILabel FCGLNGJLHPN; // 0xC0
    private GameObject CLKPONIAOBK; // 0xC8
    private GameObject CGHFMICOPLB; // 0xD0
    private GameObject FJNGIJDMPJB; // 0xD8
    private GameObject KAMCFAGNEEC; // 0xE0
    private GameObject JHGMIDHAKFC; // 0xE8
    private UILabel HGLIJDHDAIO; // 0xF0
    private UILabel MJBJPHIKBID; // 0xF8
    private UILabel LLMFGAHFFNM; // 0x100
    private UILabel CGPMJJGOEPD; // 0x108
    private UIGrid GKDCBDDHFBO; // 0x110
    private TweenPosition GAGDKEJODJE; // 0x118
    private UI_Result_Sub_Reward KHPHNMJNDJK; // 0x120
    private UI_Result_Sub_UserLv CIOJFJICHHL; // 0x128
    private GameDefine.EBATTLE_RESULT_TYPE JOEPFJACBNN; // 0x130
    private WaitForSeconds PGDPAMPGOIJ; // 0x138
    private List<GameDefine.CharacterObj> JEDGFIKJKGH; // 0x140

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pSVar3;
        GameObject pGVar5;
        UI_Result_Sub_Reward this_00;
        UI_Result_Sub_UserLv this_01;
        UILabel pUVar6;
        UISprite pUVar7;
        UI_Result_Sub_RepeatBattle pUVar8;
        ParticleSystem[] pPVar9;
        int uVar10;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Defeat/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Victory/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        pSVar3 = this.GetComponentsInChildren<ParticleSystem>(true);
        uVar10 = 0;
        this.GLODAFGNEEK = pSVar3;
        while (true)
        {
            if ((pSVar3.Length) <= (uVar10))
            {
                break;
            }
            pPVar9 = this.GLODAFGNEEK;
            pPVar9[uVar10].playOnAwake = false;
            pSVar3 = this.GLODAFGNEEK;
            uVar10 = (uVar10) + (1);
        }
        this.InitButtons();
        this.InitInfos();
        this.InitChars();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Reward");
        pGVar5 = pTVar1.gameObject;
        this_00 = pGVar5.AddComponent<UI_Result_Sub_Reward>();
        this.KHPHNMJNDJK = this_00;
        this_00.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base/Group_Player");
        pGVar5 = pTVar1.gameObject;
        this_01 = pGVar5.AddComponent<UI_Result_Sub_UserLv>();
        this.CIOJFJICHHL = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Goods_Info/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        this.KCEEOHCFJBA = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Goods_Info/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.GEEGEJJPFEB = pUVar7;
        this.SetCurTicket();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar7;
        this.SetHotTime();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Battle_Repeat");
        pGVar5 = pTVar1.gameObject;
        pUVar8 = pGVar5.AddComponent<UI_Result_Sub_RepeatBattle>();
        this.HBIILPJGMLF = pUVar8;
        return;
    }

    private void SetCurTicket()
    {
        throw new NotImplementedException();
    }

    private void InitChars()
    {
        throw new NotImplementedException();
    }

    private void InitInfos()
    {
        throw new NotImplementedException();
    }

    private void InitButtons()
    {
        throw new NotImplementedException();
    }

    private void SetHotTime()
    {
        throw new NotImplementedException();
    }

    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UIManager pUVar2;
        IEnumerator routine;
        List<EventDelegate> GKMEFHBPPKM;

        this.JOEPFJACBNN = ABGAJNCDLLL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pUVar2 = UIManager.Instance;
        bVar1 = pUVar2.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        this.SetButtons(ABGAJNCDLLL);
        this.SetInfos(ABGAJNCDLLL, GDCDAPAAKAG);
        this.SetChars(GDCDAPAAKAG);
        this.KHPHNMJNDJK.SetRewards(GDCDAPAAKAG, ABGAJNCDLLL);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        GKMEFHBPPKM = this.GAGDKEJODJE.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UI_Result_Sub_UserLv this_00;
            this_00 = this.CIOJFJICHHL;
            this_00.DoUserExpEffect(GDCDAPAAKAG);
            return;
        });
        this.SetBackImageAndSoundByResult(ABGAJNCDLLL);
        this.HBIILPJGMLF.SetResult(ABGAJNCDLLL);
        this.SetCurTicket();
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

    private void SetChars(Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetInfos(EBATTLE_RESULT_TYPE aBGAJNCDLLL, Dictionary<string, object> gDCDAPAAKAG)
    {
        throw new NotImplementedException();
    }

    private void SetButtons(EBATTLE_RESULT_TYPE aBGAJNCDLLL)
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        bVar1 = this.CanUseBackFunction;
        if (bVar1)
        {
            base.ClickDungeon();
            return;
        }
        return;
    }


    public override void OnRefreshMidNight()
    {
        base.OnRefreshMidNight();
        return;
    }


    public UI_Result_Challenge() : base()
    {
        UI_Result_Char[] pUVar1;
        WaitForSeconds this_00;
        List<CharacterObj> this_01;

        pUVar1 = new UI_Result_Char[5];
        this.OAKJLFHJBNI = pUVar1;
        this_00 = new(2.0f);
        this.PGDPAMPGOIJ = this_00;
        this_01 = new();
        this.JEDGFIKJKGH = this_01;
        return;
    }
}