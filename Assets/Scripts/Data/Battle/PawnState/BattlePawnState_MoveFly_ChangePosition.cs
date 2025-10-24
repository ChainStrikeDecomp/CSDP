using UnityEngine;

public class BattlePawnState_MoveFly_ChangePosition : BattlePawnState_MoveFly
{
    public BattlePawnState_MoveFly_ChangePosition(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.MOVE_FLY_CHANGE_POSTION;
    }

    public override void InnerBeginState()
    {
        BattlePawn pBVar2;
        Vector3 VVar3;
        Vector3 VVar4;

        base.InnerBeginState();
        VVar3 = this.PODKGCPKEGF.GetStandPosition();
        pBVar2 = this.PODKGCPKEGF;
        this.MMOPFNDCFEL = VVar3;
        VVar4 = pBVar2.GetDestination();
        this.FLMOMBNOFBN = VVar4;
        VVar3 = this.MMOPFNDCFEL;
        VVar4 -= VVar3;
        pBVar2 = this.PODKGCPKEGF;
        VVar3 = this.FLMOMBNOFBN;
        this.MJPPBKLMDBF = VVar4;
        pBVar2.LookAtPosition(VVar3, false);
        return;
    }

    protected override void ArrivedDestination()
    {
        BattlePawn this_00;
        Vector2 VVar1;
        this.PODKGCPKEGF.SetStandPosition(this.FLMOMBNOFBN);
        this.PODKGCPKEGF.SetCurrentPosition(this.FLMOMBNOFBN);
        this_00 = this.PODKGCPKEGF;
        VVar1 = this_00.GetDestTile();
        this_00.ChangeMyStandTile(VVar1);
        this.PODKGCPKEGF.NotifyEnd_AttackAction_ForceMove();
        this.PODKGCPKEGF.GotoState_Stand(false);
        return;
    }

}