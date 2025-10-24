using UnityEngine;
using static GameDefine;

public class BattlePawnState_AttackCoop : BattlePawnState
{
    private bool LOOHKFFEKLN;

    public BattlePawnState_AttackCoop(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.ATTACK_COOP;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        int LAGADCPBHJG;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawn pBVar2;
        Vector3 OPJNNAHODAA;

        this.LOOHKFFEKLN = false;
        this_00 = BattlePartyManager.Instance;
        LAGADCPBHJG = this.PODKGCPKEGF.GetSelectTargetUID();
        this_01 = this_00.GetPawnByUID(LAGADCPBHJG, false);
        pBVar2 = this.PODKGCPKEGF;
        bVar1 = pBVar2 != null;
        if (bVar1)
        {
            bVar1 = this_01 != null;
            if (bVar1)
            {
                pBVar2 = this.PODKGCPKEGF;
                OPJNNAHODAA = this_01.GetCurrentPosition();
                pBVar2.LookAtPosition(OPJNNAHODAA, false);
            }
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.COOP, false, 0, 0.0f);
            return;
        }
        return;
    }

    public override void InnerTickState()
    {
        EPAWN_ANIMATION_TYPE GVar1;
        bool uVar2;
        BattlePawn pBVar3;

        pBVar3 = this.PODKGCPKEGF;
        uVar2 = pBVar3.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.COOP);
        if (!uVar2)
        {
            GVar1 = this.PODKGCPKEGF.GetCurrentPlayAnimationTypeEnum();
            if (GVar1 == EPAWN_ANIMATION_TYPE.COOP)
            {
                return;
            }
        }
        this.LOOHKFFEKLN = true;
        this.PODKGCPKEGF.GotoState_ReturnToPos(true);
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        if (this.LOOHKFFEKLN != (false))
        {
            return;
        }
        this.LOOHKFFEKLN = true;
        if (CDMMFOPLFOB == EBATTLE_PAWN_STATE.RETURN_TO_POS)
        {
            return;
        }
        this.PODKGCPKEGF.GotoState_ReturnToPos(true);
        return;
    }
}