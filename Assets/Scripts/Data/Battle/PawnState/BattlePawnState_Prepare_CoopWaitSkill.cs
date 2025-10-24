using UnityEngine;
using static GameDefine;

public class BattlePawnState_Prepare_CoopWaitSkill : BattlePawnState
{
    private bool ODKPLPJMFNF;
    private GameDefine.EPAWN_ANIMATION_TYPE JOLNMEPIAFH;
    private GameDefine.EPAWN_ANIMATION_TYPE GCIHMCIKPCK;

    public BattlePawnState_Prepare_CoopWaitSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.JOLNMEPIAFH = GameDefine.EPAWN_ANIMATION_TYPE.NONE;
        this.GCIHMCIKPCK = GameDefine.EPAWN_ANIMATION_TYPE.NONE;
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PREPARE_COOP_WAIT_SKILL;
        this.ODKPLPJMFNF = false;
    }

    public override void InnerBeginState()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn pBVar3;
        Vector3 VVar4;
        BattlePawnSkillStr GStack_e8;

        pBVar3 = this.PODKGCPKEGF;
        VVar4 = pBVar3.GetDestination();
        pBVar3.LookAtPosition(VVar4, false);
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(true);
        this.ODKPLPJMFNF = true;
        this_00 = BattlePartyManager.Instance;
        iVar1 = this.PODKGCPKEGF.GetHPSharePawnUID();
        pBVar3 = this_00.GetPawnByUID(iVar1, false);
        if ((pBVar3) != (null))
        {
            iVar1 = pBVar3.GetCurrentActiveSkillIndex();
            GStack_e8 = pBVar3.GetNormalSkill(iVar1, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            this.JOLNMEPIAFH = (GStack_e8.mAnimationTypeEnum) + 1;
            this.GCIHMCIKPCK = (GStack_e8.mAnimationTypeEnum) + 2;
            this.PODKGCPKEGF.PlayAnimationByName((GStack_e8.mAnimationTypeEnum) + 1, false, 0, 0.0f);
            return;
        }
    }

    public override void InnerTickState()
    {
        bool bVar1;
        if ((this.ODKPLPJMFNF) != (false))
        {
            bVar1 = this.PODKGCPKEGF.IsPlayingAnimation(this.JOLNMEPIAFH);
            if (!(bVar1))
            {
                this.PODKGCPKEGF.PlayAnimationByName(this.GCIHMCIKPCK, false, 0, 0.0f);
                this.ODKPLPJMFNF = false;
            }
        }
        return;
    }
}