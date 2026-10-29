using Goto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static GameDefine.SaveData_RepeatOption;
using static Goto.ToMove;
using static LogClass;
using static UPResourceManager;
using static UPSceneManager;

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
    public string AHENHAPBAPI;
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

    public int InvitedUserCount
    {
        get => _HMCLHDJAPNL_k__BackingField;
        set => _HMCLHDJAPNL_k__BackingField = value;
    }

    public int ContentsSceneChangedCount
    {
        get => _LMMHCOAJIAK_k__BackingField;
        set => _LMMHCOAJIAK_k__BackingField = value;
    }

    public bool IsAutoBattle
    {
        get => FMKDKNINPJJ;
        set => FMKDKNINPJJ = value;
    }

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

    public bool IsBossDirection
    {
        get => this.AFLJOGODKIH;
        set
        {
            this.AFLJOGODKIH = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.BOSS_DIRECTION, value);
        }
    }

    public bool IsKeepAuto
    {
        get => this.BMBIOCFLJEO;
        set
        {
            this.BMBIOCFLJEO = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.KEEP_AUTO, value);
        }
    }

    public bool IsSkillDirection
    {
        get => this.EMNAHGMDMDE;
        set
        {
            this.EMNAHGMDMDE = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.SKILL_DIRECTION, value);
        }
    }

    public bool IsRepeatStory
    {
        get => _GJEJIJGEPEO_k__BackingField;
        set => _GJEJIJGEPEO_k__BackingField = value;
    }

    public int TotalRoundCount
    {
        get
        {
            SceneType UVar1;
            int iVar2;
            UPSceneManager pUVar3;
            List<int> this_00;

            pUVar3 = UPSceneManager.Instance;
            UVar1 = pUVar3.CurrentSceneType;
            if ((UVar1) != (UPSceneManager.SceneType.Battle))
            {
                pUVar3 = UPSceneManager.Instance;
                UVar1 = pUVar3.CurrentSceneType;
                if ((UVar1) != (UPSceneManager.SceneType.BattleLoading))
                {
                    return 1;
                }
            }
            this_00 = this._IFIBMNKBJKJ_k__BackingField.mRoundTableIDList;
            iVar2 = this_00.Count;
            return iVar2;
        }
    }

    public GameDefine.ChapterGroup CurrentChapterGroup { get => _HKEMDKMPFJG_k__BackingField; set => _HKEMDKMPFJG_k__BackingField = value; }
    public GameDefine.ComplexType CurrentComplex { get => _KMEFIDBPIJO_k__BackingField; set => _KMEFIDBPIJO_k__BackingField = value; }

    public int MaxChapterCount { get => _PDMNLHDPPEN_k__BackingField; }

    public bool NeedOpenReady { get => _CPNNIIHEEDC_k__BackingField; set => _CPNNIIHEEDC_k__BackingField = value; }

    public bool IsUseHiveInApp
    {
        get
        {
            // in-app purchases will NEVER be supported.
            return false;
            //if (!EditorGameOption.IsValid_HiveModule || Application.isEditor) return false;
            //return UPVersionInfo.GameIndexByAppID != 2828;
        }
    }

    public bool IsReceivedDailyReward { set => _PLDABEGHEIK_k__BackingField = value; }

    public CronusSeasonObj mCronusSeasonInfo { get => _EEPJCODBDKB_k__BackingField; }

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
        set => _JEIHKBKMKAE_k__BackingField = value;
    }

    public GameDefine.StageStr CurrentStage
    {
        get => _IFIBMNKBJKJ_k__BackingField;
        set => _IFIBMNKBJKJ_k__BackingField = value;
    }

    public GameDefine.ChapterStr CurrentChapter
    {
        get => ENAGKEIJEAF;
        set => ENAGKEIJEAF = value;
    }

    public GuildEmblemObj mGuildEmblem { get => _JEPLMLFMELI_k__BackingField; set => _JEPLMLFMELI_k__BackingField = value; }
    public Goto.ToMove.ActionPack VisitFromWhere { get => _HPMOHFIFFGE_k__BackingField; set => _HPMOHFIFFGE_k__BackingField = value; }

    public int EnterStageIDForWorldMap
    {
        get
        {
            int BIAOMOGDAED;
            bool bVar2;
            ChapterIndex LEOPLJIKEPI;
            TableManager pTVar3;
            GameInfo pPVar4;
            bool uVar5;
            int iVar6;
            ChapterStr auStack_208;

            if ((LocalPlayerData.mSeason2) == (false))
            {
                pTVar3 = TableManager.Instance;
                auStack_208 = pTVar3.GetChapter(GameDefine.ChapterType.NormalBattle, GameDefine.ChapterIndex.Chapter1, GameDefine.ComplexType.NORMAL);
            }
            else
            {
                pTVar3 = TableManager.Instance;
                pPVar4 = GameInfo.Instance;
                LEOPLJIKEPI = pTVar3.GetStartChapterIndex(pPVar4._HKEMDKMPFJG_k__BackingField);
                pTVar3 = TableManager.Instance;
                auStack_208 = pTVar3.GetChapter(GameDefine.ChapterType.NormalBattle, LEOPLJIKEPI, GameDefine.ComplexType.NORMAL);
            }
            BIAOMOGDAED = auStack_208.mID;
            pTVar3 = TableManager.Instance;
            var auStack_300 = pTVar3.GetStage(BIAOMOGDAED, GameDefine.StageIndex.Stage1);
            iVar6 = auStack_300.mID;
            var auStack_300_1 = this.EEPHANMAIAA.GetEnumerator();
            var auStack_b8 = auStack_300_1;
            uVar5 = auStack_b8.MoveNext();
            do
            {
                if (!uVar5)
                {
                    return iVar6;
                }
                pTVar3 = TableManager.Instance;
                var auStack_208_1 = auStack_b8.Current;
                var uStack_180 = auStack_208_1;
                var auStack_338 = uStack_180.Value;
                var auStack_300_2 = pTVar3.GetChapter_1(auStack_338.mChapterID);
                var GStack_140 = auStack_300_2;
                uVar5 = Inlined.FUN_01a25100(GStack_140);
                if (uVar5 && ((GStack_140.mType) == ChapterType.NormalBattle))
                {
                    bVar2 = this.IsClearedStage(0x121, false);
                    if (bVar2)
                    {
                        if ((GStack_140.mGrade) == ComplexType.HELL)
                        {
                            var auStack_300_3 = auStack_b8.Current;
                            uStack_180 = auStack_300_3;
                            var auStack_208_2 = uStack_180.Value;
                            if ((iVar6) < (auStack_208_2.mStageId))
                            {
                                auStack_300_3 = auStack_b8.Current;
                                uStack_180 = auStack_300_3;
                                auStack_208_2 = uStack_180.Value;
                                iVar6 = auStack_208_2.mStageId;
                            }
                        }
                    }
                    else
                    {
                        bVar2 = this.IsClearedStage(0xbd, false);
                        if (bVar2)
                        {
                            if ((GStack_140.mGrade) == ComplexType.HARD)
                            {
                                var auStack_300_3 = auStack_b8.Current;
                                uStack_180 = auStack_300_3;
                                var auStack_208_2 = uStack_180.Value;
                                if ((iVar6) < (auStack_208_2.mStageId))
                                {
                                    auStack_300_3 = auStack_b8.Current;
                                    uStack_180 = auStack_300_3;
                                    auStack_208_2 = uStack_180.Value;
                                    iVar6 = auStack_208_2.mStageId;
                                }
                            }
                        }
                        else if (GStack_140.mGrade == ComplexType.NORMAL)
                        {
                            var auStack_300_3 = auStack_b8.Current;
                            uStack_180 = auStack_300_3;
                            var auStack_208_2 = uStack_180.Value;
                            if ((iVar6) < (auStack_208_2.mStageId))
                            {
                                auStack_300_3 = auStack_b8.Current;
                                uStack_180 = auStack_300_3;
                                auStack_208_2 = uStack_180.Value;
                                iVar6 = auStack_208_2.mStageId;
                            }
                        }
                    }
                }
                uVar5 = auStack_b8.MoveNext();
            } while (true);
        }
    }

    public bool IsReceivePVP_All { get => HIACFHHGDLE; 
        set
        {
            HIACFHHGDLE = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.RECEIVE_PVP_ALL, value);
        }
    }
    public bool IsReceivePVP_Friend { get => GPJFLNJJKFJ;
        set
        {
            GPJFLNJJKFJ = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.RECEIVE_PVP_FRIEND, value);
        }
    }
    public bool IsReceivePVP_Normal { get => LJBKPPCBBIO; 
        set
        {
            LJBKPPCBBIO = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.RECEIVE_PVP_NORMAL, value);
        }
    }
    public bool IsReceivePVP_Guild { get => LFEBDNHBFCL;
        set
        {
            LFEBDNHBFCL = value;
            LocalPlayerData.SetData_1(LocalPlayerData.Type.RECEIVE_PVP_GUILD, value);
        }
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

    public void RemoveMyPartyMemberAll()
    {
        bool bVar1;
        int iVar2;
        int key;

        iVar2 = this.GetMyPartyMemberCount();
        if ((0) < (iVar2))
        {
            key = 0;
            do
            {
                bVar1 = this.FPHOCPOPAIN.ContainsKey(key);
                if (bVar1)
                {
                    this.FPHOCPOPAIN.Remove(key);
                    this.NJANELKCABE.Remove(key);
                }
                key = (key) + (1);
                iVar2 = this.GetMyPartyMemberCount();
            } while ((key) < (iVar2));
        }
        return;
    }

    public int GetMyPartyMemberCount()
    {
        int iVar1;

        iVar1 = this.FPHOCPOPAIN.Count;
        return iVar1;
    }

    public void DeleteMyPartySlotPos()
    {
        this.FPHOCPOPAIN.Clear();
        this.NJANELKCABE.Clear();
        return;
    }

    public void InitGMSNoticeObj()
    {
        NetworkManager this_00;
        HttpData_GmsNoticeFix BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_GmsNoticeFix>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
        {
            bool bVar2;
            Dictionary<string, object> pDVar3;

            bVar2 = KPKFOPLHEJN.ContainsKey("gms_notice_fix");
            if (bVar2)
            {
                pDVar3 = KPKFOPLHEJN["gms_notice_fix"] as Dictionary<string, object>;
                this.SetGMSNotice_ChatFix(pDVar3);
            }
            else
            {
                this.RemoveGMSNotice_ChatFix();
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("gms_notice_display");
            if (!(bVar2))
            {
                this.RemoveGMSNotice_DisplayFix();
                return;
            }
            pDVar3 = KPKFOPLHEJN["gms_notice_display"] as Dictionary<string, object>;
            this.SetGMSNotice_DisplayFix(pDVar3);
            return;
        }, true);
        return;
    }

    public void RemoveGMSNotice_ChatFix()
    {
        bool bVar2;
        UIManager this_00;
        UI_Community_Chat this_01;

        this.mGMSChatFixObj = new();
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        if (this_01 != null)
        {
            bVar2 = this_01.IsActive();
            if (bVar2)
            {
                this_01.AddNoticeChat(this.mGMSChatFixObj.mMessage);
            }
        }
        return;
    }

    public void RemoveGMSNotice_DisplayFix()
    {
        bool bVar2;
        UIManager this_00;
        UI_GMSNotice this_01;
        GameDefine.GmsNoticeObj local_a0;

        this.mGMSDisplayFixObj = new();
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_GMSNotice) as UI_GMSNotice;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            local_a0 = this.mGMSDisplayFixObj;
            this_01.Set(local_a0);
        }
        return;
    }

    public void SetGMSNotice_ChatFix(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        UIManager this_00;
        UI_Community_Chat this_01;
        GameDefine.GmsNoticeObj auStack_68;

        auStack_68 = ServerObjectParser.ParseGmsNoticeObj(LKOBEGMOCCD);
        this.mGMSChatFixObj = auStack_68;
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        if (this_01 != null)
        {
            bVar2 = this_01.IsActive();
            if (bVar2)
            {
                this_01.AddNoticeChat(this.mGMSChatFixObj.mMessage);
            }
        }
        return;
    }

    public void SetGMSNotice_DisplayFix(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        UIManager this_00;
        UI_GMSNotice this_01;
        GameDefine.GmsNoticeObj GStack_b0;
        GameDefine.GmsNoticeObj auStack_70;

        auStack_70 = ServerObjectParser.ParseGmsNoticeObj(LKOBEGMOCCD);
        this.mGMSDisplayFixObj = auStack_70;
        bVar2 = string.IsNullOrEmpty(this.mGMSDisplayFixObj.mMessage);
        if (!(bVar2))
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_GMSNotice) as UI_GMSNotice;
            GStack_b0 = this.mGMSDisplayFixObj;
            this_01.Set(GStack_b0);
        }
        return;
    }

    public void UpdateStageClearedInformation()
    {
        UserInfo pUVar1;
        NetworkManager this_00;
        HttpData_GetStageClearList this_01;
        Action<Transform> this_02;
        UserInfoObj GStack_108;

        this.EEPHANMAIAA.Clear();
        pUVar1 = UserInfo.Instance;
        GStack_108 = pUVar1.UserInfoObj;
        if ((GStack_108.mUserId) != (0))
        {
            this_00 = NetworkManager.Instance;
            pUVar1 = UserInfo.Instance;
            GStack_108 = pUVar1.UserInfoObj;
            this_01 = new(GStack_108.mUserId, 0);
            this_00.SendPacket<HttpData_GetStageClearList>(this_01, (IHDIMAPMCNH) => {
                bool bVar3;
                int iVar4;
                ComplexType GVar5;
                List<object> this_00;
                Dictionary<string, object> GDCDAPAAKAG;
                TableManager pTVar6;
                object value;
                CommonMessageBox pCVar7;
                UIManager this_01;
                UI_Lobby this_02;
                GameDefine.ChapterGroup method_00;
                int index;
                DungeonStageObj GStack_98;

                if (((IHDIMAPMCNH) == (null)) || !IHDIMAPMCNH.ContainsKey("stage_clear_list"))
                {
                    pCVar7 = CommonMessageBox.Instance;
                    if ((pCVar7) != (null))
                    {
                        pCVar7.ShowDebug("HttpData_GetStageClearList did not contain stage clear results.", "");
                        return;
                    }
                }
                this_00 = IHDIMAPMCNH["stage_clear_list"] as List<object>;
                if ((this_00) != (null))
                {
                    if (0 < this_00.Count)
                    {
                        index = 0;
                        do
                        {
                            GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                            if ((GDCDAPAAKAG) != (null))
                            {
                                GStack_98 = ServerObjectParser.ParseDungeonStageObj(GDCDAPAAKAG);
                                iVar4 = GStack_98.mStageId;
                                bVar3 = this.EEPHANMAIAA.ContainsKey(GStack_98.mStageId);
                                if (!(bVar3))
                                {
                                    GStack_98.mStageId = iVar4;
                                    this.EEPHANMAIAA.Add(iVar4, GStack_98);
                                }
                            }
                            index = (index) + (1);
                            iVar4 = this_00.Count;
                        } while ((index) < (iVar4));
                    }
                }
                if ((LocalPlayerData.mSeason2) == (false))
                {
                    pTVar6 = TableManager.Instance;
                    bVar3 = pTVar6.IsBlockedFunctionControl("season2map");
                    if (!(bVar3))
                    {
                        pTVar6 = TableManager.Instance;
                        method_00 = this._HKEMDKMPFJG_k__BackingField;
                    } else
                    {
                        pTVar6 = TableManager.Instance;
                        method_00 = GameDefine.ChapterGroup.NONE;
                    }
                }
                else
                {
                    pTVar6 = TableManager.Instance;
                    method_00 = this._HKEMDKMPFJG_k__BackingField;
                }
                iVar4 = pTVar6.GetChapterMaxCount(method_00);
                this._PDMNLHDPPEN_k__BackingField = iVar4;
                GVar5 = this.GetLastestComplex();
                this._KMEFIDBPIJO_k__BackingField = GVar5;
                bVar3 = IHDIMAPMCNH.ContainsKey("is_open_awaken_dungeon");
                if (bVar3)
                {
                    value = IHDIMAPMCNH["is_open_awaken_dungeon"];
                    bVar3 = Convert.ToBoolean(value);
                    this.mIsOpenAwakenDungeon = bVar3;
                }
                else
                {
                    pCVar7 = CommonMessageBox.Instance;
                    pCVar7.ShowDebug("HttpData_GetStageClearList Error", "is_open_awaken_dungeon not present in results.");
                }
                this_01 = UIManager.Instance;
                this_02 = this_01.GetCurrentMainUI() as UI_Lobby;
                bVar3 = this_02 != null;
                if (bVar3)
                {
                    this_02.RefreshStageClearInfo();
                }
                bVar3 = this.IsClearedStage(0x79, false);
                if (!(bVar3))
                {
                    LocalPlayerData.SetData_1(LocalPlayerData.Type.SPECIAL_MISSION_PVP_OPENED, false);
                }
                return;
            }, false);
        }
        return;
    }

    public GameDefine.ComplexType GetLastestComplex()
    {
        ComplexType GVar1;
        ComplexType GVar2;
        int BIAOMOGDAED;
        int FMBGLMGDABJ;
        bool uVar3;
        TableManager pTVar4;
        ChapterStr auStack_4a0;
        StageStr GStack_418;
        StageStr GStack_320;
        DungeonStageObj auStack_228;
        Dictionary<int, DungeonStageObj>.Enumerator auStack_b8;
        Dictionary<int, DungeonStageObj>.Enumerator GStack_320_1;
        KeyValuePair<int, DungeonStageObj> auStack_4a0_1;
        StageStr uStack_1f0_1;
        ChapterStr GStack_320_2;

        GStack_320_1 = this.EEPHANMAIAA.GetEnumerator();
        auStack_b8 = GStack_320_1;
        uVar3 = auStack_b8.MoveNext();
        GVar2 = GameDefine.ComplexType.NORMAL;
        do
        {
            if (!uVar3)
            {
                return GVar2;
            }
            pTVar4 = TableManager.Instance;
            auStack_4a0_1 = auStack_b8.Current;
            auStack_228 = auStack_4a0_1.Value;
            GStack_320 = pTVar4.GetStage_1(auStack_228.mStageId);
            uStack_1f0_1 = GStack_320;
            pTVar4 = TableManager.Instance;
            GStack_418 = pTVar4.GetStage_1(uStack_1f0_1.mNext_stage);
            FMBGLMGDABJ = GStack_418.mChapter_id;
            if ((GStack_418.mID) < (1))
            {
                pTVar4 = TableManager.Instance;
                auStack_4a0 = pTVar4.GetChapter(GameDefine.ChapterType.NormalBattle, (ChapterIndex)this._PDMNLHDPPEN_k__BackingField, GameDefine.ComplexType.HELL);
                BIAOMOGDAED = auStack_4a0.mID;
                pTVar4 = TableManager.Instance;
                GStack_320 = pTVar4.GetStage(BIAOMOGDAED, GameDefine.StageIndex.Stage9);
                GStack_418 = GStack_320;
                uVar3 = GStack_418.Equals(new StageStr());
                if (uVar3)
                {
                    return GameDefine.ComplexType.HELL;
                }
            }
            pTVar4 = TableManager.Instance;
            GStack_320_2 = pTVar4.GetChapter_1(FMBGLMGDABJ);
            GVar1 = GStack_320_2.mGrade;
            if ((GStack_320_2.mGrade) <= (GVar2))
            {
                GVar1 = GVar2;
            }
            uVar3 = auStack_b8.MoveNext();
            GVar2 = GVar1;
        } while (true);
    }

    public void SetGuildRequestList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        Dictionary<string, object> LKOBEGMOCCD_00;
        List<GuildInfoObj> pLVar3;
        GuildInfoObj GStack_c0;

        if ((this.mGuildRequestList) == (null))
        {
            pLVar3 = new();
            this.mGuildRequestList = pLVar3;
        }
        else
        {
            this.mGuildRequestList.Clear();
        }
        bVar2 = LKOBEGMOCCD.ContainsKey("request_join_guild_obj");
        if (bVar2)
        {
            LKOBEGMOCCD_00 = LKOBEGMOCCD["request_join_guild_obj"] as Dictionary<string, object>;
            if ((LKOBEGMOCCD_00) != (null))
            {
                pLVar3 = this.mGuildRequestList;
                GStack_c0 = ServerObjectParser.ParseGuildInfoObj(LKOBEGMOCCD_00);
                pLVar3.Add(GStack_c0);
            }
        }
        return;
    }

    public void SetGuildRecommendList(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar2;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        List<GuildInfoObj> this_02;
        int index;
        GuildInfoObj GStack_f0;
        GuildInfoObj GStack_a8;

        this.mGuildRecommendList.Clear();
        this_00 = LKOBEGMOCCD["recommend_guild_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            this_02 = this.mGuildRecommendList;
            if ((iVar2) <= (index))
            {
                this_02.Sort((LGMPNDOONNL, OAFDACCHLCL) =>
                {
                    if (OAFDACCHLCL.mMemberCount != LGMPNDOONNL.mMemberCount)
                    {
                        if (OAFDACCHLCL.mMemberCount < LGMPNDOONNL.mMemberCount) return -1;
                        return LGMPNDOONNL.mMemberCount < OAFDACCHLCL.mMemberCount ? 1 : 0;
                    }

                    if (LGMPNDOONNL.mName.Equals(OAFDACCHLCL.mName))
                    {
                        return 0;
                    }

                    return LGMPNDOONNL.mName.CompareTo(OAFDACCHLCL.mName);
                });
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            GStack_f0 = ServerObjectParser.ParseGuildInfoObj(LKOBEGMOCCD_00);
            if ((this_02) == (null))
            {
                break;
            }
            GStack_a8 = GStack_f0;
            this_02.Add(GStack_a8);
            index = (index) + (1);
        }
    }

    public void UpdateAcquiredRewards(List<object> NPCGMCIPLPE)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        Dictionary<string, object> this_00;
        object pUVar5;
        int index;
        DungeonChapterStarRewardObj item;

        this.JBJJOFCIJDD.Clear();
        if (((NPCGMCIPLPE) != (null)))
        {
            iVar2 = NPCGMCIPLPE.Count;
            if (0 < iVar2)
            {
                index = 0;
                do
                {
                    this_00 = NPCGMCIPLPE[index] as Dictionary<string, object>;
                    pUVar5 = this_00["dungeon_chapter_id"];
                    iVar2 = Convert.ToInt32(pUVar5);
                    pUVar5 = this_00["rank_count"];
                    iVar3 = Convert.ToInt32(pUVar5);
                    pUVar5 = this_00["reward_package_id"];
                    iVar4 = Convert.ToInt32(pUVar5);
                    item.mRankCount = iVar3;
                    item.mChapterID = iVar2;
                    item.mRewardPackageID = iVar4;
                    this.JBJJOFCIJDD.Add(item);
                    index = (index) + (1);
                    iVar2 = NPCGMCIPLPE.Count;
                } while ((index) < (iVar2));
            }
        }
        return;
    }

    public void UpdateChapterSRank(List<object> NPCGMCIPLPE)
    {
        int iVar1;
        ComplexType LNIJFEPBLEF;
        object value;

        int index;
        this.PPDJLPHGPFD.Clear();
        if ((NPCGMCIPLPE) != (null))
        {
            iVar1 = NPCGMCIPLPE.Count;
            if ((0) < (iVar1))
            {
                index = 0;
                do
                {
                    value = NPCGMCIPLPE[index];
                    LNIJFEPBLEF = (ComplexType)Convert.ToInt32(value);
                    this.AddChapterSRank(LNIJFEPBLEF);
                    index = (index) + (1);
                    iVar1 = NPCGMCIPLPE.Count;
                } while ((index) < (iVar1));
            }
        }
        return;
    }

    public void AddChapterSRank(ComplexType LNIJFEPBLEF)
    {
        bool bVar1;
        bVar1 = this.PPDJLPHGPFD.Contains(LNIJFEPBLEF);
        if (bVar1)
        {
            return;
        }
        this.PPDJLPHGPFD.Add(LNIJFEPBLEF);
        return;
    }

    public bool IsPlayingCronusSeriesBattle()
    {
        return this.KBLCNPMOKDM;
    }

    public bool IsPlayingPvpSeriesBattle()
    {
        return this.KLJONAEBOIA;
    }

    public bool IsPlayingRepeatBattle()
    {
        return this.BHDLHGANHID;
    }

    public GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE GetAICustomizingTargetOptionTypeEnum()
    {
        ChapterType iVar1;
        bool bVar3;
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE GVar5;

        bVar3 = this.GKPGICJHHNK.ContainsKey(this.ENAGKEIJEAF.mSaveBattleOption);
        if (!(bVar3))
        {
            iVar1 = this.ENAGKEIJEAF.mType;
            if (iVar1 < ChapterType.Cronous)
            {
                GVar5 = GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.BOSS;
            }
            else
            {
                GVar5 = GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT;
                if ((iVar1) == ChapterType.Legend_Material)
                {
                    GVar5 = GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.BOSS;
                }
            }
            return GVar5;
        }
        if ((this.GKPGICJHHNK) != (null))
        {
            return this.GKPGICJHHNK[this.ENAGKEIJEAF.mSaveBattleOption];
        }
        return EAI_CUSTOMIZE_TARGET_OPTION_TYPE.NONE;
    }

    public void SetAICustomizingTargetOptionTypeEnum(GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE IHNKCJCFOPN)
    {
        int key;
        bool bVar1;
        BattlePartyManager this_00;
        Dictionary<int, EAI_CUSTOMIZE_TARGET_OPTION_TYPE> this_01;

        bVar1 = this.GKPGICJHHNK.ContainsKey(this.ENAGKEIJEAF.mSaveBattleOption);
        this_01 = this.GKPGICJHHNK;
        key = this.ENAGKEIJEAF.mSaveBattleOption;
        if (bVar1)
        {
            this_01[key] = IHNKCJCFOPN;
        }
        else
        {
            this_01.Add(key, IHNKCJCFOPN);
        }
        this.BNIIIEINHNO.SaveUserCustomizingAIInfo(this.GKPGICJHHNK);
        this_00 = BattlePartyManager.Instance;
        this_00.SetPriorityTargetAuto_ByTargetAIOption(IHNKCJCFOPN);
        return;
    }

    public int GetCount_CurRepeatBattle()
    {
        return this.CJAOMOJNGJO;
    }

    public void InitCount_RepeatBattle()
    {
        this.CJAOMOJNGJO = -(1);
        this.LPLEICMMPAK = -(1);
        return;
    }

    public void SetStopCronusSeriesBattle()
    {
        this.AEOIAPCHIHL = true;
        return;
    }

    public void SetStopPvpSeriesBattle()
    {
        this.NLBALNPDNEG = true;
        return;
    }

    public void ShowCronousSeriesBattleReward()
    {
        int iVar2;
        UIManager this_00;
        UI_Popup_Result_Repeat this_01;

        iVar2 = this.MFCAHDGJIBG.Count;
        if ((0) < (iVar2))
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat) as UI_Popup_Result_Repeat;
            this_01.SetData_CronousSeriesBattle(this.MFCAHDGJIBG, this.HAJEOANJKDA, this.JIILCIFAGGL, this.JFHBHNEKAOE, this.LLMJCFCOMAD, this.BDADMCMONIA);
        }
        this.InitRepeatBattle();
        return;
    }

    public void ShowPvpSeriesBattleReward()
    {
        bool bVar2;
        UIManager pUVar3;
        BaseSubUI x;
        UI_Pvp_Popup_StreakResult this_00;

        pUVar3 = UIManager.Instance;
        x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_StreakResult) as UI_Pvp_Popup_StreakResult;
        bVar2 = x == null;
        if (!(bVar2))
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_StreakResult) as UI_Pvp_Popup_StreakResult;
        this_00.Init(this.LLMJCFCOMAD, this.BDADMCMONIA, this.GKHENIOIHHO, this.JDEKKFECMJF, this.PGDJAKEAEEN, this.HMNMIBOPMGE, this.DGEOKBEHAKI);
        this.InitRepeatBattle();
        return;
    }

    public bool GetAutoBattleLocal()
    {
        bool bVar1;
        int key;

        key = GetCurrentChapterTypeForAutoBattle();
        bVar1 = this.EPNONBIKPGG.ContainsKey(key);
        if (!(bVar1))
        {
            return false;
        }
        bVar1 = this.EPNONBIKPGG[key];
        return bVar1;
    }

    public int GetCurrentChapterTypeForAutoBattle()
    {
        ChapterType iVar1;
        int iVar2;
        GameInfo pPVar3;
        GameInfo pPVar4;
        GameInfo pPVar5;
        GameInfo pPVar6;
        GameInfo pPVar7;

        pPVar3 = GameInfo.Instance;
        iVar1 = pPVar3.ENAGKEIJEAF.mType;
        pPVar4 = GameInfo.Instance;
        if ((pPVar4.ENAGKEIJEAF.mType) == ChapterType.Equipment)
        {
            pPVar5 = GameInfo.Instance;
            if ((pPVar5._IFIBMNKBJKJ_k__BackingField.mTicket_type) == EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
            {
                return ((int)iVar1) + (100000);
            }
        }
        pPVar6 = GameInfo.Instance;
        if ((pPVar6) != (null))
        {
            iVar2 = (int) iVar1;
            if ((pPVar6.ENAGKEIJEAF.mType) == ChapterType.Cronous)
            {
                pPVar7 = GameInfo.Instance;
                iVar2 = ((int)iVar1) + (100000);
                if ((pPVar7.ENAGKEIJEAF.mGrade) != ComplexType.HARD)
                {
                    iVar2 = (int)iVar1;
                }
            }
            return iVar2;
        }
        return 0;
    }

    public void SetAutoBattleLocal(bool LONICKFDBFN)
    {
        bool bVar2;
        int key;
        GameInfo this_00;
        bool uVar3;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        string HHHAAPFAKPI;
        Dictionary<int, bool> this_01;
        int iVar4;

        this_00 = this;
        key = this_00.GetCurrentChapterTypeForAutoBattle();
        this.FMKDKNINPJJ = LONICKFDBFN;
        bVar2 = this.EPNONBIKPGG.ContainsKey(key);
        this_01 = this.EPNONBIKPGG;
        if (bVar2)
        {
            this_01[key] = LONICKFDBFN;
        }
        else
        {
            this_01.Add(key, LONICKFDBFN);
        }
        HHHAAPFAKPI = string.Empty;
        var local_b0 = this.EPNONBIKPGG.GetEnumerator();
        var local_80 = local_b0;
        uVar3 = local_80.MoveNext();
        if (uVar3)
        {
            iVar4 = 0;
            do
            {
                var local_88 = local_80.Current;
                var local_8c = local_88.Key;
                IPJKHGDPJFJ = Inlined.FUN_024e61d4(local_8c);
                local_88 = local_80.Current;
                var local_90 = local_88.Value;
                IBCMBJBAJOD = Inlined.FUN_01240194(local_90);
                if ((iVar4) == (0))
                {
                    HHHAAPFAKPI = UtilityClass.StrFormat("{0},{1}", IPJKHGDPJFJ, IBCMBJBAJOD);
                }
                else
                {
                    HHHAAPFAKPI = UtilityClass.StrFormat("{0},{1},{2}", HHHAAPFAKPI, IPJKHGDPJFJ, IBCMBJBAJOD);
                }
                uVar3 = local_80.MoveNext();
                iVar4 = (iVar4) + (-(1));
            } while (uVar3);
        }
        LocalPlayerData.SetData_2(LocalPlayerData.Type.GAME_AUTO_PLAY_LIST, HHHAAPFAKPI);
        return;
    }


    public SaveData_RepeatOption LoadRepeatOption()
    {
        bool bVar1;
        string value;
        SaveData_RepeatOption GVar2;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.REPEAT_BATTLE_OPTION);
        bVar1 = string.IsNullOrEmpty(value);
        GVar2 = new();
        if (!(bVar1))
        {
            GVar2 = JsonUtility.FromJson<SaveData_RepeatOption>(value);
        }
        return GVar2;
    }


    public int MaxTileCountOfAllRound()
    {
        SceneType UVar1;
        int iVar2;
        UPSceneManager pUVar3;
        TableManager this_00;
        int iVar5;
        int iVar6;
        int LILCPCEJMAP;
        MapTableStr GStack_88;

        pUVar3 = UPSceneManager.Instance;
        UVar1 = pUVar3.CurrentSceneType;
        if ((UVar1) != (UPSceneManager.SceneType.Battle))
        {
            pUVar3 = UPSceneManager.Instance;
            UVar1 = pUVar3.CurrentSceneType;
            if ((UVar1) != (UPSceneManager.SceneType.BattleLoading))
            {
                return 1;
            }
        }
        iVar2 = this.TotalRoundCount;
        if ((iVar2) < (1))
        {
            iVar6 = 0;
        }
        else
        {
            LILCPCEJMAP = 0;
            iVar5 = 0;
            do
            {
                this_00 = TableManager.Instance;
                GStack_88 = this_00.GetMapTableByRound(LILCPCEJMAP);
                LILCPCEJMAP = (LILCPCEJMAP) + (1);
                iVar6 = (GStack_88.mHeight) * (GStack_88.mWidth);
                if (((GStack_88.mHeight) * (GStack_88.mWidth)) <= (iVar5))
                {
                    iVar6 = iVar5;
                }
                iVar2 = this.TotalRoundCount;
                iVar5 = iVar6;
            } while ((LILCPCEJMAP) < (iVar2));
        }
        return iVar6;
    }

    public void SetScreenSleepTime_Never()
    {
        Screen.sleepTimeout = -(1);
        return;
    }

    public void NewCombinationSetting()
    {
        string HHHAAPFAKPI;

        HHHAAPFAKPI = String.Empty;
        LocalPlayerData.SetData_2(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST, HHHAAPFAKPI);
        LocalPlayerData.SetData_3(LocalPlayerData.Type.COMBINATION_SELECT_INDEX, 0);
        return;
    }

    public bool CheckLobbyShopNewIcon(int EDIJJKAHHHC)
    {
        bool bVar1;
        int iVar2;
        string this_01;
        TableManager this_02;
        List<DisplayProductStr> pLVar3;
        char[] separator;
        string[] array;
        string value;
        int index;
        DisplayProductStr GStack_90;

        this_01 = LocalPlayerData.GetString(LocalPlayerData.Type.EXPIRED_SHOP_NEW_ID);
        this_02 = TableManager.Instance;
        pLVar3 = this_02.GetUnSortedDisplayProductList();
        pLVar3 = pLVar3.FindAll((LGMPNDOONNL) =>
        {
            if ((LGMPNDOONNL.mType) == (EDIJJKAHHHC))
            {
                return (0) < (LGMPNDOONNL.mNewIconId);
            }
            return false;
        });
        iVar2 = pLVar3.Count;
        if ((iVar2) < (1))
        {
            bVar1 = false;
        }
        else
        {
            if (((this_01) != (null)) && !this_01.Equals(string.Empty))
            {
                separator = new char[1];
                separator[0] = ',';
                array = this_01.Split(separator);
                index = 0;
                do
                {
                    iVar2 = pLVar3.Count;
                    if ((iVar2) <= (index))
                    {
                        return false;
                    }
                    GStack_90 = pLVar3[index];
                    var uStack_70 = GStack_90;
                    value = Inlined.FUN_024e61d4(uStack_70.mNewIconId);
                    iVar2 = Array.IndexOf(array, value);
                    index = (index) + (1);
                } while ((-(1)) < (iVar2));
            }
            bVar1 = true;
        }
        return bVar1;
    }

    public bool IsUseWithdrawOffer()
    {
        bool bVar1;
        string b;
        string a;

        a = this.AHENHAPBAPI;
        b = ELANGUAGE_TYPE.Korean.ToString();
        bVar1 = a == b;
        return bVar1;
    }

    public string GetDungeonUniqueID(int IDKBGMDNJGG)
    {
        bool bVar1;
        DungeonStageObj local_68;

        bVar1 = this.EEPHANMAIAA.ContainsKey(IDKBGMDNJGG);
        if (bVar1)
        {
            local_68 = this.EEPHANMAIAA[IDKBGMDNJGG];
        }
        else
        {
            LogClass.DebugLogError("�??�? 고�?� �?��?�?? 찾�?? �?? �??�?�.", null);
            local_68.mDungeonUniqueID = String.Empty;
        }
        return local_68.mDungeonUniqueID;
    }

    public void SetCronusHiddenStage(Dictionary<string, object> LKOBEGMOCCD)
    {
        CronusHiddenStageObj pGVar1;
        int index;
        List<CronusHiddenStageObj> pLVar2;
        CronusHiddenStageObj local_70;

        local_70 = ServerObjectParser.ParseCronusHiddenStageObj(LKOBEGMOCCD);
        var this_00_obj = local_70;
        pLVar2 = this.mCronusHiddenStageList;
        pGVar1 = this_00_obj;
        index = pLVar2.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.mId == this_00_obj.mId);
        pLVar2 = this.mCronusHiddenStageList;
        if ((index) < (0))
        {
            local_70.mEndTime = this_00_obj.mEndTime;
            local_70.mBeginTime = this_00_obj.mBeginTime;
            local_70.mBestTime = this_00_obj.mBestTime;
            local_70.mWave = this_00_obj.mWave;
            local_70.mRemainCount = this_00_obj.mRemainCount;
            local_70.mId = pGVar1.mId;
            local_70.mState = pGVar1.mState;
            pLVar2.Add(local_70);
        }
        else
        {
            local_70.mEndTime = this_00_obj.mEndTime;
            local_70.mBeginTime = this_00_obj.mBeginTime;
            local_70.mBestTime = this_00_obj.mBestTime;
            local_70.mWave = this_00_obj.mWave;
            local_70.mRemainCount = this_00_obj.mRemainCount;
            local_70.mId = pGVar1.mId;
            local_70.mState = pGVar1.mState;
            pLVar2[index] = local_70;
        }
        return;
    }

    public void SetCronusRecordData(Dictionary<string, object> HHHAAPFAKPI)
    {
        int index;
        List<CronusRecordObj> this_02;

        var local_60 = ServerObjectParser.ParseCronusRecordObj(HHHAAPFAKPI);
        var this_00 = local_60;
        this_02 = this.IBLLMDOKMKC;
        index = this_02.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.mGrade == this_00.mGrade);
        if ((-(1)) < (index))
        {
            this.IBLLMDOKMKC.RemoveAt(index);
        }
        local_60 = this_00;
        this.IBLLMDOKMKC.Add(local_60);
        return;
    }

    public void UpdateClearedStage(Dictionary<string, object> HHHAAPFAKPI)
    {
        int iVar2;
        BattleRank iVar3;
        bool bVar6;
        int key;
        Dictionary<int, DungeonStageObj> this_00;
        DungeonStageObj local_a0;

        local_a0 = ServerObjectParser.ParseDungeonStageObj(HHHAAPFAKPI);
        var s = local_a0.mDungeonUniqueID;
        iVar2 = local_a0.mBestTurnCount;
        iVar3 = local_a0.mRank;
        var uVar1 = local_a0.mEndTime;
        bVar6 = this.EEPHANMAIAA.ContainsKey(this._IFIBMNKBJKJ_k__BackingField.mID);
        this_00 = this.EEPHANMAIAA;
        key = this._IFIBMNKBJKJ_k__BackingField.mID;
        if (bVar6)
        {
            local_a0 = this_00[key];
            if ((local_a0.mBestTurnCount) <= (iVar2))
            {
                local_a0.mBestTurnCount = iVar2;
            }
            if ((local_a0.mRank) <= (iVar3))
            {
                local_a0.mRank = iVar3;
            }
            this_00 = this.EEPHANMAIAA;
            key = this._IFIBMNKBJKJ_k__BackingField.mID;
        }
        local_a0.mDungeonUniqueID = s;
        local_a0.mEndTime = uVar1;
        this_00[key] = local_a0;
        return;
    }

    public void AddReward_RepeatBattle_1(int ADBLFDBCEHE, int MDKNCCLALFM, int PKPGMHBPMEI, int OCPOLAHBDAN, int OIEOKCOBHNG, int OLOHLNCODGG, int GAKNNNIAMLB, int EFJNFCBLEFK, int NJAKHGCPHCN)
    {
        if ((((this.BHDLHGANHID) != (false)) || ((this.KBLCNPMOKDM) != (false))) || ((this.KLJONAEBOIA) != (false)))
        {
            this.JDEKKFECMJF = GAKNNNIAMLB;
            this.HAJEOANJKDA = (this.HAJEOANJKDA) + (ADBLFDBCEHE);
            this.JIILCIFAGGL = (this.JIILCIFAGGL) + (MDKNCCLALFM);
            this.ONGODLFINME = (this.ONGODLFINME) + (PKPGMHBPMEI);
            this.JFHBHNEKAOE = (this.JFHBHNEKAOE) + (OCPOLAHBDAN);
            this.DGEOKBEHAKI = (this.DGEOKBEHAKI) + (NJAKHGCPHCN);
            this.LLMJCFCOMAD = (this.LLMJCFCOMAD) + (OIEOKCOBHNG);
            this.BDADMCMONIA = (this.BDADMCMONIA) + (OLOHLNCODGG);
            this.HMNMIBOPMGE = EFJNFCBLEFK;
        }
        return;
    }

    public void AddReward_RepeatBattle(RewardItemObj LDINNJBBFJJ, Action GLNKIHPMOCK)
    {
        RepeatReward local_60;
        if (((this.BHDLHGANHID) != (false)) || ((this.KBLCNPMOKDM) != (false)))
        {
            local_60 = new();
            local_60.mRewardItemObj = LDINNJBBFJJ;
            local_60.mState = RepeatReward.eSTATE.NONE;
            local_60.mOnRemove = GLNKIHPMOCK;
            this.MFCAHDGJIBG.Add(local_60);
        }
        return;
    }

    public void StartCronusSeriesBattle()
    {
        this.InitRepeatBattle();
        LocalPlayerData.SetData_1(LocalPlayerData.Type.CRONUS_SERIES_BATTLE, true);
        this.KBLCNPMOKDM = true;
        this.AEOIAPCHIHL = false;
        return;
    }

    public void TurnOffCronusSeriesBattle()
    {
        LocalPlayerData.SetData_1(LocalPlayerData.Type.CRONUS_SERIES_BATTLE, false);
        return;
    }

    public void ShowRepeatBattleReward()
    {
        int iVar2;
        UIManager this_00;
        UI_Popup_Result_Repeat this_01;

        if ((this.BHDLHGANHID) != (false))
        {
            iVar2 = this.MFCAHDGJIBG.Count;
            if ((0) < (iVar2))
            {
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat) as UI_Popup_Result_Repeat;
                this_01.SetData(this.MFCAHDGJIBG, this.HAJEOANJKDA, this.JIILCIFAGGL, this.ONGODLFINME, this.LLMJCFCOMAD, this.BDADMCMONIA);
                return;
            }
        }
        return;
    }

    public void DiscountRepeatBattle()
    {
        this.CJAOMOJNGJO = (this.CJAOMOJNGJO) + (-(1));
        return;
    }

    public CronusRecordObj GetCronusRecordData(int IHPAGGKEFLD)
    {
        List<CronusRecordObj> this_02;

        this_02 = this.IBLLMDOKMKC;
        return this_02.Find((LGMPNDOONNL) => LGMPNDOONNL.mGrade == IHPAGGKEFLD);
    }

    public void DismantleRepeatReward_Equip(Action ACNMKHLKKMF)
    {
        bool bVar1;
        int iVar2;
        List<int> pLVar3;
        UserInfo this_01;
        NetworkManager this_02;
        HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;
        int OIBALPNOHPD;
        List<RepeatReward> AFHDMBEDCCC;
        int index;
        EquipmentObj GStack_138;
        EquipmentObj GStack_a8;

        AFHDMBEDCCC = this.MFCAHDGJIBG;
        pLVar3 = UIUtilityClass.GetUids_RepeatReward(GameDefine.eREPEAT_EQUIP.DISMANTLE, AFHDMBEDCCC);
        index = 0;
        OIBALPNOHPD = 0;
        while (true)
        {
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_01 = UserInfo.Instance;
            iVar2 = pLVar3[index];
            GStack_a8 = this_01.GetEquip(iVar2);
            var auStack_f0 = GStack_a8;
            GStack_138 = auStack_f0;
            iVar2 = UIUtilityClass.GetEquipDismantlePrice(GStack_138);
            OIBALPNOHPD = (iVar2) + (OIBALPNOHPD);
            index = (index) + (1);
        }
        bVar1 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
        if (bVar1)
        {
            this_02 = NetworkManager.Instance;
            BMNGCPCMGPJ = new(pLVar3);
            this_02.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                bool bVar2;
                int iVar3;
                List<object> this_00;
                Dictionary<string, object> GDCDAPAAKAG;
                ItemObj EFIHBIMFICB;
                UserInfo pUVar4;
                List<object> MGJDLBKDBCA;
                object this_01;
                List<int> this_03;
                List<RepeatReward> pLVar5;
                int iVar6;

                bVar2 = KPKFOPLHEJN.ContainsKey("reward_item");
                if (bVar2)
                {
                    this_00 = KPKFOPLHEJN["reward_item"] as List<object>;
                    if ((this_00) != (null) && this_00.Count > 0)
                    {
                        iVar6 = 0;
                        do
                        {
                            GDCDAPAAKAG = this_00[iVar6] as Dictionary<string, object>;
                            EFIHBIMFICB = ServerObjectParser.ParseItemObj(GDCDAPAAKAG);
                            pUVar4 = UserInfo.Instance;
                            pUVar4.UpdateItem(EFIHBIMFICB);
                            iVar6 = (iVar6) + (1);
                            iVar3 = this_00.Count;
                        } while ((iVar6) < (iVar3));
                    }
                }
                bVar2 = KPKFOPLHEJN.ContainsKey("equipment_list");
                if (bVar2)
                {
                    MGJDLBKDBCA = KPKFOPLHEJN["equipment_list"] as List<object>;
                    if ((MGJDLBKDBCA) != (null))
                    {
                        pUVar4 = UserInfo.Instance;
                        pUVar4.UpdateEquipmentList(MGJDLBKDBCA);
                    }
                }
                iVar6 = 0;
                do
                {
                    pLVar5 = this.MFCAHDGJIBG;
                    iVar3 = pLVar5.Count;
                    if ((iVar3) <= (iVar6))
                    {
                        if ((ACNMKHLKKMF) != (null))
                        {
                            ACNMKHLKKMF.Invoke();
                        }
                        return;
                    }
                    pLVar5 = this.MFCAHDGJIBG;
                    var auStack_80 = pLVar5[iVar6];
                    if ((auStack_80.mRewardItemObj.mItemType) == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pLVar5 = this.MFCAHDGJIBG;
                        auStack_80 = pLVar5[iVar6];
                        if ((auStack_80.mState) == (0))
                        {
                            this_03 = pLVar3;
                            bVar2 = this_03.Exists((LGMPNDOONNL) =>
                            {
                                List<RepeatReward> this_00;
                                RewardItemObj.Item GStack_188;
                                RepeatReward GStack_50;

                                this_00 = this.MFCAHDGJIBG;
                                GStack_50 = this_00[iVar6];
                                GStack_188 = GStack_50.mRewardItemObj.mReward_item_obj_list[0];
                                return (GStack_188.mEquipObj.mUID) == (LGMPNDOONNL);
                            });
                            if (bVar2)
                            {
                                pLVar5 = this.MFCAHDGJIBG;
                                var auStack_c0 = pLVar5[iVar6];
                                pLVar5 = this.MFCAHDGJIBG;
                                auStack_80 = auStack_c0;
                                auStack_80.mState = RepeatReward.eSTATE.DISMANTLED;
                                pLVar5[iVar6] = auStack_80;
                            }
                        }
                    }
                    iVar6 = (iVar6) + (1);
                } while (true);
            }, true);
        }
        else if (ACNMKHLKKMF != null)
        {
            ACNMKHLKKMF.Invoke();
        }
        return;
    }

    public SaveData_RepeatOption_Equip LoadRepeatOption_Equip(eREPEAT_EQUIP DJGCFHHJPLL)
    {
        bool bVar1;
        string value;
        LocalPlayerData.Type OMFLOJFMKNO;

        OMFLOJFMKNO = LocalPlayerData.Type.REPEAT_BATTLE_OPTION_EQUIP_SELL;
        if ((DJGCFHHJPLL) == (eREPEAT_EQUIP.DISMANTLE))
        {
            OMFLOJFMKNO = LocalPlayerData.Type.REPEAT_BATTLE_OPTION_EQUIP_DISMANTLE;
        }
        value = LocalPlayerData.GetString(OMFLOJFMKNO);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            return new()
            {
                mGrades = new(),
                mOptions = new(),
                mQualities = new(),
                mSets = new(),
                mTypes = new()
            };
        }
        return JsonUtility.FromJson<SaveData_RepeatOption_Equip>(value);
    }

    public void SellRepeatReward_Equip(Action ACNMKHLKKMF)
    {
        List<int> pLVar1;
        NetworkManager this_01;
        HttpData_SellEquipment BMNGCPCMGPJ;
        List<RepeatReward> AFHDMBEDCCC;

        var onFinish = ACNMKHLKKMF;
        AFHDMBEDCCC = this.MFCAHDGJIBG;
        pLVar1 = UIUtilityClass.GetUids_RepeatReward(GameDefine.eREPEAT_EQUIP.SELL, AFHDMBEDCCC);
        var uids = pLVar1;
        this_01 = NetworkManager.Instance;
        pLVar1 = uids;
        BMNGCPCMGPJ = new(pLVar1);
        this_01.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
        {
            bool bVar2;
            int iVar3;
            List<object> MGJDLBKDBCA;
            UserInfo this_00;
            List<int> this_03;
            List<RepeatReward> pLVar4;
            int iVar5;

            MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
            if ((MGJDLBKDBCA) != (null))
            {
                this_00 = UserInfo.Instance;
                this_00.UpdateEquipmentList(MGJDLBKDBCA);
            }
            iVar5 = 0;
            do
            {
                pLVar4 = MFCAHDGJIBG;
                iVar3 = pLVar4.Count;
                if ((iVar3) <= (iVar5))
                {
                    if ((onFinish) != (null))
                    {
                        onFinish.Invoke();
                    }
                    return;
                }
                pLVar4 = this.MFCAHDGJIBG;
                var auStack_80 = pLVar4[iVar5];
                if ((auStack_80.mRewardItemObj.mItemType) == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pLVar4 = this.MFCAHDGJIBG;
                    auStack_80 = pLVar4[iVar5];
                    if ((auStack_80.mState) == (0))
                    {
                        this_03 = uids;
                        bVar2 = this_03.Exists((LGMPNDOONNL) =>
                        {
                            List<RepeatReward> this_00;
                            RewardItemObj.Item GStack_188;
                            RepeatReward GStack_50;

                            this_00 = this.MFCAHDGJIBG;
                            GStack_50 = this_00[iVar5];
                            GStack_188 = GStack_50.mRewardItemObj.mReward_item_obj_list[0];
                            return (GStack_188.mEquipObj.mUID) == (LGMPNDOONNL);
                        });
                        if (bVar2)
                        {
                            pLVar4 = this.MFCAHDGJIBG;
                            var auStack_c0 = pLVar4[iVar5];
                            pLVar4 = this.MFCAHDGJIBG;
                            auStack_80 = auStack_c0;
                            auStack_80.mState = RepeatReward.eSTATE.SOLD;
                            pLVar4[iVar5] = auStack_80;
                        }
                    }
                }
                iVar5 = (iVar5) + (1);
            } while (true);
        }, true);
        return;
    }

    public void CheckLobbyShopPopup(Action BODIMOANDDD)
    {
        int IFCJKGHCNEB;
        int HMJOONAPIGI;
        bool bVar2;
        TableManager pTVar3;
        UserInfo this_01;
        bool uVar6;
        UIManager this_02;
        UI_Limitedgoods this_03;
        GameTableDataStr GVar9;

        var afterAction = BODIMOANDDD;
        pTVar3 = TableManager.Instance;
        GVar9 = pTVar3.GetGameInfo(0xc35ca, 0);
        this_01 = UserInfo.Instance;
        var auStack_138 = this_01.UserInfoObj;
        if ((GVar9.mValue01) <= (auStack_138.mLevel))
        {
            pTVar3 = TableManager.Instance;
            bVar2 = pTVar3.IsBlockedFunctionControl("Disable_Lobbygoods_Popup");
            if ((!(bVar2)) && ((this._PDMKPNLNOPO_k__BackingField) == (false)))
            {
                this._PDMKPNLNOPO_k__BackingField = true;
                pTVar3 = TableManager.Instance;
                var auStack_138_1 = pTVar3.GetLobbygoods();
                var lStack_70 = auStack_138_1;
                uVar6 = lStack_70.Equals(new DisplayProductStr());
                if (!uVar6)
                {
                    this_02 = UIManager.Instance;
                    this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods) as UI_Limitedgoods;
                    HMJOONAPIGI = lStack_70.mType;
                    IFCJKGHCNEB = lStack_70.mId;
                    this_03.Set(HMJOONAPIGI, IFCJKGHCNEB, true, () =>
                    {
                        if ((afterAction) != (null))
                        {
                            afterAction.Invoke();
                            return;
                        }
                        return;
                    });
                    return;
                }
            }
            if ((afterAction) != (null))
            {
                afterAction.Invoke();
            }
        }
        return;
    }

    public bool IsValidChapter(ChapterIndex GKMBPABFCML, ComplexType LNIJFEPBLEF)
    {
        bool bVar1;
        TableManager pTVar2;
        bool uVar3;
        StageStr GStack_1d0;

        pTVar2 = TableManager.Instance;
        if ((pTVar2) != (null))
        {
            var GStack_1d0_1 = pTVar2.GetChapter(GameDefine.ChapterType.NormalBattle, GKMBPABFCML, LNIJFEPBLEF);
            var GStack_d8_1 = GStack_1d0_1;
            uVar3 = Inlined.FUN_01a25100(GStack_d8_1);
            if (uVar3)
            {
                pTVar2 = TableManager.Instance;
                GStack_1d0 = pTVar2.GetStage(GStack_d8_1.mID, GameDefine.StageIndex.Stage1);
                if ((0) < (GStack_1d0.mID))
                {
                    bVar1 = this.IsClearedStage(GStack_1d0.mOpen_condition, false);
                    return bVar1;
                }
            }
            return false;
        }
        return false;
    }

    public bool IsAllClear(ChapterIndex GKMBPABFCML, ComplexType LNIJFEPBLEF)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        List<StageStr> this_00;
        int index;
        StageStr GStack_138;

        pTVar3 = TableManager.Instance;
        var GStack_138_1 = pTVar3.GetChapter(GameDefine.ChapterType.NormalBattle, GKMBPABFCML, LNIJFEPBLEF);
        iVar2 = GStack_138_1.mID;
        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetStageList(iVar2);
        index = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return true;
            }
            GStack_138 = this_00[index];
            bVar1 = this.IsClearedStage(GStack_138.mID, false);
            index = (index) + (1);
        } while (bVar1);
        return false;
    }

    public String GetDungeonOpenConditionString(ChapterIndex GKMBPABFCML, ComplexType LNIJFEPBLEF)
    {
        TableManager pTVar1;
        bool uVar2;
        string pSVar3;
        string ppSVar4;
        ChapterStr GStack_248;
        ChapterStr GStack_150;
        ChapterStr GStack_c8;

        pTVar1 = TableManager.Instance;
        GStack_248 = pTVar1.GetChapter(GameDefine.ChapterType.NormalBattle, GKMBPABFCML, LNIJFEPBLEF);
        GStack_c8 = GStack_248;
        uVar2 = Inlined.FUN_01a25100(GStack_c8);
        if (!uVar2)
        {
            return string.Empty;
        }
        pTVar1 = TableManager.Instance;
        var GStack_248_1 = pTVar1.GetStage(GStack_c8.mID, GameDefine.StageIndex.Stage1);
        if ((GStack_248_1.mID) < (1))
        {
            return string.Empty;
        }
        pTVar1 = TableManager.Instance;
        GStack_248_1 = pTVar1.GetStage_1(GStack_248_1.mOpen_condition);
        if ((GStack_248_1.mID) < (1))
        {
            return string.Empty;
        }
        pTVar1 = TableManager.Instance;
        GStack_248 = pTVar1.GetChapter_1(GStack_248_1.mChapter_id);
        GStack_150 = GStack_248;
        uVar2 = Inlined.FUN_01a25100(GStack_150);
        if (!uVar2)
        {
            return string.Empty;
        }
        if ((GStack_150.mGrade) == ComplexType.HELL)
        {
            pTVar1 = TableManager.Instance;
            ppSVar4 = "selectstage_0003";
        }
        else if (GStack_150.mGrade == ComplexType.HARD)
        {
            pTVar1 = TableManager.Instance;
            ppSVar4 = "selectstage_0002";
        }
        else
        {
            pSVar3 = string.Empty;
            if ((GStack_150.mGrade) != ComplexType.NORMAL)
            {
                pSVar3 = UtilityClass.StrFormat("{0} {1}", pSVar3, GStack_248_1.mStage_NameStr);
                return pSVar3;
            }
            pTVar1 = TableManager.Instance;
            ppSVar4 = "selectstage_0001";
        }
        pSVar3 = pTVar1.GetDescription(ppSVar4);
        pSVar3 = UtilityClass.StrFormat("{0} {1}", pSVar3, GStack_248_1.mStage_NameStr);
        return pSVar3;
    }

    public bool IsAcquire_ChapterReward(int AHIJGPBNMEM, int PHNHGONHABC)
    {
        int iVar1;
        List<DungeonChapterStarRewardObj> this_02;

        var chapter_id = AHIJGPBNMEM;
        var rank_count = PHNHGONHABC;
        this_02 = this.JBJJOFCIJDD;
        iVar1 = this_02.FindIndex((LBMMGPPOFME) =>
        {
            bool bVar1;
            bool uVar2;

            var iStack_28 = LBMMGPPOFME;
            uVar2 = Inlined.FUN_024e61bc(iStack_28.mChapterID, chapter_id);
            if (!uVar2)
            {
                bVar1 = false;
            }
            else
            {
                bVar1 = Inlined.FUN_024e61bc(iStack_28.mRankCount, rank_count);
            }
            return bVar1;
        });
        return (iVar1) != (-(1));
    }

    public void AddChapterReward(DungeonChapterStarRewardObj FBACEKGDGIF)
    {
        bool bVar1;
        bVar1 = this.JBJJOFCIJDD.Contains(FBACEKGDGIF);
        if (bVar1)
        {
            return;
        }
        this.JBJJOFCIJDD.Add(FBACEKGDGIF);
        return;
    }

    public bool IsAcquire_ChapterSRank(ComplexType LNIJFEPBLEF)
    {
        bool bVar1;
        bVar1 = this.PPDJLPHGPFD.Contains(LNIJFEPBLEF);
        return bVar1;
    }

    public void SaveLobbygoodsNewInfo(DisplayProductStr DLKOOCMHEEP)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        string pSVar4;
        char[] separator;
        string[] array;
        string value;
        int iStack_3c;
        int iStack_38;
        int iStack_34;

        iVar1 = DLKOOCMHEEP.mNewIconId;
        if (((0) < (DLKOOCMHEEP.mId)) && ((0) < (iVar1)))
        {
            iStack_34 = iVar1;
            pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.EXPIRED_SHOP_NEW_ID);
            bVar2 = pSVar4.Equals(String.Empty);
            if (bVar2)
            {
                iStack_3c = iVar1;
                pSVar4 = UtilityClass.StrFormat("{0}", iStack_3c);
            }
            else
            {
                separator = new char[1];
                separator[0] = ',';
                array = pSVar4.Split(separator);
                value = Inlined.FUN_024e61d4(iStack_34);
                iVar3 = Array.IndexOf(array, value);
                // as far as i can tell the more complicated math here was checking for -1, probably?
                if (iVar3 == -1)
                {
                    return;
                }
                iStack_38 = iStack_34;
                pSVar4 = UtilityClass.StrFormat("{0},{1}", pSVar4, iStack_38);
            }
            LocalPlayerData.SetData_2(LocalPlayerData.Type.EXPIRED_SHOP_NEW_ID, pSVar4);
        }
        return;
    }

    public void StartRepeatBattle()
    {
        bool bVar1;
        SaveData_RepeatOption pGVar5;
        TableManager pTVar7;
        UserInfo pUVar8;
        Count GVar9;
        List<Count> pLVar11;
        DungeonLimitTalbeStr GVar12;
        int iVar10_00;

        this.InitRepeatBattle();
        var iVar10 = this.ENAGKEIJEAF.mType;
        if (((iVar10) == ChapterType.Event) || ((iVar10) == ChapterType.Awaken_Material))
        {
            var GStack_50 = this.LoadRepeatOption();
            var uVar4 = GStack_50.Equals(new SaveData_RepeatOption());
            pLVar11 = GStack_50.mCount;
            if (!uVar4 && ((pLVar11) != (null)))
            {
                bVar1 = pLVar11.Exists((Count LGMPNDOONNL) =>
                {
                    return (this.ENAGKEIJEAF.mType) == (LGMPNDOONNL.mChapterType);
                });
                if (bVar1)
                {
                    pTVar7 = TableManager.Instance;
                    GVar12 = pTVar7.GetDungeonLimitTable(this.ENAGKEIJEAF.mDungeonLimitId);
                    pUVar8 = UserInfo.Instance;
                    var auStack_78 = pUVar8.GetDungeonEnterLimitObj(GVar12.id);
                    iVar10_00 = auStack_78.mLimitCount;
                    pLVar11 = GStack_50.mCount;
                    GVar9 = pLVar11.Find((Count LGMPNDOONNL) =>
                    {
                        return (this.ENAGKEIJEAF.mType) == (LGMPNDOONNL.mChapterType);
                    });
                    if ((GVar9.mValue) <= (iVar10_00))
                    {
                        iVar10_00 = GVar9.mValue;
                    }
                    this.CJAOMOJNGJO = iVar10_00;
                    this.LPLEICMMPAK = iVar10_00;
                    LocalPlayerData.SetData_1(LocalPlayerData.Type.REPEAT_BATTLE, true);
                    this.BHDLHGANHID = true;
                    return;
                }
            }
            pTVar7 = TableManager.Instance;
            GVar12 = pTVar7.GetDungeonLimitTable(this.ENAGKEIJEAF.mDungeonLimitId);
            pUVar8 = UserInfo.Instance;
            var auStack_78_00 = pUVar8.GetDungeonEnterLimitObj(GVar12.id);
            iVar10_00 = auStack_78_00.mLimitCount;
        }
        else
        {
            var GStack_60 = this.LoadRepeatOption();
            var uVar4 = GStack_60.Equals(new SaveData_RepeatOption());
            pLVar11 = GStack_60.mCount;
            if (!uVar4 && ((pLVar11) != (null)))
            {
                bVar1 = pLVar11.Exists((Count LGMPNDOONNL) =>
                {
                    return (this.ENAGKEIJEAF.mType) == (LGMPNDOONNL.mChapterType);
                });
                if (bVar1)
                {
                    pLVar11 = GStack_60.mCount;
                    GVar9 = pLVar11.Find((Count LGMPNDOONNL) =>
                    {
                        return (this.ENAGKEIJEAF.mType) == (LGMPNDOONNL.mChapterType);
                    });
                    iVar10_00 = GVar9.mValue;
                    this.CJAOMOJNGJO = iVar10_00;
                    this.LPLEICMMPAK = iVar10_00;
                    LocalPlayerData.SetData_1(LocalPlayerData.Type.REPEAT_BATTLE, true);
                    this.BHDLHGANHID = true;
                    return;
                }
            }
            iVar10_00 = this.ENAGKEIJEAF.mBattle_repeat;
        }
        this.CJAOMOJNGJO = iVar10_00;
        this.LPLEICMMPAK = iVar10_00;
        LocalPlayerData.SetData_1(LocalPlayerData.Type.REPEAT_BATTLE, true);
        this.BHDLHGANHID = true;
        return;
    }

    public void TurnOffRepeatBattle()
    {
        LocalPlayerData.SetData_1(LocalPlayerData.Type.REPEAT_BATTLE, false);
        return;
    }

    public List<BattleRank> GetClearedStageRankList()
    {
        List<BattleRank> this_00;
        DungeonStageObj auStack_180;

        this_00 = new();
        var auStack_148 = this.EEPHANMAIAA.GetEnumerator();
        var auStack_a8 = auStack_148;
        while (true)
        {
            do
            {
                var uVar1 = auStack_a8.MoveNext();
                if (!uVar1)
                {
                    auStack_a8.Dispose();
                    return this_00;
                }
                var auStack_148_1 = auStack_a8.Current;
                var pDStack_f0 = auStack_148_1;
                auStack_180 = pDStack_f0.Value;
            } while (auStack_180.mRank == BattleRank.None || auStack_180.mRank == BattleRank.MAX);
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(auStack_180.mRank);
        }
        return this_00;
    }

    public void AddNewBadgeTableIDList(int JHAMIPOKBNJ)
    {
        bool bVar1;
        string pSVar2;
        object IBCMBJBAJOD;
        int iStack_24;

        iStack_24 = JHAMIPOKBNJ;
        pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
        if ((pSVar2) != (null))
        {
            bVar1 = pSVar2.Equals(String.Empty);
            if (bVar1)
            {
                pSVar2 = Inlined.FUN_024e61d4(iStack_24);
            }
            else
            {
                pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
                IBCMBJBAJOD = Inlined.FUN_024e61d4(iStack_24);
                pSVar2 = UtilityClass.StrFormat("{0},{1}", pSVar2, IBCMBJBAJOD);
            }
            LocalPlayerData.SetData_2(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST, pSVar2);
            return;
        }
    }

    public bool CheckLimitedGoodsDaily()
    {
        bool bVar2;
        int uVar3;
        UserInfo pUVar4;
        UIManager pUVar5;
        BaseSubUI x;
        TableManager pTVar6;
        List<DisplayProductStr> this_00;
        UI_Limitedgoods this_01;
        int HMJOONAPIGI;
        GameTableDataStr GVar8;
        UserInfoObj GStack_128;

        pUVar4 = UserInfo.Instance;
        bVar2 = pUVar4.IsDoingVisit();
        if (!(bVar2))
        {
            pUVar5 = UIManager.Instance;
            x = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Community);
            bVar2 = x != null;
            if (!(bVar2))
            {
                pTVar6 = TableManager.Instance;
                this_00 = pTVar6.GetDailyProductList();
                uVar3 = this_00.Count;
                if ((0) < (uVar3))
                {
                    uVar3 = this.GetLimitedGoodsDaily(this_00);
                    this.SaveLimitedGoodsDailyOpenInfo(this_00);
                    if ((0) < (uVar3))
                    {
                        pUVar4 = UserInfo.Instance;
                        GStack_128 = pUVar4.UserInfoObj;
                        pTVar6 = TableManager.Instance;
                        GVar8 = pTVar6.GetGameInfo(0xc35c9, 0);
                        HMJOONAPIGI = 0x14;
                        if ((GVar8.mValue01) < (GStack_128.mLevel))
                        {
                            HMJOONAPIGI = 0x15;
                        }
                        pUVar5 = UIManager.Instance;
                        this_01 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods) as UI_Limitedgoods;
                        this_01.SetDaily(HMJOONAPIGI, uVar3, null);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public void SaveLimitedGoodsDailyOpenInfo(List<DisplayProductStr> GKMEFHBPPKM)
    {
        bool bVar1;
        int iVar2;
        int index;
        string this_00;
        int iStack_84;
        DisplayProductStr GStack_80;

        index = 0;
        this_00 = String.Empty;
        while (true)
        {
            iVar2 = GKMEFHBPPKM.Count;
            if ((iVar2) <= (index))
            {
                LocalPlayerData.SetData_2(LocalPlayerData.Type.LIMITEDGOODS_DAILY_OPEN_ID, this_00);
                return;
            }
            bVar1 = this_00.Equals(string.Empty);
            if ((GKMEFHBPPKM) == (null))
            {
                break;
            }
            if (bVar1)
            {
                GStack_80 = GKMEFHBPPKM[index];
                iStack_84 = GStack_80.mId;
                this_00 = UtilityClass.StrFormat("{0}", iStack_84);
            }
            else
            {
                GStack_80 = GKMEFHBPPKM[index];
                iStack_84 = GStack_80.mId;
                this_00 = UtilityClass.StrFormat_1("{0},{1}", this_00, iStack_84);
            }
            index = (index) + (1);
        }
    }

    public int GetLimitedGoodsDaily(List<DisplayProductStr> GKMEFHBPPKM)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        string pSVar4;
        char[] separator;
        string[] pSVar6;
        int iVar7;
        int index;
        int index_00;
        uint uVar8;
        DisplayProductStr GStack_c0;
        DisplayProductStr GStack_a0;

        pSVar4 = LocalPlayerData.GetString(LocalPlayerData.Type.LIMITEDGOODS_DAILY_OPEN_ID);
        separator = new char[1];
        separator[0] = ',';
        pSVar6 = pSVar4.Split(separator);
        index_00 = 0;
        index = -(1);
        do
        {
            iVar3 = GKMEFHBPPKM.Count;
            if ((iVar3) <= (index_00))
            {
                if ((index) < (0))
                {
                    GStack_a0.mId = 0;
                }
                else
                {
                    GStack_a0 = GKMEFHBPPKM[index];
                }
                return GStack_a0.mId;
            }
            GStack_a0 = GKMEFHBPPKM[index_00];
            var uStack_80 = GStack_a0;
            pSVar4 = Inlined.FUN_024e61d4(uStack_80.mId);
            uVar8 = 0;
            do
            {
                if ((pSVar6.Length) <= (uVar8))
                {
                    iVar7 = index_00;
                    if ((-(1)) < (index))
                    {
                        GStack_a0 = GKMEFHBPPKM[index];
                        iVar1 = GStack_a0.mOrder;
                        GStack_c0 = GKMEFHBPPKM[index_00];
                        if ((iVar1) <= (GStack_c0.mOrder))
                        {
                            iVar7 = index;
                        }
                    }
                    break;
                }
                bVar2 = pSVar6[uVar8].Equals(pSVar4);
                uVar8 = (uVar8) + (1);
                iVar7 = index;
            } while (!(bVar2));
            index_00 = (index_00) + (1);
            index = iVar7;
        } while (true);
    }

    public void SendPurchase(ShopStr PHCIOFDAIAM, Action CLMJEMIFADL)
    {
        EGAME_GOODS_TYPE GVar1;
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        EquipmentCostumeStr[] pGVar5;
        NetworkManager this_01;
        HttpData_ShopBuy this_02;
        CommonMessageBox this_04;
        TableManager this_05;
        string NIALLLEJJJA;
        string AACDGMKJPIM;
        double dVar7;

        var auStack_150 = PHCIOFDAIAM;
        var info = auStack_150;
        var callback = CLMJEMIFADL;
        GVar1 = (EGAME_GOODS_TYPE)info.mPriceId;
        if ((GVar1) != (EGAME_GOODS_TYPE.NONE))
        {
            dVar7 = info.mPriceValue;
            bVar2 = UIUtilityClass.IsEnoughGoods(GVar1, (int)dVar7);
            if (!(bVar2))
            {
                GVar1 = (EGAME_GOODS_TYPE)info.mPriceId;
                UIUtilityClass.ShowNotEnoughGoodsPopup(GVar1, null, null);
                return;
            }
        }
        if ((info.mShopTabTmp) != (0x15))
        {
            pUVar4 = UserInfo.Instance;
            pGVar5 = pUVar4.GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU.ALL, new());
            pUVar4 = UserInfo.Instance;
            iVar3 = pUVar4.GetMaxCostumeCount();
            if ((iVar3) <= (pGVar5.Length))
            {
                this_04 = CommonMessageBox.Instance;
                this_05 = TableManager.Instance;
                NIALLLEJJJA = this_05.GetDescription("shop0084");
                AACDGMKJPIM = String.Empty;
                if ((this_04) != (null))
                {
                    this_04.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
                    {
                        UIManager this_00;
                        UI_Costume_Char_Popup this_01;
                        UPSceneManager this_02;

                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = UIManager.Instance;
                        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup) as UI_Costume_Char_Popup;
                        this_01.ClickClose();
                        this_02 = UPSceneManager.Instance;
                        this_02.BeginFade(() =>
                        {
                            ActionPack HOEKIKJFBFP;
                            bool bVar1;
                            TableManager this_00;
                            UPSceneManager this_01;

                            this_00 = TableManager.Instance;
                            bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                            if (bVar1)
                            {
                                ToMove.Excute(Goto.Type.Char, false, 0, 0);
                            }
                            else
                            {
                                var uStack_30 = new ActionPack();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 2);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            this_01 = UPSceneManager.Instance;
                            this_01.LoadSceneLobbyOther("Lobby", null);
                            return;
                        }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                        return;
                    });
                    return;
                }
            }
        }
        this_01 = NetworkManager.Instance;
        iVar3 = info.mId;
        this_02 = new(iVar3);
        if ((this_01) != (null))
        {
            this_01.SendPacket<HttpData_ShopBuy>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
            {
                bool bVar3;
                int iVar4;
                List<object> this_00;
                Dictionary<string, object> GDCDAPAAKAG;
                Dictionary<string, object> pDVar5;
                object value;
                UserInfo pUVar6;
                CommonMessageBox this_01;
                TableManager this_02;
                string NIALLLEJJJA;
                List<RewardItemObj.Item> this_03;
                int index;
                RewardItemObj GVar7;

                bVar3 = KPKFOPLHEJN.ContainsKey("reward_item_list");
                if (bVar3)
                {
                    this_00 = KPKFOPLHEJN["reward_item_list"] as List<object>;
                    if ((this_00) != (null) && 0 < this_00.Count)
                    {
                        index = 0;
                        do
                        {
                            GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                            GVar7 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                            this_03 = GVar7.mReward_item_obj_list;
                            switch (GVar7.mItemType)
                            {
                                case EGAME_GOODS_TYPE.CHAR:
                                    pUVar6 = UserInfo.Instance;
                                    var auStack_198 = this_03[0];
                                    var uStack_2a0 = auStack_198;
                                    var GStack_360 = uStack_2a0.mCharObj;
                                    pUVar6.AddNewChar(GStack_360);
                                    break;
                                case EGAME_GOODS_TYPE.ITEM:
                                    pUVar6 = UserInfo.Instance;
                                    auStack_198 = this_03[0];
                                    pUVar6.AddItemObj(auStack_198.mItemObj);
                                    break;
                                case EGAME_GOODS_TYPE.EQUIPMENT:
                                    pUVar6 = UserInfo.Instance;
                                    auStack_198 = this_03[0];
                                    var GStack_1e0 = auStack_198.mEquipObj;
                                    pUVar6.AddNewEquip(GStack_1e0);
                                    break;
                                case EGAME_GOODS_TYPE.COSTUME:
                                    pUVar6 = UserInfo.Instance;
                                    auStack_198 = this_03[0];
                                    var auStack_390 = auStack_198.mCostumeObj;
                                    pUVar6.AddNewCostume(auStack_390);
                                    break;
                                case EGAME_GOODS_TYPE.LOBBY_BG:
                                    pDVar5 = this_00[index] as Dictionary<string, object>;
                                    bVar3 = pDVar5.ContainsKey("item_id");
                                    if (bVar3)
                                    {
                                        pUVar6 = UserInfo.Instance;
                                        pDVar5 = this_00[index] as Dictionary<string, object>;
                                        value = pDVar5["item_id"];
                                        iVar4 = Convert.ToInt32(value);
                                        pUVar6.AddLobbyBGItemObj(iVar4);
                                    }
                                    break;
                            }
                            index = (index) + (1);
                            iVar4 = this_00.Count;
                        } while ((index) < (iVar4));
                    }
                }
                pUVar6 = UserInfo.Instance;
                pUVar6.SetShopObjList(KPKFOPLHEJN);
                if ((info.mReceiveMail) == (false))
                {
                    CommonMessageBox.Instance.ShowOk(TableManager.Instance.GetDescription("shop0023"), string.Empty, string.Empty, null);
                    callback.Invoke();
                    return;
                }
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("shop0024");
                this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                callback.Invoke();
                return;
            }, false);
            return;
        }
    }

    public bool IsEnableCronusSeriesBattleNext()
    {
        return (this.AEOIAPCHIHL) == (false);
    }

    public List<FriendCronusInfoObj> GetFriendCronusListByFloor(int NHOHPAGAILN)
    {
        List<FriendCronusInfoObj> pLVar1;
        
        var floor = NHOHPAGAILN;
        pLVar1 = this.mFriendCronusList;
        pLVar1 = pLVar1.FindAll((FriendCronusInfoObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mBestFloor) == (floor);
        });
        return pLVar1;
    }

    public UIAtlas GetCronusAtlas(CronustowerStr PHCIOFDAIAM)
    {
        UIAtlas pUVar2;
        string ppSVar3;

        if ((PHCIOFDAIAM.mUIType) == (1))
        {
            ppSVar3 = "UI/Atlas/atlas_cronous-02_A";
        }
        else
        {
            ppSVar3 = "UI/Atlas/atlas_cronous_A";
        }
        pUVar2 = UIUtilityClass.LoadAtlas(ppSVar3);
        return pUVar2;
    }

    public void SetCronusHiddenStageList(List<object> DPNPIHGNNHN)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        List<CronusHiddenStageObj> this_00;
        CronusHiddenStageObj GStack_a8;
        CronusHiddenStageObj GStack_80;

        this.mCronusHiddenStageList.Clear();
        index = 0;
        while (true)
        {
            iVar2 = DPNPIHGNNHN.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            GDCDAPAAKAG = DPNPIHGNNHN[index] as Dictionary<string, object>;
            if ((GDCDAPAAKAG) != (null))
            {
                this_00 = this.mCronusHiddenStageList;
                GStack_a8 = ServerObjectParser.ParseCronusHiddenStageObj(GDCDAPAAKAG);
                GStack_80 = GStack_a8;
                this_00.Add(GStack_80);
            }
            index = (index) + (1);
        }
        return;
    }

    public void SetCronusSeasonData(Dictionary<string, object> HHHAAPFAKPI)
    {
        var auStack_38 = ServerObjectParser.ParseCronusSeasonObj(HHHAAPFAKPI);
        this._EEPJCODBDKB_k__BackingField = auStack_38;
        return;
    }

    public void SetFriendCronusList(List<object> DPNPIHGNNHN)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        List<FriendCronusInfoObj> this_00;

        this.mFriendCronusList.Clear();
        index = 0;
        while (true)
        {
            iVar2 = DPNPIHGNNHN.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            GDCDAPAAKAG = DPNPIHGNNHN[index] as Dictionary<string, object>;
            this_00 = this.mFriendCronusList;
            var auStack_90 = ServerObjectParser.ParseFriendCronusInfoObj(GDCDAPAAKAG);
            var auStack_70 = auStack_90;
            this_00.Add(auStack_70);
            index = (index) + (1);
        }
        return;
    }

    public void SetCharacterRankList(List<object> DPNPIHGNNHN)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        List<CharacterRankObj> this_00;
        CharacterRankObj item;

        this.mCharacterRankList.Clear();
        index = 0;
        while (true)
        {
            iVar2 = DPNPIHGNNHN.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            GDCDAPAAKAG = DPNPIHGNNHN[index] as Dictionary<string, object>;
            if ((GDCDAPAAKAG) != (null))
            {
                this_00 = this.mCharacterRankList;
                item = ServerObjectParser.ParseCharacterRankObj(GDCDAPAAKAG);
                this_00.Add(item);
            }
            index = (index) + (1);
        }
        return;
    }

    public void SetCronusSeasonHiddenList(List<object> DPNPIHGNNHN)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        List<CronusSeasonHiddenObj> this_00;

        this.mCronusSeasonHiddenList.Clear();
        index = 0;
        while (true)
        {
            iVar2 = DPNPIHGNNHN.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            GDCDAPAAKAG = DPNPIHGNNHN[index] as Dictionary<string, object>;
            if ((GDCDAPAAKAG) != (null))
            {
                this_00 = this.mCronusSeasonHiddenList;
                var auStack_88 = ServerObjectParser.ParseCronusSeasonHiddenObj(GDCDAPAAKAG);
                var auStack_70 = auStack_88;
                this_00.Add(auStack_70);
            }
            index = (index) + (1);
        }
        return;
    }

    public void LoadShopBadgeInfo()
    {
        bool bVar1;
        int iVar2;
        string value;
        char[] separator;
        string[] pSVar4;
        List<int> this_02;
        int uVar5;

        this.CAACCIBPNKB.Clear();
        value = LocalPlayerData.GetString(LocalPlayerData.Type.SHOP_NEW_BADGE_LIST);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            separator = new Char[1];
            separator[0] = ',';
            pSVar4 = value.Split(separator);
            uVar5 = 0;
            while (true)
            {
                if ((pSVar4.Length) <= (uVar5))
                {
                    break;
                }
                bVar1 = string.IsNullOrEmpty(pSVar4[uVar5]);
                if (!(bVar1))
                {
                    iVar2 = int.Parse(pSVar4[uVar5]);
                    var shopId = iVar2;
                    this_02 = this.CAACCIBPNKB;
                    iVar2 = this_02.FindIndex((int LGMPNDOONNL) =>
                    {
                        return (shopId) == (LGMPNDOONNL);
                    });
                    if ((iVar2) < (0))
                    {
                        this.CAACCIBPNKB.Add(shopId);
                    }
                }
                uVar5 = (uVar5) + (1);
            }
        }
        return;
    }

    public bool IsEnableBestgoods(int ODDLAHCGPNB)
    {
        bool bVar1;
        string pSVar3;
        char[] separator;
        string[] pSVar5;
        int uVar8;
        DateTime DStack_48;
        DateTime DStack_40;
        int iStack_34;

        iStack_34 = ODDLAHCGPNB;
        pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.BESTGOODS_HIDE_INFO);
        if (((pSVar3) != (null)) && !string.IsNullOrEmpty(pSVar3))
        {
            separator = new Char[1];
            separator[0] = ',';
            pSVar5 = pSVar3.Split(separator);
            pSVar3 = pSVar5[0];
            DStack_40 = DateTime.Parse(pSVar3);
            DStack_48 = ServerTimeInfo.TempGetServerTime();
            var uStack_4c = DStack_48.Year;
            var uVar2 = DStack_40.Year;
            var uVar6 = Inlined.FUN_024e61bc(uStack_4c, uVar2);
            if (uVar6)
            {
                uStack_4c = DStack_48.Month;
                uVar2 = DStack_40.Month;
                uVar6 = Inlined.FUN_024e61bc(uStack_4c, uVar2);
                if (uVar6)
                {
                    uStack_4c = Inlined.FUN_013a57f8(DStack_48);
                    uVar2 = Inlined.FUN_013a57f8(DStack_40);
                    uVar6 = Inlined.FUN_024e61bc(uStack_4c, uVar2);
                    if (uVar6)
                    {
                        pSVar3 = Inlined.FUN_024e61d4(iStack_34);
                        var iVar7 = pSVar5.Length;
                        if ((iVar7) < (2))
                        {
                            return true;
                        }
                        uVar8 = 1;
                        do
                        {
                            bVar1 = pSVar5[uVar8].Equals(pSVar3);
                            if (bVar1)
                            {
                                return false;
                            }
                            iVar7 = pSVar5.Length;
                            uVar8 = (uVar8) + (1);
                        } while ((uVar8) < (iVar7));
                        return true;
                    }
                }
            }
            pSVar3 = String.Empty;
            LocalPlayerData.SetData_2(LocalPlayerData.Type.BESTGOODS_HIDE_INFO, pSVar3);
        }
        return true;
    }

    public void SetShopBadgeInfo(int EJKBEAJPKCJ)
    {
        int iVar1;
        List<int> this_02;
        
        var shopId = EJKBEAJPKCJ;
        this_02 = this.CAACCIBPNKB;
        iVar1 = this_02.FindIndex((int LGMPNDOONNL) =>
        {
            return (shopId) == (LGMPNDOONNL);
        });
        if ((-(1)) < (iVar1))
        {
            return;
        }
        this.CAACCIBPNKB.Add(shopId);
        this.SaveShopBadgeInfo();
        return;
    }

    public void SaveShopBadgeInfo()
    {
        int iVar1;
        int iVar2;
        string BCLIJBDDECA;
        string HHHAAPFAKPI;
        int index;
        int iStack_68;
        int iStack_64;
        int IBCMBJBAJOD;

        index = 0;
        HHHAAPFAKPI = string.Empty;
        while (true)
        {
            iVar2 = this.CAACCIBPNKB.Count;
            if ((iVar2) <= (index))
            {
                LocalPlayerData.SetData_2(LocalPlayerData.Type.SHOP_NEW_BADGE_LIST, HHHAAPFAKPI);
                return;
            }
            iVar2 = this.CAACCIBPNKB.Count;
            if ((this.CAACCIBPNKB) == (null))
            {
                break;
            }
            iVar1 = this.CAACCIBPNKB[index];
            if ((index) < ((iVar2) + (-(1))))
            {
                iStack_64 = iVar1;
                IBCMBJBAJOD = iStack_64;
                BCLIJBDDECA = "{0},{1},";
            }
            else
            {
                iStack_68 = iVar1;
                IBCMBJBAJOD = iStack_68;
                BCLIJBDDECA = "{0},{1}";
            }
            HHHAAPFAKPI = UtilityClass.StrFormat_1(BCLIJBDDECA, HHHAAPFAKPI, IBCMBJBAJOD);
            index = (index) + (1);
        }
    }

    public bool CheckLobbyShopNewBanner(DisplayProductStr DLKOOCMHEEP)
    {
        bool bVar1;
        string pSVar2;
        char[] separator;
        string[] pSVar4;
        int uVar5;
        int iStack_34;

        iStack_34 = DLKOOCMHEEP.mNewIconId;
        bVar1 = false;
        if (((0) < (DLKOOCMHEEP.mId)) && ((0) < (iStack_34)))
        {
            pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.EXPIRED_SHOP_NEW_ID);
            if (((pSVar2) == (null)) || pSVar2.Equals(string.Empty))
            {
                bVar1 = true;
            }
            else
            {
                separator = new Char[1];
                separator[0] = ',';
                pSVar4 = pSVar2.Split(separator);
                uVar5 = 0;
                do
                {
                    if ((pSVar4.Length) <= (uVar5))
                    {
                        return true;
                    }
                    pSVar2 = Inlined.FUN_024e61d4(iStack_34);
                    bVar1 = pSVar2.Equals(pSVar4[uVar5]);
                    uVar5 = (uVar5) + (1);
                } while (!(bVar1));
                bVar1 = false;
            }
        }
        return bVar1;
    }

    public bool IsShopNewBadge(int EJKBEAJPKCJ)
    {
        int iVar1;
        List<int> this_02;

        var shopId = EJKBEAJPKCJ;
        this_02 = this.CAACCIBPNKB;
        iVar1 = this_02.FindIndex((int LGMPNDOONNL) =>
        {
            return (shopId) == (LGMPNDOONNL);
        });
        return iVar1 >= 0;
    }

    public void SetHideBestgoods(int ODDLAHCGPNB)
    {
        bool bVar1;
        char[] separator;
        string[] pSVar4;
        string pSVar5;
        int iStack_48;
        DateTime DStack_40;
        DateTime DStack_38;

        var this_00 = LocalPlayerData.GetString(LocalPlayerData.Type.BESTGOODS_HIDE_INFO);
        bVar1 = this_00.Equals(String.Empty);
        if (!(bVar1))
        {
            separator = new Char[1];
            separator[0] = ',';
            pSVar4 = this_00.Split(separator);
            pSVar5 = pSVar4[0];
            DStack_38 = DateTime.Parse(pSVar5);
            DStack_40 = ServerTimeInfo.TempGetServerTime();
            var uStack_44 = DStack_40.Year;
            var uVar2 = DStack_38.Year;
            var this_01 = Inlined.FUN_024e61bc(uStack_44, uVar2);
            if (this_01)
            {
                uStack_44 = DStack_40.Month;
                uVar2 = DStack_38.Month;
                this_01 = Inlined.FUN_024e61bc(uStack_44, uVar2);
                if (this_01)
                {
                    uStack_44 = Inlined.FUN_013a57f8(DStack_40);
                    uVar2 = Inlined.FUN_013a57f8(DStack_38);
                    this_01 = Inlined.FUN_024e61bc(uStack_44, uVar2);
                    if (this_01)
                    {
                        iStack_48 = ODDLAHCGPNB;
                        pSVar5 = UtilityClass.StrFormat_1("{0},{1}", this_00, iStack_48);
                        LocalPlayerData.SetData_2(LocalPlayerData.Type.BESTGOODS_HIDE_INFO, pSVar5);
                        return;
                    }
                }
            }
        }
        this.SetFirstSaveBestgoods(ODDLAHCGPNB);
        return;
    }

    public void SetFirstSaveBestgoods(int ODDLAHCGPNB)
    {
        string HHHAAPFAKPI;
        int iStack_50;

        var DStack_38 = ServerTimeInfo.TempGetServerTime();
        var uStack_44 = DStack_38.Year;
        var uStack_48 = DStack_38.Month;
        var uStack_4c = Inlined.FUN_013a57f8(DStack_38);
        iStack_50 = ODDLAHCGPNB;
        HHHAAPFAKPI = UtilityClass.StrFormat_3("{0}-{1:00}-{2:00},{3}", uStack_44, uStack_48, uStack_4c, iStack_50);
        LocalPlayerData.SetData_2(LocalPlayerData.Type.BESTGOODS_HIDE_INFO, HHHAAPFAKPI);
        return;
    }

    public void SaveRepeatOption(SaveData_RepeatOption MDDAJLPGJNB)
    {
        bool bVar1;
        int iVar2;
        List<Count> pLVar3;
        Count item;
        string HHHAAPFAKPI;
        List<Count> this_04;
        int iVar4;
        SaveData_RepeatOption GVar6;

        this_04 = MDDAJLPGJNB.mCount;
        GVar6 = this.LoadRepeatOption();
        var count_prev = GVar6.mCount;
        if ((GVar6.mCount) == (null))
        {
            pLVar3 = new();
            count_prev = pLVar3;
        }
        iVar4 = 0;
        while (true)
        {
            var i = iVar4;
            pLVar3 = count_prev;
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (iVar4))
            {
                var pLStack_70_00 = MDDAJLPGJNB;
                pLStack_70_00.mCount = this_04;
                HHHAAPFAKPI = JsonUtility.ToJson(pLStack_70_00);
                LocalPlayerData.SetData_2(LocalPlayerData.Type.REPEAT_BATTLE_OPTION, HHHAAPFAKPI);
                return;
            }
            if ((this_04) == (null))
            {
                break;
            }
            bVar1 = this_04.Exists((Count LGMPNDOONNL) =>
            {
                Count GVar1;
                List<Count> this_00;

                this_00 = count_prev;
                GVar1 = this_00[i];
                return (LGMPNDOONNL.mChapterType) == (GVar1.mChapterType);
            });
            if (!(bVar1))
            {
                pLVar3 = count_prev;
                item = pLVar3[i];
                this_04.Add(item);
            }
            iVar4 = i + (1);
        }
    }

    public void SaveRepeatOption_Equip(SaveData_RepeatOption_Equip MDDAJLPGJNB)
    {
        LocalPlayerData.Type OMFLOJFMKNO;
        string HHHAAPFAKPI;

        if ((MDDAJLPGJNB.mState) == eREPEAT_EQUIP.SELL)
        {
            var uStack_50 = MDDAJLPGJNB;
            HHHAAPFAKPI = JsonUtility.ToJson(uStack_50);
            OMFLOJFMKNO = LocalPlayerData.Type.REPEAT_BATTLE_OPTION_EQUIP_SELL;
        }
        else
        {
            if ((MDDAJLPGJNB.mState) != eREPEAT_EQUIP.DISMANTLE)
            {
                return;
            }
            var uStack_50 = MDDAJLPGJNB;
            HHHAAPFAKPI = JsonUtility.ToJson(uStack_50);
            OMFLOJFMKNO = LocalPlayerData.Type.REPEAT_BATTLE_OPTION_EQUIP_DISMANTLE;
        }
        LocalPlayerData.SetData_2(OMFLOJFMKNO, HHHAAPFAKPI);
        return;
    }

    public bool IsEnablePvpSeriesBattleNext()
    {
        return (this.NLBALNPDNEG) == (false);
    }

    public void StartPvpSeriesBattle()
    {
        this.InitRepeatBattle();
        LocalPlayerData.SetData_1(LocalPlayerData.Type.PVP_SERIES_BATTLE, true);
        this.KLJONAEBOIA = true;
        this.NLBALNPDNEG = false;
        return;
    }

    public void TurnOffPvpSeriesBattle()
    {
        LocalPlayerData.SetData_1(LocalPlayerData.Type.PVP_SERIES_BATTLE, false);
        return;
    }

}