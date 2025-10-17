using System.Collections.Generic;

public class BattlePawnState : UnityEngine.Object
{
    protected bool MOEOIJJBKLF;
    protected BattlePawn PODKGCPKEGF;
    protected float NIGCBKHOECC;
    protected GameDefine.EBATTLE_PAWN_STATE HBHJAOIMNMP;
    protected GameDefine.DamageStr ECJODJCOKML;

    public BattlePawnState(BattlePawn JCPEGJAEJDM)
    {
        Dictionary<int, int> this_00;

        this.PODKGCPKEGF = JCPEGJAEJDM;
        this.MOEOIJJBKLF = false;
        this.ECJODJCOKML = new();
        this_00 = new();
        this.ECJODJCOKML.mShowSpellTextDictionary = this_00;
    }

    public virtual void NotifyStartIdle() { }
    public virtual void NotifyEndIdle() { }
    public virtual void NotifyIgnoreDamageAni() { }
    protected virtual void InnerBeginState() { }
    protected virtual void InnerEndState(GameDefine.EBATTLE_PAWN_STATE CDMMFOPLFOB) { }
    protected virtual void InnerTickState() { }
    protected virtual void InnerLateTickState() { }
    protected virtual void InnerDestroyState() { }
}