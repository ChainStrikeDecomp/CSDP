public class BattlePawnState_PatternAttack_NormalSkill : BattlePawnState_PatternAttack
{
    public BattlePawnState_PatternAttack_NormalSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PATTERN_ATTACK;
    }

    public override void InnerTickState()
    {
        bool uVar1;
        BattleRule this_00;
        BattlePawn pBVar2;

        pBVar2 = this.PODKGCPKEGF;
        uVar1 = pBVar2.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.STARTWITHPATTERN);
        if (!uVar1)
        {
            return;
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        this.PODKGCPKEGF.NotifyEnd_AttackAction_Attack();
        this_00 = BattleRule.Instance;
        this_00.NotifyWaitingActiveSkillActionEnd();
        return;
    }
}