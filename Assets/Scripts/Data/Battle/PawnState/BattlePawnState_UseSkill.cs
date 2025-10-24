using UnityEngine;
using static GameDefine;

public class BattlePawnState_UseSkill : BattlePawnState
{
    private GameDefine.EPAWN_ANIMATION_TYPE PPKHJJAPKHM;
    private bool HKJMHHHHCDN;
    private bool JFEMOFMNMHG;

    public BattlePawnState_UseSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.USE_SKILL;
        this.HKJMHHHHCDN = false;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        bool bVar2;
        int iVar3;
        ECHARACTER_TYPE GVar4;
        BattlePawn this_00;
        BattlePawnResource this_01;
        BattlePartyManager pBVar5;
        ScreenDirectionManager pSVar6;
        UI_Battle this_02;
        BattlePawn pBVar7;
        Vector3 VVar11;
        Vector2 IMPDMNPAFLN;
        BattlePawnSkillStr GStack_1a0;
        BattlePawnSkillStr auStack_f8;

        auStack_f8 = new();
        pBVar7 = this.PODKGCPKEGF;
        iVar3 = pBVar7.GetCurrentActiveSkillIndex();
        GStack_1a0 = pBVar7.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        auStack_f8 = GStack_1a0;
        GVar4 = this.PODKGCPKEGF.GetCharacterTypeEnum();
        if (GVar4 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
        {
            bVar2 = false;
        }
        else
        {
            bVar1 = Inlined.FUN_01a249dc(auStack_f8);
            bVar2 = bVar1;
        }
        this.JFEMOFMNMHG = bVar2;
        pBVar7 = this.PODKGCPKEGF;
        if ((auStack_f8.mFixDirectionTypeEnum) == (GameDefine.EDIRECTION.DIRECTION_FREE))
        {
            iVar3 = pBVar7.GetTargetUIDCount();
            if ((iVar3) < (1))
            {
                IMPDMNPAFLN = this.PODKGCPKEGF.GetSelectTile();
                if (((IMPDMNPAFLN.x) < (0.0)) || ((IMPDMNPAFLN.y) < (0.0)))
                {
                    goto LAB_020d7858;
                }
                pBVar7 = this.PODKGCPKEGF;
                VVar11 = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN);
            }
            else
            {
                pBVar5 = BattlePartyManager.Instance;
                iVar3 = this.PODKGCPKEGF.GetSelectTargetUID();
                this_00 = pBVar5.GetPawnByUID(iVar3, false);
                pBVar7 = this.PODKGCPKEGF;
                VVar11 = this_00.GetCurrentPosition();
            }
            pBVar7.LookAtPosition(VVar11, false);
        }
        else
        {
            pBVar7.SetCurrentDirectionAndRotation(auStack_f8.mFixDirectionTypeEnum);
        }
    LAB_020d7858:
        this.HKJMHHHHCDN = false;
        this.PPKHJJAPKHM = auStack_f8.mAnimationTypeEnum;
        this.PODKGCPKEGF.PlayAnimationByName(auStack_f8.mAnimationTypeEnum, false, 0, 0.0f);
        this_01 = this.PODKGCPKEGF.GetResourceInfo();
        pBVar7 = this.PODKGCPKEGF;
        iVar3 = pBVar7.GetCurrentActiveSkillIndexInAllSkill();
        this_01.PlayScreenEffect(pBVar7, iVar3);
        iVar3 = this.PODKGCPKEGF.RemoveAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.HIDE, 1000, true);
        if ((0) < (iVar3))
        {
            this.PODKGCPKEGF.SetHideFlag();
        }
        bVar2 = this.PODKGCPKEGF.IsActivePowerHit_EachTurn();
        if ((bVar2) && ((auStack_f8.mTargetTypeEnum) != ESKILL_TARGET_TYPE.MYSELF))
        {
            bVar2 = this.PODKGCPKEGF.IsTargetBigBoss();
            if ((bVar2) || ((auStack_f8.mTypeEnum) != ESKILL_TYPE.DAMAGE))
            {
                pBVar5 = BattlePartyManager.Instance;
                pBVar5.ResetSpecialCameraParent();
                pSVar6 = ScreenDirectionManager.Instance;
                pSVar6.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.HIDE);
                pSVar6 = ScreenDirectionManager.Instance;
                pSVar6.EndHideSkillTargets();
                pBVar7 = this.PODKGCPKEGF;
                pBVar7.OnReceiveAnimEvent("dimmedstart");
                this_02 = UI_Battle.Instance;
                this_02.DoStrike(false, false);
                this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
                return;
            }
        }
        pBVar5 = BattlePartyManager.Instance;
        pBVar5.PlaySpecialCameraAnimation(this.PODKGCPKEGF, this.PPKHJJAPKHM, false);
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        BattlePawn pBVar2;
        bool auVar3;

        pBVar2 = this.PODKGCPKEGF;
        auVar3 = pBVar2.IsEndPlayAnimation(this.PPKHJJAPKHM);
        if (!auVar3)
        {
            bVar1 = this.PODKGCPKEGF.IsSkillEnd_ByAniEvent();
            if (!(bVar1))
            {
                return;
            }
        }
        if ((this.HKJMHHHHCDN) != (false))
        {
            return;
        }
        this.ProcessUseSkillEnd();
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
        EPAWN_ANIMATION_TYPE JCNKPBENKJK;
        float uVar1;
        bool bVar2;
        int iVar3;
        int GIEFNOMKNBA;
        Stage pSVar4;
        BattlePartyManager pBVar5;
        BattleRule this_00;
        TimeController this_01;
        BattlePawn pBVar6;
        BattlePawn PCOADJCPOEN;
        float fVar7;
        Vector2 VVar8;
        Vector3 VVar9;
        Vector3 VVar10;
        BattlePawnSkillStr GStack_128;
        Vector2 VStack_78;

        this.PODKGCPKEGF.ResetSkillEnd_ByAniEvent();
        if ((this.JFEMOFMNMHG) == (false))
        {
            this.HKJMHHHHCDN = true;
            bVar2 = this.PODKGCPKEGF.GetIsBoss();
            if (bVar2)
            {
                bVar2 = this.PODKGCPKEGF.IsFixedMoveType();
                if (bVar2)
                {
                    pSVar4 = Stage.Instance;
                    iVar3 = this.PODKGCPKEGF.GetUID();
                    pSVar4.HideWarningTileEffect(iVar3);
                }
            }
            pBVar5 = BattlePartyManager.Instance;
            pBVar5.ResetSpecialCameraParent();
            this.NotifyEndState(GameDefine.EBATTLE_PAWN_STATE.USE_SKILL);
            pBVar6 = this.PODKGCPKEGF;
            iVar3 = pBVar6.GetCurrentActiveSkillIndex();
            GStack_128 = pBVar6.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if ((GStack_128.mReachTypeEnum) == ESKILL_REACH_TYPE.FA_RUN_CLOSE)
            {
                bVar2 = this.PODKGCPKEGF.IsNeedMoveForActiveSkill(GameDefine.ESKILL_REACH_TYPE.CLOSE);
                pBVar6 = this.PODKGCPKEGF;
                if (bVar2)
                {
                    pBVar6.GotoState_MoveRunToTarget();
                    return;
                }
            }
            else
            {
                pBVar6 = this.PODKGCPKEGF;
                if ((GStack_128.mReachTypeEnum) != ESKILL_REACH_TYPE.FA_TELEPORT_CLOSE)
                {
                    bVar2 = pBVar6.IsAppliedSpell_NotAction();
                    if (!(bVar2))
                    {
                        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
                    }
                    bVar2 = this.PODKGCPKEGF.IsCurrentActiveSkillFinalHit();
                    if (bVar2)
                    {
                        this.PODKGCPKEGF.NotifyEnd_AttackAction_Attack();
                        this.PODKGCPKEGF.DoAnimEvent_HideEnd();
                        bVar2 = this.PODKGCPKEGF.IsActiveWaitingCoolSkill();
                        if (bVar2)
                        {
                            pSVar4 = Stage.Instance;
                            GIEFNOMKNBA = this.PODKGCPKEGF.GetUID();
                            pSVar4.HideWarningTileEffect(GIEFNOMKNBA);
                            this_00 = BattleRule.Instance;
                            this_00.NotifyWaitingActiveSkillActionEnd();
                        }
                    }
                    this_01 = TimeController.Instance;
                    if ((this_01) != (null))
                    {
                        this_01.NotifyChangeSlow(1.0f);
                        return;
                    }
                }
                bVar2 = pBVar6.IsNeedMoveForActiveSkill(GameDefine.ESKILL_REACH_TYPE.CLOSE);
                if (bVar2)
                {
                    VStack_78 = new(-1, -1);
                    iVar3 = this.PODKGCPKEGF.GetSelectTargetUID();
                    if ((iVar3) < (1))
                    {
                        uVar1 = VStack_78.y;
                    }
                    else
                    {
                        pBVar5 = BattlePartyManager.Instance;
                        iVar3 = this.PODKGCPKEGF.GetSelectTargetUID();
                        pBVar6 = pBVar5.GetPawnByUID(iVar3, false);
                        PCOADJCPOEN = this.PODKGCPKEGF;
                        VStack_78 = BattleUtility.GetClosestTargetTile(PCOADJCPOEN, pBVar6);
                        uVar1 = VStack_78.y;
                    }
                    VVar8 = VStack_78;
                    VVar8.y = uVar1;
                    VVar9 = BattleUtility.ConvertTileToWorldPos(VVar8);
                    VVar10 = this.PODKGCPKEGF.GetCurrentPosition();
                    fVar7 = Vector3.Distance(VVar9, VVar10);
                    if ((0.0) < (fVar7))
                    {
                        pBVar6 = this.PODKGCPKEGF;
                        VVar10 = pBVar6.GetCurrentPosition();
                        VVar9 = Vector3.Lerp(VVar9, VVar10, (1.2f) / (fVar7));
                        pBVar6.SetCurrentPosition(VVar9);
                    }
                }
                pBVar6 = this.PODKGCPKEGF;
            }
            pBVar6.GotoState_UseSkill_LinkedEndSkill();
        }
        else
        {
            this.JFEMOFMNMHG = false;
            JCNKPBENKJK = (this.PPKHJJAPKHM) + 3;
            this.PPKHJJAPKHM = JCNKPBENKJK;
            this.PODKGCPKEGF.PlayAnimationByName(JCNKPBENKJK, false, 0, 0.0f);
        }
        return;
    }
}