using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static LogClass;

public class GameInfo : SingletonT<GameInfo>
{
    private Dictionary<int, int> FPHOCPOPAIN;
    private Dictionary<int, int> BDHOOJPHJMB;
    private List<int> NJANELKCABE;
    private List<int> MKHMEAGBHBG;
    private Dictionary<int, GameDefine.DungeonStageObj> EEPHANMAIAA;
    private List<GameDefine.DungeonChapterStarRewardObj> JBJJOFCIJDD;
    private List<GameDefine.ComplexType> PPDJLPHGPFD;
    private GameDefine.CronusSeasonObj _EEPJCODBDKB_k__BackingField;
    private List<GameDefine.CronusRecordObj> IBLLMDOKMKC;
    public List<GameDefine.CronusHiddenStageObj> mCronusHiddenStageList;
    public List<GameDefine.CronusSeasonHiddenObj> mCronusSeasonHiddenList;
    public List<GameDefine.CharacterRankObj> mCharacterRankList;
    public List<GameDefine.FriendCronusInfoObj> mFriendCronusList;
    private List<GameDefine.CollectionBoardObj> HIJAOOGCNOE;
    private Dictionary<int, GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE> GKPGICJHHNK;
    private UserCustomizingAIInfo BNIIIEINHNO;
    private GameDefine.GuildEmblemObj _JEPLMLFMELI_k__BackingField;
    public List<GameDefine.GuildInfoObj> mGuildRequestList;
    public List<GameDefine.GuildInfoObj> mGuildRecommendList;
    private string AHENHAPBAPI;
    private bool GFJOMHDJLJI;
    private bool FMDFOJODBEL;
    private bool EEKMMINLDKK;
    private bool LMACBPPCGLG;
    private bool EMNAHGMDMDE;
    private bool AFLJOGODKIH;
    private bool BMBIOCFLJEO;
    private Dictionary<int, bool> EPNONBIKPGG;
    private const int MKMBAKOEPJF = 100000;
    private bool FMKDKNINPJJ;
    private bool HIACFHHGDLE;
    private bool GPJFLNJJKFJ;
    private bool LFEBDNHBFCL;
    private bool LJBKPPCBBIO;
    private List<int> CAACCIBPNKB;
    public string DungeonUniqueKey;
    public bool mIsOpenAwakenDungeon;
    public Dictionary<LogClass.EDEBUG_CATEGORY, bool> mSelectLogCategoryDictionary;
    public GameDefine.GmsNoticeObj mGMSChatFixObj;
    public GameDefine.GmsNoticeObj mGMSDisplayFixObj;
    public string mCountryCode_ISO3166;
    private int CJAOMOJNGJO;
    private int LPLEICMMPAK;
    public int mTempDungeonWeek_Week;
    private bool _CPNNIIHEEDC_k__BackingField;
    private int _HMCLHDJAPNL_k__BackingField;
    private Goto.ToMove.ActionPack _HPMOHFIFFGE_k__BackingField;
    private bool _GJEJIJGEPEO_k__BackingField;
    private bool _PLDABEGHEIK_k__BackingField;
    private bool _PMKIJEIJJKL_k__BackingField;
    private bool _IAOCFCGEHLI_k__BackingField;
    private int _LMMHCOAJIAK_k__BackingField;
    private int _PDMNLHDPPEN_k__BackingField;
    private GameDefine.ComplexType _KMEFIDBPIJO_k__BackingField;
    private GameDefine.ChapterGroup _HKEMDKMPFJG_k__BackingField;
    private GameDefine.ChapterStr ENAGKEIJEAF;
    private GameDefine.StageStr _IFIBMNKBJKJ_k__BackingField;
    private ObscuredString _JEIHKBKMKAE_k__BackingField;
    private bool _PDMKPNLNOPO_k__BackingField;
    private List<GameDefine.RepeatReward> MFCAHDGJIBG;
    private int HAJEOANJKDA;
    private int JIILCIFAGGL;
    private int ONGODLFINME;
    private int JFHBHNEKAOE;
    private int LLMJCFCOMAD;
    private int BDADMCMONIA;
    private int GKHENIOIHHO;
    private int JDEKKFECMJF;
    private int PGDJAKEAEEN;
    private int HMNMIBOPMGE;
    private int DGEOKBEHAKI;
    private bool BHDLHGANHID;
    private bool KBLCNPMOKDM;
    private bool AEOIAPCHIHL;
    private bool KLJONAEBOIA;
    private bool NLBALNPDNEG;

    public string CurrentLanguage
    {
        get => AHENHAPBAPI;
        set
        {
            AHENHAPBAPI = value;
            LocalPlayerData.SetData_2(LocalPlayerData.Type.LANGUAGE, value);
        }
    }

    public bool IsHighMode
    {
        get => FMDFOJODBEL;
        set
        {
            FMDFOJODBEL = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.HIGH_MODE, value);
            SystemOption.Instance.SetTargetFrame(FMDFOJODBEL != false);
        }
    }

    public bool IsHDRMode
    {
        get => GFJOMHDJLJI;
        set
        {
            GFJOMHDJLJI = value;
            if (DeviceInfo.GetDevicePerformanceType() < EDevicePerformanceType.High) GFJOMHDJLJI = false;

            SystemOption.Instance.SetEnableBloom(GFJOMHDJLJI != false);
            LocalPlayerData.SetData_1(LocalPlayerData.Type.HDR_MODE, value);
        }
    }

    public bool IsSavingMode
    {
        get => EEKMMINLDKK;
        set
        {
            EEKMMINLDKK = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.SAVING_MODE, value);
            RollbackScreenSleepTime();
        }
    }

    public string NetworkConnectionState
    {
        get
        {
            NetworkReachability NVar1;
            string ppSVar2;
            NVar1 = Application.internetReachability;
            if ((NVar1) == (NetworkReachability.ReachableViaCarrierDataNetwork))
            {
                ppSVar2 = "3G or LTE";
            }
            else
            {
                NVar1 = Application.internetReachability;
                ppSVar2 = "wifi";
                if ((NVar1) != (NetworkReachability.ReachableViaLocalAreaNetwork))
                {
                    ppSVar2 = "not reachable";
                }
            }
            return ppSVar2;
        }
    }

    public void RollbackScreenSleepTime()
    {
        if ((this.EEKMMINLDKK) != (false))
        {
            Screen.sleepTimeout = 1;
            return;
        }
        Screen.sleepTimeout = -(1);
        return;
    }

    public bool IsVibration
    {
        get => LMACBPPCGLG;
        set
        {
            LMACBPPCGLG = value;
            LocalPlayerData.SetData_2(LocalPlayerData.Type.VIBRATE, value ? "1" : "0");
        }
    }

    public string CDN_BASE_URL
    {
        get => _JEIHKBKMKAE_k__BackingField;
    }

    public GameDefine.StageStr CurrentStage
    {
        get => _IFIBMNKBJKJ_k__BackingField;
        set => _IFIBMNKBJKJ_k__BackingField = value;
    }

    public GameDefine.ChapterStr CurrentChapter
    {
        get => ENAGKEIJEAF;
    }

    public GameDefine.ESTAGE_TYPE GetStageType()
    {
        return this._IFIBMNKBJKJ_k__BackingField.mStage_type;
    }

    public void InitGraphicOption()
    {
        bool bVar1;
        TableManager this_00;

        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.HIGH_MODE);
        this.IsHighMode = bVar1;
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_HighMode");
        if (bVar1)
        {
            this.IsHighMode = false;
        }
        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.HIGH_MODE_ONCE_OFF);
        if (bVar1)
        {
            LocalPlayerData.SetData_1(LocalPlayerData.Type.HIGH_MODE, false);
            LocalPlayerData.SetData_1(LocalPlayerData.Type.HIGH_MODE_ONCE_OFF, false);
            this.IsHighMode = false;
        }
        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.HDR_MODE);
        this.IsHDRMode = bVar1;
        return;
    }


    public void Init()
    {
        uint uVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        string pSVar5;
        char[] separator;
        string[] pSVar7;
        Array this_00;
        object pOVar8;
        EDEBUG_CATEGORY pIVar10;
        EDEBUG_CATEGORY key;
        List<CronusRecordObj> this_01;
        List<GuildInfoObj> this_02;
        int index;
        Dictionary<int, bool> this_03;
        uint uVar12;

        this.FPHOCPOPAIN.Clear();
        this.BDHOOJPHJMB.Clear();
        this.NJANELKCABE.Clear();
        this.MKHMEAGBHBG.Clear();
        this.EEPHANMAIAA.Clear();
        this.JBJJOFCIJDD.Clear();
        this_01 = this.IBLLMDOKMKC;
        this._EEPJCODBDKB_k__BackingField.mStartTime = 0;
        this._EEPJCODBDKB_k__BackingField.mEndTime = 0;
        this._EEPJCODBDKB_k__BackingField.mSeason = 0;
        this_01.Clear();
        this.mCronusSeasonHiddenList.Clear();
        this.mCronusSeasonHiddenList.Clear();
        this.mCharacterRankList.Clear();
        this.mFriendCronusList.Clear();
        this.HIJAOOGCNOE.Clear();
        this.GKPGICJHHNK.Clear();
        this.CAACCIBPNKB.Clear();
        this_02 = this.mGuildRequestList;
        this._JEPLMLFMELI_k__BackingField.mSymbol = 0;
        this._JEPLMLFMELI_k__BackingField.mSymbolColor = 0;
        this._JEPLMLFMELI_k__BackingField.mFrame = 0;
        this._JEPLMLFMELI_k__BackingField.mFrameColor = 0;
        this_02.Clear();
        this.mGuildRecommendList.Clear();
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.SAVING_MODE);
        this.IsSavingMode = bVar2;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.SKILL_DIRECTION);
        this.EMNAHGMDMDE = bVar2;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.BOSS_DIRECTION);
        this.AFLJOGODKIH = bVar2;
        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControl("option_skillDirection");
        if (bVar2)
        {
            this.EMNAHGMDMDE = false;
        }
        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControl("option_bossDirection");
        if (bVar2)
        {
            this.AFLJOGODKIH = true;
        }
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.KEEP_AUTO);
        this.BMBIOCFLJEO = bVar2;
        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControl("option_auto");
        if (bVar2)
        {
            this.BMBIOCFLJEO = false;
        }
        pSVar5 = LocalPlayerData.GetString(LocalPlayerData.Type.GAME_AUTO_PLAY_LIST);
        this.EPNONBIKPGG.Clear();
        bVar2 = string.IsNullOrEmpty(pSVar5);
        if (!(bVar2))
        {
            separator = new char[1];
            separator[0] = ',';
            pSVar7 = pSVar5.Split(separator);
            uVar12 = 1;
            while (true)
            {
                uVar1 = (uVar12) - (1);
                if ((pSVar7.Length) <= (uVar1))
                {
                    break;
                }
                this_03 = this.EPNONBIKPGG;
                iVar3 = int.Parse(pSVar7[uVar1]);
                pSVar5 = pSVar7[uVar12];
                bVar2 = bool.Parse(pSVar5);
                this_03.Add(iVar3, bVar2);
                uVar12 = (uVar12) + (2);
            }
        }
        this.FMKDKNINPJJ = false;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.RECEIVE_PVP_ALL);
        this.HIACFHHGDLE = bVar2;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.RECEIVE_PVP_FRIEND);
        this.GPJFLNJJKFJ = bVar2;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.RECEIVE_PVP_GUILD);
        this.LFEBDNHBFCL = bVar2;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.RECEIVE_PVP_NORMAL);
        this.mIsOpenAwakenDungeon = false;
        this.LJBKPPCBBIO = bVar2;
        this.DungeonUniqueKey = String.Empty;
        pSVar5 = LocalPlayerData.GetString(LocalPlayerData.Type.LANGUAGE);
        this.CurrentLanguage = pSVar5;
        bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.WORLDMAP_REPEAT_STORY);
        this._HMCLHDJAPNL_k__BackingField = 0;
        this._CPNNIIHEEDC_k__BackingField = false;
        this._PLDABEGHEIK_k__BackingField = false;
        this._PMKIJEIJJKL_k__BackingField = false;
        this._LMMHCOAJIAK_k__BackingField = 0;
        this._GJEJIJGEPEO_k__BackingField = bVar2;
        this.ENAGKEIJEAF = new();
        this._KMEFIDBPIJO_k__BackingField = 0;
        this.LoadAICustomizingTargetOptionTypeEnum();
        pSVar5 = LocalPlayerData.GetString(LocalPlayerData.Type.VIBRATE);
        bVar2 = string.IsNullOrEmpty(pSVar5);
        if (!(bVar2))
        {
            bVar2 = pSVar5.Equals("1");
            if (!(bVar2))
            {
                this.IsVibration = false;
            }
            else
            {
                this.IsVibration = true;
            }
        }
        bVar2 = EditorGameOption.IsShowLog;
        if (bVar2)
        {
            this.mSelectLogCategoryDictionary.Clear();
            this_00 = Enum.GetValues(typeof(LogClass.EDEBUG_CATEGORY));
            index = 0;
            while (true)
            {
                iVar3 = this_00.Length;
                if ((iVar3) <= (index))
                {
                    break;
                }
                pOVar8 = this_00.GetValue(index);
                pIVar10 = (LogClass.EDEBUG_CATEGORY)pOVar8;
                key = pIVar10;
                bVar2 = (key) == (LogClass.EDEBUG_CATEGORY.DEBUG_NONE);
                if (bVar2)
                {
                    key = LogClass.EDEBUG_CATEGORY.DEBUG_NONE;
                }
                this.mSelectLogCategoryDictionary.Add(key, bVar2);
                index = (index) + (1);
            }
        }
        this._PDMKPNLNOPO_k__BackingField = false;
        this.InitGraphicOption();
        this.InitRepeatBattle();
        return;
    }

    public void LoadAICustomizingTargetOptionTypeEnum()
    {
        Dictionary<int, EAI_CUSTOMIZE_TARGET_OPTION_TYPE> pDVar1;
        pDVar1 = this.BNIIIEINHNO.LoadUserCustomizingAIInfo();
        this.GKPGICJHHNK = pDVar1;
        return;
    }

    public void InitRepeatBattle()
    {
        List<RepeatReward> this_00;
        PvPManager pPVar1;
        BattleInfo local_140;
        BattleInfo GStack_b8;

        this.CJAOMOJNGJO = -(1);
        this.LPLEICMMPAK = -(1);
        this_00 = new();
        this.MFCAHDGJIBG = this_00;
        this.LLMJCFCOMAD = 0;
        this.BDADMCMONIA = 0;
        this.NLBALNPDNEG = false;
        this.BHDLHGANHID = false;
        this.KBLCNPMOKDM = false;
        this.AEOIAPCHIHL = false;
        this.KLJONAEBOIA = false;
        this.ONGODLFINME = 0;
        this.JFHBHNEKAOE = 0;
        this.HAJEOANJKDA = 0;
        this.JIILCIFAGGL = 0;
        pPVar1 = PvPManager.Instance;
        GStack_b8 = pPVar1.mBattleInfo;
        this.JDEKKFECMJF = 0;
        this.GKHENIOIHHO = GStack_b8.mMyRank.mScore;
        pPVar1 = PvPManager.Instance;
        local_140 = pPVar1.mBattleInfo;
        this.PGDJAKEAEEN = local_140.mMyRank.mRank;
        this.HMNMIBOPMGE = 0;
        this.DGEOKBEHAKI = 0;
        return;
    }

    public GameDefine.MapTableStr GetMapTableByRound(int NMAOPELFPDP)
    {
        TableManager pTVar1;
        StageStr GStack_258;
        GameDefine.RoundTableStr GStack_160;
        StageStr auStack_138;

        pTVar1 = TableManager.Instance;
        auStack_138 = this._IFIBMNKBJKJ_k__BackingField;
        GStack_258 = auStack_138;
        GStack_160 = pTVar1.GetRoundTable(GStack_258, NMAOPELFPDP);
        pTVar1 = TableManager.Instance;
        return pTVar1.GetMapTable(GStack_160.mMapTableID);
    }


    public GameInfo()
    {
        Dictionary<int, int> pDVar1;
        List<int> pLVar2;
        Dictionary<int, DungeonStageObj> this_00;
        List<DungeonChapterStarRewardObj> this_01;
        List<ComplexType> this_02;
        List<CronusRecordObj> this_03;
        List<CronusHiddenStageObj> this_04;
        List<CronusSeasonHiddenObj> this_05;
        List<CharacterRankObj> this_06;
        List<FriendCronusInfoObj> this_07;
        List<CollectionBoardObj> this_08;
        Dictionary<int, EAI_CUSTOMIZE_TARGET_OPTION_TYPE> this_09;
        UserCustomizingAIInfo this_10;
        List<GuildInfoObj> pLVar3;
        Dictionary<int, bool> this_11;
        Dictionary<EDEBUG_CATEGORY, bool> this_12;
        List<RepeatReward> this_13;

        pDVar1 = new();
        this.FPHOCPOPAIN = pDVar1;
        pDVar1 = new();
        this.BDHOOJPHJMB = pDVar1;
        pLVar2 = new();
        this.NJANELKCABE = pLVar2;
        pLVar2 = new();
        this.MKHMEAGBHBG = pLVar2;
        this_00 = new();
        this.EEPHANMAIAA = this_00;
        this_01 = new();
        this.JBJJOFCIJDD = this_01;
        this_02 = new();
        this.PPDJLPHGPFD = this_02;
        this_03 = new();
        this.IBLLMDOKMKC = this_03;
        this_04 = new();
        this.mCronusHiddenStageList = this_04;
        this_05 = new();
        this.mCronusSeasonHiddenList = this_05;
        this_06 = new();
        this.mCharacterRankList = this_06;
        this_07 = new();
        this.mFriendCronusList = this_07;
        this_08 = new();
        this.HIJAOOGCNOE = this_08;
        this_09 = new();
        this.GKPGICJHHNK = this_09;
        this_10 = new();
        this.BNIIIEINHNO = this_10;
        pLVar3 = new();
        this.mGuildRequestList = pLVar3;
        pLVar3 = new();
        this.mGuildRecommendList = pLVar3;
        this_11 = new();
        this.EPNONBIKPGG = this_11;
        pLVar2 = new();
        this.CAACCIBPNKB = pLVar2;
        this_12 = new();
        this.mSelectLogCategoryDictionary = this_12;
        this.CJAOMOJNGJO = -(1);
        this.LPLEICMMPAK = -(1);
        this.mTempDungeonWeek_Week = 1;
        this_13 = new();
        this.MFCAHDGJIBG = this_13;
        return;
    }

    public bool IsClearedStage(int DKFIDMMMPEN, bool BCKEKBJANNF)
    {
        bool bVar1;
        DungeonStageObj GStack_68;
        if ((DKFIDMMMPEN) == (0))
        {
            bVar1 = true;
        }
        else
        {
            bVar1 = this.EEPHANMAIAA.ContainsKey(DKFIDMMMPEN);
            if (bVar1)
            {
                GStack_68 = this.EEPHANMAIAA[DKFIDMMMPEN];
                bVar1 = (GStack_68.mRank) != (0);
            }
            else
            {
                bVar1 = false;
            }
        }
        return bVar1;
    }

    public DungeonStageObj GetStageInProgress(int DKFIDMMMPEN)
    {
        bool bVar1;
        bVar1 = this.EEPHANMAIAA.ContainsKey(DKFIDMMMPEN);
        if (!(bVar1))
        {
            return new();
        }
        return this.EEPHANMAIAA[DKFIDMMMPEN];
    }

}