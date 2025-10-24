using static GameDefine;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BattlePawnState_Select : BattlePawnState
{
    public BattlePawnState_Select(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.SELECT;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        BattleController.EControlType BVar5;
        List<Vector2> this_00;
        List<Vector2> LEFFDGDJLMK;
        List<Vector2> this_01;
        Stage pSVar6;
        BattlePartyManager pBVar7;
        BattleParty pBVar8;
        GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF;
        int iVar9;
        BattlePawn pBVar10;
        Vector2 VVar11;
        BattlePawnSkillStr GStack_1c0;
        BattlePawnSkillStr auStack_118;

        VVar11 = this.PODKGCPKEGF.GetStandTile();
        GVar2 = this.PODKGCPKEGF.GetCurrentDirection();
        GVar3 = this.PODKGCPKEGF.GetPartyType();
        iVar4 = this.PODKGCPKEGF.GetAttackRangeTableID();
        this_00 = BattleUtility.GetAttackRangeTileList(VVar11, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        VVar11 = this.PODKGCPKEGF.GetStandTile();
        GVar2 = this.PODKGCPKEGF.GetCurrentDirection();
        GVar3 = this.PODKGCPKEGF.GetPartyType();
        iVar4 = this.PODKGCPKEGF.GetAttackRangeTableID();
        LEFFDGDJLMK = BattleUtility.GetAttackRangeTileList(VVar11, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
        bVar1 = this.PODKGCPKEGF.IsCanAction();
        if (!(bVar1))
        {
            this_00.Clear();
        }
        bVar1 = this.PODKGCPKEGF.IsCanUseSkill(false, false);
        if (!(bVar1))
        {
            this_01 = new();
            iVar9 = 0;
            while (true)
            {
                iVar4 = this_00.Count;
                if ((iVar4) <= (iVar9))
                {
                    break;
                }
                pSVar6 = Stage.Instance;
                VVar11 = this_00[iVar9];
                iVar4 = pSVar6.GetCurrentMapTile(VVar11);
                if ((0) < (iVar4))
                {
                    VVar11 = this_00[iVar9];
                    bVar1 = this_01.Contains(VVar11, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar11 = this_00[iVar9];
                        this_01.Add(VVar11);
                    }
                }
                iVar9 = (iVar9) + (1);
            }
            iVar9 = 0;
            while (true)
            {
                iVar4 = this_01.Count;
                if ((iVar4) <= (iVar9))
                {
                    break;
                }
                VVar11 = this_01[iVar9];
                this_00.Remove(VVar11);
                iVar9 = (iVar9) + (1);
            }
        }
        VVar11 = this.PODKGCPKEGF.GetStandTile();
        bVar1 = this_00.Contains(VVar11);
        if (!(bVar1))
        {
            VVar11 = this.PODKGCPKEGF.GetStandTile();
            this_00.Add(VVar11);
        }
        pSVar6 = Stage.Instance;
        pSVar6.HideAttackRange(true);
        pBVar7 = BattlePartyManager.Instance;
        iVar4 = this.PODKGCPKEGF.GetPartyUID();
        pBVar8 = pBVar7.GetPartyByUID(iVar4);
        BVar5 = pBVar8.GetControllerType();
        if ((BVar5) == (BattleController.EControlType.PLAYER))
        {
            bVar1 = this.PODKGCPKEGF.IsCanAction();
            if (bVar1 && this.PODKGCPKEGF.IsCanMove())
            {
                MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_MOVE;
            }
            else
            {
                pBVar7 = BattlePartyManager.Instance;
                iVar4 = this.PODKGCPKEGF.GetPartyUID();
                pBVar8 = pBVar7.GetPartyByUID(iVar4);
                bVar1 = this.PODKGCPKEGF.IsMoveLock();
                if (bVar1)
                {
                    bVar1 = this.PODKGCPKEGF.IsCanUseSkill(false, false);
                    if (bVar1)
                    {
                        iVar4 = this.PODKGCPKEGF.GetUID();
                        bVar1 = pBVar8.IsContains_DidActionPawnUIDList(iVar4);
                        if (!(bVar1))
                        {
                            MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE;
                            goto LAB_01e0ce18;
                        }
                    }
                }
                else
                {
                    bVar1 = this.PODKGCPKEGF.IsAppliedSpell_NotMove();
                    if (bVar1)
                    {
                        bVar1 = this.PODKGCPKEGF.IsCanUseSkill(false, false);
                        if (bVar1)
                        {
                            iVar4 = this.PODKGCPKEGF.GetUID();
                            bVar1 = pBVar8.IsContains_DidActionPawnUIDList(iVar4);
                            if (!(bVar1))
                            {
                                MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE;
                                goto LAB_01e0ce18;
                            }
                        }
                    }
                }
                MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_NOT_ANYTHING;
            }
        LAB_01e0ce18:
            pSVar6 = Stage.Instance;
            pBVar10 = this.PODKGCPKEGF;
            auStack_118 = new();
            GStack_1c0 = auStack_118;
            pSVar6.ShowAttackRange(true, LEFFDGDJLMK, MNHMJBLHNJF, pBVar10, GStack_1c0);
        }
        VVar11 = this.PODKGCPKEGF.GetStandTile();
        bVar1 = this_00.Contains(VVar11);
        if (!(bVar1))
        {
            VVar11 = this.PODKGCPKEGF.GetStandTile();
            this_00.Add(VVar11);
        }
        GVar3 = this.PODKGCPKEGF.GetPartyType();
        pBVar10 = this.PODKGCPKEGF;
        if ((pBVar10) != (null))
        {
            if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
            {
                bVar1 = pBVar10.IsPlayingAnimation(GameDefine.EPAWN_ANIMATION_TYPE.IDLE);
                if (!(bVar1))
                {
                    if ((this.PODKGCPKEGF) != (null))
                    {
                        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.IDLE, true, 0, 0.0f);
                        return;
                    }
                }
            }
            else
            {
                pBVar10.GotoState_Stand(false);
            }
            this.NotifyEndState(this.HBHJAOIMNMP);
            return;
        }
    }

    public override void InnerTickState()
    {
        bool uVar1;
        BattlePawn pBVar2;

        pBVar2 = this.PODKGCPKEGF;
        uVar1 = pBVar2.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.IDLE);
        if (uVar1)
        {
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
            this.NotifyEndState(this.HBHJAOIMNMP);
            return;
        }
        return;
    }
}