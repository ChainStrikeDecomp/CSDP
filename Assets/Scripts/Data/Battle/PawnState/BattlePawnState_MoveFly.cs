using System.Collections.Generic;
using UnityEngine;

public class BattlePawnState_MoveFly : BattlePawnState
{
    protected Vector3 FLMOMBNOFBN;
    protected Vector3 MMOPFNDCFEL;
    protected Vector3 MJPPBKLMDBF;

    public BattlePawnState_MoveFly(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        Dictionary<int, int> this_00;

        this.PODKGCPKEGF = JCPEGJAEJDM;
        this.MOEOIJJBKLF = false;
        this.ECJODJCOKML = new();
        this_00 = new();
        this.ECJODJCOKML.mShowSpellTextDictionary = this_00;
        return;
    }

    public override void InnerBeginState()
    {
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.JUMP, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        Vector3 IIPMGNBFIEK;
        BattlePawn this_00;
        float fVar1;
        float fVar2;
        Vector3 other;
        Vector3 VStack_30;

        fVar1 = Time.time;
        fVar1 = ((fVar1) - (this.NIGCBKHOECC)) / (0.3f);
        if ((1.0f) <= (fVar1))
        {
            this.ArrivedDestination();
            this.NotifyEndState(this.HBHJAOIMNMP);
            return;
        }
        other.x = (this.MMOPFNDCFEL.x) + ((fVar1) * (this.MJPPBKLMDBF.x));
        other.z = (this.MMOPFNDCFEL.z) + ((fVar1) * (this.MJPPBKLMDBF.z));
        if ((0.75f) <= (fVar1))
        {
            fVar1 = ((fVar1) * (36.0f)) + ((fVar1) * ((fVar1) * (-(24.0f))));
            fVar2 = -(12.0f);
        }
        else
        {
            fVar2 = (fVar1) * ((fVar1) * (-(2.66f)));
            fVar1 = (fVar1) * (4.0f);
        }
        this_00 = this.PODKGCPKEGF;
        other.y = (fVar1) + (fVar2);
        VStack_30 = other;
        IIPMGNBFIEK = VStack_30;
        this_00.SetCurrentPosition(IIPMGNBFIEK);
        return;
    }

    protected virtual void ArrivedDestination()
    {

    }
}