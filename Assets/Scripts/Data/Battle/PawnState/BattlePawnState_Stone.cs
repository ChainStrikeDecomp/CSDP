using static GameDefine;

public class BattlePawnState_Stone : BattlePawnState
{
    public BattlePawnState_Stone(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.STONE;
    }

    public override void InnerBeginState()
    {
        this.PODKGCPKEGF.PlayShader_Stone();
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.FREEZE, false, 0, 0.0f);
        this.PODKGCPKEGF.NotifyEnd_DamageAction_Stone((this.ECJODJCOKML.mIsFinalHit) != (false));
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        BattlePawn pBVar1;
        this.NotifyEndState(this.HBHJAOIMNMP);
        pBVar1 = this.PODKGCPKEGF;
        pBVar1.PlayShader_Base();
        return;
    }
}