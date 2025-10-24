public class BattlePawnState_Adjust : BattlePawnState
{
    public BattlePawnState_Adjust(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.ADJUST;
    }

    public override void InnerBeginState()
    {
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.ADJUST, false, 0, 0.0f);
        return;
    }


    public override void InnerTickState()
    {
        bool uVar1;
        BattleRule this_00;
        BattlePawn pBVar2;

        pBVar2 = this.PODKGCPKEGF;
        uVar1 = pBVar2.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.ADJUST);
        if (!uVar1)
        {
            return;
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        this_00 = BattleRule.Instance;
        this_00.NotifyReduceSpellKeepTurnAdjustAni(false);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        return;
    }
}