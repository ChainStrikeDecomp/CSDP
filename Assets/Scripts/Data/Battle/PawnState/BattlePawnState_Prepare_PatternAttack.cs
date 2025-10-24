using UnityEngine;
using static GameDefine;

public class BattlePawnState_Prepare_PatternAttack : BattlePawnState
{
    private bool EOKPMKABFLM;

    public BattlePawnState_Prepare_PatternAttack(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PREPARE_PATTERN_ATTACK;
        this.EOKPMKABFLM = false;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        Stage this_00;
        BattlePawn this_01;
        Vector3 VVar3;

        this_01 = this.PODKGCPKEGF;
        VVar3 = this_01.GetDestination();
        this_01.LookAtPosition(VVar3, false);
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(true);
        bVar1 = this.PODKGCPKEGF.IsPlayingAnimation(GameDefine.EPAWN_ANIMATION_TYPE.PREPARE_LOOP);
        if (bVar1)
        {
            this.EOKPMKABFLM = true;
        }
        else
        {
            this.EOKPMKABFLM = false;
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.PREPARE_START, false, 0, 0.0f);
        }
        bVar1 = this.PODKGCPKEGF.GetIsBoss();
        if (!(bVar1))
        {
            return;
        }
        this_00 = Stage.Instance;
        this_00.StartMapAnimation_Start();
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        this.EOKPMKABFLM = false;
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        int LAGADCPBHJG;
        int LAGADCPBHJG_00;
        BattleRule pBVar2;

        if ((this.EOKPMKABFLM) == (false))
        {
            bVar1 = this.PODKGCPKEGF.IsPlayingAnimation(GameDefine.EPAWN_ANIMATION_TYPE.PREPARE_START);
            if (!(bVar1))
            {
                pBVar2 = BattleRule.Instance;
                LAGADCPBHJG = this.PODKGCPKEGF.GetUID();
                pBVar2.NotifyEnd_PrepareWaitingCoolSkillAnimation(LAGADCPBHJG);
                pBVar2 = BattleRule.Instance;
                LAGADCPBHJG_00 = this.PODKGCPKEGF.GetUID();
                pBVar2.NotifyEnd_ContinuePrepareWaitingCoolSkillAnimation(LAGADCPBHJG_00);
                this.StartPrepareLoopAnimation();
                this.NotifyEndState(this.HBHJAOIMNMP);
                return;
            }
        }
        return;
    }

    public void StartPrepareLoopAnimation()
    {
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.PREPARE_LOOP, false, 0, 0.0f);
        this.EOKPMKABFLM = true;
        return;
    }
}