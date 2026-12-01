using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;
using static UIManager;
using static UPResourceManager;

public class WorldBossAttackManager : MonoSingletonT<WorldBossAttackManager>
{
    public GameDefine.WorldBossAttack mWorldBossAttackTable;
    public string mDungeon_unique_key;
    public int mBest_damage;
    private long HJDLIFGABHI;
    private long FMEOKHNJBKH;
    public long mLastUserID;
    public string mLastUserNickName;
    public float mProgressBarValue;
    public long mCurrentHP;
    public List<int> mBanCharIDList;
    public bool mEndPacket;
    public bool mSynchronizationMessage;
    public bool mErrorPacket;
    public bool mOtherUserOK;
    public bool mChatFail;
    public bool mFailOK; 
    public long mTurnDamage;
    public Dictionary<string, object> mDicWorldBossAttackMainRecv;
    public bool mVisit;

    private WorldBossAttackGoodsBuyInfoObj _FGBEPPCPKFH_k__BackingField;

    private WorldBossAttackSeasonObj _EGMLNLLINNA_k__BackingField;
    public WorldBossAttackSeasonObj mWorldBossAttackSeasonObj
    {
        get => _EGMLNLLINNA_k__BackingField;
        set => _EGMLNLLINNA_k__BackingField = value;
    }

    private WorldBossAttackMain _JCFHOJODBFI_k__BackingField;
    public WorldBossAttackMain mWorldBossAttackMain
    {
        get => _JCFHOJODBFI_k__BackingField;
        set => _JCFHOJODBFI_k__BackingField = value;
    }

    public enum eSTATE
    {
        CLOSING = -1,
        SEASON_PRE = 0,
        SEASON = 1,
        BOSS_DIE = 2,
        SEASON_POST = 3
    }

    public struct WorldBossAttackMain
    {
        public WorldBossAttackDamageRank mWorldBossAttackDamageRank;
        public WorldBossAttackJoinRank mWorldBossAttackJoinRank;

        public struct WorldBossAttackDamageRank
        {
            public long mUserID;
            public int mRank;
            public long mDamage;
        }

        public struct WorldBossAttackJoinRank
        {
            public long mUserID;
            public int mRank;
            public int mCount; 
        }
    }

    public struct WorldBossAttackSeasonObj
    {
        public int mSeason;
        public long mStartTime;
        public long mEndTime;
        public long mIconTime;
        public int mBossID;
        public eSTATE mCurrentStep;
        public long mNextStepTime;
        public long mMaxHP;
        public long mFromDamage;
        public long mLastUserID;
        public List<int> mBanInfoList;
    }

    public struct WorldBossAttackGoodsBuyInfoObj
    {
        public int mCount;
        public int mPrice;
    }

    public WorldBossAttackManager()
    {
        mDungeon_unique_key = "";
    }

    public void Awake()
    {
        UnityEngine.Object target;
        target = this.gameObject;
        UnityEngine.Object.DontDestroyOnLoad(target);
    }

    public string GetSeasonBanText()
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        string pSVar4;
        string pSVar5;
        string pSVar6;
        string pSVar7;
        string ELOCFOGNIBA;
        List<int> pLVar8;

        pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
        iVar1 = pLVar8.Count;
        switch (iVar1)
        {
            case 1:
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("worldboss_attack_0015_1");
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[0];
                if ((pTVar2) != (null))
                {
                    pSVar4 = pTVar2.GetCharacterName(iVar1);
                    pSVar3 = UtilityClass.StrFormat(pSVar3, pSVar4);
                    return pSVar3;
                }
                break;
            case 2:
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("worldboss_attack_0015_2");
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[0];
                if ((pTVar2) != (null))
                {
                    pSVar4 = pTVar2.GetCharacterName(iVar1);
                    pTVar2 = TableManager.Instance;
                    pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                    iVar1 = pLVar8[1];
                    if ((pTVar2) != (null))
                    {
                        pSVar5 = pTVar2.GetCharacterName(iVar1);
                        pSVar3 = UtilityClass.StrFormat(pSVar3, pSVar4, pSVar5);
                        return pSVar3;
                    }
                }
                break;
            case 3:
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("worldboss_attack_0015_3");
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[0];
                pSVar4 = pTVar2.GetCharacterName(iVar1);
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[1];
                pSVar5 = pTVar2.GetCharacterName(iVar1);
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[2];
                if ((pTVar2) != (null))
                {
                    pSVar6 = pTVar2.GetCharacterName(iVar1);
                    pSVar3 = UtilityClass.StrFormat(pSVar3, pSVar4, pSVar5, pSVar6);
                    return pSVar3;
                }
                break;
            case 4:
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("worldboss_attack_0015_4");
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[0];
                pSVar4 = pTVar2.GetCharacterName(iVar1);
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[1];
                pSVar5 = pTVar2.GetCharacterName(iVar1);
                pTVar2 = TableManager.Instance;
                pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                iVar1 = pLVar8[2];
                if ((pTVar2) != (null))
                {
                    pSVar6 = pTVar2.GetCharacterName(iVar1);
                    pTVar2 = TableManager.Instance;
                    pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
                    iVar1 = pLVar8[3];
                    if ((pTVar2) != (null))
                    {
                        pSVar7 = pTVar2.GetCharacterName(iVar1);
                        pSVar3 = UtilityClass.StrFormat(pSVar3, pSVar4, pSVar5, pSVar6, pSVar7);
                        return pSVar3;
                    }
                }
                break;
            case 5:
                break;
            default:
                return String.Empty;
        }
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("worldboss_attack_0015_5");
        pTVar2 = TableManager.Instance;
        pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
        iVar1 = pLVar8[0];
        pSVar4 = pTVar2.GetCharacterName(iVar1);
        pTVar2 = TableManager.Instance;
        pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
        iVar1 = pLVar8[1];
        pSVar5 = pTVar2.GetCharacterName(iVar1);
        pTVar2 = TableManager.Instance;
        pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
        iVar1 = pLVar8[2];
        if ((pTVar2) != (null))
        {
            pSVar6 = pTVar2.GetCharacterName(iVar1);
            pTVar2 = TableManager.Instance;
            pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
            iVar1 = pLVar8[3];
            pSVar7 = pTVar2.GetCharacterName(iVar1);
            pTVar2 = TableManager.Instance;
            pLVar8 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
            iVar1 = pLVar8[4];
            if ((pTVar2) != (null))
            {
                ELOCFOGNIBA = pTVar2.GetCharacterName(iVar1);
                pSVar3 = UtilityClass.StrFormat(pSVar3, pSVar4, pSVar5, pSVar6, pSVar7, ELOCFOGNIBA);
                return pSVar3;
            }
        }
        return string.Empty;
    }

    public bool PacketErrorCheckInGame(string KDPNCCJAEGD)
    {
        bool bVar2;
        UIManager.eMAIN_UI UVar3;
        GameDefine.ESTAGE_TYPE GVar4;
        UIManager pUVar5;
        GameInfo this_00;
        CommonMessageBox this_01;
        UI_WorldBoss_Attack this_03;

        pUVar5 = UIManager.Instance;
        UVar3 = pUVar5.GetCurrentMainUiType();
        if ((UVar3) == (UIManager.eMAIN_UI.UI_Battle))
        {
            this_00 = GameInfo.Instance;
            GVar4 = this_00.GetStageType();
            if (GVar4 != GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                return false;
            }
            if ((this.mErrorPacket) == (false))
            {
                this.mSynchronizationMessage = true;
                this.mErrorPacket = true;
                WorldBossPause();
                this_01 = CommonMessageBox.Instance;
                this_01.ShowOk(KDPNCCJAEGD, string.Empty, string.Empty, (IHDIMAPMCNH) =>
                {
                    BattleController.EControlType BVar1;
                    TimeController this_00;
                    BattlePartyManager this_01;
                    BattleParty this_02;
                    UI_Battle this_03;
                    BattleRule this_04;
                    if ((IHDIMAPMCNH) == (UI_MessageBox.Action.OKorNO))
                    {
                        this_00 = TimeController.Instance;
                        this_00.NotifyGamePause(false);
                        this.mFailOK = true;
                        this_01 = BattlePartyManager.Instance;
                        this_02 = this_01.GetUserParty();
                        BVar1 = this_02.GetControllerType();
                        if ((BVar1) != (BattleController.EControlType.AI))
                        {
                            this_03 = UI_Battle.Instance;
                            this_03.ShowIngameUI(false);
                            this_04 = BattleRule.Instance;
                            this_04.GotoState(BattleRule.EBATTLE_RULE_STATE.Show_BattleResult);
                            return;
                        }
                    }
                    return;
                });
            }
            return true;
        }
        pUVar5 = UIManager.Instance;
        UVar3 = pUVar5.GetCurrentMainUiType();
        if ((UVar3) != (UIManager.eMAIN_UI.UI_WorldBoss_Attack))
        {
            return false;
        }
        pUVar5 = UIManager.Instance;
        this_03 = pUVar5.GetCurrentMainUI() as UI_WorldBoss_Attack;
        bVar2 = this_03 != null;
        if (bVar2)
        {
            this_03.ShowLock();
        }
        return false;
    }

    public void WorldBossPause()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        BattlePartyManager pBVar3;
        BattleParty this_00;
        GameInfo this_01;
        TimeController this_02;
        Camera x;
        UIManager this_03;
        UICamera this_04;
        GameObject this_05;

        pBVar3 = BattlePartyManager.Instance;
        this_00 = pBVar3.GetUserParty();
        this_00.HideNotUserPawnInfo();
        this_01 = GameInfo.Instance;
        GVar2 = this_01.GetStageType();
        if (GVar2 != GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_02 = TimeController.Instance;
            this_02.NotifyGamePause(true);
        }
        pBVar3 = BattlePartyManager.Instance;
        x = pBVar3.GetCurSkillCamera();
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_03 = UIManager.Instance;
        this_04 = this_03.mUiCamera;
        this_05 = this_04.gameObject;
        this_05.SetActive(true);
        return;
    }

    public WorldBossAttackSeasonObj ParseWorldBossAttackSeasonObj(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        long iVar7;
        long iVar8;
        long iVar9;
        long iVar10;
        long iVar11;
        long iVar12;
        long iVar13;
        string pSVar14;
        List<int> this_00;
        List<object> this_01;
        object value;
        int index;

        pUVar6 = KPKFOPLHEJN["season"];
        iVar2 = Convert.ToInt32(pUVar6);
        pUVar6 = KPKFOPLHEJN["start_time"];
        iVar7 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["end_time"];
        iVar8 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["icon_time"];
        iVar9 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["boss_id"];
        iVar3 = Convert.ToInt32(pUVar6);
        pUVar6 = KPKFOPLHEJN["current_step"];
        iVar4 = Convert.ToInt32(pUVar6);
        pUVar6 = KPKFOPLHEJN["next_step_time"];
        iVar10 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["max_hp"];
        iVar11 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["from_damage"];
        iVar12 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["last_user_id"];
        iVar13 = Convert.ToInt64(pUVar6);
        pUVar6 = KPKFOPLHEJN["last_user_nickname"];
        pSVar14 = Convert.ToString(pUVar6);
        this.mLastUserNickName = pSVar14;
        this_00 = new();
        this_01 = KPKFOPLHEJN["ban_info"] as List<object>;
        index = 0;
        while (true)
        {
            iVar5 = this_01.Count;
            if ((iVar5) <= (index))
            {
                this._EGMLNLLINNA_k__BackingField.mSeason = iVar2;
                this._EGMLNLLINNA_k__BackingField.mStartTime = iVar7;
                this._EGMLNLLINNA_k__BackingField.mEndTime = iVar8;
                this._EGMLNLLINNA_k__BackingField.mIconTime = iVar9;
                this._EGMLNLLINNA_k__BackingField.mBossID = iVar3;
                this._EGMLNLLINNA_k__BackingField.mCurrentStep = (eSTATE)iVar4;
                this._EGMLNLLINNA_k__BackingField.mNextStepTime = iVar10;
                this._EGMLNLLINNA_k__BackingField.mMaxHP = iVar11;
                this._EGMLNLLINNA_k__BackingField.mBanInfoList = this_00;
                this._EGMLNLLINNA_k__BackingField.mFromDamage = iVar12;
                this._EGMLNLLINNA_k__BackingField.mLastUserID = iVar13;
                return this._EGMLNLLINNA_k__BackingField;
            }
            value = this_01[index];
            iVar5 = Convert.ToInt32(value);
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(iVar5);
            index = (index) + (1);
        }
        return new();
    }

    public void InitTurnDamage()
    {
        this.mTurnDamage = 0;
        return;
    }

    public String GetBossName()
    {
        GameDefine.eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE iVar1;
        TableManager this_00;
        string pSVar2;
        GameInfo this_01;
        string ppSVar3;
        GameDefine.StageStr GStack_128;

        iVar1 = this.mWorldBossAttackTable.mDifficulty;
        if ((iVar1) == GameDefine.eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE.HIGH)
        {
            this_00 = TableManager.Instance;
            ppSVar3 = "worldboss_attack_diff_3";
        }
        else if (iVar1 == GameDefine.eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE.MEDIUM)
        {
            this_00 = TableManager.Instance;
            ppSVar3 = "worldboss_attack_diff_2";
        }
        else
        {
            if ((iVar1) != GameDefine.eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE.LOW)
            {
                pSVar2 = String.Empty;
                this_01 = GameInfo.Instance;
                GStack_128 = this_01.CurrentStage;
                pSVar2 = UtilityClass.StrFormat("{0} {1}", pSVar2, GStack_128.mStage_NameStr);
                return pSVar2;
            }
            this_00 = TableManager.Instance;
            ppSVar3 = "worldboss_attack_diff_1";
        }
        pSVar2 = this_00.GetDescription(ppSVar3);
        this_01 = GameInfo.Instance;
        GStack_128 = this_01.CurrentStage;
        pSVar2 = UtilityClass.StrFormat("{0} {1}", pSVar2, GStack_128.mStage_NameStr);
        return pSVar2;
    }

    public void ParseGetWorldBossAttackHP(Dictionary<string, object> KPKFOPLHEJN)
    {
        object pUVar1;
        long iVar2;
        long uVar3;

        pUVar1 = KPKFOPLHEJN["max_hp"];
        iVar2 = Convert.ToInt64(pUVar1);
        this.HJDLIFGABHI = iVar2;
        pUVar1 = KPKFOPLHEJN["from_damage"];
        iVar2 = Convert.ToInt64(pUVar1);
        this.FMEOKHNJBKH = iVar2;
        uVar3 = (this.HJDLIFGABHI) - (iVar2);
        this.mCurrentHP = uVar3;
        this.mProgressBarValue = (uVar3) / ((float) this.HJDLIFGABHI);
        return;
    }

    public bool IsOpened()
    {
        bool bVar1;
        DateTime d1;
        DateTime d2;
        long POLJIIDCPPP;
        double dVar2;
        TimeSpan local_28;

        if ((this._EGMLNLLINNA_k__BackingField.mCurrentStep) == eSTATE.SEASON)
        {
            bVar1 = this.mLastUserNickName.Equals(String.Empty);
            if (bVar1)
            {
                POLJIIDCPPP = this._EGMLNLLINNA_k__BackingField.mEndTime;
                d1 = ServerTimeInfo.TempTimestampToDateTime(POLJIIDCPPP);
                d2 = ServerTimeInfo.GetServerCurrentTime(true);
                local_28 = d1 - d2;
                dVar2 = local_28.Ticks;
                return 0 < (dVar2);
            }
        }
        return false;
    }

    public void WorldBossAttackDamage(long LFOOHABGACA)
    {
        long lVar1;
        long uVar2;

        lVar1 = (this.FMEOKHNJBKH) + (LFOOHABGACA);
        this.FMEOKHNJBKH = lVar1;
        uVar2 = (this.HJDLIFGABHI) - (lVar1);
        this.mTurnDamage = (this.mTurnDamage) + (LFOOHABGACA);
        this.mCurrentHP = uVar2;
        this.mProgressBarValue = (uVar2) / ((float)this.HJDLIFGABHI);
        return;
    }

    public void SetBanCharIDList(List<object> KPKFOPLHEJN)
    {
        byte bVar1;
        int iVar2;
        int iVar3;
        List<int> pLVar4;
        Dictionary<string, object> this_00;
        object pUVar5;
        TableManager this_01;
        List<CharacterTableStr> this_02;
        int index;
        int index_00;
        CharacterTableStr GStack_118;
        
        pLVar4 = new();
        this.mBanCharIDList = pLVar4;
        index = 0;
        while (true)
        {
            iVar3 = KPKFOPLHEJN.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            this_00 = KPKFOPLHEJN[index] as Dictionary<string, object>;
            pUVar5 = this_00["attack_range_id"];
            iVar3 = Convert.ToInt32(pUVar5);
            this_01 = TableManager.Instance;
            pUVar5 = this_00["char_group"];
            iVar2 = Convert.ToInt32(pUVar5);
            this_02 = this_01.GetCharacterTableListByGroupId(iVar2);
            index_00 = 0;
            while (true)
            {
                iVar2 = this_02.Count;
                if ((iVar2) <= (index_00))
                {
                    break;
                }
                GStack_118 = this_02[index_00];
                if ((iVar3) == (GStack_118.mAttackRangeTableID))
                {
                    pLVar4 = this.mBanCharIDList;
                    GStack_118 = this_02[index_00];
                    pLVar4.Add(GStack_118.mID);
                }
                index_00 = (index_00) + (1);
            }
            index = (index) + (1);
        }
    }

    public void SetWorldBossAttackGoodsBuyInfoObj(Dictionary<string, object> KPKFOPLHEJN)
    {
        WorldBossAttackGoodsBuyInfoObj WVar1;
        int iVar2;
        int iVar3;
        object pUVar4;

        pUVar4 = KPKFOPLHEJN["count"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = KPKFOPLHEJN["price"];
        iVar3 = Convert.ToInt32(pUVar4);
        WVar1.mPrice = iVar3;
        WVar1.mCount = iVar2;
        this._FGBEPPCPKFH_k__BackingField = WVar1;
        return;
    }

    public void CheckSuccess()
    {
        bool bVar3;
        eMAIN_UI UVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        UIManager pUVar6;
        GameInfo this_00;
        UserInfo this_01;
        CommonMessageBox this_02;
        TableManager this_03;
        string pSVar7;
        UI_WorldBoss_Attack this_05;
        string IPJKHGDPJFJ;
        UserInfoObj GStack_108;

        pUVar6 = UIManager.Instance;
        UVar4 = pUVar6.GetCurrentMainUiType();
        if ((UVar4) == (UIManager.eMAIN_UI.UI_Battle))
        {
            this_00 = GameInfo.Instance;
            GVar5 = this_00.GetStageType();
            if (GVar5 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                return;
            }
            bVar3 = this.mLastUserNickName.Equals(String.Empty);
            if (bVar3)
            {
                return;
            }
            if (!this.mEndPacket)
            {
                return;
            }
            this.mEndPacket = true;
            this_01 = UserInfo.Instance;
            GStack_108 = this_01.UserInfoObj;
            var pMVar8 = this.mLastUserNickName;
            bVar3 = GStack_108.mGameNickName.Equals(pMVar8);
            if (bVar3)
            {
                return;
            }
            this.mSynchronizationMessage = true;
            this.WorldBossPause();
            this_02 = CommonMessageBox.Instance;
            this_03 = TableManager.Instance;
            pSVar7 = this_03.GetDescription("worldboss_attack_0016");
            IPJKHGDPJFJ = this.mLastUserNickName;
            pSVar7 = UtilityClass.StrFormat(pSVar7, IPJKHGDPJFJ);
            if ((this_02) != (null))
            {
                this_02.ShowOk(pSVar7, string.Empty, string.Empty, (HAIGDEJKPGC) =>
                {
                    BattleController.EControlType BVar1;
                    TimeController this_00;
                    BattlePartyManager this_01;
                    BattleParty this_02;
                    UI_Battle this_03;
                    BattleRule this_04;
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.OKorNO))
                    {
                        this_00 = TimeController.Instance;
                        this_00.NotifyGamePause(false);
                        this.mOtherUserOK = true;
                        this_01 = BattlePartyManager.Instance;
                        this_02 = this_01.GetUserParty();
                        BVar1 = this_02.GetControllerType();
                        if ((BVar1) != (BattleController.EControlType.AI))
                        {
                            this_03 = UI_Battle.Instance;
                            this_03.ShowIngameUI(false);
                            this_04 = BattleRule.Instance;
                            this_04.GotoState(BattleRule.EBATTLE_RULE_STATE.Show_BattleResult);
                            return;
                        }
                    }
                    return;
                });
                return;
            }
        }
        pUVar6 = UIManager.Instance;
        UVar4 = pUVar6.GetCurrentMainUiType();
        if ((UVar4) != (UIManager.eMAIN_UI.UI_WorldBoss_Attack))
        {
            pUVar6 = UIManager.Instance;
            if ((pUVar6) != (null))
            {
                UVar4 = pUVar6.GetCurrentMainUiType();
                if ((UVar4) != (UIManager.eMAIN_UI.UI_Lobby))
                {
                    return;
                }
                this.SendRefreshServerInfo();
                return;
            }
        }
        pUVar6 = UIManager.Instance;
        this_05 = pUVar6.GetCurrentMainUI() as UI_WorldBoss_Attack;
        bVar3 = this_05 != null;
        if (!(bVar3))
        {
            return;
        }
        this_05.ShowLock();
        return;
    }

    public void FailProcess()
    {
        bool bVar3;
        eMAIN_UI UVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        UIManager pUVar6;
        GameInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string pSVar7;
        UI_WorldBoss_Attack this_04;
        string IPJKHGDPJFJ;

        pUVar6 = UIManager.Instance;
        UVar4 = pUVar6.GetCurrentMainUiType();
        if ((UVar4) == (UIManager.eMAIN_UI.UI_Battle))
        {
            this_00 = GameInfo.Instance;
            GVar5 = this_00.GetStageType();
            if (GVar5 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                return;
            }
            if (this.mEndPacket)
            {
                return;
            }
            this.mEndPacket = true;
            this.mSynchronizationMessage = true;
            this.WorldBossPause();
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            pSVar7 = this_02.GetDescription("worldboss_attack_0031");
            IPJKHGDPJFJ = this.mLastUserNickName;
            pSVar7 = UtilityClass.StrFormat(pSVar7, IPJKHGDPJFJ);
            this_01.ShowOk(pSVar7, string.Empty, string.Empty, (HAIGDEJKPGC) =>
            {
                BattleController.EControlType BVar1;
                TimeController this_00;
                BattlePartyManager this_01;
                BattleParty this_02;
                UI_Battle this_03;
                BattleRule this_04;

                if ((HAIGDEJKPGC) == (UI_MessageBox.Action.OKorNO))
                {
                    this_00 = TimeController.Instance;
                    this_00.NotifyGamePause(false);
                    this.mFailOK = true;
                    this_01 = BattlePartyManager.Instance;
                    this_02 = this_01.GetUserParty();
                    BVar1 = this_02.GetControllerType();
                    if ((BVar1) != (BattleController.EControlType.AI))
                    {
                        this_03 = UI_Battle.Instance;
                        this_03.ShowIngameUI(false);
                        this_04 = BattleRule.Instance;
                        this_04.GotoState(BattleRule.EBATTLE_RULE_STATE.Show_BattleResult);
                        return;
                    }
                }
                return;
            });
            return;
        }
        pUVar6 = UIManager.Instance;
        UVar4 = pUVar6.GetCurrentMainUiType();
        if ((UVar4) != (UIManager.eMAIN_UI.UI_WorldBoss_Attack))
        {
            pUVar6 = UIManager.Instance;
            if ((pUVar6) != (null))
            {
                UVar4 = pUVar6.GetCurrentMainUiType();
                if ((UVar4) != (UIManager.eMAIN_UI.UI_Lobby))
                {
                    return;
                }
                this.SendRefreshServerInfo();
                return;
            }
        }
        pUVar6 = UIManager.Instance;
        this_04 = pUVar6.GetCurrentMainUI() as UI_WorldBoss_Attack;
        bVar3 = this_04 != null;
        if (!(bVar3))
        {
            return;
        }
        this_04.ShowLock();
        return;
    }

    public void SendRefreshServerInfo()
    {
        NetworkManager this_00;
        HttpData_SetRefreshServerInfo BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_SetRefreshServerInfo>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
        {
            bool bVar2;
            eMAIN_UI UVar3;
            object pUVar4;
            bool uVar6;
            Dictionary<string, object> KPKFOPLHEJN_00;
            UIManager pUVar7;
            UI_Lobby this_00;
            UI_Lobby_RightButtons this_01;
            WorldBossAttackSeasonObj WStack_90;

            bVar2 = KPKFOPLHEJN.ContainsKey("world_boss_attack_info");
            if (!(bVar2))
            {
                return;
            }
            pUVar4 = KPKFOPLHEJN["world_boss_attack_info"];
            uVar6 = pUVar4.Equals(null);
            if (uVar6)
            {
                return;
            }
            KPKFOPLHEJN_00 = KPKFOPLHEJN["world_boss_attack_info"] as Dictionary<string, object>;
            WStack_90 = this.ParseWorldBossAttackSeasonObj(KPKFOPLHEJN_00);
            pUVar7 = UIManager.Instance;
            UVar3 = pUVar7.GetCurrentMainUiType();
            if ((UVar3) != (UIManager.eMAIN_UI.UI_Lobby))
            {
                return;
            }
            pUVar7 = UIManager.Instance;
            this_00 = pUVar7.GetCurrentMainUI() as UI_Lobby;
            bVar2 = this_00 != null;
            if (bVar2)
            {
                bVar2 = this_00.GetGroupMainActive();
                if (bVar2)
                {
                    this_01 = this_00.GetRightButtons();
                    this_01.OpenWorldBossAttack();
                }
            }
            return;
        }, false);
        return;
    }

    public bool isBanChar(CharacterObj DMFICGMCGLO)
    {
        bool bVar1;
        CharacterObj GStack_1b0;
        CharacterObj GStack_f0;

        GStack_f0 = DMFICGMCGLO;
        bVar1 = this.isSeasonBan(GStack_f0);
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            GStack_1b0 = DMFICGMCGLO;
            bVar1 = this.isUseBanChar(GStack_1b0);
        }
        return bVar1;
    }

    public bool isSeasonBan(CharacterObj DMFICGMCGLO)
    {
        int iVar1;
        TableManager this_00;
        int index;
        List<int> pLVar2;
        CharacterTableStr GStack_108;

        this_00 = TableManager.Instance;
        GStack_108 = this_00.GetCharacterTable(DMFICGMCGLO.mID);
        index = 0;
        do
        {
            pLVar2 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
            iVar1 = pLVar2.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            pLVar2 = this._EGMLNLLINNA_k__BackingField.mBanInfoList;
            iVar1 = pLVar2[index];
            index = (index) + (1);
        } while ((iVar1) != (GStack_108.mCharacterGroupUID));
        return true;
    }

    public bool isUseBanChar(CharacterObj DMFICGMCGLO)
    {
        int iVar1;
        int index;

        index = 0;
        do
        {
            iVar1 = this.mBanCharIDList.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            iVar1 = this.mBanCharIDList[index];
            index = (index) + (1);
        } while ((iVar1) != (DMFICGMCGLO.mID));
        return true;
    }

    public bool IsWorldBossAttackChapter()
    {
        GameInfo this_00;
        ChapterStr GStack_a8;

        this_00 = GameInfo.Instance;
        GStack_a8 = this_00.CurrentChapter;
        return (GStack_a8.mType) == ChapterType.World_Boss_Attack;
    }

    public void ShowSeasonBanOverlap()
    {
        var this_00 = UIManager.Instance.CreateSubUI(eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
        var AHBJNFOEKMG = GetSeasonBanText();
        this_00.Init(UI_Ready_Overlap.eMessageType.CUSTOM, AHBJNFOEKMG);
    }

    public bool IsEnoughGoods()
    {
        int iVar1;
        UserInfo this_00;
        UserGoodsObj pGVar2;

        iVar1 = UIUtilityClass.GetNeedTicket();
        this_00 = UserInfo.Instance;
        pGVar2 = this_00.Goods;
        return (iVar1) <= (pGVar2.mEnergyOfDimensionAttack);
    }

    public void SetWorldBossAttackMain(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        Dictionary<string, object> pDVar5;
        Dictionary<string, object> pDVar6;
        object pUVar7;
        long iVar8;
        long iVar9;
        long iVar10;
        List<object> KPKFOPLHEJN_00;
        WorldBossAttackSeasonObj WStack_b0;

        pDVar5 = KPKFOPLHEJN["season_info"] as Dictionary<string, object>;
        WStack_b0 = this.ParseWorldBossAttackSeasonObj(pDVar5);
        pDVar6 = KPKFOPLHEJN["world_boss_attack_damage_rank"] as Dictionary<string, object>;
        pUVar7 = pDVar6["user_id"];
        iVar8 = Convert.ToInt64(pUVar7);
        pUVar7 = pDVar6["index"];
        iVar2 = Convert.ToInt32(pUVar7);
        pUVar7 = pDVar6["score"];
        iVar9 = Convert.ToInt64(pUVar7);
        pDVar6 = KPKFOPLHEJN["world_boss_attack_join_rank"] as Dictionary<string, object>;
        pUVar7 = pDVar6["user_id"];
        iVar10 = Convert.ToInt64(pUVar7);
        pUVar7 = pDVar6["index"];
        iVar3 = Convert.ToInt32(pUVar7);
        pUVar7 = pDVar6["score"];
        iVar4 = Convert.ToInt32(pUVar7);
        this._JCFHOJODBFI_k__BackingField.mWorldBossAttackDamageRank.mRank = iVar2;
        this._JCFHOJODBFI_k__BackingField.mWorldBossAttackDamageRank.mDamage = iVar9;
        this._JCFHOJODBFI_k__BackingField.mWorldBossAttackJoinRank.mUserID = iVar10;
        this._JCFHOJODBFI_k__BackingField.mWorldBossAttackDamageRank.mUserID = iVar8;
        this._JCFHOJODBFI_k__BackingField.mWorldBossAttackJoinRank.mRank = iVar3;
        this._JCFHOJODBFI_k__BackingField.mWorldBossAttackJoinRank.mCount = iVar4;
        KPKFOPLHEJN_00 = KPKFOPLHEJN["ban_info_list"] as List<object>;
        this.SetBanCharIDList(KPKFOPLHEJN_00);
        pDVar5 = KPKFOPLHEJN["goods_buy_info"] as Dictionary<string, object>;
        this.SetWorldBossAttackGoodsBuyInfoObj(pDVar5);
        this.HJDLIFGABHI = this._EGMLNLLINNA_k__BackingField.mMaxHP;
        pUVar7 = KPKFOPLHEJN["from_damage"];
        iVar8 = Convert.ToInt64(pUVar7);
        this.FMEOKHNJBKH = iVar8;
        var uVar12 = (this.HJDLIFGABHI) - (iVar8);
        uVar12 = Math.Abs(uVar12);
        this.mCurrentHP = uVar12;
        this.mProgressBarValue = (uVar12) / ((float) this.HJDLIFGABHI);
        return;
    }

    public void SetWorldBossAttackTable(int IFBHGDMGBEM)
    {
        TableManager this_00;

        this_00 = TableManager.Instance;
        var auStack_68 = this_00.GetWorldBossAttack(IFBHGDMGBEM);
        this.mWorldBossAttackTable = auStack_68;
        return;
    }

    public void ShowNonSeason()
    {
        bool bVar2;
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string ppSVar3;

        bVar2 = this.mLastUserNickName.Equals(string.Empty);
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            ppSVar3 = "worldboss_attack_0018_1";
        }
        else
        {
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            ppSVar3 = "worldboss_attack_0018";
        }
        NIALLLEJJJA = this_01.GetDescription(ppSVar3);
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ShowNotEnoughPopup(Action NFGONMCHGAM)
    {
        TableManager pTVar1;
        string pSVar2;
        CommonMessageBox this_01;
        int iStack_7c;
        GoodsStr GStack_78;
        
        var callback_ok = NFGONMCHGAM;
        pTVar1 = TableManager.Instance;
        GStack_78 = pTVar1.GetGoodsTable(EGAME_GOODS_TYPE.DIMENSION_ENERGY_ATTACK);
        var price = this._FGBEPPCPKFH_k__BackingField.mPrice;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("dungeon_popup_txt_32");
        iStack_7c = GStack_78.mLimit;
        pSVar2 = UtilityClass.StrFormat_1(pSVar2, iStack_7c, price);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowYesNo(pSVar2, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            int iVar1;
            UserInfo this_00;
            UserGoodsObj pGVar2;

            if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            iVar1 = price;
            this_00 = UserInfo.Instance;
            pGVar2 = this_00.Goods;
            if ((pGVar2.mElyonTotal) < (iVar1))
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.ELYON, null, null);
                return;
            }
            this.SendBuyDimensionEnergyAttack(callback_ok);
            return;
        });
        return;
    }

    public void InitIngame()
    {
        this.mChatFail = false;
        this.mFailOK = false;
        this.mEndPacket = false;
        this.mSynchronizationMessage = false;
        this.mErrorPacket = false;
        this.mOtherUserOK = false;
        return;
    }

    public void SendBuyDimensionEnergyAttack(Action CLMJEMIFADL)
    {
        int COEHGPCFLLE;
        NetworkManager this_01;
        HttpData_BuyWorldBossAttackGoods this_02;
        
        var callback = CLMJEMIFADL;
        this_01 = NetworkManager.Instance;
        COEHGPCFLLE = this._EGMLNLLINNA_k__BackingField.mSeason;
        this_02 = new(COEHGPCFLLE);
        this_01.SendPacket<HttpData_BuyWorldBossAttackGoods>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            List<object> KPKFOPLHEJN_00;

            KPKFOPLHEJN_00 = KPKFOPLHEJN["ban_info_list"] as List<object>;
            this.SetBanCharIDList(KPKFOPLHEJN_00);
            if ((callback) == (null))
            {
                return;
            }
            callback.Invoke();
            return;
        }, true);
        return;
    }

    public void ParseTurnWorldBossAttack(Dictionary<string, object> KPKFOPLHEJN)
    {
        object pUVar1;
        long iVar2;
        string pSVar3;
        long uVar4;

        pUVar1 = KPKFOPLHEJN["max_hp"];
        iVar2 = Convert.ToInt64(pUVar1);
        this.HJDLIFGABHI = iVar2;
        pUVar1 = KPKFOPLHEJN["from_damage"];
        iVar2 = Convert.ToInt64(pUVar1);
        this.FMEOKHNJBKH = iVar2;
        pUVar1 = KPKFOPLHEJN["last_nickname"];
        pSVar3 = Convert.ToString(pUVar1);
        this.mLastUserNickName = pSVar3;
        uVar4 = (this.HJDLIFGABHI) - (this.FMEOKHNJBKH);
        uVar4 = Math.Abs(uVar4);
        this.mCurrentHP = uVar4;
        this.mProgressBarValue = (uVar4) / ((float) this.HJDLIFGABHI);
        return;
    }
}