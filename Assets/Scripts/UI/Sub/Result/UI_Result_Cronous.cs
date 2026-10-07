using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPResourceManager;

[CanBack]
public class UI_Result_Cronous : Base_UI_Result
{
    private UI_Result_Char[] OAKJLFHJBNI; // 0x88
    private UIPlayTween KBAIKKALGIM; // 0x90
    private ParticleSystem[] GLODAFGNEEK; // 0x98
    private UI_Popup_Reward PKLMPFLOHIH; // 0xA0
    private UIButton FHOHJFMKHBD; // 0xA8
    private UIButton PGDINMDGFLL; // 0xB0
    private UIButton FLLPCPGCEPF; // 0xB8
    private UIButton FMAEGGGAFBJ; // 0xC0
    private UILabel FCGLNGJLHPN; // 0xC8
    private GameObject CLKPONIAOBK; // 0xD0
    private GameObject CGHFMICOPLB; // 0xD8
    private GameObject OAPCGHNCEBJ; // 0xE0
    private GameObject FJNGIJDMPJB; // 0xE8
    private GameObject KAMCFAGNEEC; // 0xF0
    private GameObject JHGMIDHAKFC; // 0xF8
    private UILabel HGLIJDHDAIO; // 0x100
    private UILabel MJBJPHIKBID; // 0x108
    private UILabel BBFBFPEKIEK; // 0x110
    private UILabel LLMFGAHFFNM; // 0x118
    private UILabel CGPMJJGOEPD; // 0x120
    private UIGrid GKDCBDDHFBO; // 0x128
    private TweenPosition GAGDKEJODJE; // 0x130
    private UI_Result_Sub_Reward KHPHNMJNDJK; // 0x138
    private UI_Result_Sub_UserLv CIOJFJICHHL; // 0x140
    private GameDefine.EBATTLE_RESULT_TYPE JOEPFJACBNN; // 0x148
    private GameDefine.CronustowerStr PFGMOMFMBPA; // 0x150
    private WaitForSeconds DLOCDCJCBEK; // 0x180
    private List<GameDefine.CharacterObj> JEDGFIKJKGH; // 0x188

    public UI_Result_Cronous()
    {
        UI_Result_Char[] pUVar1;
        WaitForSeconds this_00;
        List<CharacterObj> this_01;

        pUVar1 = new UI_Result_Char[5];
        this.OAKJLFHJBNI = pUVar1;
        this_00 = new(2.0f);
        this.DLOCDCJCBEK = this_00;
        this_01 = new();
        this.JEDGFIKJKGH = this_01;
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        ParticleSystem[] pSVar3;
        TableManager this_00;
        GameInfo pGVar5;
        GameObject pGVar6;
        UI_Result_Sub_Reward this_01;
        UI_Result_Sub_UserLv this_02;
        UILabel pUVar7;
        UISprite pUVar8;
        UI_Result_Sub_RepeatBattle pUVar9;
        ParticleSystem[] pPVar10;
        int uVar11;
        ChapterStr GStack_1f0;
        StageStr GStack_138;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Defeat/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Finish/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Victory/Text");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        pSVar3 = this.GetComponentsInChildren<ParticleSystem>(true);
        uVar11 = 0;
        this.GLODAFGNEEK = pSVar3;
        while (true)
        {
            if ((pSVar3.Length) <= (uVar11))
            {
                break;
            }
            pPVar10 = this.GLODAFGNEEK;
            pPVar10[uVar11].playOnAwake = false;
            pSVar3 = this.GLODAFGNEEK;
            uVar11 = (uVar11) + (1);
        }
        this_00 = TableManager.Instance;
        pGVar5 = GameInfo.Instance;
        GStack_138 = pGVar5.CurrentStage;
        var auStack_168 = this_00.GetCronustowerInfo(GStack_138.mID);
        this.PFGMOMFMBPA = auStack_168;
        this.InitButtons();
        this.InitInfos();
        this.InitChars();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Reward");
        pGVar6 = pTVar1.gameObject;
        this_01 = pGVar6.AddComponent<UI_Result_Sub_Reward>();
        this.KHPHNMJNDJK = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base/Group_Player");
        pGVar6 = pTVar1.gameObject;
        this_02 = pGVar6.AddComponent<UI_Result_Sub_UserLv>();
        this.CIOJFJICHHL = this_02;
        this_02.Init();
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
        pGVar6 = pTVar1.gameObject;
        pUVar9 = pGVar6.AddComponent<UI_Result_Sub_RepeatBattle>();
        this.HBIILPJGMLF = pUVar9;
        pGVar5 = GameInfo.Instance;
        GStack_1f0 = pGVar5.CurrentChapter;
        if ((GStack_1f0.mType) != ChapterType.Event)
        {
            this.HBIILPJGMLF.InitCronousSeriesBattle();
        }
        return;
    }

    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UIManager pUVar2;
        GameInfo pGVar3;
        TableManager this_01;
        IEnumerator routine;
        UI_Battle this_03;
        List<EventDelegate> GKMEFHBPPKM;
        CronustowerStr GStack_178;
        StageStr GStack_148;
        
        var receiveData = GDCDAPAAKAG;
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
        pGVar3 = GameInfo.Instance;
        var GStack_148_00 = pGVar3.CurrentChapter;
        if ((GStack_148_00.mType) == ChapterType.Event)
        {
            this.SetEventInfos(ABGAJNCDLLL, receiveData);
        }
        else
        {
            this_01 = TableManager.Instance;
            pGVar3 = GameInfo.Instance;
            GStack_148 = pGVar3.CurrentStage;
            GStack_178 = this_01.GetCronustowerInfo(GStack_148.mID);
            if ((GStack_178.mIsHidden) == (1))
            {
                this.SetHiddenInfos(ABGAJNCDLLL, receiveData);
            }
            else
            {
                this.SetInfos(ABGAJNCDLLL, receiveData);
            }
        }
        this.SetChars(ABGAJNCDLLL, receiveData);
        this.KHPHNMJNDJK.SetRewards(receiveData, ABGAJNCDLLL);
        this.SetFirstReward(receiveData);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        GKMEFHBPPKM = this.GAGDKEJODJE.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UI_Result_Sub_UserLv this_00;

            this_00 = this.CIOJFJICHHL;
            this_00.DoUserExpEffect(receiveData);
            return;
        });
        this.SetBackImageAndSoundByResult(ABGAJNCDLLL);
        pGVar3 = GameInfo.Instance;
        GStack_148_00 = pGVar3.CurrentChapter;
        if ((GStack_148_00.mType) == ChapterType.Event)
        {
            pGVar3 = GameInfo.Instance;
            GStack_148_00 = pGVar3.CurrentChapter;
            if ((GStack_148_00.mType) == ChapterType.Event)
            {
                this.HBIILPJGMLF.SetResult(ABGAJNCDLLL);
            }
            else
            {
                this_03 = UI_Battle.Instance;
                this_03.SetPanelDepth_RepeatBattle(0x3e9);
            }
        }
        else
        {
            this.HBIILPJGMLF.SetResultCronousSeriesBattle(ABGAJNCDLLL);
        }
        this.SetCurTicket();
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

    public void SetButtons(EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        bool bVar1;
        bool bVar2;
        System.DayOfWeek NDHDPAFBIAI;
        GameInfo pGVar3;
        TableManager pTVar4;
        UserInfo this_00;
        GameObject pGVar5;
        Transform this_01;
        Transform this_02;
        DungeonLimitTalbeStr GVar6;
        Vector3 value;

        pGVar3 = GameInfo.Instance;
        var auStack_220 = pGVar3.CurrentChapter;
        if ((auStack_220.mType) == ChapterType.Event)
        {
            pTVar4 = TableManager.Instance;
            pGVar3 = GameInfo.Instance;
            auStack_220 = pGVar3.CurrentChapter;
            GVar6 = pTVar4.GetDungeonLimitTable(auStack_220.mDungeonLimitId);
            this_00 = UserInfo.Instance;
            var auStack_f0 = this_00.GetDungeonEnterLimitObj(GVar6.id);
            if ((auStack_f0.mLimitCount) < (1))
            {
                bVar2 = false;
            }
            else
            {
                var DStack_88 = ServerTimeInfo.GetServerCurrentTime(true);
                pTVar4 = TableManager.Instance;
                pGVar3 = GameInfo.Instance;
                auStack_220 = pGVar3.CurrentChapter;
                NDHDPAFBIAI = Inlined.FUN_013a5800(DStack_88);
                var auStack_f0_00 = pTVar4.GetSeasonalScheduleByStartDay(auStack_220.mSeasonal_schedule, NDHDPAFBIAI);
                if ((auStack_f0.mId) == (0))
                {
                    bVar2 = false;
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    var auStack_120 = auStack_f0_00;
                    bVar2 = pTVar4.IsSeasonOpened_LocalTime(auStack_120);
                }
            }
        }
        else
        {
            bVar2 = false;
        }
        pGVar5 = this.FHOHJFMKHBD.gameObject;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar3 = GameInfo.Instance;
            var auStack_220_00 = pGVar3.CurrentStage;
            bVar1 = (0) < (auStack_220_00.mNext_stage);
        }
        else
        {
            bVar1 = false;
        }
        UtilityClass.SetActiveSafe(pGVar5, bVar1);
        pGVar5 = this.PGDINMDGFLL.gameObject;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL))
        {
            pGVar3 = GameInfo.Instance;
            var auStack_220_00 = pGVar3.CurrentStage;
            if ((0) < (auStack_220_00.mPrev_stage))
            {
                pGVar3 = GameInfo.Instance;
                auStack_220 = pGVar3.CurrentChapter;
                bVar1 = (auStack_220.mType) != ChapterType.Event;
                goto LAB_01fe2404;
            }
        }
        bVar1 = false;
    LAB_01fe2404:
        UtilityClass.SetActiveSafe(pGVar5, bVar1);
        pGVar5 = this.FLLPCPGCEPF.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, bVar2);
        pGVar5 = this.FHOHJFMKHBD.gameObject;
        bVar2 = pGVar5.activeSelf;
        if (!(bVar2))
        {
            pGVar5 = this.PGDINMDGFLL.gameObject;
            bVar2 = pGVar5.activeSelf;
            if (!(bVar2))
            {
                this_01 = this.FMAEGGGAFBJ.transform;
                this_02 = this.PGDINMDGFLL.transform;
                value = this_02.position;
                this_01.position = value;
            }
        }
        return;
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
        UserInfoObj GStack_118;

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
        pTVar1 = pTVar1.Find("Root/Group_Title/Group_ResultText/Finish");
        pGVar3 = pTVar1.gameObject;
        this.OAPCGHNCEBJ = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Title/Flag/Add_Back Sunburst (Victory)");
        pGVar3 = pTVar1.gameObject;
        this.FJNGIJDMPJB = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Exp/Base/Group_Player/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = UserInfo.Instance;
        GStack_118 = this_00.UserInfoObj;
        pSVar4 = GStack_118.mGameNickName.ToString();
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
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Wave");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("battle0045");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Group_Result/Label_Wave/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BBFBFPEKIEK = pUVar2;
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

    public void SetEventInfos(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        GameInfo this_00;
        Dictionary<string, object> this_01;
        BattleRule this_02;
        string pSVar4;
        Transform pTVar5;
        Stage this_03;
        UILabel pUVar6;
        GameObject pGVar7;
        StageStr GStack_150;

        pUVar6 = this.FCGLNGJLHPN;
        this_00 = GameInfo.Instance;
        GStack_150 = this_00.CurrentStage;
        pUVar6.text = GStack_150.mStage_NameStr;
        pGVar7 = this.CLKPONIAOBK;
        UtilityClass.SetActiveSafe(pGVar7, false);
        UtilityClass.SetActiveSafe(this.OAPCGHNCEBJ, true);
        UtilityClass.SetActiveSafe(this.CGHFMICOPLB, false);
        UtilityClass.SetActiveSafe(this.FJNGIJDMPJB, false);
        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (!(bVar2))
        {
            return;
        }
        this_01 = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
        var GStack_150_00 = ServerObjectParser.ParseDungeonStageObj(this_01);
        if (((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS)) || this.IsCronousWave())
        {
            pGVar7 = this.KAMCFAGNEEC;
            UtilityClass.SetActiveSafe(pGVar7, true);
            pUVar6 = this.HGLIJDHDAIO;
            this_02 = BattleRule.Instance;
            var iStack_44 = this_02.GetUserCurrentSpendTurnCount();
            pSVar4 = Inlined.FUN_024e61d4(iStack_44);
            pUVar6.text = pSVar4;
            pTVar5 = this.MJBJPHIKBID.transform;
            pTVar5 = pTVar5.parent;
            pGVar7 = pTVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            pTVar5 = this.BBFBFPEKIEK.transform;
            pTVar5 = pTVar5.parent;
            pGVar7 = pTVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, true);
            pUVar6 = this.BBFBFPEKIEK;
            this_03 = Stage.Instance;
            iVar3 = this_03.CurrentWaveIndex;
            iStack_44 = (iVar3) + (1);
            pSVar4 = Inlined.FUN_024e61d4(iStack_44);
            pUVar6.text = pSVar4;
            pUVar6 = this.LLMFGAHFFNM;
            if ((GStack_150_00.mEndTime) != (0))
            {
                GStack_150_00.mBestTime = (GStack_150_00.mEndTime) - (GStack_150_00.mBeginTime);
                var uStack_58 = Inlined.FUN_013a4dac(GStack_150_00.mBestTime);
                pSVar4 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
                pUVar6.text = pSVar4;
                return;
            }
        }
        else
        {
            pGVar7 = this.JHGMIDHAKFC;
            UtilityClass.SetActiveSafe(pGVar7, true);
            pUVar6 = this.CGPMJJGOEPD;
            var uStack_58 = Inlined.FUN_013a4dac(GStack_150_00.mBestTime);
            pSVar4 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
            pUVar6.text = pSVar4;
            return;
        }
        pSVar4 = "--:--";
        pUVar6.text = pSVar4;
        return;
    }

    public void InitButtons()
    {
        int IHPAGGKEFLD;
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameInfo pGVar7;
        UIButton pUVar9;
        TweenAlpha[] pTVar10;
        List<EventDelegate> pLVar14;
        TweenAlpha pTVar15;
        int uVar16;
        ChapterStr GStack_e8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_Next");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.FHOHJFMKHBD = pUVar2;
        pLVar14 = pUVar2.onClick;
        EventDelegate.Set(pLVar14, this.ClickNext);
        this.FHOHJFMKHBD.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_Next/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("cronous_tower_txt_19");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_previous");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.PGDINMDGFLL = pUVar2;
        pLVar14 = pUVar2.onClick;
        EventDelegate.Set(pLVar14, this.ClickRetry);
        this.PGDINMDGFLL.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_previous/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0108");
        pUVar4.text = pSVar6;
        IHPAGGKEFLD = this.PFGMOMFMBPA.mGrade;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_previous/Background/Icon/Label_Info");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pGVar7 = GameInfo.Instance;
        GStack_e8 = pGVar7.CurrentChapter;
        if (((GStack_e8.mType) == ChapterType.Cronous) && ((this.PFGMOMFMBPA.mIsHidden) == (0)))
        {
            pGVar7 = GameInfo.Instance;
            var GStack_e8_00 = pGVar7.GetCronusRecordData(IHPAGGKEFLD);
            if ((this.PFGMOMFMBPA.mFloor) <= GStack_e8_00.mCurrentFloor)
            {
                pUVar4.text = "-0";
                goto LAB_01fe0330;
            }
        }
        pSVar6 = UtilityClass.StrFormat("-{0}", UIUtilityClass.GetNeedTicket());
        pUVar4.text = pSVar6;
    LAB_01fe0330:
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_Regame");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.FLLPCPGCEPF = pUVar2;
        pLVar14 = pUVar2.onClick;
        EventDelegate.Set(pLVar14, this.ClickReGame);
        this.FLLPCPGCEPF.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_Regame/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleresult_0007");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_Regame/Background/Icon/Label_Info");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UtilityClass.StrFormat("-{0}", UIUtilityClass.GetNeedTicket());
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_End");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.FMAEGGGAFBJ = pUVar2;
        pLVar14 = pUVar2.onClick;
        EventDelegate.Set(pLVar14, this.ClickDungeon);
        this.FMAEGGGAFBJ.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Right/Button_End/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("cronous_tower_txt_18");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Left/Button_Lobby");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar14 = pUVar9.onClick;
        EventDelegate.Set(pLVar14, this.ClickLobby);
        pUVar9.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Left/Button_Lobby/Background");
        pTVar10 = pTVar1.GetComponents<TweenAlpha>();
        uVar16 = 0;
        while (true)
        {
            if ((pTVar10.Length) <= (uVar16))
            {
                break;
            }
            pTVar15 = pTVar10[uVar16];
            if ((pTVar15.duration) != (0.0))
            {
                pTVar15 = pTVar10[uVar16];
                pLVar14 = pTVar15.onFinished;
                EventDelegate.Set(pLVar14, this.OnFxFinished);
            }
            uVar16 = (uVar16) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Left/Button_Map");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar14 = pUVar9.onClick;
        EventDelegate.Set(pLVar14, this.ClickDungeon);
        pUVar9.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Btn/Group_Left/Button_Character");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar14 = pUVar9.onClick;
        EventDelegate.Set(pLVar14, this.ClickCharacter);
        pUVar9.CacheDefaultColor();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_Result Info/Button_Stats");
        var pUVar12 = pTVar1.GetComponent<UIButton>();
        pLVar14 = pUVar12.onClick;
        EventDelegate.Set(pLVar14, () =>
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
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_12");
        pUVar4.text = pSVar6;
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

    public void SetFirstReward(Dictionary<string, object> GDCDAPAAKAG)
    {
        int uVar1;
        bool bVar3;
        object pUVar4;
        Dictionary<string, object> this_00;
        TableManager pTVar5;
        GameInfo pGVar6;
        UIManager this_01;
        UI_Popup_Reward this_02;
        string GAFAKDPMIEG;
        string pSVar8;
        List<RewardItemObj.Item> this_03;
        int MDKNCCLALFM;
        int OCPOLAHBDAN;
        RewardItemObj EOLKNNEFNDK;
        RewardItemObj.Item GStack_1d0;
        CronustowerStr GStack_98;
        int iStack_68;

        bVar3 = GDCDAPAAKAG.ContainsKey("once_reward_item");
        if (!(bVar3))
        {
            return;
        }
        pUVar4 = GDCDAPAAKAG["once_reward_item"];
        if ((pUVar4) == (null))
        {
            return;
        }
        this_00 = GDCDAPAAKAG["once_reward_item"] as Dictionary<string, object>;
        if ((this_00) == (null))
        {
            return;
        }
        pUVar4 = this_00["reward_item_obj_list"];
        if ((pUVar4) == (null))
        {
            return;
        }
        EOLKNNEFNDK = ServerObjectParser.ParseRewardItemObj(this_00, false);
        this_03 = EOLKNNEFNDK.mReward_item_obj_list;
        pTVar5 = TableManager.Instance;
        pGVar6 = GameInfo.Instance;
        var GStack_1d0_00 = pGVar6.CurrentStage;
        GStack_98 = pTVar5.GetCronustowerInfo(GStack_1d0_00.mID);
        this.KHPHNMJNDJK.InsertToInven(EOLKNNEFNDK);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        this.PKLMPFLOHIH = this_02;
        pTVar5 = TableManager.Instance;
        GAFAKDPMIEG = pTVar5.GetDescription("selectstage_0011");
        pTVar5 = TableManager.Instance;
        pSVar8 = pTVar5.GetDescription("cronous_tower_txt_17");
        pSVar8 = UtilityClass.StrFormat(pSVar8, GStack_98.mFloor);
        this_02.Init(GAFAKDPMIEG, pSVar8, EOLKNNEFNDK, null, 0, string.Empty);
        this.PKLMPFLOHIH.Show(false, null);
        uVar1 = (int)EOLKNNEFNDK.mItemType;
        if ((uVar1) == (0xd))
        {
            pGVar6 = GameInfo.Instance;
            GStack_1d0 = this_03[0];
            OCPOLAHBDAN = 0;
            MDKNCCLALFM = GStack_1d0.mItemObj.mCount;
            pGVar6.AddReward_RepeatBattle_1(0, MDKNCCLALFM, 0, OCPOLAHBDAN, 0, 0, 0, 0, 0);
        }
        else
        {
            if ((uVar1) == (0x1c))
            {
                pGVar6 = GameInfo.Instance;
                GStack_1d0 = this_03[0];
                MDKNCCLALFM = 0;
                OCPOLAHBDAN = GStack_1d0.mItemObj.mCount;
                pGVar6.AddReward_RepeatBattle_1(0, MDKNCCLALFM, 0, OCPOLAHBDAN, 0, 0, 0, 0, 0);
            }
        }
        pGVar6 = GameInfo.Instance;
        if ((pGVar6) != (null))
        {
            pGVar6.AddReward_RepeatBattle(EOLKNNEFNDK, () => { });
            return;
        }
    }

    public void SetHiddenInfos(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        GameInfo this_00;
        BattleRule this_01;
        string pSVar4;
        Transform pTVar5;
        Stage this_02;
        UILabel pUVar7;
        GameObject pUVar8;
        GameObject this_03;
        GameObject pGVar9;
        bool uVar10;
        StageStr GStack_150;
        int iStack_44;

        pUVar7 = this.FCGLNGJLHPN;
        this_00 = GameInfo.Instance;
        GStack_150 = this_00.CurrentStage;
        pUVar7.text = GStack_150.mStage_NameStr;
        pUVar8 = this.CLKPONIAOBK;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            bVar2 = this.IsCronousWave();
            uVar10 = !bVar2;
        }
        else
        {
            uVar10 = false;
        }
        UtilityClass.SetActiveSafe(pUVar8, uVar10);
        this_03 = this.OAPCGHNCEBJ;
        bVar2 = this.IsCronousWave();
        UtilityClass.SetActiveSafe(this_03, bVar2);
        pUVar8 = this.CGHFMICOPLB;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL))
        {
            bVar2 = this.IsCronousWave();
            uVar10 = !bVar2;
        }
        else
        {
            uVar10 = false;
        }
        UtilityClass.SetActiveSafe(pUVar8, uVar10);
        pGVar9 = this.FJNGIJDMPJB;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            bVar2 = this.IsCronousWave();
            bVar2 = !bVar2;
        }
        else
        {
            bVar2 = false;
        }
        UtilityClass.SetActiveSafe(pGVar9, bVar2);
        bVar2 = GDCDAPAAKAG.ContainsKey("cronus_hidden_stage");
        if (!(bVar2))
        {
            return;
        }
        var pUVar8_00 = GDCDAPAAKAG["cronus_hidden_stage"] as Dictionary<string, object>;
        var GStack_150_00 = ServerObjectParser.ParseCronusHiddenStageObj(pUVar8_00);
        if (((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS)) || this.IsCronousWave())
        {
            pGVar9 = this.KAMCFAGNEEC;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar7 = this.HGLIJDHDAIO;
            this_01 = BattleRule.Instance;
            iStack_44 = this_01.GetUserCurrentSpendTurnCount();
            pSVar4 = Inlined.FUN_024e61d4(iStack_44);
            pUVar7.text = pSVar4;
            pTVar5 = this.MJBJPHIKBID.transform;
            pTVar5 = pTVar5.parent;
            pGVar9 = pTVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
            pTVar5 = this.BBFBFPEKIEK.transform;
            pTVar5 = pTVar5.parent;
            pGVar9 = pTVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar7 = this.BBFBFPEKIEK;
            this_02 = Stage.Instance;
            iVar3 = this_02.CurrentWaveIndex;
            iStack_44 = (iVar3) + (1);
            pSVar4 = Inlined.FUN_024e61d4(iStack_44);
            pUVar7.text = pSVar4;
            pUVar7 = this.LLMFGAHFFNM;
            GStack_150_00.mBestTime = (GStack_150_00.mEndTime) - (GStack_150_00.mBeginTime);
            var uStack_58 = Inlined.FUN_013a4dac(GStack_150_00.mBestTime);
            pSVar4 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
            pUVar7.text = pSVar4;
            return;
        }
        else
        {
            pGVar9 = this.JHGMIDHAKFC;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pUVar7 = this.CGPMJJGOEPD;
            var uStack_58 = Inlined.FUN_013a4dac(GStack_150_00.mBestTime);
            pSVar4 = Inlined.FUN_013a6648(uStack_58, "mm:ss");
            pUVar7.text = pSVar4;
            return;
        }
    }

    public void SetInfos(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        GameInfo this_00;
        Dictionary<string, object> GDCDAPAAKAG_00;
        BattleRule this_01;
        string pSVar3;
        Transform pTVar4;
        UILabel pUVar5;
        GameObject this_02;
        GameObject pGVar6;
        bool uVar7;
        StageStr GStack_158;
        int iStack_54;

        pUVar5 = this.FCGLNGJLHPN;
        this_00 = GameInfo.Instance;
        GStack_158 = this_00.CurrentStage;
        pUVar5.text = GStack_158.mStage_NameStr;
        this_02 = this.CLKPONIAOBK;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            bVar2 = this.IsCronousWave();
            uVar7 = !bVar2;
        }
        else
        {
            uVar7 = false;
        }
        UtilityClass.SetActiveSafe(this_02, uVar7);
        pGVar6 = this.OAPCGHNCEBJ;
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            bVar2 = this.IsCronousWave();
        }
        else
        {
            bVar2 = false;
        }
        UtilityClass.SetActiveSafe(pGVar6, bVar2);
        UtilityClass.SetActiveSafe(this.CGHFMICOPLB, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.FAIL));
        UtilityClass.SetActiveSafe(this.FJNGIJDMPJB, (ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS));
        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (!(bVar2))
        {
            return;
        }
        GDCDAPAAKAG_00 = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
        var GStack_158_00 = ServerObjectParser.ParseDungeonStageObj(GDCDAPAAKAG_00);
        if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
        {
            pGVar6 = this.KAMCFAGNEEC;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar5 = this.HGLIJDHDAIO;
            this_01 = BattleRule.Instance;
            iStack_54 = this_01.GetUserCurrentSpendTurnCount();
            pSVar3 = Inlined.FUN_024e61d4(iStack_54);
            pUVar5.text = pSVar3;
            pTVar4 = this.BBFBFPEKIEK.transform;
            pTVar4 = pTVar4.parent;
            pGVar6 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pTVar4 = this.MJBJPHIKBID.transform;
            pTVar4 = pTVar4.parent;
            pGVar6 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar5 = this.MJBJPHIKBID;
            var uStack_60 = Inlined.FUN_013a4dac(GStack_158_00.mBestTime);
            pSVar3 = Inlined.FUN_013a6648(uStack_60, "mm:ss");
            pUVar5.text = pSVar3;
            pUVar5 = this.LLMFGAHFFNM;
            if ((GStack_158_00.mEndTime) == (0))
            {
                pSVar3 = "--:--";
                pUVar5.text = pSVar3;
                return;
            }
            uStack_60 = Inlined.FUN_013a4dac((GStack_158_00.mEndTime) - (GStack_158_00.mBeginTime));
            pSVar3 = Inlined.FUN_013a6648(uStack_60, "mm:ss");
        }
        else
        {
            pGVar6 = this.JHGMIDHAKFC;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar5 = this.CGPMJJGOEPD;
            if (GStack_158_00.mEndTime == 0)
            {
                pSVar3 = "--:--";
                pUVar5.text = pSVar3;
                return;
            }
            var uStack_60 = Inlined.FUN_013a4dac(GStack_158_00.mBestTime);
            pSVar3 = Inlined.FUN_013a6648(uStack_60, "mm:ss");
        }
        pUVar5.text = pSVar3;
        return;
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        ParticleSystem[] pPVar2;
        UI_Result_Cronous pUVar3;
        uint uVar4;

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

    public void SetChars(EBATTLE_RESULT_TYPE ABGAJNCDLLL, Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar3;
        int iVar4;
        bool bVar5;
        int iVar6;
        List<object> this_00;
        Dictionary<string, object> this_01;
        UserInfo pUVar7;
        object value;
        GameInfo this_02;
        GameObject BGPFPBHEKJL;
        CharacterObj PHHLDMDNDKP;
        CharacterObj KBHAFLOBAFI;
        UIGrid pUVar9;
        int index;
        UI_Result_Char[] pUVar10;
        UI_Result_Char this_03;
        List<CharacterObj> this_04;
        CharacterObj GStack_ee0;
        CharacterObj auStack_fa0;
        CharacterObj GStack_d60;
        CharacterObj auStack_e20;
        CharacterObj GStack_1060;
        CharacterObj auStack_1120;

        bVar5 = GDCDAPAAKAG.ContainsKey("stage_char_list");
        if (!(bVar5))
        {
            return;
        }
        this_00 = GDCDAPAAKAG["stage_char_list"] as List<object>;
        index = 0;
        do
        {
            iVar6 = this_00.Count;
            if ((iVar6) <= (index))
            {
                pUVar9 = this.GKDCBDDHFBO;
                if ((pUVar9) != (null))
                {
                    pUVar9.Reposition();
                    return;
                }
            }
            this_01 = this_00[index] as Dictionary<string, object>;
            pUVar7 = UserInfo.Instance;
            value = this_01["uid"];
            iVar6 = Convert.ToInt32(value);
            var GStack_120 = pUVar7.GetCharObj(iVar6);
            var auStack_1e0 = GStack_120;
            pUVar7 = UserInfo.Instance;
            var auStack_c58 = pUVar7.UpdateCharacter(this_01);
            var auStack_228 = auStack_c58;
            iVar4 = auStack_c58.mCronusHardDie;
            iVar3 = auStack_c58.mCronusDie;
            iVar1 = this.PFGMOMFMBPA.mGrade;
            if ((iVar1) == (2))
            {
                pUVar10 = this.OAKJLFHJBNI;
                this_03 = pUVar10[index];
                GStack_120 = auStack_1e0;
                if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                {
                    var auStack_760 = auStack_c58;
                    var auStack_898 = GStack_120;
                    bVar5 = (iVar4) == (1);
                    GStack_ee0 = auStack_898;
                    auStack_fa0 = auStack_760;
                }
                else
                {
                    bVar5 = this.IsCronousWave();
                    var auStack_760 = auStack_c58;
                    var auStack_898 = auStack_1e0;
                    if (bVar5)
                    {
                        bVar5 = (iVar4) == (1);
                        GStack_ee0 = auStack_898;
                        auStack_fa0 = auStack_760;
                    }
                    else
                    {
                        bVar5 = false;
                        GStack_ee0 = auStack_898;
                        auStack_fa0 = auStack_760;
                    }
                }
                auStack_fa0.mCronusDie = iVar3;
                auStack_fa0.mCronusHardDie = iVar4;
                PHHLDMDNDKP = GStack_ee0;
                KBHAFLOBAFI = auStack_fa0;
                this_03.SetData(PHHLDMDNDKP, KBHAFLOBAFI, bVar5, false);
            }
            else
            {
                if ((iVar1) == (1))
                {
                    pUVar10 = this.OAKJLFHJBNI;
                    this_03 = pUVar10[index];
                    GStack_120 = auStack_1e0;
                    if ((ABGAJNCDLLL) == (EBATTLE_RESULT_TYPE.SUCCESS))
                    {
                        bVar5 = (iVar3) == (1);
                        GStack_d60 = GStack_120;
                        auStack_e20 = auStack_228;
                    }
                    else
                    {
                        bVar5 = this.IsCronousWave();
                        if (bVar5)
                        {
                            bVar5 = (iVar3) == (1);
                            GStack_d60 = GStack_120;
                            auStack_e20 = auStack_228;
                        }
                        else
                        {
                            GStack_d60 = GStack_120;
                            auStack_e20 = auStack_228;
                            bVar5 = false;
                        }
                    }
                    auStack_e20.mCronusDie = iVar3;
                    auStack_e20.mCronusHardDie = iVar4;
                    PHHLDMDNDKP = GStack_d60;
                    KBHAFLOBAFI = auStack_e20;
                    this_03.SetData(PHHLDMDNDKP, KBHAFLOBAFI, bVar5, false);
                }
                else
                {
                    this_02 = GameInfo.Instance;
                    var GStack_120_00 = this_02.CurrentChapter;
                    if ((GStack_120_00.mType) == ChapterType.Event)
                    {
                        pUVar10 = this.OAKJLFHJBNI;
                        this_03 = pUVar10[index];
                        GStack_120 = auStack_1e0;
                        var auStack_ca0 = auStack_228;
                        GStack_1060 = GStack_120;
                        auStack_1120 = auStack_ca0;
                        auStack_1120.mCronusDie = iVar3;
                        auStack_1120.mCronusHardDie = iVar4;
                        KBHAFLOBAFI = auStack_1120;
                        bVar5 = false;
                        PHHLDMDNDKP = GStack_1060;
                        this_03.SetData(PHHLDMDNDKP, KBHAFLOBAFI, bVar5, false);
                    }
                }
            }
            pUVar10 = this.OAKJLFHJBNI;
            BGPFPBHEKJL = pUVar10[index].gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this_04 = this.JEDGFIKJKGH;
            auStack_c58 = auStack_1e0;
            GStack_120 = auStack_c58;
            this_04.Add(GStack_120);
            index = (index) + (1);
        } while (true);
    }

    public bool IsCronousWave()
    {
        GameInfo this_00;
        StageStr GStack_118;

        this_00 = GameInfo.Instance;
        GStack_118 = this_00.CurrentStage;
        return (0) < (GStack_118.mWaveID);
    }

    public void OnFxFinished()
    {
        bool bVar1;
        EBATTLE_RESULT_TYPE GVar2;
        BattleRule this_00;
        UIManager this_01;
        GameInfo pGVar3;
        IEnumerator routine;
        UI_Battle pUVar4;
        UI_Popup_Reward pUVar7;
        List<CharacterObj> IBJCCAGHOBK;
        StageStr GStack_148;

        this_00 = BattleRule.Instance;
        GVar2 = this_00.GetBattleResultTypeEnum();
        Flag.EnumBattleResult = GVar2;
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        pUVar7 = this.PKLMPFLOHIH;
        bVar1 = pUVar7 != null;
        if (bVar1)
        {
            pUVar7 = this.PKLMPFLOHIH;
            pUVar7.Show(true, () => { });
        }
        bVar1 = this.CIOJFJICHHL.mLevelUp;
        if (bVar1)
        {
            this.CIOJFJICHHL.ShowLevelUpEffect(null, null);
        }
        this.CanUseBackFunction = true;
        pGVar3 = GameInfo.Instance;
        bVar1 = pGVar3.IsPlayingCronusSeriesBattle();
        if (((bVar1) && ((this.JOEPFJACBNN) == EBATTLE_RESULT_TYPE.SUCCESS)) && this.IsEnoughLimit())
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
                            GStack_148 = pGVar3.CurrentStage;
                            if ((GStack_148.mNext_stage) >= (1))
                            {
                                pGVar3 = GameInfo.Instance;
                                GStack_148 = pGVar3.CurrentStage;
                                bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(GStack_148.mNext_stage);
                                if (bVar1)
                                {
                                    pGVar3 = GameInfo.Instance;
                                    bVar1 = pGVar3.IsEnableCronusSeriesBattleNext();
                                    if (bVar1)
                                    {
                                        routine = this.StartDelayedSeriesBattle();
                                        this.StartCoroutine(routine);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        pGVar3 = GameInfo.Instance;
        var GStack_148_00 = pGVar3.CurrentChapter;
        if ((GStack_148_00.mType) == ChapterType.Event)
        {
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
                                routine = this.StartDelayedRepeat();
                                this.StartCoroutine(routine);
                                return;
                            }
                        }
                    }
                }
            }
        }
        pGVar3 = GameInfo.Instance;
        GStack_148_00 = pGVar3.CurrentChapter;
        if ((GStack_148_00.mType) == ChapterType.Event)
        {
            pUVar4 = UI_Battle.Instance;
            bVar1 = pUVar4.GetActive_RepeatBattle();
            if (bVar1)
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
            }
            else
            {
                pGVar3 = GameInfo.Instance;
                pGVar3.ShowRepeatBattleReward();
                pGVar3 = GameInfo.Instance;
                pGVar3.InitRepeatBattle();
            }
        }
        else
        {
            pGVar3 = GameInfo.Instance;
            pGVar3.ShowCronousSeriesBattleReward();
        }
        pUVar4 = UI_Battle.Instance;
        pUVar4.SetActive_RepeatBattle(false);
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
        UI_Result_Cronous this_01;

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
                pWVar5 = this_01.DLOCDCJCBEK;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar5;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public IEnumerator StartDelayedSeriesBattle()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UIManager pUVar2;
        GameInfo pGVar3;
        UI_Battle this_00;
        WaitForSeconds pWVar4;
        UI_Result_Cronous this_01;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.CanUseBackFunction = true;
                pUVar2 = UIManager.Instance;
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                pGVar3 = GameInfo.Instance;
                bVar1 = pGVar3.IsPlayingCronusSeriesBattle();
                if (bVar1)
                {
                    bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                    if (bVar1)
                    {
                        pGVar3 = GameInfo.Instance;
                        bVar1 = pGVar3.IsEnableCronusSeriesBattleNext();
                        if (bVar1)
                        {
                            this_00 = UI_Battle.Instance;
                            this_00.SetActive_RepeatBattle(false);
                            pUVar2 = UIManager.Instance;
                            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_User_Levelup);
                            pUVar2 = UIManager.Instance;
                            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
                            if ((this_01) != (null))
                            {
                                this_01.ClickNext();
                                yield break;
                            }
                        }
                    }
                }
                pGVar3 = GameInfo.Instance;
                pGVar3.ShowCronousSeriesBattleReward();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_01.CanUseBackFunction = false;
                pUVar2 = UIManager.Instance;
                pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                pWVar4 = this_01.DLOCDCJCBEK;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}