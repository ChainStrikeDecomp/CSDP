using static GameDefine;

public class BattlePawnState_Stand : BattlePawnState
{
    private bool KEDAPOFBGJI;

    public BattlePawnState_Stand(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.STAND;
    }

    public override void NotifyStartIdle()
    {
        float fVar1;

        fVar1 = this.PODKGCPKEGF.GetCurrentPlayAnimationNormalizedTime(GameDefine.EPAWN_ANIMATION_TYPE.STAND);
        if ((0.99) < (fVar1))
        {
            this.KEDAPOFBGJI = false;
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.IDLE, false, 0, 0.0f);
            return;
        }
        this.KEDAPOFBGJI = true;
        return;
    }

    public override void NotifyEndIdle()
    {
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        return;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        BattlePawn pBVar2;

        bVar1 = this.PODKGCPKEGF.IsCanAction();
        if (!(bVar1))
        {
            return;
        }
        bVar1 = this.PODKGCPKEGF.IsDamageDirection();
        if (!(bVar1))
        {
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        }
        pBVar2 = this.PODKGCPKEGF;
        pBVar2.PlayShader_Base();
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        this.KEDAPOFBGJI = false;
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        bool uVar2;
        BattlePawn pBVar3;
        float fVar4;

        pBVar3 = this.PODKGCPKEGF;
        if ((this.KEDAPOFBGJI) == (false))
        {
            bVar1 = pBVar3.IsCurrentPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.IDLE);
            if (bVar1)
            {
                pBVar3 = this.PODKGCPKEGF;
                uVar2 = pBVar3.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.IDLE);
                if (uVar2)
                {
                    this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
                    this.PODKGCPKEGF.NotifyIdleAnimEnd();
                    return;
                }
            }
        }
        else
        {
            fVar4 = pBVar3.GetCurrentPlayAnimationNormalizedTime(GameDefine.EPAWN_ANIMATION_TYPE.STAND);
            if ((0.99) < (fVar4))
            {
                this.KEDAPOFBGJI = false;
                this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.IDLE, false, 0, 0.0f);
                return;
            }
        }
        return;
    }
}