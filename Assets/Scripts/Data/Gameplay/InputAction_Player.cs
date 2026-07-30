using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using static GameDefine;

public class InputAction_Player : InputAction
{
    private PlayerInput AOEIFPNOPBP;
    private BattlePawn MLIFAECFHGK;
    private float PEKFEEHIBNK;
    private bool AHHCNACJKPA;
    private bool JBBKINCOGKF;
    private Vector2 MGKPBEAHFJH;
    private bool HLNLDCGDCEH;
    private Vector2 PKPMKFJKKGE;

    public InputAction_Player(SelectPawn EEJBECMIJMG, SelectTile FKEOMPIALEC, SelectSkill KFLOCGBEAAP, ResetSelectPawn EJHEMOBEMIP, BattleParty CHOMGPMDJAN, BattleController OEDLHPAFDHG)
        : base(EEJBECMIJMG, FKEOMPIALEC, KFLOCGBEAAP, EJHEMOBEMIP, CHOMGPMDJAN, OEDLHPAFDHG)
    {
        PlayerInput this_00;
        Vector2 local_68;
        Vector2 local_58;

        local_58 = new(-1, -1);
        this.MGKPBEAHFJH = local_58;
        local_68 = new(-1, -1);
        this.PKPMKFJKKGE = local_68;
        this_00 = new();
        this.AOEIFPNOPBP = this_00;
        this.Register_PlayerInput();
        return;
    }

    public void OnDestroy()
    {
        PlayerInput obj;

        this.UnRegister_PlayerInput();
        obj = this.AOEIFPNOPBP;
        if ((obj) != (null))
        {
            //Object.Destroy(obj);
            this.AOEIFPNOPBP = null;
        }
        return;
    }

    public void Register_PlayerInput()
    {
        PlayerInput pPVar1;

        pPVar1 = this.AOEIFPNOPBP;
        pPVar1.OnLButtonDownEvent += OnLeftMouseDown;
        pPVar1 = this.AOEIFPNOPBP;
        pPVar1.OnLButtonUpEvent += OnLeftMouseUp;
        pPVar1 = this.AOEIFPNOPBP;
        pPVar1.OnLButtonDragEvent += OnLeftMouseDrag;
        return;
    }

    public void UnRegister_PlayerInput()
    {
        PlayerInput pPVar1;

        pPVar1 = this.AOEIFPNOPBP;
        pPVar1.OnLButtonDownEvent -= OnLeftMouseDown;
        pPVar1 = this.AOEIFPNOPBP;
        pPVar1.OnLButtonUpEvent -= OnLeftMouseUp;
        pPVar1 = this.AOEIFPNOPBP;
        pPVar1.OnLButtonDragEvent -= OnLeftMouseDrag;
        return;
    }

    public void OnLeftMouseDown(Vector3 AOBHAHKJLNJ)
    {
        Vector2 MIMGGCNAINK;
        Vector2 MACPLHLJBKI;
        bool bVar1;
        int uVar2;
        BattlePartyManager pBVar3;
        Camera pCVar4;
        Component this_00;
        BattlePawn pBVar5;
        Stage pSVar6;
        BattlePawn x;
        float fVar7;
        float fVar8;
        Ray RStack_170;
        Ray RStack_150;
        Ray RStack_130;
        Ray RStack_118;
        Vector2 VStack_100;
        RaycastHit RStack_f8;
        RaycastHit RStack_c8;
        Vector2 VStack_98;
        RaycastHit RStack_90;

        fVar8 = AOBHAHKJLNJ.z;
        pBVar3 = BattlePartyManager.Instance;
        bVar1 = pBVar3.GetIsInputOffForTutorial();
        if (bVar1)
        {
            return;
        }
        fVar7 = this.PKPMKFJKKGE.x;
        this.HLNLDCGDCEH = true;
        this.MLIFAECFHGK = null;
        if (((fVar7) < (0.0)) || ((this.PKPMKFJKKGE.y) < (0.0)))
        {
            pCVar4 = Camera.main;
            RStack_118 = pCVar4.ScreenPointToRay(AOBHAHKJLNJ);
            uVar2 = LayerMask.NameToLayer("CHAR");
            RStack_150 = RStack_118;
            bVar1 = Physics.Raycast(RStack_150, out RStack_c8, 100.0f, (1) << ((uVar2) & (0x1f)));
            if (bVar1)
            {
                this_00 = Inlined.FUN_0161eed4(RStack_c8);
                pBVar5 = this_00.GetComponentInParent<BattlePawn>();
                bVar1 = pBVar5 != null;
                if (bVar1)
                {
                    this.MLIFAECFHGK = pBVar5;
                }
            }
            pCVar4 = Camera.main;
            RStack_118 = pCVar4.ScreenPointToRay(AOBHAHKJLNJ);
            uVar2 = LayerMask.NameToLayer("TILE");
            RStack_170 = RStack_118;
            bVar1 = Physics.Raycast(RStack_170, out RStack_f8, 100.0f, (1) << ((uVar2) & (0x1f)));
            if (!(bVar1))
            {
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
            fVar7 = Inlined.FUN_0161eeb4(RStack_f8);
            //FUN_0161eeb4(RStack_f8);
            VStack_100 = new(fVar7, fVar8);
            pSVar6 = Stage.Instance;
            bVar1 = pSVar6.GetIsTouchInTile(VStack_100);
            if (!(bVar1))
            {
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
            pBVar3 = BattlePartyManager.Instance;
            pBVar5 = pBVar3.GetTouchPawn(VStack_100);
            bVar1 = pBVar5 != null;
            if (!(bVar1))
            {
                fVar8 = Mathf.FloorToInt(VStack_100.x);
                fVar7 = Mathf.FloorToInt(VStack_100.y);
                VStack_100.y = fVar7;
                VStack_100.x = fVar8;
                this.MGKPBEAHFJH.x = fVar8;
                this.MGKPBEAHFJH.y = fVar7;
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
        }
        else
        {
            pCVar4 = Camera.main;
            RStack_118 = pCVar4.ScreenPointToRay(AOBHAHKJLNJ);
            uVar2 = LayerMask.NameToLayer("TILE");
            RStack_130 = RStack_118;
            bVar1 = Physics.Raycast(RStack_130, out RStack_90, 100.0f, (1) << ((uVar2) & (0x1f)));
            if (!(bVar1))
            {
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
            fVar7 = Inlined.FUN_0161eeb4(RStack_90);
            //FUN_0161eeb4(RStack_90, 0);
            VStack_98 = new(fVar7, fVar8);
            MACPLHLJBKI = VStack_98;
            MIMGGCNAINK = this.PKPMKFJKKGE;
            bVar1 = BattleUtility.GetIsEqualTile(MIMGGCNAINK, MACPLHLJBKI);
            if (!(bVar1))
            {
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
            pSVar6 = Stage.Instance;
            bVar1 = pSVar6.GetIsTouchInTile(VStack_98);
            if (!(bVar1))
            {
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
            pBVar3 = BattlePartyManager.Instance;
            pBVar5 = pBVar3.GetTouchPawn(VStack_98);
            bVar1 = pBVar5 != null;
            if (!(bVar1))
            {
                fVar8 = Mathf.FloorToInt(VStack_98.x);
                fVar7 = Mathf.FloorToInt(VStack_98.y);
                VStack_98.y = fVar7;
                VStack_98.x = fVar8;
                this.MGKPBEAHFJH.x = fVar8;
                this.MGKPBEAHFJH.y = fVar7;
                fVar8 = Time.time;
                this.PEKFEEHIBNK = fVar8;
                return;
            }
        }
        x = this.MLIFAECFHGK;
        bVar1 = x == null;
        if (bVar1)
        {
            this.MLIFAECFHGK = pBVar5;
        }
        fVar8 = Time.time;
        this.PEKFEEHIBNK = fVar8;
        return;
    }

    public void OnLeftMouseUp(Vector3 AOBHAHKJLNJ)
    {
        Vector2 MACPLHLJBKI;
        bool bVar1;
        int uVar2;
        int iVar3;
        BattlePartyManager pBVar6;
        BattleCamera this_00;
        UPTutorialManager pUVar7;
        Camera pCVar8;
        Stage pSVar9;
        BattlePawn pBVar10;
        Component this_01;
        BattlePawn x;
        SelectPawn pIVar15;
        SelectTile this_03;
        BattlePawn pBVar16;
        float fVar17;
        float fVar18;
        Vector2 VVar19;
        Ray VStack_1a0;
        Ray VStack_180;
        Ray VStack_160;
        Ray RStack_148;
        Vector2 VStack_130;
        RaycastHit RStack_128;
        Vector2 VStack_f8;
        RaycastHit RStack_f0;
        Vector2 VStack_c0;
        RaycastHit RStack_b8;
        Vector2 VStack_88;

        fVar18 = AOBHAHKJLNJ.z;
        pBVar6 = BattlePartyManager.Instance;
        bVar1 = pBVar6.GetIsInputOffForTutorial();
        if (bVar1)
        {
            return;
        }
        if (((this.PAJNMPMGOBP) == (false)) || ((this.HLNLDCGDCEH) == (false)))
        {
            OnLeftMouseUp_LAB_01973630();
            return;
        }
        this_00 = BattleCamera.Instance;
        bVar1 = this_00.GetCurFrameExcuteFlict();
        if (bVar1)
        {
            OnLeftMouseUp_LAB_01973630();
            return;
        }
        if (((0.0f) <= (this.PKPMKFJKKGE.x)) && ((0.0f) <= (this.PKPMKFJKKGE.y)))
        {
            pUVar7 = UPTutorialManager.Instance;
            bVar1 = pUVar7.IsInputTypeForBattle(Enum.InputType.Click);
            if (bVar1)
            {
                pCVar8 = Camera.main;
                RStack_148 = pCVar8.ScreenPointToRay(AOBHAHKJLNJ);
                uVar2 = LayerMask.NameToLayer("TILE");
                VStack_88 = new(-1, -1);
                VStack_160 = RStack_148;
                bVar1 = Physics.Raycast(VStack_160, out RStack_b8, 100.0f, (1) << ((uVar2) & (0x1f)));
                if (bVar1)
                {
                    fVar17 = Inlined.FUN_0161eeb4(RStack_b8);
                    //Inlined_FUN_0161eeb4(RStack_b8);
                    VStack_c0 = new(fVar17, fVar18);
                    MACPLHLJBKI = VStack_c0;
                    VVar19 = this.PKPMKFJKKGE;
                    bVar1 = BattleUtility.GetIsEqualTile(VVar19, MACPLHLJBKI);
                    if (bVar1)
                    {
                        pSVar9 = Stage.Instance;
                        bVar1 = pSVar9.GetIsTouchInTile(VStack_c0);
                        if (bVar1)
                        {
                            pBVar6 = BattlePartyManager.Instance;
                            pBVar10 = pBVar6.GetTouchPawn(VStack_c0);
                            bVar1 = pBVar10 == null;
                            if (bVar1)
                            {
                                fVar18 = Mathf.FloorToInt(VStack_c0.x);
                                VStack_c0.y = Mathf.FloorToInt(VStack_c0.y);
                                VStack_c0.x = fVar18;
                                VStack_88 = VStack_c0;
                            }
                            pBVar16 = this.MLIFAECFHGK;
                            bVar1 = pBVar16 != null;
                            if (bVar1)
                            {
                                pBVar16 = this.MLIFAECFHGK;
                                bVar1 = pBVar10 == pBVar16;
                                if (bVar1)
                                {
                                    pIVar15 = this.PLDPPIGJODA;
                                    iVar3 = this.MLIFAECFHGK.GetUID();
                                    pIVar15.Invoke(iVar3);
                                    pUVar7 = UPTutorialManager.Instance;
                                    pUVar7.CheckToInputForBattle(Enum.InputType.Click);
                                    this.InnerSetForceClickTilePosForTutorial(new(-1, -1));
                                }
                            }
                            else
                            {
                                bVar1 = Equals(this.MGKPBEAHFJH, VStack_88);
                                if (bVar1)
                                {
                                    SoundHelper.Play("se_ui_button_select", 0.0f);
                                    this.NJMGCBOLEBG.Invoke(this.MGKPBEAHFJH);
                                    this.InnerSetForceClickTilePosForTutorial(new(-1, -1));
                                    pUVar7 = UPTutorialManager.Instance;
                                    pUVar7.CheckToInputForBattle(Enum.InputType.Click);
                                }
                            }
                        }
                    }
                }
                OnLeftMouseUp_LAB_01973630();
                return;
            }
        }
        pCVar8 = Camera.main;
        RStack_148 = pCVar8.ScreenPointToRay(AOBHAHKJLNJ);
        uVar2 = LayerMask.NameToLayer("CHAR");
        VStack_180 = RStack_148;
        bVar1 = Physics.Raycast(VStack_180, out RStack_f0, 100.0f, (1) << ((uVar2) & (0x1f)));
        if (bVar1)
        {
            this_01 = Inlined.FUN_0161eed4(RStack_f0);
            x = this_01.GetComponentInParent<BattlePawn>();
            bVar1 = x != null;
            if (bVar1)
            {
                pBVar10 = this.MLIFAECFHGK;
                bVar1 = pBVar10 != null;
                if (bVar1)
                {
                    pBVar10 = this.MLIFAECFHGK;
                    bVar1 = x == pBVar10;
                    if (bVar1)
                    {
                        pIVar15 = this.PLDPPIGJODA;
                        iVar3 = this.MLIFAECFHGK.GetUID();
                        pIVar15.Invoke(iVar3);
                        OnLeftMouseUp_LAB_01973630();
                        return;
                    }
                }
            }
        }
        pCVar8 = Camera.main;
        RStack_148 = pCVar8.ScreenPointToRay(AOBHAHKJLNJ);
        uVar2 = LayerMask.NameToLayer("TILE");
        VStack_f8 = new(-1, -1);
        VStack_1a0 = RStack_148;
        bVar1 = Physics.Raycast(VStack_1a0, out RStack_128, 100.0f, (1) << ((uVar2) & (0x1f)));
        if (bVar1)
        {
            fVar17 = Inlined.FUN_0161eeb4(RStack_128);
            //Inlined_FUN_0161eeb4(RStack_128);
            VStack_130 = new(fVar17, fVar18);
            pSVar9 = Stage.Instance;
            bVar1 = pSVar9.GetIsTouchInTile(VStack_130);
            pBVar10 = null;
            if (bVar1)
            {
                pBVar6 = BattlePartyManager.Instance;
                pBVar10 = pBVar6.GetTouchPawn(VStack_130);
                bVar1 = pBVar10 == null;
                if (bVar1)
                {
                    fVar18 = Mathf.FloorToInt(VStack_130.x);
                    VStack_130.y = Mathf.FloorToInt(VStack_130.y);
                    VStack_130.x = fVar18;
                    VStack_f8 = VStack_130;
                }
            }
            pBVar16 = this.MLIFAECFHGK;
            bVar1 = pBVar16 != null;
            if (bVar1)
            {
                pBVar16 = this.MLIFAECFHGK;
                bVar1 = pBVar10 == pBVar16;
                if (!(bVar1))
                {
                    OnLeftMouseUp_LAB_01973630();
                    return;
                }
                pIVar15 = this.PLDPPIGJODA;
                iVar3 = this.MLIFAECFHGK.GetUID();
                pIVar15.Invoke(iVar3);
                OnLeftMouseUp_LAB_01973630();
                return;
            }
            bVar1 = Equals(this.MGKPBEAHFJH, VStack_f8);
            if (!(bVar1))
            {
                OnLeftMouseUp_LAB_01973630();
                return;
            }
            SoundHelper.Play("se_ui_button_select", 0.0f);
            this_03 = this.NJMGCBOLEBG;
            fVar18 = this.MGKPBEAHFJH.x;
            fVar17 = this.MGKPBEAHFJH.y;
        }
        else
        {
            if (((0.0) <= (this.MGKPBEAHFJH.x)) && ((0.0) <= (this.MGKPBEAHFJH.y)))
            {
                OnLeftMouseUp_LAB_01973630();
                return;
            }
            this_03 = this.NJMGCBOLEBG;
            fVar18 = -1;
            fVar17 = -1;
        }
        VVar19.y = fVar17;
        VVar19.x = fVar18;
        this_03.Invoke(VVar19);
        OnLeftMouseUp_LAB_01973630();
        return;
    }

    public void OnLeftMouseUp_LAB_01973630()
    {
        UI_Battle pUVar11;

        if ((this.AHHCNACJKPA) == (false))
        {
            var iVar3 = this.NJOPLFPJECE.GetMemberCount(false, false);
            if ((0) < (iVar3))
            {
                var IDMNGAEOCBB = 0;
                do
                {
                    var pBVar10 = this.NJOPLFPJECE.GetMemberByIndex(IDMNGAEOCBB, false, false);
                    var pBVar12 = this.NJOPLFPJECE;
                    var iVar5 = pBVar10.GetUID();
                    var bVar1 = pBVar12.IsContains_DidActionPawnUIDList(iVar5);
                    if (bVar1)
                    {
                        pBVar10.SetVisibleEffect_Selectable(false);
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((iVar3) != (IDMNGAEOCBB));
            }
        }
        else
        {
            pUVar11 = UI_Battle.Instance;
            pUVar11.OffTargetMark();
            var pBVar6 = BattlePartyManager.Instance;
            var iVar3 = this.NJOPLFPJECE.GetUID();
            pBVar6.HideAllAttackGuide(iVar3);
            pBVar6 = BattlePartyManager.Instance;
            var this_02 = BattleRule.Instance;
            iVar3 = this_02.GetCurrentTurnPartyUID();
            var pBVar12 = pBVar6.GetPartyByUID(iVar3);
            var GVar4 = pBVar12.GetPartyType();
            if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
            {
                var pBVar10 = pBVar12.GetSelectPawn();
                var bVar1 = pBVar10 != null;
                if (bVar1)
                {
                    pBVar10 = pBVar12.GetSelectPawn();
                    iVar3 = pBVar10.GetCurrentActiveSkillIndex();
                    if ((-(1)) < (iVar3))
                    {
                        pBVar10 = pBVar12.GetSelectPawn();
                        iVar3 = pBVar10.GetUID();
                        pBVar10 = pBVar12.GetSelectPawn();
                        var iVar5 = pBVar10.GetCurrentActiveSkillIndex();
                        pBVar12.CheckAllCoopInfo(iVar3, iVar5);
                    }
                }
            }
        }
        this.AHHCNACJKPA = false;
        this.JBBKINCOGKF = false;
        this.HLNLDCGDCEH = false;
        this.MGKPBEAHFJH.x = -1;
        this.MGKPBEAHFJH.y = -1;
        pUVar11 = UI_Battle.Instance;
        if ((pUVar11) != (null))
        {
            pUVar11.ShowHpText(false);
            return;
        }
    }

    public void OnLeftMouseDrag(Vector3 AOBHAHKJLNJ)
    {
        Color LALMJJDDKLF;
        bool bVar1;
        bool bVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        ECHARACTER_TYPE GVar5;
        GameDefine.EDIRECTION KDKICOPMFKN;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar6;
        BattlePartyManager pBVar7;
        UPTutorialManager this_00;
        BattleRule pBVar8;
        BattleParty pBVar9;
        List<BattlePawn> this_01;
        List<int> this_02;
        List<int> this_03;
        List<BattlePawn> this_04;
        BattlePartyManager this_05;
        UI_Battle pUVar10;
        Stage pSVar11;
        RealTimePvPManager pRVar12;
        BattlePawn pBVar13;
        int iVar14;
        BattlePawn LADICFBOOEI;
        float fVar15;
        Vector2 VVar16;
        Color CStack_80;

        pBVar7 = BattlePartyManager.Instance;
        bVar1 = pBVar7.GetIsInputOffForTutorial();
        if (bVar1)
        {
            return;
        }
        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (((bVar1) && ((0.0f) <= (this.PKPMKFJKKGE.x))) && ((0.0f) <= (this.PKPMKFJKKGE.y)))
        {
            return;
        }
        fVar15 = Time.time;
        if (((0.5) < ((fVar15) - (this.PEKFEEHIBNK))) && ((this.AHHCNACJKPA) == (false)))
        {
            this.AHHCNACJKPA = true;
            pBVar8 = BattleRule.Instance;
            bVar1 = pBVar8.IsDecideState();
            if (bVar1)
            {
                pBVar13 = this.MLIFAECFHGK;
                bVar1 = pBVar13 != null;
                if (bVar1)
                {
                    GVar3 = this.MLIFAECFHGK.GetPartyType();
                    if (GVar3 != (GameDefine.EPARTY_TYPE.ENEMY))
                    {
                        GVar3 = this.MLIFAECFHGK.GetPartyType();
                        if (GVar3 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                        {
                            fVar15 = Time.time;
                            if (((2.0) < ((fVar15) - (this.PEKFEEHIBNK))) && ((this.JBBKINCOGKF) == (false)))
                            {
                                pBVar8 = BattleRule.Instance;
                                bVar1 = pBVar8.IsDecideState();
                                if (bVar1)
                                {
                                    pBVar13 = this.MLIFAECFHGK;
                                    bVar1 = pBVar13 == null;
                                    if (bVar1)
                                    {
                                        this.JBBKINCOGKF = true;
                                        pBVar7 = BattlePartyManager.Instance;
                                        this_05 = BattlePartyManager.Instance;
                                        pBVar9 = this_05.GetUserParty();
                                        iVar4 = pBVar9.GetUID();
                                        pBVar7.ResetSelectPawn(iVar4);
                                        pUVar10 = UI_Battle.Instance;
                                        pUVar10.OffEnemyInfo();
                                        pUVar10 = UI_Battle.Instance;
                                        pUVar10.OffPlayerInfo();
                                        pSVar11 = Stage.Instance;
                                        pSVar11.HideAttackRange(false);
                                        pSVar11 = Stage.Instance;
                                        pSVar11.HideAttackRange(true);
                                        pRVar12 = RealTimePvPManager.Instance;
                                        RVar6 = pRVar12.GetRealTimePvpState();
                                        if ((RVar6) != (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
                                        {
                                            pRVar12 = RealTimePvPManager.Instance;
                                            RVar6 = pRVar12.GetRealTimePvpState();
                                            if ((RVar6) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
                                            {
                                                pBVar7 = BattlePartyManager.Instance;
                                                pBVar7.SetEnemyTotalAttackRangeTile();
                                                pBVar7 = BattlePartyManager.Instance;
                                                pBVar7.ShowEnemyAllAttackRange();
                                            }
                                        }
                                        pUVar10 = UI_Battle.Instance;
                                        pUVar10.ShowHpText(true);
                                    }
                                }
                            }
                            return;
                        }
                    }
                    pBVar7 = BattlePartyManager.Instance;
                    iVar4 = this.NJOPLFPJECE.GetUID();
                    pBVar7.HideAllAttackGuide(iVar4);
                    pBVar7 = BattlePartyManager.Instance;
                    pBVar8 = BattleRule.Instance;
                    iVar4 = pBVar8.GetCurrentTurnPartyUID();
                    pBVar9 = pBVar7.GetPartyByUID(iVar4);
                    GVar3 = pBVar9.GetPartyType();
                    if (GVar3 != (GameDefine.EPARTY_TYPE.USER))
                    {
                        return;
                    }
                    iVar4 = pBVar9.GetActionPoint();
                    if ((iVar4) < (2))
                    {
                        return;
                    }
                    this_01 = new();
                    pBVar7 = BattlePartyManager.Instance;
                    this_02 = pBVar7.GetCurrentRoundFriendAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
                    iVar14 = 0;
                    while (true)
                    {
                        iVar4 = this_02.Count;
                        if ((iVar4) <= (iVar14))
                        {
                            break;
                        }
                        pBVar7 = BattlePartyManager.Instance;
                        iVar4 = this_02[iVar14];
                        pBVar13 = pBVar7.GetPawnByUID(iVar4, false);
                        pBVar7 = BattlePartyManager.Instance;
                        pBVar9 = pBVar7.GetUserParty();
                        this_03 = pBVar9.GetDidActionPawnUIDList();
                        iVar4 = pBVar13.GetUID();
                        bVar1 = this_03.Contains(iVar4);
                        bVar2 = pBVar13.IsCanUseSkill(false, false);
                        if (!bVar1 && bVar2)
                        {
                            bVar1 = pBVar13.IsActiveWaitingCoolSkill();
                            if (!(bVar1))
                            {
                                bVar1 = pBVar13.IsActive_CoopWaitingCoolSkill();
                                if (!(bVar1))
                                {
                                    GVar5 = pBVar13.GetCharacterTypeEnum();
                                    if (GVar5 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                                    {
                                        VVar16 = pBVar13.GetStandTile();
                                        KDKICOPMFKN = pBVar13.GetCurrentDirection();
                                        GVar3 = pBVar13.GetPartyType();
                                        iVar4 = pBVar13.GetAttackRangeTableID();
                                        this_04 = BattleUtility.GetTargetListInRange(VVar16, KDKICOPMFKN, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                                        bVar1 = this_04.Contains(this.MLIFAECFHGK);
                                        if (bVar1)
                                        {
                                            this_01.Add(pBVar13);
                                        }
                                    }
                                }
                            }
                        }
                        iVar14 = (iVar14) + (1);
                    }
                    iVar14 = 0;
                    while (true)
                    {
                        iVar4 = this_01.Count;
                        if ((iVar4) <= (iVar14))
                        {
                            break;
                        }
                        pUVar10 = UI_Battle.Instance;
                        pBVar13 = this_01[iVar14];
                        pUVar10.ShowTargetMark(pBVar13, UI_Battle_Target_Boss.eCOLOR.RED);
                        pBVar7 = BattlePartyManager.Instance;
                        pBVar13 = this_01[iVar14];
                        LADICFBOOEI = this.MLIFAECFHGK;
                        CStack_80 = new(1.0f, 1.0f, 0.0f);
                        LALMJJDDKLF = CStack_80;
                        pBVar7.InnerShowAttackGuide(pBVar13, LADICFBOOEI, LALMJJDDKLF);
                        iVar14 = (iVar14) + (1);
                    }
                }
            }
        }
        fVar15 = Time.time;
        if (((2.0) < ((fVar15) - (this.PEKFEEHIBNK))) && ((this.JBBKINCOGKF) == (false)))
        {
            pBVar8 = BattleRule.Instance;
            bVar1 = pBVar8.IsDecideState();
            if (bVar1)
            {
                pBVar13 = this.MLIFAECFHGK;
                bVar1 = pBVar13 == null;
                if (bVar1)
                {
                    this.JBBKINCOGKF = true;
                    pBVar7 = BattlePartyManager.Instance;
                    this_05 = BattlePartyManager.Instance;
                    pBVar9 = this_05.GetUserParty();
                    iVar4 = pBVar9.GetUID();
                    pBVar7.ResetSelectPawn(iVar4);
                    pUVar10 = UI_Battle.Instance;
                    pUVar10.OffEnemyInfo();
                    pUVar10 = UI_Battle.Instance;
                    pUVar10.OffPlayerInfo();
                    pSVar11 = Stage.Instance;
                    pSVar11.HideAttackRange(false);
                    pSVar11 = Stage.Instance;
                    pSVar11.HideAttackRange(true);
                    pRVar12 = RealTimePvPManager.Instance;
                    RVar6 = pRVar12.GetRealTimePvpState();
                    if ((RVar6) != (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
                    {
                        pRVar12 = RealTimePvPManager.Instance;
                        RVar6 = pRVar12.GetRealTimePvpState();
                        if ((RVar6) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
                        {
                            pBVar7 = BattlePartyManager.Instance;
                            pBVar7.SetEnemyTotalAttackRangeTile();
                            pBVar7 = BattlePartyManager.Instance;
                            pBVar7.ShowEnemyAllAttackRange();
                        }
                    }
                    pUVar10 = UI_Battle.Instance;
                    pUVar10.ShowHpText(true);
                }
            }
        }
        return;
    }

    public override void InnerBeginAction()
    {
        EPARTY_TYPE GVar1;

        GVar1 = this.NJOPLFPJECE.GetPartyType();
        if (GVar1 == (GameDefine.EPARTY_TYPE.USER))
        {
            this.NJOPLFPJECE.ResetAIPriorityMemberPawnUID();
        }
        this.NJOPLFPJECE.ResetAIPriorityTargetPawnUID();
        return;
    }


    public override void InnerEnableInput(bool ODOJNLPPDAK)
    {
        BattleController.EControlType BVar1;
        UI_Battle this_00;

        BVar1 = this.OLLHKJLKODJ.GetControllerType();
        if ((BVar1) != (BattleController.EControlType.PLAYER))
        {
            return;
        }
        this_00 = UI_Battle.Instance;
        this_00.ShowPortraits(true);
        return;
    }


    public override void InnerDisableInput()
    {
        BattleController.EControlType BVar1;
        UI_Battle this_00;

        BVar1 = this.OLLHKJLKODJ.GetControllerType();
        if ((BVar1) == (BattleController.EControlType.PLAYER))
        {
            this_00 = UI_Battle.Instance;
            this_00.ShowPortraits(false);
        }
        this.AOEIFPNOPBP.InnerDisableInput();
        return;
    }


    public override void InnerTickAction()
    {
        if ((this.AOEIFPNOPBP) != (null))
        {
            this.AOEIFPNOPBP.Tick();
            return;
        }
        return;
    }


    public override void InnerSetForceClickTilePosForTutorial(Vector2 ILFONPCPNGD)
    {
        object IPJKHGDPJFJ;
        UPTutorialManager pUVar1;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        string LHHOMOBODPM;

        this.PKPMKFJKKGE = ILFONPCPNGD;
        IPJKHGDPJFJ = Inlined.FUN_031e8cf0(this.PKPMKFJKKGE);
        pUVar1 = UPTutorialManager.Instance;
        IBCMBJBAJOD = Inlined.FUN_01240194(pUVar1.IsRunning);
        pUVar1 = UPTutorialManager.Instance;
        FJIFEIABLFE = Inlined.FUN_01240194(pUVar1.IsInputTypeForBattle(Enum.InputType.Click));
        LHHOMOBODPM = UtilityClass.StrFormat("ì??ë ¥ ê°?ì ? í??ì?¼ì¢?í?? : {0}, í??í? ë¦¬ì?¼ ì¤?ì?¸ê°? : {1}, í?´ë¦­ í??ì??ì?¸ê°? : {2}", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE);
        UtilityClass.DeviceTestLogger(LHHOMOBODPM, string.Empty);
        return;
    }

}