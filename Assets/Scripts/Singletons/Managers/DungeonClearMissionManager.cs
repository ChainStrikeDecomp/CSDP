using System.Collections.Generic;
using static GameDefine;
using System.Linq;
using Tutorial;

public class DungeonClearMissionManager : MonoSingletonT<DungeonClearMissionManager>
{
    private GameDefine.DungeonClearMissionTableStr AIJOMDMLLJG;
    private List<GameDefine.InnerDungeonClearMissionTableStr> BDCIKPJIBDN;

    public enum EDUNGEON_CLEAR_RESULT_TYPE
    {
        NONE = 0,
        SUCCESS = 1,
        FAIL = 2
    }

    public void Init()
    {
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_00;
        TableManager this_01;
        GameInfo this_02;
        DungeonClearMissionTableStr GVar1;
        StageStr GStack_128;

        this.AIJOMDMLLJG = new();
        this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary = null;
        this_00 = new();
        this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary = this_00;
        this_01 = TableManager.Instance;
        this_02 = GameInfo.Instance;
        GStack_128 = this_02.CurrentStage;
        GVar1 = this_01.GetDungeonClearMissionTable(GStack_128.mClearMissionTableID);
        Inlined.FUN_01a261bc(ref AIJOMDMLLJG, GVar1.mTableID, GVar1.mClearMissionInfoByRoundDictionary);
        return;
    }

    public new void OnDestroy()
    {
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> pDVar1;
        bool uVar2;
        List<InnerDungeonClearMissionTableStr> this_00;

        pDVar1 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        if ((pDVar1) != (null))
        {
            var auStack_68 = pDVar1.GetEnumerator();
            uVar2 = auStack_68.MoveNext();
            while (uVar2)
            {
                var auVar3 = auStack_68.Current;
                var auStack_78 = auVar3;
                this_00 = auStack_78.Value;
                this_00.Clear();
                uVar2 = auStack_68.MoveNext();
            }
            pDVar1 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
            pDVar1.Clear();
        }
        return;
    }

    public void NotifyPrepareRound(int NIAOLDPKEHA)
    {
        int iVar1;
        List<InnerDungeonClearMissionTableStr> pLVar2;
        GameInfo this_00;
        int index;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_01;
        InnerDungeonClearMissionTableStr local_180;
        InnerDungeonClearMissionTableStr local_160;
        StageStr local_160_stage;

        this_01 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        pLVar2 = this_01[(NIAOLDPKEHA) + (1)];
        this.BDCIKPJIBDN = pLVar2;
        this_00 = GameInfo.Instance;
        local_160_stage = this_00.CurrentStage;
        if (local_160_stage.mBattle_mode == ESTAGE_BATTLE_TYPE.WAVE)
        {
            index = 0;
            while (true)
            {
                iVar1 = this.BDCIKPJIBDN.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                local_180 = this.BDCIKPJIBDN[index];
                local_160 = local_180;
                local_160.mIsClear = false;
                this.BDCIKPJIBDN[index] = local_160;
                index = (index) + (1);
            }
        }
        return;
    }

    public GameDefine.EBATTLE_RESULT_TYPE CheckClearMissions()
    {
        bool bVar2;
        bool bVar3;
        bool bVar4;
        GameDefine.ESTAGE_TYPE GVar4;
        int iVar5;
        DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE DVar6;
        GameInfo this_00;
        UserInfo this_01;
        WorldBossAttackManager pAVar7;
        BattleRule this_02;
        BattlePartyManager pBVar8;
        BattleParty this_03;
        int iVar10;
        UserInfoObj local_1b0;
        InnerDungeonClearMissionTableStr local_1b0_1;

        this_00 = GameInfo.Instance;
        GVar4 = this_00.GetStageType();
        if (GVar4 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this_01 = UserInfo.Instance;
            local_1b0 = this_01.UserInfoObj;
            pAVar7 = WorldBossAttackManager.Instance;
            bVar2 = local_1b0.mGameNickName.Equals(pAVar7.mLastUserNickName);
            if (bVar2)
            {
                return GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
            }
            pAVar7 = WorldBossAttackManager.Instance;
            if (pAVar7.mOtherUserOK)
            {
                return GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
            }
            pAVar7 = WorldBossAttackManager.Instance;
            if (pAVar7.mChatFail)
            {
                return GameDefine.EBATTLE_RESULT_TYPE.FAIL;
            }
            pAVar7 = WorldBossAttackManager.Instance;
            if (pAVar7.mFailOK)
            {
                return GameDefine.EBATTLE_RESULT_TYPE.FAIL;
            }
        }
        this_02 = BattleRule.Instance;
        bVar2 = this_02.IsOverTurnLimitInRound();
        if (!(bVar2))
        {
            iVar5 = this.BDCIKPJIBDN.Count;
            if ((iVar5) < (1))
            {
                return GameDefine.EBATTLE_RESULT_TYPE.NONE;
            }
            pBVar8 = BattlePartyManager.Instance;
            this_03 = pBVar8.GetUserParty();
            pBVar8 = BattlePartyManager.Instance;
            iVar5 = this_03.GetUID();
            bVar3 = pBVar8.IsEnableTurnParty(iVar5);
            bVar2 = true;
            if (bVar3)
            {
                iVar10 = 0;
                while (true)
                {
                    iVar5 = this.BDCIKPJIBDN.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    var this_04 = this.BDCIKPJIBDN;
                    local_1b0_1 = this_04[iVar10];
                    var local_80 = local_1b0_1;
                    bVar2 = (local_80.mIsClear) == (false);
                    if (bVar2)
                    {
                        DVar6 = this.InnerCheckClearMission(ref local_80);
                        if ((DVar6) == (DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS))
                        {
                            local_80.mIsClear = true;
                        }
                        local_1b0_1 = local_80;
                        this.BDCIKPJIBDN[iVar10] = local_1b0_1;
                    }
                    iVar10 = (iVar10) + (1);
                }
                iVar10 = 0;
                bVar4 = false;
                do
                {
                    iVar5 = this.BDCIKPJIBDN.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        bVar2 = true;
                        bVar4 = true;
                        break;
                    }
                    local_1b0_1 = this.BDCIKPJIBDN[iVar10];
                    iVar10 = (iVar10) + (1);
                } while ((local_1b0_1.mIsClear) != (false));
                if (!bVar4) bVar2 = false;
            }
            pBVar8 = BattlePartyManager.Instance;
            iVar5 = this_03.GetUID();
            bVar3 = pBVar8.IsEnableTurnParty(iVar5);
            if (bVar3)
            {
                if (bVar2)
                {
                    return GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
                }
            }
            else
            {
                iVar10 = 0;
                while (true)
                {
                    iVar5 = this.BDCIKPJIBDN.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    var this_04 = this.BDCIKPJIBDN;
                    local_1b0_1 = this_04[iVar10];
                    var local_a0 = local_1b0_1;
                    bVar2 = (local_a0.mIsClear) == (false);
                    if (bVar2)
                    {
                        DVar6 = this.InnerCheckClearMission(ref local_a0);
                        if ((DVar6) == (DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS))
                        {
                            local_a0.mIsClear = true;
                        }
                        local_1b0_1 = local_a0;
                        this.BDCIKPJIBDN[iVar10] = local_1b0_1;
                    }
                    iVar10 = (iVar10) + (1);
                }
                iVar10 = 0;
                do
                {
                    iVar5 = this.BDCIKPJIBDN.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        return GameDefine.EBATTLE_RESULT_TYPE.SUCCESS;
                    }
                    local_1b0_1 = this.BDCIKPJIBDN[iVar10];
                    iVar10 = (iVar10) + (1);
                } while ((local_1b0_1.mIsClear) != (false));
            }
            pBVar8 = BattlePartyManager.Instance;
            iVar5 = this_03.GetUID();
            bVar2 = pBVar8.IsEnableTurnParty(iVar5);
            if (bVar2)
            {
                iVar10 = 0;
                bVar4 = false;
                do
                {
                    iVar5 = this.BDCIKPJIBDN.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        bVar2 = false;
                        bVar4 = true;
                        break;
                    }
                    var this_04 = this.BDCIKPJIBDN;
                    local_1b0_1 = this_04[iVar10];
                    var local_c0 = local_1b0_1;
                    bVar2 = IsDefeatMission(ref local_c0);
                    iVar10 = (iVar10) + (1);
                } while (!(bVar2));
                if (!bVar4) bVar2 = true;
            }
            else
            {
                bVar2 = false;
            }
            pBVar8 = BattlePartyManager.Instance;
            iVar5 = this_03.GetUID();
            bVar3 = pBVar8.IsEnableTurnParty(iVar5);
            if (bVar3)
            {
                if (!(bVar2))
                {
                    return GameDefine.EBATTLE_RESULT_TYPE.NONE;
                }
            }
            else
            {
                iVar10 = 0;
                do
                {
                    iVar5 = this.BDCIKPJIBDN.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        if (!(bVar2))
                        {
                            return GameDefine.EBATTLE_RESULT_TYPE.NONE;
                        }
                        return GameDefine.EBATTLE_RESULT_TYPE.FAIL;
                    }
                    var this_04 = this.BDCIKPJIBDN;
                    local_1b0_1 = this_04[iVar10];
                    var local_e0 = local_1b0_1;
                    bVar3 = IsDefeatMission(ref local_e0);
                    iVar10 = (iVar10) + (1);
                } while (!(bVar3));
            }
        }
        return GameDefine.EBATTLE_RESULT_TYPE.FAIL;
    }

    public void SetSuccessClearGoalsForCheatMode(bool FIGJDMKHIDL)
    {
        bool bVar1;
        int iVar2;
        GameInfo this_00;
        int[] array;
        List<InnerDungeonClearMissionTableStr> this_01;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> pDVar5;
        int iVar6;
        uint uVar7;
        StageStr local_160;
        InnerDungeonClearMissionTableStr local_180;

        if (FIGJDMKHIDL)
        {
            this_00 = GameInfo.Instance;
            local_160 = this_00.CurrentStage;
            if (((local_160.mID) == (100)) && Flag.IsOpenning)
            {
                pDVar5 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
                var pDVar3 = pDVar5.Keys;
                iVar2 = pDVar3.Count;
                array = new int[iVar2];
                pDVar5 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
                pDVar3 = pDVar5.Keys;
                pDVar3.CopyTo(array, 0);
                uVar7 = 0;
                while (true)
                {
                    if ((array.Length) <= (uVar7))
                    {
                        break;
                    }
                    pDVar5 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
                    this_01 = pDVar5[array[uVar7]];
                    iVar6 = 0;
                    while (true)
                    {
                        iVar2 = this_01.Count;
                        if ((iVar2) <= (iVar6))
                        {
                            break;
                        }
                        local_180 = this_01[iVar6];
                        var local_160_1 = local_180;
                        local_160_1.mIsClear = true;
                        this_01[iVar6] = local_160_1;
                        iVar6 = (iVar6) + (1);
                    }
                    pDVar5 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
                    pDVar5[array[uVar7]] = this_01;
                    uVar7 = (uVar7) + (1);
                }
            }
        }
        else
        {
            iVar6 = 0;
            while (true)
            {
                iVar2 = this.BDCIKPJIBDN.Count;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                local_180 = this.BDCIKPJIBDN[iVar6];
                var local_160_1 = local_180;
                local_160_1.mIsClear = true;
                this.BDCIKPJIBDN[iVar6] = local_160_1;
                iVar6 = (iVar6) + (1);
            }
        }
        return;
    }

    public DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE InnerCheckClearMission(ref InnerDungeonClearMissionTableStr GMEIACLMIAH)
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE DVar3;
        int iVar4;
        int iVar5;
        BattleRule this_00;
        List<int> this_01;
        BattlePartyManager pBVar6;
        BattleParty pBVar7;
        BattlePawn pBVar8;
        BattlePawnStatus pBVar9;
        int iVar10;
        int iVar11;
        switch (GMEIACLMIAH.mClearMissionTypeEnum)
        {
            case EDungeonClearMissionType.KILL_ALL_ENEMY:
                pBVar6 = BattlePartyManager.Instance;
                pBVar7 = pBVar6.GetEnemyParty();
                iVar4 = pBVar7.GetMemberCount(false, true);
                return (iVar4) < (1) ? EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS : EDUNGEON_CLEAR_RESULT_TYPE.NONE;
            case EDungeonClearMissionType.KILL_BOSS:
                pBVar6 = BattlePartyManager.Instance;
                pBVar7 = pBVar6.GetEnemyParty();
                iVar4 = pBVar7.GetDeadMemberCount(true);
                if ((0) < (iVar4))
                {
                    iVar10 = 0;
                    do
                    {
                        pBVar8 = pBVar7.GetDeadMemberByIndex(iVar10, true);
                        GVar2 = pBVar8.GetCharacterTypeEnum();
                        if (GVar2 == (GameDefine.ECHARACTER_TYPE.BOSS))
                        {
                            return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS;
                        }
                        iVar10 = (iVar10) + (1);
                    } while ((iVar10) < (iVar4));
                }
                pBVar6 = BattlePartyManager.Instance;
                iVar4 = pBVar6.GetEnemyFriendPartyCount();
                if ((0) < (iVar4))
                {
                    iVar10 = 0;
                    do
                    {
                        pBVar6 = BattlePartyManager.Instance;
                        pBVar7 = pBVar6.GetEnemyFriendPartyByIndex(iVar10);
                        iVar5 = pBVar7.GetDeadMemberCount(true);
                        if ((0) < (iVar5))
                        {
                            iVar11 = 0;
                            do
                            {
                                pBVar8 = pBVar7.GetDeadMemberByIndex(iVar11, true);
                                GVar2 = pBVar8.GetCharacterTypeEnum();
                                if (GVar2 == (GameDefine.ECHARACTER_TYPE.BOSS))
                                {
                                    return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS;
                                }
                                iVar11 = (iVar11) + (1);
                            } while ((iVar11) < (iVar5));
                        }
                        iVar10 = (iVar10) + (1);
                        if ((iVar4) <= (iVar10))
                        {
                            return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.NONE;
                        }
                    } while (true);
                }
                break;
            case EDungeonClearMissionType.KILL_ALL_ENEMY_OR_KILL_NEXUS:
                pBVar6 = BattlePartyManager.Instance;
                pBVar7 = pBVar6.GetEnemyParty();
                iVar4 = pBVar7.GetMemberCount(false, true);
                if ((iVar4) < (1))
                {
                    return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS;
                }
                pBVar6 = BattlePartyManager.Instance;
                iVar4 = pBVar6.GetEnemyFriendPartyCount();
                if ((0) < (iVar4))
                {
                    iVar10 = 0;
                    do
                    {
                        pBVar6 = BattlePartyManager.Instance;
                        pBVar7 = pBVar6.GetEnemyFriendPartyByIndex(iVar10);
                        iVar5 = pBVar7.GetDeadMemberCount(true);
                        if ((0) < (iVar5))
                        {
                            iVar11 = 0;
                            do
                            {
                                pBVar8 = pBVar7.GetDeadMemberByIndex(iVar11, true);
                                bVar1 = pBVar8.IsNexus();
                                if (bVar1)
                                {
                                    return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS;
                                }
                                iVar11 = (iVar11) + (1);
                            } while ((iVar11) < (iVar5));
                        }
                        iVar10 = (iVar10) + (1);
                        if ((iVar4) <= (iVar10))
                        {
                            return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.NONE;
                        }
                    } while (true);
                }
                break;
            case EDungeonClearMissionType.KILL_ALL_PLACEMENT_GIMMICK:
                DVar3 = Inlined.FUN_018d4868(this);
                return DVar3;
            case EDungeonClearMissionType.REACH_POS_FOR_TUTORIAL:
                this_00 = BattleRule.Instance;
                this_01 = this_00.GetTutorialUserPartyDidActionPawnUIDList();
                iVar4 = this_01.Count;
                pBVar6 = BattlePartyManager.Instance;
                pBVar7 = pBVar6.GetUserParty();
                iVar5 = pBVar7.GetMemberCount(false, true);
                return (iVar5) <= (iVar4) ? EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS : EDUNGEON_CLEAR_RESULT_TYPE.NONE;
            case EDungeonClearMissionType.MINIMUM_BOSS_HP_FOR_TUTORIAL:
                pBVar6 = BattlePartyManager.Instance;
                pBVar7 = pBVar6.GetEnemyParty();
                iVar4 = pBVar7.GetMemberCount(false, true);
                if ((0) < (iVar4))
                {
                    iVar10 = 0;
                    do
                    {
                        pBVar8 = pBVar7.GetMemberByIndex(iVar10, false, true);
                        bVar1 = pBVar8.GetIsBoss();
                        if (bVar1)
                        {
                            bVar1 = pBVar8 != null;
                            if (bVar1)
                            {
                                pBVar9 = pBVar8.GetStatus();
                                iVar4 = pBVar9.GetHPValue_Current();
                                pBVar9 = pBVar8.GetStatus();
                                iVar5 = pBVar9.GetHPValue_Origin();
                                iVar10 = 0;
                                if ((iVar5) != (0))
                                {
                                    iVar10 = ((iVar4) * (100)) / (iVar5);
                                }
                                return (iVar10) < (0x14) ? EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS : EDUNGEON_CLEAR_RESULT_TYPE.NONE;
                            }
                            return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.NONE;
                        }
                        iVar10 = (iVar10) + (1);
                    } while ((iVar10) < (iVar4));
                }
                pBVar8 = null;
                bVar1 = pBVar8 != null;
                if (bVar1)
                {
                    pBVar9 = pBVar8.GetStatus();
                    iVar4 = pBVar9.GetHPValue_Current();
                    pBVar9 = pBVar8.GetStatus();
                    iVar5 = pBVar9.GetHPValue_Origin();
                    iVar10 = 0;
                    if ((iVar5) != (0))
                    {
                        iVar10 = ((iVar4) * (100)) / (iVar5);
                    }
                    return (iVar10) < (0x14) ? EDUNGEON_CLEAR_RESULT_TYPE.SUCCESS : EDUNGEON_CLEAR_RESULT_TYPE.NONE;
                }
                break;
        }
        return DungeonClearMissionManager.EDUNGEON_CLEAR_RESULT_TYPE.NONE;
    }

    public bool IsDefeatMission(ref InnerDungeonClearMissionTableStr GMEIACLMIAH)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager pBVar4;
        BattleParty pBVar5;
        BattlePawn this_00;
        int IDMNGAEOCBB;
        int IDMNGAEOCBB_00;

        if ((GMEIACLMIAH.mDefeatMissionTypeEnum) == EDungeonClearDefeatType.DIE_ALL_MY_MEMBER_OR_DIE_NEXUS)
        {
            pBVar4 = BattlePartyManager.Instance;
            pBVar5 = pBVar4.GetUserParty();
            bVar1 = pBVar5.IsMemberAllDead(true);
            if (bVar1)
            {
                return true;
            }
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = pBVar4.GetUserFriendPartyCount();
            if ((0) < (iVar2))
            {
                IDMNGAEOCBB = 0;
                do
                {
                    pBVar4 = BattlePartyManager.Instance;
                    pBVar5 = pBVar4.GetUserFriendPartyByIndex(IDMNGAEOCBB);
                    iVar3 = pBVar5.GetDeadMemberCount(true);
                    if ((0) < (iVar3))
                    {
                        IDMNGAEOCBB_00 = 0;
                        do
                        {
                            this_00 = pBVar5.GetDeadMemberByIndex(IDMNGAEOCBB_00, true);
                            bVar1 = this_00.IsNexus();
                            if (bVar1)
                            {
                                return true;
                            }
                            IDMNGAEOCBB_00 = (IDMNGAEOCBB_00) + (1);
                        } while ((IDMNGAEOCBB_00) < (iVar3));
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    if ((iVar2) <= (IDMNGAEOCBB))
                    {
                        return false;
                    }
                } while (true);
            }
        }
        else if (GMEIACLMIAH.mDefeatMissionTypeEnum == EDungeonClearDefeatType.DIE_ALL_MY_MEMBER)
        {
            pBVar4 = BattlePartyManager.Instance;
            pBVar5 = pBVar4.GetUserParty();
            bVar1 = pBVar5.IsMemberAllDead(true);
            return bVar1;
        }
        return false;
    }

    public List<int> GetSuccessClearMissionTypeList()
    {
        int iVar1;
        int iVar2;
        List<int> this_00;
        bool uVar3;
        List<InnerDungeonClearMissionTableStr> pLVar4;
        int index;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> pDVar5;
        InnerDungeonClearMissionTableStr local_b8;

        this_00 = new();
        pDVar5 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        var local_88 = pDVar5.GetEnumerator();
        uVar3 = local_88.MoveNext();
        while (uVar3)
        {
            index = 0;
            while (true)
            {
                var auVar6 = local_88.Current;
                var local_98 = auVar6;
                pLVar4 = local_98.Value;
                iVar1 = pLVar4.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                auVar6 = local_88.Current;
                local_98 = auVar6;
                pLVar4 = local_98.Value;
                local_b8 = pLVar4[index];
                if ((local_b8.mIsClear) != (false))
                {
                    auVar6 = local_88.Current;
                    local_98 = auVar6;
                    pLVar4 = local_98.Value;
                    local_b8 = pLVar4[index];
                    this_00.Add((int)local_b8.mClearMissionTypeEnum);
                }
                index = (index) + (1);
            }
            uVar3 = local_88.MoveNext();
        }
        iVar1 = this_00.Count;
        pDVar5 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        iVar2 = pDVar5.Count;
        if ((iVar1) < (iVar2))
        {
            this_00.Clear();
        }
        return this_00;
    }

    public List<InnerDungeonClearMissionTableStr> GetDungeonClearMissions(int NIAOLDPKEHA)
    {
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_00;
        List<InnerDungeonClearMissionTableStr> this_01;

        this_00 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        if ((this_00) == (null))
        {
            this_01 = new();
        }
        else
        {
            this_01 = this_00[(NIAOLDPKEHA) + (1)];
        }
        return this_01;
    }

}