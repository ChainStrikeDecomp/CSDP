public class BattlePawnState_Lose : BattlePawnState
{
    public BattlePawnState_Lose(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.LOSE;
    }

    public override void InnerBeginState()
    {
        this.PODKGCPKEGF.RemoveAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.HIDE, 1000, true);
        this.PODKGCPKEGF.PlayShader_Die();
        this.PODKGCPKEGF.ChangeBrightness();
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.FAIL, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        int LAGADCPBHJG;
        bool uVar1;
        BattleRule this_00;
        BattlePawn pBVar2;

        pBVar2 = this.PODKGCPKEGF;
        uVar1 = pBVar2.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.FAIL);
        if (!uVar1)
        {
            return;
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        this_00 = BattleRule.Instance;
        LAGADCPBHJG = this.PODKGCPKEGF.GetUID();
        this_00.NotifyEndDirection_RoundEnd(LAGADCPBHJG);
        this.PODKGCPKEGF.EndDieAnimation();
        return;
    }
}