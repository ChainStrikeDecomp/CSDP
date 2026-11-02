using System;
using System.Collections;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPResourceManager;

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
        base.SetCurTicket();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar7;
        base.SetHotTime();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Battle_Repeat");
        pGVar5 = pTVar1.gameObject;
        pUVar8 = pGVar5.AddComponent<UI_Result_Sub_RepeatBattle>();
        this.HBIILPJGMLF = pUVar8;
        return;
    }

    public void InitChars()
    {
        string pSVar1;
        GameObject pGVar2;
        UI_Result_Char pUVar3;
        UILabel pUVar6;
        TableManager pTVar7;
        Transform pTVar8;
        UIGrid pUVar9;
        int uVar10;
        UI_Result_Char[] pUVar11;
        int uStack_64;

        uVar10 = 0;
        while (true)
        {
            if ((this.OAKJLFHJBNI.Length) <= (uVar10))
            {
                pTVar8 = this.transform;
                pTVar8 = pTVar8.Find("Root/Group_Exp/Base/Group_Chracter");
                if ((pTVar8) != (null))
                {
                    pUVar9 = pTVar8.GetComponent<UIGrid>();
                    this.GKDCBDDHFBO = pUVar9;
                    return;
                }
            }
            pUVar11 = this.OAKJLFHJBNI;
            pTVar8 = this.transform;
            uStack_64 = uVar10;
            pSVar1 = UtilityClass.StrFormat("Root/Group_Exp/Base/Group_Chracter/Portrait{0}", uStack_64);
            pTVar8 = pTVar8.Find(pSVar1);
            pGVar2 = pTVar8.gameObject;
            pUVar3 = pGVar2.AddComponent<UI_Result_Char>();
            pUVar11[uVar10] = pUVar3;
            pUVar11 = this.OAKJLFHJBNI;
            pGVar2 = pUVar11[uVar10].gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pUVar11 = this.OAKJLFHJBNI;
            pTVar8 = pUVar11[uVar10].transform;
            pTVar8 = pTVar8.Find("Group_Portrait Fx/Result/Label_Level Up");
            pUVar6 = pTVar8.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            if ((pTVar7) == (null))
            {
                break;
            }
            pSVar1 = pTVar7.GetDescription("battleresult_0037");
            pUVar6.text = pSVar1;
            pUVar11 = this.OAKJLFHJBNI;
            pTVar8 = pUVar11[uVar10].transform;
            pTVar8 = pTVar8.Find("Group_Portrait Fx/Result/Label_Max Level");
            pUVar6 = pTVar8.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar1 = pTVar7.GetDescription("battleresult_0044");
            pUVar6.text = pSVar1;
            uVar10 = (uVar10) + (1);
        }
    }

    public void InitInfos()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameObject pGVar3;
        UserInfo this_00;
        string pSVar4;
        TableManager pTVar5;
        TweenPosition pTVar6;
        UIButton pUVar7;
        List<EventDelegate> GKMEFHBPPKM;
        UserInfoObj GStack_128;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Label_Stage");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.FCGLNGJLHPN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Victory");
        pGVar3 = pTVar1.gameObject;
        this.CLKPONIAOBK = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Defeat");
        pGVar3 = pTVar1.gameObject;
        this.CGHFMICOPLB = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Flag/Add_Back Sunburst (Victory)");
        pGVar3 = pTVar1.gameObject;
        this.FJNGIJDMPJB = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base/Group_Player/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = UserInfo.Instance;
        GStack_128 = this_00.UserInfoObj;
        pSVar4 = GStack_128.mGameNickName.ToString();
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result");
        pGVar3 = pTVar1.gameObject;
        this.KAMCFAGNEEC = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat");
        pGVar3 = pTVar1.gameObject;
        this.JHGMIDHAKFC = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Turn/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HGLIJDHDAIO = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.parent;
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battleresult_0029");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Best");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battleresult_0003");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Best/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MJBJPHIKBID = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Time/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LLMFGAHFFNM = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.parent;
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battleresult_0002");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Label_Best");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battleresult_0003");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Label_Best/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.CGPMJJGOEPD = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base");
        pTVar6 = pTVar1.GetComponent<TweenPosition>();
        this.GAGDKEJODJE = pTVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Button_Stats");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar7.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;
            UI_Result_Stats this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Stats) as UI_Result_Stats;
            this_01.Init(UI_Result_Stats.eTYPE.NORMAL);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Button_Stats/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battle_stat_12");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Result");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battleresult_0038");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Label_Result");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battleresult_0038");
        pUVar2.text = pSVar4;
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameInfo pGVar7;
        UISprite this_00;
        UIAtlas LNENGBAHBKI;
        UIButton pUVar8;
        List<EventDelegate> pLVar9;
        CommonRscStr GStack_1c0;
        GoodsStr GStack_1a0;
        StageStr GStack_158;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Next");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.FHOHJFMKHBD = pUVar2;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, base.ClickNext);
        this.FHOHJFMKHBD.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Next/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("selectstage_0006");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_previous");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.OFEPBEENNJC = pUVar2;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, base.ClickPrev);
        this.OFEPBEENNJC.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_previous/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("selectstage_0005");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Regame");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.FLLPCPGCEPF = pUVar2;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, base.ClickReGame);
        this.FLLPCPGCEPF.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Regame/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0007");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Regame/Background/Icon/Label_Info");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UtilityClass.StrFormat("-{0}", UIUtilityClass.GetNeedTicket());
        pUVar4.text = pSVar6;
        pGVar7 = GameInfo.Instance;
        GStack_158 = pGVar7.CurrentStage;
        if ((GStack_158.mTicket_type) == EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
        {
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Regame/Background/Icon/Icon");
            this_00 = pTVar1.GetComponent<UISprite>();
            pTVar5 = TableManager.Instance;
            pGVar7 = GameInfo.Instance;
            GStack_158 = pGVar7.CurrentStage;
            GStack_1a0 = pTVar5.GetGoodsTable(GStack_158.mTicket_type);
            pTVar5 = TableManager.Instance;
            GStack_1c0 = pTVar5.GetCommonRscInfo(GStack_1a0.mResourceID);
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_1c0.mRsc1);
            this_00.atlas = LNENGBAHBKI;
            this_00.spriteName = GStack_1c0.mRsc1_Sprite;
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Retry");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.PGDINMDGFLL = pUVar2;
        pLVar9 = pUVar2.onClick;
        EventDelegate.Set(pLVar9, base.ClickRetry);
        this.PGDINMDGFLL.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Retry/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0108");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Lobby");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar8.onClick;
        EventDelegate.Set(pLVar9, base.ClickLobby);
        pUVar8.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Map");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar8.onClick;
        EventDelegate.Set(pLVar9, base.ClickDungeon);
        pUVar8.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Character");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        if ((pUVar8) != (null))
        {
            pLVar9 = pUVar8.onClick;
            EventDelegate.Set(pLVar9, base.ClickCharacter);
            pUVar8.CacheDefaultColor();
            return;
        }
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
        base.SetBackImageAndSoundByResult(ABGAJNCDLLL);
        this.HBIILPJGMLF.SetResult(ABGAJNCDLLL);
        base.SetCurTicket();
        return;
    }

    public void SetChars(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> this_01;
        UserInfo pUVar4;
        object value;
        GameObject BGPFPBHEKJL;
        UIGrid pUVar6;
        int index;
        UI_Result_Char[] pUVar7;
        UI_Result_Char this_02;
        List<CharacterObj> this_03;

        bVar2 = GDCDAPAAKAG.ContainsKey("stage_char_list");
        if (!(bVar2))
        {
            return;
        }
        this_00 = GDCDAPAAKAG["stage_char_list"] as List<object>;
        index = 0;
        do
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                pUVar6 = this.GKDCBDDHFBO;
                if ((pUVar6) != (null))
                {
                    pUVar6.Reposition();
                    return;
                }
            }
            this_01 = this_00[index] as Dictionary<string, object>;
            pUVar4 = UserInfo.Instance;
            value = this_01["uid"];
            iVar3 = Convert.ToInt32(value);
            var GStack_360 = pUVar4.GetCharObj(iVar3);
            var auStack_1e0 = GStack_360;
            pUVar4 = UserInfo.Instance;
            var GStack_420 = pUVar4.UpdateCharacter(this_01);
            var auStack_2a0 = GStack_420;
            pUVar7 = this.OAKJLFHJBNI;
            this_02 = pUVar7[index];
            var auStack_4e0 = auStack_1e0;
            var auStack_5a0 = auStack_2a0;
            var GStack_660 = auStack_4e0;
            var GStack_720 = auStack_5a0;
            this_02.SetData(GStack_660, GStack_720, false, false);
            pUVar7 = this.OAKJLFHJBNI;
            BGPFPBHEKJL = pUVar7[index].gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this_03 = this.JEDGFIKJKGH;
            var auStack_7e0 = auStack_1e0;
            var GStack_120 = auStack_7e0;
            this_03.Add(GStack_120);
            index = (index) + (1);
        } while (true);
    }

    public void SetInfos(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar3;
        GameInfo pGVar4;
        object pUVar5;
        Dictionary<string, object> GDCDAPAAKAG_00;
        TableManager this_00;
        BattleRule this_01;
        string pSVar6;
        string ppSVar7;
        UILabel pUVar8;
        GameObject pGVar9;

        pGVar4 = GameInfo.Instance;
        var auStack_150 = pGVar4.CurrentChapter;
        var text = string.Empty;
        if ((auStack_150.mType) == ChapterType.Equipment)
        {
            pGVar4 = GameInfo.Instance;
            var auStack_150_00 = pGVar4.CurrentStage;
            if ((auStack_150_00.mTicket_type) == EGAME_GOODS_TYPE.PVE_TICKET)
            {
                pUVar8 = this.FCGLNGJLHPN;
                pGVar4 = GameInfo.Instance;
                auStack_150_00 = pGVar4.CurrentStage;
                text = auStack_150_00.mStage_NameStr;
            }
            else
            {
                pGVar4 = GameInfo.Instance;
                auStack_150_00 = pGVar4.CurrentStage;
                if ((auStack_150_00.mID) == (0x14be))
                {
                    pUVar8 = this.FCGLNGJLHPN;
                    this_00 = TableManager.Instance;
                    ppSVar7 = "selectstage_0989";
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    auStack_150_00 = pGVar4.CurrentStage;
                    pUVar8 = this.FCGLNGJLHPN;
                    if ((auStack_150_00.mID) == (0x14c8))
                    {
                        this_00 = TableManager.Instance;
                        ppSVar7 = "selectstage_0990";
                    }
                    else
                    {
                        this_00 = TableManager.Instance;
                        ppSVar7 = "selectstage_0991";
                    }
                }
                text = this_00.GetDescription(ppSVar7);
            }
        }
        else
        {
            pUVar8 = this.FCGLNGJLHPN;
            pGVar4 = GameInfo.Instance;
            var auStack_150_00 = pGVar4.CurrentStage;
            text = auStack_150_00.mStage_NameStr;
        }
        pUVar8.text = text;
        pGVar9 = this.CLKPONIAOBK;
        UtilityClass.SetActiveSafe(pGVar9, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS));
        UtilityClass.SetActiveSafe(this.CGHFMICOPLB, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL));
        UtilityClass.SetActiveSafe(this.FJNGIJDMPJB, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS));
        bVar3 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (!(bVar3))
        {
            return;
        }
        pUVar5 = GDCDAPAAKAG["dungeon_stage_info"];
        if ((pUVar5) == (null))
        {
            return;
        }
        GDCDAPAAKAG_00 = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
        var auStack_150_01 = ServerObjectParser.ParseDungeonStageObj(GDCDAPAAKAG_00);
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar9 = this.KAMCFAGNEEC;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar8 = this.HGLIJDHDAIO;
            this_01 = BattleRule.Instance;
            var iStack_44 = this_01.GetUserCurrentSpendTurnCount();
            pSVar6 = Inlined.FUN_024e61d4(iStack_44);
            pUVar8.text = pSVar6;
            pUVar8 = this.MJBJPHIKBID;
            var uStack_58 = Inlined.FUN_013a4dac(auStack_150_01.mBestTime);
            pSVar6 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
            pUVar8.text = pSVar6;
            pUVar8 = this.LLMFGAHFFNM;
            if ((auStack_150_01.mEndTime) != 0)
            {
                uStack_58 = Inlined.FUN_013a4dac((auStack_150_01.mEndTime) - (auStack_150_01.mBeginTime));
                pSVar6 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
                pUVar8.text = pSVar6;
                return;
            }
        }
        else
        {
            pGVar9 = this.JHGMIDHAKFC;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar8 = this.CGPMJJGOEPD;
            if ((auStack_150_01.mBestTime) != (0))
            {
                var uStack_58 = Inlined.FUN_013a4dac(auStack_150_01.mBestTime);
                pSVar6 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
                pUVar8.text = pSVar6;
                return;
            }
        }
        pSVar6 = "--:--";
        pUVar8.text = pSVar6;
        return;
    }

    public void SetButtons(EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        bool bVar2;
        GameObject pGVar3;
        GameInfo pGVar4;
        UserInfo this_00;
        UIWidget pUVar5;
        UIRect this_01;
        StageStr GStack_138;

        pGVar3 = this.FHOHJFMKHBD.gameObject;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar4 = GameInfo.Instance;
            GStack_138 = pGVar4.CurrentStage;
            UtilityClass.SetActiveSafe(pGVar3, (0) < (GStack_138.mNext_stage));
            pGVar3 = this.OFEPBEENNJC.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            this_00 = UserInfo.Instance;
            bVar2 = this_00.IsInFriendAtSaveSlot();
            pGVar3 = this.FLLPCPGCEPF.gameObject;
            if (bVar2)
            {
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this.PGDINMDGFLL.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pUVar5 = this.FLLPCPGCEPF.GetComponent<UIWidget>();
                if ((this.PGDINMDGFLL) != (null))
                {
                    this_01 = this.PGDINMDGFLL.GetComponent<UIWidget>();
                    if ((this_01) != (null))
                    {
                        this_01.bottomAnchor = pUVar5.bottomAnchor;
                        this_01.topAnchor = pUVar5.topAnchor;
                        this_01.leftAnchor = pUVar5.leftAnchor;
                        this_01.rightAnchor = pUVar5.rightAnchor;
                        this_01.ResetAndUpdateAnchors();
                        return;
                    }
                }
            }
            UtilityClass.SetActiveSafe(pGVar3, true);
            pGVar3 = this.PGDINMDGFLL.gameObject;
            bVar2 = false;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.OFEPBEENNJC.gameObject;
            pGVar4 = GameInfo.Instance;
            GStack_138 = pGVar4.CurrentStage;
            UtilityClass.SetActiveSafe(pGVar3, (0) < (GStack_138.mPrev_stage));
            pGVar3 = this.FLLPCPGCEPF.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.PGDINMDGFLL.gameObject;
            bVar2 = true;
        }
        UtilityClass.SetActiveSafe(pGVar3, bVar2);
        return;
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

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        UITweener[] pSVar1;
        UI_Result_Challenge this_02;
        List<EventDelegate> GKMEFHBPPKM;
        ParticleSystem[] pPVar3;
        int uVar4;
        UITweener ppSVar5;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_02 = this;
                DKPPOLODFOJ = -(1);
                pSVar1 = this_02.GetComponentsInChildren<UITweener>(true);
                uVar4 = 0;
                while (true)
                {
                    if ((pSVar1.Length) <= (uVar4))
                    {
                        break;
                    }
                    ppSVar5 = pSVar1[uVar4];
                    if (ppSVar5.style != (0))
                    {
                        ppSVar5.tweenGroup = 9999;
                    }
                    if (ppSVar5.duration == (0.0f))
                    {
                        ppSVar5.PlayForward();
                        ppSVar5.tweenGroup = 9999;
                    }
                    uVar4 = (uVar4) + (1);
                }
                GKMEFHBPPKM = this_02.KBAIKKALGIM.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;
                    EBATTLE_RESULT_TYPE GVar2;
                    BattleRule this_00;
                    UIManager this_01;
                    GameInfo pGVar3;
                    UI_Battle pUVar5;
                    IEnumerator routine;
                    UI_Result_Sub_UserLv this_02;
                    List<CharacterObj> IBJCCAGHOBK;
                    UI_Result_Sub_Reward object_00;
                    StageStr GStack_138;

                    this_00 = BattleRule.Instance;
                    GVar2 = this_00.GetBattleResultTypeEnum();
                    Flag.EnumBattleResult = GVar2;
                    this_01 = UIManager.Instance;
                    this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    this.CanUseBackFunction = true;
                    GVar2 = this.JOEPFJACBNN;
                    IBJCCAGHOBK = this.JEDGFIKJKGH;
                    bVar1 = UIUtilityClass.IsValidRepeatBattle(GVar2, IBJCCAGHOBK);
                    if ((bVar1) && this.IsEnoughLimit())
                    {
                        bVar1 = UIUtilityClass.IsEnoughTicket();
                        if (bVar1)
                        {
                            bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, 1);
                            if (bVar1)
                            {
                                bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, 1);
                                if (bVar1)
                                {
                                    bVar1 = UIUtilityClass.IsEnoughSlot(1);
                                    if (bVar1)
                                    {
                                        pGVar3 = GameInfo.Instance;
                                        GStack_138 = pGVar3.CurrentStage;
                                        if ((GStack_138.mTicket_type) != EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
                                        {
                                            bVar1 = this.CIOJFJICHHL.mLevelUp;
                                            if (bVar1)
                                            {
                                                this.CIOJFJICHHL.ShowLevelUpEffect(null, null);
                                            }
                                            routine = this.StartDelayedRepeat();
                                            this.StartCoroutine(routine);
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    bVar1 = this.CIOJFJICHHL.mLevelUp;
                    if (bVar1)
                    {
                        object_00 = this.KHPHNMJNDJK;
                        this_02 = this.CIOJFJICHHL;
                        this_02.ShowLevelUpEffect(object_00.ShowFirstReward, null);
                    }
                    else
                    {
                        this.KHPHNMJNDJK.ShowFirstReward();
                    }
                    pUVar5 = UI_Battle.Instance;
                    bVar1 = pUVar5.GetActive_RepeatBattle();
                    if (bVar1)
                    {
                        pGVar3 = GameInfo.Instance;
                        GStack_138 = pGVar3.CurrentStage;
                        if ((GStack_138.mTicket_type) != EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
                        {
                            this.SendEquipDismantle(() =>
                            {
                                this.SendEquipSell(() =>
                                {
                                    GameInfo pGVar1;

                                    pGVar1 = GameInfo.Instance;
                                    pGVar1.ShowRepeatBattleReward();
                                    pGVar1 = GameInfo.Instance;
                                    pGVar1.InitRepeatBattle();
                                    return;
                                });
                                return;
                            });
                            pUVar5 = UI_Battle.Instance;
                            pUVar5.SetActive_RepeatBattle(false);
                            return;
                        }
                    }
                    pGVar3 = GameInfo.Instance;
                    pGVar3.ShowRepeatBattleReward();
                    pGVar3 = GameInfo.Instance;
                    pGVar3.InitRepeatBattle();
                    pUVar5 = UI_Battle.Instance;
                    pUVar5.SetActive_RepeatBattle(false);
                    return;
                });
                this_02.KBAIKKALGIM.Play(true);
                uVar4 = 0;
                while (true)
                {
                    if ((this_02.GLODAFGNEEK.Length) <= (uVar4))
                    {
                        break;
                    }
                    pPVar3 = this_02.GLODAFGNEEK;
                    pPVar3[uVar4].Play();
                    uVar4 = (uVar4) + (1);
                }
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

    public IEnumerator StartDelayedRepeat()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        UIManager pUVar3;
        GameInfo pGVar4;
        UI_Battle this_00;
        WaitForSeconds pWVar5;
        UI_Result_Challenge this_01;
        StageStr GStack_148;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.CanUseBackFunction = true;
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                pGVar4 = GameInfo.Instance;
                bVar1 = pGVar4.IsPlayingRepeatBattle();
                if (bVar1)
                {
                    pGVar4 = GameInfo.Instance;
                    iVar2 = pGVar4.GetCount_CurRepeatBattle();
                    if ((0) < (iVar2))
                    {
                        pGVar4 = GameInfo.Instance;
                        GStack_148 = pGVar4.CurrentStage;
                        if ((GStack_148.mTicket_type) != EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
                        {
                            this_01.ClickReGame();
                            this_00 = UI_Battle.Instance;
                            if ((this_00) != (null))
                            {
                                this_00.SetActive_RepeatBattle(false);
                                pGVar4 = GameInfo.Instance;
                                if ((pGVar4) != (null))
                                {
                                    pGVar4.DiscountRepeatBattle();
                                    pUVar3 = UIManager.Instance;
                                    if ((pUVar3) != (null))
                                    {
                                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_User_Levelup);
                                        yield break;
                                    }
                                }
                            }
                        }
                    }
                }
                pGVar4 = GameInfo.Instance;
                pGVar4.ShowRepeatBattleReward();
                pGVar4 = GameInfo.Instance;
                pGVar4.InitRepeatBattle();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_01.CanUseBackFunction = false;
                pUVar3 = UIManager.Instance;
                pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                pWVar5 = this_01.PGDPAMPGOIJ;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar5;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}