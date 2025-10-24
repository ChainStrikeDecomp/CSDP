using UnityEngine;

public class BattlePawnState_MoveFly_ToTarget : BattlePawnState_MoveFly
{
    public BattlePawnState_MoveFly_ToTarget(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.MOVE_FLY_TO_TARGET;
    }

    public override void InnerBeginState()
    {
        int LAGADCPBHJG;
        BattlePartyManager this_00;
        BattlePawn pBVar1;
        BattlePawn PCOADJCPOEN;
        Vector3 a;
        Vector3 VVar2;
        Vector3 a_00;
        Vector2 IMPDMNPAFLN;
        Vector3 VStack_70;

        VStack_70 = Vector3.zero;
        base.InnerBeginState();
        this_00 = BattlePartyManager.Instance;
        LAGADCPBHJG = this.PODKGCPKEGF.GetSelectTargetUID();
        pBVar1 = this_00.GetPawnByUID(LAGADCPBHJG, false);
        PCOADJCPOEN = this.PODKGCPKEGF;
        IMPDMNPAFLN = BattleUtility.GetClosestTargetTile(PCOADJCPOEN, pBVar1);
        a = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN);
        VVar2 = this.PODKGCPKEGF.GetStandPosition();
        this.MMOPFNDCFEL = VVar2;
        VVar2 = a - VVar2;
        VStack_70 = VVar2;
        VVar2 = Inlined.FUN_031e9e08(VStack_70);
        a_00 = a - VVar2;
        VVar2 = this.MMOPFNDCFEL;
        this.FLMOMBNOFBN = a_00;
        VVar2 = a_00 - VVar2;
        pBVar1 = this.PODKGCPKEGF;
        this.MJPPBKLMDBF = VVar2;
        pBVar1.LookAtPosition(a, false);
        return;
    }

    protected override void ArrivedDestination()
    {
        this.PODKGCPKEGF.SetCurrentPosition(this.FLMOMBNOFBN);
        this.PODKGCPKEGF.GotoState_AttackCoop();
        return;
    }
}