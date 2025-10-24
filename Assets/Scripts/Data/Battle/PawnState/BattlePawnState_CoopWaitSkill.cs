
using static GameDefine;

public class BattlePawnState_CoopWaitSkill : BattlePawnState
{
    private GameDefine.EPAWN_ANIMATION_TYPE PPKHJJAPKHM;
    private bool HKJMHHHHCDN;

    public BattlePawnState_CoopWaitSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.COOP_WAIT_SKILL;
        this.HKJMHHHHCDN = false;
    }

    public override void InnerBeginState()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnSkillStr GStack_d8;

        this.HKJMHHHHCDN = false;
        this_00 = BattlePartyManager.Instance;
        iVar1 = this.PODKGCPKEGF.GetHPSharePawnUID();
        this_01 = this_00.GetPawnByUID(iVar1, false);
        if ((this_01) != (null))
        {
            iVar1 = this_01.GetCurrentActiveSkillIndex();
            GStack_d8 = this_01.GetNormalSkill(iVar1, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            this.PPKHJJAPKHM = GStack_d8.mAnimationTypeEnum;
            this.PODKGCPKEGF.PlayAnimationByName(GStack_d8.mAnimationTypeEnum, false, 0, 0.0f);
            this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
            return;
        }
    }

    public override void InnerTickState()
    {
        BattlePawn pBVar1;
        bool auVar2;
        pBVar1 = this.PODKGCPKEGF;
        auVar2 = pBVar1.IsEndPlayAnimation(this.PPKHJJAPKHM);

        if (auVar2 && ((this.HKJMHHHHCDN) == (false)))
        {
            this.ProcessUseSkillEnd();
            return;
        }
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        if ((this.HKJMHHHHCDN) != (false))
        {
            return;
        }
        this.ProcessUseSkillEnd();
        return;
    }

    public void ProcessUseSkillEnd()
    {
        bool bVar1;
        this.HKJMHHHHCDN = true;
        bVar1 = this.PODKGCPKEGF.IsAppliedSpell_NotAction();
        if (bVar1)
        {
            return;
        }
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        return;
    }

}