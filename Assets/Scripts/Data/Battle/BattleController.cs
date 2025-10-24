using System.Collections.Generic;
using System;
using static GameDefine;
using UnityEngine;

public class BattleController : UnityEngine.Object
{
    private bool MOEOIJJBKLF;
    private BattleParty NJOPLFPJECE;
    private int MJEODAJLKPB;
    public EControlType HFHOBOHMKPC;
    private EControlType BHFAOMOJMAL;
    private bool OFPKHAJNOEC;
    private WeakReference BHPPNFIDFFP;
    private bool HEGHLEEMPPK;
    private Dictionary<EControlType, InputAction> JNOFPEBKJHB;
    public GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE DPCAGCLAIDP;

    public enum EControlType
    {
        NONE = 0,
        PLAYER = 1,
        AI = 2,
        NETWORK = 3
    }

    public BattleController(BattleParty CHOMGPMDJAN)
    {
        WeakReference this_00;
        this.MOEOIJJBKLF = false;
        this.DPCAGCLAIDP = 0;
        this.HEGHLEEMPPK = false;
        (this.HFHOBOHMKPC) = EControlType.NONE;
        this.NJOPLFPJECE = CHOMGPMDJAN;
        this.MJEODAJLKPB = 0;
        this.HFHOBOHMKPC = 0;
        this_00 = new(this);
        this.BHPPNFIDFFP = this_00;
        this.CreateControlAction();
    }

    private void CreateControlAction()
    {
        throw new NotImplementedException();
    }

    public void HideNotUserPawnInfo()
    {
        bool bVar1;
        Stage this_00;
        GameInfo this_01;
        UI_Battle pUVar2;

        this_00 = Stage.Instance;
        this_00.HideAttackRange(false);
        this_01 = GameInfo.Instance;
        bVar1 = this_01.IsAutoBattle;
        if (bVar1)
        {
            return;
        }
        pUVar2 = UI_Battle.Instance;
        pUVar2.OffEnemyInfo();
        pUVar2 = UI_Battle.Instance;
        pUVar2.OffPlayerInfo();
        return;
    }

    public void EnableInput()
    {
        bool bVar1;
        int iVar2;
        int LAGADCPBHJG;
        Stage this_00;
        BattlePawn this_01;
        InputAction this_02;
        int IDMNGAEOCBB;
        BattleParty this_03;

        bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
        if (!(bVar1))
        {
            return;
        }
        this.DPCAGCLAIDP = 0;
        if (HFHOBOHMKPC == EControlType.AI || HFHOBOHMKPC == EControlType.NETWORK)
        {
            this_00 = Stage.Instance;
            this_00.HideAttackRange(true);
        }
        else if (HFHOBOHMKPC == EControlType.PLAYER)
        {
            iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
            if ((0) < (iVar2))
            {
                IDMNGAEOCBB = 0;
                do
                {
                    this_01 = this.NJOPLFPJECE.GetMemberByIndex(IDMNGAEOCBB, false, false);
                    bVar1 = this_01.IsDead();
                    if (!(bVar1))
                    {
                        bVar1 = this_01.GetVisible();
                        if (bVar1)
                        {
                            bVar1 = this_01.GetPlayingEffect_Selectable();
                            if (!(bVar1))
                            {
                                this_03 = this.NJOPLFPJECE;
                                LAGADCPBHJG = this_01.GetUID();
                                bVar1 = this_03.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                                if (!(bVar1))
                                {
                                    this_01.SetVisibleEffect_Selectable(true);
                                }
                            }
                        }
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((iVar2) != (IDMNGAEOCBB));
            }
        }
        this_02 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
        this_02.EnableInput((this.HEGHLEEMPPK) != (false));
        return;
    }

    public void SelectButtonType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE HCNOMMIKGGP)
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION GVar3;
        EPARTY_TYPE GVar4;
        int uVar5;
        BattlePartyManager pBVar6;
        BattlePawn pBVar7;
        Stage pSVar8;
        List<Vector2> LEFFDGDJLMK;
        BattleParty this_00;
        BattlePawnSkillStr NMFCICMOPHD;
        GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF;
        BattleController pBVar11;
        Vector2 KOMIJCMCGKM;
        Vector2 KOMIJCMCGKM_00;
        BattlePawnSkillStr GStack_300;
        BattlePawnSkillStr GStack_258;
        BattlePawnSkillStr GStack_1b0;
        BattlePawnSkillStr auStack_108;

        if ((HCNOMMIKGGP) == (GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.SKILL))
        {
            pBVar6 = BattlePartyManager.Instance;
            pBVar7 = pBVar6.GetPawnByUID(this.MJEODAJLKPB, false);
            bVar1 = pBVar7 != null;
            if (bVar1)
            {
                bVar1 = pBVar7.IsCanUseSkill(false, false);
                if (!(bVar1))
                {
                    if ((this.DPCAGCLAIDP) != EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
                    {
                        return;
                    }
                    if ((pBVar7) != (null))
                    {
                        bVar1 = pBVar7.IsCanMove();
                        if (bVar1)
                        {
                            this.DPCAGCLAIDP = EBATTLE_CONTROLLER_SELECT_TYPE.MOVE;
                            return;
                        }
                        this.DPCAGCLAIDP = EBATTLE_CONTROLLER_SELECT_TYPE.NONE;
                        return;
                    }
                }
            }
            this.DPCAGCLAIDP = HCNOMMIKGGP;
            return;
        }
        if ((HCNOMMIKGGP) != (GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.MOVE))
        {
            this.DPCAGCLAIDP = HCNOMMIKGGP;
            return;
        }
        pBVar6 = BattlePartyManager.Instance;
        pBVar7 = pBVar6.GetPawnByUID(this.MJEODAJLKPB, false);
        bVar1 = pBVar7 != null;
        if (bVar1)
        {
            iVar2 = pBVar7.GetPartyUID();
            if ((iVar2) == (this.NJOPLFPJECE.FAAMEPPGLAJ))
            {
                if ((this.NJOPLFPJECE.FCFJANJDLCN) != (false))
                {
                    bVar1 = pBVar7.GetDidMoveForMultiActionModeInCurrentTurn();
                    if (bVar1)
                    {
                        this.DPCAGCLAIDP = 0;
                    }
                }
            }
        }
        bVar1 = pBVar7 != null;
        if (bVar1)
        {
            bVar1 = pBVar7.IsCanMove();
            if (!(bVar1))
            {
                this.DPCAGCLAIDP = 0;
                if ((this.NJOPLFPJECE.LOHAAKJEKDK) != EPARTY_TYPE.USER)
                {
                    return;
                }
                pBVar11 = this.NJOPLFPJECE.OLLHKJLKODJ;
                if ((pBVar11.HFHOBOHMKPC) != EControlType.PLAYER)
                {
                    return;
                }
                pSVar8 = Stage.Instance;
                pSVar8.HideAttackRange(true);
                pBVar6 = BattlePartyManager.Instance;
                uVar5 = this.NJOPLFPJECE.FAAMEPPGLAJ;
                pBVar6.HideAllAttackGuide(uVar5);
                pBVar6 = BattlePartyManager.Instance;
                pBVar6.ResetTargetMark();
                var VVar13 = pBVar7.GetStandTile();
                GVar3 = pBVar7.GetCurrentDirection();
                GVar4 = pBVar7.GetPartyType();
                uVar5 = pBVar7.GetAttackRangeTableID();
                KOMIJCMCGKM_00 = VVar13;
                LEFFDGDJLMK = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM_00, GVar3, GVar4, uVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
                pBVar6 = BattlePartyManager.Instance;
                iVar2 = pBVar7.GetPartyUID();
                this_00 = pBVar6.GetPartyByUID(iVar2);
                bVar1 = pBVar7.IsMoveLock();
                if (bVar1)
                {
                    bVar1 = pBVar7.IsCanUseSkill(false, false);
                    if (bVar1)
                    {
                        iVar2 = pBVar7.GetUID();
                        bVar1 = this_00.IsContains_DidActionPawnUIDList(iVar2);
                        if (!(bVar1))
                        {
                            pSVar8 = Stage.Instance;
                            auStack_108 = new();
                            GStack_1b0 = auStack_108;
                            MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE;
                            NMFCICMOPHD = GStack_1b0;
                            pSVar8.ShowAttackRange(true, LEFFDGDJLMK, MNHMJBLHNJF, pBVar7, NMFCICMOPHD);
                            return;
                        }
                    }
                }
                else
                {
                    bVar1 = pBVar7.IsAppliedSpell_NotMove();
                    if (bVar1)
                    {
                        bVar1 = pBVar7.IsCanUseSkill(false, false);
                        if (bVar1)
                        {
                            iVar2 = pBVar7.GetUID();
                            bVar1 = this_00.IsContains_DidActionPawnUIDList(iVar2);
                            if (!(bVar1))
                            {
                                pSVar8 = Stage.Instance;
                                auStack_108 = new();
                                GStack_1b0 = auStack_108;
                                MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_ONLY_NOT_MOVE;
                                NMFCICMOPHD = GStack_1b0;
                                pSVar8.ShowAttackRange(true, LEFFDGDJLMK, MNHMJBLHNJF, pBVar7, NMFCICMOPHD);
                                return;
                            }
                        }
                    }
                }
                pSVar8 = Stage.Instance;
                auStack_108 = new();
                GStack_258 = auStack_108;
                MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_NOT_ANYTHING;
                NMFCICMOPHD = GStack_258;
                pSVar8.ShowAttackRange(true, LEFFDGDJLMK, MNHMJBLHNJF, pBVar7, NMFCICMOPHD);
                return;
            }
        }
        this.DPCAGCLAIDP = EBATTLE_CONTROLLER_SELECT_TYPE.MOVE;
        if ((this.NJOPLFPJECE.LOHAAKJEKDK) != EPARTY_TYPE.USER)
        {
            return;
        }
        pBVar11 = this.NJOPLFPJECE.OLLHKJLKODJ;
        if ((pBVar11.HFHOBOHMKPC) != EControlType.PLAYER)
        {
            return;
        }
        pBVar6 = BattlePartyManager.Instance;
        pBVar7 = pBVar6.GetPawnByUID(this.MJEODAJLKPB, false);
        bVar1 = pBVar7 != null;
        if (!(bVar1))
        {
            return;
        }
        pSVar8 = Stage.Instance;
        pSVar8.HideAttackRange(true);
        pBVar6 = BattlePartyManager.Instance;
        uVar5 = this.NJOPLFPJECE.FAAMEPPGLAJ;
        pBVar6.HideAllAttackGuide(uVar5);
        pBVar6 = BattlePartyManager.Instance;
        pBVar6.ResetTargetMark();
        bVar1 = pBVar7.IsCanAction();
        MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_NOT_ANYTHING;
        if (bVar1)
        {
            MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_MOVE;
        }
        var VVar12 = pBVar7.GetStandTile();
        GVar3 = pBVar7.GetCurrentDirection();
        GVar4 = pBVar7.GetPartyType();
        iVar2 = pBVar7.GetAttackRangeTableID();
        KOMIJCMCGKM = VVar12;
        LEFFDGDJLMK = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM, GVar3, GVar4, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
        pSVar8 = Stage.Instance;
        auStack_108 = new();
        GStack_300 = auStack_108;
        NMFCICMOPHD = GStack_300;
        pSVar8.ShowAttackRange(true, LEFFDGDJLMK, MNHMJBLHNJF, pBVar7, NMFCICMOPHD);
        return;
    }

    public void SelectPawn(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE GVar5;
        int FGGGBHAEMIN;
        BattlePartyManager pBVar6;
        BattlePawn this_00;
        BattlePawn this_01;
        BattlePawn x;
        List<BattlePawn> this_02;
        Pawn pPVar8;
        UI_Battle pUVar9;
        BattleCamera pBVar10;
        BattleParty pBVar13;
        int index;
        Vector2 KPAPICPDMGK;
        Vector2 KOMIJCMCGKM;
        Vector2 KPAPICPDMGK_00;
        BattlePawnSkillStr local_118;

        pBVar6 = BattlePartyManager.Instance;
        this_00 = pBVar6.GetPawnByUID(LAGADCPBHJG, false);
        if ((this.MJEODAJLKPB) == (0))
        {
            GVar5 = this_00.GetPartyType();
            if (((GVar5 == (this.NJOPLFPJECE.LOHAAKJEKDK)) && ((this.HFHOBOHMKPC) != EControlType.NETWORK)))
            {
                HideNotUserPawnInfo();
                pBVar6 = BattlePartyManager.Instance;
                bVar1 = pBVar6.SelectPawn(this.NJOPLFPJECE, LAGADCPBHJG);
                if (!(bVar1))
                {
                    return;
                }
                this.MJEODAJLKPB = LAGADCPBHJG;
                pBVar10 = BattleCamera.Instance;
                var VVar12 = this_00.GetStandTile();
                KPAPICPDMGK = VVar12;
                pBVar10.MoveToTile(KPAPICPDMGK);
                return;
            }
        }
        else
        {
            pBVar6 = BattlePartyManager.Instance;
            this_01 = pBVar6.GetPawnByUID(this.MJEODAJLKPB, false);
            x = this.NJOPLFPJECE.GetSelectPawn();
            bVar1 = x != this_00;
            if (bVar1)
            {
                iVar2 = this_00.GetPartyUID();
                if ((iVar2) == (this.NJOPLFPJECE.FAAMEPPGLAJ))
                {
                    Stage.Instance.HideAttackRange(true);
                    HideNotUserPawnInfo();
                }
            }
            if ((this.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
            {
                iVar2 = this_01.GetCurrentActiveSkillIndex();
                local_118 = this_01.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((local_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.MY_FRIEND_EXCEPT_ME)
                {
                    bVar1 = this_01.IsAvailableActiveSkillTargetForInput(this_00);
                    if (!(bVar1))
                    {
                        return;
                    }
                }
                bVar1 = this_01.IsCanUseSkill(false, false);
                if (bVar1)
                {
                    bVar1 = this_01.IsAvailableActiveSkillTargetForInput(this_00);
                    if (bVar1)
                    {
                        pBVar6 = BattlePartyManager.Instance;
                        pBVar13 = this.NJOPLFPJECE;
                        iVar2 = this.MJEODAJLKPB;
                        if ((this_01) != (null))
                        {
                            iVar3 = this_01.GetCurrentActiveSkillIndex();
                            var local_118_vc = new Vector2(-1, -1);
                            if ((pBVar6) != (null))
                            {
                                pBVar6.NotifyBattleDecideEnd(pBVar13, iVar2, LAGADCPBHJG, iVar3, local_118_vc, (0) < (local_118.mWaitingCoolTime_Origin), false, false);
                                return;
                            }
                        }
                    }
                }
                GVar5 = this_00.GetPartyType();
                if ((this.NJOPLFPJECE) != (null))
                {
                    if (((GVar5 != (this.NJOPLFPJECE.LOHAAKJEKDK)) || this.HFHOBOHMKPC == EControlType.NETWORK))
                    {
                        HideNotUserPawnInfo();
                        this.ShowNotUserPawnInfo(this_00);
                        return;
                    }
                    pBVar6 = BattlePartyManager.Instance;
                    if ((pBVar6) != (null))
                    {
                        bVar1 = pBVar6.SelectPawn(this.NJOPLFPJECE, LAGADCPBHJG);
                        if (!(bVar1))
                        {
                            return;
                        }
                        this.MJEODAJLKPB = LAGADCPBHJG;
                        pBVar10 = BattleCamera.Instance;
                        if ((this_00) != (null))
                        {
                            var VVar12 = this_00.GetStandTile();
                            if ((pBVar10) != (null))
                            {
                                KPAPICPDMGK_00 = VVar12;
                                pBVar10.MoveToTile(KPAPICPDMGK_00);
                                return;
                            }
                        }
                    }
                }
            }
            GVar5 = this_01.GetPartyType();
            OICJEJNOPHB = this_00.GetPartyType();
            GVar4 = BattleUtility.IsFriendOrFoe(GVar5, OICJEJNOPHB);
            if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                var VVar12 = this_01.GetStandTile();
                KDKICOPMFKN = this_01.GetCurrentDirection();
                GVar5 = this_01.GetPartyType();
                FGGGBHAEMIN = this_01.GetAttackRangeTableID();
                KOMIJCMCGKM = VVar12;
                this_02 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM, KDKICOPMFKN, GVar5, FGGGBHAEMIN, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                index = 0;
                while (true)
                {
                    iVar2 = this_02.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    pPVar8 = this_02[index];
                    iVar2 = pPVar8.GetUID();
                    iVar3 = this_00.GetUID();
                    if ((iVar2) == (iVar3))
                    {
                        pPVar8 = this_02[index];
                        iVar2 = pPVar8.GetUID();
                        bVar1 = this_01.CheckProvocation(iVar2);
                        if (bVar1)
                        {
                            if ((this.DPCAGCLAIDP) == (0))
                            {
                                iVar2 = this_01.GetPartyUID();
                                if ((iVar2) == (this.NJOPLFPJECE.FAAMEPPGLAJ))
                                {
                                    if ((this.NJOPLFPJECE.FCFJANJDLCN) != (false))
                                    {
                                        bVar1 = this_01.GetDidMoveForMultiActionModeInCurrentTurn();
                                        if (bVar1)
                                        {
                                            pUVar9 = UI_Battle.Instance;
                                            pUVar9.SetDefaultSkill();
                                        }
                                    }
                                }
                            }
                            else if (this.DPCAGCLAIDP == EBATTLE_CONTROLLER_SELECT_TYPE.MOVE)
                            {
                                pUVar9 = UI_Battle.Instance;
                                pUVar9.SetDefaultSkill();
                                return;
                            }
                            pBVar6 = BattlePartyManager.Instance;
                            iVar2 = this_01.GetPartyUID();
                            pBVar13 = pBVar6.GetPartyByUID(iVar2);
                            bVar1 = this_01.IsMoveLock();
                            if (!(bVar1))
                            {
                                bVar1 = this_01.IsAppliedSpell_NotMove();
                                if (!(bVar1))
                                {
                                    return;
                                }
                            }
                            bVar1 = this_01.IsCanUseSkill(false, false);
                            if (bVar1)
                            {
                                iVar2 = this_01.GetUID();
                                bVar1 = pBVar13.IsContains_DidActionPawnUIDList(iVar2);
                                if (bVar1)
                                {
                                    return;
                                }
                                if ((this_01) != (null))
                                {
                                    iVar2 = this_01.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                                    if ((0) < (iVar2))
                                    {
                                        local_118 = this_01.GetNormalSkill(0, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                                        if ((local_118.mIsPassive) != (false))
                                        {
                                            return;
                                        }
                                    }
                                    pUVar9 = UI_Battle.Instance;
                                    if ((pUVar9) != (null))
                                    {
                                        pUVar9.SetDefaultSkill();
                                        return;
                                    }
                                }
                            }
                            return;
                        }
                        break;
                    }
                    index = (index) + (1);
                }
                GVar5 = this_00.GetPartyType();
                if (GVar5 == (this.NJOPLFPJECE.LOHAAKJEKDK))
                {
                    return;
                }
            }
            else
            {
                GVar5 = this_00.GetPartyType();
                if ((GVar5 == (this.NJOPLFPJECE.LOHAAKJEKDK)) && ((this.HFHOBOHMKPC) != EControlType.NETWORK))
                {
                    pBVar6 = BattlePartyManager.Instance;
                    bVar1 = pBVar6.SelectPawn(this.NJOPLFPJECE, LAGADCPBHJG);
                    if (!(bVar1))
                    {
                        return;
                    }
                    this.MJEODAJLKPB = LAGADCPBHJG;
                    pBVar10 = BattleCamera.Instance;
                    var VVar12 = this_00.GetStandTile();
                    KPAPICPDMGK = VVar12;
                    pBVar10.MoveToTile(KPAPICPDMGK);
                    return;
                }
            }
        }
        HideNotUserPawnInfo();
        this.ShowNotUserPawnInfo(this_00);
        return;
    }

    private void ShowNotUserPawnInfo(BattlePawn AJJEPFPPHON)
    {
        throw new NotImplementedException();
    }

    public void SetPriorityTargetAuto_ByTargetAIOption()
    {
        InputAction pOVar1;

        pOVar1 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
        pOVar1.SetPriorityTargetAuto_ByTargetAIOption();
        return;
    }

    public void SetForceClickTilePosForTutorial(Vector2 ILFONPCPNGD)
    {
        InputAction this_00;

        this_00 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
        this_00.SetForceClickTilePosForTutorial(ILFONPCPNGD);
        return;
    }

    public void NotifyPrepareRound()
    {
        bool uVar1;
        InputAction this_00;

        this.BHFAOMOJMAL = this.HFHOBOHMKPC;
        var local_58 = this.JNOFPEBKJHB.GetEnumerator();
        uVar1 = local_58.MoveNext();
        while (true)
        {
            if (!uVar1)
            {
                return;
            }
            var auVar2 = local_58.Current;
            var local_68 = auVar2;
            this_00 = local_68.Value;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.NotifyPrepareRound();
            uVar1 = local_58.MoveNext();
        }
    }
}