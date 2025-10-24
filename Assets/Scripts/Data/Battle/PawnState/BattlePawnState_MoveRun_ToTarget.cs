using UnityEngine;
using static GameDefine;

public class BattlePawnState_MoveRun_ToTarget : BattlePawnState_MoveRun
{
    private Vector3 NEFBOJGPCFJ;
    private float HHNKJEIKMGP;

    public BattlePawnState_MoveRun_ToTarget(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.MOVE_RUN_TO_TARGET;
        this.HHNKJEIKMGP = 1.2f;
    }

    public override void InnerBeginState()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn pBVar2;
        BattlePawn PCOADJCPOEN;
        float fVar3;
        Vector3 OPJNNAHODAA;
        Vector2 VVar4;
        BattlePawnSkillStr GStack_f0;
        Vector2 VStack_48;

        VStack_48 = new(-1, -1);
        this.HHNKJEIKMGP = 1.2f;
        iVar1 = this.PODKGCPKEGF.GetSelectTargetUID();
        if ((iVar1) < (1))
        {
            VVar4 = this.PODKGCPKEGF.GetSelectTile();
            this.HHNKJEIKMGP = 1.0f;
        }
        else
        {
            this_00 = BattlePartyManager.Instance;
            iVar1 = this.PODKGCPKEGF.GetSelectTargetUID();
            pBVar2 = this_00.GetPawnByUID(iVar1, false);
            PCOADJCPOEN = this.PODKGCPKEGF;
            VVar4 = BattleUtility.GetClosestTargetTile(PCOADJCPOEN, pBVar2);
        }
        VStack_48 = VVar4;
        OPJNNAHODAA = BattleUtility.ConvertTileToWorldPos(VVar4);
        pBVar2 = this.PODKGCPKEGF;
        this.NEFBOJGPCFJ = OPJNNAHODAA;
        pBVar2.LookAtPosition(OPJNNAHODAA, false);
        pBVar2 = this.PODKGCPKEGF;
        iVar1 = pBVar2.GetCurrentActiveSkillIndex();
        GStack_f0 = pBVar2.GetNormalSkill(iVar1, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        pBVar2 = this.PODKGCPKEGF;
        if ((GStack_f0.mReachTypeEnum) == ESKILL_REACH_TYPE.FA_RUN_CLOSE)
        {
            fVar3 = pBVar2.GetRunSpeed_ReturnToPos();
        }
        else
        {
            fVar3 = pBVar2.GetRunSpeed();
        }
        this.CLJGOFKEGAL = fVar3;
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.RUN, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        int IDMNGAEOCBB;
        TimeController this_00;
        BattlePawn pBVar1;
        float fVar2;
        float fVar3;
        float fVar4;
        Vector3 VVar5;
        Vector3 current;
        Vector2 VStack_120;
        Vector2 VStack_78;
        BattlePawnSkillStr VStack_120_skill;

        VVar5 = this.PODKGCPKEGF.GetCurrentPosition();
        VStack_120 = new(VVar5.x, VVar5.z);
        VStack_78 = new(this.NEFBOJGPCFJ.x, this.NEFBOJGPCFJ.z);
        fVar2 = Vector2.Distance(VStack_120, VStack_78);
        pBVar1 = this.PODKGCPKEGF;
        if ((fVar2) <= (this.HHNKJEIKMGP))
        {
            IDMNGAEOCBB = pBVar1.GetCurrentActiveSkillIndex();
            VStack_120_skill = pBVar1.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            pBVar1 = this.PODKGCPKEGF;
            if ((VStack_120_skill.mReachTypeEnum) == ESKILL_REACH_TYPE.FA_RUN_CLOSE)
            {
                pBVar1.GotoState_UseSkill_LinkedEndSkill();
            }
            else
            {
                pBVar1.GotoState_Prepare_UseSkill();
            }
            this.NotifyEndState(this.HBHJAOIMNMP);
        }
        else
        {
            current = pBVar1.GetCurrentPosition();
            VVar5 = this.NEFBOJGPCFJ;
            this_00 = TimeController.Instance;
            fVar2 = this_00.GetCurrentGameSpeed();
            fVar4 = this.CLJGOFKEGAL;
            fVar3 = Time.deltaTime;
            VVar5 = Vector3.MoveTowards(current, VVar5, (fVar2) * ((fVar4) * (fVar3)));
            this.PODKGCPKEGF.SetCurrentPosition(VVar5);
        }
        return;
    }
}