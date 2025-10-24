using UnityEngine;

public class BattlePawnState_StartCoop : BattlePawnState
{
    private float OBACGGIPPKI;
    private readonly float MAAFMLJDLBN;
    private bool BPOAGBOBJEE;

    public BattlePawnState_StartCoop(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.START_COOP;
        this.OBACGGIPPKI = 0.0f;
        this.MAAFMLJDLBN = 0.5f;
        this.BPOAGBOBJEE = true;
    }

    public override void InnerBeginState()
    {
        float fVar1;
        fVar1 = Time.time;
        this.OBACGGIPPKI = fVar1;
        this.BPOAGBOBJEE = true;
        return;
    }

    public override void InnerTickState()
    {
        float fVar1;
        if ((this.BPOAGBOBJEE) != (false))
        {
            fVar1 = Time.time;
            if ((this.MAAFMLJDLBN) <= ((fVar1) - (this.OBACGGIPPKI)))
            {
                this.BPOAGBOBJEE = false;
                this.PODKGCPKEGF.InnerGotoState_StartActiveSkill();
                return;
            }
        }
        return;
    }
}