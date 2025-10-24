using Tutorial;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_TakeTargetPos : BattlePawnState
{
    public BattlePawnState_TakeTargetPos(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.TAKE_TARGET_POS;
    }

    public override void InnerBeginState()
    {
        BattlePawn this_00;
        Vector3 VVar2;

        this_00 = this.PODKGCPKEGF;
        VVar2 = this_00.GetDestination();
        this_00.LookAtPosition(VVar2, false);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.RUN, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        ushort uVar1;
        bool bVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        BattleRule pBVar5;
        BattlePartyManager this_00;
        BattlePawn pBVar7;
        float fVar8;
        float fVar9;
        Vector3 VVar10;
        Vector3 b;
        Vector2 VVar11;

        VVar10 = this.PODKGCPKEGF.GetCurrentPosition();
        b = this.PODKGCPKEGF.GetDestination();
        fVar8 = Vector3.Distance(VVar10, b);
        pBVar7 = this.PODKGCPKEGF;
        if ((0.01) < (fVar8))
        {
            VVar10 = pBVar7.GetCurrentPosition();
            fVar8 = this.PODKGCPKEGF.GetRunSpeed();
            fVar9 = Time.deltaTime;
            VVar10 = Vector3.MoveTowards(VVar10, b, (fVar8) * (fVar9));
            this.PODKGCPKEGF.SetCurrentPosition(VVar10);
            return;
        }
        GVar3 = pBVar7.GetPartyType();
        if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
        {
            Flag.IsKillAndReched = true;
        }
        this.PODKGCPKEGF.SetStandPosition(b);
        this.PODKGCPKEGF.SetCurrentPosition(b);
        pBVar7 = this.PODKGCPKEGF;
        VVar11 = pBVar7.GetDestTile();
        pBVar7.ChangeMyStandTile(VVar11);
        this.PODKGCPKEGF.GotoState_Stand(false);
        this.NotifyEndState(this.HBHJAOIMNMP);
        bVar2 = this.PODKGCPKEGF.IsDoingPassiveActiveSkill();
        if (bVar2)
        {
            pBVar5 = BattleRule.Instance;
            iVar4 = this.PODKGCPKEGF.GetUID();
            if (((pBVar5.AGIGKBCNFEH) == BattleRule.EBATTLE_RULE_STATE.Remain_MoveToPos) && ((pBVar5.LHCDPIOFCHH) == (iVar4)))
            {
                pBVar5.BGKHDLOIEOJ = true;
                pBVar5.CheckMoveEnd_Remain_MoveToPos();
            }
            this.PODKGCPKEGF.SetDoingPassiveActiveSkill(false);
            return;
        }
        this_00 = BattlePartyManager.Instance;
        iVar4 = this.PODKGCPKEGF.GetPartyUID();
        bVar2 = this_00.IsEnableTurnParty(iVar4);
        if (!(bVar2))
        {
            pBVar5 = BattleRule.Instance;
            iVar4 = this.PODKGCPKEGF.GetUID();
            pBVar5.NotifyMoveEnd_CounterAttaker(iVar4);
            return;
        }
        pBVar5 = BattleRule.Instance;
        iVar4 = this.PODKGCPKEGF.GetUID();
        if (((pBVar5.AGIGKBCNFEH) == BattleRule.EBATTLE_RULE_STATE.Remain_MoveToPos) && ((pBVar5.LHCDPIOFCHH) == (iVar4)))
        {
            pBVar5.BGKHDLOIEOJ = true;
            pBVar5.CheckMoveEnd_Remain_MoveToPos();
            return;
        }
        return;
    }

}