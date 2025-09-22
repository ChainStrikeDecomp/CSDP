using System.Collections.Generic;
using static GameDefine;
using System.Linq;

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
}