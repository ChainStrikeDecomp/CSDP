using UnityEngine;
using static GameDefine;

public class BattlePawnState_ReturnToPos : BattlePawnState
{
    private Vector3 FLMOMBNOFBN;
    private float CLJGOFKEGAL;

    public BattlePawnState_ReturnToPos(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.RETURN_TO_POS;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        BattlePawn pBVar3;
        float fVar4;
        Vector3 VVar5;

        VVar5 = this.PODKGCPKEGF.GetStandPosition();
        pBVar3 = this.PODKGCPKEGF;
        this.FLMOMBNOFBN = VVar5;
        bVar1 = pBVar3.IsReturnToPosForCoopAttack();
        pBVar3 = this.PODKGCPKEGF;
        if (bVar1)
        {
            fVar4 = pBVar3.GetRunSpeed();
            fVar4 = (fVar4) * (1.5f);
        }
        else
        {
            fVar4 = pBVar3.GetRunSpeed_ReturnToPos();
        }
        this.CLJGOFKEGAL = fVar4;
        this.PODKGCPKEGF.LookAtPosition(this.FLMOMBNOFBN, false);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.RUN, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        ushort uVar1;
        bool bVar2;
        int iVar3;
        BattleRule pBVar4;
        BattlePartyManager this_00;
        BattlePawn pBVar5;
        float fVar6;
        float fVar7;
        Vector3 VVar8;
        Vector3 current;
        Vector2 VStack_88;
        Vector2 VStack_38;

        pBVar5 = this.PODKGCPKEGF;
        bVar2 = pBVar5 == null;
        if (!(bVar2))
        {
            VVar8 = this.PODKGCPKEGF.GetCurrentPosition();
            VStack_38 = new(VVar8.x, VVar8.z);
            VStack_88 = new(this.FLMOMBNOFBN.x, this.FLMOMBNOFBN.z);
            fVar6 = Vector2.Distance(VStack_38, VStack_88);
            pBVar5 = this.PODKGCPKEGF;
            if ((fVar6) <= (0.2f))
            {
                pBVar5.GotoState_Stand(false);
                this.NotifyEndState(this.HBHJAOIMNMP);
                bVar2 = this.PODKGCPKEGF.IsDoingPassiveActiveSkill();
                if (bVar2)
                {
                    pBVar4 = BattleRule.Instance;
                    iVar3 = this.PODKGCPKEGF.GetUID();
                    pBVar4.NotifyMoveEnd_SourcePawn(iVar3);
                    pBVar4 = BattleRule.Instance;
                    iVar3 = this.PODKGCPKEGF.GetUID();
                    pBVar4.NotifyActiveSkillAttackerActionEnd(iVar3);
                    this.PODKGCPKEGF.SetDoingPassiveActiveSkill(false);
                }
                else
                {
                    this_00 = BattlePartyManager.Instance;
                    iVar3 = this.PODKGCPKEGF.GetPartyUID();
                    bVar2 = this_00.IsEnableTurnParty(iVar3);
                    if (!bVar2)
                    {
                        pBVar4 = BattleRule.Instance;
                        iVar3 = this.PODKGCPKEGF.GetUID();
                        pBVar4.NotifyMoveEnd_CounterAttaker(iVar3);
                        pBVar4 = BattleRule.Instance;
                        bVar2 = pBVar4.IsDoingPassiveSkill_UseActiveSkill();
                        if (!(bVar2))
                        {
                            return;
                        }
                    }
                    pBVar4 = BattleRule.Instance;
                    iVar3 = this.PODKGCPKEGF.GetUID();
                    pBVar4.NotifyMoveEnd_SourcePawn(iVar3);
                    pBVar4 = BattleRule.Instance;
                    iVar3 = this.PODKGCPKEGF.GetUID();
                    pBVar4.NotifyActiveSkillAttackerActionEnd(iVar3);
                }
            }
            else
            {
                current = pBVar5.GetCurrentPosition();
                VVar8 = this.FLMOMBNOFBN;
                fVar7 = this.CLJGOFKEGAL;
                fVar6 = Time.deltaTime;
                VVar8 = Vector3.MoveTowards(current, VVar8, (fVar7) * (fVar6));
                this.PODKGCPKEGF.SetCurrentPosition(VVar8);
            }
        }
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        int LAGADCPBHJG;
        BattlePartyManager this_00;
        BattlePawn pBVar1;
        BattlePawn this_01;
        Vector3 VVar3;

        LAGADCPBHJG = this.PODKGCPKEGF.GetSelectTargetUID();
        if ((0) < (LAGADCPBHJG))
        {
            this_00 = BattlePartyManager.Instance;
            pBVar1 = this_00.GetPawnByUID(LAGADCPBHJG, false);
            this_01 = this.PODKGCPKEGF;
            VVar3 = pBVar1.GetCurrentPosition();
            this_01.LookAtPosition(VVar3, false);
        }
        pBVar1 = this.PODKGCPKEGF;
        VVar3 = pBVar1.GetStandPosition();
        pBVar1.SetCurrentPosition(VVar3);
        this.PODKGCPKEGF.SetReturnToPosForCoopAttackRunSound(false);
        return;
    }
}