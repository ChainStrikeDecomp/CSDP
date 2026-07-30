using System.Collections.Generic;
using static GameDefine;
using System.Linq;
using System;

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
        pGVar1 = GameInfo.Instance;
        GStack_138 = pGVar1.CurrentStage;
        if ((0) < (GStack_138.mRankMissionTableID))
        {
            this_01 = TableManager.Instance;
            pGVar1 = GameInfo.Instance;
            GStack_138 = pGVar1.CurrentStage;
            GVar2 = this_01.GetDungeonRankMissionTable(GStack_138.mRankMissionTableID);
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
}