using System;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static GameDefine;
using static InputAction;

public class BattleController
{
    private bool MOEOIJJBKLF;
    private BattleParty NJOPLFPJECE;
    public int MJEODAJLKPB;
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

    public void CreateControlAction()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar3;
        Dictionary<EControlType, InputAction> this_00;
        SelectPawn pIVar4;
        SelectTile pIVar5;
        SelectSkill pIVar6;
        ResetSelectPawn pIVar7;
        BattleController pBVar8;
        InputAction_Player pIVar9;
        InputAction_AI this_01;
        GameInfo pGVar10;
        RealTimePvPManager this_02;
        EControlType iVar11;
        BattleParty pBVar12;

        this_00 = new();
        this.JNOFPEBKJHB = this_00;
        pIVar4 = new(this.SelectPawn);
        pIVar5 = new(this.SelectTile);
        pIVar6 = new(this.SelectSkill);
        pIVar7 = new(this.ResetSelectPawn);
        pBVar12 = this.NJOPLFPJECE;
        pBVar8 = this.GetMyReference();
        pIVar9 = new(pIVar4, pIVar5, pIVar6, pIVar7, pBVar12, pBVar8);
        this.JNOFPEBKJHB.Add(EControlType.PLAYER, pIVar9);
        pIVar4 = new(this.SelectPawn);
        pIVar5 = new(this.SelectTile);
        pIVar6 = new(this.SelectSkill);
        pIVar7 = new(this.ResetSelectPawn);
        pBVar12 = this.NJOPLFPJECE;
        pBVar8 = this.GetMyReference();
        this_01 = new(pIVar4, pIVar5, pIVar6, pIVar7, pBVar12, pBVar8);
        this.JNOFPEBKJHB.Add(EControlType.AI, this_01);
        pIVar4 = new(this.SelectPawn);
        pIVar5 = new(this.SelectTile);
        pIVar6 = new(this.SelectSkill);
        pIVar7 = new(this.ResetSelectPawn);
        pBVar12 = this.NJOPLFPJECE;
        pBVar8 = this.GetMyReference();
        pIVar9 = new(pIVar4, pIVar5, pIVar6, pIVar7, pBVar12, pBVar8);
        this.JNOFPEBKJHB.Add(EControlType.NETWORK, pIVar9);
        switch (this.NJOPLFPJECE.LOHAAKJEKDK)
        {
            case EPARTY_TYPE.USER:
                pGVar10 = GameInfo.Instance;
                bVar1 = pGVar10.IsAutoBattle;
                if (bVar1)
                {
                    iVar11 = EControlType.AI;
                    break;
                }
                iVar11 = EControlType.PLAYER;
                break;
            case EPARTY_TYPE.ENEMY:
            case EPARTY_TYPE.ENEMY_FRIEND:
                var pGVar4 = GameInfo.Instance;
                EControlType uVar6 = EControlType.NONE;
                GVar2 = pGVar4.GetStageType();
                if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    var pRVar5 = RealTimePvPManager.Instance;
                    if (pRVar5.GetMatchingUserDisconnected())
                    {
                        uVar6 = EControlType.AI;
                    }
                    else
                    {
                        uVar6 = EControlType.NETWORK;
                    }
                } 
                else
                {
                    uVar6 = EControlType.AI;
                }
                this.HFHOBOHMKPC = uVar6;
                if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    this_02 = RealTimePvPManager.Instance;
                    RVar3 = this_02.GetRealTimePvpState();
                    if ((RVar3) == (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
                    {
                        bVar1 = EditorGameOption.IsReplayMode;
                        if (!(bVar1))
                        {
                            bVar1 = EditorGameOption.ReplayAI;
                            if (bVar1)
                            {
                                iVar11 = EControlType.AI;
                                this.HFHOBOHMKPC = EControlType.AI;
                            }
                            else
                            {
                                iVar11 = this.HFHOBOHMKPC;
                            }
                            this.BHFAOMOJMAL = iVar11;
                        }
                    }
                    else
                    {
                        bVar1 = EditorGameOption.IsReplayMode;
                        if (!(bVar1))
                        {
                            bVar1 = EditorGameOption.ReplayAI;
                            if (bVar1)
                            {
                                iVar11 = EControlType.AI;
                                this.HFHOBOHMKPC = EControlType.AI;
                            }
                            else
                            {
                                iVar11 = this.HFHOBOHMKPC;
                            }
                            this.BHFAOMOJMAL = iVar11;
                            return;
                        }
                    }
                }
                return;
            case EPARTY_TYPE.USER_FRIEND:
                iVar11 = EControlType.AI;
                break;
            default:
                iVar11 = EControlType.NONE;
                break;
        }
        this.HFHOBOHMKPC = iVar11;
        pGVar10 = GameInfo.Instance;
        GVar2 = pGVar10.GetStageType();
        if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_02 = RealTimePvPManager.Instance;
            RVar3 = this_02.GetRealTimePvpState();
            if ((RVar3) == (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
            {
                bVar1 = EditorGameOption.IsReplayMode;
                if (!(bVar1))
                {
                    bVar1 = EditorGameOption.ReplayAI;
                    if (bVar1)
                    {
                        iVar11 = EControlType.AI;
                        this.HFHOBOHMKPC = EControlType.AI;
                    }
                    else
                    {
                        iVar11 = this.HFHOBOHMKPC;
                    }
                    this.BHFAOMOJMAL = iVar11;
                    return;
                }
            }
        }
        else
        {
            bVar1 = EditorGameOption.IsReplayMode;
            if (!(bVar1))
            {
                bVar1 = EditorGameOption.ReplayAI;
                if (bVar1)
                {
                    iVar11 = EControlType.AI;
                    this.HFHOBOHMKPC = EControlType.AI;
                }
                else
                {
                    iVar11 = this.HFHOBOHMKPC;
                }
                this.BHFAOMOJMAL = iVar11;
                return;
            }
        }
        this.HFHOBOHMKPC = EControlType.NETWORK;
        bVar1 = EditorGameOption.ReplayAI;
        if (bVar1)
        {
            iVar11 = EControlType.AI;
            this.HFHOBOHMKPC = EControlType.AI;
        }
        else
        {
            iVar11 = this.HFHOBOHMKPC;
        }
        this.BHFAOMOJMAL = iVar11;
        return;
    }

    public BattleController GetMyReference()
    {
        BattleController pBVar2;
        WeakReference pWVar3;

        pWVar3 = this.BHPPNFIDFFP;
        if ((pWVar3) != (null))
        {
            pBVar2 = pWVar3.Target as BattleController;
            return pBVar2;
        }
        return null;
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

    public bool SelectSkill(int CGJMPPHBDIJ, bool HNNIELBALEA)
    {
        bool bVar1;
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        bVar1 = this_00.SelectSkill(this.NJOPLFPJECE, this.MJEODAJLKPB, CGJMPPHBDIJ, HNNIELBALEA, false, false);
        return bVar1;
    }

    public void SelectTile(Vector2 ODLFELLHJPK)
    {
        bool bVar2;
        GameDefine.EDIRECTION GVar3;
        EPARTY_TYPE GVar4;
        int iVar5;
        int OPDMOBPPOEK;
        BattlePartyManager pBVar6;
        BattlePawn this_00;
        List<Vector2> pLVar7;
        Stage pSVar8;
        GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO;
        BattleParty NPOJGFKGIFE;
        Vector2 VVar12;
        Vector2 KOMIJCMCGKM;
        BattlePawnSkillStr GStack_128;

        if ((this.MJEODAJLKPB) < (1))
        {
            HideNotUserPawnInfo();
            return;
        }
        pBVar6 = BattlePartyManager.Instance;
        this_00 = pBVar6.GetPawnByUID(this.MJEODAJLKPB, false);
        bVar2 = this_00.IsAppliedSpell_NotAction();
        if (!(bVar2))
        {
            pLVar7 = new();
            if ((this.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
            {
                iVar5 = this_00.GetCurrentActiveSkillIndex();
                GStack_128 = this_00.GetNormalSkill(iVar5, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((this_00) != (null))
                {
                    VVar12 = this_00.GetStandTile();
                    GVar3 = this_00.GetCurrentDirection();
                    GVar4 = this_00.GetPartyType();
                    iVar5 = this_00.GetAttackRangeTableID();
                    if ((GStack_128.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                    {
                        DFJNGGIOHHO = GameDefine.ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE;
                        bVar2 = false;
                    }
                    else
                    {
                        bVar2 = true;
                        GStack_128.mRangeTypeEnum = GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE;
                        DFJNGGIOHHO = GameDefine.ESKILL_TARGET_TYPE.ENEMY;
                    }
                    pLVar7 = BattleUtility.GetAttackRangeTileList(VVar12, GVar3, GVar4, iVar5, bVar2, GStack_128.mRangeTypeEnum, DFJNGGIOHHO, false, true);
                    bVar2 = pLVar7.Contains(ODLFELLHJPK, BaseUtil.comparerVector2);
                    if (bVar2)
                    {
                        pSVar8 = Stage.Instance;
                        iVar5 = pSVar8.GetCurrentMapTile(ODLFELLHJPK);
                        if ((((iVar5) < (1)) && ((GStack_128.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)) && ((this.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.SKILL))
                        {
                            pBVar6 = BattlePartyManager.Instance;
                            NPOJGFKGIFE = this.NJOPLFPJECE;
                            iVar5 = this.MJEODAJLKPB;
                            OPDMOBPPOEK = this_00.GetCurrentActiveSkillIndex();
                            pBVar6.NotifyBattleDecideEnd(NPOJGFKGIFE, iVar5, 0, OPDMOBPPOEK, ODLFELLHJPK, false, false, false);
                        }
                    }
                    else
                    {
                        this.ResetSelectPawn();
                    }
                    return;
                }
            }
            if ((this.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.MOVE)
            {
                VVar12 = this_00.GetStandTile();
                GVar3 = this_00.GetCurrentDirection();
                GVar4 = this_00.GetPartyType();
                iVar5 = this_00.GetAttackRangeTableID();
                KOMIJCMCGKM = VVar12;
                pLVar7 = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM, GVar3, GVar4, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                bVar2 = pLVar7.Contains(ODLFELLHJPK, BaseUtil.comparerVector2);
                if (bVar2)
                {
                    pSVar8 = Stage.Instance;
                    iVar5 = pSVar8.GetCurrentMapTile(ODLFELLHJPK);
                    if ((0) < (iVar5))
                    {
                        return;
                    }
                    if ((this.DPCAGCLAIDP) != EBATTLE_CONTROLLER_SELECT_TYPE.MOVE)
                    {
                        return;
                    }
                    pBVar6 = BattlePartyManager.Instance;
                    if ((pBVar6) != (null))
                    {
                        pBVar6.NotifyMoveDecideEnd(this.NJOPLFPJECE, this.MJEODAJLKPB, ODLFELLHJPK);
                        return;
                    }
                }
            }
        }
        this.ResetSelectPawn();
        return;
    }

    public void ResetSelectPawn()
    {
        BattlePartyManager pAVar1;
        Stage this_00;
        BattlePartyManager this_01;
        BattleCamera this_02;
        UI_Battle this_03;

        pAVar1 = BattlePartyManager.Instance;
        if ((pAVar1.MGCMPNNPOAP) == (this.NJOPLFPJECE.FAAMEPPGLAJ))
        {
            this_00 = Stage.Instance;
            this_00.HideAttackRange(true);
            this.MJEODAJLKPB = 0;
            this_01 = BattlePartyManager.Instance;
            this_01.ResetSelectPawn(this.NJOPLFPJECE.FAAMEPPGLAJ);
            this_02 = BattleCamera.Instance;
            this_02.MoveToDefault();
            this_03 = UI_Battle.Instance;
            this_03.OffTargetMark();
            HideNotUserPawnInfo();
            this.DPCAGCLAIDP = 0;
        }
        return;
    }

    public void ShowNotUserPawnInfo(BattlePawn AJJEPFPPHON)
    {
        GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF;
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar3;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        GameInfo this_00;
        UI_Battle pUVar5;
        bool uVar8;
        List<Vector2> LEFFDGDJLMK;
        Stage this_01;
        GameDefine.ETILE_SHOW_COLOR_TYPE GVar10;
        Vector2 VVar11;
        BattlePawnSkillStr GStack_620;

        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if ((bVar1) && ((this.HFHOBOHMKPC) == EControlType.NETWORK))
        {
            return;
        }
        GVar2 = AJJEPFPPHON.GetPartyType();
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
        {
            pUVar5 = UI_Battle.Instance;
            pUVar5.ShowPlayerInfo(AJJEPFPPHON);
        }
        else
        {
            var GStack_3c0 = AJJEPFPPHON.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
            var auStack_208 = GStack_3c0;
            AppliedSpellStr auStack_578 = new();
            uVar8 = auStack_208.Equals(auStack_578);
            if (!uVar8)
            {
                GVar2 = AJJEPFPPHON.GetPartyType_Origin();
                GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar2);
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    pUVar5 = UI_Battle.Instance;
                    iVar3 = AJJEPFPPHON.GetUID();
                    pUVar5.ShowCharInfo(iVar3);
                    bVar1 = AJJEPFPPHON.GetBigBossShape();
                    if (!(bVar1))
                    {
                        VVar11 = AJJEPFPPHON.GetStandTile();
                        KDKICOPMFKN = AJJEPFPPHON.GetCurrentDirection();
                        GVar2 = AJJEPFPPHON.GetPartyType();
                        iVar3 = AJJEPFPPHON.GetAttackRangeTableID();
                        LEFFDGDJLMK = BattleUtility.GetAttackRangeTileList(VVar11, KDKICOPMFKN, GVar2, iVar3, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
                        GVar2 = AJJEPFPPHON.GetPartyType();
                        GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar2);
                        GVar10 = GameDefine.ETILE_SHOW_COLOR_TYPE.FRIEND_SIDE;
                        if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                        {
                            GVar10 = GameDefine.ETILE_SHOW_COLOR_TYPE.NONE;
                        }
                        MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE;
                        if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                        {
                            MNHMJBLHNJF = GVar10;
                        }
                        this_01 = Stage.Instance;
                        BattlePawnSkillStr GStack_3c0_1 = new();
                        GStack_620 = GStack_3c0_1;
                        this_01.ShowAttackRange(false, LEFFDGDJLMK, MNHMJBLHNJF, null, GStack_620);
                    }
                    return;
                }
            }
            pUVar5 = UI_Battle.Instance;
            pUVar5.ShowEnemyInfo(AJJEPFPPHON);
        }
        bVar1 = AJJEPFPPHON.GetBigBossShape();
        if (!(bVar1))
        {
            VVar11 = AJJEPFPPHON.GetStandTile();
            KDKICOPMFKN = AJJEPFPPHON.GetCurrentDirection();
            GVar2 = AJJEPFPPHON.GetPartyType();
            iVar3 = AJJEPFPPHON.GetAttackRangeTableID();
            LEFFDGDJLMK = BattleUtility.GetAttackRangeTileList(VVar11, KDKICOPMFKN, GVar2, iVar3, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
            GVar2 = AJJEPFPPHON.GetPartyType();
            GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar2);
            GVar10 = GameDefine.ETILE_SHOW_COLOR_TYPE.FRIEND_SIDE;
            if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
            {
                GVar10 = GameDefine.ETILE_SHOW_COLOR_TYPE.NONE;
            }
            MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.FOE_SIDE;
            if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                MNHMJBLHNJF = GVar10;
            }
            this_01 = Stage.Instance;
            BattlePawnSkillStr GStack_3c0 = new();
            GStack_620 = GStack_3c0;
            this_01.ShowAttackRange(false, LEFFDGDJLMK, MNHMJBLHNJF, null, GStack_620);
        }
        return;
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

    public void Tick()
    {
        bool bVar1;
        InputAction pIVar2;

        bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
        if (bVar1)
        {
            pIVar2 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
            pIVar2.TickActionUnConditional();
        }
        if ((this.MOEOIJJBKLF) != (false))
        {
            bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
            if (bVar1)
            {
                pIVar2 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
                pIVar2.TickAction();
                return;
            }
        }
        return;
    }

    public BattleController.EControlType GetControllerType()
    {
        return this.HFHOBOHMKPC;
    }

    public void DisableInput()
    {
        bool bVar1;
        InputAction this_00;

        bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
        if (!(bVar1))
        {
            return;
        }
        this.DPCAGCLAIDP = 0;
        this_00 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
        this_00.DisableInput();
        return;
    }

    public void EnableTurn()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        GameInfo pGVar3;
        RealTimePvPManager this_00;
        InputAction this_01;
        EControlType iVar4;

        pGVar3 = GameInfo.Instance;
        bVar1 = pGVar3.IsAutoBattle;
        iVar4 = this.BHFAOMOJMAL;
        if (bVar1)
        {
            if ((iVar4) != EControlType.AI)
            {
                if ((iVar4) == EControlType.NETWORK)
                {
                    this.MJEODAJLKPB = 0;
                    this.HFHOBOHMKPC = iVar4;
                    this.MOEOIJJBKLF = true;
                    this.OFPKHAJNOEC = true;
                    pGVar3 = GameInfo.Instance;
                    GVar2 = pGVar3.GetStageType();
                    if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                    {
                        this_00 = RealTimePvPManager.Instance;
                        bVar1 = this_00.GetMatchingUserDisconnected();
                        if (bVar1)
                        {
                            if ((this.NJOPLFPJECE.LOHAAKJEKDK) == EPARTY_TYPE.ENEMY_FRIEND)
                            {
                                this.ChangeControlType(BattleController.EControlType.AI);
                            }
                        }
                    }
                    this.DPCAGCLAIDP = 0;
                    bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
                    if (!(bVar1))
                    {
                        return;
                    }
                    this_01 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
                    this_01.BeginAction();
                    return;
                }
                this.HEGHLEEMPPK = true;
            }
            iVar4 = EControlType.AI;
            this.BHFAOMOJMAL = EControlType.AI;
        }
        this.MJEODAJLKPB = 0;
        this.HFHOBOHMKPC = iVar4;
        this.MOEOIJJBKLF = true;
        this.OFPKHAJNOEC = true;
        pGVar3 = GameInfo.Instance;
        GVar2 = pGVar3.GetStageType();
        if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_00 = RealTimePvPManager.Instance;
            bVar1 = this_00.GetMatchingUserDisconnected();
            if (bVar1)
            {
                if ((this.NJOPLFPJECE.LOHAAKJEKDK) == EPARTY_TYPE.ENEMY_FRIEND)
                {
                    this.ChangeControlType(BattleController.EControlType.AI);
                }
            }
        }
        this.DPCAGCLAIDP = 0;
        bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
        if (!(bVar1))
        {
            return;
        }
        this_01 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
        this_01.BeginAction();
        return;
    }

    public void ChangeControlType(BattleController.EControlType EODEHPPLFGM)
    {
        bool bVar1;
        InputAction pOVar2;
        InputAction pIVar3;
        BattleRule this_00;

        var key = this.BHFAOMOJMAL;
        this.BHFAOMOJMAL = EODEHPPLFGM;
        if (((EODEHPPLFGM) == (BattleController.EControlType.AI)) && ((key) != (EControlType.AI)))
        {
            this.HEGHLEEMPPK = true;
            pOVar2 = this.JNOFPEBKJHB[EControlType.AI];
            pOVar2.SetPriorityTargetAuto_ByTargetAIOption();
        }
        if ((this.OFPKHAJNOEC) != (false))
        {
            this.HFHOBOHMKPC = this.BHFAOMOJMAL;
            bVar1 = this.JNOFPEBKJHB.ContainsKey(this.BHFAOMOJMAL);
            if (bVar1)
            {
                pIVar3 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
                pIVar3.BeginAction();
            }
            this_00 = BattleRule.Instance;
            bVar1 = this_00.IsDecideState();
            if (bVar1)
            {
                Flag.IsValidAutoState = true;
                bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
                if (bVar1)
                {
                    pIVar3 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
                    pIVar3.EnableInput((this.HEGHLEEMPPK) != (false));
                }
            }
            bVar1 = this.JNOFPEBKJHB.ContainsKey(key);
            if (bVar1)
            {
                pIVar3 = this.JNOFPEBKJHB[key];
                pIVar3.EndAction();
                return;
            }
        }
        return;
    }

    public void DisableTurn()
    {
        bool bVar1;
        InputAction this_00;
        GameInfo this_01;

        this.MJEODAJLKPB = 0;
        this.MOEOIJJBKLF = false;
        this.DPCAGCLAIDP = 0;
        bVar1 = this.JNOFPEBKJHB.ContainsKey(this.HFHOBOHMKPC);
        if (bVar1)
        {
            this_00 = this.JNOFPEBKJHB[this.HFHOBOHMKPC];
            this_00.EndAction();
        }
        this_01 = GameInfo.Instance;
        bVar1 = this_01.IsAutoBattle;
        if ((bVar1) && ((this.BHFAOMOJMAL) != (EControlType.NETWORK)))
        {
            this.HFHOBOHMKPC = EControlType.AI;
        }
        this.OFPKHAJNOEC = false;
        this.HEGHLEEMPPK = false;
        return;
    }

    public void SetDisActiveAllInput()
    {
        bool uVar1;
        InputAction this_00;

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
            this_00.SetActive(false);
            uVar1 = local_58.MoveNext();
        }
    }
}