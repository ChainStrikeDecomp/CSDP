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
        this.KHOCAHPCJIC = new();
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

}