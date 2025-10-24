public class BattlePawnState_Success : BattlePawnState
{
    public BattlePawnState_Success(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.SUCCESS;
    }

    public override void InnerBeginState()
    {
        this.PODKGCPKEGF.SetActive(true);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.SUCCESS, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        int LAGADCPBHJG;
        bool uVar1;
        BattleRule this_00;
        BattlePawn pBVar2;

        pBVar2 = this.PODKGCPKEGF;
        uVar1 = pBVar2.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.SUCCESS);
        if (!uVar1)
        {
            return;
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        this_00 = BattleRule.Instance;
        LAGADCPBHJG = this.PODKGCPKEGF.GetUID();
        this_00.NotifyEndDirection_RoundEnd(LAGADCPBHJG);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        return;
    }
}