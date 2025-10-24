using UnityEngine;

public class BattlePawnState_PatternAttack_Jump : BattlePawnState_PatternAttack
{
    private Vector3 MMOPFNDCFEL;
    private Vector3 FKKKMGEDLNN;
    private float LMJHLPHAFHP;
    private AnimationCurve GKJHPPKKPMC;
    private float CMGIGEGJDDM;
    private float EKGCJEHIGLL;
    private bool DCGLGCLDJIF;

    public BattlePawnState_PatternAttack_Jump(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PATTERN_ATTACK;
    }

    public override void InnerBeginState()
    {
        UI_Battle this_00;
        BattlePawn AJJEPFPPHON;

        this_00 = UI_Battle.Instance;
        AJJEPFPPHON = this.PODKGCPKEGF;
        this_00.ShowHpBar(AJJEPFPPHON, false);
        this.InnerBeginState();
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        bool uVar2;
        UI_Battle this_00;
        AnimationCurve pAVar3;
        BattleRule this_01;
        BattlePawn pBVar4;
        float fVar5;
        float fVar8;
        Vector3 VVar9;
        Vector3 VVar10;
        Vector2 VVar11;
        Vector3 VStack_70;

        if ((this.EEEFMCKIKPA) == (false))
        {
            pBVar4 = this.PODKGCPKEGF;
            uVar2 = pBVar4.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.STARTWITHPATTERN);
            if (uVar2)
            {
                this.EEEFMCKIKPA = true;
                this.PODKGCPKEGF.ChangePosToRootboneForUI(true);
                this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.RUNWITHPATTERN, false, 0, 0.0f);
                VVar9 = this.PODKGCPKEGF.GetCurrentPosition();
                pBVar4 = this.PODKGCPKEGF;
                this.MMOPFNDCFEL = VVar9;
                VVar10 = pBVar4.GetDestination();
                this.FKKKMGEDLNN = VVar10;
                VVar9 = this.MMOPFNDCFEL;
                fVar5 = Vector3.Distance(VVar9, VVar10);
                this.CMGIGEGJDDM = fVar5;
                fVar5 = this.PODKGCPKEGF.GetPatternJumpRunSpeed();
                this.LMJHLPHAFHP = fVar5;
                pAVar3 = this.PODKGCPKEGF.GetPatternJumpCurve();
                this.GKJHPPKKPMC = pAVar3;
                this.DCGLGCLDJIF = false;
                this.KCNOBJFIHCL = false;
                this.EKGCJEHIGLL = 0.0f;
            }
        }
        else if (this.DCGLGCLDJIF == false)
        {
            pBVar4 = this.PODKGCPKEGF;
            uVar2 = pBVar4.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.RUNWITHPATTERN);
            if (uVar2)
            {
                this.DCGLGCLDJIF = true;
            }
        }
        else if (this.KCNOBJFIHCL == false)
        {
            fVar8 = this.EKGCJEHIGLL;
            fVar5 = Time.deltaTime;
            pBVar4 = this.PODKGCPKEGF;
            fVar8 = (fVar8) + ((fVar5) * (this.LMJHLPHAFHP));
            this.EKGCJEHIGLL = fVar8;
            if ((this.CMGIGEGJDDM) <= (fVar8))
            {
                pBVar4.SetCurrentPosition(this.FKKKMGEDLNN);
                this.KCNOBJFIHCL = true;
                this.PODKGCPKEGF.ChangePosToRootboneForUI(false);
                this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.ENDRUNWITHPATTERN, false, 0, 0.0f);
                return;
            }
            pBVar4.LookAtPosition(this.FKKKMGEDLNN, false);
            fVar5 = this.GKJHPPKKPMC.Evaluate((this.EKGCJEHIGLL) / (this.CMGIGEGJDDM));
            VVar9 = this.MMOPFNDCFEL;
            VVar10 = this.FKKKMGEDLNN;
            VVar9 = Vector3.Lerp(VVar9, VVar10, fVar5);
            pBVar4 = this.PODKGCPKEGF;
            VVar10 = pBVar4.GetCurrentPosition();
            VVar9.y = VVar10.y;
            VStack_70 = new(VVar9.x, VVar9.y, VVar9.z);
            VVar10 = VStack_70;
            pBVar4.SetCurrentPosition(VVar10);
        }
        else
        {
            pBVar4 = this.PODKGCPKEGF;
            uVar2 = pBVar4.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.ENDRUNWITHPATTERN);
            if (uVar2)
            {
                this_00 = UI_Battle.Instance;
                this_00.ShowHpBar(this.PODKGCPKEGF, true);
                this.NotifyEndState(this.HBHJAOIMNMP);
                bVar1 = this.PODKGCPKEGF.IsCurrentActiveSkillFinalHit();
                if (bVar1)
                {
                    this.PODKGCPKEGF.SetCurrentPosition(this.FKKKMGEDLNN);
                    this.PODKGCPKEGF.SetStandPosition(this.FKKKMGEDLNN);
                    pBVar4 = this.PODKGCPKEGF;
                    VVar11 = pBVar4.GetDestTile();
                    pBVar4.ChangeMyStandTile(VVar11);
                    this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
                    this.PODKGCPKEGF.NotifyEnd_AttackAction_Attack();
                    this.PODKGCPKEGF.ProcessDestinationCharacter();
                    this_01 = BattleRule.Instance;
                    this_01.NotifyWaitingActiveSkillActionEnd();
                    return;
                }
            }
        }
        return;
    }

}