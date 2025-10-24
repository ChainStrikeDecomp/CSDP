using System.Collections.Generic;
using UnityEngine;

public class BattlePawnState_MoveRun : BattlePawnState
{
    protected Vector3 FLMOMBNOFBN;
    protected float CLJGOFKEGAL;

    public BattlePawnState_MoveRun(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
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
        bool bVar1;
        BattlePawn pBVar2;
        float fVar3;
        Vector3 VVar4;

        pBVar2 = this.PODKGCPKEGF;
        bVar1 = pBVar2 == null;
        if (bVar1)
        {
            return;
        }
        VVar4 = this.PODKGCPKEGF.GetDestination();
        pBVar2 = this.PODKGCPKEGF;
        this.FLMOMBNOFBN = VVar4;
        fVar3 = pBVar2.GetRunSpeed();
        this.CLJGOFKEGAL = fVar3;
        this.PODKGCPKEGF.LookAtPosition(this.FLMOMBNOFBN, false);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.RUN, false, 0, 0.0f);
        return;
    }

    public override void InnerTickState()
    {
        Vector3 target;
        bool bVar1;
        int AGPPIFAPBJM;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn pBVar2;
        float fVar3;
        float fVar4;
        Vector3 VVar5;
        Vector2 VVar6;
        Vector2 VStack_78;
        Vector2 VStack_28;

        pBVar2 = this.PODKGCPKEGF;
        bVar1 = pBVar2 == null;
        if (!(bVar1))
        {
            VVar5 = this.PODKGCPKEGF.GetCurrentPosition();
            VStack_28 = new(VVar5.x, VVar5.z);
            VStack_78 = new(this.FLMOMBNOFBN.x, this.FLMOMBNOFBN.z);
            fVar3 = Vector2.Distance(VStack_28, VStack_78);
            if ((fVar3) <= (0.2f))
            {
                this_00 = BattlePartyManager.Instance;
                AGPPIFAPBJM = this.PODKGCPKEGF.GetPartyUID();
                this_01 = this_00.GetPartyByUID(AGPPIFAPBJM);
                this_01.StopDestinationEffect();
                this.PODKGCPKEGF.GotoState_Stand(false);
                this.NotifyEndState(this.HBHJAOIMNMP);
                pBVar2 = this.PODKGCPKEGF;
                VVar6 = pBVar2.GetDestTile();
                pBVar2.ChangeMyStandTile(VVar6);
                this.PODKGCPKEGF.SetStandPosition(this.FLMOMBNOFBN);
                this.PODKGCPKEGF.SetCurrentPosition(this.FLMOMBNOFBN);
                this.ArrivedDestination();
            }
            else
            {
                this.PODKGCPKEGF.LookAtPosition(this.FLMOMBNOFBN, false);
                target = this.FLMOMBNOFBN;
                fVar4 = this.CLJGOFKEGAL;
                fVar3 = Time.deltaTime;
                VVar5 = Vector3.MoveTowards(VVar5, target, (fVar4) * (fVar3));
                this.PODKGCPKEGF.SetCurrentPosition(VVar5);
            }
        }
        return;
    }

    protected virtual void ArrivedDestination()
    {

    }
}