using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_PatternAttack : BattlePawnState
{
    protected bool EEEFMCKIKPA;
    protected bool KCNOBJFIHCL;
    protected Vector2 KBNNIKCMHCI;

    public BattlePawnState_PatternAttack(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        Vector2 local_18;

        local_18 = new(-1, -1);
        this.KBNNIKCMHCI = local_18;
        return;
    }

    public override void InnerBeginState()
    {
        int LAGADCPBHJG;
        Stage this_00;
        List<Vector2> MBABIMEILAI;
        BattlePawn pBVar1;
        Vector3 VVar2;
        Vector2 VVar3;

        this.EEEFMCKIKPA = false;
        this.KCNOBJFIHCL = false;
        VVar3 = this.PODKGCPKEGF.GetStandTile();
        this.KBNNIKCMHCI = VVar3;
        this_00 = Stage.Instance;
        VVar3 = this.KBNNIKCMHCI;
        MBABIMEILAI = this.PODKGCPKEGF.GetShape();
        LAGADCPBHJG = this.PODKGCPKEGF.GetUID();
        this_00.SetCurrentMapTile(VVar3, MBABIMEILAI, LAGADCPBHJG);
        pBVar1 = this.PODKGCPKEGF;
        VVar2 = pBVar1.GetDestination();
        pBVar1.SetStandPosition(VVar2);
        pBVar1 = this.PODKGCPKEGF;
        VVar2 = pBVar1.GetDestination();
        pBVar1.LookAtPosition(VVar2, false);
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STARTWITHPATTERN, false, 0, 0.0f);
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        Vector2 CGBNABAHNKJ;
        int iVar1;
        int iVar2;
        Stage pSVar3;
        List<Vector2> MBABIMEILAI;

        pSVar3 = Stage.Instance;
        iVar1 = pSVar3.GetCurrentMapTile(this.KBNNIKCMHCI);
        iVar2 = this.PODKGCPKEGF.GetUID();
        if ((iVar1) == (iVar2))
        {
            pSVar3 = Stage.Instance;
            CGBNABAHNKJ = this.KBNNIKCMHCI;
            MBABIMEILAI = this.PODKGCPKEGF.GetShape();
            pSVar3.SetCurrentMapTile(CGBNABAHNKJ, MBABIMEILAI, 0);
            return;
        }
        return;
    }
}