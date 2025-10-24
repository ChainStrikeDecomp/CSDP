using static GameDefine;
using UnityEngine;

public class BattlePawnState_UseSkill_LinkedEndSkill : BattlePawnState
{
    private GameDefine.EPAWN_ANIMATION_TYPE PPKHJJAPKHM;
    private bool HKJMHHHHCDN;

    public BattlePawnState_UseSkill_LinkedEndSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.USE_SKILL_LINKED_END_SKILL;
        this.HKJMHHHHCDN = false;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        int iVar2;
        BattlePawnResource this_00;
        GameInfo this_01;
        BattlePartyManager pBVar3;
        Transform GAKPIMLGPOI;
        RuntimeAnimatorController OMDFKCNBFPL;
        ScreenDirectionManager pSVar4;
        UI_Battle this_02;
        BattlePawn pBVar5;
        BattlePawnSkillStr GStack_e8;

        pBVar5 = this.PODKGCPKEGF;
        iVar2 = pBVar5.GetCurrentActiveSkillIndex();
        GStack_e8 = pBVar5.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        this.HKJMHHHHCDN = false;
        this.PPKHJJAPKHM = (GStack_e8.mAnimationTypeEnum) + 3;
        this.PODKGCPKEGF.PlayAnimationByName((GStack_e8.mAnimationTypeEnum) + 3, false, 0, 0.0f);
        this_00 = this.PODKGCPKEGF.GetResourceInfo();
        pBVar5 = this.PODKGCPKEGF;
        iVar2 = pBVar5.GetCurrentActiveSkillIndexInAllSkill();
        this_00.PlayScreenEffect(pBVar5, iVar2);
        bVar1 = this.PODKGCPKEGF.IsActivePowerHit_EachTurn();
        if (bVar1)
        {
            this_01 = GameInfo.Instance;
            bVar1 = this_01.IsSkillDirection;
            if (bVar1)
            {
                pBVar3 = BattlePartyManager.Instance;
                GAKPIMLGPOI = this.PODKGCPKEGF.GetAnimatorTransform();
                OMDFKCNBFPL = this.PODKGCPKEGF.GetSpecialSkillAnimator();
                pBVar3.SetSpeicalCamera(GAKPIMLGPOI, OMDFKCNBFPL);
            }
        }
        bVar1 = this.PODKGCPKEGF.IsActivePowerHit_EachTurn();
        if (((GStack_e8.mTargetTypeEnum) != ESKILL_TARGET_TYPE.MYSELF) && (bVar1))
        {
            bVar1 = this.PODKGCPKEGF.IsTargetBigBoss();
            if (((GStack_e8.mTypeEnum) != ESKILL_TYPE.DAMAGE) || (bVar1))
            {
                pBVar3 = BattlePartyManager.Instance;
                pBVar3.ResetSpecialCameraParent();
                pSVar4 = ScreenDirectionManager.Instance;
                pSVar4.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.HIDE);
                pSVar4 = ScreenDirectionManager.Instance;
                pSVar4.EndHideSkillTargets();
                pBVar5 = this.PODKGCPKEGF;
                pBVar5.OnReceiveAnimEvent("dimmedstart");
                this_02 = UI_Battle.Instance;
                this_02.DoStrike(false, false);
                this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
                return;
            }
        }
        pBVar3 = BattlePartyManager.Instance;
        pBVar3.PlaySpecialCameraAnimation(this.PODKGCPKEGF, this.PPKHJJAPKHM, false);
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
        return;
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
        int GIEFNOMKNBA;
        int GIEFNOMKNBA_00;
        Stage pSVar2;
        BattlePartyManager this_00;
        BattleRule this_01;
        TimeController this_02;

        this.HKJMHHHHCDN = true;
        bVar1 = this.PODKGCPKEGF.GetIsBoss();
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsFixedMoveType();
            if (bVar1)
            {
                pSVar2 = Stage.Instance;
                GIEFNOMKNBA = this.PODKGCPKEGF.GetUID();
                pSVar2.HideWarningTileEffect(GIEFNOMKNBA);
            }
        }
        this_00 = BattlePartyManager.Instance;
        this_00.ResetSpecialCameraParent();
        this.NotifyEndState(GameDefine.EBATTLE_PAWN_STATE.USE_SKILL_LINKED_END_SKILL);
        bVar1 = this.PODKGCPKEGF.IsAppliedSpell_NotAction();
        if (!(bVar1))
        {
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        }
        bVar1 = this.PODKGCPKEGF.IsCurrentActiveSkillFinalHit();
        if (bVar1)
        {
            this.PODKGCPKEGF.NotifyEnd_AttackAction_Attack();
            this.PODKGCPKEGF.DoAnimEvent_HideEnd();
            bVar1 = this.PODKGCPKEGF.IsActiveWaitingCoolSkill();
            if (bVar1)
            {
                pSVar2 = Stage.Instance;
                GIEFNOMKNBA_00 = this.PODKGCPKEGF.GetUID();
                pSVar2.HideWarningTileEffect(GIEFNOMKNBA_00);
                this_01 = BattleRule.Instance;
                this_01.NotifyWaitingActiveSkillActionEnd();
            }
        }
        this_02 = TimeController.Instance;
        this_02.NotifyChangeSlow(1.0f);
        return;
    }
}