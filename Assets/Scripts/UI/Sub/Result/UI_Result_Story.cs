using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_Battle_Timebar;
using static UPResourceManager;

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
        base.SetCurTicket();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Background");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar8;
        base.SetHotTime();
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
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            IEnumerator routine;
            UI_Result_Sub_UserLv this_00;

            this_00 = this.CIOJFJICHHL;
            routine = this_00.StartUserExp(GDCDAPAAKAG);
            this_00.StartCoroutine(routine);
            return;
        });
        base.SetBackImageAndSoundByResult(this.JOEPFJACBNN);
        this.HBIILPJGMLF.SetResult(this.JOEPFJACBNN);
        base.SetCurTicket();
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

    public void InitChars()
    {
        UI_Result_Char[] pUVar1;
        string pSVar2;
        GameObject pGVar3;
        UI_Result_Char pUVar4;
        UILabel pUVar7;
        TableManager pTVar8;
        Transform pTVar9;
        UIGrid pUVar10;
        uint uVar11;
        uint local_64;

        pUVar1 = new UI_Result_Char[5];
        this.OAKJLFHJBNI = pUVar1;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar11))
            {
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Root/Group_Exp/Base/Group_Chracter");
                if ((pTVar9) != (null))
                {
                    pUVar10 = pTVar9.GetComponent<UIGrid>();
                    this.GKDCBDDHFBO = pUVar10;
                    return;
                }
            }
            pUVar1 = this.OAKJLFHJBNI;
            pTVar9 = this.transform;
            local_64 = uVar11;
            pSVar2 = UtilityClass.StrFormat("Root/Group_Exp/Base/Group_Chracter/Portrait{0}", local_64);
            pTVar9 = pTVar9.Find(pSVar2);
            pGVar3 = pTVar9.gameObject;
            pUVar4 = pGVar3.AddComponent<UI_Result_Char>();
            pUVar1[uVar11] = pUVar4;
            pUVar1 = this.OAKJLFHJBNI;
            pGVar3 = pUVar1[uVar11].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar1 = this.OAKJLFHJBNI;
            pTVar9 = pUVar1[uVar11].transform;
            pTVar9 = pTVar9.Find("Group_Portrait Fx/Result/Label_Level Up");
            pUVar7 = pTVar9.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            if ((pTVar8) == (null))
            {
                break;
            }
            pSVar2 = pTVar8.GetDescription("battleresult_0037");
            pUVar7.text = pSVar2;
            pUVar1 = this.OAKJLFHJBNI;
            pTVar9 = pUVar1[uVar11].transform;
            pTVar9 = pTVar9.Find("Group_Portrait Fx/Result/Label_Max Level");
            pUVar7 = pTVar9.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar2 = pTVar8.GetDescription("battleresult_0044");
            pUVar7.text = pSVar2;
            pUVar1 = this.OAKJLFHJBNI;
            uVar11 = (uVar11) + (1);
        }
    }

    public void SetButtons(EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        bool bVar2;
        int DACPJPKFMAG;
        GameObject pGVar3;
        GameInfo pGVar4;
        UserInfo pUVar5;
        UIWidget pUVar6;
        UIRect this_00;
        TableManager pTVar7;
        Transform pTVar8;
        GameDefine.DungeonLimitTalbeStr GVar9;

        pGVar3 = this.FHOHJFMKHBD.gameObject;
        if ((ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar4 = GameInfo.Instance;
            var auStack_1b8 = pGVar4.CurrentStage;
            UtilityClass.SetActiveSafe(pGVar3, (0) < (auStack_1b8.mNext_stage));
            pGVar3 = this.OFEPBEENNJC.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar5 = UserInfo.Instance;
            bVar2 = pUVar5.IsInFriendAtSaveSlot();
            pGVar3 = this.FLLPCPGCEPF.gameObject;
            if (bVar2)
            {
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this.PGDINMDGFLL.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pUVar6 = this.FLLPCPGCEPF.GetComponent<UIWidget>();
                this_00 = this.PGDINMDGFLL.GetComponent<UIWidget>();
                this_00.bottomAnchor = pUVar6.bottomAnchor;
                this_00.topAnchor = pUVar6.topAnchor;
                this_00.leftAnchor = pUVar6.leftAnchor;
                this_00.rightAnchor = pUVar6.rightAnchor;
                this_00.ResetAndUpdateAnchors();
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this.PGDINMDGFLL.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
            }
            pGVar4 = GameInfo.Instance;
            var auStack_1b8_1 = pGVar4.CurrentChapter;
            if ((auStack_1b8_1.mType) != ChapterType.Week)
            {
                return;
            }
            pGVar3 = this.OFEPBEENNJC.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.FHOHJFMKHBD.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.FLLPCPGCEPF.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.PGDINMDGFLL.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pTVar7 = TableManager.Instance;
            pGVar4 = GameInfo.Instance;
            auStack_1b8_1 = pGVar4.CurrentChapter;
            var local_2a8 = pTVar7.GetSeasonalSchedule(4, (auStack_1b8_1.mChapter_button) + (1));
            var local_90 = local_2a8;
            pTVar7 = TableManager.Instance;
            var local_220 = local_90;
            bVar2 = pTVar7.IsSeasonOpened_LocalTime(local_220);
            if (!(bVar2))
            {
                pTVar8 = this.transform;
                pTVar8 = pTVar8.Find("Root/Group_Btn/Button_Retry_Week");
                if ((pTVar8) != (null))
                {
                    pGVar3 = pTVar8.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    return;
                }
                return;
            }
            pTVar7 = TableManager.Instance;
            pGVar4 = GameInfo.Instance;
            auStack_1b8_1 = pGVar4.CurrentChapter;
            GVar9 = pTVar7.GetDungeonLimitTable(auStack_1b8_1.mDungeonLimitId);
            DACPJPKFMAG = GVar9.id;
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.OFEPBEENNJC.gameObject;
            pGVar4 = GameInfo.Instance;
            var auStack_1b8 = pGVar4.CurrentStage;
            UtilityClass.SetActiveSafe(pGVar3, (auStack_1b8.mPrev_stage) != (0));
            pGVar3 = this.FLLPCPGCEPF.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.PGDINMDGFLL.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            pGVar4 = GameInfo.Instance;
            var local_2a8 = pGVar4.CurrentChapter;
            if ((local_2a8.mType) != ChapterType.Week)
            {
                return;
            }
            pGVar3 = this.OFEPBEENNJC.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.FHOHJFMKHBD.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.FLLPCPGCEPF.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pGVar3 = this.PGDINMDGFLL.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pTVar7 = TableManager.Instance;
            pGVar4 = GameInfo.Instance;
            var auStack_1b8_1 = pGVar4.CurrentChapter;
            local_2a8 = pTVar7.GetSeasonalSchedule(4, (auStack_1b8_1.mChapter_button) + (1));
            var local_c0 = local_2a8;
            pTVar7 = TableManager.Instance;
            var local_2e0 = local_c0;
            bVar2 = pTVar7.IsSeasonOpened_LocalTime(local_2e0);
            if (!(bVar2))
            {
                pTVar8 = this.transform;
                pTVar8 = pTVar8.Find("Root/Group_Btn/Button_Retry_Week");
                if ((pTVar8) != (null))
                {
                    pGVar3 = pTVar8.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    return;
                }
                return;
            }
            pTVar7 = TableManager.Instance;
            pGVar4 = GameInfo.Instance;
            auStack_1b8_1 = pGVar4.CurrentChapter;
            GVar9 = pTVar7.GetDungeonLimitTable(auStack_1b8_1.mDungeonLimitId);
            DACPJPKFMAG = GVar9.id;
        }
        pUVar5 = UserInfo.Instance;
        var local_2a8_2 = pUVar5.GetDungeonEnterLimitObj(DACPJPKFMAG);
        if ((0) < (local_2a8_2.mLimitCount))
        {
            return;
        }
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("Root/Group_Btn/Button_Retry_Week");
        if ((pTVar8) != (null))
        {
            pGVar3 = pTVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            return;
        }
        return;
    }

    public void InitButtons()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIButton pUVar7;
        UIButton pUVar8;
        UIEventTrigger pUVar9;
        GameInfo this_01;
        GameObject pGVar11;
        List<EventDelegate> pLVar13;
        ChapterStr local_e8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Next");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.FHOHJFMKHBD = pUVar2;
        pLVar13 = pUVar2.onClick;
        EventDelegate.Set(pLVar13, base.ClickNext);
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
        pLVar13 = pUVar2.onClick;
        EventDelegate.Set(pLVar13, base.ClickPrev);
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
        pLVar13 = pUVar2.onClick;
        EventDelegate.Set(pLVar13, base.ClickReGame);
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
        var local_e8_1 = UIUtilityClass.GetNeedTicket();
        pSVar6 = UtilityClass.StrFormat("-{0}", local_e8_1);
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Retry");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.PGDINMDGFLL = pUVar2;
        pLVar13 = pUVar2.onClick;
        EventDelegate.Set(pLVar13, base.ClickRetry);
        this.PGDINMDGFLL.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Retry/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0108");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Lobby");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7.onClick, base.ClickLobby);
        pUVar7.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Map");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7.onClick, base.ClickDungeon);
        pUVar7.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Character");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar8.onClick, base.ClickCharacter);
        pUVar8.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Button_Goal");
        pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar9.transform;
        pTVar1 = pTVar1.Find("Tooltip_Position");
        pLVar13 = pUVar9.onPress;
        // binds pTVar1
        var goalButton = pTVar1;
        EventDelegate.Set(pLVar13, () =>
        {
            this.CreateGoal(goalButton, (this.MFHAKFHFIPE) != (false));
            return;
        });
        pLVar13 = pUVar9.onRelease;
        EventDelegate.Set(pLVar13, this.DeleteGoal);
        pTVar1 = pUVar9.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0105");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Button_Goal");
        pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar9.transform;
        var pOVar10 = pTVar1.Find("Tooltip_Position");
        pLVar13 = pUVar9.onPress;
        // binds pOVar10
        EventDelegate.Set(pLVar13, () =>
        {
            this.CreateGoal(pOVar10, (this.MFHAKFHFIPE) != (false));
            return;
        });
        pLVar13 = pUVar9.onRelease;
        EventDelegate.Set(pLVar13, this.DeleteGoal);
        pTVar1 = pUVar9.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0105");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Button_Stats");
        var pUVar9_1 = pTVar1.GetComponent<UIButton>();
        pLVar13 = pUVar9_1.onClick;
        EventDelegate.Set(pLVar13, () =>
        {
            UIManager this_00;
            UI_Result_Stats this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Stats) as UI_Result_Stats;
            this_01.Init(UI_Result_Stats.eTYPE.NORMAL);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Button_Stats/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_12");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Button_Stats");
        pUVar9_1 = pTVar1.GetComponent<UIButton>();
        pLVar13 = pUVar9_1.onClick;
        EventDelegate.Set(pLVar13, () =>
        {
            UIManager this_00;
            UI_Result_Stats this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Stats) as UI_Result_Stats;
            this_01.Init(UI_Result_Stats.eTYPE.NORMAL);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Button_Stats/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_12");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Result");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0038");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result - Defeat/Label_Result");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0038");
        pUVar4.text = pSVar6;
        this_01 = GameInfo.Instance;
        local_e8 = this_01.CurrentChapter;
        if ((local_e8.mType) == ChapterType.Week)
        {
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Map_Week");
            pUVar8 = pTVar1.GetComponent<UIButton>();
            pGVar11 = pUVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pLVar13 = pUVar8.onClick;
            EventDelegate.Set(pLVar13, base.ClickDungeon);
            pUVar8.CacheDefaultColor();
            pGVar11 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, false);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Retry_Week");
            pUVar7 = pTVar1.GetComponent<UIButton>();
            pGVar11 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pLVar13 = pUVar7.onClick;
            EventDelegate.Set(pLVar13, base.ClickRetry);
            pUVar7.CacheDefaultColor();
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Retry_Week/Background/Label");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("battleresult_0108");
            pUVar4.text = pSVar6;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Exit_Week");
            pUVar7 = pTVar1.GetComponent<UIButton>();
            pGVar11 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, true);
            pLVar13 = pUVar7.onClick;
            EventDelegate.Set(pLVar13, base.ClickDungeon);
            pUVar7.CacheDefaultColor();
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Root/Group_Btn/Button_Exit_Week/Background/Label");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("battleresult_0033");
            pUVar4.text = pSVar6;
        }
        return;
    }

    public void InitInfos()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameInfo this_00;
        GameObject pGVar3;
        UserInfo this_01;
        string pSVar4;
        TableManager pTVar5;
        UserInfoObj GStack_210;
        StageStr GStack_148;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Label_Stage");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = GameInfo.Instance;
        GStack_148 = this_00.CurrentStage;
        pUVar2.text = GStack_148.mStage_NameStr;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Victory");
        pGVar3 = pTVar1.gameObject;
        this.CLKPONIAOBK = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Defeat");
        pGVar3 = pTVar1.gameObject;
        this.CGHFMICOPLB = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Flag/Add_Back Sunburst");
        pGVar3 = pTVar1.gameObject;
        this.PLAGCHJBKGA = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base/Group_Player/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_01 = UserInfo.Instance;
        GStack_210 = this_01.UserInfoObj;
        pSVar4 = GStack_210.mGameNickName.ToString();
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Rank S");
        pGVar3 = pTVar1.gameObject;
        this.BBICGFGLOJJ = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Rank A");
        pGVar3 = pTVar1.gameObject;
        this.CHICHHFKPFJ = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Rank B");
        pGVar3 = pTVar1.gameObject;
        this.NEDCEILMJHE = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_Rank/Defeat");
        pGVar3 = pTVar1.gameObject;
        this.MFNECIFOBBL = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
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
        this.BMNJKHEBMEG = pUVar2;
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
        bool bVar2;
        int iVar3;
        object value;
        Dictionary<string, object> GDCDAPAAKAG_00;
        BattleRule this_00;
        string pSVar4;
        UILabel pUVar5;
        GameObject pGVar6;
        DungeonStageObj GStack_88;
        int local_44;

        pGVar6 = this.CLKPONIAOBK;
        UtilityClass.SetActiveSafe(pGVar6, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS));
        UtilityClass.SetActiveSafe(this.CGHFMICOPLB, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.FAIL));
        UtilityClass.SetActiveSafe(this.PLAGCHJBKGA, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS));
        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_clear_rank");
        if (bVar2)
        {
            value = GDCDAPAAKAG["dungeon_clear_rank"];
            iVar3 = Convert.ToInt32(value);
            if ((iVar3) == (1))
            {
                pGVar6 = this.NEDCEILMJHE;
            }
            else if (iVar3 == 2)
            {
                pGVar6 = this.CHICHHFKPFJ;
            }
            else if (iVar3 == 3)
            {
                pGVar6 = this.BBICGFGLOJJ;
            }
            else
            {
                pGVar6 = this.MFNECIFOBBL;
            }
            UtilityClass.SetActiveSafe(pGVar6, true);
        }
        if ((ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            SoundHelper.Play("se_battle_result_01", 10.0f);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (!(bVar2))
        {
            return;
        }
        GDCDAPAAKAG_00 = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
        GStack_88 = ServerObjectParser.ParseDungeonStageObj(GDCDAPAAKAG_00);
        if ((ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar6 = this.KAMCFAGNEEC;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar5 = this.HGLIJDHDAIO;
            this_00 = BattleRule.Instance;
            local_44 = this_00.GetUserCurrentSpendTurnCount();
            pSVar4 = Inlined.FUN_024e61d4(local_44);
            pUVar5.text = pSVar4;
            pUVar5 = this.BMNJKHEBMEG;
            var local_50 = Inlined.FUN_013a4dac(GStack_88.mBestTime);
            pSVar4 = local_50.ToString("mm:ss");
            pUVar5.text = pSVar4;
            pUVar5 = this.LLMFGAHFFNM;
            if ((GStack_88.mEndTime) != (0))
            {
                local_50 = Inlined.FUN_013a4dac((GStack_88.mEndTime) - (GStack_88.mBeginTime));
                pSVar4 = local_50.ToString("mm:ss");
                pUVar5.text = pSVar4;
                return;
            }
        }
        else
        {
            pGVar6 = this.JHGMIDHAKFC;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar5 = this.CGPMJJGOEPD;
            if ((GStack_88.mBestTime) != (0))
            {
                var local_50 = Inlined.FUN_013a4dac(GStack_88.mBestTime);
                pSVar4 = local_50.ToString("mm:ss");
                pUVar5.text = pSVar4;
                return;
            }
        }
        pSVar4 = "--:--";
        pUVar5.text = pSVar4;
        return;
    }

    public void DeleteGoal()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story);
        return;
    }

    public void CreateGoal(Transform NOACMEFJMLE, bool MFHAKFHFIPE)
    {
        UIManager this_00;
        UI_Goal_Ready_Story this_01;
        Transform pTVar3;
        Vector3 value;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story) as UI_Goal_Ready_Story;
        this_01.Init();
        this_01.SetData(true, MFHAKFHFIPE);
        pTVar3 = this_01.transform;
        pTVar3.parent = NOACMEFJMLE;
        pTVar3 = this_01.transform;
        value = Vector3.zero;
        if ((pTVar3) != (null))
        {
            pTVar3.localPosition = value;
            return;
        }
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        UITweener[] pSVar1;
        UI_Result_Story this_02;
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
                    ppSVar5 = (pSVar1[uVar4]);
                    if ((ppSVar5.style) != (0))
                    {
                        ppSVar5.tweenGroup = 9999;
                    }
                    if ((ppSVar5.duration) == (0.0f))
                    {
                        ppSVar5.PlayForward();
                        ppSVar5.tweenGroup = 9999;
                    }
                    uVar4 = (uVar4) + (1);
                }
                GKMEFHBPPKM = this_02.KBAIKKALGIM.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    this.FinishSequence();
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

    public void FinishSequence()
    {
        EBATTLE_RESULT_TYPE ABGAJNCDLLL;
        bool bVar1;
        UPTutorialManager pUVar2;
        IEnumerator routine;
        UI_Battle pUVar3;
        Action pAVar4;
        GameInfo pGVar5;
        UI_Result_Sub_Reward object0;
        List<CharacterObj> IBJCCAGHOBK;
        UI_Result_Sub_UserLv pUVar7;
        Flag.EnumBattleResult = this.JOEPFJACBNN;

        pUVar2 = UPTutorialManager.Instance;
        pUVar2.Check();
        if ((this.JOEPFJACBNN) == EBATTLE_RESULT_TYPE.SUCCESS)
        {
            pUVar2 = UPTutorialManager.Instance;
            bVar1 = pUVar2.IsRunning;
            if (!(bVar1))
            {
                this.CheckQuest();
            }
        }
        this.CheckDefeatUI();
        ABGAJNCDLLL = this.JOEPFJACBNN;
        IBJCCAGHOBK = this.JEDGFIKJKGH;
        bVar1 = UIUtilityClass.IsValidRepeatBattle(ABGAJNCDLLL, IBJCCAGHOBK);
        if (bVar1)
        {
            bVar1 = UIUtilityClass.IsEnoughTicket();
            if (bVar1)
            {
                bVar1 = UIUtilityClass.IsEnoughEquipSlot(GameDefine.EQUIPMENT_TYPE.EQUIP, 1);
                if (bVar1)
                {
                    bVar1 = UIUtilityClass.IsEnoughEquipSlot(GameDefine.EQUIPMENT_TYPE.RELIC, 1);
                    if (bVar1)
                    {
                        bVar1 = UIUtilityClass.IsEnoughSlot(1);
                        if (bVar1)
                        {
                            if ((this.CIOJFJICHHL._IKDFODBMCFJ_k__BackingField) != (false))
                            {
                                CIOJFJICHHL.ShowLevelUpEffect(null, null);
                            }
                            routine = this.StartDelayedRepeat();
                            this.StartCoroutine(routine);
                            return;
                        }
                    }
                }
            }
        }
        this.CanUseBackFunction = true;
        pUVar3 = UI_Battle.Instance;
        bVar1 = pUVar3.GetActive_RepeatBattle();
        if (bVar1)
        {
            base.SendEquipDismantle(() =>
            {
                base.SendEquipSell(() =>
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
        }
        else
        {
            pGVar5 = GameInfo.Instance;
            pGVar5.ShowRepeatBattleReward();
            pGVar5 = GameInfo.Instance;
            pGVar5.InitRepeatBattle();
        }
        pUVar3 = UI_Battle.Instance;
        pUVar3.SetActive_RepeatBattle(false);
        if ((this.CIOJFJICHHL._IKDFODBMCFJ_k__BackingField) != (false))
        {
            object0 = this.KHPHNMJNDJK;
            pUVar7 = this.CIOJFJICHHL;
            pUVar7.ShowLevelUpEffect(object0.ShowDailyReward, null);
            return;
        }
        pAVar4 = this.KHPHNMJNDJK.ANKIALENEAE;
        if ((pAVar4) != (null))
        {
            pAVar4.Invoke();
            return;
        }
        return;
    }

    public void CheckDefeatUI()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        UPTutorialManager this_00;
        GameInfo pGVar4;
        UserInfo pUVar5;
        TableManager pTVar6;
        UIManager this_01;
        SaveData_RepeatOption GVar8;
        GameTableDataStr GVar9;
        StageStr GStack_158;
        DateTime DStack_58;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (((!(bVar1)) && ((this.JOEPFJACBNN) == EBATTLE_RESULT_TYPE.FAIL)) && ((this.BECLONGMKLB) == (false)))
        {
            iVar2 = LocalPlayerData.GetInt(LocalPlayerData.Type.HIDE_DEFEAT_GUIDE);
            DStack_58 = DateTime.Now;
            iVar3 = Inlined.FUN_013a57f8(DStack_58);
            if ((iVar2) != (iVar3))
            {
                pGVar4 = GameInfo.Instance;
                GStack_158 = pGVar4.CurrentStage;
                if ((GStack_158.mDifficulty) != (0))
                {
                    pGVar4 = GameInfo.Instance;
                    GStack_158 = pGVar4.CurrentStage;
                    if ((GStack_158.mStage_type) != ESTAGE_TYPE.WEEK)
                    {
                        pUVar5 = UserInfo.Instance;
                        var GStack_158_1 = pUVar5.UserInfoObj;
                        iVar3 = GStack_158_1.mLevel;
                        pTVar6 = TableManager.Instance;
                        GVar9 = pTVar6.GetGameInfo(0x186a7, 0);
                        if ((GVar9.mValue01) <= (iVar3))
                        {
                            pUVar5 = UserInfo.Instance;
                            GStack_158_1 = pUVar5.UserInfoObj;
                            pTVar6 = TableManager.Instance;
                            GVar9 = pTVar6.GetGameInfo(0x186a7, 0);
                            if ((GStack_158_1.mLevel) <= (GVar9.mValue02))
                            {
                                pGVar4 = GameInfo.Instance;
                                GVar8 = pGVar4.LoadRepeatOption();
                                if (!GVar8.mIgnoreDepeat)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateSubUI(UIManager.eSUB_UI.UI_Result_DefeatGuide);
                                }
                            }
                        }
                    }
                }
            }
        }
        return;
    }

    public void CheckQuest()
    {
        bool bVar2;
        int EPDJNLGKAGN;
        GameInfo this_00;
        TableManager this_01;
        UIManager this_02;
        UI_QuestAchievement_Popup_Clear_Inform this_03;
        IEnumerator routine;
        StageStr GStack_220;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        GStack_220 = GStack_128;
        EPDJNLGKAGN = Quest.Manager.FindStageClearQuestID(GStack_220);
        if ((EPDJNLGKAGN) < (1))
        {
            return;
        }
        this_01 = TableManager.Instance;
        bVar2 = this_01.IsBlockedFunctionControl("lobby_MainQuest");
        if (bVar2)
        {
            return;
        }
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Clear_Inform) as UI_QuestAchievement_Popup_Clear_Inform;
        bVar2 = this_03 != null;
        if (bVar2)
        {
            this_03.Show(EPDJNLGKAGN);
            routine = this.DoBlock();
            this.StartCoroutine(routine);
        }
        return;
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
        UI_Result_Story this_01;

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

    public IEnumerator DoBlock()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager pUVar1;
        WaitForSeconds pWVar2;
        UI_Result_Story pUVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UIManager.Instance;
                pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar3 = this;
                pUVar1 = UIManager.Instance;
                if ((pUVar1) != (null))
                {
                    pUVar1.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    if ((pUVar3) != (null))
                    {
                        pWVar2 = pUVar3.LHEIJMEHAKN;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }
}