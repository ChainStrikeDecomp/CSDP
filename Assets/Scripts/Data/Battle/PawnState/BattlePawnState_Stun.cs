using static GameDefine;

public class BattlePawnState_Stun : BattlePawnState
{
    public BattlePawnState_Stun(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.STUN;
    }

    public override void InnerBeginState()
    {
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STUN, false, 0, 0.0f);
        this.PODKGCPKEGF.NotifyEnd_DamageAction_Stun((this.ECJODJCOKML.mIsFinalHit) != (false));
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        this.NotifyEndState(this.HBHJAOIMNMP);
        return;
    }

    public override void NotifyIgnoreDamageAni()
    {
        bool bVar1;
        string value;

        value = this.PODKGCPKEGF.GetStunDamageAnimationName();
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            return;
        }
        this.PODKGCPKEGF.PlayCustomAnimation(value, false, 0, 0.0f);
        return;
    }
}