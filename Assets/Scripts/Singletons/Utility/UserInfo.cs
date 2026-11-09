using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using MiniJSON;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UI_Battle_Timebar;
using static UPResourceManager;

public class UserInfo : SingletonT<UserInfo>
{
    private Dictionary<int, GameDefine.EquipmentObj> NCKKMKJBGBI;
    private Dictionary<int, GameDefine.CharacterObj> LEKFEIDPLPI;
    private Dictionary<int, GameDefine.CharEquipmentObj> OLHDGPCJKNI;
    private Dictionary<int, GameDefine.EquipmentCostumeStr> CLEAKNGIEPO;
    private Dictionary<int, GameDefine.BattlePawnStatStr> LBDGDKCBKPH;
    private Dictionary<int, int> PBGIILNFMJF;
    private Dictionary<int, GameDefine.ItemObj> EKHHMPLDNCC;
    public GameDefine.UserInfoObj ALLJPPADCJC;
    private GameDefine.UserInfoObj BBAJDKOKOEO;
    private GameDefine.RealTimePvpBattleInfo AEKCMBMGJEF;
    private int KOCDBMKMPLI;
    private DeckInfo NMKJEBAPNAP;
    private List<long> IDGBDFKDMCJ;
    private List<GameDefine.MailBoxObj> LMEKNIJADLN;
    private int _ICMNGEJBDDB_k__BackingField;
    public int FriendReceiveCount;
    public int GuildRequestCount;
    public int GuildAttend;
    public int IsGuildBattleContributor;
    private int _NPEAKMDAGME_k__BackingField;
    private List<int> DFINMEBOOEG;
    private List<GameDefine.CharacterTableStr> NDGPINMENPF;
    private List<int> CCMJGNACLFE;
    private List<GameDefine.CharCollectionStoryObj> BBBHDIBLPGH;
    private Dictionary<int, long> FNOOCEBAHHM;
    private List<GameDefine.ShopObj> AICOJFDDNCJ;
    private GameDefine.MagicShopObj KLCMFFKHDKD;
    private List<GameDefine.MagicShopSlotObj> MOCPAIFOGBI;
    private List<GameDefine.LevelupPackageObj> HIFCJMMPCJB;
    private Dictionary<int, GameDefine.DungeonGoodsBuyLogObj> AMFHHGFKBLA;
    private Dictionary<int, GameDefine.DungeonEnterLimitLogObj> DJFMOIHOJAA;
    public int mCombinationTableID;
    public GameDefine.CombinationCharacterStr mCombinationCharacterStr;
    public List<int> mCombinationRewardList;
    public List<GameDefine.SpecialMissionLogObj> mSpecialMissionObjList;
    public List<GameDefine.UserBoosterObj> mUserBoosterObjList;
    public List<GameDefine.SpecialAttendanceRewardObj> mSpecialAttendanceObjList;
    private List<GameDefine.GmsHotTimeEventObj> IAHLOHJOPAJ;
    private Dictionary<int, List<int>> MAGPJIILIKG;
    public GameDefine.GuardianMissionInfo mGuardianMissionInfo;
    public int mSummonPoint;
    private int HCEIEJJFACO;
    private int NGIKHDCNKGB;
    public int mDimensionShiftTableID;
    public int mFiveStarSelectPoint;
    public int mLegendarySelectPoint;
    public List<GameDefine.LegendCombinationProbabilityObj> mLegendProbabilityObjList;
    public Dictionary<int, GameDefine.BackgroundObj> mDicBackgroundObjList;
    public int mExpeditionRewardCount;
    public List<GameDefine.ExpeditionObj> mExpeditionList;
    public ICheckContentsOpen mCheckContents;
    public int mDimensionShiftSelectCharacterID;
    public int mEventGoodsType;
    public GameDefine.LegendCombinationInfoObj mLegendCombinationInfoObj;
    private static AndroidJavaObject AODHIAJEIAP;
    public GameDefine.UserGoodsObj _JDNDEJEMJON_k__BackingField;
    private GameDefine.NexusObj _GEJLMHPBGFE_k__BackingField;
    private List<GameDefine.ObjectBuffObj> _OCIDOJCOLDE_k__BackingField;
    private GameDefine.FriendRepresentativeObj _JCMNDPAGFHA_k__BackingField;
    private GameDefine.GuildUserObj _LCKJGNHCJFK_k__BackingField;
    private GameDefine.GuildAttendanceObj _EADDCIFMHPB_k__BackingField;
    private List<List<GameDefine.BattleDeckObj>> _GMBBNBDKAAA_k__BackingField;
    private float _BMCHGMPFGOK_k__BackingField;
    private float _PHDMBFKJNNI_k__BackingField;
    private float _FHOCKGCPBMO_k__BackingField;
    private bool _EIDEIJACPPD_k__BackingField;
    public string _INJAOHBDPNM_k__BackingField;

    public struct SortEquipInfo
    {
        public bool mIsNew;
        public byte mSetType;
    }

    public RealTimePvpBattleInfo RealTimePvpBattleInfo
    {
        get => AEKCMBMGJEF;
    }

    public GameDefine.UserInfoObj UserInfoObj
    {
        get => this.ALLJPPADCJC;
    }

    public float Drag_Check_Gap
    {
        get => _BMCHGMPFGOK_k__BackingField;
        set => _BMCHGMPFGOK_k__BackingField = value;
    }

    public float Drag_Check_Tick
    {
        get => _PHDMBFKJNNI_k__BackingField;
        set => _PHDMBFKJNNI_k__BackingField = value;
    }

    public float Drag_Check_MoveAmount
    {
        get => _FHOCKGCPBMO_k__BackingField;
        set => _FHOCKGCPBMO_k__BackingField = value;
    }

    public GameDefine.UserGoodsObj Goods { get => _JDNDEJEMJON_k__BackingField; }
    public string mBG_SkinPatternStr { get => _INJAOHBDPNM_k__BackingField; }
    public GameDefine.NexusObj mNexusObj { get => _GEJLMHPBGFE_k__BackingField; }
    public GameDefine.UserInfoObj VisitUserInfoObj { get => BBAJDKOKOEO; }
    public GameDefine.FriendRepresentativeObj mFriendRepObj { get => _JCMNDPAGFHA_k__BackingField; set => _JCMNDPAGFHA_k__BackingField = value; }
    public GameDefine.GuildUserObj mGuildUserInfo { get => _LCKJGNHCJFK_k__BackingField; }
    public GameDefine.GuildAttendanceObj mGuildAttendanceObj { get => _EADDCIFMHPB_k__BackingField; }
    public List<ObjectBuffObj> mBuffObjs_Totem { get => _OCIDOJCOLDE_k__BackingField; }
    public int CollectionStoryRemainReward { get => _NPEAKMDAGME_k__BackingField; }
    public int NewMailCount { get => _ICMNGEJBDDB_k__BackingField; }
    public bool mIsGetMailBoxCharSlotOver { get => _EIDEIJACPPD_k__BackingField; set => _EIDEIJACPPD_k__BackingField = value; }
    public List<List<BattleDeckObj>> mDeckGroupList { get => _GMBBNBDKAAA_k__BackingField; set => _GMBBNBDKAAA_k__BackingField = value; }

    public void Init()
    {
        TableManager pTVar1;
        List<ObjectBuffObj> this_00;
        AndroidJavaObject this_01;
        AndroidJavaObject pAVar2;
        GameDefine.GameTableDataStr GVar9;

        this.KOCDBMKMPLI = 0;
        this._ICMNGEJBDDB_k__BackingField = 0;
        this.FriendReceiveCount = 0;
        this.GuildRequestCount = 0;
        this._NPEAKMDAGME_k__BackingField = 0;
        pTVar1 = TableManager.Instance;
        GVar9 = pTVar1.GetGameInfo(0xaae63, 0);
        this._PHDMBFKJNNI_k__BackingField = (GVar9.mValue01) * (0.1f);
        pTVar1 = TableManager.Instance;
        GVar9 = pTVar1.GetGameInfo(0xaae64, 0);
        this._FHOCKGCPBMO_k__BackingField = GVar9.mValue01;
        this.NCKKMKJBGBI.Clear();
        this.ClearCharDictInfo();
        this.OLHDGPCJKNI.Clear();
        this.EKHHMPLDNCC.Clear();
        this.IDGBDFKDMCJ.Clear();
        this.LMEKNIJADLN.Clear();
        this.DFINMEBOOEG.Clear();
        this.NDGPINMENPF.Clear();
        this.CCMJGNACLFE.Clear();
        this.BBBHDIBLPGH.Clear();
        this.FNOOCEBAHHM.Clear();
        this.AICOJFDDNCJ.Clear();
        this.MOCPAIFOGBI.Clear();
        this.AMFHHGFKBLA.Clear();
        this.DJFMOIHOJAA.Clear();
        this.mSpecialMissionObjList.Clear();
        this.IAHLOHJOPAJ.Clear();
        this.MAGPJIILIKG.Clear();
        this.KLCMFFKHDKD.mNextRefreshTime = 0;
        this.KLCMFFKHDKD.mOpenSlotCount = 0;
        this._GEJLMHPBGFE_k__BackingField.mBuff_list = null;
        this._GEJLMHPBGFE_k__BackingField.mSkillLevels = null;
        this._GEJLMHPBGFE_k__BackingField.mCritical_damage_rate_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mSpell_resistance_rate_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mHp_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mCritical_rate_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mAttack_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mDefense_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mUid = 0;
        this._GEJLMHPBGFE_k__BackingField.mId = 0;
        this_00 = new();
        this._OCIDOJCOLDE_k__BackingField = this_00;
        this.mGuardianMissionInfo.mRewardID = 0;
        this.mGuardianMissionInfo.mCurrentPoint = 0;
        this.mGuardianMissionInfo.mSetID = 0;
        this.mGuardianMissionInfo.mCurrentDay = 0;
        this.mGuardianMissionInfo.mMissions = null;
        this.mGuardianMissionInfo.mRemainTime = 0;
        this.mGuardianMissionInfo.mCanReward = false;
        this.mGuardianMissionInfo.mRewardPoint = 0;
        this.mGuardianMissionInfo.mMaxPoint = 0;
        this.mCombinationRewardList = null;
#if UNITY_ANDROID && !UNITY_EDITOR
        if ((UserInfo.AODHIAJEIAP) == (null))
        {
            this_01 = new("com.unity3d.player.UnityPlayer");
            pAVar2 = this_01.GetStatic<AndroidJavaObject>("currentActivity");
            UserInfo.AODHIAJEIAP = pAVar2;
            if ((this_01) != (null))
            {
                this_01.Dispose();
            }
        }
#endif
        return;
    }

    public void ClearCharDictInfo()
    {
        this.LEKFEIDPLPI.Clear();
        this.LBDGDKCBKPH.Clear();
        this.PBGIILNFMJF.Clear();
        return;
    }

    public UserInfo() : base()
    {
        Dictionary<int, EquipmentObj> this_00;
        Dictionary<int, CharacterObj> this_01;
        Dictionary<int, CharEquipmentObj> this_02;
        Dictionary<int, EquipmentCostumeStr> this_03;
        Dictionary<int, BattlePawnStatStr> this_04;
        Dictionary<int, int> this_05;
        Dictionary<int, ItemObj> this_06;
        DeckInfo this_07;
        List<long> this_08;
        List<MailBoxObj> this_09;
        List<int> pLVar1;
        List<CharacterTableStr> this_10;
        List<CharCollectionStoryObj> this_11;
        Dictionary<int, long> this_12;
        List<ShopObj> this_13;
        List<MagicShopSlotObj> this_14;
        List<LevelupPackageObj> this_15;
        Dictionary<int, DungeonGoodsBuyLogObj> this_16;
        Dictionary<int, DungeonEnterLimitLogObj> this_17;
        List<SpecialMissionLogObj> this_18;
        List<UserBoosterObj> this_19;
        List<SpecialAttendanceRewardObj> this_20;
        List<GmsHotTimeEventObj> this_21;
        Dictionary<int, List<int>> this_22;
        List<LegendCombinationProbabilityObj> this_23;
        Dictionary<int, BackgroundObj> this_24;
        List<ExpeditionObj> this_25;
        CheckContentsOpen this_26;

        this_00 = new();
        this.NCKKMKJBGBI = this_00;
        this_01 = new();
        this.LEKFEIDPLPI = this_01;
        this_02 = new();
        this.OLHDGPCJKNI = this_02;
        this_03 = new();
        this.CLEAKNGIEPO = this_03;
        this_04 = new();
        this.LBDGDKCBKPH = this_04;
        this_05 = new();
        this.PBGIILNFMJF = this_05;
        this_06 = new();
        this.EKHHMPLDNCC = this_06;
        this_07 = new();
        this.NMKJEBAPNAP = this_07;
        this_08 = new();
        this.IDGBDFKDMCJ = this_08;
        this_09 = new();
        this.LMEKNIJADLN = this_09;
        pLVar1 = new();
        this.DFINMEBOOEG = pLVar1;
        this_10 = new();
        this.NDGPINMENPF = this_10;
        pLVar1 = new();
        this.CCMJGNACLFE = pLVar1;
        this_11 = new();
        this.BBBHDIBLPGH = this_11;
        this_12 = new();
        this.FNOOCEBAHHM = this_12;
        this_13 = new();
        this.AICOJFDDNCJ = this_13;
        this_14 = new();
        this.MOCPAIFOGBI = this_14;
        this_15 = new();
        this.HIFCJMMPCJB = this_15;
        this_16 = new();
        this.AMFHHGFKBLA = this_16;
        this_17 = new();
        this.DJFMOIHOJAA = this_17;
        this_18 = new();
        this.mSpecialMissionObjList = this_18;
        this_19 = new();
        this.mUserBoosterObjList = this_19;
        this_20 = new();
        this.mSpecialAttendanceObjList = this_20;
        this_21 = new();
        this.IAHLOHJOPAJ = this_21;
        this_22 = new();
        this.MAGPJIILIKG = this_22;
        this_23 = new();
        this.mLegendProbabilityObjList = this_23;
        this_24 = new();
        this.mDicBackgroundObjList = this_24;
        this_25 = new();
        this.mExpeditionList = this_25;
        this_26 = new();
        this.mCheckContents = this_26;
        this.mEventGoodsType = 1;
        return;
    }

    public List<int> LoadPreLoadChar()
    {
        bool bVar1;
        PreLoadCharData this_00;
        string value;

        this_00.mPreLoadCharDatas = new();
        value = LocalPlayerData.GetString(LocalPlayerData.Type.SLOT_BATCH_CHAR_PRELOADING);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            this_00 = JsonUtility.FromJson<GameDefine.PreLoadCharData>(value);
        }
        return this_00.mPreLoadCharDatas;
    }

    public int GetRepresentativeCharResourceTableID_ByCharUID(int IBLKAODCBPD)
    {
        int iVar1;
        CharacterObj GStack_1b0;

        if ((IBLKAODCBPD) < (1))
        {
            iVar1 = 0;
        }
        else
        {
            GStack_1b0 = this.GetCharObj(IBLKAODCBPD);
            var auStack_f0 = GStack_1b0;
            iVar1 = Inlined.FUN_01a253a0(auStack_f0);
        }
        return iVar1;
    }


    public bool IsAbleToAttack()
    {
        if ((0) < (this.HCEIEJJFACO))
        {
            return true;
        }
        return (0) < (this.NGIKHDCNKGB);
    }

    public bool IsAbleToJoinUltimateEvolution()
    {
        int NBFKAKBLABM;
        bool bVar1;
        TableManager pTVar2;
        ChapterStr[] pGVar4;
        UserInfo this_00;
        ICheckContentsOpen pIVar10;
        DungeonLimitTalbeStr GVar11;
        DungeonEnterLimitLogObj local_48;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("135_9_1");
        if (!(bVar1))
        {
            pIVar10 = this.mCheckContents;
            var uVar7 = pIVar10.IsOpenContents(ECONTENTS_TYPE.LEGEND_LAND);
            if (uVar7)
            {
                pTVar2 = TableManager.Instance;
                pGVar4 = pTVar2.GetChapters(ChapterType.Legend_Material);
                if ((1) < (pGVar4.Length))
                {
                    NBFKAKBLABM = pGVar4[1].mDungeonLimitId;
                    pTVar2 = TableManager.Instance;
                    GVar11 = pTVar2.GetDungeonLimitTable(NBFKAKBLABM);
                    this_00 = UserInfo.Instance;
                    if ((this_00) != (null))
                    {
                        local_48 = this_00.GetDungeonEnterLimitObj(GVar11.id);
                        if ((local_48.mId) != (0))
                        {
                            return (0) < (local_48.mLimitCount);
                        }
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public bool IsDoingVisit()
    {
        long lVar1;
        lVar1 = this.BBAJDKOKOEO.mUserId;
        if ((0) < (lVar1))
        {
            return (this.ALLJPPADCJC.mUserId) != (lVar1);
        }
        return false;
    }

    public List<GameDefine.GmsHotTimeEventObj> GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE ALHMLDMIHHA)
    {
        List<GmsHotTimeEventObj> pLVar1;

        pLVar1 = this.IAHLOHJOPAJ;
        pLVar1 = pLVar1.FindAll((CACHONLFJEH) => CACHONLFJEH.mEvent_type == ALHMLDMIHHA);
        return pLVar1;
    }

    public List<GameDefine.UserBoosterObj> GetUserBooster(GameDefine.UserBoosterObj.eBOOST_TYPE OMFLOJFMKNO)
    {
        List<UserBoosterObj> pLVar1;

        pLVar1 = this.mUserBoosterObjList;
        pLVar1 = pLVar1.FindAll((CACHONLFJEH) => CACHONLFJEH.mBoosterType == OMFLOJFMKNO);
        return pLVar1;
    }

    public bool CheckSummonOfferWallTime(SummonInfoStr KDKDABOMHEC)
    {
        int iVar1;
        bool bVar2;
        long iVar3;
        DateTime t1;
        DateTime t2;

        if ((KDKDABOMHEC.mOfferwallHour) < (1))
        {
            bVar2 = false;
        }
        else
        {
            bVar2 = this.FNOOCEBAHHM.ContainsKey(KDKDABOMHEC.mId);
            if (bVar2)
            {
                iVar3 = this.FNOOCEBAHHM[KDKDABOMHEC.mId];
                // this exists because the source servers in original CS were in Korean time.
                // why did they not use UTC? who knows...
                iVar1 = 0; // KDKDABOMHEC.mOfferwallHour;
                t1 = ServerTimeInfo.TempTimestampToDateTime((iVar3) + (iVar1));
                t2 = ServerTimeInfo.TempGetServerTime();
                bVar2 = t1 < t2;
                return bVar2;
            }
            bVar2 = true;
        }
        return bVar2;
    }

    public TimeSpan GetRemainSummonOfferWallTime(SummonInfoStr KDKDABOMHEC)
    {
        int iVar1;
        bool bVar2;
        long iVar3;
        TimeSpan TVar4;

        if ((0) < (KDKDABOMHEC.mOfferwallHour))
        {
            bVar2 = this.FNOOCEBAHHM.ContainsKey(KDKDABOMHEC.mId);
            if (bVar2)
            {
                iVar3 = this.FNOOCEBAHHM[KDKDABOMHEC.mId];
                // this exists because the source servers in original CS were in Korean time.
                // why did they not use UTC? who knows...
                iVar1 = 0; // KDKDABOMHEC.mOfferwallHour;
                TVar4 = ServerTimeInfo.TempGetRemainTimeSpan((iVar3) + (iVar1));
                return TVar4;
            }
        }
        return TimeSpan.Zero;
    }

    public void ParseUserData(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserGoodsObj pGVar1;
        PushManager this_00;

        if ((GDCDAPAAKAG) == (null))
        {
            return;
        }
        pGVar1 = ServerObjectParser.ParseUserGoodsObj(GDCDAPAAKAG);
        this._JDNDEJEMJON_k__BackingField = pGVar1;
        pGVar1.mGoldTotal = (pGVar1.mGoldFree) + (pGVar1.mGold);
        pGVar1 = this._JDNDEJEMJON_k__BackingField;
        pGVar1.mElyonTotal = (pGVar1.mElyonFree) + (pGVar1.mElyon);
        pGVar1 = this._JDNDEJEMJON_k__BackingField;
        pGVar1.mEnergyOfDimensionTotal = (pGVar1.mEnergyOfDimensionFree) + (pGVar1.mEnergyOfDimension);
        this_00 = PushManager.Instance;
        this_00.UpdateLocalPush();
        return;
    }

    public void SetDungeonEnterLimit(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        int index;
        Dictionary<int, DungeonEnterLimitLogObj> this_01;
        GameDefine.DungeonEnterLimitLogObj local_90;
        GameDefine.DungeonEnterLimitLogObj local_78;

        bVar2 = LKOBEGMOCCD.ContainsKey("dungeon_enter_limit_list");
        if (!(bVar2))
        {
            return;
        }
        this.DJFMOIHOJAA.Clear();
        this_00 = LKOBEGMOCCD["dungeon_enter_limit_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            local_90 = ServerObjectParser.ParseDungeonEnterLimitLogObj(LKOBEGMOCCD_00);
            this_01 = this.DJFMOIHOJAA;
            if ((this_01) == (null))
            {
                break;
            }
            local_78 = local_90;
            this_01.Add(local_90.mId, local_78);
            index = (index) + (1);
        }
    }

    public void SetShopObjList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        TableManager this_01;
        int index;
        List<ShopObj> this_02;
        ShopObj local_80;

        if ((LKOBEGMOCCD) == (null))
        {
            return;
        }
        bVar2 = LKOBEGMOCCD.ContainsKey("shop_list");
        if (!(bVar2))
        {
            return;
        }
        this.AICOJFDDNCJ.Clear();
        this_00 = LKOBEGMOCCD["shop_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            local_80 = ServerObjectParser.ParseShopObj(LKOBEGMOCCD_00);
            iVar3 = local_80.mId;
            this_01 = TableManager.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            bVar2 = this_01.IsBlockShopTable(iVar3);
            if (!(bVar2))
            {
                this_02 = this.AICOJFDDNCJ;
                local_80.mId = iVar3;
                this_02.Add(local_80);
            }
            index = (index) + (1);
        }
    }

    public void SetGuildInfo(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        Dictionary<string, object> LKOBEGMOCCD_00;
        ChatManager this_00;
        List<BattleDeckObj> this_01;
        long lVar4;
        GuildUserObj GStack_130;
        GuildUserObj auStack_b8;

        if ((LKOBEGMOCCD) != (null))
        {
            bVar2 = LKOBEGMOCCD.ContainsKey("guild_user");
            if (bVar2)
            {
                lVar4 = this._LCKJGNHCJFK_k__BackingField.mGuildUID;
                LKOBEGMOCCD_00 = LKOBEGMOCCD["guild_user"] as Dictionary<string, object>;
                GStack_130 = ServerObjectParser.ParseGuildUserObj(LKOBEGMOCCD_00);
                this._LCKJGNHCJFK_k__BackingField = GStack_130;
                if ((0) < (lVar4))
                {
                    auStack_b8 = this._LCKJGNHCJFK_k__BackingField;
                    if (auStack_b8.mGuildUID != 0)
                    {
                        this_00 = ChatManager.Instance;
                        this_00.LeaveGuildChatChannel();
                        this_01 = new();
                        this.ResetBattleDeck(this_01, GameDefine.DECK_TYPE.GUILD_BATTLE);
                    }
                }
            }
            return;
        }
    }

    public EquipmentObj[] GetSortedEquips(EEQUIPMENT_SET_TYPE EODEHPPLFGM)
    {
        SortEquipInfo value;
        bool bVar2;
        int iVar3;
        List<int> this_01;
        List<EquipmentObj> pLVar4;
        Dictionary<int, SortEquipInfo> pDVar5;
        TableManager this_03;
        EquipmentObj[] pGVar6;
        int iVar7;
        List<EquipmentObj> pLVar8;
        EquipmentMainStr GStack_110;
        EquipmentObj local_a8;

        this_01 = this.NMKJEBAPNAP.GetNewEquips();
        pLVar4 = new();
        var equipsAll = pLVar4;
        var collection = this.NCKKMKJBGBI.Values;
        equipsAll.AddRange(collection);
        pLVar4 = new();
        pDVar5 = new();
        var dicSortEquipInfo = pDVar5;
        iVar7 = 0;
        do
        {
            var i = iVar7;
            pLVar8 = equipsAll;
            iVar3 = pLVar8.Count;
            if ((iVar3) <= (iVar7))
            {
                if ((pLVar4) != (null))
                {
                    pLVar4.Sort((EquipmentObj NPDAACGMPPP, EquipmentObj LGLEDMMHFPE) =>
                    {
                        bool bVar2;
                        SortEquipInfo UVar3;
                        int iVar4;
                        int iVar5;
                        bool uVar6;
                        TableManager this_00;
                        int piVar10;
                        int iStack_58;

                        var aUStack_54 = dicSortEquipInfo[NPDAACGMPPP.mUID];
                        UVar3 = dicSortEquipInfo[LGLEDMMHFPE.mUID];
                        uVar6 = Inlined.FUN_012402dc(aUStack_54.mIsNew, UVar3.mIsNew);
                        if (!uVar6)
                        {
                            aUStack_54 = dicSortEquipInfo[NPDAACGMPPP.mUID];
                            UVar3 = dicSortEquipInfo[LGLEDMMHFPE.mUID];
                            iVar4 = Inlined.FUN_012403e4(aUStack_54.mIsNew, UVar3.mIsNew);
                            return -(iVar4);
                        }
                        this_00 = TableManager.Instance;
                        bVar2 = this_00.IsBlockedFunctionControl("309006");
                        if (bVar2)
                        {
                            piVar10 = NPDAACGMPPP.mGrade;
                            uVar6 = Inlined.FUN_024e61bc(piVar10, LGLEDMMHFPE.mGrade);
                            if (!uVar6)
                            {
                                iVar5 = LGLEDMMHFPE.mGrade;
                            }
                            else
                            {
                                iStack_58 = NPDAACGMPPP.mSub_opt_type_list.Length;
                                uVar6 = Inlined.FUN_024e61bc(iStack_58, LGLEDMMHFPE.mSub_opt_type_list.Length);
                                if (!uVar6)
                                {
                                    iStack_58 = NPDAACGMPPP.mSub_opt_type_list.Length;
                                    iVar5 = LGLEDMMHFPE.mSub_opt_type_list.Length;
                                    piVar10 = iStack_58;
                                }
                                else
                                {
                                    piVar10 = NPDAACGMPPP.mEnchantLevel;
                                    uVar6 = Inlined.FUN_024e61bc(piVar10, LGLEDMMHFPE.mEnchantLevel);
                                    if (uVar6)
                                    {
                                        var auStack_5c = LGLEDMMHFPE.mSlot;
                                        var puVar1 = NPDAACGMPPP.mSlot;
                                        uVar6 = puVar1.Equals(auStack_5c);
                                        if (!uVar6)
                                        {
                                            var auStack_60 = LGLEDMMHFPE.mSlot;
                                            iVar5 = puVar1.CompareTo(auStack_60);
                                            return iVar5;
                                        }
                                        aUStack_54 = dicSortEquipInfo[NPDAACGMPPP.mUID];
                                        UVar3 = dicSortEquipInfo[LGLEDMMHFPE.mUID];
                                        uVar6 = Inlined.FUN_01241938(aUStack_54.mSetType, UVar3.mSetType);
                                        if (uVar6)
                                        {
                                            return 0;
                                        }
                                        aUStack_54 = dicSortEquipInfo[NPDAACGMPPP.mUID];
                                        if ((dicSortEquipInfo) != (null))
                                        {
                                            UVar3 = dicSortEquipInfo[LGLEDMMHFPE.mUID];
                                            iVar5 = Inlined.FUN_012418a4(aUStack_54.mSetType, UVar3.mSetType);
                                            return iVar5;
                                        }
                                    }
                                    iVar5 = LGLEDMMHFPE.mEnchantLevel;
                                }
                            }
                        }
                        else
                        {
                            piVar10 = NPDAACGMPPP.mIsLock;
                            uVar6 = Inlined.FUN_024e61bc(piVar10, LGLEDMMHFPE.mIsLock);
                            if (!uVar6)
                            {
                                piVar10 = NPDAACGMPPP.mGrade;
                                uVar6 = Inlined.FUN_024e61bc(piVar10, LGLEDMMHFPE.mGrade);
                                if (!uVar6)
                                {
                                    iVar5 = LGLEDMMHFPE.mGrade;
                                }
                                else
                                {
                                    iStack_58 = NPDAACGMPPP.mSub_opt_type_list.Length;
                                    uVar6 = Inlined.FUN_024e61bc(iStack_58, LGLEDMMHFPE.mSub_opt_type_list.Length);
                                    if (!uVar6)
                                    {
                                        iStack_58 = NPDAACGMPPP.mSub_opt_type_list.Length;
                                        iVar5 = LGLEDMMHFPE.mSub_opt_type_list.Length;
                                        piVar10 = iStack_58;
                                    }
                                    else
                                    {
                                        piVar10 = NPDAACGMPPP.mEnchantLevel;
                                        uVar6 = Inlined.FUN_024e61bc(piVar10, LGLEDMMHFPE.mEnchantLevel);
                                        if (uVar6)
                                        {
                                            var auStack_5c = LGLEDMMHFPE.mSlot;
                                            var puVar1 = NPDAACGMPPP.mSlot;
                                            uVar6 = puVar1.Equals(auStack_5c);
                                            if (!uVar6)
                                            {
                                                var auStack_60 = LGLEDMMHFPE.mSlot;
                                                iVar5 = puVar1.CompareTo(auStack_60);
                                                return iVar5;
                                            }
                                            aUStack_54 = dicSortEquipInfo[NPDAACGMPPP.mUID];
                                            UVar3 = dicSortEquipInfo[LGLEDMMHFPE.mUID];
                                            uVar6 = Inlined.FUN_01241938(aUStack_54.mSetType, UVar3.mSetType);
                                            if (uVar6)
                                            {
                                                return 0;
                                            }
                                            aUStack_54 = dicSortEquipInfo[NPDAACGMPPP.mUID];
                                            if ((dicSortEquipInfo) != (null))
                                            {
                                                UVar3 = dicSortEquipInfo[LGLEDMMHFPE.mUID];
                                                iVar5 = Inlined.FUN_012418a4(aUStack_54.mSetType, UVar3.mSetType);
                                                return iVar5;
                                            }
                                        }
                                        iVar5 = LGLEDMMHFPE.mEnchantLevel;
                                    }
                                }
                            } 
                            else
                            {
                                iVar5 = LGLEDMMHFPE.mIsLock;
                            }
                        }
                        iVar4 = Inlined.FUN_024e6118(piVar10, iVar5);
                        return -(iVar4);
                    });
                    pGVar6 = pLVar4.ToArray();
                    return pGVar6;
                }
            }
            this_03 = TableManager.Instance;
            pLVar8 = equipsAll;
            local_a8 = pLVar8[i];
            GStack_110 = this_03.GetEquipmentMainTable(local_a8.mID);
            var uVar1 = GStack_110.mSetType;
            if ((EODEHPPLFGM == EEQUIPMENT_SET_TYPE.NONE) || ((GStack_110.mSetType) == (EODEHPPLFGM)))
            {
                pLVar8 = equipsAll;
                local_a8 = pLVar8[i];
                var GStack_110_1 = local_a8;
                pLVar4.Add(GStack_110_1);
                bVar2 = this_01.Exists((LGMPNDOONNL) => equipsAll[i].mUID == LGMPNDOONNL);
                pDVar5 = dicSortEquipInfo;
                GStack_110_1 = equipsAll[i];
                value.mSetType = (byte)uVar1;
                value.mIsNew = bVar2;
                pDVar5.Add(GStack_110_1.mUID, value);
            }
            iVar7 = (i) + (1);
        } while (true);
    }

    public void ResetBattleDeck(List<BattleDeckObj> JFGEPFDJCMH, GameDefine.DECK_TYPE AKODCOMFCCM)
    {
        int iVar7;
        Dictionary<int, CharacterObj> pDVar8;
        bool uVar9;
        int index;
        
        var local_470 = this.LEKFEIDPLPI.GetEnumerator();
        var auStack_140 = local_470;
        pDVar8 = new();
        uVar9 = auStack_140.MoveNext();
        if (uVar9)
        {
            do
            {
                var local_470_1 = auStack_140.Current;
                var auStack_2c8 = local_470_1;
                var local_530 = auStack_2c8.Value;
                var uVar13 = local_530.mGuild_battle_deck;
                var uVar10 = local_530.mBattle_deck;
                iVar7 = local_530.mUID;
                if ((AKODCOMFCCM) == (GameDefine.DECK_TYPE.GUILD_BATTLE))
                {
                    uVar13 = false;
                }
                else if (AKODCOMFCCM == GameDefine.DECK_TYPE.PVP)
                {
                    uVar10 = false;
                }
                var local_470_2 = local_530;
                local_470_2.mUID = iVar7;
                local_470_2.mGuild_battle_deck = uVar13;
                local_470_2.mBattle_deck = uVar10;
                pDVar8.Add(iVar7, local_470_2);
                uVar9 = auStack_140.MoveNext();
            } while (uVar9);
        }
        this.LEKFEIDPLPI = pDVar8;
        index = 0;
        do
        {
            iVar7 = JFGEPFDJCMH.Count;
            if ((iVar7) <= (index))
            {
                return;
            }
            var local_470_1 = JFGEPFDJCMH[index];
            if ((local_470_1.mType) == (0))
            {
                pDVar8 = this.LEKFEIDPLPI;
                var local_530 = JFGEPFDJCMH[index];
                var local_470_2 = pDVar8[local_530.mCharUID];
                var uVar13 = local_470_2.mGuild_battle_deck;
                var uVar10 = local_470_2.mBattle_deck;
                iVar7 = local_470_2.mUID;
                if ((AKODCOMFCCM) == (GameDefine.DECK_TYPE.GUILD_BATTLE))
                {
                    uVar13 = true;
                }
                else if (AKODCOMFCCM == GameDefine.DECK_TYPE.PVP)
                {
                    uVar10 = true;
                }
                pDVar8 = this.LEKFEIDPLPI;
                local_470_2.mGuild_battle_deck = uVar13;
                local_470_2.mBattle_deck = uVar10;
                local_470_2.mUID = iVar7;
                pDVar8[iVar7] = local_470_2;
            }
            index = (index) + (1);
        } while (true);
    }

    public void ParseAccountInfo(Dictionary<string, object> GDCDAPAAKAG)
    {
        string ppSVar1;
        byte bVar2;
        bool bVar3;
        int iVar4;
        object pUVar6;
        string pSVar6;
        NetworkManager this_10;
        object pUVar7;
        object pUVar8;
        string pSVar7;
        Dictionary<string, object> pDVar8;
        HerculesManager pAVar9;
        PushManager pPVar9;
        Dictionary<string, object> MNNPIHJELEB;
        object pUVar11;
        object pUVar12;
        object IBCMBJBAJOD;
        UPSceneManager this_11;
        IEnumerator routine;
        UPSceneManager pAVar11;
        List<object> pLVar11;
        Dictionary<string, object> this_02;
        bool uVar12;
        ObjectBuffObj item;
        List<object> pLVar13;
        List<object> pLVar14;
        ItemObj value;
        GameInfo pGVar13;
        object pUVar14;
        object pUVar15;
        int uVar5;
        List<object> pLVar15;
        Dictionary<string, object> this_09;
        object pUVar21;
        long GJFGDJHLAGM;
        List<object> this_06;
        UserInfo this_12;
        object pUVar16;
        object pUVar17;
        object pUVar18;
        object pUVar19;
        object pUVar20;
        PushManager.GAME_PUSH_FLAG CIAAJGKPOAP;
        List<ObjectBuffObj> this_13;
        int iVar23;
        string IPJKHGDPJFJ;
        KeyValuePair<string, object> KVar24;
        GameDefine.DungeonGoodsBuyLogObj CBGJGDKFIJN;
        GameDefine.CharEquipmentObj auStack_190;
        UserInfoObj auStack_168;
        RealTimePvpBattleInfo auStack_168_1;
        KeyValuePair<string, object> auStack_a0;
        Dictionary<string, object>.Enumerator uStack_90;
        DateTime DStack_68;

        bVar3 = GDCDAPAAKAG.ContainsKey("session_key");
        if (bVar3)
        {
            pUVar6 = GDCDAPAAKAG["session_key"];
            pSVar6 = Convert.ToString(pUVar6);
            NetworkManager.SetSessionKey(pSVar6);
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("crypt_key");
        if (bVar3)
        {
            bVar3 = GDCDAPAAKAG.ContainsKey("crypt_iv");
            if (bVar3)
            {
                this_10 = NetworkManager.Instance;
                pUVar7 = GDCDAPAAKAG["crypt_key"];
                pSVar6 = Convert.ToString(pUVar7);
                pUVar8 = GDCDAPAAKAG["crypt_iv"];
                pSVar7 = Convert.ToString(pUVar8);
                this_10.SetCryptoKeyIv(pSVar6, pSVar7);
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("user_info");
        if (bVar3)
        {
            pDVar8 = GDCDAPAAKAG["user_info"] as Dictionary<string, object>;
            auStack_168 = ServerObjectParser.ParseUserInfoObj(pDVar8);
            this.ALLJPPADCJC = auStack_168;
            pAVar9 = HerculesManager.Instance;
            pAVar9.SetUserId(this.ALLJPPADCJC.mUserGlobalId);
            pPVar9 = PushManager.Instance;
            CIAAJGKPOAP = PushManager.GAME_PUSH_FLAG.Use;
            if ((this.ALLJPPADCJC.mPushState) != (1))
            {
                CIAAJGKPOAP = PushManager.GAME_PUSH_FLAG.NotUse;
            }
            pPVar9.Init(CIAAJGKPOAP);
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("is_real_time_battle_obj");
        if (bVar3)
        {
            bVar3 = GDCDAPAAKAG.ContainsKey("is_friendship_real_time_battle_obj");
            if (bVar3)
            {
                pDVar8 = GDCDAPAAKAG["is_real_time_battle_obj"] as Dictionary<string, object>;
                MNNPIHJELEB = GDCDAPAAKAG["is_friendship_real_time_battle_obj"] as Dictionary<string, object>;
                var pMVar10 = GDCDAPAAKAG["real_time_battle_server_info"] as List<object>;
                auStack_168_1 = ServerObjectParser.ParseRealTimeBattleObj(pDVar8, MNNPIHJELEB, pMVar10);
                this.AEKCMBMGJEF = auStack_168_1;
            }
        }
        this.SetGuildInfo(GDCDAPAAKAG);
        bVar3 = GDCDAPAAKAG.ContainsKey("tz_offset");
        if (bVar3)
        {
            pUVar11 = GDCDAPAAKAG["tz_offset"];
            if ((pUVar11) != (null))
            {
                pUVar12 = GDCDAPAAKAG["tz_offset"];
                iVar4 = Convert.ToInt32(pUVar12);
                ServerTimeInfo.SetTimeZoneTickOffset(iVar4);
                iVar4 = ServerTimeInfo.GetTimeZoneTickOffset();
                if ((iVar4) == (0))
                {
                    UtilityClass.DeviceTestLogger("Received Server Time Offset. GMT Zero", "");
                }
                else
                {
                    iVar4 = ServerTimeInfo.GetTimeZoneTickOffset();
                    pSVar7 = "GMT {0}{1}";
                    pSVar6 = "Received Server Time Offset";
                    ppSVar1 = "+";
                    if ((iVar4) < (0))
                    {
                        ppSVar1 = "-";
                    }
                    IPJKHGDPJFJ = ppSVar1;
                    iVar4 = ServerTimeInfo.GetTimeZoneTickOffset();
                    int auStack_168_2 = (iVar4) / (0xe10);
                    IBCMBJBAJOD = auStack_168_2.ToString();
                    var pMVar10 = UtilityClass.StrFormat(pSVar7, IPJKHGDPJFJ, IBCMBJBAJOD);
                    UtilityClass.DeviceTestLogger(pSVar6, pMVar10);
                }
            }
        }
        this_11 = UPSceneManager.Instance;
        routine = this_11.CheckUpdate();
        this_11.StartCoroutine(routine);
        DStack_68 = ServerTimeInfo.GetServerCurrentTime(true);
        pSVar6 = DStack_68.ToString();
        UtilityClass.DeviceTestLogger("Server Current Time", pSVar6);
        pAVar11 = UPSceneManager.Instance;
        DStack_68 = pAVar11._HNINDLMLJOL_k__BackingField;
        UtilityClass.DeviceTestLogger("UPSceneManager Time", DStack_68.ToString());
        bVar3 = EditorGameOption.IsBattleToolMode;
        if (bVar3)
        {
            this.ALLJPPADCJC.mCharSlotNum = 10000;
            pLVar11 = this.AddHaveCharacterListForTool();
            this.UpdateCharacterList(pLVar11);
            return;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("costume_list");
        if (bVar3)
        {
            pLVar11 = GDCDAPAAKAG["costume_list"] as List<object>;
            if ((pLVar11) != (null))
            {
                this.UpdateCostumeAll(pLVar11);
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("char_list");
        if (bVar3)
        {
            pLVar11 = GDCDAPAAKAG["char_list"] as List<object>;
            if ((pLVar11) != (null))
            {
                this.UpdateCharacterList(pLVar11);
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("nexus");
        if (bVar3)
        {
            pDVar8 = GDCDAPAAKAG["nexus"] as Dictionary<string, object>;
            var auStack_168_3 = ServerObjectParser.ParseNexusObj(pDVar8);
            this._GEJLMHPBGFE_k__BackingField = auStack_168_3;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("object_buffs");
        if (bVar3)
        {
            this._OCIDOJCOLDE_k__BackingField.Clear();
            this_02 = GDCDAPAAKAG["object_buffs"] as Dictionary<string, object>;
            var auStack_168_4 = this_02.GetEnumerator();
            uStack_90 = auStack_168_4;
            uVar12 = uStack_90.MoveNext();
            while (uVar12)
            {
                this_13 = this._OCIDOJCOLDE_k__BackingField;
                KVar24 = uStack_90.Current;
                auStack_a0 = KVar24;
                pDVar8 = auStack_a0.Value as Dictionary<string, object>;
                item = ServerObjectParser.ParseObjectBuffObj(pDVar8);
                this_13.Add(item);
                uVar12 = uStack_90.MoveNext();
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("char_equipment_list");
        if (bVar3)
        {
            pLVar13 = GDCDAPAAKAG["char_equipment_list"] as List<object>;
            if ((pLVar13) != (null))
            {
                iVar4 = pLVar13.Count;
                if ((0) < (iVar4))
                {
                    iVar23 = 0;
                    do
                    {
                        pDVar8 = pLVar13[iVar23] as Dictionary<string, object>;
                        var auStack_168_5 = ServerObjectParser.ParseCharEquipmentObj(pDVar8);
                        auStack_190 = auStack_168_5;
                        this.UpdateCharEquip(auStack_190);
                        iVar23 = (iVar23) + (1);
                        iVar4 = pLVar13.Count;
                    } while ((iVar23) < (iVar4));
                }
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("total_equipment_list");
        if (bVar3)
        {
            pLVar11 = GDCDAPAAKAG["total_equipment_list"] as List<object>;
            if ((pLVar11) != (null))
            {
                this.UpdateEquipmentList(pLVar11);
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("item_inventory_list");
        if (bVar3)
        {
            pLVar14 = GDCDAPAAKAG["item_inventory_list"] as List<object>;
            if ((pLVar14) != (null))
            {
                iVar4 = pLVar14.Count;
                if ((0) < (iVar4))
                {
                    iVar23 = 0;
                    do
                    {
                        pDVar8 = pLVar14[iVar23] as Dictionary<string, object>;
                        value = ServerObjectParser.ParseItemObj(pDVar8);
                        iVar4 = value.mId;
                        bVar3 = this.EKHHMPLDNCC.ContainsKey(iVar4);
                        if (!(bVar3))
                        {
                            this.EKHHMPLDNCC.Add(iVar4, new());
                        }
                        this.EKHHMPLDNCC[iVar4] = value;
                        iVar23 = (iVar23) + (1);
                        iVar4 = pLVar14.Count;
                    } while ((iVar23) < (iVar4));
                }
            }
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("dungeon_chapter_star_reward_list");
        if (bVar3)
        {
            pGVar13 = GameInfo.Instance;
            pLVar11 = GDCDAPAAKAG["dungeon_chapter_star_reward_list"] as List<object>;
            pGVar13.UpdateAcquiredRewards(pLVar11);
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("dungeon_srank_reward_list");
        if (bVar3)
        {
            pGVar13 = GameInfo.Instance;
            pLVar11 = GDCDAPAAKAG["dungeon_srank_reward_list"] as List<object>;
            pGVar13.UpdateChapterSRank(pLVar11);
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("friend_request_receive_count");
        var pUVar14_1 = 0;
        if (bVar3)
        {
            pUVar14 = GDCDAPAAKAG["friend_request_receive_count"];
            if ((pUVar14) != (null))
            {
                pUVar15 = GDCDAPAAKAG["friend_request_receive_count"];
                uVar5 = Convert.ToInt32(pUVar15);
                pUVar14_1 = uVar5;
            }
        }
        else
        {
            pUVar14 = null;
        }
        this.FriendReceiveCount = pUVar14_1;
        bVar3 = GDCDAPAAKAG.ContainsKey("char_summon_log_list");
        if (bVar3)
        {
            pLVar15 = GDCDAPAAKAG["char_summon_log_list"] as List<object>;
            iVar23 = 0;
            while (true)
            {
                iVar4 = pLVar15.Count;
                if ((iVar4) <= (iVar23))
                {
                    break;
                }
                this_09 = pLVar15[iVar23] as Dictionary<string, object>;
                pUVar21 = this_09["id"];
                iVar4 = Convert.ToInt32(pUVar21);
                pUVar21 = this_09["free_summon_time"];
                GJFGDJHLAGM = Convert.ToInt64(pUVar21);
                this.AddSummonOfferWallTime(iVar4, GJFGDJHLAGM);
                iVar23 = (iVar23) + (1);
            }
            pPVar9 = PushManager.Instance;
            pPVar9.UpdateLocalPush();
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("dungeon_goods_buy_log");
        if (bVar3)
        {
            this_06 = GDCDAPAAKAG["dungeon_goods_buy_log"] as List<object>;
            iVar23 = 0;
            while (true)
            {
                iVar4 = this_06.Count;
                if ((iVar4) <= (iVar23))
                {
                    break;
                }
                pDVar8 = this_06[iVar23] as Dictionary<string, object>;
                CBGJGDKFIJN = ServerObjectParser.DungeonGoodsBuyLogObj(pDVar8);
                this_12 = UserInfo.Instance;
                this_12.AddDungeonGoodsBuyLogObj(CBGJGDKFIJN);
                iVar23 = (iVar23) + (1);
            }
        }
        this.SetDungeonEnterLimit(GDCDAPAAKAG);
        this.SetSpecialMissionObj(GDCDAPAAKAG);
        bVar3 = GDCDAPAAKAG.ContainsKey("summon_point");
        if (bVar3)
        {
            pUVar16 = GDCDAPAAKAG["summon_point"];
            iVar4 = Convert.ToInt32(pUVar16);
            this.mSummonPoint = iVar4;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("blue_sword");
        if (bVar3)
        {
            pUVar17 = GDCDAPAAKAG["blue_sword"];
            iVar4 = Convert.ToInt32(pUVar17);
            this.HCEIEJJFACO = iVar4;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("red_sword");
        if (bVar3)
        {
            pUVar18 = GDCDAPAAKAG["red_sword"];
            iVar4 = Convert.ToInt32(pUVar18);
            this.NGIKHDCNKGB = iVar4;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("fivestar_select_point");
        if (bVar3)
        {
            pUVar19 = GDCDAPAAKAG["fivestar_select_point"];
            iVar4 = Convert.ToInt32(pUVar19);
            this.mFiveStarSelectPoint = iVar4;
        }
        if ((GDCDAPAAKAG) != (null))
        {
            bVar3 = GDCDAPAAKAG.ContainsKey("legendary_combination_select_point");
            if (bVar3)
            {
                pUVar20 = GDCDAPAAKAG["legendary_combination_select_point"];
                iVar4 = Convert.ToInt32(pUVar20);
                this.mLegendarySelectPoint = iVar4;
            }
            if ((GDCDAPAAKAG) != (null))
            {
                bVar3 = GDCDAPAAKAG.ContainsKey("background_list");
                if (bVar3)
                {
                    this.SetBackground(GDCDAPAAKAG);
                }
                this.UpdateCharDictInfoAll();
                return;
            }
        }
    }

    public void SetBackground(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int value;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> this_01;
        object pUVar4;
        long iVar5;
        TableManager pTVar6;
        int index;
        GameDefine.BackgroundObj value_00;
        GameDefine.BG_SkinStr GStack_90;

        bVar2 = GDCDAPAAKAG.ContainsKey("background_list");
        if (bVar2)
        {
            this.mDicBackgroundObjList.Clear();
            this_00 = GDCDAPAAKAG["background_list"] as List<object>;
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                this_01 = this_00[index] as Dictionary<string, object>;
                pUVar4 = this_01["id"];
                iVar3 = Convert.ToInt32(pUVar4);
                pUVar4 = this_01["bg_use"];
                value = Convert.ToInt32(pUVar4);
                bVar2 = Convert.ToBoolean(value);
                pUVar4 = this_01["insert_time"];
                iVar5 = Convert.ToInt64(pUVar4);
                value_00 = new();
                value_00.mUse = bVar2;
                value_00.mID = iVar3;
                value_00.mInsertTime = iVar5;
                this.mDicBackgroundObjList.Add(iVar3, value_00);
                if (bVar2)
                {
                    pTVar6 = TableManager.Instance;
                    GStack_90 = pTVar6.GetBGSkin(iVar3);
                    this._INJAOHBDPNM_k__BackingField = GStack_90.mRscStr;
                }
                index = (index) + (1);
            }
        }

        iVar3 = this.mDicBackgroundObjList.Count;
        if ((iVar3) == (0))
        {
            pTVar6 = TableManager.Instance;
            GStack_90 = pTVar6.GetBGSkin(1);
            this._INJAOHBDPNM_k__BackingField = GStack_90.mRscStr;
        }
        return;
    }

    private List<object> AddHaveCharacterListForTool()
    {
        throw new NotImplementedException();
    }

    public void AddDungeonGoodsBuyLogObj(GameDefine.DungeonGoodsBuyLogObj CBGJGDKFIJN)
    {
        int key;
        bool bVar1;
        Dictionary<int, DungeonGoodsBuyLogObj> this_00;

        key = (int)CBGJGDKFIJN.mGoodsType;
        bVar1 = this.AMFHHGFKBLA.ContainsKey(key);
        this_00 = this.AMFHHGFKBLA;
        if (bVar1)
        {
            this_00[key] = CBGJGDKFIJN;
            return;
        }
        this_00.Add(key, CBGJGDKFIJN);
        return;
    }

    public void UpdateCharacterList(List<object> MELPBDKAJLA)
    {
        bool bVar2;
        int iVar3;
        List<int> this_00;
        Dictionary<string, object> DGHADNOFDPD;
        bool uVar4;
        List<int> this_01;
        int iVar6;
        Dictionary<int, CharacterObj>.Enumerator DStack_2e8;
        KeyValuePair<int, CharacterObj> DStack_2e8_1;
        KeyValuePair<int, CharacterObj> auStack_208;
        Dictionary<int, CharacterObj>.Enumerator auStack_140;

        this_00 = new();
        iVar6 = 0;
        do
        {
            iVar3 = MELPBDKAJLA.Count;
            if ((iVar3) <= (iVar6))
            {
                DStack_2e8 = this.LEKFEIDPLPI.GetEnumerator();
                auStack_140 = DStack_2e8;
                this_01 = null;
                while (true)
                {
                    uVar4 = auStack_140.MoveNext();
                    if (!uVar4)
                    {
                        if (((this_01) != (null)))
                        {
                            iVar3 = this_01.Count;
                            iVar6 = 0;
                            if (0 < iVar3)
                            {
                                do
                                {
                                    iVar3 = this_01[iVar6];
                                    this.RemoveChar(iVar3);
                                    iVar6 = (iVar6) + (1);
                                    iVar3 = this_01.Count;
                                } while ((iVar6) < (iVar3));
                            }
                        }
                        return;
                    }
                    DStack_2e8_1 = auStack_140.Current;
                    auStack_208 = DStack_2e8_1;
                    iVar3 = auStack_208.Key;
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    bVar2 = this_00.Contains(iVar3);
                    if (!(bVar2))
                    {
                        if ((this_01) == (null))
                        {
                            this_01 = new();
                        }
                        DStack_2e8_1 = auStack_140.Current;
                        auStack_208 = DStack_2e8_1;
                        iVar3 = auStack_208.Key;
                        this_01.Add(iVar3);
                    }
                }
            }
            DGHADNOFDPD = MELPBDKAJLA[iVar6] as Dictionary<string, object>;
            var DStack_2e8_2 = this.UpdateCharacter(DGHADNOFDPD);
            this_00.Add(DStack_2e8_2.mUID);
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public CharacterObj UpdateCharacter(Dictionary<string, object> DGHADNOFDPD)
    {
        bool bVar1;
        string message;
        Dictionary<int, List<int>> ACOPOLGGMPD;
        TableManager this_00;
        long lVar3;
        CharacterObj GStack_340;
        CharacterObj GStack_280;
        CharacterObj auStack_1c0;
        CharacterObj GStack_100;

        bVar1 = EditorGameOption.IsBattleToolMode;
        if (!(bVar1))
        {
            message = Json.Serialize(DGHADNOFDPD);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 3, null);
        }
        ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(DGHADNOFDPD);
        auStack_1c0 = ServerObjectParser.ParseCharacterObj(DGHADNOFDPD, ACOPOLGGMPD);
        GStack_100 = auStack_1c0;
        if ((GStack_100.mChar_type) == EPvPCharacterType.CHARACTER)
        {
            this.UpdateCharacterCostume(ref GStack_100);
            GStack_280 = GStack_100;
            GStack_100.mDirectionList = this.GetMyCharDirection(GStack_280);
            GStack_340 = GStack_100;
            this.UpdateCharDictInfo(GStack_340);
            lVar3 = this.BBAJDKOKOEO.mUserId;
            if (((lVar3) < (1)) || ((this.ALLJPPADCJC.mUserId) == (lVar3)))
            {
                this_00 = TableManager.Instance;
                var auStack_1c0_1 = this_00.GetCharacterTable(GStack_100.mID);
                if (((auStack_1c0_1.mGrade) == (4)) && ((GStack_100.mLevel) == auStack_1c0_1.mMaxLevel))
                {
                    Achievement.Clear(0x16);
                }
            }
        }
        return GStack_100;
    }

    public List<int> GetMyCharDirection(CharacterObj PFPLPIIDGCJ)
    {
        bool bVar1;
        TableManager this_00;
        List<int> pLVar2;
        CharacterTableStr GStack_e8;

        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(PFPLPIIDGCJ.mID);
        if ((GStack_e8.mMaterial_type) == (0))
        {
            bVar1 = this.MAGPJIILIKG.ContainsKey(GStack_e8.mCharacterGroupUID);
            if (bVar1)
            {
                if ((this.MAGPJIILIKG) != (null))
                {
                    pLVar2 = this.MAGPJIILIKG[GStack_e8.mCharacterGroupUID];
                    return pLVar2;
                }
            }
        }
        pLVar2 = new();
        return pLVar2;
    }

    public void AddSummonOfferWallTime(int DDEJKCNNFKL, long GJFGDJHLAGM)
    {
        bool bVar1;
        Dictionary<int, long> this_00;

        bVar1 = this.FNOOCEBAHHM.ContainsKey(DDEJKCNNFKL);
        this_00 = this.FNOOCEBAHHM;
        if (bVar1)
        {
            this_00[DDEJKCNNFKL] = GJFGDJHLAGM;
            return;
        }
        this_00.Add(DDEJKCNNFKL, GJFGDJHLAGM);
        return;
    }

    public void GuildJoinCheckAndShow(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar2;
        ChatManager this_00;
        UIManager pUVar3;
        UI_Lobby this_01;
        UI_Community this_02;

        this.SetGuildInfo(KPKFOPLHEJN);
        if ((this._LCKJGNHCJFK_k__BackingField.mGuildUID) < (1))
        {
            return;
        }
        this_00 = ChatManager.Instance;
        this_00.EnterGuildChatChannel();
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Lobby;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.GuildLockSetting();
        }
        pUVar3 = UIManager.Instance;
        this_02 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
        bVar2 = this_02 != null;
        if (bVar2)
        {
            this_02.ToggleTopGuild();
        }
        Achievement.Clear(5);
        return;
    }

    public void RemoveChar(int CNAIDFPLCIP)
    {
        GameDefine.CharEquipmentObj GStack_208;
        CharacterObj GStack_1e0;
        CharacterObj local_120;

        GStack_1e0 = this.LEKFEIDPLPI[CNAIDFPLCIP];
        local_120 = GStack_1e0;
        GStack_208 = this.GetCharEquipObj(local_120.mUID);
        if (0 < local_120.mEquipmentCostume.mTableID)
        {
            this.RemoveCostume(local_120.mEquipmentCostume.mUID, false);
        }
        this.RemoveEquip(GStack_208.mEquipment1Uid);
        this.RemoveEquip(GStack_208.mEquipment2Uid);
        this.RemoveEquip(GStack_208.mEquipment3Uid);
        this.RemoveEquip(GStack_208.mEquipment4Uid);
        this.RemoveEquip(GStack_208.mEquipment5Uid);
        this.RemoveEquip(GStack_208.mEquipment6Uid);
        this.RemoveEquip(GStack_208.mEquipmentAwaken_1);
        this.RemoveEquip(GStack_208.mEquipmentAwaken_2);
        this.RemoveCharEquipObj(local_120.mUID);
        this.RemoveCharDict(CNAIDFPLCIP);
        this.NMKJEBAPNAP.RemoveCharInSaveData(CNAIDFPLCIP);
        return;
    }

    public void RemoveCharDict(int BPEEGAMCDDK)
    {
        this.LEKFEIDPLPI.Remove(BPEEGAMCDDK);
        this.LBDGDKCBKPH.Remove(BPEEGAMCDDK);
        this.PBGIILNFMJF.Remove(BPEEGAMCDDK);
        return;
    }

    public void RemoveCharEquipObj(int GIJEBHDJGDL)
    {
        bool bVar1;
        CharacterObj GStack_1b0;
        CharacterObj GStack_f0;
        bVar1 = this.OLHDGPCJKNI.ContainsKey(GIJEBHDJGDL);
        if (bVar1)
        {
            this.OLHDGPCJKNI.Remove(GIJEBHDJGDL);
        }
        bVar1 = this.LEKFEIDPLPI.ContainsKey(GIJEBHDJGDL);
        if (bVar1)
        {
            GStack_f0 = this.LEKFEIDPLPI[GIJEBHDJGDL];
            GStack_1b0 = GStack_f0;
            this.UpdateCharDictInfo(GStack_1b0);
        }
        return;
    }

    public void RemoveCostume(int PGGFKLCBGHP, bool NIHMLEJJDJB)
    {
        bool bVar1;
        EquipmentCostumeStr GStack_58;
        bVar1 = this.CLEAKNGIEPO.ContainsKey(PGGFKLCBGHP);
        if (bVar1)
        {
            if (NIHMLEJJDJB)
            {
                GStack_58 = this.CLEAKNGIEPO[PGGFKLCBGHP];
                if ((0) < (GStack_58.mOwnerCharUID))
                {
                    this.UnInstallCostumeToChar(PGGFKLCBGHP, true);
                }
            }
            this.CLEAKNGIEPO.Remove(PGGFKLCBGHP);
        }
        return;
    }

    public void UnInstallCostumeToChar(int PGGFKLCBGHP, bool NIHMLEJJDJB)
    {
        bool bVar1;
        CharacterObj GStack_2b0;
        CharacterObj local_1f0;
        CharacterObj auStack_130;

        bVar1 = this.CLEAKNGIEPO.ContainsKey(PGGFKLCBGHP);
        if (bVar1)
        {
            var local_1f0_1 = this.CLEAKNGIEPO[PGGFKLCBGHP];
            if (((0) < (local_1f0_1.mOwnerCharUID)) && (NIHMLEJJDJB))
            {
                bVar1 = this.LEKFEIDPLPI.ContainsKey(local_1f0_1.mOwnerCharUID);
                if (bVar1)
                {
                    local_1f0 = this.LEKFEIDPLPI[local_1f0_1.mOwnerCharUID];
                    auStack_130 = local_1f0;
                    GStack_2b0 = auStack_130;
                    this.UpdateCharDictInfo(GStack_2b0);
                }
            }
            local_1f0_1.mOwnerCharUID = 0;
            this.CLEAKNGIEPO[PGGFKLCBGHP] = local_1f0_1;
        }
        return;
    }

    public void RemoveEquip(int GBOFMIKHABF)
    {
        bool bVar1;
        bVar1 = this.NCKKMKJBGBI.ContainsKey(GBOFMIKHABF);
        if (!(bVar1))
        {
            return;
        }
        this.NCKKMKJBGBI.Remove(GBOFMIKHABF);
        return;
    }

    public GameDefine.CharEquipmentObj GetCharEquipObj(int GIJEBHDJGDL)
    {
        bool bVar1;
        bVar1 = this.OLHDGPCJKNI.ContainsKey(GIJEBHDJGDL);
        if (!(bVar1))
        {
            return new();
        }
        return this.OLHDGPCJKNI[GIJEBHDJGDL];
    }

    public void SetCollectionStoryRewardCount(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar1;
        int iVar2;
        object value;

        bVar1 = LKOBEGMOCCD.ContainsKey("story_remain_reward");
        if (bVar1)
        {
            value = LKOBEGMOCCD["story_remain_reward"];
            iVar2 = Convert.ToInt32(value);
            this._NPEAKMDAGME_k__BackingField = iVar2;
        }
        return;
    }

    public void SetSpecialMissionObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD;
        int index;
        SpecialMissionLogObj item;

        bVar2 = GDCDAPAAKAG.ContainsKey("special_mission_log_list");
        if (!(bVar2))
        {
            return;
        }
        this.mSpecialMissionObjList.Clear();
        this_00 = GDCDAPAAKAG["special_mission_log_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            LKOBEGMOCCD = this_00[index] as Dictionary<string, object>;
            item = ServerObjectParser.ParseSpecialMissionLogObj(LKOBEGMOCCD);
            if ((this.mSpecialMissionObjList) == (null))
            {
                break;
            }
            this.mSpecialMissionObjList.Add(item);
            index = (index) + (1);
        }
    }

    public void UpdateCharacterCostume(ref CharacterObj AOAMHCAMHJI)
    {
        EquipmentCostumeStr pGVar1;
        bool uVar3;
        EquipmentCostumeStr local_130;
        KeyValuePair<int, EquipmentCostumeStr> local_108;
        Dictionary<int, EquipmentCostumeStr>.Enumerator local_108_1;
        KeyValuePair<int, EquipmentCostumeStr> local_c0;
        Dictionary<int, EquipmentCostumeStr>.Enumerator auStack_88;

        pGVar1 = AOAMHCAMHJI.mEquipmentCostume;
        local_108_1 = this.CLEAKNGIEPO.GetEnumerator();
        auStack_88 = local_108_1;
        uVar3 = auStack_88.MoveNext();
        while (uVar3)
        {
            local_108 = auStack_88.Current;
            local_c0 = local_108;
            local_130 = local_c0.Value;
            if ((local_130.mOwnerCharUID) == (AOAMHCAMHJI.mUID))
            {
                local_108 = auStack_88.Current;
                local_c0 = local_108;
                local_130 = local_c0.Value;
                AOAMHCAMHJI.mEquipmentCostume = local_130;
                pGVar1.mUID = local_130.mUID;
                pGVar1.mTableID = local_130.mTableID;
            }
            uVar3 = auStack_88.MoveNext();
        }
        return;
    }

    public void UpdateCharDictInfo(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        ECHARACTER_STAT_TYPE FMDDJCAMENP;
        int GEKMACMCMKK;
        int iVar4;
        int iVar5;
        List<EquipmentObj> pLVar6;
        UserInfo pUVar7;
        CharacterObj pGVar8;
        Dictionary<int, int> this_00;
        Dictionary<int, CharacterObj> this_01;
        Dictionary<int, BattlePawnStatStr> this_02;
        CharacterObj GStack_450;
        EquipmentCostumeStr local_390;
        BattlePawnStatStr GStack_368;
        EquipmentCostumeStr local_2c8;
        CharacterObj GStack_2a0;
        CharacterObj auStack_1e0;
        CharacterObj GStack_120;

        this_01 = this.LEKFEIDPLPI;
        iVar1 = EANLOPNHBIE.mUID;
        auStack_1e0 = EANLOPNHBIE;
        GStack_120 = auStack_1e0;
        pGVar8 = GStack_120;
        this_01[iVar1] = pGVar8;
        iVar1 = EANLOPNHBIE.mUID;
        iVar5 = EANLOPNHBIE.mID;
        this_02 = this.LBDGDKCBKPH;
        iVar2 = EANLOPNHBIE.mLevel;
        iVar3 = EANLOPNHBIE.mEnchant_level;
        pLVar6 = this.GetInstalledEquips(iVar1);
        GStack_2a0 = EANLOPNHBIE;
        FMDDJCAMENP = this.GetCollectionEffectStat(GStack_2a0);
        GEKMACMCMKK = EANLOPNHBIE.mDirectionList.Count;
        iVar4 = EANLOPNHBIE.mUltimate_transcendence_level;
        local_2c8 = EANLOPNHBIE.mEquipmentCostume;
        local_390 = local_2c8;
        GStack_368 = UtilityClass.GetStat_Total(iVar5, iVar2, iVar3, pLVar6, FMDDJCAMENP, GEKMACMCMKK, local_390, iVar4);
        var GStack_120_1 = GStack_368;
        var pGVar8_1 = GStack_120_1;
        this_02[iVar1] = pGVar8_1;
        this_00 = this.PBGIILNFMJF;
        iVar1 = EANLOPNHBIE.mUID;
        iVar5 = EANLOPNHBIE.mID;
        iVar2 = EANLOPNHBIE.mLevel;
        iVar3 = EANLOPNHBIE.mEnchant_level;
        pUVar7 = UserInfo.Instance;
        pLVar6 = pUVar7.GetInstalledEquips(EANLOPNHBIE.mUID);
        GStack_120 = EANLOPNHBIE;
        GStack_450 = GStack_120;
        iVar4 = UIUtilityClass.GetTotalNormalSKillLv(GStack_450);
        iVar5 = UIUtilityClass.GetCombatPower(iVar5, iVar2, iVar3, pLVar6, iVar4, EANLOPNHBIE.mUltimate_transcendence_level);
        this_00[iVar1] = iVar5;
        return;
    }

    public GameDefine.ECHARACTER_STAT_TYPE GetCollectionEffectStat(CharacterObj EANLOPNHBIE)
    {
        ECHARACTER_STAT_TYPE GVar1;
        TableManager this_00;
        CharacterTableStr GStack_e8;
        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        GVar1 = GStack_e8.mCharacterStatType;
        if ((EANLOPNHBIE.mCharacterStatType) != (GameDefine.ECHARACTER_STAT_TYPE.NONE))
        {
            GVar1 = EANLOPNHBIE.mCharacterStatType;
        }
        return GVar1;
    }

    public List<GameDefine.EquipmentObj> GetInstalledEquips(int GIJEBHDJGDL)
    {
        int iVar1;
        List<EquipmentObj> this_00;
        bool uVar4;
        int index;
        EquipmentObj GStack_138;
        EquipmentObj auStack_f0;
        CharEquipmentObj GStack_a8;

        this_00 = new();
        GStack_a8 = this.GetCharEquipObj(GIJEBHDJGDL);
        if ((GStack_a8.mEquipment1Uid) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipment1Uid);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipment2Uid) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipment2Uid);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipment3Uid) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipment3Uid);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipment4Uid) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipment4Uid);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipment5Uid) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipment5Uid);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipment6Uid) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipment6Uid);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipmentAwaken_1) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipmentAwaken_1);
            this_00.Add(GStack_138);
        }
        if ((GStack_a8.mEquipmentAwaken_2) != (0))
        {
            GStack_138 = this.GetEquip(GStack_a8.mEquipmentAwaken_2);
            this_00.Add(GStack_138);
        }
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return this_00;
            }
            var GStack_a8_1 = this_00[index];
            auStack_f0 = GStack_a8_1;
            GStack_138 = new();
            uVar4 = auStack_f0.Equals(GStack_138);
            if (uVar4)
            {
                this_00.RemoveAt(index);
                index = (index) + (-(1));
            }
            index = (index) + (1);
        }
    }

    public EquipmentObj GetEquip(int AHJAPNIPEPO)
    {
        bool bVar1;
        bVar1 = this.NCKKMKJBGBI.ContainsKey(AHJAPNIPEPO);
        if (!(bVar1))
        {
            return new();
        }
        return this.NCKKMKJBGBI[AHJAPNIPEPO];
    }

    public void UpdateCharDictInfoAll()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        ECHARACTER_STAT_TYPE FMDDJCAMENP;
        int GEKMACMCMKK;
        int iVar4;
        int iVar5;
        bool uVar6;
        List<EquipmentObj> pLVar7;
        UserInfo pUVar8;
        Dictionary<int, BattlePawnStatStr> this_00;
        Dictionary<int, int> this_01;

        Dictionary<int, CharacterObj>.Enumerator DStack_3a8;
        KeyValuePair<int, CharacterObj> DStack_3a8_1;
        CharacterObj GStack_2c8;
        KeyValuePair<int, CharacterObj> auStack_208;
        Dictionary<int, CharacterObj>.Enumerator auStack_140;

        DStack_3a8 = this.LEKFEIDPLPI.GetEnumerator();
        auStack_140 = DStack_3a8;
        uVar6 = auStack_140.MoveNext();
        while (true)
        {
            if (!uVar6)
            {
                return;
            }
            this_00 = this.LBDGDKCBKPH;
            DStack_3a8_1 = auStack_140.Current;
            auStack_208 = DStack_3a8_1;
            var aiStack_468 = auStack_208.Value;
            iVar3 = aiStack_468.mUID;
            var auStack_530 = auStack_140.Current;
            auStack_208 = auStack_530;
            var auStack_5f0 = auStack_208.Value;
            iVar2 = auStack_5f0.mID;
            var auStack_6b8 = auStack_140.Current;
            auStack_208 = auStack_6b8;
            var auStack_778 = auStack_208.Value;
            iVar1 = auStack_778.mLevel;
            var auStack_840 = auStack_140.Current;
            auStack_208 = auStack_840;
            var auStack_900 = auStack_208.Value;
            iVar5 = auStack_900.mEnchant_level;
            var auStack_9c8 = auStack_140.Current;
            auStack_208 = auStack_9c8;
            var aiStack_a88 = auStack_208.Value;
            pLVar7 = this.GetInstalledEquips(aiStack_a88.mUID);
            var auStack_b50 = auStack_140.Current;
            auStack_208 = auStack_b50;
            var auStack_c10 = auStack_208.Value;
            var GStack_cd0 = auStack_c10;
            FMDDJCAMENP = this.GetCollectionEffectStat(GStack_cd0);
            var auStack_d98 = auStack_140.Current;
            auStack_208 = auStack_d98;
            var auStack_e58 = auStack_208.Value;
            GEKMACMCMKK = auStack_e58.mDirectionList.Count;
            var auStack_f20 = auStack_140.Current;
            auStack_208 = auStack_f20;
            var auStack_fe0 = auStack_208.Value;
            GStack_2c8 = auStack_fe0;
            var auStack_1008 = GStack_2c8.mEquipmentCostume;
            var auStack_10d0 = auStack_140.Current;
            auStack_208 = auStack_10d0;
            var auStack_1190 = auStack_208.Value;
            iVar4 = auStack_1190.mUltimate_transcendence_level;
            var auStack_1260 = auStack_1008;
            var GStack_1230 = UtilityClass.GetStat_Total(iVar2, iVar1, iVar5, pLVar7, FMDDJCAMENP, GEKMACMCMKK, auStack_1260, iVar4);
            var GStack_1328 = GStack_1230;
            this_00[iVar3] = GStack_1328;
            this_01 = this.PBGIILNFMJF;
            var GStack_1328_1 = auStack_140.Current;
            auStack_208 = GStack_1328_1;
            var aiStack_13e8 = auStack_208.Value;
            iVar3 = aiStack_13e8.mUID;
            var auStack_14b0 = auStack_140.Current;
            auStack_208 = auStack_14b0;
            var auStack_1570 = auStack_208.Value;
            iVar2 = auStack_1570.mID;
            var auStack_1638 = auStack_140.Current;
            auStack_208 = auStack_1638;
            var auStack_16f8 = auStack_208.Value;
            iVar1 = auStack_16f8.mLevel;
            var auStack_17c0 = auStack_140.Current;
            auStack_208 = auStack_17c0;
            var auStack_1880 = auStack_208.Value;
            iVar5 = auStack_1880.mEnchant_level;
            pUVar8 = UserInfo.Instance;
            var auStack_1948 = auStack_140.Current;
            auStack_208 = auStack_1948;
            var aiStack_1a08 = auStack_208.Value;
            pLVar7 = pUVar8.GetInstalledEquips(aiStack_1a08.mUID);
            var auStack_1ad0 = auStack_140.Current;
            auStack_208 = auStack_1ad0;
            var auStack_1b90 = auStack_208.Value;
            var GStack_1c50 = auStack_1b90;
            iVar4 = UIUtilityClass.GetTotalNormalSKillLv(GStack_1c50);
            var auStack_1d18 = auStack_140.Current;
            auStack_208 = auStack_1d18;
            var auStack_1dd8 = auStack_208.Value;
            iVar5 = UIUtilityClass.GetCombatPower(iVar2, iVar1, iVar5, pLVar7, iVar4, auStack_1dd8.mUltimate_transcendence_level);
            if ((this_01) == (null))
            {
                break;
            }
            this_01[iVar3] = iVar5;
            uVar6 = auStack_140.MoveNext();
        }
    }

    public void UpdateCharEquip(GameDefine.CharEquipmentObj HFIKGAKHIAM)
    {
        bool bVar1;
        CharacterObj GStack_1f0;
        GameDefine.CharEquipmentObj local_130;

        bVar1 = this.OLHDGPCJKNI.ContainsKey(HFIKGAKHIAM.mUid);
        if (!(bVar1))
        {
            local_130 = new();
            this.OLHDGPCJKNI.Add(HFIKGAKHIAM.mUid, local_130);
        }
        local_130 = HFIKGAKHIAM;
        this.OLHDGPCJKNI[HFIKGAKHIAM.mUid] = local_130;
        bVar1 = this.LEKFEIDPLPI.ContainsKey(HFIKGAKHIAM.mUid);
        if (bVar1)
        {
            var local_130_1 = this.LEKFEIDPLPI[HFIKGAKHIAM.mUid];
            GStack_1f0 = local_130_1;
            this.UpdateCharDictInfo(GStack_1f0);
        }
        return;
    }

    public void UpdateCostumeAll(List<object> EEKDBHKPEJG)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        Dictionary<int, EquipmentCostumeStr> this_00;
        EquipmentCostumeStr GStack_b0;
        EquipmentCostumeStr GStack_88;

        this.CLEAKNGIEPO.Clear();
        index = 0;
        while (true)
        {
            iVar2 = EEKDBHKPEJG.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            GDCDAPAAKAG = EEKDBHKPEJG[index] as Dictionary<string, object>;
            GStack_b0 = ServerObjectParser.ParseCostumeObj(GDCDAPAAKAG);
            this_00 = this.CLEAKNGIEPO;
            if ((this_00) == (null))
            {
                break;
            }
            GStack_88 = GStack_b0;
            this_00.Add(GStack_b0.mUID, GStack_88);
            index = (index) + (1);
        }
    }

    public void UpdateEquipmentList(List<object> MGJDLBKDBCA)
    {
        int iVar2;
        Dictionary<string, object> MGNOGPGEAGL;
        int index;
        EquipmentObj GStack_88;

        if ((MGJDLBKDBCA) != (null))
        {
            this.NCKKMKJBGBI.Clear();
            iVar2 = MGJDLBKDBCA.Count;
            if ((0) < (iVar2))
            {
                index = 0;
                do
                {
                    MGNOGPGEAGL = MGJDLBKDBCA[index] as Dictionary<string, object>;
                    GStack_88 = this.UpdateEquipment(MGNOGPGEAGL);
                    index = (index) + (1);
                    iVar2 = MGJDLBKDBCA.Count;
                } while ((index) < (iVar2));
            }
        }
        return;
    }

    public EquipmentObj UpdateEquipment(Dictionary<string, object> MGNOGPGEAGL)
    {
        EquipmentObj local_118;
        EquipmentObj local_88;

        local_118 = ServerObjectParser.ParseEquipmentObj(MGNOGPGEAGL);
        local_88 = local_118;
        this.NCKKMKJBGBI[local_118.mUID] = local_88;
        return local_118;
    }

    internal void ResetGuildWarCharacterDie()
    {
        throw new NotImplementedException();
    }

    public List<UserCharacterSkillStr> GetSkillInfos(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        int uVar3;
        int iVar4;
        List<int> this_00;
        List<UserCharacterSkillStr> this_01;
        TableManager this_02;
        UserCharacterSkillStr GVar6;
        int[] pIVar7;
        CharacterTableStr GStack_1d0;

        this_00 = new();
        uVar3 = 0;
        while (true)
        {
            if ((EANLOPNHBIE.mSkillLevels.Length) <= (uVar3))
            {
                break;
            }
            pIVar7 = EANLOPNHBIE.mSkillLevels;
            this_00.Add(pIVar7[uVar3]);
            uVar3 = (uVar3) + (1);
        }
        this_01 = new();
        if ((0) < (EANLOPNHBIE.mSkill_leader))
        {
            this_01.Add(new() { mLevel = EANLOPNHBIE.mSkill_leader_level, mNaturalTypeEnum = ESKILL_NATURAL_TYPE.LEADER_SKILL });
        }
        if ((0) < (EANLOPNHBIE.mID))
        {
            this_02 = TableManager.Instance;
            GStack_1d0 = this_02.GetCharacterTable(EANLOPNHBIE.mID);
            iVar1 = GStack_1d0.mSkillInfoList.Count;
            if ((0) < (iVar1))
            {
                iVar1 = 0;
                do
                {
                    iVar2 = this_01.Count;
                    if ((iVar1) < (iVar2))
                    {
                        GVar6 = this_01[iVar1];
                        var auVar10 = GStack_1d0.mSkillInfoList[iVar1];
                        var uVar3_1 = auVar10.mNaturalTypeEnum;
                        if ((uVar3_1) == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
                        {
                            iVar2 = this_00.Count;
                            if ((iVar1) < (iVar2))
                            {
                                uVar3 = this_00[iVar1];
                                GVar6.mLevel = uVar3;
                            }
                            else
                            {
                                GVar6.mLevel = 1;
                            }
                        }
                        else if (uVar3_1 == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                        {
                            GVar6.mLevel = EANLOPNHBIE.mSkill_leader_level;
                        }
                        GVar6.mNaturalTypeEnum = auVar10.mNaturalTypeEnum;
                        this_01[iVar1] = GVar6;
                    }
                    else
                    {
                        var auVar10 = GStack_1d0.mSkillInfoList[iVar1];
                        var uVar3_1 = auVar10.mNaturalTypeEnum;
                        if ((uVar3_1) == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
                        {
                            iVar2 = this_00.Count;
                            if ((iVar1) < (iVar2))
                            {
                                uVar3 = this_00[iVar1];
                            }
                            else
                            {
                                uVar3 = 1;
                            }
                        }
                        else if (uVar3_1 == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                        {
                            uVar3 = EANLOPNHBIE.mSkill_leader_level;
                        }
                        else
                        {
                            uVar3 = 0;
                        }
                        this_01.Add(new() { mNaturalTypeEnum = uVar3_1, mLevel = uVar3 });
                    }
                    iVar1 = (iVar1) + (1);
                    iVar4 = GStack_1d0.mSkillInfoList.Count;
                } while ((iVar1) < (iVar4));
            }
        }
        return this_01;
    }

    public void SetGuildAttendanceObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        Dictionary<string, object> LKOBEGMOCCD_00;
        UserInfo pPVar3;
        UserInfo pPVar4;
        UserInfo pPVar5;
        int iVar3;
        GameDefine.GuildAttendanceObj GVar4;

        bVar2 = LKOBEGMOCCD.ContainsKey("guild_attendance_obj");
        if (!(bVar2))
        {
            return;
        }
        LKOBEGMOCCD_00 = LKOBEGMOCCD["guild_attendance_obj"] as Dictionary<string, object>;
        GVar4 = ServerObjectParser.ParseGuildAttendanceObj(LKOBEGMOCCD_00);
        this._EADDCIFMHPB_k__BackingField = GVar4;
        pPVar3 = UserInfo.Instance;
        if ((pPVar3._EADDCIFMHPB_k__BackingField.mIsAttend) != (false))
        {
            pPVar4 = UserInfo.Instance;
            if ((pPVar4._EADDCIFMHPB_k__BackingField.mIsReward) == (false))
            {
                pPVar5 = UserInfo.Instance;
                iVar3 = 0;
                pPVar5.GuildAttend = iVar3;
                return;
            }
        }
        pPVar5 = UserInfo.Instance;
        iVar3 = 1;
        pPVar5.GuildAttend = iVar3;
        return;
    }

    public GameDefine.ESORT_DIRECTION LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE EODEHPPLFGM)
    {
        LocalPlayerData.Type OMFLOJFMKNO;
        GameDefine.ESORT_DIRECTION GVar2;

        if (EODEHPPLFGM == (GameDefine.ECHARACTER_MATERIAL_TYPE.NONE))
        {
            OMFLOJFMKNO = LocalPlayerData.Type.SORT_DIRECTION_CHAR;
        }
        else
        {
            OMFLOJFMKNO = LocalPlayerData.Type.SORT_DIRECTION_MAT;
        }
        GVar2 = (ESORT_DIRECTION)LocalPlayerData.GetInt(OMFLOJFMKNO);
        return GVar2;
    }

    public GameDefine.ESORT_ORDER LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE EODEHPPLFGM)
    {
        LocalPlayerData.Type OMFLOJFMKNO;
        GameDefine.ESORT_ORDER GVar2;
        if (EODEHPPLFGM == (GameDefine.ECHARACTER_MATERIAL_TYPE.NONE))
        {
            OMFLOJFMKNO = LocalPlayerData.Type.SORT_ORDER_CHAR;
        }
        else
        {
            if (EODEHPPLFGM == (GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL))
            {
                OMFLOJFMKNO = LocalPlayerData.Type.SORT_ORDER_MAT;
            }
            else
            {
                OMFLOJFMKNO = LocalPlayerData.Type.SORT_ORDER_EXPEDITION_ONLY;
            }
        }
        GVar2 = (ESORT_ORDER)LocalPlayerData.GetInt(OMFLOJFMKNO);
        return GVar2;
    }

    public CharacterObj[] GetCharObjs()
    {
        List<CharacterObj> this_00;
        bool uVar1;
        CharacterObj[] pGVar2;
        CharacterObj auStack_458;
        Dictionary<int, CharacterObj>.Enumerator DStack_398;
        KeyValuePair<int, CharacterObj> auStack_2b8;
        Dictionary<int, CharacterObj>.Enumerator auStack_1f0;
        CharacterObj GStack_110;

        this_00 = new();
        DStack_398 = this.LEKFEIDPLPI.GetEnumerator();
        auStack_1f0 = DStack_398;
        uVar1 = auStack_1f0.MoveNext();
        while (uVar1)
        {
            var DStack_398_kv = auStack_1f0.Current;
            auStack_2b8 = DStack_398_kv;
            auStack_458 = auStack_2b8.Value;
            GStack_110 = auStack_458;
            this_00.Add(GStack_110);
            uVar1 = auStack_1f0.MoveNext();
        }
        pGVar2 = this_00.ToArray();
        return pGVar2;
    }

    public List<MailBoxObj> GetFriendMailBoxList()
    {
        List<MailBoxObj> pLVar2;

        pLVar2 = this.LMEKNIJADLN;
        pLVar2 = pLVar2.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mGoodsType == EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        return pLVar2;
    }

    public List<MailBoxObj> GetNormalMailBoxList()
    {
        List<MailBoxObj> pLVar2;

        pLVar2 = this.LMEKNIJADLN;
        pLVar2 = pLVar2.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mGoodsType != EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        return pLVar2;
    }

    public List<ArrangedChar> LoadArrangedChars(bool OKJDLOFEDGK)
    {
        List<ArrangedChar> pLVar1;
        pLVar1 = this.NMKJEBAPNAP.Load(OKJDLOFEDGK);
        return pLVar1;
    }

    public void SaveSortDirection(GameDefine.ESORT_DIRECTION NJCBOPDJKFA, GameDefine.ECHARACTER_MATERIAL_TYPE EODEHPPLFGM)
    {
        LocalPlayerData.Type OMFLOJFMKNO;

        if (EODEHPPLFGM == (GameDefine.ECHARACTER_MATERIAL_TYPE.NONE))
        {
            OMFLOJFMKNO = LocalPlayerData.Type.SORT_DIRECTION_CHAR;
        }
        else
        {
            OMFLOJFMKNO = LocalPlayerData.Type.SORT_DIRECTION_MAT;
        }
        LocalPlayerData.SetData_3(OMFLOJFMKNO, (int)NJCBOPDJKFA);
        return;
    }

    public void UpdateMailBoxList(List<object> LCGELDNLNJM)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        List<MailBoxObj> this_00;
        MailBoxObj auStack_180;
        MailBoxObj GStack_120;
        MailBoxObj GStack_c0;

        if ((LCGELDNLNJM) != (null))
        {
            this.LMEKNIJADLN.Clear();
            iVar2 = LCGELDNLNJM.Count;
            if ((0) < (iVar2))
            {
                index = 0;
                do
                {
                    GDCDAPAAKAG = LCGELDNLNJM[index] as Dictionary<string, object>;
                    GStack_120 = ServerObjectParser.ParseMailBoxObj(GDCDAPAAKAG);
                    this_00 = this.LMEKNIJADLN;
                    auStack_180 = GStack_120;
                    GStack_c0 = auStack_180;
                    this_00.Add(GStack_c0);
                    index = (index) + (1);
                    iVar2 = LCGELDNLNJM.Count;
                } while ((index) < (iVar2));
            }
            iVar2 = this.LMEKNIJADLN.Count;
            this._ICMNGEJBDDB_k__BackingField = iVar2;
        }
        return;
    }

    public int GetGoodsCount(EGAME_GOODS_TYPE EODEHPPLFGM)
    {
        GuildWarManager pGVar1;
        string message;
        int local_64;

        switch (EODEHPPLFGM)
        {
            case EGAME_GOODS_TYPE.GOLD:
                local_64 = this._JDNDEJEMJON_k__BackingField.mGoldTotal;
                break;
            case EGAME_GOODS_TYPE.ELYON:
                local_64 = this._JDNDEJEMJON_k__BackingField.mElyonTotal;
                break;
            case EGAME_GOODS_TYPE.PVP_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mPvpTicket;
                break;
            case EGAME_GOODS_TYPE.PVE_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mPveTicket;
                break;
            case EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mNormalSummonTicket;
                break;
            case EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mHighSummonTicket;
                break;
            case EGAME_GOODS_TYPE.FRIENDSHIP_POINT:
                local_64 = this._JDNDEJEMJON_k__BackingField.mFriendshipPoint;
                break;
            case EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mLegendSummonTicket;
                break;
            case EGAME_GOODS_TYPE.CHALLENGE_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mChallenge;
                break;
            case EGAME_GOODS_TYPE.HONOR_POINT:
                local_64 = this._JDNDEJEMJON_k__BackingField.mHonorPoint;
                break;
            case EGAME_GOODS_TYPE.ROOK_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mRookSummonTicket;
                break;
            case EGAME_GOODS_TYPE.BISHOP_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mBishopSummonTicket;
                break;
            case EGAME_GOODS_TYPE.KING_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mKingSummonTicket;
                break;
            case EGAME_GOODS_TYPE.KNIGHT_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mKnightSummonTicket;
                break;
            case EGAME_GOODS_TYPE.QUEEN_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mQueenSummonTicket;
                break;
            case EGAME_GOODS_TYPE.ANCIENT_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mAncientSummonTicket;
                break;
            case EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mAncientRunePoint;
                break;
            case EGAME_GOODS_TYPE.FRIENDLY_MATCH_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mFriendlyMatchTicket;
                break;
            case EGAME_GOODS_TYPE.FOURSTAR_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mFourstarSummonTicket;
                break;
            case EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mEquipChallenge;
                break;
            case EGAME_GOODS_TYPE.SEAL_OF_MOONLIGHT:
                local_64 = this._JDNDEJEMJON_k__BackingField.mSealOfMoonlightTicket;
                break;
            case EGAME_GOODS_TYPE.SEAL_OF_FLAME:
                local_64 = this._JDNDEJEMJON_k__BackingField.mSealOfFlameTicket;
                break;
            case EGAME_GOODS_TYPE.SEAL_OF_AQUA:
                local_64 = this._JDNDEJEMJON_k__BackingField.mSealOfAquaTicket;
                break;
            case EGAME_GOODS_TYPE.SEAL_OF_PLANT:
                local_64 = this._JDNDEJEMJON_k__BackingField.mSealOfPlantTicket;
                break;
            case EGAME_GOODS_TYPE.SEAL_OF_SUN:
                local_64 = this._JDNDEJEMJON_k__BackingField.mSealOfSunTicket;
                break;
            case EGAME_GOODS_TYPE.GUILD_WAR_STONE_TICKET:
                pGVar1 = GuildWarManager.Instance;
                var local_a0 = pGVar1.GetGuildBattleCommonInfo();
                local_64 = local_a0.mStoneTicket;
                break;
            case EGAME_GOODS_TYPE.GUILD_WAR_GOD_TICKET:
                pGVar1 = GuildWarManager.Instance;
                local_a0 = pGVar1.GetGuildBattleCommonInfo();
                local_64 = local_a0.mGodTicket;
                break;
            case EGAME_GOODS_TYPE.GUILD_WAR_COIN:
                local_64 = this._JDNDEJEMJON_k__BackingField.mGuildWarCoin;
                break;
            case EGAME_GOODS_TYPE.MORIA_PIECE:
                local_64 = this._JDNDEJEMJON_k__BackingField.mMoriaPiece;
                break;
            default:
                var local_a0_1 = EODEHPPLFGM;
                message = UtilityClass.StrFormat("{0} í??ì??ì?´ ì??ì??", local_a0_1);
                LogClass.DebugLogError(message, null);
                local_64 = 0;
                break;
            case EGAME_GOODS_TYPE.FIVESTAR_SELECT_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mFiveStarSelectSummonTicket;
                break;
            case EGAME_GOODS_TYPE.SOUL_STONE:
                local_64 = this._JDNDEJEMJON_k__BackingField.mSoulStone;
                break;
            case EGAME_GOODS_TYPE.DIMENSION_ENERGY:
                local_64 = this._JDNDEJEMJON_k__BackingField.mEnergyOfDimensionTotal;
                break;
            case EGAME_GOODS_TYPE.MOON_PIECE:
                local_64 = this._JDNDEJEMJON_k__BackingField.mPieceOfStar;
                break;
            case EGAME_GOODS_TYPE.FOURSTAR_SELECT_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mFourStarSelectSummonTicket;
                break;
            case EGAME_GOODS_TYPE.LEGEND_SELECT_SUMMON_TICKET:
                local_64 = this._JDNDEJEMJON_k__BackingField.mLegendarySelectSummonTicket;
                break;
            case EGAME_GOODS_TYPE.EVENT_CASH:
                local_64 = this._JDNDEJEMJON_k__BackingField.mEventCash;
                break;
            case EGAME_GOODS_TYPE.LEGEND_MORIA_PIECE:
                local_64 = this._JDNDEJEMJON_k__BackingField.mLegendMoriaPiece;
                break;
            case EGAME_GOODS_TYPE.KIRKE_PIECE:
                local_64 = this._JDNDEJEMJON_k__BackingField.mKirkePiece;
                break;
            case EGAME_GOODS_TYPE.DIMENSION_ENERGY_ATTACK:
                local_64 = this._JDNDEJEMJON_k__BackingField.mEnergyOfDimensionAttack;
                break;
        }
        return local_64;
    }

    public DungeonEnterLimitLogObj GetDungeonEnterLimitObj(int DACPJPKFMAG)
    {
        bool bVar1;

        bVar1 = this.DJFMOIHOJAA.ContainsKey(DACPJPKFMAG);
        if (!(bVar1))
        {
            return new();
        }
        return this.DJFMOIHOJAA[DACPJPKFMAG];
    }


    public GmsHotTimeEventObj GetGmsHotTimeEvent(ChapterType JDCJBJBCGMH, GmsHotTimeEventObj.eEVENT_TYPE ALHMLDMIHHA)
    {
        TableManager this_01;
        GameInfo pGVar1;
        List<GmsHotTimeEventObj> this_03;
        GmsHotTimeEventObj.eEVENT_TYPE piVar2;
        CronustowerStr GStack_178;
        StageStr local_148;

        piVar2 = ALHMLDMIHHA;
        var eEventType = piVar2;
        var eChapterType = JDCJBJBCGMH;
        if ((JDCJBJBCGMH) == (GameDefine.ChapterType.Cronous))
        {
            if ((piVar2) != GmsHotTimeEventObj.eEVENT_TYPE.EXP)
            {
                if ((piVar2) != GmsHotTimeEventObj.eEVENT_TYPE.GOLD)
                {
                    if ((piVar2) == GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA)
                    {
                        pGVar1 = GameInfo.Instance;
                        local_148 = pGVar1.CurrentStage;
                        if ((local_148.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
                        {
                            return new();
                        }
                    }
                    this_03 = this.IAHLOHJOPAJ;
                    return this_03.Find((CACHONLFJEH) => CACHONLFJEH.mDungeon_chapter_type == eChapterType && CACHONLFJEH.mEvent_type == eEventType);
                }
            }
            this_01 = TableManager.Instance;
            pGVar1 = GameInfo.Instance;
            local_148 = pGVar1.CurrentStage;
            GStack_178 = this_01.GetCronustowerInfo(local_148.mID);
            if ((GStack_178.mIsHidden) != (1))
            {
                if ((piVar2) == GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA)
                {
                    pGVar1 = GameInfo.Instance;
                    local_148 = pGVar1.CurrentStage;
                    if ((local_148.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
                    {
                        return new();
                    }
                }
                this_03 = this.IAHLOHJOPAJ;
                return this_03.Find((CACHONLFJEH) => CACHONLFJEH.mDungeon_chapter_type == eChapterType && CACHONLFJEH.mEvent_type == eEventType);
            }
            return new();
        }
        else
        {
            if ((piVar2) == GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA)
            {
                pGVar1 = GameInfo.Instance;
                local_148 = pGVar1.CurrentStage;
                if ((local_148.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET)
                {
                    return new();
                }
            }
            this_03 = this.IAHLOHJOPAJ;
            return this_03.Find((CACHONLFJEH) => CACHONLFJEH.mDungeon_chapter_type == eChapterType && CACHONLFJEH.mEvent_type == eEventType);
        }
    }


    public int GetMaxEquipCount()
    {
        return this.ALLJPPADCJC.mEquipmentSlotNum;
    }

    public int GetMaxRelicCount()
    {
        return this.ALLJPPADCJC.mRelicSlotNum;
    }

    public EquipmentObj[] GetUnInstalledEquips_1(GameDefine.EQUIPMENT_TYPE OGFDFNAAFMB)
    {
        EquipmentObj[] pGVar1;
        List<EquipmentObj> this_00;
        TableManager this_01;
        int uVar3;
        EquipmentMainStr GStack_c8;

        pGVar1 = this.GetSortedEquips(GameDefine.EEQUIPMENT_SET_TYPE.NONE);
        this_00 = new();
        uVar3 = 0;
        do
        {
            if ((pGVar1.Length) <= (uVar3))
            {
                pGVar1 = this_00.ToArray();
                return pGVar1;
            }
            if ((pGVar1[uVar3].mUse_char_uid) == (0))
            {
                this_01 = TableManager.Instance;
                GStack_c8 = this_01.GetEquipmentMainTable(pGVar1[uVar3].mID);
                if ((GStack_c8.mEquipmentType) == (OGFDFNAAFMB))
                {
                    var auStack_110 = pGVar1[uVar3];
                    var GStack_c8_1 = auStack_110;
                    this_00.Add(GStack_c8_1);
                }
            }
            uVar3 = (uVar3) + (1);
        } while (true);
    }

    public List<int> GetCollectionIdList()
    {
        return this.DFINMEBOOEG;
    }

    public void AddNewChar(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        CharacterObj GStack_1c0;
        CharacterObj GStack_100;

        bVar1 = this.LEKFEIDPLPI.ContainsKey(EANLOPNHBIE.mUID);
        if (!(bVar1))
        {
            GStack_100 = EANLOPNHBIE;
            this.AddCharGroupIDDirectionList(GStack_100);
            GStack_1c0 = EANLOPNHBIE;
            this.AddCharDictInfo(GStack_1c0);
            this.NMKJEBAPNAP.AddNewChar(EANLOPNHBIE.mUID);
            this.AllCharDirectionSetting(this.MAGPJIILIKG);
            iVar2 = this.LEKFEIDPLPI.Count;
            if ((9) < (iVar2))
            {
                Achievement.Clear(0x15);
            }
        }
        return;
    }

    public void AddCharDictInfo(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        ECHARACTER_STAT_TYPE FMDDJCAMENP;
        int GEKMACMCMKK;
        int iVar4;
        int iVar5;
        List<EquipmentObj> pLVar6;
        UserInfo pUVar7;
        CharacterObj value;
        Dictionary<int, int> this_00;
        Dictionary<int, CharacterObj> this_01;
        Dictionary<int, BattlePawnStatStr> this_02;
        CharacterObj GStack_450;
        EquipmentCostumeStr local_390;
        BattlePawnStatStr GStack_368;
        EquipmentCostumeStr local_2c8;
        CharacterObj GStack_2a0;
        CharacterObj auStack_1e0;
        CharacterObj GStack_120;
        BattlePawnStatStr pGVar8;

        this_01 = this.LEKFEIDPLPI;
        iVar1 = EANLOPNHBIE.mUID;
        auStack_1e0 = EANLOPNHBIE;
        GStack_120 = auStack_1e0;
        value = GStack_120;
        this_01.Add(iVar1, value);
        iVar1 = EANLOPNHBIE.mUID;
        iVar5 = EANLOPNHBIE.mID;
        this_02 = this.LBDGDKCBKPH;
        iVar2 = EANLOPNHBIE.mLevel;
        iVar3 = EANLOPNHBIE.mEnchant_level;
        pLVar6 = this.GetInstalledEquips(iVar1);
        GStack_2a0 = EANLOPNHBIE;
        FMDDJCAMENP = GetCollectionEffectStat(GStack_2a0);
        GEKMACMCMKK = EANLOPNHBIE.mDirectionList.Count;
        iVar4 = EANLOPNHBIE.mUltimate_transcendence_level;
        local_2c8 = EANLOPNHBIE.mEquipmentCostume;
        local_390 = local_2c8;
        GStack_368 = UtilityClass.GetStat_Total(iVar5, iVar2, iVar3, pLVar6, FMDDJCAMENP, GEKMACMCMKK, local_390, iVar4);
        var GStack_120_stat = GStack_368;
        pGVar8 = GStack_120_stat;
        this_02.Add(iVar1, pGVar8);
        this_00 = this.PBGIILNFMJF;
        iVar1 = EANLOPNHBIE.mUID;
        iVar5 = EANLOPNHBIE.mID;
        iVar2 = EANLOPNHBIE.mLevel;
        iVar3 = EANLOPNHBIE.mEnchant_level;
        pUVar7 = UserInfo.Instance;
        pLVar6 = pUVar7.GetInstalledEquips(EANLOPNHBIE.mUID);
        GStack_120 = EANLOPNHBIE;
        GStack_450 = GStack_120;
        iVar4 = UIUtilityClass.GetTotalNormalSKillLv(GStack_450);
        iVar5 = UIUtilityClass.GetCombatPower(iVar5, iVar2, iVar3, pLVar6, iVar4, EANLOPNHBIE.mUltimate_transcendence_level);
        this_00.Add(iVar1, iVar5);
        return;
    }

    public bool AddCharGroupIDDirectionList(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        TableManager this_00;
        List<int> pLVar2;
        int item;
        int key;
        CharacterTableStr GStack_f8;

        this_00 = TableManager.Instance;
        GStack_f8 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        item = GStack_f8.mAttackRangeTableID;
        key = GStack_f8.mCharacterGroupUID;
        bVar1 = this.MAGPJIILIKG.ContainsKey(key);
        if (bVar1)
        {
            pLVar2 = this.MAGPJIILIKG[key];
            bVar1 = pLVar2.Contains(item);
            if (bVar1)
            {
                return false;
            }
            pLVar2 = this.MAGPJIILIKG[key];
            pLVar2.Add(item);
        }
        else
        {
            pLVar2 = new();
            pLVar2.Add(item);
            this.MAGPJIILIKG.Add(key, pLVar2);
        }
        return true;
    }

    public void AddNewEquip(EquipmentObj DKEENLDPPDI)
    {
        int key;
        bool bVar1;
        string message;
        Dictionary<int, EquipmentObj> this_00;
        EquipmentObj auStack_d0;
        EquipmentObj local_88;

        bVar1 = this.NCKKMKJBGBI.ContainsKey(DKEENLDPPDI.mUID);
        if (bVar1)
        {
            message = string.Concat("Equipment with provided UID already exists : ", DKEENLDPPDI.mUID);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            this_00 = this.NCKKMKJBGBI;
            key = DKEENLDPPDI.mUID;
            auStack_d0 = DKEENLDPPDI;
            local_88 = auStack_d0;
            this_00.Add(key, local_88);
            this.NMKJEBAPNAP.AddNewEquip(DKEENLDPPDI.mUID);
        }
        return;
    }

    public void AllCharDirectionSetting(Dictionary<int, List<int>> IOGPDGMAHAP)
    {
        int key;
        bool bVar1;
        CharacterObj[] pGVar2;
        TableManager this_00;
        List<int> this_01;
        int key_00;
        Dictionary<int, CharacterObj> this_02;
        uint uVar5;
        CharacterObj auStack_318;
        CharacterObj auStack_2a0;
        CharacterObj auStack_198;
        CharacterObj auStack_120;

        auStack_198 = new();
        bVar1 = EditorGameOption.IsBattleToolMode;
        if (!(bVar1))
        {
            pGVar2 = this.GetCharObjs();
            uVar5 = 0;
            while (true)
            {
                if ((pGVar2.Length) <= (uVar5))
                {
                    break;
                }
                this_00 = TableManager.Instance;
                var auStack_120_ct = this_00.GetCharacterTable(pGVar2[uVar5].mID);
                if (auStack_120_ct.mMaterial_type == EMATERIAL_TYPE.NORMAL)
                {
                    key_00 = auStack_120_ct.mCharacterGroupUID;
                    auStack_120 = this.LEKFEIDPLPI[pGVar2[uVar5].mUID];
                    auStack_198 = auStack_120;
                    bVar1 = IOGPDGMAHAP.ContainsKey(key_00);
                    if (bVar1)
                    {
                        this_01 = IOGPDGMAHAP[key_00];
                        auStack_2a0 = auStack_198;
                        auStack_2a0.mDirectionList = this_01;
                        this.UpdateCharDictInfo(auStack_2a0);
                    }
                    else
                    {
                        LogClass.DebugLogWarning("Character group UID does not exist in provided character group table", null);
                        this_01 = new();
                    }
                    this_02 = this.LEKFEIDPLPI;
                    key = pGVar2[uVar5].mUID;
                    auStack_318 = auStack_198;
                    auStack_120 = auStack_318;
                    auStack_120.mDirectionList = this_01;
                    this_02[key] = auStack_120;
                }
                uVar5 = (uVar5) + (1);
            }
        }
        return;
    }

    public List<int> GetNewChars()
    {
        List<int> pLVar1;
        pLVar1 = this.NMKJEBAPNAP.GetNewChars();
        return pLVar1;
    }

    public List<int> GetNewEquips()
    {
        List<int> pLVar1;
        pLVar1 = this.NMKJEBAPNAP.GetNewEquips();
        return pLVar1;
    }

    public void ClearAllNewChar()
    {
        this.NMKJEBAPNAP.ClearAllNewChar();
        return;
    }

    public void ClearAllNewCostume()
    {
        this.NMKJEBAPNAP.ClearAllNewCostume();
        return;
    }

    public void ClearAllNewEquip()
    {
        this.NMKJEBAPNAP.ClearAllNewEquip();
        return;
    }

    public CharacterObj GetCharObj(int CNAIDFPLCIP)
    {
        bool bVar1;
        string message;
        int local_34;

        bVar1 = this.HasChar(CNAIDFPLCIP);
        if (bVar1)
        {
            return this.LEKFEIDPLPI[CNAIDFPLCIP];
        }
        local_34 = CNAIDFPLCIP;
        message = string.Concat("Error GetChar() : ", local_34.ToString());
        LogClass.DebugLogError(message, null);
        return new();
    }

    public CharacterObj[] GetSortedChars(GameDefine.ESORT_ORDER HJPNBNKHEJO, GameDefine.ESORT_DIRECTION NJCBOPDJKFA, bool EILOKOENKME, bool ICOAJJLHLFO, Comparison<CharacterObj> COFEIKAIEIL, ELEGEND_CHAR_TYPE INNLCCEGGAC)
    {
        ESORT_DIRECTION uVar1;
        byte bVar2;
        bool bVar3;
        int index;
        List<CharacterObj> this_01;
        CharacterObj[] pGVar4;
        GameInfo this_02;
        RealTimePvPManager this_03;
        TableManager this_04;
        RealTimePvPManager pAVar5;
        List<int> pLVar6;
        CharacterTableStr GStack_210;
        StageStr GStack_158;

        this_01 = new();
        pGVar4 = this.GetCharObjs();
        this_01.AddRange(pGVar4);
        this_02 = GameInfo.Instance;
        if ((this_02) != (null))
        {
            GStack_158 = this_02.CurrentStage;
            if ((GStack_158.mStage_type) == ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                this_03 = RealTimePvPManager.Instance;
                bVar3 = this_03.GetThreeGradeBattle();
                if (bVar3)
                {
                    index = this_01.Count;
                    index = index - 1;
                    while (-1 < index)
                    {
                        this_04 = TableManager.Instance;
                        var GStack_158_ch = this_01[index];
                        GStack_210 = this_04.GetCharacterTable(GStack_158_ch.mID);
                        bVar2 = GStack_210.mGrade;
                        pAVar5 = RealTimePvPManager.Instance;
                        if (pAVar5.THREEGRADEBATTLE_GRADE != (bVar2))
                        {
                            this_01.RemoveAt(index);
                        }

                        index = index - 1;
                    }
                }
            }
            var dir = (int)NJCBOPDJKFA;
            uVar1 = NJCBOPDJKFA;
            if ((uVar1) != ESORT_DIRECTION.INCREASE)
            {
                dir = -1;
            }
            pLVar6 = this.NMKJEBAPNAP.GetNewChars();

            this_01.Sort((MPHHCMOIMND, INHMNGBMALK) =>
            {
                var customComp = COFEIKAIEIL;
                var eLegendType = INNLCCEGGAC;
                var isSortWeekDungeon = ICOAJJLHLFO;
                var isIgnoreNew = EILOKOENKME;
                var eSort = HJPNBNKHEJO;
                var nDirection = dir;
                var nNewCharUids = pLVar6;

                CharacterObj pGVar1;
                CharacterObj pGVar2;
                bool cVar3;
                byte uVar4;
                short iVar5;
                bool bVar6;
                int iVar7;
                int iVar8;
                bool uVar10;
                TableManager pTVar11;
                int piVar18;
                Comparison<CharacterObj> this_01;
                List<int> pLVar19;
                Dictionary<int, BattlePawnStatStr> pDVar20;
                Dictionary<int, int> pDVar21;
                byte uVar22;
                CharacterObj auStack_4c8;
                CharacterObj auStack_408;
                int local_344;
                BattlePawnStatStr auStack_340;
                bool local_29c;
                CharacterTableStr auStack_298;
                CharacterObj local_1e0;
                CharacterObj local_120;

                auStack_298 = new();
                local_29c = false;
                auStack_340 = BattlePawnStatStr.New();
                local_344 = 0;
                local_120 = MPHHCMOIMND;
                var char0 = local_120;
                pGVar1 = char0;
                local_1e0 = INHMNGBMALK;
                var char1 = local_1e0;
                pGVar2 = char1;
                this_01 = customComp;
                if ((this_01) != (null))
                {
                    auStack_408 = pGVar1;
                    auStack_4c8 = pGVar2;
                    local_120 = auStack_408;
                    local_1e0 = auStack_4c8;
                    iVar7 = this_01.Invoke(local_120, local_1e0);
                    if ((iVar7) != (0))
                    {
                        return iVar7;
                    }
                }
                iVar8 = Inlined.FUN_012403e4(char1.mAbleToWeekDungeon, char0.mAbleToWeekDungeon);
                if (((isSortWeekDungeon) != (false)) && iVar8 != 0)
                {
                    return iVar8;
                }
                if ((isIgnoreNew) == (false))
                {
                    pLVar19 = nNewCharUids;
                    local_29c = pLVar19.Exists((LGMPNDOONNL) => (char0.mUID) == (LGMPNDOONNL));
                    pLVar19 = nNewCharUids;
                    bVar6 = pLVar19.Exists((LGMPNDOONNL) => (char1.mUID) == (LGMPNDOONNL));
                    uVar10 = local_29c == bVar6;
                    if (!uVar10)
                    {
                        iVar8 = Inlined.FUN_012403e4(local_29c, bVar6);
                        return -(iVar8);
                    }
                }
                pTVar11 = TableManager.Instance;
                piVar18 = char0.mID;
                var local_120_str = pTVar11.GetCharacterTable(piVar18);
                auStack_298 = local_120_str;
                pTVar11 = TableManager.Instance;
                var local_1e0_str = pTVar11.GetCharacterTable(char1.mID);
                iVar5 = local_1e0_str.mAttackRangeTableID;
                uVar4 = local_1e0_str.mGrade;
                cVar3 = local_1e0_str.mIsAwaken;
                if ((eLegendType) == ELEGEND_CHAR_TYPE.NONE)
                {
                    uVar10 = auStack_298.mLegendType.Equals(local_1e0_str.mLegendType);
                    if (!uVar10)
                    {
                        iVar7 = auStack_298.mLegendType.CompareTo(local_1e0_str.mLegendType);
                        return iVar7;
                    }
                }
                switch (eSort)
                {
                    case ESORT_ORDER.GRADE:
                        uVar22 = auStack_298.mGrade;
                        uVar10 = uVar22 == uVar4;
                        if (uVar10)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        iVar8 = Inlined.FUN_0153f254(uVar22, uVar4);
                        break;
                    case ESORT_ORDER.LEVEL:
                        uVar10 = char0.mLevel == char1.mLevel;
                        if (uVar10)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        iVar7 = char1.mLevel;
                        iVar8 = Inlined.FUN_024e6118(char0.mLevel, iVar7);
                        return (nDirection) * (iVar8);
                    case ESORT_ORDER.RANGE:
                        uVar10 = auStack_298.mAttackRangeTableID == iVar5;
                        if (uVar10)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        iVar8 = auStack_298.mAttackRangeTableID - iVar5;
                        return (nDirection) * (iVar8);
                    case ESORT_ORDER.ATTACK:
                        pDVar20 = this.LBDGDKCBKPH;
                        var local_120_st = pDVar20[pGVar1.mUID];
                        auStack_340 = local_120_st;
                        pDVar20 = this.LBDGDKCBKPH;
                        var local_1e0_st = pDVar20[pGVar2.mUID];
                        uVar10 = Inlined.FUN_0153f0a0(auStack_340.mAttackValue, local_1e0_st.mAttackValue);
                        if (uVar10)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        pDVar20 = this.LBDGDKCBKPH;
                        local_120_st = pDVar20[pGVar1.mUID];
                        auStack_340 = local_120_st;
                        pDVar20 = this.LBDGDKCBKPH;
                        iVar7 = pGVar2.mUID;
                        local_1e0_st = pDVar20[iVar7];
                        var pOVar17 = local_1e0_st.mAttackValue;
                        iVar8 = Inlined.FUN_0153f254(auStack_340.mAttackValue, pOVar17);
                        return (nDirection) * (iVar8);
                    case ESORT_ORDER.HP:
                        pDVar20 = this.LBDGDKCBKPH;
                        local_120_st = pDVar20[pGVar1.mUID];
                        auStack_340 = local_120_st;
                        pDVar20 = this.LBDGDKCBKPH;
                        local_1e0_st = pDVar20[pGVar2.mUID];
                        uVar10 = Inlined.FUN_0153f0a0(auStack_340.mHPValue, local_1e0_st.mHPValue);
                        if (uVar10)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        pDVar20 = this.LBDGDKCBKPH;
                        local_120_st = pDVar20[pGVar1.mUID];
                        auStack_340 = local_120_st;
                        pDVar20 = this.LBDGDKCBKPH;
                        local_1e0_st = pDVar20[pGVar2.mUID];
                        pOVar17 = local_1e0_st.mHPValue;
                        iVar8 = Inlined.FUN_0153f254(auStack_340.mHPValue, pOVar17);
                        return (nDirection) * (iVar8);
                    case ESORT_ORDER.NAME:
                        bVar6 = auStack_298.mCharNameStr.Equals(local_1e0_str.mCharNameStr);
                        if (bVar6)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        iVar8 = auStack_298.mCharNameStr.CompareTo(local_1e0_str.mCharNameStr);
                        return (nDirection) * (iVar8);
                    case ESORT_ORDER.COMBATPOWER:
                        pDVar21 = this.PBGIILNFMJF;
                        local_344 = pDVar21[pGVar1.mUID];
                        pDVar21 = this.PBGIILNFMJF;
                        iVar7 = pDVar21[pGVar2.mUID];
                        uVar10 = local_344 == iVar7;
                        if (uVar10)
                        {
                            goto switchD_018ef108_caseD_7;
                        }
                        pDVar21 = this.PBGIILNFMJF;
                        local_344 = pDVar21[pGVar1.mUID];
                        pDVar21 = this.PBGIILNFMJF;
                        iVar7 = pGVar2.mUID;
                        iVar7 = pDVar21[iVar7];
                        iVar8 = Inlined.FUN_024e6118(local_344, iVar7);
                        return (nDirection) * (iVar8);
                    default:
                    switchD_018ef108_caseD_7:
                        uVar22 = auStack_298.mGrade;
                        uVar10 = Inlined.FUN_01241938(uVar22, uVar4);
                        if (uVar10)
                        {
                            uVar10 = auStack_298.mLegendType.Equals(local_1e0_str.mLegendType);
                            if (!uVar10 && (local_1e0_str.mLegendType == ELEGEND_CHAR_TYPE.NONE || auStack_298.mLegendType == ELEGEND_CHAR_TYPE.NONE))
                            {
                                iVar7 = auStack_298.mLegendType.CompareTo(local_1e0_str.mLegendType);
                                return (nDirection) * (iVar7);
                            }
                            uVar10 = Inlined.FUN_012402dc(auStack_298.mIsAwaken, cVar3);
                            if (!uVar10)
                            {
                                iVar8 = Inlined.FUN_012403e4(auStack_298.mIsAwaken, cVar3);
                                return (nDirection) * (iVar8);
                            }
                            uVar10 = Inlined.FUN_024e61bc(char0.mLevel, char1.mLevel);
                            if (!uVar10)
                            {
                                iVar7 = char1.mLevel;
                                iVar8 = Inlined.FUN_024e6118(char0.mLevel, iVar7);
                                return (nDirection) * (iVar8);
                            }
                            uVar10 = Inlined.FUN_024e61bc(char0.mEnchant_level, char1.mEnchant_level);
                            if (!uVar10)
                            {
                                iVar7 = char1.mEnchant_level;
                            }
                            else
                            {
                                uVar10 = Inlined.FUN_024e5400(auStack_298.mAttackRangeTableID, iVar5);
                                if (!uVar10)
                                {
                                    iVar8 = auStack_298.mAttackRangeTableID - iVar5;
                                    return (nDirection) * (iVar8);
                                }
                                pDVar20 = this.LBDGDKCBKPH;
                                local_120_st = pDVar20[pGVar1.mUID];
                                auStack_340 = local_120_st;
                                pDVar20 = this.LBDGDKCBKPH;
                                local_1e0_st = pDVar20[pGVar2.mUID];
                                pDVar20 = this.LBDGDKCBKPH;
                                uVar10 = Inlined.FUN_0153f0a0(auStack_340.mAttackValue, local_1e0_st.mAttackValue);
                                if (!uVar10)
                                {
                                    local_120_st = pDVar20[pGVar1.mUID];
                                    auStack_340 = local_120_st;
                                    pDVar20 = this.LBDGDKCBKPH;
                                    iVar7 = pGVar2.mUID;
                                    local_1e0_st = pDVar20[iVar7];
                                    iVar8 = Inlined.FUN_0153f254(auStack_340.mAttackValue, local_1e0_st.mAttackValue);
                                    return (nDirection) * (iVar8);
                                }
                                local_120_st = pDVar20[pGVar1.mUID];
                                auStack_340 = local_120_st;
                                pDVar20 = this.LBDGDKCBKPH;
                                local_1e0_st = pDVar20[pGVar2.mUID];
                                uVar10 = Inlined.FUN_0153f0a0(auStack_340.mHPValue, local_1e0_st.mHPValue);
                                if (!uVar10)
                                {
                                    pDVar20 = this.LBDGDKCBKPH;
                                    local_120_st = pDVar20[pGVar1.mUID];
                                    auStack_340 = local_120_st;
                                    pDVar20 = this.LBDGDKCBKPH;
                                    local_1e0_st = pDVar20[pGVar2.mUID];
                                    iVar8 = Inlined.FUN_0153f254(auStack_340.mHPValue, local_1e0_st.mHPValue);
                                    return (nDirection) * (iVar8);
                                }
                                bVar6 = auStack_298.mCharNameStr.Equals(local_1e0_str.mCharNameStr);
                                if (!(bVar6))
                                {
                                    iVar8 = auStack_298.mCharNameStr.CompareTo(local_1e0_str.mCharNameStr);
                                    return (nDirection) * (iVar8);
                                }
                                pDVar21 = this.PBGIILNFMJF;
                                local_344 = pDVar21[pGVar1.mUID];
                                pDVar21 = this.PBGIILNFMJF;
                                iVar7 = pDVar21[pGVar2.mUID];
                                uVar10 = Inlined.FUN_024e61bc(local_344, iVar7);
                                if (!uVar10)
                                {
                                    pDVar21 = this.PBGIILNFMJF;
                                    local_344 = pDVar21[pGVar1.mUID];
                                    pDVar21 = this.PBGIILNFMJF;
                                    iVar7 = pGVar2.mUID;
                                    iVar7 = pDVar21[iVar7];
                                    iVar8 = Inlined.FUN_024e6118(local_344, iVar7);
                                    return (nDirection) * (iVar8);
                                }
                                uVar10 = Inlined.FUN_024e61bc(piVar18, char1.mID);
                                if (!uVar10)
                                {
                                    iVar7 = char1.mID;
                                    local_344 = piVar18;
                                }
                                else
                                {
                                    uVar10 = Inlined.FUN_024e61bc(pGVar1.mID, pGVar2.mID);
                                    if (uVar10)
                                    {
                                        return 0;
                                    }
                                    iVar7 = pGVar2.mUID;
                                    local_344 = pGVar1.mUID;
                                }
                            }
                            iVar8 = Inlined.FUN_024e6118(local_344, iVar7);
                            return (nDirection) * (iVar8);
                        }
                        break;
                }
                return (nDirection) * (iVar8);
            });
            pGVar4 = this_01.ToArray();
            return pGVar4;
        }
        return pGVar4;
    }

    public bool HasChar(int BPEEGAMCDDK)
    {
        bool bVar1;
        bVar1 = this.LEKFEIDPLPI.ContainsKey(BPEEGAMCDDK);
        return bVar1;
    }

    public EquipmentCostumeStr GetEquipCostumeStr(int LHKPECKFEBM)
    {
        bool uVar1;
        EquipmentCostumeStr auStack_130;
        Dictionary<int, EquipmentCostumeStr>.Enumerator local_108;
        Dictionary<int, EquipmentCostumeStr>.Enumerator local_c0;
        KeyValuePair<int, EquipmentCostumeStr> local_108_c;

        if ((this.CLEAKNGIEPO) != (null))
        {
            local_108 = this.CLEAKNGIEPO.GetEnumerator();
            local_c0 = local_108;
            do
            {
                uVar1 = local_c0.MoveNext();
                if (!uVar1)
                {
                    return new();
                }
                local_108_c = local_c0.Current;
                auStack_130 = local_108_c.Value;
            } while ((auStack_130.mOwnerCharUID) != (LHKPECKFEBM));
            local_108_c = local_c0.Current;
            return local_108_c.Value;
        }
        return new();
    }

    public List<int> GetNewCostumes()
    {
        List<int> pLVar1;
        pLVar1 = this.NMKJEBAPNAP.GetNewCostumes();
        return pLVar1;
    }

    public EquipmentCostumeStr GetCostumeStr(int PGGFKLCBGHP)
    {
        bool bVar1;
        if ((0) < (PGGFKLCBGHP))
        {
            bVar1 = this.CLEAKNGIEPO.ContainsKey(PGGFKLCBGHP);
            if (bVar1)
            {
                return this.CLEAKNGIEPO[PGGFKLCBGHP];
            }
        }
        return new();
    }

    public UI_CommonSort_Costume.eMENU LoadCostumeSortType()
    {
        UI_CommonSort_Costume.eMENU UVar1;

        UVar1 = (UI_CommonSort_Costume.eMENU)LocalPlayerData.GetInt(LocalPlayerData.Type.COSTUME_SORT_TYPE);
        return UVar1;
    }

    public Dictionary<int, List<int>> GetCharGroupIDDirectionList()
    {
        return this.MAGPJIILIKG;
    }

    public void SetCharGroupIDDirectionList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        object value;
        TableManager this_01;
        List<int> pLVar4;
        int index;
        int item;
        int key;
        CharacterTableStr GStack_118;

        bVar2 = LKOBEGMOCCD.ContainsKey("character_id_list");
        if (!(bVar2))
        {
            return;
        }
        this.MAGPJIILIKG.Clear();
        this_00 = LKOBEGMOCCD["character_id_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            value = this_00[index];
            iVar3 = Convert.ToInt32(value);
            this_01 = TableManager.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            GStack_118 = this_01.GetCharacterTable(iVar3);
            item = GStack_118.mAttackRangeTableID;
            key = GStack_118.mCharacterGroupUID;
            bVar2 = this.MAGPJIILIKG.ContainsKey(key);
            if (bVar2)
            {
                pLVar4 = this.MAGPJIILIKG[key];
                bVar2 = pLVar4.Contains(item);
                if (!(bVar2))
                {
                    pLVar4 = this.MAGPJIILIKG[key];
                    pLVar4.Add(item);
                }
            }
            else
            {
                pLVar4 = new();
                pLVar4.Add(item);
                this.MAGPJIILIKG.Add(key, pLVar4);
            }
            index = (index) + (1);
        }
    }

    public void SaveArrangedChar(List<ArrangedChar> AOKBDPHONBO)
    {
        DeckInfo this_00;

        this_00 = this.NMKJEBAPNAP;
        this_00.Save(AOKBDPHONBO);
        this.SavePreLoadChar(AOKBDPHONBO);
        return;
    }

    public void SavePreLoadChar(List<ArrangedChar> AOKBDPHONBO)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        string HHHAAPFAKPI;
        int index;
        ArrangedChar local_168;

        bVar1 = EditorGameOption.IsBattleToolMode;
        if (!(bVar1))
        {
            this_00 = LoadPreLoadChar();
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) < (6))
                {
                    break;
                }
                this_00.RemoveAt(0);
            }
            index = 0;
            while (true)
            {
                iVar2 = AOKBDPHONBO.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                local_168 = AOKBDPHONBO[index];
                if ((0) < (local_168.mCharObj.mID))
                {
                    iVar2 = this_00.Count;
                    if ((4) < (iVar2))
                    {
                        this_00.RemoveAt(0);
                    }
                    local_168 = AOKBDPHONBO[index];
                    this_00.Add(local_168.mCharObj.mID);
                }
                index = (index) + (1);
            }
            var local_168_pl = new PreLoadCharData()
            {
                mPreLoadCharDatas = this_00
            };
            HHHAAPFAKPI = JsonUtility.ToJson(local_168_pl);
            LocalPlayerData.SetData_2(LocalPlayerData.Type.SLOT_BATCH_CHAR_PRELOADING, HHHAAPFAKPI);
        }
        return;
    }

    public bool HasCheckChar(int LCGDOCKGKMG)
    {
        bool uVar1;
        CharacterObj auStack_388;
        Dictionary<int, CharacterObj>.Enumerator DStack_2c8;
        KeyValuePair<int, CharacterObj> auStack_1e8;
        Dictionary<int, CharacterObj>.Enumerator auStack_120;

        if ((this.LEKFEIDPLPI) != (null))
        {
            DStack_2c8 = this.LEKFEIDPLPI.GetEnumerator();
            auStack_120 = DStack_2c8;
            do
            {
                uVar1 = auStack_120.MoveNext();
                if (!uVar1)
                {
                    return false;
                }
                var DStack_2c8_kp = auStack_120.Current;
                auStack_1e8 = DStack_2c8_kp;
                auStack_388 = auStack_1e8.Value;
            } while (auStack_388.mID != (LCGDOCKGKMG));
            return true;
        }
        return false;
    }

    public NexusObj GetNexusObj()
    {
        return this._GEJLMHPBGFE_k__BackingField;
    }

    public int GetLocalSavedCombinationCharCount()
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        char[] separator;
        string[] pSVar5;

        pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
        bVar1 = pSVar3.Equals(String.Empty);
        if (bVar1)
        {
            iVar2 = 0;
        }
        else
        {
            pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
            separator = new char[1];
            separator[0] = ',';
            pSVar5 = pSVar3.Split(separator);
            iVar2 = pSVar5.Length;
        }
        return iVar2;
    }

    public int GetSummonOfferWallCount()
    {
        bool bVar1;
        TableManager this_00;
        Dictionary<int, SummonInfoStr> this_01;
        UPTutorialManager this_02;
        SummonInfoStr KDKDABOMHEC;
        int iVar3;
        SummonInfoStr GStack_468;
        SummonInfoStr GStack_3c8;
        Dictionary<int, SummonInfoStr>.Enumerator DStack_288;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetSummonTableInfo();
        DStack_288 = this_01.GetEnumerator();
        var auStack_120 = DStack_288;
        var auVar4 = auStack_120.MoveNext();
        iVar3 = 0;
        do
        {
            if (!auVar4)
            {
                return iVar3;
            }
            this_02 = UPTutorialManager.Instance;
            bVar1 = this_02.IsRunning;
            if (bVar1)
            {
                var DStack_288_kp = auStack_120.Current;
                var auStack_1c8 = DStack_288_kp;
                var auStack_328 = auStack_1c8.Value;
                if ((auStack_328.mTutorialFlag) == (1))
                {
                    DStack_288_kp = auStack_120.Current;
                    auStack_1c8 = DStack_288_kp;
                    auStack_328 = auStack_1c8.Value;
                    GStack_3c8 = auStack_328;
                    KDKDABOMHEC = GStack_3c8;
                    bVar1 = this.CheckSummonOfferWallTime(KDKDABOMHEC);
                    iVar3 = (iVar3) + (bVar1 ? 1 : 0);
                }
            }
            else
            {
                var DStack_288_kp = auStack_120.Current;
                var auStack_1c8 = DStack_288_kp;
                var auStack_328 = auStack_1c8.Value;
                if ((auStack_328.mTutorialFlag) == (0))
                {
                    DStack_288_kp = auStack_120.Current;
                    auStack_1c8 = DStack_288_kp;
                    auStack_328 = auStack_1c8.Value;
                    GStack_468 = auStack_328;
                    KDKDABOMHEC = GStack_468;
                    bVar1 = this.CheckSummonOfferWallTime(KDKDABOMHEC);
                    iVar3 = (iVar3) + (bVar1 ? 1 : 0);
                }
            }
            auVar4 = auStack_120.MoveNext();
        } while (true);
    }

    public MagicShopObj GetMagicshopInfo()
    {
        return this.KLCMFFKHDKD;
    }

    public bool IsLevelupReceive()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        bool bVar4;
        int iVar5;
        TableManager pTVar6;
        List<LevelupPackageStr> this_00;
        UserInfo this_01;
        LevelupPackageObj GVar7;
        int index;
        LevelupPackageStr GVar9;
        LevelupPackageStr GVar10;
        ShopStr GStack_180;
        ShopObj GStack_80;

        pTVar6 = TableManager.Instance;
        this_00 = pTVar6.GetLevelupPackageList();
        index = 0;
        while (true)
        {
            iVar5 = this_00.Count;
            if ((iVar5) <= (index))
            {
                return false;
            }
            this_01 = UserInfo.Instance;
            GVar9 = this_00[index];
            GStack_80 = this_01.GetShopObj(GVar9.mShopId);
            iVar3 = GStack_80.mPurchaseCount;
            iVar2 = GStack_80.mId;
            pTVar6 = TableManager.Instance;
            if ((this_00) == (null))
            {
                break;
            }
            GVar9 = this_00[index];
            GStack_180 = pTVar6.GetShopTable(GVar9.mShopId);
            bVar4 = (GStack_180.mRepeatPurchaseLimit) != (0);
            bVar1 = (GStack_180.mRepeatPurchaseCount) <= (iVar3);
            GVar9 = this_00[index];
            if (((bVar4) && (bVar1)) && ((iVar2) == (GVar9.mShopId)))
            {
                GVar9 = this_00[index];
                if ((GVar9.mUserLevel) <= (this.ALLJPPADCJC.mLevel))
                {
                    GVar9 = this_00[index];
                    GVar10 = this_00[index];
                    GVar7 = this.GetLevelupPackage(GVar9.mShopId, GVar10.mUserLevel);
                    GVar9 = this_00[index];
                    if ((GVar7.mShopId) != (GVar9.mShopId))
                    {
                        GVar9 = this_00[index];
                        if ((GVar7.mLevel) != (GVar9.mUserLevel))
                        {
                            return true;
                        }
                    }
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    public LevelupPackageObj GetLevelupPackage(int EJKBEAJPKCJ, int OMAHPJCPLCM)
    {
        LevelupPackageObj GVar1;
        List<LevelupPackageObj> this_02;

        this_02 = this.HIFCJMMPCJB;
        // EJKBEAJPKCJ, OMAHPJCPLCM
        GVar1 = this_02.Find((LGMPNDOONNL) =>
        {
            if ((EJKBEAJPKCJ) == (LGMPNDOONNL.mShopId))
            {
                return (OMAHPJCPLCM) == (LGMPNDOONNL.mLevel);
            }
            return false;
        });
        return GVar1;
    }

    public ShopObj GetShopObj(int IEKAFBPOIKM)
    {
        List<ShopObj> this_02;

        this_02 = this.AICOJFDDNCJ;
        // IEKAFBPOIKM
        return this_02.Find((LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (IEKAFBPOIKM);
        });
    }

    public ShopObj GetShopObj_1(DisplayProductStr BGJPPJGAGKJ)
    {
        int iVar1;
        long lVar2;
        int iVar3;
        UserInfo this_00;
        int index;
        long iVar4;
        int iVar5;
        long lVar6;
        long lVar7;
        int iVar8;
        ShopObj local_a0;

        iVar5 = 0;
        index = 0;
        iVar4 = 0;
        lVar6 = 0;
        lVar7 = 0;
        iVar8 = 0;
        while (true)
        {
            iVar3 = BGJPPJGAGKJ.mShopIdList.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            this_00 = UserInfo.Instance;
            iVar3 = BGJPPJGAGKJ.mShopIdList[index];
            local_a0 = this_00.GetShopObj(iVar3);
            iVar1 = local_a0.mId;
            if ((iVar8) != (0))
            {
                iVar1 = iVar8;
            }
            lVar2 = local_a0.mDisplayEndtime;
            if ((local_a0.mDisplayEndtime) <= (lVar7))
            {
                lVar2 = lVar7;
            }
            iVar5 = (iVar5) + (local_a0.mPurchaseCount);
            lVar7 = local_a0.mLastPurchaseTime;
            if ((local_a0.mLastPurchaseTime) <= (lVar6))
            {
                lVar7 = lVar6;
            }
            index = (index) + (1);
            iVar4 = local_a0.mRefreshTime;
            lVar6 = lVar7;
            lVar7 = lVar2;
            iVar8 = iVar1;
        }
        return new()
        {
            mDisplayEndtime = lVar7,
            mId = iVar8,
            mRefreshTime = iVar4,
            mLastPurchaseTime = lVar6,
            mPurchaseCount = iVar5
        };
    }

    public void AddDungeonEnterLimit(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        object pUVar3;
        Dictionary<string, object> LKOBEGMOCCD_00;
        Dictionary<int, DungeonEnterLimitLogObj> this_00;
        DungeonEnterLimitLogObj GStack_48;

        bVar2 = LKOBEGMOCCD.ContainsKey("dungeon_enter_limit_log_obj");
        if (bVar2)
        {
            pUVar3 = LKOBEGMOCCD["dungeon_enter_limit_log_obj"];
            if ((pUVar3) != (null))
            {
                LKOBEGMOCCD_00 = LKOBEGMOCCD["dungeon_enter_limit_log_obj"] as Dictionary<string, object>;
                GStack_48 = ServerObjectParser.ParseDungeonEnterLimitLogObj(LKOBEGMOCCD_00);
                bVar2 = this.DJFMOIHOJAA.ContainsKey(GStack_48.mId);
                this_00 = this.DJFMOIHOJAA;
                if (bVar2)
                {
                    this_00[GStack_48.mId] = GStack_48;
                }
                else
                {
                    this_00.Add(GStack_48.mId, GStack_48);
                }
            }
        }
        return;
    }

    public void SetGmsHotTimeEvent(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        int index;
        GmsHotTimeEventObj local_90;
        GmsHotTimeEventObj local_70;

        this.IAHLOHJOPAJ.Clear();
        bVar2 = LKOBEGMOCCD.ContainsKey("gms_hot_time_event_list");
        if (!(bVar2))
        {
            return;
        }
        this_00 = LKOBEGMOCCD["gms_hot_time_event_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            local_90 = ServerObjectParser.ParseGmsHotTimeEventObj(LKOBEGMOCCD_00);
            if ((this.IAHLOHJOPAJ) == (null))
            {
                break;
            }
            local_70 = local_90;
            this.IAHLOHJOPAJ.Add(local_70);
            index = (index) + (1);
        }
    }

    public void SetUserBoosterObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        List<object> this_00;
        List<UserBoosterObj> pLVar4;

        this.mUserBoosterObjList.Clear();
        bVar2 = LKOBEGMOCCD.ContainsKey("booster_list");
        if (bVar2)
        {
            this_00 = LKOBEGMOCCD["booster_list"] as List<object>;
            if ((this_00) != (null))
            {
                if (((this_00) != (null)) && this_00.Count != 0)
                {
                    pLVar4 = ServerObjectParser.ParseUserBoosterObj(this_00);
                    this.mUserBoosterObjList = pLVar4;
                }
            }
        }
        return;
    }

    public bool IsInFriendAtSaveSlot()
    {
        bool bVar1;
        bVar1 = this.NMKJEBAPNAP.IsInFriendAtSaveSlot();
        return bVar1;
    }

    public void AddItemObj(ItemObj EFIHBIMFICB)
    {
        int key;
        bool bVar1;
        ItemObj GVar2;
        Dictionary<int, ItemObj> this_00;

        key = EFIHBIMFICB.mId;
        bVar1 = this.EKHHMPLDNCC.ContainsKey(key);
        this_00 = this.EKHHMPLDNCC;
        if (!(bVar1))
        {
            this_00.Add(key, EFIHBIMFICB);
            return;
        }
        GVar2 = this_00[key];
        this.EKHHMPLDNCC[key] = new() { mId = EFIHBIMFICB.mId, mCount = GVar2.mCount + EFIHBIMFICB.mCount };
        return;
    }

    public void SetUserExp(int BMGBLMLAIHM)
    {
        this.ALLJPPADCJC.mExp = BMGBLMLAIHM;
        return;
    }

    public void SetUserLevel(int ABHFMFJJJKM)
    {
        this.ALLJPPADCJC.mLevel = ABHFMFJJJKM;
        return;
    }

    public ItemObj GetItemObj(int JCCKOJJLIHL)
    {
        bool bVar1;
        ItemObj GVar2;

        GVar2.mCount = 0;
        GVar2.mId = JCCKOJJLIHL;
        bVar1 = this.EKHHMPLDNCC.ContainsKey(JCCKOJJLIHL);
        if (!(bVar1))
        {
            return GVar2;
        }
        GVar2 = this.EKHHMPLDNCC[JCCKOJJLIHL];
        return GVar2;
    }

    public int GetCharCount()
    {
        int iVar1;

        iVar1 = this.LEKFEIDPLPI.Count;
        return iVar1;
    }

    public bool GetItemBoostActiveState(bool KHDIBAKOOKF, UserBoosterObj.eBOOST_TYPE OMFLOJFMKNO)
    {
        bool bVar1;
        GameInfo pGVar2;
        UserInfo pUVar3;
        StageStr GStack_138;

        pGVar2 = GameInfo.Instance;
        GStack_138 = pGVar2.CurrentStage;
        if ((GStack_138.mStage_type) != ESTAGE_TYPE.STORY_STAGE)
        {
            pGVar2 = GameInfo.Instance;
            GStack_138 = pGVar2.CurrentStage;
            if ((GStack_138.mStage_type) != ESTAGE_TYPE.CHALLENGE_STAGE)
            {
                return false;
            }
        }
        if (!(KHDIBAKOOKF))
        {
            pUVar3 = UserInfo.Instance;
            bVar1 = pUVar3.isExistBoostType(OMFLOJFMKNO);
            if ((bVar1) && (!(KHDIBAKOOKF)))
            {
                pUVar3 = UserInfo.Instance;
                bVar1 = pUVar3.isExistBoostType(OMFLOJFMKNO);
                return bVar1;
            }
        }
        return false;
    }

    public bool isExistBoostType(UserBoosterObj.eBOOST_TYPE OMFLOJFMKNO)
    {
        bool bVar1;
        List<UserBoosterObj> this_02;

        var type = OMFLOJFMKNO;
        this_02 = this.mUserBoosterObjList;
        bVar1 = this_02.Exists((CACHONLFJEH) => CACHONLFJEH.mBoosterType == type);
        return bVar1;
    }

    public void UpdateItem(ItemObj EFIHBIMFICB)
    {
        int key;
        bool bVar1;
        Dictionary<int, ItemObj> this_00;

        key = EFIHBIMFICB.mId;
        bVar1 = this.EKHHMPLDNCC.ContainsKey(key);
        this_00 = this.EKHHMPLDNCC;
        if (!(bVar1))
        {
            this_00.Add(key, EFIHBIMFICB);
            return;
        }
        this_00[key] = EFIHBIMFICB;
        return;
    }

    public void InitRealTimePvpBattleState()
    {
        this.AEKCMBMGJEF.mBattleState = REAL_TIME_BATTLE_STATE.END;
        return;
    }

    public void SetCollectionIdList(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar3;
        int iVar4;
        List<object> this_00;
        object value;
        TableManager this_01;
        int index;
        List<CharacterTableStr> this_02;
        CharacterTableStr GStack_118;

        this.DFINMEBOOEG.Clear();
        this.NDGPINMENPF.Clear();
        bVar3 = GDCDAPAAKAG.ContainsKey("character_id_list");
        if (!(bVar3))
        {
            return;
        }
        this_00 = GDCDAPAAKAG["character_id_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index))
            {
                return;
            }
            value = this_00[index];
            iVar4 = Convert.ToInt32(value);
            this_01 = TableManager.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            GStack_118 = this_01.GetCharacterTable(iVar4);
            var uVar2 = GStack_118.mCollection;
            var uStack_128 = GStack_118;
            if ((uVar2) != (0))
            {
                this.DFINMEBOOEG.Add(iVar4);
                this_02 = this.NDGPINMENPF;
                var uStack_1e0 = uStack_128;
                GStack_118 = uStack_1e0;
                GStack_118.mCollection = uVar2;
                this_02.Add(GStack_118);
            }
            index = (index) + (1);
        }
    }

    public void SetCollectionGroupList(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        object value;
        int index;
        List<int> this_01;

        this.CCMJGNACLFE.Clear();
        bVar2 = GDCDAPAAKAG.ContainsKey("character_group_list");
        if (bVar2)
        {
            this_00 = GDCDAPAAKAG["character_group_list"] as List<object>;
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                this_01 = this.CCMJGNACLFE;
                value = this_00[index];
                iVar3 = Convert.ToInt32(value);
                this_01.Add(iVar3);
                index = (index) + (1);
            }
        }
        return;
    }

    public void SetCollectionStoryList(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> GNBGAECDLEP;
        CharCollectionStoryObj item;
        int index;
        List<CharCollectionStoryObj> this_01;

        this.BBBHDIBLPGH.Clear();
        bVar2 = GDCDAPAAKAG.ContainsKey("char_collection_story_list");
        if (bVar2)
        {
            this_00 = GDCDAPAAKAG["char_collection_story_list"] as List<object>;
            index = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                this_01 = this.BBBHDIBLPGH;
                GNBGAECDLEP = this_00[index] as Dictionary<string, object>;
                item = ServerObjectParser.ParseCharCollectionStoryObj(GNBGAECDLEP);
                this_01.Add(item);
                index = (index) + (1);
            }
        }
        return;
    }

    public List<LevelupPackageObj> GetLevelupPackageList(int EJKBEAJPKCJ)
    {
        List<LevelupPackageObj> pLVar1;

        var shopId = EJKBEAJPKCJ;
        pLVar1 = this.HIFCJMMPCJB;
        pLVar1 = pLVar1.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mShopId == shopId);
        return pLVar1;
    }

    public void SetGoodsMonthType(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar1;
        int iVar2;
        object value;

        bVar1 = LKOBEGMOCCD.ContainsKey("event_goods_type");
        if (bVar1)
        {
            value = LKOBEGMOCCD["event_goods_type"];
            iVar2 = Convert.ToInt32(value);
            this.mEventGoodsType = iVar2;
        }
        return;
    }

    public int GetLobbyCharNumGID(int PKDMEJBCGEI)
    {
        bool uVar1;
        CharacterObj local_388;
        Dictionary<int, CharacterObj>.Enumerator DStack_2c8;

        if ((this.LEKFEIDPLPI) != (null))
        {
            DStack_2c8 = this.LEKFEIDPLPI.GetEnumerator();
            var auStack_120 = DStack_2c8;
            do
            {
                uVar1 = auStack_120.MoveNext();
                if (!uVar1)
                {
                    return 0;
                }
                var auStack_1e8_1 = auStack_120.Current;
                local_388 = auStack_1e8_1.Value;
            } while ((local_388.mLobbyCharNum) != (PKDMEJBCGEI));
            var auStack_1e8 = auStack_120.Current;
            local_388 = auStack_1e8.Value;
            return local_388.mUID;
        }
        return 0;
    }

    public void SetGuildWarSword(int KNDMHBPLDOO, int HJCIPBFJJEP)
    {
        this.HCEIEJJFACO = KNDMHBPLDOO;
        this.NGIKHDCNKGB = HJCIPBFJJEP;
        return;
    }

    public void SetLevelupPackageList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        LevelupPackageObj item;
        int index;

        this.HIFCJMMPCJB.Clear();
        bVar2 = LKOBEGMOCCD.ContainsKey("level_up_package_list");
        if (!(bVar2))
        {
            return;
        }
        this_00 = LKOBEGMOCCD["level_up_package_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            item = ServerObjectParser.ParseLevelupPackageObj(LKOBEGMOCCD_00);
            if ((this.HIFCJMMPCJB) == (null))
            {
                break;
            }
            this.HIFCJMMPCJB.Add(item);
            index = (index) + (1);
        }
    }

    public void SetMagicShopObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        Dictionary<string, object> LKOBEGMOCCD_00;
        MagicShopObj GVar3;

        if ((LKOBEGMOCCD) != (null))
        {
            bVar2 = LKOBEGMOCCD.ContainsKey("magic_shop");
            if (bVar2)
            {
                LKOBEGMOCCD_00 = LKOBEGMOCCD["magic_shop"] as Dictionary<string, object>;
                GVar3 = ServerObjectParser.ParseMagicShopObj(LKOBEGMOCCD_00);
                this.KLCMFFKHDKD = GVar3;
            }
            return;
        }
    }

    public void SetNewMail(int IKNPJEDDCOB)
    {
        this._ICMNGEJBDDB_k__BackingField = IKNPJEDDCOB;
        return;
    }

    public void SetSpecialAttandanceObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar2;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        int index;

        this.mSpecialAttendanceObjList.Clear();
        this_00 = LKOBEGMOCCD["special_attendance_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            var auStack_90 = ServerObjectParser.ParseSpecialAttendanceObj(LKOBEGMOCCD_00);
            if ((this.mSpecialAttendanceObjList) == (null))
            {
                break;
            }
            var auStack_70 = auStack_90;
            this.mSpecialAttendanceObjList.Add(auStack_70);
            index = (index) + (1);
        }
    }

    public bool IsAbleToGetSpecialLoginReward()
    {
        bool bVar1;
        int iVar2;
        string message;
        List<SpecialAttendanceRewardObj> pLVar4;
        int iStack_34;

        iVar2 = this.mSpecialAttendanceObjList.Count;
        if ((iVar2) < (7))
        {
            bVar1 = true;
        }
        else
        {
            iVar2 = this.mSpecialAttendanceObjList.Count;
            pLVar4 = this.mSpecialAttendanceObjList;
            if ((iVar2) == (7))
            {
                pLVar4 = pLVar4.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mRewardId == 0);
                iVar2 = pLVar4.Count;
                bVar1 = (iVar2) != (0);
            }
            else
            {
                iStack_34 = pLVar4.Count;
                message = string.Concat(" check this! mSpecialAttendanceObjList.Count ", iStack_34);
                LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                bVar1 = false;
            }
        }
        return bVar1;
    }

    public int GetCountGuardianMissionReward()
    {
        int iVar1;
        int uVar3;
        List<GuardianMissionObj> pLVar4;

        if ((this.mGuardianMissionInfo.mCanReward) == (false))
        {
            uVar3 = 0;
        }
        else
        {
            uVar3 = (this.mGuardianMissionInfo.mRewardPoint) <= (this.mGuardianMissionInfo.mCurrentPoint) ? 1 : 0;
        }
        pLVar4 = this.mGuardianMissionInfo.mMissions;
        if ((pLVar4) != (null))
        {
            pLVar4 = pLVar4.FindAll((LBMMGPPOFME) =>
            {
                var this_00 = TableManager.Instance;
                var GStack_78 = this_00.GetGuardianMission(LBMMGPPOFME.mID);
                if (LBMMGPPOFME.mRewardID == 0)
                {
                    return GStack_78.mConditionValue <= LBMMGPPOFME.mConditionValue;
                }
                return false;
            });
            iVar1 = pLVar4.Count;
            uVar3 = (iVar1) + (uVar3);
        }
        return uVar3;
    }

    public void ParseGuardianMissionInfo(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        object pUVar7;
        long iVar8;
        List<GuardianMissionObj> pLVar9;
        List<object> this_00;
        Dictionary<string, object> this_01;
        int index;
        int iStack_80;
        int iStack_7c;
        GuardianMissionObj GStack_78;

        Inlined.FUN_01a26d38(ref this.mGuardianMissionInfo);
        if ((KPKFOPLHEJN) != (null))
        {
            bVar2 = KPKFOPLHEJN.ContainsKey("guardian_mission_set_id");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["guardian_mission_set_id"];
                iVar3 = Convert.ToInt32(pUVar7);
                this.mGuardianMissionInfo.mSetID = iVar3;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("current_day");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["current_day"];
                iVar3 = Convert.ToInt32(pUVar7);
                this.mGuardianMissionInfo.mCurrentDay = iVar3;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("remain_time");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["remain_time"];
                iVar8 = Convert.ToInt64(pUVar7);
                this.mGuardianMissionInfo.mRemainTime = iVar8;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("guardian_mission_reward_id");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["guardian_mission_reward_id"];
                iVar3 = Convert.ToInt32(pUVar7);
                this.mGuardianMissionInfo.mRewardID = iVar3;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("is_guardian_reward");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["is_guardian_reward"];
                bVar2 = Convert.ToBoolean(pUVar7);
                this.mGuardianMissionInfo.mCanReward = bVar2;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("point");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["point"];
                iVar3 = Convert.ToInt32(pUVar7);
                this.mGuardianMissionInfo.mCurrentPoint = iVar3;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("reward_point");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["reward_point"];
                iVar3 = Convert.ToInt32(pUVar7);
                this.mGuardianMissionInfo.mRewardPoint = iVar3;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("max_point");
            if (bVar2)
            {
                pUVar7 = KPKFOPLHEJN["max_point"];
                iVar3 = Convert.ToInt32(pUVar7);
                this.mGuardianMissionInfo.mMaxPoint = iVar3;
            }
            bVar2 = KPKFOPLHEJN.ContainsKey("mission_list");
            if (bVar2)
            {
                pLVar9 = new();
                this.mGuardianMissionInfo.mMissions = pLVar9;
                this_00 = KPKFOPLHEJN["mission_list"] as List<object>;
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_01 = this_00[index] as Dictionary<string, object>;
                    bVar2 = this_01.ContainsKey("id");
                    if (bVar2)
                    {
                        pUVar7 = this_01["id"];
                        iStack_80 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        iStack_80 = 0;
                    }
                    bVar2 = this_01.ContainsKey("set_id");
                    if (bVar2)
                    {
                        pUVar7 = this_01["set_id"];
                        iStack_7c = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        iStack_7c = 0;
                    }
                    bVar2 = this_01.ContainsKey("group_id");
                    if (bVar2)
                    {
                        pUVar7 = this_01["group_id"];
                        iVar3 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        iVar3 = 0;
                    }
                    bVar2 = this_01.ContainsKey("condition_value");
                    if (bVar2)
                    {
                        pUVar7 = this_01["condition_value"];
                        iVar4 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        iVar4 = 0;
                    }
                    bVar2 = this_01.ContainsKey("reward_id");
                    if (bVar2)
                    {
                        pUVar7 = this_01["reward_id"];
                        iVar5 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        iVar5 = 0;
                    }
                    bVar2 = this_01.ContainsKey("point");
                    if (bVar2)
                    {
                        pUVar7 = this_01["point"];
                        iVar6 = Convert.ToInt32(pUVar7);
                    }
                    else
                    {
                        iVar6 = 0;
                    }
                    pLVar9 = this.mGuardianMissionInfo.mMissions;
                    GStack_78.mID = iStack_80;
                    GStack_78.mSetID = iStack_7c;
                    GStack_78.mGroupID = iVar3;
                    GStack_78.mConditionValue = iVar4;
                    GStack_78.mRewardID = iVar5;
                    GStack_78.mPoint = iVar6;
                    pLVar9.Add(GStack_78);
                    index = (index) + (1);
                }
            }
        }
        return;
    }

    public void SaveSortOrder(GameDefine.ESORT_ORDER HJPNBNKHEJO, GameDefine.ECHARACTER_MATERIAL_TYPE EODEHPPLFGM)
    {
        LocalPlayerData.Type OMFLOJFMKNO;

        if (EODEHPPLFGM == (GameDefine.ECHARACTER_MATERIAL_TYPE.NONE))
        {
            OMFLOJFMKNO = LocalPlayerData.Type.SORT_ORDER_CHAR;
        }
        else
        {
            if (EODEHPPLFGM == (GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL))
            {
                OMFLOJFMKNO = LocalPlayerData.Type.SORT_ORDER_MAT;
            }
            else
            {
                OMFLOJFMKNO = LocalPlayerData.Type.SORT_ORDER_EXPEDITION_ONLY;
            }
        }
        LocalPlayerData.SetData_3(OMFLOJFMKNO, (int)HJPNBNKHEJO);
        return;
    }

    public void SetUserNickName(Dictionary<string, object> GDCDAPAAKAG)
    {
        object value;
        string pSVar1;

        value = GDCDAPAAKAG["nickname"];
        pSVar1 = Convert.ToString(value);
        this.ALLJPPADCJC.mGameNickName = pSVar1;
        return;
    }

    public bool CheckCharInCollection(int LCGDOCKGKMG)
    {
        bool bVar1;
        TableManager this_01;
        List<CharacterTableStr> this_03;
        CharacterTableStr GStack_e8;

        this_01 = TableManager.Instance;
        GStack_e8 = this_01.GetCharacterTable(LCGDOCKGKMG);
        var charTb = GStack_e8;
        this_03 = this.NDGPINMENPF;
        bVar1 = this_03.Exists((LGMPNDOONNL) =>
        {
            if ((LGMPNDOONNL.mCharacterGroupUID) == (charTb.mCharacterGroupUID))
            {
                return (LGMPNDOONNL.mAttackRangeTableID) == (charTb.mAttackRangeTableID);
            }
            return false;
        });
        return bVar1;
    }

    public int GetCollectionCharacter(int EGOOIMNGCMA, int LHCEIFCGGHC)
    {
        int iVar1;
        List<CharacterObj> this_00;
        bool uVar2;
        TableManager pTVar3;
        CharacterTableStr GStack_468;
        CharacterObj GStack_120;

        this_00 = new();
        var iStack_3a8 = this.LEKFEIDPLPI.GetEnumerator();
        var auStack_200 = iStack_3a8;
        uVar2 = auStack_200.MoveNext();
        while (uVar2)
        {
            pTVar3 = TableManager.Instance;
            var iStack_3a8_1 = auStack_200.Current;
            var auStack_2c8 = iStack_3a8_1;
            GStack_120 = auStack_2c8.Value;
            GStack_468 = pTVar3.GetCharacterTable(GStack_120.mID);
            if ((GStack_468.mCharacterGroupUID) == (EGOOIMNGCMA))
            {
                pTVar3 = TableManager.Instance;
                iStack_3a8_1 = auStack_200.Current;
                auStack_2c8 = iStack_3a8_1;
                GStack_120 = auStack_2c8.Value;
                GStack_468 = pTVar3.GetCharacterTable(GStack_120.mID);
                if ((GStack_468.mAttackRangeTableID) == (LHCEIFCGGHC))
                {
                    iStack_3a8_1 = auStack_200.Current;
                    auStack_2c8 = iStack_3a8_1;
                    var GStack_468_1 = auStack_2c8.Value;
                    GStack_120 = GStack_468_1;
                    this_00.Add(GStack_120);
                }
            }
            uVar2 = auStack_200.MoveNext();
        }
        iVar1 = this_00.Count;
        if ((iVar1) != (1))
        {
            iVar1 = this_00.Count;
            if ((iVar1) < (2))
            {
                return 0;
            }
            this_00.Sort((CharacterObj LEMPMCEDILC, CharacterObj NJMBLOOJCCK) =>
            {
                int iVar1;
                TableManager pTVar2;
                CharacterTableStr GStack_1c0;
                CharacterTableStr GStack_108;
                pTVar2 = TableManager.Instance;
                GStack_108 = pTVar2.GetCharacterTable(LEMPMCEDILC.mID);
                pTVar2 = TableManager.Instance;
                GStack_1c0 = pTVar2.GetCharacterTable(NJMBLOOJCCK.mID);
                if ((GStack_1c0.mLegendType) < (GStack_108.mLegendType))
                {
                    iVar1 = -(1);
                }
                else
                {
                    if ((GStack_1c0.mLegendType) <= (GStack_108.mLegendType))
                    {
                        if ((NJMBLOOJCCK.mAwaken) < (LEMPMCEDILC.mAwaken))
                        {
                            return -1;
                        }
                        if ((NJMBLOOJCCK.mAwaken) <= (LEMPMCEDILC.mAwaken))
                        {
                            if ((NJMBLOOJCCK.mGrade) < (LEMPMCEDILC.mGrade))
                            {
                                return -1;
                            }
                            if ((NJMBLOOJCCK.mGrade) <= (LEMPMCEDILC.mGrade))
                            {
                                if ((NJMBLOOJCCK.mLevel) < (LEMPMCEDILC.mLevel))
                                {
                                    return -1;
                                }
                                if ((NJMBLOOJCCK.mLevel) <= (LEMPMCEDILC.mLevel))
                                {
                                    if ((LEMPMCEDILC.mUID) <= (NJMBLOOJCCK.mUID))
                                    {
                                        return -(((LEMPMCEDILC.mUID) < (NJMBLOOJCCK.mUID)) ? 1 : 0);
                                    }
                                }
                            }
                        }
                    }
                    iVar1 = 1;
                }
                return iVar1;
            });
        }
        return this_00[0].mUID;
    }

    public bool CombinationFindTableID(int JHAMIPOKBNJ)
    {
        bool bVar1;
        int iVar2;
        string pSVar3;
        char[] separator;
        string[] pSVar5;
        bool uVar6;
        int uVar7;
        int iStack_34;

        iStack_34 = 0;
        pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
        bVar1 = pSVar3.Equals(String.Empty);
        if (!(bVar1))
        {
            pSVar3 = LocalPlayerData.GetString(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
            separator = new char[1];
            separator[0] = ',';
            pSVar5 = pSVar3.Split(separator);
            uVar7 = 0;
            while (true)
            {
                if ((pSVar5.Length) <= (uVar7))
                {
                    break;
                }
                pSVar3 = pSVar5[uVar7];
                iVar2 = pSVar3.Length;
                if ((0) < (iVar2))
                {
                    iStack_34 = int.Parse(pSVar5[uVar7]);
                    uVar6 = Inlined.FUN_024e61bc(iStack_34, JHAMIPOKBNJ);
                    if (uVar6)
                    {
                        return true;
                    }
                }
                uVar7 = (uVar7) + (1);
            }
        }
        return false;
    }

    public bool CheckNewChar(int AHJAPNIPEPO)
    {
        bool bVar1;
        bVar1 = this.NMKJEBAPNAP.CheckNewChar(AHJAPNIPEPO);
        return bVar1;
    }

    public void SetCharMaxNum(int PKDMEJBCGEI)
    {
        this.ALLJPPADCJC.mCharSlotNum = PKDMEJBCGEI;
        return;
    }

    public void AddNewCostume(EquipmentCostumeStr NJHDLAAILAP)
    {
        bool bVar1;
        string message;
        EquipmentCostumeStr GStack_60;

        bVar1 = this.CLEAKNGIEPO.ContainsKey(NJHDLAAILAP.mUID);
        if (bVar1)
        {
            message = string.Concat("ì½?ì?¤í?¬ì?? ì?´ë¯¸ ê°?ì?? uidê°? ì??ë?¤. : ", NJHDLAAILAP.mUID);
            LogClass.DebugLogError(message, null);
        }
        else
        {
            GStack_60 = NJHDLAAILAP;
            this.CLEAKNGIEPO.Add(NJHDLAAILAP.mUID, GStack_60);
            this.NMKJEBAPNAP.AddNewCostume(NJHDLAAILAP.mUID);
        }
        return;
    }

    public int AllCostumeCount()
    {
        bool uVar1;
        int iVar2;

        var local_108 = this.CLEAKNGIEPO.GetEnumerator();
        var auStack_88 = local_108;
        uVar1 = auStack_88.MoveNext();
        iVar2 = 0;
        while (uVar1)
        {
            var local_108_1 = auStack_88.Current;
            var local_c0 = local_108_1;
            var auStack_130 = local_c0.Value;
            if ((auStack_130.mOwnerCharUID) == (0))
            {
                iVar2 = (iVar2) + (1);
            }
            uVar1 = auStack_88.MoveNext();
        }
        return iVar2;
    }

    public void RemoveItems(List<int> LPONMFNCFKB)
    {
        int iVar2;
        ItemObj GVar3;
        int index;
        Dictionary<int, ItemObj> pDVar4;

        index = 0;
        while (true)
        {
            iVar2 = LPONMFNCFKB.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            pDVar4 = this.EKHHMPLDNCC;
            iVar2 = LPONMFNCFKB[index];
            if ((pDVar4) == (null))
            {
                break;
            }
            GVar3 = pDVar4[iVar2];
            pDVar4 = this.EKHHMPLDNCC;
            iVar2 = LPONMFNCFKB[index];
            pDVar4[iVar2] = new() { mId = GVar3.mId, mCount = GVar3.mCount - 1 };
            index = (index) + (1);
        }
    }

    public void UpdateUserInfo(Dictionary<string, object> IAKILILEHAE)
    {
        UserInfoObj GStack_e8;
        GStack_e8 = ServerObjectParser.ParseUserInfoObj(IAKILILEHAE);
        this.ALLJPPADCJC = GStack_e8;
        return;
    }

    public void UpdateCostume(Dictionary<string, object> NJHDLAAILAP, bool NIHMLEJJDJB)
    {
        bool bVar1;
        Dictionary<int, EquipmentCostumeStr> this_00;
        
        var local_150 = ServerObjectParser.ParseCostumeObj(NJHDLAAILAP);
        bVar1 = this.CLEAKNGIEPO.ContainsKey(local_150.mUID);
        this_00 = this.CLEAKNGIEPO;
        if (bVar1)
        {
            this_00[local_150.mUID] = local_150;
        }
        else
        {
            this_00.Add(local_150.mUID, local_150);
        }
        if (((0) < (local_150.mOwnerCharUID)) && (NIHMLEJJDJB))
        {
            bVar1 = this.LEKFEIDPLPI.ContainsKey(local_150.mOwnerCharUID);
            if (bVar1)
            {
                var local_150_1 = this.LEKFEIDPLPI[local_150.mOwnerCharUID];
                var auStack_210 = local_150_1;
                auStack_210.mEquipmentCostume = local_150;
                this.UpdateCharDictInfo(auStack_210);
            }
        }
        return;
    }

    public int GetMaxCostumeCount()
    {
        return this.ALLJPPADCJC.mCostumeSlotNum;
    }

    public EquipmentCostumeStr[] GetUnInstalledCostumes(UI_CommonSort_Costume.eMENU GMKOHIOAFOF, CharacterObj EANLOPNHBIE)
    {
        EquipmentCostumeStr[] pGVar2;
        List<EquipmentCostumeStr> this_00;
        CharacterObj GStack_140;
        EquipmentCostumeStr local_80;

        GStack_140 = EANLOPNHBIE;
        pGVar2 = this.GetSortedCostumes(GMKOHIOAFOF, GStack_140);
        this_00 = new();
        int uVar4 = 0;
        do
        {
            if ((pGVar2.Length) <= (uVar4))
            {
                pGVar2 = this_00.ToArray();
                return pGVar2;
            }
            if ((pGVar2[uVar4].mOwnerCharUID) == (0))
            {
                local_80 = pGVar2[uVar4];
                this_00.Add(local_80);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public EquipmentCostumeStr[] GetSortedCostumes(UI_CommonSort_Costume.eMENU GMKOHIOAFOF, CharacterObj EANLOPNHBIE)
    {
        int iVar2;
        List<EquipmentCostumeStr> this_01;
        List<EquipmentCostumeStr> this_02;
        bool uVar5;
        TableManager pTVar7;
        List<int> pLVar8;
        Comparison<EquipmentCostumeStr> this_03;
        EquipmentCostumeStr[] pGVar9;
        int iVar10;

        this_01 = new();
        var collection = this.CLEAKNGIEPO.Values;
        this_01.AddRange(collection);
        this_02 = new();
        uVar5 = EANLOPNHBIE.Equals(new CharacterObj());
        if (!uVar5)
        {
            pTVar7 = TableManager.Instance;
            var local_120 = pTVar7.GetCharacterTable(EANLOPNHBIE.mID);
            var sVar1 = local_120.mCharacterGroupUID;
            iVar10 = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                pTVar7 = TableManager.Instance;
                var local_148 = this_01[iVar10];
                var local_120_1 = pTVar7.GetEquipmentCostumeTable(local_148.mTableID);
                if (((GMKOHIOAFOF) == (UI_CommonSort_Costume.eMENU.ALL)) || ((local_120_1.mCharGroup) == (sVar1)))
                {
                    var local_120_2 = local_148;
                    this_02.Add(local_120_2);
                }
                iVar10 = (iVar10) + (1);
            }
        }
        else
        {
            iVar10 = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                var local_148 = this_01[iVar10];
                var local_120_2 = local_148;
                this_02.Add(local_120_2);
                iVar10 = (iVar10) + (1);
            }
        }
        pLVar8 = this.NMKJEBAPNAP.GetNewCostumes();
        var nNewCostumeUids = pLVar8;
        this_02.Sort((EquipmentCostumeStr IHDFAMJECMI, EquipmentCostumeStr KGIONJFOBML) =>
        {
            int iVar1;
            int iVar2;
            int uVar3;
            int iVar4;
            bool uVar6;
            TableManager pTVar7;
            List<int> pLVar10;

            var costumeObj0 = IHDFAMJECMI;
            var costumeObj1 = KGIONJFOBML;
            pLVar10 = nNewCostumeUids;
            // the 2 Exists calls are never used (?) so I skipped them.
            //var abStack_54 = pLVar10.Exists(UserInfo_c_DisplayClass302_1__GetSortedCostumes_b__1);
            pLVar10 = nNewCostumeUids;
            //pLVar10.Exists(UserInfo_c_DisplayClass302_1__GetSortedCostumes_b__2);
            iVar2 = nNewCostumeUids.BinarySearch(costumeObj0.mUID);
            var abStack_54 = iVar2 >= 0;
            uVar3 = nNewCostumeUids.BinarySearch(costumeObj1.mUID);
            var uVar3_1 = uVar3 >= 0;
            uVar6 = Inlined.FUN_012402dc(abStack_54, uVar3_1);
            var ppMVar8 = false;
            if (!uVar6)
            {
                ppMVar8 = abStack_54;
            }
            else
            {
                pTVar7 = TableManager.Instance;
                var auStack_100 = pTVar7.GetEquipmentCostumeTable(costumeObj0.mTableID);
                var auStack_b0 = auStack_100;
                pTVar7 = TableManager.Instance;
                var uStack_150 = pTVar7.GetEquipmentCostumeTable(costumeObj1.mTableID);
                iVar2 = uStack_150.mGrade;
                iVar1 = uStack_150.mMainOptionValue;
                uVar6 = Inlined.FUN_012402dc(costumeObj0.mLock, costumeObj1.mLock);
                if (uVar6)
                {
                    uVar6 = Inlined.FUN_024e61bc(auStack_b0.mGrade, iVar2);
                    if (uVar6)
                    {
                        uVar6 = Inlined.FUN_024e61bc(auStack_b0.mMainOptionValue, iVar1);
                        iVar2 = iVar1;
                        if (uVar6)
                        {
                            return 0;
                        }
                    }
                    iVar4 = Inlined.FUN_024e6118(auStack_b0.mGrade, iVar2);
                    return -(iVar4);
                }
                uVar3_1 = costumeObj1.mLock;
                ppMVar8 = costumeObj0.mLock;
            }
            iVar4 = Inlined.FUN_012403e4(ppMVar8, uVar3_1);
            return -(iVar4);
        });
        pGVar9 = this_02.ToArray();
        return pGVar9;
    }

    public List<CharacterObj> UpdateCharacterAll(List<object> EKPMONBKLDC)
    {
        int KLNBJIGCNCJ;
        int uVar3;
        EPvPCharacterType iVar4;
        int iVar5;
        List<CharacterObj> this_00;
        Dictionary<string, object> GDCDAPAAKAG;
        Dictionary<string, object> DKKDMENOGNE;
        Dictionary<int, List<int>> ACOPOLGGMPD;
        List<int> pLVar6;
        TableManager this_01;
        long lVar8;
        int index;

        this_00 = new();
        index = 0;
        do
        {
            iVar5 = EKPMONBKLDC.Count;
            if ((iVar5) <= (index))
            {
                return this_00;
            }
            GDCDAPAAKAG = EKPMONBKLDC[index] as Dictionary<string, object>;
            DKKDMENOGNE = EKPMONBKLDC[index] as Dictionary<string, object>;
            ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(DKKDMENOGNE);
            var auStack_290 = ServerObjectParser.ParseCharacterObj(GDCDAPAAKAG, ACOPOLGGMPD);
            iVar4 = auStack_290.mChar_type;
            uVar3 = auStack_290.mLevel;
            KLNBJIGCNCJ = auStack_290.mID;
            var auStack_120 = auStack_290;
            this_00.Add(auStack_120);
            if ((iVar4) == EPvPCharacterType.CHARACTER)
            {
                var auStack_400 = auStack_120;
                pLVar6 = this.GetMyCharDirection(auStack_400);
                var auStack_4c0 = auStack_400;
                auStack_4c0.mDirectionList = pLVar6;
                this.UpdateCharDictInfo(auStack_4c0);
                lVar8 = this.BBAJDKOKOEO.mUserId;
                if (((lVar8) < (1)) || ((this.ALLJPPADCJC.mUserId) == (lVar8)))
                {
                    this_01 = TableManager.Instance;
                    var auStack_120_1 = this_01.GetCharacterTable(KLNBJIGCNCJ);
                    if (((auStack_120_1.mGrade) == (4)) && ((uVar3) == auStack_120_1.mMaxLevel))
                    {
                        Achievement.Clear(0x16);
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetCostumeMaxNum(int PKDMEJBCGEI)
    {
        this.ALLJPPADCJC.mCostumeSlotNum = PKDMEJBCGEI;
        return;
    }

    public void SetEquipMaxNum(int PKDMEJBCGEI)
    {
        this.ALLJPPADCJC.mEquipmentSlotNum = PKDMEJBCGEI;
        return;
    }

    public void SetRelicMaxNum(int PKDMEJBCGEI)
    {
        this.ALLJPPADCJC.mRelicSlotNum = PKDMEJBCGEI;
        return;
    }

    public bool IsChatBlockUser(long NCBKBOGDOJO)
    {
        bool bVar1;
        List<long> this_02;
        
        var userId = NCBKBOGDOJO;
        this_02 = this.IDGBDFKDMCJ;
        bVar1 = this_02.Exists((LGMPNDOONNL) => userId == LGMPNDOONNL);
        return bVar1;
    }

    public void ResetGuildInfo()
    {
        this._LCKJGNHCJFK_k__BackingField = new();
        return;
    }

    public void ParseVisitInfo(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar3;
        int iVar4;
        Dictionary<string, object> pDVar5;
        List<object> pLVar6;
        List<object> this_00;
        int index;

        this.NCKKMKJBGBI.Clear();
        this.ClearCharDictInfo();
        this.OLHDGPCJKNI.Clear();
        this.CLEAKNGIEPO.Clear();
        this._GEJLMHPBGFE_k__BackingField.mBuff_list = null;
        this._GEJLMHPBGFE_k__BackingField.mSkillLevels = null;
        this._GEJLMHPBGFE_k__BackingField.mCritical_damage_rate_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mSpell_resistance_rate_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mHp_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mCritical_rate_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mAttack_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mDefense_level = 0;
        this._GEJLMHPBGFE_k__BackingField.mUid = 0;
        this._GEJLMHPBGFE_k__BackingField.mId = 0;
        pDVar5 = GDCDAPAAKAG["user_info"] as Dictionary<string, object>;
        var auStack_128 = ServerObjectParser.ParseUserInfoObj(pDVar5);
        this.BBAJDKOKOEO = auStack_128;
        bVar3 = GDCDAPAAKAG.ContainsKey("costume_list");
        if (bVar3)
        {
            pLVar6 = GDCDAPAAKAG["costume_list"] as List<object>;
            this.UpdateCostumeAll(pLVar6);
        }
        if ((GDCDAPAAKAG) != (null))
        {
            pLVar6 = GDCDAPAAKAG["char_list"] as List<object>;
            this.UpdateCharacterList(pLVar6);
            this_00 = GDCDAPAAKAG["char_equipment_list"] as List<object>;
            if ((this_00) != (null) && 0 < this_00.Count)
            {
                index = 0;
                do
                {
                    pDVar5 = this_00[index] as Dictionary<string, object>;
                    var auStack_128_00 = ServerObjectParser.ParseCharEquipmentObj(pDVar5);
                    var auStack_150 = auStack_128_00;
                    this.UpdateCharEquip(auStack_150);
                    index = (index) + (1);
                    iVar4 = this_00.Count;
                } while ((index) < (iVar4));
            }
            if ((GDCDAPAAKAG) != (null))
            {
                pLVar6 = GDCDAPAAKAG["total_equipment_list"] as List<object>;
                this.UpdateEquipmentList(pLVar6);
                if ((GDCDAPAAKAG) != (null))
                {
                    bVar3 = GDCDAPAAKAG.ContainsKey("nexus");
                    if (bVar3)
                    {
                        pDVar5 = GDCDAPAAKAG["nexus"] as Dictionary<string, object>;
                        var auStack_128_00 = ServerObjectParser.ParseNexusObj(pDVar5);
                        this._GEJLMHPBGFE_k__BackingField = auStack_128_00;
                    }
                    this.UpdateCharDictInfoAll();
                    return;
                }
            }
        }
    }

    public EquipmentObj[] GetUnInstalledEquips(EEQUIPMENT_SET_TYPE NCAEOMEOAMK, EEQUIPMENT_SLOT PNDOLNDIGDD)
    {
        EquipmentObj[] pGVar1;
        List<EquipmentObj> this_00;
        int uVar4;
        EquipmentObj GStack_98;

        pGVar1 = this.GetSortedEquips(NCAEOMEOAMK);
        this_00 = new();
        uVar4 = 0;
        do
        {
            if ((pGVar1.Length) <= (uVar4))
            {
                pGVar1 = this_00.ToArray();
                return pGVar1;
            }
            if ((pGVar1[uVar4].mUse_char_uid) == (0))
            {
                if (PNDOLNDIGDD != (0))
                {
                    if ((pGVar1[uVar4].mSlot) != PNDOLNDIGDD)
                    {
                        uVar4 = (uVar4) + (1);
                        continue;
                    }
                }
                var auStack_e0 = pGVar1[uVar4];
                GStack_98 = auStack_e0;
                this_00.Add(GStack_98);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public GameDefine.EEQUIPMENT_SET_TYPE LoadEquipSortType()
    {
        EEQUIPMENT_SET_TYPE GVar1;

        GVar1 = (EEQUIPMENT_SET_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.EQUIP_SORT_TYPE);
        return GVar1;
    }

    public void SaveEquipSortType(EEQUIPMENT_SET_TYPE EODEHPPLFGM)
    {
        LocalPlayerData.SetData_3(LocalPlayerData.Type.EQUIP_SORT_TYPE, (int)EODEHPPLFGM);
        return;
    }

    public void UpdateEquipment_1(EquipmentObj DKEENLDPPDI)
    {
        int key;
        bool bVar2;
        Dictionary<int, EquipmentObj> this_00;
        EquipmentObj GStack_78;

        bVar2 = this.NCKKMKJBGBI.ContainsKey(DKEENLDPPDI.mUID);
        this_00 = this.NCKKMKJBGBI;
        key = DKEENLDPPDI.mUID;
        if (bVar2)
        {
            var auStack_c0 = DKEENLDPPDI;
            GStack_78 = auStack_c0;
            this_00[key] = GStack_78;
        }
        else
        {
            var auStack_c0 = DKEENLDPPDI;
            GStack_78 = auStack_c0;
            this_00.Add(key, GStack_78);
        }
        return;
    }

    public bool CheckNewEquip(int AHJAPNIPEPO)
    {
        bool bVar1;
        bVar1 = this.NMKJEBAPNAP.CheckNewEquip(AHJAPNIPEPO);
        return bVar1;
    }

    public void ParseCharEquipment(Dictionary<string, object> GDCDAPAAKAG)
    {
        int key;
        Dictionary<string, object> GDCDAPAAKAG_00;

        GDCDAPAAKAG_00 = GDCDAPAAKAG["char_equipment"] as Dictionary<string, object>;
        var auStack_b0 = ServerObjectParser.ParseCharEquipmentObj(GDCDAPAAKAG_00);
        var GStack_128 = auStack_b0;
        this.UpdateCharEquip(GStack_128);
        var lVar11 = new int[8]
        {
            auStack_b0.mEquipment1Uid, auStack_b0.mEquipment2Uid,
            auStack_b0.mEquipment3Uid, auStack_b0.mEquipment4Uid,
            auStack_b0.mEquipment5Uid, auStack_b0.mEquipment6Uid,
            auStack_b0.mEquipmentAwaken_1, auStack_b0.mEquipmentAwaken_2
        };
        var uVar12 = lVar11.Length;
        if ((0) < (uVar12))
        {
            var uVar13 = 0;
            do
            {
                key = lVar11[uVar13];
                if ((key) != (0))
                {
                    var auStack_170 = this.NCKKMKJBGBI[key];
                    var auStack_b0_00 = auStack_170;
                    auStack_b0_00.mUse_char_uid = GStack_128.mUid;
                    this.NCKKMKJBGBI[key] = auStack_b0_00;
                }
                uVar13 = (uVar13) + (1);
            } while ((uVar13) < (uVar12));
        }
        return;
    }

    public void ClearLobbyCharNumGID()
    {
        int key;
        bool uVar1;
        Dictionary<int, CharacterObj> this_00;
        int iVar2;
        CharacterObj auStack_5f0;

        iVar2 = 0;
        do
        {
            var DStack_468 = this.LEKFEIDPLPI.GetEnumerator();
            var auStack_200 = DStack_468;
            iVar2 = (iVar2) + (1);
            do
            {
                uVar1 = auStack_200.MoveNext();
                if (!uVar1)
                {
                    goto LAB_016c18d4;
                }
                var auStack_2c8_00 = auStack_200.Current;
                auStack_5f0 = auStack_2c8_00.Value;
            } while ((auStack_5f0.mLobbyCharNum) != (iVar2));
            var auStack_2c8 = auStack_200.Current;
            var auStack_528 = auStack_2c8.Value;
            var auStack_318 = auStack_528;
            this_00 = this.LEKFEIDPLPI;
            auStack_2c8 = auStack_200.Current;
            key = auStack_2c8.Key;
            var auStack_640 = auStack_318;
            var auStack_120 = auStack_640;
            auStack_120.mLobbyCharNum = 0;
            this_00[key] = auStack_120;
        LAB_016c18d4:
            if ((iVar2) == (3))
            {
                return;
            }
        } while (true);
    }

    public void SetLobbyCharNum(int FCPIJADDPDE, int PKDMEJBCGEI)
    {
        Dictionary<int, CharacterObj> this_00;

        var auStack_1c0 = this.LEKFEIDPLPI[FCPIJADDPDE];
        this_00 = this.LEKFEIDPLPI;
        var auStack_210 = auStack_1c0;
        var auStack_100 = auStack_210;
        auStack_100.mLobbyCharNum = PKDMEJBCGEI;
        this_00[FCPIJADDPDE] = auStack_100;
        return;
    }

    public void SaveCostumeSortType(UI_CommonSort_Costume.eMENU EODEHPPLFGM)
    {
        LocalPlayerData.SetData_3(LocalPlayerData.Type.COSTUME_SORT_TYPE, (int)EODEHPPLFGM);
        return;
    }

    public bool CheckNewCostume(int AHJAPNIPEPO)
    {
        bool bVar1;
        bVar1 = this.NMKJEBAPNAP.CheckNewCostume(AHJAPNIPEPO);
        return bVar1;
    }

    public void AddLobbyBGItemObj(int ALDBJDMLJFN)
    {
        bool bVar1;
        bVar1 = this.mDicBackgroundObjList.ContainsKey(ALDBJDMLJFN);
        if (bVar1)
        {
            return;
        }
        this.mDicBackgroundObjList.Add(ALDBJDMLJFN, new() { mID = ALDBJDMLJFN, mInsertTime = 0, mUse = false });
        return;
    }

    public List<CharacterTableStr> GetCollectionCharTableList()
    {
        return this.NDGPINMENPF;
    }

    public List<CharCollectionStoryObj> GetCharCollectionStoryList()
    {
        return this.BBBHDIBLPGH;
    }

    public void ReceiveCollectionStoryReward()
    {
        if ((0) < (this._NPEAKMDAGME_k__BackingField))
        {
            this._NPEAKMDAGME_k__BackingField = (this._NPEAKMDAGME_k__BackingField) + (-(1));
        }
        return;
    }

    public void SetCollectionStory(Dictionary<string, object> GDCDAPAAKAG)
    {;
        bool bVar2;
        int index;
        Dictionary<string, object> GNBGAECDLEP;
        CharCollectionStoryObj GVar3;
        List<CharCollectionStoryObj> pLVar4;

        bVar2 = GDCDAPAAKAG.ContainsKey("char_collection_story");
        if (!(bVar2))
        {
            return;
        }
        GNBGAECDLEP = GDCDAPAAKAG["char_collection_story"] as Dictionary<string, object>;
        GVar3 = ServerObjectParser.ParseCharCollectionStoryObj(GNBGAECDLEP);
        var obj = GVar3;
        pLVar4 = this.BBBHDIBLPGH;
        index = pLVar4.FindIndex((CharCollectionStoryObj LGMPNDOONNL) =>
        {
            return (obj.mId) == (LGMPNDOONNL.mId);
        });
        pLVar4 = this.BBBHDIBLPGH;
        if ((index) < (0))
        {
            if ((pLVar4) != (null))
            {
                pLVar4.Add(obj);
                return;
            }
        }
        pLVar4.RemoveAt(index);
        if ((this.BBBHDIBLPGH) != (null))
        {
            this.BBBHDIBLPGH.Insert(index, obj);
            return;
        }
    }

    public List<int> GetCollectionGroupList()
    {
        return this.CCMJGNACLFE;
    }

    public void ReviveCharacterList(List<object> MELPBDKAJLA)
    {
        int iVar2;
        Dictionary<string, object> DGHADNOFDPD;
        int index;
        CharacterObj GStack_110;

        index = 0;
        do
        {
            iVar2 = MELPBDKAJLA.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            DGHADNOFDPD = MELPBDKAJLA[index] as Dictionary<string, object>;
            GStack_110 = this.UpdateCharacter(DGHADNOFDPD);
            index = (index) + (1);
        } while (true);
    }

    public bool IsExistCronousDie(CRONUS_GRADE IHPAGGKEFLD)
    {
        int iVar1;
        int iVar2;
        Dictionary<int, CharacterObj>.Enumerator DStack_2f0;
        CRONUS_GRADE GStack_64;

        GStack_64 = IHPAGGKEFLD;
        DStack_2f0 = this.LEKFEIDPLPI.GetEnumerator();
        var auStack_148 = DStack_2f0;
        while (true)
        {
            var uVar4 = auStack_148.MoveNext();
            if (!uVar4)
            {
                return false;
            }
            var auStack_210 = auStack_148.Current;
            var auStack_3b0 = auStack_210.Value;
            iVar2 = auStack_3b0.mCronusHardDie;
            iVar1 = auStack_3b0.mCronusDie;
            var bVar3 = GStack_64 == CRONUS_GRADE.NORMAL;
            if ((iVar1) == (1) && bVar3)
            {
                break;
            }
            bVar3 = GStack_64 == CRONUS_GRADE.HARD;
            if ((iVar2) == (1) && bVar3)
            {
                return true;
            }
        }
        return true;
    }

    public void SetMagicShopSlotList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD_00;
        int index;
        List<MagicShopSlotObj> this_01;
        MagicShopSlotObj GStack_120;
        MagicShopSlotObj GStack_c0;

        this.MOCPAIFOGBI.Clear();
        bVar2 = LKOBEGMOCCD.ContainsKey("magic_shop_slot_list");
        if (!(bVar2))
        {
            return;
        }
        this_00 = LKOBEGMOCCD["magic_shop_slot_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            LKOBEGMOCCD_00 = this_00[index] as Dictionary<string, object>;
            GStack_120 = ServerObjectParser.ParseMagicShopSlotObj(LKOBEGMOCCD_00);
            this_01 = this.MOCPAIFOGBI;
            var auStack_180 = GStack_120;
            if ((this_01) == (null))
            {
                break;
            }
            GStack_c0 = auStack_180;
            this_01.Add(GStack_c0);
            index = (index) + (1);
        }
    }

    public MagicShopSlotObj GetMagicShopSlot(int IDMNGAEOCBB)
    {
        List<MagicShopSlotObj> this_02;
        
        var index = IDMNGAEOCBB;
        this_02 = this.MOCPAIFOGBI;
        return this_02.Find((MagicShopSlotObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mIndex) == (index);
        });
    }

    public void AddMagicShopSlotList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        Dictionary<string, object> LKOBEGMOCCD_00;
        List<MagicShopSlotObj> this_00;
        MagicShopSlotObj GStack_f0;
        MagicShopSlotObj GStack_90;

        bVar2 = LKOBEGMOCCD.ContainsKey("magic_shop_slot");
        if (bVar2)
        {
            LKOBEGMOCCD_00 = LKOBEGMOCCD["magic_shop_slot"] as Dictionary<string, object>;
            GStack_f0 = ServerObjectParser.ParseMagicShopSlotObj(LKOBEGMOCCD_00);
            this_00 = this.MOCPAIFOGBI;
            var auStack_150 = GStack_f0;
            GStack_90 = auStack_150;
            this_00.Add(GStack_90);
        }
        return;
    }

    public List<ItemObj> GetItemObjs(GameDefine.EITEM_TYPE LAOGMABEEBH)
    {
        List<ItemObj> this_00;
        bool uVar1;
        ItemObj item;

        var auStack_90 = this.EKHHMPLDNCC.GetEnumerator();
        var pDStack_60 = auStack_90;
        this_00 = new();
        uVar1 = pDStack_60.MoveNext();
        while (true)
        {
            if (!uVar1)
            {
                return this_00;
            }
            var auVar2 = pDStack_60.Current;
            item = auVar2.Value;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            uVar1 = pDStack_60.MoveNext();
        }
        return null;
    }

    public void ReplaceMagicShopSlotList(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int index;
        Dictionary<string, object> LKOBEGMOCCD_00;
        List<MagicShopSlotObj> pLVar3;
        MagicShopSlotObj GStack_a0;

        bVar2 = LKOBEGMOCCD.ContainsKey("magic_shop_slot");
        if (bVar2)
        {
            LKOBEGMOCCD_00 = LKOBEGMOCCD["magic_shop_slot"] as Dictionary<string, object>;
            GStack_a0 = ServerObjectParser.ParseMagicShopSlotObj(LKOBEGMOCCD_00);
            var obj = GStack_a0;
            pLVar3 = this.MOCPAIFOGBI;
            index = pLVar3.FindIndex((MagicShopSlotObj LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.mIndex) == (obj.mIndex);
            });
            if ((-(1)) < (index))
            {
                this.MOCPAIFOGBI.RemoveAt(index);
            }
            pLVar3 = this.MOCPAIFOGBI;
            var auStack_100 = obj;
            GStack_a0 = auStack_100;
            pLVar3.Add(GStack_a0);
        }
        return;
    }

    public void UpdateNexus(NexusObj MMHECMHAGNH)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int[] pIVar9;

        iVar1 = MMHECMHAGNH.mCritical_damage_rate_level;
        iVar2 = MMHECMHAGNH.mSpell_resistance_rate_level;
        iVar3 = MMHECMHAGNH.mHp_level;
        iVar4 = MMHECMHAGNH.mCritical_rate_level;
        pIVar9 = MMHECMHAGNH.mSkillLevels;
        iVar5 = MMHECMHAGNH.mAttack_level;
        iVar6 = MMHECMHAGNH.mDefense_level;
        iVar7 = MMHECMHAGNH.mUid;
        iVar8 = MMHECMHAGNH.mId;
        this._GEJLMHPBGFE_k__BackingField.mBuff_list = MMHECMHAGNH.mBuff_list;
        this._GEJLMHPBGFE_k__BackingField.mSkillLevels = pIVar9;
        this._GEJLMHPBGFE_k__BackingField.mCritical_damage_rate_level = iVar1;
        this._GEJLMHPBGFE_k__BackingField.mSpell_resistance_rate_level = iVar2;
        this._GEJLMHPBGFE_k__BackingField.mHp_level = iVar3;
        this._GEJLMHPBGFE_k__BackingField.mCritical_rate_level = iVar4;
        this._GEJLMHPBGFE_k__BackingField.mAttack_level = iVar5;
        this._GEJLMHPBGFE_k__BackingField.mDefense_level = iVar6;
        this._GEJLMHPBGFE_k__BackingField.mUid = iVar7;
        this._GEJLMHPBGFE_k__BackingField.mId = iVar8;
        return;
    }

    public void DeckSetting(Dictionary<string, object> GDCDAPAAKAG)
    {
        List<List<BattleDeckObj>> pLVar1;

        pLVar1 = ServerObjectParser.ParsDeckGroupListObj(GDCDAPAAKAG);
        this._GMBBNBDKAAA_k__BackingField = pLVar1;
        return;
    }

    public bool DeckDelete(int FGNBLEPEEJI)
    {
        int iVar1;
        List<List<BattleDeckObj>> this_00;

        this_00 = this._GMBBNBDKAAA_k__BackingField;
        if ((this_00) != (null))
        {
            iVar1 = this_00.Count;
            if ((FGNBLEPEEJI) < (iVar1))
            {
                this._GMBBNBDKAAA_k__BackingField.RemoveAt(FGNBLEPEEJI);
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    public bool DeckEqualCheck(int FGNBLEPEEJI, List<ArrangedChar> EIDECJEIJMO)
    {
        bool bVar1;
        float fVar2;
        float fVar3;
        int iVar4;
        int iVar5;
        EPvPCharacterType iVar5_00;
        int iVar7;
        List<List<BattleDeckObj>> this_00;
        List<BattleDeckObj> pLVar11;
        int iVar12;
        int index;
        bool uVar13;
        ArrangedChar GStack_5b0;
        ArrangedChar GStack_4a8;
        Vector2 VStack_3a0;
        ArrangedChar GStack_398;
        
        this_00 = this._GMBBNBDKAAA_k__BackingField;
        if ((this_00) != (null))
        {
            iVar5 = this_00.Count;
            if ((FGNBLEPEEJI) < (iVar5))
            {
                index = 0;
                do
                {
                    iVar5 = EIDECJEIJMO.Count;
                    if ((iVar5) <= (index))
                    {
                        return true;
                    }
                    var GStack_188 = EIDECJEIJMO[index];
                    iVar4 = GStack_188.mCharUid;
                    var auStack_290 = EIDECJEIJMO[index];
                    iVar12 = auStack_290.mX;
                    GStack_398 = EIDECJEIJMO[index];
                    VStack_3a0 = new(iVar12, GStack_398.mY);
                    fVar2 = VStack_3a0.x;
                    fVar3 = VStack_3a0.y;
                    GStack_4a8 = EIDECJEIJMO[index];
                    bVar1 = GStack_4a8.mIsLeader;
                    GStack_5b0 = EIDECJEIJMO[index];
                    iVar5_00 = GStack_5b0.mCharObj.mChar_type;
                    iVar12 = 0;
                    uVar13 = false;
                    while (true)
                    {
                        pLVar11 = this._GMBBNBDKAAA_k__BackingField[FGNBLEPEEJI];
                        iVar7 = pLVar11.Count;
                        if ((iVar7) <= (iVar12))
                        {
                            break;
                        }
                        pLVar11 = this._GMBBNBDKAAA_k__BackingField[FGNBLEPEEJI];
                        var GStack_188_0 = pLVar11[iVar12];
                        var auStack_290_00 = new BattleDeckObj()
                        {
                            mCharUID = iVar4,
                            mLocation = new(fVar2, fVar3),
                            mIsLeader = bVar1,
                            mType = iVar5_00
                        };
                        var lStack_80 = GStack_188_0;
                        var uVar6_00 = lStack_80.Equals(auStack_290_00);
                        uVar13 = (uVar13) || (uVar6_00);
                        iVar12 = (iVar12) + (1);
                    }
                    index = (index) + (1);
                } while (uVar13);
            }
        }
        return false;
    }

    public void DeckSave(int FGNBLEPEEJI, List<ArrangedChar> EIDECJEIJMO)
    {
        bool bVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        List<List<BattleDeckObj>> this_00;
        List<BattleDeckObj> value;
        List<List<BattleDeckObj>> this_01;
        int index;
        ArrangedChar GStack_5c0;
        ArrangedChar GStack_4b8;
        ArrangedChar GStack_3b0;
        ArrangedChar GStack_2a8;
        ArrangedChar GStack_1a0;

        if ((this._GMBBNBDKAAA_k__BackingField) == (null))
        {
            this_00 = new();
            this._GMBBNBDKAAA_k__BackingField = this_00;
        }
        value = new();
        index = 0;
        while (true)
        {
            iVar6 = EIDECJEIJMO.Count;
            if ((iVar6) <= (index))
            {
                iVar6 = this._GMBBNBDKAAA_k__BackingField.Count;
                this_01 = this._GMBBNBDKAAA_k__BackingField;
                if ((FGNBLEPEEJI) < (iVar6))
                {
                    this_01[FGNBLEPEEJI] = value;
                }
                else
                {
                    this_01.Add(value);
                }
                return;
            }
            GStack_1a0 = EIDECJEIJMO[index];
            iVar6 = GStack_1a0.mCharUid;
            GStack_2a8 = EIDECJEIJMO[index];
            iVar4 = GStack_2a8.mX;
            GStack_3b0 = EIDECJEIJMO[index];
            iVar3 = GStack_3b0.mY;
            if ((EIDECJEIJMO) == (null))
            {
                break;
            }
            GStack_4b8 = EIDECJEIJMO[index];
            bVar2 = GStack_4b8.mIsLeader;
            GStack_5c0 = EIDECJEIJMO[index];
            bVar1 = GStack_5c0.mIsNexus;
            iVar5 = Convert.ToInt32((bVar1) != (false));

            var auStack_98 = new BattleDeckObj()
            {
                mCharUID = iVar6,
                mIsLeader = bVar2,
                mLocation = new(iVar4, iVar3),
                mType = (EPvPCharacterType)iVar5
            };
            value.Add(auStack_98);
            index = (index) + (1);
        }
    }

    public void AddChatBlockUser(long NCBKBOGDOJO)
    {
        this.IDGBDFKDMCJ.Add(NCBKBOGDOJO);
        return;
    }

    public void RemoveChatBlockUser(long NCBKBOGDOJO)
    {
        bool bVar1;

        bVar1 = this.IDGBDFKDMCJ.Contains(NCBKBOGDOJO);
        if (!(bVar1))
        {
            return;
        }
        this.IDGBDFKDMCJ.Remove(NCBKBOGDOJO);
        return;
    }

}