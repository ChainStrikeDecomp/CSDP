using UnityEngine;
using static GameDefine;

public class BattlePawnState_Prepare_WaitSkill : BattlePawnState
{
    private bool ODKPLPJMFNF;
    private GameDefine.EPAWN_ANIMATION_TYPE JOLNMEPIAFH;
    private GameDefine.EPAWN_ANIMATION_TYPE GCIHMCIKPCK;

    public BattlePawnState_Prepare_WaitSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.JOLNMEPIAFH = GameDefine.EPAWN_ANIMATION_TYPE.NONE;
        this.GCIHMCIKPCK = GameDefine.EPAWN_ANIMATION_TYPE.NONE;
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PREPARE_WAIT_SKILL;
        this.ODKPLPJMFNF = false;
    }

    public override void InnerBeginState()
    {
        int IDMNGAEOCBB;
        BattlePawn pBVar2;
        Vector3 VVar3;
        BattlePawnSkillStr GStack_e8;

        pBVar2 = this.PODKGCPKEGF;
        VVar3 = pBVar2.GetDestination();
        pBVar2.LookAtPosition(VVar3, false);
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(true);
        pBVar2 = this.PODKGCPKEGF;
        this.ODKPLPJMFNF = true;
        if ((pBVar2) != (null))
        {
            IDMNGAEOCBB = pBVar2.GetCurrentActiveSkillIndex();
            GStack_e8 = pBVar2.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            this.JOLNMEPIAFH = (GStack_e8.mAnimationTypeEnum) + 1;
            this.GCIHMCIKPCK = (GStack_e8.mAnimationTypeEnum) + 2;
            this.PODKGCPKEGF.PlayAnimationByName((GStack_e8.mAnimationTypeEnum) + 1, false, 0, 0.0f);
            return;
        }
    }

    public override void InnerTickState()
    {
        bool bVar1;
        int iVar2;
        BattleRule pBVar3;

        if ((this.ODKPLPJMFNF) != (false))
        {
            bVar1 = this.PODKGCPKEGF.IsPlayingAnimation(this.JOLNMEPIAFH);
            if (!(bVar1))
            {
                pBVar3 = BattleRule.Instance;
                iVar2 = this.PODKGCPKEGF.GetUID();
                pBVar3.NotifyEnd_PrepareWaitingCoolSkillAnimation(iVar2);
                pBVar3 = BattleRule.Instance;
                iVar2 = this.PODKGCPKEGF.GetUID();
                pBVar3.NotifyEnd_ContinuePrepareWaitingCoolSkillAnimation(iVar2);
                this.PODKGCPKEGF.PlayAnimationByName(this.GCIHMCIKPCK, false, 0, 0.0f);
                this.NotifyEndState(this.HBHJAOIMNMP);
                this.ODKPLPJMFNF = false;
            }
        }
        return;
    }


}