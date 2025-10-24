using static GameDefine;
using UnityEngine;

public class BattlePawnState_Prepare_UseSkill : BattlePawnState
{
    private GameDefine.EPAWN_ANIMATION_TYPE FKHLLPEAKDE;

    public BattlePawnState_Prepare_UseSkill(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PREPARE_USE_SKILL;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        int IDMNGAEOCBB;
        BattlePawn pBVar3;

        this.FKHLLPEAKDE = GameDefine.EPAWN_ANIMATION_TYPE.NONE;
        pBVar3 = this.PODKGCPKEGF;
        bVar1 = pBVar3 == null;
        if (bVar1)
        {
            return;
        }
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar2 = this.PODKGCPKEGF.GetTargetUIDCount();
            if ((iVar2) <= (IDMNGAEOCBB))
            {
                break;
            }
            this_00 = BattlePartyManager.Instance;
            iVar2 = this.PODKGCPKEGF.GetTargetUID(IDMNGAEOCBB);
            pBVar3 = this_00.GetPawnByUID(iVar2, false);
            bVar1 = pBVar3 != null;
            if (bVar1)
            {
                pBVar3.HideTargetMarkAll();
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        this.NotifyEndFadeOutDirection();
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        bool uVar2;
        BattlePawn pBVar3;

        pBVar3 = this.PODKGCPKEGF;
        bVar1 = pBVar3 == null;
        if (!(bVar1))
        {
            pBVar3 = this.PODKGCPKEGF;
            uVar2 = pBVar3.IsEndPlayAnimation(this.FKHLLPEAKDE);
            if (uVar2)
            {
                this.PODKGCPKEGF.GotoState_UseSkill();
                return;
            }
        }
        return;
    }

    public void NotifyEndFadeOutDirection()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        Transform GAKPIMLGPOI;
        RuntimeAnimatorController OMDFKCNBFPL;
        BattleParty this_00;
        UI_Battle this_01;
        BattlePawn pBVar4;
        int IDMNGAEOCBB;
        BattlePawnSkillStr GStack_f8;

        pBVar4 = this.PODKGCPKEGF;
        bVar1 = pBVar4 == null;
        if (!(bVar1))
        {
            pBVar4 = this.PODKGCPKEGF;
            iVar2 = pBVar4.GetCurrentActiveSkillIndex();
            GStack_f8 = pBVar4.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            this.FKHLLPEAKDE = GStack_f8.mPowerHitSkillReadyAnimStateTypeEnum;
            pBVar3 = BattlePartyManager.Instance;
            GAKPIMLGPOI = this.PODKGCPKEGF.GetAnimatorTransform();
            OMDFKCNBFPL = this.PODKGCPKEGF.GetSpecialSkillAnimator();
            pBVar3.SetSpeicalCamera(GAKPIMLGPOI, OMDFKCNBFPL);
            this.PODKGCPKEGF.PlayAnimationByName(this.FKHLLPEAKDE, false, 0, 0.0f);
            pBVar3 = BattlePartyManager.Instance;
            pBVar3.PlaySpecialCameraAnimation(this.PODKGCPKEGF, this.FKHLLPEAKDE, false);
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this.PODKGCPKEGF.GetPartyUID();
            this_00 = pBVar3.GetPartyByUID(iVar2);
            IDMNGAEOCBB = 0;
            while (true)
            {
                iVar2 = this_00.GetCoopJoinPawnCount();
                if ((iVar2) <= (IDMNGAEOCBB))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this_00.GetCoopJoinPawnUID(IDMNGAEOCBB);
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                pBVar4.GotoState_CoopReturnToPosImmediately();
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
            this_01 = UI_Battle.Instance;
            this_01.DoStrike(true, false);
            this.PODKGCPKEGF.DoAnimEvent_HideStart();
        }
        return;
    }
}