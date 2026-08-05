using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack] // 0x00DFFF20-0x00DFFF34
public class UI_Result_Story : Base_UI_Result // TypeDefIndex: 7917
{
    // Fields
    private UI_Result_Char[] OAKJLFHJBNI; // 0x88
    private UIPlayTween KBAIKKALGIM; // 0x90
    private ParticleSystem[] GLODAFGNEEK; // 0x98
    private UIButton FHOHJFMKHBD; // 0xA0
    private UIButton OFEPBEENNJC; // 0xA8
    private UIButton FLLPCPGCEPF; // 0xB0
    private UIButton PGDINMDGFLL; // 0xB8
    private GameObject CLKPONIAOBK; // 0xC0
    private GameObject CGHFMICOPLB; // 0xC8
    private GameObject PLAGCHJBKGA; // 0xD0
    private GameObject BBICGFGLOJJ; // 0xD8
    private GameObject CHICHHFKPFJ; // 0xE0
    private GameObject NEDCEILMJHE; // 0xE8
    private GameObject MFNECIFOBBL; // 0xF0
    private GameObject KAMCFAGNEEC; // 0xF8
    private GameObject JHGMIDHAKFC; // 0x100
    private UILabel HGLIJDHDAIO; // 0x108
    private UILabel BMNJKHEBMEG; // 0x110
    private UILabel LLMFGAHFFNM; // 0x118
    private UILabel CGPMJJGOEPD; // 0x120
    private UIGrid GKDCBDDHFBO; // 0x128
    private TweenPosition GAGDKEJODJE; // 0x130
    private GameDefine.EBATTLE_RESULT_TYPE JOEPFJACBNN; // 0x138
    private UI_Result_Sub_Reward KHPHNMJNDJK; // 0x140
    private UI_Result_Sub_UserLv CIOJFJICHHL; // 0x148
    private bool BECLONGMKLB; // 0x150
    private bool MFHAKFHFIPE; // 0x151
    private List<GameDefine.CharacterObj> JEDGFIKJKGH; // 0x158
    private WaitForSeconds LHEIJMEHAKN; // 0x160
    private WaitForSeconds PGDPAMPGOIJ; // 0x168

    public void Init()
    {
        Transform pTVar1;
        ParticleSystem[] pSVar2;
        GameObject pGVar4;
        UI_Result_Sub_Reward this_00;
        UIPlayTween pUVar5;
        TweenPosition pTVar6;
        UI_Result_Sub_UserLv this_01;
        UILabel pUVar7;
        UISprite pUVar8;
        UI_Result_Sub_RepeatBattle pUVar9;
        ParticleSystem[] pPVar11;
        int uVar12;

        SoundHelper.StopAll();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Defeat/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Rank A/Icon A");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Rank B/Icon B");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Rank S/Icon S");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Victory/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pSVar2 = this.GetComponentsInChildren<ParticleSystem>(true);
        uVar12 = 0;
        this.GLODAFGNEEK = pSVar2;
        while (true)
        {
            if ((pSVar2.Length) <= (uVar12))
            {
                break;
            }
            pPVar11 = this.GLODAFGNEEK;
            pPVar11[uVar12].playOnAwake = false;
            pSVar2 = this.GLODAFGNEEK;
            uVar12 = (uVar12) + (1);
        }
        this.InitButtons();
        this.InitInfos();
        this.InitChars();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Reward");
        pGVar4 = pTVar1.gameObject;
        this_00 = pGVar4.AddComponent<UI_Result_Sub_Reward>();
        this.KHPHNMJNDJK = this_00;
        this_00.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root");
        pUVar5 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base");
        pTVar6 = pTVar1.GetComponent<TweenPosition>();
        this.GAGDKEJODJE = pTVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base/Group_Player");
        pGVar4 = pTVar1.gameObject;
        this_01 = pGVar4.AddComponent<UI_Result_Sub_UserLv>();
        this.CIOJFJICHHL = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Goods_Info/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        this.KCEEOHCFJBA = pUVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Goods_Info/Icon");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        this.GEEGEJJPFEB = pUVar8;
        this.SetCurTicket();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar8;
        this.SetHotTime();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Battle_Repeat");
        pGVar4 = pTVar1.gameObject;
        pUVar9 = pGVar4.AddComponent<UI_Result_Sub_RepeatBattle>();
        this.HBIILPJGMLF = pUVar9;
        return;
    }


    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG, bool AIACMIKIDIC, bool FHAPGMJDPJK)
    {
        bool bVar1;
        UIManager pUVar2;
        GameObject BGPFPBHEKJL;
        IEnumerator routine;
        List<EventDelegate> GKMEFHBPPKM;

        this.JOEPFJACBNN = ABGAJNCDLLL;
        this.BECLONGMKLB = AIACMIKIDIC;
        this.MFHAKFHFIPE = FHAPGMJDPJK;
        pUVar2 = UIManager.Instance;
        bVar1 = pUVar2.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.SetButtons(this.JOEPFJACBNN);
        this.SetInfos(this.JOEPFJACBNN, GDCDAPAAKAG);
        this.SetChars(GDCDAPAAKAG);
        this.KHPHNMJNDJK.SetRewards(GDCDAPAAKAG, this.JOEPFJACBNN);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        GKMEFHBPPKM = this.GAGDKEJODJE.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, UI_Result_Story_c_DisplayClass31_0__Show_b__0);
        this.SetBackImageAndSoundByResult(this.JOEPFJACBNN);
        this.HBIILPJGMLF.SetResult(this.JOEPFJACBNN);
        this.SetCurTicket();
        return;
    }


    public override void OnRefreshMidNight()
    {
        base.OnRefreshMidNight();
        return;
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


    public UI_Result_Story() : base()
    {
        List<CharacterObj> this_00;
        WaitForSeconds pWVar1;

        this_00 = new();
        this.JEDGFIKJKGH = this_00;
        pWVar1 = new(2.0f);
        this.LHEIJMEHAKN = pWVar1;
        pWVar1 = new(2.0f);
        this.PGDPAMPGOIJ = pWVar1;
        return;
    }

}