using static GameDefine;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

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
    private GameDefine.UserGoodsObj _JDNDEJEMJON_k__BackingField;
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
#if UNITY_ANDROID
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

    public UserInfo()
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

    internal int GetRepresentativeCharResourceTableID_ByCharUID(int IBLKAODCBPD)
    {
        throw new NotImplementedException();
    }

    internal bool IsAbleToAttack()
    {
        throw new NotImplementedException();
    }

    internal bool IsAbleToJoinUltimateEvolution()
    {
        throw new NotImplementedException();
    }

    internal bool IsDoingVisit()
    {
        throw new NotImplementedException();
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
                iVar1 = KDKDABOMHEC.mOfferwallHour;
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
                iVar1 = KDKDABOMHEC.mOfferwallHour;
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
}