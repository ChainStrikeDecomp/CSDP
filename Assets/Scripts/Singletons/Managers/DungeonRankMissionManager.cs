using System.Collections.Generic;
using static GameDefine;
using System.Linq;
using System;
using UnityEngine;
using Tutorial;

public class DungeonRankMissionManager : MonoSingletonT<DungeonRankMissionManager>
{
    private GameDefine.DungeonRankMissionTableStr MFFLPMHDAEF;
    private OneTurnSaveInfoStr KHOCAHPCJIC;
    private OneActionSaveInfoStr PHHMJIBAMEJ;

    public struct OneTurnSaveInfoStr
    {
        public int mUsedSkillCount;
        public int mKillEnemyCharacterAndBossCount;
        public int mCoopAttackerAndJoinMemberCount;
        public bool mIsKillEnemyByCoopAttack;
        public int mKillEnemyGimmickCount;
        public List<int> mDieMyPartyMemberUIDList;
        public int mDamagedCoopAttackCount;
        public int mKillEnemyCharacterCount;
        public bool mIsDoneUseAllAP;
    }

    public struct OneActionSaveInfoStr
    {
        public int mKillEnemyCount;
        public bool mIsDoneKillEnemyCount;
    }

    public void Init()
    {
        GameInfo pGVar1;
        TableManager this_01;
        DungeonRankMissionTableStr GVar2;
        StageStr GStack_138;

        this.MFFLPMHDAEF = new();
        MFFLPMHDAEF.mRankMissionInfoList = new();
        pGVar1 = GameInfo.Instance;
        GStack_138 = pGVar1.CurrentStage;
        if ((0) < (GStack_138.mRankMissionTableID))
        {
            this_01 = TableManager.Instance;
            pGVar1 = GameInfo.Instance;
            GStack_138 = pGVar1.CurrentStage;
            GVar2 = this_01.GetDungeonRankMissionTable(GStack_138.mRankMissionTableID);
            Inlined.FUN_01a26790(ref MFFLPMHDAEF, GVar2.mTableID, GVar2.mRankMissionInfoList);
        }
        this.KHOCAHPCJIC = new() { mDieMyPartyMemberUIDList = new() };
        this.PHHMJIBAMEJ = new();
        return;
    }

    public new void OnDestroy()
    {
        List<InnerDungeonRankMissionTableStr> this_00;
        this_00 = this.MFFLPMHDAEF.mRankMissionInfoList;
        if ((this_00) != (null))
        {
            this_00.Clear();
            return;
        }
        return;
    }

    public String GetDescription(InnerDungeonRankMissionTableStr OBMMFPCGLPH)
    {
        bool bVar1;
        string pSVar2;
        string pSVar3;

        pSVar3 = OBMMFPCGLPH.mDescricptionStr;
        bVar1 = pSVar3.Contains("<turn_limit>");
        if (bVar1)
        {
            pSVar2 = OBMMFPCGLPH.mCurrentTurnLimitCount.ToString();
            pSVar3 = pSVar3.Replace("<turn_limit>", pSVar2);
        }
        bVar1 = pSVar3.Contains("<value_1>");
        if (!(bVar1))
        {
            return pSVar3;
        }
        pSVar2 = OBMMFPCGLPH.mCurrentValue_1.ToString();
        pSVar3 = pSVar3.Replace("<value_1>", pSVar2);
        return pSVar3;
    }

    public List<InnerDungeonRankMissionTableStr> GetDungeonRankMissions()
    {
        return this.MFFLPMHDAEF.mRankMissionInfoList;
    }

    public void NotifyPrepareRound()
    {
        Inlined.FUN_018ca23c(ref this.KHOCAHPCJIC);
        this.PHHMJIBAMEJ.mKillEnemyCount = 0;
        return;
    }

    public void NotifyDiePawn(BattlePawn NIDKCBCJJOL)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        EPARTY_TYPE GVar5;
        ECHARACTER_TYPE GVar6;
        GameDefine.EFRIEND_FOE_TYPE GVar7;
        BattlePartyManager pBVar8;
        BattleParty pBVar9;
        BattlePawn this_00;
        List<int> pLVar10;
        int iVar11;

        pBVar8 = BattlePartyManager.Instance;
        pBVar9 = pBVar8.GetUserParty();
        iVar2 = pBVar9.GetMemberCount(true, true);
        if ((0) < (iVar2))
        {
            iVar11 = 0;
            do
            {
                this_00 = pBVar9.GetMemberByIndex(iVar11, true, true);
                iVar3 = this_00.GetUID();
                iVar4 = NIDKCBCJJOL.GetUID();
                if ((iVar3) == (iVar4))
                {
                    pLVar10 = this.KHOCAHPCJIC.mDieMyPartyMemberUIDList;
                    iVar2 = this_00.GetUID();
                    bVar1 = pLVar10.Contains(iVar2);
                    if (!(bVar1))
                    {
                        pLVar10 = this.KHOCAHPCJIC.mDieMyPartyMemberUIDList;
                        iVar2 = this_00.GetUID();
                        pLVar10.Add(iVar2);
                    }
                    break;
                }
                iVar11 = (iVar11) + (1);
            } while ((iVar11) < (iVar2));
        }
        GVar5 = NIDKCBCJJOL.GetPartyType();
        if (GVar5 != (GameDefine.EPARTY_TYPE.ENEMY))
        {
            GVar5 = NIDKCBCJJOL.GetPartyType();
            GVar7 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar5);
            if (GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                return;
            }
            GVar6 = NIDKCBCJJOL.GetCharacterTypeEnum();
            if (GVar6 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
            {
                return;
            }
            this.KHOCAHPCJIC.mKillEnemyGimmickCount = (this.KHOCAHPCJIC.mKillEnemyGimmickCount) + (1);
            return;
        }
        GVar6 = NIDKCBCJJOL.GetCharacterTypeEnum();
        if (GVar6 == (GameDefine.ECHARACTER_TYPE.CHARACTER) || GVar6 == (GameDefine.ECHARACTER_TYPE.BOSS))
        {
            iVar11 = this.PHHMJIBAMEJ.mKillEnemyCount;
            this.KHOCAHPCJIC.mKillEnemyCharacterAndBossCount = (this.KHOCAHPCJIC.mKillEnemyCharacterAndBossCount) + (1);
            this.PHHMJIBAMEJ.mKillEnemyCount = (iVar11) + (1);
        }
        GVar6 = NIDKCBCJJOL.GetCharacterTypeEnum();
        if (GVar6 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
        {
            this.KHOCAHPCJIC.mKillEnemyCharacterCount = (this.KHOCAHPCJIC.mKillEnemyCharacterCount) + (1);
        }
        pBVar8 = BattlePartyManager.Instance;
        if ((pBVar8) != (null))
        {
            pBVar9 = pBVar8.GetUserParty();
            if ((pBVar9) != (null))
            {
                iVar2 = pBVar9.GetCoopJoinPawnCount();
                if ((0) < (iVar2))
                {
                    this.KHOCAHPCJIC.mIsKillEnemyByCoopAttack = true;
                }
                return;
            }
        }
    }

    public void NotifyRevivalPawn(int HCBGKLHJJPH)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        List<int> pLVar4;
        int IDMNGAEOCBB;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetUserParty();
        iVar2 = this_01.GetMemberCount(true, true);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, true, true);
                iVar3 = this_02.GetUID();
                if ((iVar3) == (HCBGKLHJJPH))
                {
                    pLVar4 = this.KHOCAHPCJIC.mDieMyPartyMemberUIDList;
                    iVar2 = this_02.GetUID();
                    bVar1 = pLVar4.Contains(iVar2);
                    if (!(bVar1))
                    {
                        return;
                    }
                    pLVar4 = this.KHOCAHPCJIC.mDieMyPartyMemberUIDList;
                    if ((this_02) != (null))
                    {
                        iVar2 = this_02.GetUID();
                        pLVar4.Remove(iVar2);
                        return;
                    }
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar2));
        }
        return;
    }

    public void NotifyEnableTurn(EPARTY_TYPE KJOBEDEELDL)
    {
        if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER))
        {
            Inlined.FUN_018ca23c(ref this.KHOCAHPCJIC);
            this.PHHMJIBAMEJ.mKillEnemyCount = 0;
            this.PHHMJIBAMEJ.mIsDoneKillEnemyCount = false;
            this.NotifyReduceTurnCount();
            return;
        }
        return;
    }

    public void CheckRankMissions()
    {
        bool bVar1;
        int iVar3;
        UI_Battle this_00;
        int index;
        List<InnerDungeonRankMissionTableStr> pLVar4;

        index = 0;
        while (true)
        {
            pLVar4 = this.MFFLPMHDAEF.mRankMissionInfoList;
            iVar3 = pLVar4.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            pLVar4 = this.MFFLPMHDAEF.mRankMissionInfoList;
            var local_90 = pLVar4[index];
            var local_d0 = local_90;
            bVar1 = (local_d0.mResultTypeEnum) == EDungeonRankMissionResultType.NONE;
            if (bVar1)
            {
                this.InnerCheckRankMission(ref local_d0);
                pLVar4 = this.MFFLPMHDAEF.mRankMissionInfoList;
                local_90 = local_d0;
                pLVar4[index] = local_90;
            }
            index = (index) + (1);
        }
        this_00 = UI_Battle.Instance;
        this_00.RefreshGoal();
        return;
    }

    public void NotifyReduceTurnCount()
    {
        bool bVar1;
        int iVar3;
        int index;
        List<InnerDungeonRankMissionTableStr> pLVar4;

        index = 0;
        while (true)
        {
            pLVar4 = this.MFFLPMHDAEF.mRankMissionInfoList;
            iVar3 = pLVar4.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            pLVar4 = this.MFFLPMHDAEF.mRankMissionInfoList;
            var local_90 = pLVar4[index];
            var local_d0 = local_90;
            bVar1 = (local_d0.mResultTypeEnum) == (EDungeonRankMissionResultType.NONE);
            if (bVar1)
            {
                local_d0.mCurrentTurnLimitCount = Mathf.Max(local_d0.mCurrentTurnLimitCount - 1, 0);
                this.InnerCheckRankMission(ref local_d0);
                pLVar4 = this.MFFLPMHDAEF.mRankMissionInfoList;
                local_90 = local_d0;
                pLVar4[index] = local_90;
            }
            index = (index) + (1);
        }
        return;
    }

    public void NotifyStartActiveSkill(EPARTY_TYPE KJOBEDEELDL, int GAOMHIDIAED, int KKAIGNGFNCN, int IDAGPABMNKO)
    {
        GameDefine.EFRIEND_FOE_TYPE GVar1;

        if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER))
        {
            if ((0) < (IDAGPABMNKO))
            {
                this.KHOCAHPCJIC.mCoopAttackerAndJoinMemberCount = (IDAGPABMNKO) + (1);
            }
            this.KHOCAHPCJIC.mUsedSkillCount += 1;
        }
        else
        {
            GVar1 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, KJOBEDEELDL);
            if ((IDAGPABMNKO) < (1))
            {
                return;
            }
            if (GVar1 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                return;
            }
            this.KHOCAHPCJIC.mDamagedCoopAttackCount += 1;
        }
        return;
    }

    public void SetAllRankMissionSuccessForCheat()
    {
        int iVar2;
        GameInfo this_00;
        int index;
        List<InnerDungeonRankMissionTableStr> pLVar3;

        this_00 = GameInfo.Instance;
        var local_160 = this_00.CurrentStage;
        if (((local_160.mID) == (100)) && Flag.IsOpenning)
        {
            index = 0;
            while (true)
            {
                pLVar3 = this.MFFLPMHDAEF.mRankMissionInfoList;
                iVar2 = pLVar3.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pLVar3 = this.MFFLPMHDAEF.mRankMissionInfoList;
                var local_1a0 = pLVar3[index];
                pLVar3 = this.MFFLPMHDAEF.mRankMissionInfoList;
                var local_160_1 = local_1a0;
                local_160_1.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                pLVar3[index] = local_160_1;
                index = (index) + (1);
            }
        }
        return;
    }

    public void InnerCheckRankMission(ref InnerDungeonRankMissionTableStr GMEIACLMIAH)
    {
        int key;
        EDungeonRankMissionType sVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        EBATTLE_RESULT_TYPE GVar5;
        ECHAR_ATTACK_RANGE_TYPE GVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        Stage pSVar10;
        BattleRule pBVar11;
        Dictionary<int, int> this_00;
        bool uVar12;
        BattlePawnStatus pBVar13;
        BattlePartyManager pBVar14;
        BattleParty pBVar15;
        BattlePawn pBVar16;
        List<int> pLVar18;
        EDungeonRankMissionResultType uVar17;

        if (((0) < (GMEIACLMIAH.mTurnLimitCount)) && ((GMEIACLMIAH.mCurrentTurnLimitCount) < (1)))
        {
            uVar17 = EDungeonRankMissionResultType.FAIL;
            GMEIACLMIAH.mResultTypeEnum = uVar17;
            return;
        }
        sVar1 = GMEIACLMIAH.mRankMissionTypeEnum;
        switch (sVar1)
        {
            case EDungeonRankMissionType.USE_SKILL_TWO_IN_ONE_TURN:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                if ((this.KHOCAHPCJIC.mUsedSkillCount) < (2))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (GMEIACLMIAH.mCurrentValue_1) + (1);
                this.KHOCAHPCJIC.mUsedSkillCount = 0;
                break;
            case EDungeonRankMissionType.KILL_ENEMIES:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (this.KHOCAHPCJIC.mKillEnemyCharacterAndBossCount) + (GMEIACLMIAH.mCurrentValue_1);
                this.KHOCAHPCJIC.mKillEnemyCharacterAndBossCount = 0;
                break;
            case EDungeonRankMissionType.KILL_ENEMIES_IN_ONE_ACTION:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                iVar7 = this.PHHMJIBAMEJ.mKillEnemyCount;
                if ((iVar7) < (1))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_2 = iVar7;
                if ((iVar7) < (GMEIACLMIAH.mValue_2))
                {
                    return;
                }
                if ((this.PHHMJIBAMEJ.mIsDoneKillEnemyCount) != (false))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (GMEIACLMIAH.mCurrentValue_1) + (1);
                GMEIACLMIAH.mCurrentValue_2 = 0;
                this.PHHMJIBAMEJ.mKillEnemyCount = 0;
                this.PHHMJIBAMEJ.mIsDoneKillEnemyCount = true;
                uVar17 = EDungeonRankMissionResultType.SUCCESS;
                if ((GMEIACLMIAH.mCurrentValue_1) < (GMEIACLMIAH.mValue_1))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = GMEIACLMIAH.mValue_1;
                GMEIACLMIAH.mResultTypeEnum = uVar17;
                return;
            case EDungeonRankMissionType.USE_ALL_AP:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                if ((this.KHOCAHPCJIC.mIsDoneUseAllAP) != (false))
                {
                    return;
                }
                pBVar14 = BattlePartyManager.Instance;
                pBVar15 = pBVar14.GetUserParty();
                iVar3 = pBVar15.GetSpendActionPoint_OneTurn();
                if ((iVar3) < (3))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (GMEIACLMIAH.mCurrentValue_1) + (1);
                this.KHOCAHPCJIC.mIsDoneUseAllAP = true;
                uVar17 = EDungeonRankMissionResultType.SUCCESS;
                if ((GMEIACLMIAH.mCurrentValue_1) < (GMEIACLMIAH.mValue_1))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = GMEIACLMIAH.mValue_1;
                GMEIACLMIAH.mResultTypeEnum = uVar17;
                return;
            case EDungeonRankMissionType.USE_COOP:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                if ((this.KHOCAHPCJIC.mCoopAttackerAndJoinMemberCount) < (GMEIACLMIAH.mValue_2))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (GMEIACLMIAH.mCurrentValue_1) + (1);
                this.KHOCAHPCJIC.mCoopAttackerAndJoinMemberCount = 0;
                break;
            case EDungeonRankMissionType.KILL_ENEMY_USE_COOP:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                if ((this.KHOCAHPCJIC.mIsKillEnemyByCoopAttack) == (false))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (GMEIACLMIAH.mCurrentValue_1) + (1);
                this.KHOCAHPCJIC.mIsKillEnemyByCoopAttack = false;
                break;
            case EDungeonRankMissionType.KILL_GIMMICK:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (this.KHOCAHPCJIC.mKillEnemyGimmickCount) + (GMEIACLMIAH.mCurrentValue_1);
                this.KHOCAHPCJIC.mKillEnemyGimmickCount = 0;
                break;
            case EDungeonRankMissionType.KILL_ENEMIES_FIRST_TURN:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                GMEIACLMIAH.mCurrentValue_1 = (this.KHOCAHPCJIC.mKillEnemyCharacterAndBossCount) + (GMEIACLMIAH.mCurrentValue_1);
                this.KHOCAHPCJIC.mKillEnemyCharacterAndBossCount = 0;
                if ((GMEIACLMIAH.mValue_1) <= (GMEIACLMIAH.mCurrentValue_1))
                {
                    pSVar10 = Stage.Instance;
                    iVar3 = pSVar10.CurrentRoundIndex;
                    if ((iVar3) == (0))
                    {
                        pBVar11 = BattleRule.Instance;
                        iVar3 = pBVar11.GetUserCurrentSpendTurnCount();
                        if ((iVar3) < (1))
                        {
                            GMEIACLMIAH.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                            GMEIACLMIAH.mCurrentValue_1 = GMEIACLMIAH.mValue_1;
                        }
                    }
                }
                pSVar10 = Stage.Instance;
                iVar3 = pSVar10.CurrentRoundIndex;
                if ((iVar3) < (1))
                {
                    pBVar11 = BattleRule.Instance;
                    iVar3 = pBVar11.GetUserCurrentSpendTurnCount();
                    if ((iVar3) < (1))
                    {
                        return;
                    }
                }
                uVar17 = EDungeonRankMissionResultType.FAIL;
                GMEIACLMIAH.mResultTypeEnum = uVar17;
                return;
            case EDungeonRankMissionType.USE_COOP_FIRST_TURN:
                if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                {
                    return;
                }
                pSVar10 = Stage.Instance;
                iVar3 = pSVar10.CurrentRoundIndex;
                if ((iVar3) == (0))
                {
                    pBVar11 = BattleRule.Instance;
                    iVar3 = pBVar11.GetUserCurrentSpendTurnCount();
                    if ((iVar3) < (1))
                    {
                        this.KHOCAHPCJIC.mIsKillEnemyByCoopAttack = false;
                        iVar7 = this.KHOCAHPCJIC.mCoopAttackerAndJoinMemberCount;
                        if ((GMEIACLMIAH.mValue_1) <= (iVar7))
                        {
                            GMEIACLMIAH.mCurrentValue_1 = iVar7;
                            GMEIACLMIAH.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                        }
                    }
                }
                pSVar10 = Stage.Instance;
                iVar3 = pSVar10.CurrentRoundIndex;
                if ((iVar3) < (1))
                {
                    pBVar11 = BattleRule.Instance;
                    iVar3 = pBVar11.GetUserCurrentSpendTurnCount();
                    if ((iVar3) < (1))
                    {
                        return;
                    }
                }
                uVar17 = EDungeonRankMissionResultType.FAIL;
                GMEIACLMIAH.mResultTypeEnum = uVar17;
                return;
            default:
                switch (sVar1)
                {
                    case EDungeonRankMissionType.CLEAR_BATTLE_KEEP_ALIVE_MY_MEBERS:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pLVar18 = this.KHOCAHPCJIC.mDieMyPartyMemberUIDList;
                        iVar7 = GMEIACLMIAH.mCurrentValue_1;
                        iVar3 = pLVar18.Count;
                        if ((iVar7) == (iVar3))
                        {
                            iVar9 = GMEIACLMIAH.mCurrentValue_1;
                        }
                        else
                        {
                            pLVar18 = this.KHOCAHPCJIC.mDieMyPartyMemberUIDList;
                            iVar9 = pLVar18.Count;
                            GMEIACLMIAH.mCurrentValue_1 = iVar9;
                        }
                        iVar7 = GMEIACLMIAH.mValue_1;
                        if ((iVar9) < (iVar7))
                        {
                            pSVar10 = Stage.Instance;
                            iVar3 = pSVar10.CurrentRoundIndex;
                            pSVar10 = Stage.Instance;
                            iVar4 = pSVar10.TotalRoundCount;
                            if (((iVar3) + (1)) < (iVar4))
                            {
                                return;
                            }
                            pBVar11 = BattleRule.Instance;
                            GVar5 = pBVar11.GetBattleResultTypeEnum();
                            if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                            {
                                return;
                            }
                            if ((GMEIACLMIAH.mValue_1) <= (GMEIACLMIAH.mCurrentValue_1))
                            {
                                return;
                            }
                            break;
                        }
                        GMEIACLMIAH.mCurrentValue_1 = iVar7;
                        uVar17 = EDungeonRankMissionResultType.FAIL;
                        GMEIACLMIAH.mResultTypeEnum = uVar17;
                        return;
                    case EDungeonRankMissionType.CLEAR_BATTLE_RECEIVE_COOP:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        GMEIACLMIAH.mCurrentValue_1 = (this.KHOCAHPCJIC.mDamagedCoopAttackCount) + (GMEIACLMIAH.mCurrentValue_1);
                        this.KHOCAHPCJIC.mDamagedCoopAttackCount = 0;
                        iVar7 = GMEIACLMIAH.mValue_1;
                        if ((iVar7) <= (GMEIACLMIAH.mCurrentValue_1))
                        {
                            GMEIACLMIAH.mCurrentValue_1 = iVar7;
                            uVar17 = EDungeonRankMissionResultType.FAIL;
                            GMEIACLMIAH.mResultTypeEnum = uVar17;
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        if ((GMEIACLMIAH.mValue_1) <= (GMEIACLMIAH.mCurrentValue_1))
                        {
                            return;
                        }
                        break;
                    case EDungeonRankMissionType.CLEAR_BATTLE_KEEP_ALIVE_ENEMIES:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        GMEIACLMIAH.mCurrentValue_1 = (this.KHOCAHPCJIC.mKillEnemyCharacterCount) + (GMEIACLMIAH.mCurrentValue_1);
                        this.KHOCAHPCJIC.mKillEnemyCharacterCount = 0;
                        iVar7 = GMEIACLMIAH.mValue_1;
                        if ((iVar7) <= (GMEIACLMIAH.mCurrentValue_1))
                        {
                            GMEIACLMIAH.mCurrentValue_1 = iVar7;
                            uVar17 = EDungeonRankMissionResultType.FAIL;
                            GMEIACLMIAH.mResultTypeEnum = uVar17;
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        if ((GMEIACLMIAH.mValue_1) <= (GMEIACLMIAH.mCurrentValue_1))
                        {
                            return;
                        }
                        break;
                    case EDungeonRankMissionType.CLEAR_INCLUDE_MOVE_TYPE_MEMBERS:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        pBVar14 = BattlePartyManager.Instance;
                        pBVar15 = pBVar14.GetUserParty();
                        iVar3 = pBVar15.GetMemberCount(true, true);
                        if ((iVar3) < (1))
                        {
                            iVar7 = 0;
                        }
                        else
                        {
                            iVar7 = 0;
                            iVar9 = 0;
                            do
                            {
                                pBVar16 = pBVar15.GetMemberByIndex(iVar9, true, true);
                                GVar6 = pBVar16.GetAttackRangeTypeEnum_Origin();
                                iVar9 = (iVar9) + (1);
                                if ((GMEIACLMIAH.mValue_1) == (int)GVar6)
                                {
                                    iVar7 = (iVar7) + (1);
                                }
                            } while ((iVar3) != (iVar9));
                        }
                        if ((iVar7) < (GMEIACLMIAH.mValue_2))
                        {
                            uVar17 = EDungeonRankMissionResultType.FAIL;
                            GMEIACLMIAH.mResultTypeEnum = uVar17;
                            return;
                        }
                        break;
                    case EDungeonRankMissionType.CLEAR_NOT_INCLUDE_MOVE_TYPE_MEMBERS:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        pBVar14 = BattlePartyManager.Instance;
                        pBVar15 = pBVar14.GetUserParty();
                        iVar3 = pBVar15.GetMemberCount(true, true);
                        if ((iVar3) < (1))
                        {
                            GMEIACLMIAH.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                            return;
                        }
                        iVar9 = 0;
                        iVar7 = 0;
                        do
                        {
                            pBVar16 = pBVar15.GetMemberByIndex(iVar7, true, true);
                            GVar6 = pBVar16.GetAttackRangeTypeEnum_Origin();
                            iVar7 = (iVar7) + (1);
                            if ((GMEIACLMIAH.mValue_1) == (int)GVar6)
                            {
                                iVar9 = (iVar9) + (1);
                            }
                        } while ((iVar3) != (iVar7));
                        if ((iVar9) < (1))
                        {
                            GMEIACLMIAH.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                            return;
                        }
                        uVar17 = EDungeonRankMissionResultType.FAIL;
                        GMEIACLMIAH.mResultTypeEnum = uVar17;
                        return;
                    case EDungeonRankMissionType.CLEAR_NOT_SAME_MOVE_TYPE_MEMBERS:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        pBVar14 = BattlePartyManager.Instance;
                        pBVar15 = pBVar14.GetUserParty();
                        iVar3 = pBVar15.GetMemberCount(true, true);
                        this_00 = new();
                        if ((0) < (iVar3))
                        {
                            iVar7 = 0;
                            do
                            {
                                pBVar16 = pBVar15.GetMemberByIndex(iVar7, true, true);
                                GVar6 = pBVar16.GetAttackRangeTypeEnum_Origin();
                                key = ((int)GVar6);
                                bVar2 = this_00.ContainsKey(key);
                                if (bVar2)
                                {
                                    iVar4 = this_00[key];
                                    this_00[key] = (iVar4) + (1);
                                }
                                else
                                {
                                    GVar6 = pBVar16.GetAttackRangeTypeEnum_Origin();
                                    this_00.Add(((int)GVar6), 1);
                                }
                                iVar7 = (iVar7) + (1);
                            } while ((iVar3) != (iVar7));
                        }
                        var local_a8 = this_00.GetEnumerator();
                        var local_80 = local_a8;
                        do
                        {
                            uVar12 = local_80.MoveNext();
                            if (!uVar12)
                            {
                                uVar17 = EDungeonRankMissionResultType.SUCCESS;
                                GMEIACLMIAH.mResultTypeEnum = uVar17;
                                return;
                            }
                            var local_88 = local_80.Current;
                            iVar7 = local_88.Value;
                        } while ((iVar7) < (2));
                        uVar17 = EDungeonRankMissionResultType.FAIL;
                        GMEIACLMIAH.mResultTypeEnum = uVar17;
                        return;
                    case EDungeonRankMissionType.CLEAR_PARTY_MEMBERS_HP_VALUE_OVER:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        pBVar14 = BattlePartyManager.Instance;
                        pBVar15 = pBVar14.GetUserParty();
                        iVar3 = pBVar15.GetMemberCount(true, true);
                        if ((0) < (iVar3))
                        {
                            iVar7 = 0;
                            do
                            {
                                pBVar16 = pBVar15.GetMemberByIndex(iVar7, true, true);
                                pBVar13 = pBVar16.GetStatus();
                                iVar4 = pBVar13.GetHPValue_Current();
                                pBVar13 = pBVar16.GetStatus();
                                iVar8 = pBVar13.GetHPValue_Origin();
                                iVar9 = 0;
                                if ((iVar8) != (0))
                                {
                                    iVar9 = ((iVar4) * (100)) / (iVar8);
                                }
                                if ((iVar9) < (GMEIACLMIAH.mValue_1))
                                {
                                    uVar17 = EDungeonRankMissionResultType.FAIL;
                                    GMEIACLMIAH.mResultTypeEnum = uVar17;
                                    return;
                                }
                                iVar7 = (iVar7) + (1);
                            } while ((iVar7) < (iVar3));
                        }
                        GMEIACLMIAH.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                        return;
                    case EDungeonRankMissionType.CLEAR_NOT_INCLUDE_FRIEND_USER_PAWN:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        pBVar14 = BattlePartyManager.Instance;
                        pBVar15 = pBVar14.GetUserParty();
                        iVar3 = pBVar15.GetMemberCount(true, true);
                        if ((0) < (iVar3))
                        {
                            iVar7 = 0;
                            do
                            {
                                pBVar16 = pBVar15.GetMemberByIndex(iVar7, true, true);
                                bVar2 = pBVar16.IsFriend();
                                if (bVar2)
                                {
                                    uVar17 = EDungeonRankMissionResultType.FAIL;
                                    GMEIACLMIAH.mResultTypeEnum = uVar17;
                                    return;
                                }
                                iVar7 = (iVar7) + (1);
                            } while ((iVar7) < (iVar3));
                        }
                        GMEIACLMIAH.mResultTypeEnum = EDungeonRankMissionResultType.SUCCESS;
                        return;
                    case EDungeonRankMissionType.CLEAR_INCLUDE_FRIEND_USER_PAWN:
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        pBVar14 = BattlePartyManager.Instance;
                        pBVar15 = pBVar14.GetUserParty();
                        iVar3 = pBVar15.GetMemberCount(true, true);
                        if ((0) < (iVar3))
                        {
                            iVar7 = 0;
                            do
                            {
                                pBVar16 = pBVar15.GetMemberByIndex(iVar7, true, true);
                                bVar2 = pBVar16.IsFriend();
                                if (bVar2)
                                {
                                    uVar17 = EDungeonRankMissionResultType.SUCCESS;
                                    GMEIACLMIAH.mResultTypeEnum = uVar17;
                                    return;
                                }
                                iVar7 = (iVar7) + (1);
                            } while ((iVar7) < (iVar3));
                        }
                        uVar17 = EDungeonRankMissionResultType.FAIL;
                        GMEIACLMIAH.mResultTypeEnum = uVar17;
                        return;
                    default:
                        if ((sVar1) != (EDungeonRankMissionType.CLEAR_BATTLE_SUCCESS_CLEAR_MISSION))
                        {
                            return;
                        }
                        if ((GMEIACLMIAH.mResultTypeEnum) != (0))
                        {
                            return;
                        }
                        pSVar10 = Stage.Instance;
                        iVar3 = pSVar10.CurrentRoundIndex;
                        pSVar10 = Stage.Instance;
                        iVar4 = pSVar10.TotalRoundCount;
                        if (((iVar3) + (1)) < (iVar4))
                        {
                            return;
                        }
                        pBVar11 = BattleRule.Instance;
                        GVar5 = pBVar11.GetBattleResultTypeEnum();
                        if ((GVar5) != (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS))
                        {
                            return;
                        }
                        break;
                }
                uVar17 = EDungeonRankMissionResultType.SUCCESS;
                GMEIACLMIAH.mResultTypeEnum = uVar17;
                return;
        }
        if ((GMEIACLMIAH.mValue_1) <= (GMEIACLMIAH.mCurrentValue_1))
        {
            GMEIACLMIAH.mCurrentValue_1 = GMEIACLMIAH.mValue_1;
            uVar17 = EDungeonRankMissionResultType.SUCCESS;
            GMEIACLMIAH.mResultTypeEnum = uVar17;
            return;
        }
        return;
    }

    public void NotifyDoubleAction(EPARTY_TYPE KJOBEDEELDL)
    {
        if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER))
        {
            this.PHHMJIBAMEJ.mKillEnemyCount = 0;
        }
        return;
    }

    public List<int> GetSuccessRankMissionTypeList()
    {
        int iVar1;
        List<int> this_00;
        int index;
        List<InnerDungeonRankMissionTableStr> pLVar2;
        InnerDungeonRankMissionTableStr local_90;

        this_00 = new();
        index = 0;
        do
        {
            pLVar2 = this.MFFLPMHDAEF.mRankMissionInfoList;
            iVar1 = pLVar2.Count;
            if ((iVar1) <= (index))
            {
                return this_00;
            }
            pLVar2 = this.MFFLPMHDAEF.mRankMissionInfoList;
            local_90 = pLVar2[index];
            if ((local_90.mResultTypeEnum) == EDungeonRankMissionResultType.SUCCESS)
            {
                pLVar2 = this.MFFLPMHDAEF.mRankMissionInfoList;
                local_90 = pLVar2[index];
                this_00.Add((int)local_90.mRankMissionTypeEnum);
            }
            index = (index) + (1);
        } while (true);
    }
}