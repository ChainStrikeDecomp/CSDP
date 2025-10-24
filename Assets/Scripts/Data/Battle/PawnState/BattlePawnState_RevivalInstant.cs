using UnityEngine;
using static GameDefine;

public class BattlePawnState_RevivalInstant : BattlePawnState
{
    public BattlePawnState_RevivalInstant(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.REVIVAL_INSTANT;
    }

    public override void InnerBeginState()
    {
        int LEAMPJFHAOA;
        EPARTY_TYPE GVar1;
        BattlePawnStatus this_00;
        UI_Battle this_01;
        BattlePawn pBVar2;
        GameDefine.EDIRECTION PHHIJFEBPCL;
        DamageStr GStack_c0;
        DamageStr auStack_78;

        this_00 = this.PODKGCPKEGF.GetStatus();
        LEAMPJFHAOA = this.PODKGCPKEGF.GetRevivalInstantHP();
        this_00.SetHPValue_Current(LEAMPJFHAOA);
        this_01 = UI_Battle.Instance;
        pBVar2 = this.PODKGCPKEGF.GetBattlePawnReference();
        auStack_78 = new();
        GStack_c0 = auStack_78;
        this_01.SetHP(pBVar2, true, GStack_c0, false);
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