using System;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_Disappear : BattlePawnState
{
    private EffectData GIAPBOMFOCF;

    public BattlePawnState_Disappear(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.DISAPPEAR;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        BattlePawnResource pBVar2;
        EffectData pEVar3;
        string ENJMEJBJNEL;
        Vector3 KPJMPKCIFPB;

        pBVar2 = this.PODKGCPKEGF.GetResourceInfo();
        pEVar3 = pBVar2.GetCommonEffect(0, 0);
        this.GIAPBOMFOCF = pEVar3;
        bVar1 = pEVar3 != null;
        if (bVar1)
        {
            pEVar3 = this.GIAPBOMFOCF;
            ENJMEJBJNEL = String.Empty;
            KPJMPKCIFPB = Vector3.zero;
            pEVar3.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, this.PODKGCPKEGF, this.PODKGCPKEGF, 1.0f, Vector3.zero, false, null);
            return;
        }
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;

        bVar1 = this.GIAPBOMFOCF.GetIsPlaying();
        if (bVar1)
        {
            return;
        }
        this.PODKGCPKEGF.SetActive(false);
        this.NotifyEndState(this.HBHJAOIMNMP);
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        this.GIAPBOMFOCF = null;
        return;
    }
}