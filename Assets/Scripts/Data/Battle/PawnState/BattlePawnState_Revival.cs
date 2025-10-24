using UnityEngine;
using static GameDefine;

public class BattlePawnState_Revival : BattlePawnState
{
    public BattlePawnState_Revival(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.REVIVAL;
    }

    public override void InnerBeginState()
    {
        EPARTY_TYPE GVar1;
        GameDefine.EDIRECTION PHHIJFEBPCL;
        BattlePawn pBVar2;

        GVar1 = this.PODKGCPKEGF.GetPartyType();
        if (GVar1 == (GameDefine.EPARTY_TYPE.USER))
        {
            PHHIJFEBPCL = GameDefine.EDIRECTION.DIRECTION_UP;
        }
        else
        {
            PHHIJFEBPCL = GameDefine.EDIRECTION.DIRECTION_DOWN;
        }
        this.PODKGCPKEGF.SetCurrentDirectionAndRotation(PHHIJFEBPCL);
        this.PODKGCPKEGF.SetActive(true);
        pBVar2 = this.PODKGCPKEGF;
        pBVar2.PlayShader_Base();
        this.PODKGCPKEGF.ResetDieActionEachTurn();
        this.PODKGCPKEGF.GotoState_Stand(false);
        this.NotifyEndState(this.HBHJAOIMNMP);
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        BattlePawn pBVar1;
        Vector3 MBKMAFKBCDJ;
        Vector2 FHMIJAOPFBK;

        pBVar1 = this.PODKGCPKEGF;
        FHMIJAOPFBK = pBVar1.GetDestTile();
        pBVar1.ChangeMyStandTile(FHMIJAOPFBK);
        pBVar1 = this.PODKGCPKEGF;
        MBKMAFKBCDJ = pBVar1.GetDestination();
        pBVar1.SetStandPosition(MBKMAFKBCDJ);
        return;
    }


}