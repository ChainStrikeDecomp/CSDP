using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class InputAction_AI : InputAction
{
    private List<int> HEMAONHKENF;
    private int KIFGOIBODND;
    private int NKGIGCLOBCC;
    private PlayerInput AOEIFPNOPBP;
    private bool GNLLHMOEDIN;
    private int NDJPCFEKJKL;
    private List<int> BEOKLGGGAKM;
    private int LNENNGDCOMH;
    private List<Vector2> CNPIMPPMLMG;
    private Vector2 EACFAIMDPIF;
    private Dictionary<int, List<Vector2>> IJKMDDFBNKL;
    private const int ADABPDPGJHD = 99;
    private List<int> LIMCOEJMNKO;
    private List<Vector2> NFPHFNGBNNO;
    private int NJDODOEKPFI;
    private int EOABFILGHGC;
    private int DAPDPPOKKII;
    private Vector2 BNGNNHJJPED;
    private Dictionary<int, List<int>> OJBDBCNOFGB;
    private Dictionary<int, List<Vector2>> CBMGIHBOPDL;

    public InputAction_AI(SelectPawn EEJBECMIJMG, SelectTile FKEOMPIALEC, SelectSkill KFLOCGBEAAP, ResetSelectPawn EJHEMOBEMIP, BattleParty CHOMGPMDJAN, BattleController OEDLHPAFDHG)
        : base(EEJBECMIJMG, FKEOMPIALEC, KFLOCGBEAAP, EJHEMOBEMIP, CHOMGPMDJAN, OEDLHPAFDHG)
    {
        EPARTY_TYPE GVar1;
        List<int> this_00;
        PlayerInput pPVar2;

        this_00 = new();
        this.HEMAONHKENF = this_00;
        this.NKGIGCLOBCC = 0;
        this.Inner_Constructor_Move();
        this.Inner_Constructor_Skill();
        GVar1 = CHOMGPMDJAN.GetPartyType();
        if (GVar1 != (GameDefine.EPARTY_TYPE.USER))
        {
            return;
        }
        pPVar2 = new();
        this.AOEIFPNOPBP = pPVar2;
        pPVar2 = this.AOEIFPNOPBP;
        pPVar2.OnLButtonDownEvent += OnLeftMouseDown;
        pPVar2 = this.AOEIFPNOPBP;
        pPVar2.OnLButtonUpEvent += OnLeftMouseUp;
        pPVar2 = this.AOEIFPNOPBP;
        pPVar2.OnLButtonDragEvent += OnLeftMouseDrag;
        return;
    }

    public void Inner_Constructor_Move()
    {
        List<int> this_00;
        List<Vector2> this_01;
        Dictionary<int, List<Vector2>> this_02;
        Vector2 local_28;

        this_00 = new();
        this.BEOKLGGGAKM = this_00;
        this_01 = new();
        this.CNPIMPPMLMG = this_01;
        this.LNENNGDCOMH = 0;
        local_28 = new(-1, -1);
        this.EACFAIMDPIF = local_28;
        this_02 = new();
        this.IJKMDDFBNKL = this_02;
        return;
    }

    public void Inner_Constructor_Skill()
    {
        List<int> this_00;
        List<Vector2> this_01;
        Dictionary<int, List<int>> this_02;
        Dictionary<int, List<Vector2>> this_03;
        Vector2 local_28;

        this_00 = new();
        this.LIMCOEJMNKO = this_00;
        this_01 = new();
        this.NFPHFNGBNNO = this_01;
        this.NJDODOEKPFI = 0;
        this.EOABFILGHGC = 0;
        this.DAPDPPOKKII = -(1);
        local_28 = new(-1, -1);
        this.BNGNNHJJPED = local_28;
        this_02 = new();
        this.OJBDBCNOFGB = this_02;
        this_03 = new();
        this.CBMGIHBOPDL = this_03;
        return;
    }


    public void OnDestroy()
    {
        bool bVar1;
        PlayerInput pPVar2;

        pPVar2 = this.AOEIFPNOPBP;
        bVar1 = pPVar2 != null;
        pPVar2 = this.AOEIFPNOPBP;
        if (bVar1)
        {
            pPVar2.OnLButtonDownEvent -= OnLeftMouseDown;
            pPVar2 = this.AOEIFPNOPBP;
            pPVar2.OnLButtonUpEvent -= OnLeftMouseUp;
            pPVar2 = this.AOEIFPNOPBP;
            pPVar2.OnLButtonDragEvent -= OnLeftMouseDrag;
        }
        else
        {
            if ((pPVar2) == (null))
            {
                return;
            }
            //UnityEngine.Object.Destroy(pPVar2);
        }
        this.AOEIFPNOPBP = null;
        return;
    }

    public void OnLeftMouseDown(Vector3 AOBHAHKJLNJ)
    {
        bool bVar1;
        int uVar2;
        EBATTLE_RESULT_TYPE GVar3;
        EPARTY_TYPE GVar4;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar5;
        int iVar6;
        BattlePartyManager pBVar7;
        Camera pCVar8;
        Component this_00;
        BattlePawn pBVar9;
        Stage this_01;
        BattleRule this_02;
        GameInfo this_03;
        BattlePawn this_04;
        BattleParty pBVar10;
        float fVar11;
        float fVar12;
        Ray RStack_120;
        Ray RStack_100;
        Ray RStack_e0;
        Vector2 VStack_c8;
        RaycastHit RStack_c0;
        RaycastHit RStack_90;

        fVar12 = AOBHAHKJLNJ.z;
        pBVar7 = BattlePartyManager.Instance;
        bVar1 = pBVar7.GetIsInputOffForTutorial();
        if ((!(bVar1)) && ((this.AOEIFPNOPBP) != (null)))
        {
            pCVar8 = Camera.main;
            RStack_e0 = pCVar8.ScreenPointToRay(AOBHAHKJLNJ);
            uVar2 = LayerMask.NameToLayer("CHAR");
            RStack_100 = RStack_e0;
            bVar1 = Physics.Raycast(RStack_100, out RStack_90, 100.0f, (1) << ((uVar2) & (0x1f)));
            this_04 = null;
            if (bVar1)
            {
                this_00 = Inlined.FUN_0161eed4(RStack_90);
                pBVar9 = this_00.GetComponentInParent<BattlePawn>();
                bVar1 = pBVar9 != null;
                this_04 = null;
                if (bVar1)
                {
                    bVar1 = pBVar9.IsDead();
                    this_04 = null;
                    if (!(bVar1))
                    {
                        this_04 = pBVar9;
                    }
                }
            }
            pCVar8 = Camera.main;
            RStack_e0 = pCVar8.ScreenPointToRay(AOBHAHKJLNJ);
            uVar2 = LayerMask.NameToLayer("TILE");
            RStack_120 = RStack_e0;
            bVar1 = Physics.Raycast(RStack_120, out RStack_c0, 100.0f, (1) << ((uVar2) & (0x1f)));
            if (bVar1)
            {
                fVar11 = Inlined.FUN_0161eeb4(RStack_c0);
                //Inlined_FUN_0161eeb4(RStack_c0);
                VStack_c8 = new(fVar11, fVar12);
                this_01 = Stage.Instance;
                bVar1 = this_01.GetIsTouchInTile(VStack_c8);
                if (bVar1)
                {
                    pBVar7 = BattlePartyManager.Instance;
                    pBVar9 = pBVar7.GetTouchPawn(VStack_c8);
                    bVar1 = pBVar9 != null;
                    if (bVar1)
                    {
                        bVar1 = pBVar9.IsDead();
                        if (!(bVar1))
                        {
                            this_04 = pBVar9;
                        }
                    }
                }
            }
            pBVar7 = BattlePartyManager.Instance;
            bVar1 = pBVar7.GetIsInputOffForTutorial();
            if ((!(bVar1)) && ((this.AOEIFPNOPBP) != (null)))
            {
                this_02 = BattleRule.Instance;
                GVar3 = this_02.GetBattleResultTypeEnum();
                if ((GVar3) == (GameDefine.EBATTLE_RESULT_TYPE.NONE))
                {
                    bVar1 = this_04 == null;
                    if (!(bVar1))
                    {
                        bVar1 = this_04.IsDead();
                        if (!(bVar1))
                        {
                            this_03 = GameInfo.Instance;
                            bVar1 = this_03.IsAutoBattle;
                            if (bVar1)
                            {
                                GVar4 = this.NJOPLFPJECE.GetPartyType();
                                if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
                                {
                                    GVar4 = this.NJOPLFPJECE.GetPartyType();
                                    OICJEJNOPHB = this_04.GetPartyType();
                                    GVar5 = BattleUtility.IsFriendOrFoe(GVar4, OICJEJNOPHB);
                                    if ((GVar5 == (GameDefine.EFRIEND_FOE_TYPE.FOE)) && ((this.GNLLHMOEDIN) != (false)))
                                    {
                                        pBVar10 = this.NJOPLFPJECE;
                                        iVar6 = this_04.GetUID();
                                        pBVar10.SetAIPriorityTargetPawnUID(iVar6, true);
                                    }
                                    GVar4 = this.NJOPLFPJECE.GetPartyType();
                                    if ((GVar4 == (GameDefine.EPARTY_TYPE.USER)) && ((this.GNLLHMOEDIN) != (false)))
                                    {
                                        pBVar10 = this.NJOPLFPJECE;
                                        iVar6 = this_04.GetUID();
                                        pBVar10.SetAIPriorityMemberPawnUID(iVar6);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return;
    }

    public void OnLeftMouseUp(Vector3 AOBHAHKJLNJ)
    {
        return;
    }

    public void OnLeftMouseDrag(Vector3 AOBHAHKJLNJ)
    {
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        this_00.GetIsInputOffForTutorial();
        return;
    }

    public override void InnerEnableInput(bool ODOJNLPPDAK)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameInfo this_00;
        BattleRule this_01;

        if (!(ODOJNLPPDAK))
        {
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsAutoBattle;
            if (!(bVar1))
            {
                this.Inner_EnableInput_Move();
                this.Inner_EnableInput_Skill();
                this.DecideAI();
                return;
            }
            this_01 = BattleRule.Instance;
            bVar1 = this_01.IsFirstUserTurnInCurrentRound();
            if ((!(bVar1)) || ((this.GNLLHMOEDIN) != (false)))
            {
                this.Inner_EnableInput_Move();
                this.Inner_EnableInput_Skill();
                this.DecideAI();
                return;
            }
        }
        GVar2 = this.NJOPLFPJECE.GetPartyType();
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            this.SetPriorityTargetAuto_ByTargetAIOption();
        }
        this.Inner_EnableInput_Move();
        this.Inner_EnableInput_Skill();
        this.DecideAI();
        return;
    }


    public override void InnerDisableInput()
    {
        bool bVar1;
        PlayerInput x;

        this.HEMAONHKENF.Clear();
        this.Inner_DisableInput_Move();
        this.Inner_DisableInput_Skill();
        x = this.AOEIFPNOPBP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.AOEIFPNOPBP.InnerDisableInput();
            return;
        }
        return;
    }


    public override void InnerTickActionUnConditional()
    {
        if ((this.AOEIFPNOPBP) != (null))
        {
            this.AOEIFPNOPBP.Tick();
            return;
        }
        return;
    }


    public override void SetPriorityTargetAuto_ByTargetAIOption()
    {
        int iVar1;
        bool bVar2;
        GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE GVar3;
        int iVar4;
        GameInfo this_00;
        BattlePartyManager pBVar5;
        List<int> pLVar6;
        BattlePawn pBVar7;
        List<BattlePawn> this_01;
        BattleParty this_02;
        int iVar8;
        int index;
        int iVar9;

        this.GNLLHMOEDIN = true;
        this_00 = GameInfo.Instance;
        GVar3 = this_00.GetAICustomizingTargetOptionTypeEnum();
        if ((GVar3) == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.NEXUS))
        {
            pBVar5 = BattlePartyManager.Instance;
            pLVar6 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
            iVar8 = 0;
            do
            {
                iVar4 = pLVar6.Count;
                if ((iVar4) <= (iVar8))
                {
                    pBVar7 = null;
                    return;
                }
                pBVar5 = BattlePartyManager.Instance;
                iVar4 = pLVar6[iVar8];
                pBVar7 = pBVar5.GetPawnByUID(iVar4, false);
                bVar2 = pBVar7.IsNexus();
                iVar8 = (iVar8) + (1);
            } while (!(bVar2));
        }
        else
        {
            if ((GVar3) == (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.GIMMICK))
            {
                pBVar5 = BattlePartyManager.Instance;
                pLVar6 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
                this_01 = new();
                iVar8 = 0;
                while (true)
                {
                    iVar4 = pLVar6.Count;
                    if ((iVar4) <= (iVar8))
                    {
                        break;
                    }
                    pBVar5 = BattlePartyManager.Instance;
                    iVar4 = pLVar6[iVar8];
                    pBVar7 = pBVar5.GetPawnByUID(iVar4, false);
                    bVar2 = pBVar7.GetIsGimmick();
                    if (bVar2)
                    {
                        this_01.Add(pBVar7);
                    }
                    iVar8 = (iVar8) + (1);
                }
                iVar4 = this_01.Count;
                if ((iVar4) < (1))
                {
                    return;
                }
                iVar8 = 0;
                index = -(1);
                iVar9 = 9999999;
                while (true)
                {
                    iVar4 = this_01.Count;
                    if ((iVar4) <= (iVar8))
                    {
                        break;
                    }
                    pBVar7 = this_01[iVar8];
                    iVar4 = pBVar7.GetPartyUID();
                    iVar1 = iVar8;
                    if ((iVar9) <= (iVar4))
                    {
                        iVar4 = iVar9;
                        iVar1 = index;
                    }
                    index = iVar1;
                    iVar8 = (iVar8) + (1);
                    iVar9 = iVar4;
                }
                if ((index) < (0))
                {
                    return;
                }
                this_02 = this.NJOPLFPJECE;
                pBVar7 = this_01[index];
                iVar4 = pBVar7.GetUID();
                if ((this_02) != (null))
                {
                    this_02.SetAIPriorityTargetPawnUID(iVar4, false);
                    return;
                }
                pBVar7 = null;
                return;
            }
            if ((GVar3) != (GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.BOSS))
            {
                return;
            }
            pBVar5 = BattlePartyManager.Instance;
            pLVar6 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
            iVar8 = 0;
            do
            {
                iVar4 = pLVar6.Count;
                if ((iVar4) <= (iVar8))
                {
                    pBVar7 = null;
                    return;
                }
                pBVar5 = BattlePartyManager.Instance;
                iVar4 = pLVar6[iVar8];
                pBVar7 = pBVar5.GetPawnByUID(iVar4, false);
                bVar2 = pBVar7.GetIsBoss();
                iVar8 = (iVar8) + (1);
            } while (!(bVar2));
        }
        bVar2 = pBVar7 != null;
        if (!(bVar2))
        {
            return;
        }
        this_02 = this.NJOPLFPJECE;
        iVar4 = pBVar7.GetUID();
        if ((this_02) != (null))
        {
            this_02.SetAIPriorityTargetPawnUID(iVar4, false);
            return;
        }
        pBVar7 = null;
        return;
    }


    public override void InnerNotifyPrepareRound()
    {
        EPARTY_TYPE GVar2;
        int iVar3;
        TableManager pTVar4;
        GameInfo pGVar5;
        Stage pSVar6;
        StageStr GStack_340;
        StageStr GStack_248;
        RoundTableStr GStack_150;
        StageStr GStack_128;

        GVar2 = this.NJOPLFPJECE.GetPartyType();
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            pTVar4 = TableManager.Instance;
            pGVar5 = GameInfo.Instance;
            GStack_128 = pGVar5.CurrentStage;
            pSVar6 = Stage.Instance;
            iVar3 = pSVar6.CurrentRoundIndex;
            GStack_248 = GStack_128;
            GStack_150 = pTVar4.GetRoundTable(GStack_248, iVar3);
            this.NKGIGCLOBCC = GStack_150.mUserCustomizingAITableID;
        }
        else
        {
            pTVar4 = TableManager.Instance;
            pGVar5 = GameInfo.Instance;
            GStack_128 = pGVar5.CurrentStage;
            pSVar6 = Stage.Instance;
            iVar3 = pSVar6.CurrentRoundIndex;
            GStack_340 = GStack_128;
            GStack_150 = pTVar4.GetRoundTable(GStack_340, iVar3);
            this.KIFGOIBODND = GStack_150.mAITableID_EnemyParty;
        }
        this.GNLLHMOEDIN = false;
        return;
    }

    public void Inner_EnableInput_Move()
    {
        Dictionary<int, List<Vector2>> this_00;
        Vector2 VStack_28;

        this.BEOKLGGGAKM.Clear();
        this.CNPIMPPMLMG.Clear();
        this.LNENNGDCOMH = 0;
        VStack_28 = new(-1.0f, -1.0f);
        this_00 = this.IJKMDDFBNKL;
        this.EACFAIMDPIF.x = VStack_28.x;
        this.EACFAIMDPIF.y = VStack_28.y;
        this_00.Clear();
        return;
    }

    public void Inner_EnableInput_Skill()
    {
        bool uVar1;
        List<int> this_00;
        List<Vector2> this_01;
        Dictionary<int, List<int>> this_02;
        Vector2 VStack_48;

        this.LIMCOEJMNKO.Clear();
        this.NFPHFNGBNNO.Clear();
        this.NJDODOEKPFI = 0;
        this.EOABFILGHGC = 0;
        this.DAPDPPOKKII = -(1);
        VStack_48 = new(-1, -1);
        this_02 = this.OJBDBCNOFGB;
        this.BNGNNHJJPED.x = VStack_48.x;
        this.BNGNNHJJPED.y = VStack_48.y;
        var auStack_78 = this_02.GetEnumerator();
        uVar1 = auStack_78.MoveNext();
        while (uVar1)
        {
            var auVar2 = auStack_78.Current;
            var auStack_b0 = auVar2;
            this_00 = auStack_b0.Value;
            this_00.Clear();
            uVar1 = auStack_78.MoveNext();
        }
        this.OJBDBCNOFGB.Clear();
        var auStack_a0 = this.CBMGIHBOPDL.GetEnumerator();
        uVar1 = auStack_a0.MoveNext();
        while (uVar1)
        {
            var auVar2 = auStack_a0.Current;
            var auStack_c0 = auVar2;
            this_01 = auStack_c0.Value;
            this_01.Clear();
            uVar1 = auStack_a0.MoveNext();
        }
        this.CBMGIHBOPDL.Clear();
        return;
    }

    public void DecideAI()
    {
        bool bVar1;
        int iVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        BattleRule pBVar5;
        List<int> pLVar6;
        TableManager pTVar7;
        List<AITable_SituationStr> this_00;
        object[] args;
        string message;
        int index;
        AITable_SituationStr GVar12;
        AITable_SituationStr GVar13;

        bVar1 = this.InnerCheckNotHaveSkillGimmick();
        if (bVar1)
        {
            pBVar5 = BattleRule.Instance;
            iVar2 = this.NJOPLFPJECE.GetUID();
            pBVar5.NotifyTurnEnd(iVar2);
            return;
        }
        pLVar6 = this.NJOPLFPJECE.GetCanActionMemberList();
        this.HEMAONHKENF = pLVar6;
        bVar1 = this.InnerCheckExistActionMember_SkillPattern();
        if (!(bVar1))
        {
            this.RemoveWaitingCoolSkillMember();
            iVar2 = this.NJOPLFPJECE.GetActionPoint();
            if ((3) < (iVar2))
            {
                iVar2 = 4;
            }
            GVar3 = this.NJOPLFPJECE.GetPartyType();
            if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
            {
                pTVar7 = TableManager.Instance;
                iVar4 = pTVar7.GetAITableIDByAICustomizeOption(this.NKGIGCLOBCC, GameDefine.EAI_CUSTOMIZE_TARGET_OPTION_TYPE.DEFAULT);
                if ((0) < (iVar4))
                {
                    this.KIFGOIBODND = iVar4;
                }
            }
            pTVar7 = TableManager.Instance;
            this_00 = pTVar7.GetAiSituationInfoList(this.KIFGOIBODND, iVar2);
            index = 0;
            while (true)
            {
                iVar4 = this_00.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                GVar12 = this_00[index];
                GVar13 = this_00[index];
                bVar1 = this.IsSituation(GVar12.mSituationTypeEnum1, GVar13.mSituationTypeEnum2);
                if (bVar1)
                {
                    bVar1 = EditorGameOption.IsShowLog;
                    if (bVar1)
                    {
                        args = new object[7];
                        args[0] = this.KIFGOIBODND;
                        args[1] = iVar2;
                        GVar12 = this_00[index];
                        args[2] = (int)GVar12.mSituationTypeEnum1;
                        GVar12 = this_00[index];
                        args[3] = (int)GVar12.mSituationTypeEnum2;
                        GVar12 = this_00[index];
                        args[4] = GVar12.mSituationTypeEnum1;
                        GVar12 = this_00[index];
                        args[5] = GVar12.mSituationTypeEnum2;
                        GVar3 = this.NJOPLFPJECE.GetPartyType();
                        args[6] = GVar3;
                        message = string.Format("({6})({0}/{1}/{2}/{3}) ì??ì¸?ì??ì?´ì?? í?µê³¼. AI Action ì??ë??({4},  {5})", args);
                        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_AI, 0, null);
                    }
                    this.NJOPLFPJECE.GetActionPoint();
                    iVar4 = this.DoSituation(iVar2, index);
                    if ((0) < (iVar4))
                    {
                        return;
                    }
                }
                index = (index) + (1);
            }
            LogClass.DebugLog("AIê°? ì??ë¬´ê²?ë?? í? ì?? ì??ì?´ í?´ì?´ ë??ë?¨", LogClass.EDEBUG_CATEGORY.DEBUG_AI, 0, null);
            pBVar5 = BattleRule.Instance;
            iVar2 = this.NJOPLFPJECE.GetUID();
            pBVar5.NotifyTurnEnd(iVar2);
        }
        return;
    }

    public void Inner_DisableInput_Move()
    {
        Dictionary<int, List<Vector2>> this_00;
        Vector2 VStack_28;

        this.BEOKLGGGAKM.Clear();
        this.CNPIMPPMLMG.Clear();
        this.LNENNGDCOMH = 0;
        VStack_28 = new(-1, -1);
        this_00 = this.IJKMDDFBNKL;
        this.EACFAIMDPIF = VStack_28;
        this_00.Clear();
        return;
    }

    public void Inner_DisableInput_Skill()
    {
        bool uVar1;
        List<int> this_00;
        List<Vector2> this_01;
        Dictionary<int, List<int>> this_02;
        Vector2 VStack_48;

        this.LIMCOEJMNKO.Clear();
        this.NFPHFNGBNNO.Clear();
        this.NJDODOEKPFI = 0;
        this.EOABFILGHGC = 0;
        this.DAPDPPOKKII = -(1);
        VStack_48 = new(-1, -1);
        this_02 = this.OJBDBCNOFGB;
        this.BNGNNHJJPED = VStack_48;
        var auStack_78 = this_02.GetEnumerator();
        uVar1 = auStack_78.MoveNext();
        while (uVar1)
        {
            var auVar2 = auStack_78.Current;
            var auStack_b0 = auVar2;
            this_00 = auStack_b0.Value;
            this_00.Clear();
            uVar1 = auStack_78.MoveNext();
        }
        this.OJBDBCNOFGB.Clear();
        var auStack_a0 = this.CBMGIHBOPDL.GetEnumerator();
        uVar1 = auStack_a0.MoveNext();
        while (uVar1)
        {
            var auVar2 = auStack_a0.Current;
            var auStack_c0 = auVar2;
            this_01 = auStack_c0.Value;
            this_01.Clear();
            uVar1 = auStack_a0.MoveNext();
        }
        this.CBMGIHBOPDL.Clear();
        return;
    }

    public bool InnerCheckNotHaveSkillGimmick()
    {
        bool bVar1;
        int iVar2;
        BattlePawn this_00;
        iVar2 = this.NJOPLFPJECE.GetMemberCount(true, true);
        if ((iVar2) == (1))
        {
            this_00 = this.NJOPLFPJECE.GetMemberByIndex(0, true, true);
            bVar1 = this_00.GetIsGimmick();
            if (bVar1)
            {
                iVar2 = this_00.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((iVar2) < (1))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool InnerCheckExistActionMember_SkillPattern()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION GVar3;
        EPARTY_TYPE GVar4;
        ECHARACTER_TYPE GVar5;
        int LAGADCPBHJG;
        int uVar6;
        BattlePartyManager pBVar7;
        BattlePawn this_00;
        List<BattlePawn> this_01;
        List<BattlePawn> this_02;
        List<BattlePawn> this_03;
        BattlePawn pBVar8;
        BattlePawn pDVar9;
        List<int> this_04;
        Pawn pPVar10;
        List<Vector2> this_05;
        List<Vector2> this_06;
        Stage this_07;
        ReplayManager this_08;
        TCPRealTimePVPData_SetNextCurrentSkillPatternIndex this_09;
        BattleParty pBVar12;
        int iVar13;
        BattleController pBVar14;
        int iVar15;
        Vector2 VVar16;
        BattlePawnSkillStr GStack_118;

        iVar13 = 0;
        do
        {
            iVar2 = this.HEMAONHKENF.Count;
            if ((iVar2) <= (iVar13))
            {
                this_00 = null;
                iVar13 = -(1);
                goto LAB_0188ab9c;
            }
            pBVar7 = BattlePartyManager.Instance;
            iVar2 = this.HEMAONHKENF[iVar13];
            this_00 = pBVar7.GetPawnByUID(iVar2, false);
            bVar1 = this_00.IsExistSkillPattern();
            iVar13 = (iVar13) + (1);
        } while (!(bVar1));
        iVar2 = this_00.GetCurrentSkillPattern();
        iVar13 = (iVar2) + (-(1));
    LAB_0188ab9c:
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_118 = this_00.GetNormalSkill(iVar13, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            VVar16 = this_00.GetStandTile();
            GVar3 = this_00.GetCurrentDirection();
            GVar4 = this_00.GetPartyType();
            iVar2 = this_00.GetAttackRangeTableID();
            this_01 = BattleUtility.GetTargetListInRange(VVar16, GVar3, GVar4, iVar2, false, GameDefine.ESKILL_RANGE_TYPE.ALL, GStack_118.mTargetTypeEnum);
            this_02 = new();
            iVar15 = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (iVar15))
                {
                    break;
                }
                pBVar7 = BattlePartyManager.Instance;
                pPVar10 = this_01[iVar15];
                iVar2 = pPVar10.GetUID();
                pBVar8 = pBVar7.GetPawnByUID(iVar2, false);
                bVar1 = pBVar8.IsDead();
                if (!(bVar1))
                {
                    pDVar9 = this_01[iVar15];
                    bVar1 = this_02.Contains(pDVar9);
                    if (!(bVar1))
                    {
                        pDVar9 = this_01[iVar15];
                        this_02.Add(pDVar9);
                    }
                }
                iVar15 = (iVar15) + (1);
            }
            this_03 = new();
            iVar15 = 0;
            while (true)
            {
                iVar2 = this_02.Count;
                if ((iVar2) <= (iVar15))
                {
                    break;
                }
                pBVar8 = this_02[iVar15];
                GVar5 = pBVar8.GetCharacterTypeEnum();
                if (GVar5 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                {
                    pDVar9 = this_02[iVar15];
                    this_03.Add(pDVar9);
                }
                iVar15 = (iVar15) + (1);
            }
            iVar15 = 0;
            while (true)
            {
                iVar2 = this_03.Count;
                if ((iVar2) <= (iVar15))
                {
                    break;
                }
                pDVar9 = this_03[iVar15];
                bVar1 = this_02.Contains(pDVar9);
                if (bVar1)
                {
                    pDVar9 = this_03[iVar15];
                    this_02.Remove(pDVar9);
                }
                iVar15 = (iVar15) + (1);
            }
            if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
            {
                pBVar14 = this.OLLHKJLKODJ;
                iVar2 = this_00.GetUID();
                pBVar14.SelectPawn(iVar2);
                bVar1 = this.OLLHKJLKODJ.SelectSkill(iVar13, false);
                if (!(bVar1))
                {
                    return false;
                }
                VVar16 = this_00.GetStandTile();
                GVar3 = this_00.GetCurrentDirection();
                GVar4 = this_00.GetPartyType();
                iVar2 = this_00.GetAttackRangeTableID();
                this_05 = BattleUtility.GetAttackRangeTileList(VVar16, GVar3, GVar4, iVar2, false, GStack_118.mRangeTypeEnum, GameDefine.ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE, false, true);
                this_06 = new();
                iVar13 = 0;
                while (true)
                {
                    iVar2 = this_05.Count;
                    if ((iVar2) <= (iVar13))
                    {
                        break;
                    }
                    this_07 = Stage.Instance;
                    VVar16 = this_05[iVar13];
                    iVar2 = this_07.GetCurrentMapTile(VVar16);
                    if ((iVar2) < (1))
                    {
                        VVar16 = this_05[iVar13];
                        this_06.Add(VVar16);
                    }
                    iVar13 = (iVar13) + (1);
                }
                uVar6 = this_06.Count;
                iVar2 = Random_BaseInt(0, uVar6);
                pBVar12 = this.NJOPLFPJECE;
                VVar16 = this_06[iVar2];
                pBVar12.SelectTileToController(VVar16);
            }
            else
            {
                iVar2 = this_02.Count;
                if ((iVar2) < (1))
                {
                    return false;
                }
                this_04 = new();
                iVar15 = 0;
                while (true)
                {
                    iVar2 = this_02.Count;
                    if ((iVar2) <= (iVar15))
                    {
                        break;
                    }
                    pPVar10 = this_02[iVar15];
                    iVar2 = pPVar10.GetUID();
                    this_04.Add(iVar2);
                    iVar15 = (iVar15) + (1);
                }
                uVar6 = this_02.Count;
                iVar2 = Random_BaseInt(0, uVar6);
                pBVar14 = this.OLLHKJLKODJ;
                LAGADCPBHJG = this_00.GetUID();
                pBVar14.SelectPawn(LAGADCPBHJG);
                bVar1 = this.OLLHKJLKODJ.SelectSkill(iVar13, false);
                if (!(bVar1))
                {
                    return false;
                }
                pBVar12 = this.NJOPLFPJECE;
                iVar2 = this_04[iVar2];
                pBVar12.SelectPawnToController(iVar2, false);
            }
            this_00.SetNextCurrentSkillPatternIndex();
            this_08 = ReplayManager.Instance;
            iVar2 = this_00.GetUID();
            this_09 = new(iVar2);
            this_08.AddReplayBuffer(this_09);
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void RemoveWaitingCoolSkillMember()
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        int iVar3;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        int iVar4;
        List<int> this_03;

        this_00 = new();
        iVar4 = 0;
        do
        {
            iVar3 = this.HEMAONHKENF.Count;
            if ((iVar3) <= (iVar4))
            {
                iVar4 = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (iVar4))
                    {
                        return;
                    }
                    this_03 = this.HEMAONHKENF;
                    iVar3 = this_00[iVar4];
                    if ((this_03) == (null))
                    {
                        break;
                    }
                    this_03.Remove(iVar3);
                    iVar4 = (iVar4) + (1);
                }
            }
            this_01 = BattlePartyManager.Instance;
            iVar3 = this.HEMAONHKENF[iVar4];
            this_02 = this_01.GetPawnByUID(iVar3, false);
            bVar1 = this_02.IsActiveWaitingCoolSkill();
            if (bVar1)
            {
                iVar3 = this.NJOPLFPJECE.GetActionPoint();
                if ((iVar3) != (1))
                {
                    GVar2 = this.NJOPLFPJECE.GetPartyType();
                    if (GVar2 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                    {
                        GVar2 = this.NJOPLFPJECE.GetPartyType();
                        if (GVar2 != (GameDefine.EPARTY_TYPE.USER_FRIEND))
                        {
                            iVar4 = (iVar4) + (1);
                            continue;
                        }
                    }
                }
                iVar3 = this_02.GetUID();
                bVar1 = this_00.Contains(iVar3);
                if (!(bVar1))
                {
                    iVar3 = this_02.GetUID();
                    this_00.Add(iVar3);
                }
            }
            else
            {
                bVar1 = this_02.IsActive_CoopWaitingCoolSkill();
                if (bVar1)
                {
                    iVar3 = this.NJOPLFPJECE.GetActionPoint();
                    if ((iVar3) != (1))
                    {
                        GVar2 = this.NJOPLFPJECE.GetPartyType();
                        if (GVar2 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                        {
                            GVar2 = this.NJOPLFPJECE.GetPartyType();
                            if (GVar2 != (GameDefine.EPARTY_TYPE.USER_FRIEND))
                            {
                                iVar4 = (iVar4) + (1);
                                continue;
                            }
                        }
                    }
                    iVar3 = this_02.GetUID();
                    bVar1 = this_00.Contains(iVar3);
                    if (!(bVar1))
                    {
                        iVar3 = this_02.GetUID();
                        this_00.Add(iVar3);
                    }
                }
            }
            iVar4 = (iVar4) + (1);
        } while (true);
    }

    public bool IsSituation(EAI_SITUATION_TYPE PGJONIPOGLN, EAI_SITUATION_TYPE LMOPGBLAACF)
    {
        bool bVar1;
        bool bVar2;
        bool bVar3;

        switch (PGJONIPOGLN)
        {
            case GameDefine.EAI_SITUATION_TYPE.CAN_COOP:
                bVar1 = this.IsSituation_Coop();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CURRENT_HP_50_LESS_IN_ALL_FRIEND:
                bVar1 = this.IsSituation_LowHPMember();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CAN_ATTACK_MEMBER:
                bVar1 = this.IsSituation_CanAttack();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CAN_NOT_ATTACK_MEMBER:
                bVar1 = this.IsSituation_CanNotAttack();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ALL_MEMBER_GIMMICK:
                bVar1 = this.IsSituation_Gimmick();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CURRENT_HP_50_OVER_IN_MEMBER:
                bVar1 = this.IsSituation_AllMemberEnoughHP();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ONLY_ONE_MEMBER_REMAIN:
                bVar1 = this.IsSituation_OnlyOneRemain();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ONLY_ONE_BOSS_REMAIN:
                bVar1 = this.IsSituation_OnlyBossRemain();
                break;
            case GameDefine.EAI_SITUATION_TYPE.NO_ENEMY_TARGET_EXIST:
                bVar1 = this.IsSituation_NoExistEnemyTarget();
                break;
            case GameDefine.EAI_SITUATION_TYPE.BOSS_WAITING_COOL_SKILL_COOLTIME_ZERO:
                bVar1 = this.IsSituation_BossWaitingCoolSkillCoolTimeZero();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ENEMY_EXIST_IN_BOSS_ATTACKRANGE:
                bVar1 = this.IsSituation_EnemyExistInBossAttackRange();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ENEMY_NOT_EXIST_IN_BOSS_ATTACKRANGE:
                bVar1 = this.IsSituation_EnemyNotExistInBossAttackRange();
                break;
            case GameDefine.EAI_SITUATION_TYPE.FIRST_TURN_IN_CURRENT_ROUND:
                bVar1 = this.NJOPLFPJECE.IsFirstTurn();
                break;
            default:
                bVar1 = false;
                break;
        }

        switch (LMOPGBLAACF)
        {
            case GameDefine.EAI_SITUATION_TYPE.CAN_COOP:
                bVar2 = this.IsSituation_Coop();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CURRENT_HP_50_LESS_IN_ALL_FRIEND:
                bVar2 = this.IsSituation_LowHPMember();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CAN_ATTACK_MEMBER:
                bVar2 = this.IsSituation_CanAttack();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CAN_NOT_ATTACK_MEMBER:
                bVar2 = this.IsSituation_CanNotAttack();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ALL_MEMBER_GIMMICK:
                bVar2 = this.IsSituation_Gimmick();
                break;
            case GameDefine.EAI_SITUATION_TYPE.CURRENT_HP_50_OVER_IN_MEMBER:
                bVar2 = this.IsSituation_AllMemberEnoughHP();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ONLY_ONE_MEMBER_REMAIN:
                bVar2 = this.IsSituation_OnlyOneRemain();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ONLY_ONE_BOSS_REMAIN:
                bVar2 = this.IsSituation_OnlyBossRemain();
                break;
            case GameDefine.EAI_SITUATION_TYPE.NO_ENEMY_TARGET_EXIST:
                bVar2 = this.IsSituation_NoExistEnemyTarget();
                break;
            case GameDefine.EAI_SITUATION_TYPE.BOSS_WAITING_COOL_SKILL_COOLTIME_ZERO:
                bVar2 = this.IsSituation_BossWaitingCoolSkillCoolTimeZero();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ENEMY_EXIST_IN_BOSS_ATTACKRANGE:
                bVar2 = this.IsSituation_EnemyExistInBossAttackRange();
                break;
            case GameDefine.EAI_SITUATION_TYPE.ENEMY_NOT_EXIST_IN_BOSS_ATTACKRANGE:
                bVar2 = this.IsSituation_EnemyNotExistInBossAttackRange();
                break;
            case GameDefine.EAI_SITUATION_TYPE.FIRST_TURN_IN_CURRENT_ROUND:
                bVar2 = this.NJOPLFPJECE.IsFirstTurn();
                break;
            default:
                bVar3 = false;
                return bVar1 && !bVar3;
        }
        if ((bVar2) == (false))
        {
            bVar3 = true;
        }
        else
        {
            bVar3 = false;
        }
        return bVar1 && !bVar3;
    }

    public int DoSituation(int GBMCLPBKJOK, int DGGFHKINIEN)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        TableManager this_00;
        List<int> this_01;
        string pSVar6;
        object[] args;
        string ppSVar9;
        int index;
        string pSVar10;
        int iStack_68;
        int iStack_64;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetAIActionIDList(this.KIFGOIBODND, GBMCLPBKJOK, DGGFHKINIEN);
        iVar2 = this_01.Count;
        if ((iVar2) < (1))
        {
            iVar2 = 0;
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (index))
                {
                    return 0;
                }
                iVar2 = this_01[index];
                bVar1 = this.DoOneAction(iVar2);
                if (bVar1)
                {
                    break;
                }
                index = (index) + (1);
            }
            bVar1 = EditorGameOption.IsShowLog;
            if (bVar1)
            {
                iVar2 = this_01[index];
                iVar3 = Mathf.FloorToInt((iVar2) * (0.0001f));
                pSVar10 = null;
                if (iVar2 != 999 && iVar2 != 1000)
                {
                    if (((iVar3) == (7)) || ((iVar3) == (1)))
                    {
                        iStack_64 = this.EOABFILGHGC;
                        iStack_68 = this.DAPDPPOKKII;
                        pSVar10 = string.Format("PawnUID = {0}, SkillIndex = {1}", iStack_64, iStack_68);
                    }
                    else
                    {
                        pSVar10 = null;
                    }
                }
                pSVar6 = Helper.GetAIActionLog(iVar2, "({0})");
                bVar1 = string.IsNullOrEmpty(pSVar10);
                if (bVar1)
                {
                    args = new object[4];
                    iStack_64 = iVar2;
                    args[0] = iStack_64;
                    args[1] = pSVar6;
                    iStack_68 = GBMCLPBKJOK;
                    args[2] = iStack_68;
                    GVar4 = this.NJOPLFPJECE.GetPartyType();
                    args[3] = GVar4;
                    ppSVar9 = "AI í??ë?? ì?¤í?? : {0}{1},  RemainAP = {2},  {3}";
                }
                else
                {
                    args = new object[5];
                    iStack_64 = iVar2;
                    args[0] = iStack_64;
                    args[1] = pSVar6;
                    iStack_68 = GBMCLPBKJOK;
                    args[2] = iStack_68;
                    GVar4 = this.NJOPLFPJECE.GetPartyType();
                    args[3] = GVar4;
                    args[4] = pSVar10;
                    ppSVar9 = "AI í??ë?? ì?¤í?? : {0}{1},  RemainAP = {2},  {3},  {4}";
                }
                pSVar10 = string.Format(ppSVar9, args);
                LogClass.DebugLog(pSVar10, LogClass.EDEBUG_CATEGORY.DEBUG_AI, 0, null);
            }
            iVar2 = this_01[index];
        }
        return iVar2;
    }

    public int Random_BaseInt(int KPAAPOHHKEJ, int ONPGFEFNHOP)
    {
        bool GJADKECKGFA;
        int iVar1;
        RandomClass this_00;

        GJADKECKGFA = EditorGameOption.ReplayAI;
        this_00 = RandomClass.Instance;
        iVar1 = this_00.Random_BaseInt(KPAAPOHHKEJ, ONPGFEFNHOP, GJADKECKGFA);
        return iVar1;
    }

    public bool DoOneAction(int POALDBGOGKE)
    {
        bool bVar1;
        int iVar2;
        int iVar3;

        iVar2 = Mathf.FloorToInt((POALDBGOGKE) * (0.0001f));
        iVar3 = this.InnerCheckWaitingCoolSkillAndActionPointBoss(POALDBGOGKE);
        this.NDJPCFEKJKL = iVar3;
        if ((POALDBGOGKE) == (1000))
        {
            bVar1 = this.InnerCheckExistActionMember_WaitingCool();
            return bVar1;
        }
        if ((POALDBGOGKE) == (999))
        {
            this.DoAction_TurnEnd();
            bVar1 = true;
        }
        else
        {
            iVar3 = this.NJOPLFPJECE.GetMemberCount(false, false);
            if ((iVar3) < (2))
            {
                this.NDJPCFEKJKL = 0;
            }
            if ((iVar2) < (3))
            {
                if ((iVar2) == (1))
                {
                    bVar1 = this.DoAction_Skill(POALDBGOGKE);
                    return bVar1;
                }
                if ((iVar2) == (2))
                {
                    bVar1 = this.DoAction_Move(POALDBGOGKE);
                    return bVar1;
                }
            }
            else
            {
                if ((iVar2) == (8))
                {
                    bVar1 = this.DoAction_Move(POALDBGOGKE);
                    return bVar1;
                }
                if ((iVar2) == (7))
                {
                    bVar1 = this.DoAction_Skill(POALDBGOGKE);
                    return bVar1;
                }
            }
            bVar1 = false;
        }
        return bVar1;
    }

    public bool IsSituation_AllMemberEnoughHP()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        BattlePawn this_00;
        BattlePawnStatus pBVar5;
        int IDMNGAEOCBB;

        iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_00 = this.NJOPLFPJECE.GetMemberByIndex(IDMNGAEOCBB, false, false);
                pBVar5 = this_00.GetStatus();
                iVar3 = pBVar5.GetHPValue_Current();
                pBVar5 = this_00.GetStatus();
                iVar4 = pBVar5.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar4) != (0))
                {
                    iVar1 = ((iVar3) * (100)) / (iVar4);
                }
                iVar3 = Mathf.FloorToInt(iVar1);
                if ((iVar3) < (0x32))
                {
                    return false;
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar2));
        }
        return true;
    }

    public bool IsSituation_BossWaitingCoolSkillCoolTimeZero()
    {
        bool bVar1;
        int iVar2;
        ECHARACTER_TYPE GVar3;
        int iVar4;
        BattlePawn this_00;
        int IDMNGAEOCBB;
        BattleParty this_01;
        BattlePawnSkillStr GStack_e8;

        iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_00 = this.NJOPLFPJECE.GetMemberByIndex(IDMNGAEOCBB, false, false);
                GVar3 = this_00.GetCharacterTypeEnum();
                if (GVar3 == (GameDefine.ECHARACTER_TYPE.BOSS))
                {
                    bVar1 = this_00.IsCanUseSkill(false, false);
                    if (bVar1)
                    {
                        bVar1 = this_00.IsCanUseSkill(false, false);
                        if (bVar1)
                        {
                            this_01 = this.NJOPLFPJECE;
                            iVar4 = this_00.GetUID();
                            bVar1 = this_01.IsContains_DidActionPawnUIDList(iVar4);
                            if (!(bVar1))
                            {
                                iVar4 = this_00.GetWaitingCoolSkillIndex();
                                if ((-(1)) < (iVar4))
                                {
                                    iVar4 = this_00.GetWaitingCoolSkillIndex();
                                    GStack_e8 = this_00.GetNormalSkill(iVar4, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                    if ((GStack_e8.mCoolTime_Current) == (0))
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar2));
        }
        return false;
    }

    public bool IsSituation_CanAttack()
    {
        bool bVar1;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        int index;
        BattleParty this_03;
        Vector2 VVar3;

        index = 0;
        while (true)
        {
            iVar2 = this.HEMAONHKENF.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            this_00 = BattlePartyManager.Instance;
            iVar2 = this.HEMAONHKENF[index];
            this_01 = this_00.GetPawnByUID(iVar2, false);
            if ((this_01) == (null))
            {
                break;
            }
            bVar1 = this_01.IsCanUseSkill(false, false);
            if (bVar1)
            {
                this_03 = this.NJOPLFPJECE;
                iVar2 = this_01.GetUID();
                bVar1 = this_03.IsContains_DidActionPawnUIDList(iVar2);
                if (!(bVar1))
                {
                    VVar3 = this_01.GetStandTile();
                    KDKICOPMFKN = this_01.GetCurrentDirection();
                    KJOBEDEELDL = this_01.GetPartyType();
                    iVar2 = this_01.GetAttackRangeTableID();
                    this_02 = BattleUtility.GetTargetListInRange(VVar3, KDKICOPMFKN, KJOBEDEELDL, iVar2, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar2 = this_02.Count;
                    if ((0) < (iVar2))
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    public bool IsSituation_CanNotAttack()
    {
        bool bVar1;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        int index;
        BattleParty this_03;
        Vector2 VVar3;

        index = 0;
        while (true)
        {
            iVar2 = this.HEMAONHKENF.Count;
            if ((iVar2) <= (index))
            {
                return true;
            }
            this_00 = BattlePartyManager.Instance;
            iVar2 = this.HEMAONHKENF[index];
            this_01 = this_00.GetPawnByUID(iVar2, false);
            if ((this_01) == (null))
            {
                break;
            }
            bVar1 = this_01.IsCanUseSkill(false, false);
            if (bVar1)
            {
                this_03 = this.NJOPLFPJECE;
                iVar2 = this_01.GetUID();
                bVar1 = this_03.IsContains_DidActionPawnUIDList(iVar2);
                if (!(bVar1))
                {
                    VVar3 = this_01.GetStandTile();
                    KDKICOPMFKN = this_01.GetCurrentDirection();
                    KJOBEDEELDL = this_01.GetPartyType();
                    iVar2 = this_01.GetAttackRangeTableID();
                    this_02 = BattleUtility.GetTargetListInRange(VVar3, KDKICOPMFKN, KJOBEDEELDL, iVar2, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar2 = this_02.Count;
                    if ((0) < (iVar2))
                    {
                        return false;
                    }
                }
            }
            index = (index) + (1);
        }
        return true;
    }

    public bool IsSituation_Coop()
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        bool bVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar3;
        int JAGFKANNONE;
        int iVar4;
        BattlePartyManager this_00;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        Pawn this_03;
        int index;
        BattleParty pBVar5;
        int IDMNGAEOCBB;
        int index_00;
        Vector2 VVar6;
        BattlePawnSkillStr GStack_118;

        index = 0;
        do
        {
            iVar4 = this.HEMAONHKENF.Count;
            if ((iVar4) <= (index))
            {
                return false;
            }
            this_00 = BattlePartyManager.Instance;
            iVar4 = this.HEMAONHKENF[index];
            this_01 = this_00.GetPawnByUID(iVar4, false);
            bVar2 = this_01.IsCanUseSkill(false, false);
            if (bVar2)
            {
                pBVar5 = this.NJOPLFPJECE;
                iVar4 = this_01.GetUID();
                bVar2 = pBVar5.IsContains_DidActionPawnUIDList(iVar4);
                if (!(bVar2))
                {
                    iVar4 = this_01.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if ((0) < (iVar4))
                    {
                        IDMNGAEOCBB = 0;
                        do
                        {
                            GStack_118 = this_01.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            uVar1 = GStack_118.mTargetTypeEnum;
                            DMAOBFPEHBO = GStack_118.mRangeTypeEnum;
                            if (((GStack_118.mCoolTime_Current) < (1)) && ((GStack_118.mWaitingCoolTime_Origin) < (1)))
                            {
                                VVar6 = this_01.GetStandTile();
                                KDKICOPMFKN = this_01.GetCurrentDirection();
                                KJOBEDEELDL = this_01.GetPartyType();
                                iVar3 = this_01.GetAttackRangeTableID();
                                this_02 = BattleUtility.GetTargetListInRange(VVar6, KDKICOPMFKN, KJOBEDEELDL, iVar3, false, DMAOBFPEHBO, uVar1);
                                index_00 = 0;
                                while (true)
                                {
                                    iVar3 = this_02.Count;
                                    if ((iVar3) <= (index_00))
                                    {
                                        break;
                                    }
                                    pBVar5 = this.NJOPLFPJECE;
                                    iVar3 = this_01.GetUID();
                                    this_03 = this_02[index_00];
                                    JAGFKANNONE = this_03.GetUID();
                                    bVar2 = pBVar5.IsCoopAvailable(iVar3, IDMNGAEOCBB, JAGFKANNONE);
                                    index_00 = (index_00) + (1);
                                    if (bVar2)
                                    {
                                        return true;
                                    }
                                }
                            }
                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                        } while ((IDMNGAEOCBB) < (iVar4));
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public bool IsSituation_EnemyExistInBossAttackRange()
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        int index;
        BattleParty this_03;
        Vector2 VVar4;

        index = 0;
        while (true)
        {
            iVar3 = this.HEMAONHKENF.Count;
            if ((iVar3) <= (index))
            {
                return false;
            }
            this_00 = BattlePartyManager.Instance;
            iVar3 = this.HEMAONHKENF[index];
            this_01 = this_00.GetPawnByUID(iVar3, false);
            if ((this_01) == (null))
            {
                break;
            }
            GVar2 = this_01.GetCharacterTypeEnum();
            if (GVar2 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                this_03 = this.NJOPLFPJECE;
                iVar3 = this_01.GetUID();
                bVar1 = this_03.IsContains_DidActionPawnUIDList(iVar3);
                if (!(bVar1))
                {
                    VVar4 = this_01.GetStandTile();
                    KDKICOPMFKN = this_01.GetCurrentDirection();
                    KJOBEDEELDL = this_01.GetPartyType();
                    iVar3 = this_01.GetAttackRangeTableID();
                    this_02 = BattleUtility.GetTargetListInRange(VVar4, KDKICOPMFKN, KJOBEDEELDL, iVar3, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar3 = this_02.Count;
                    if ((0) < (iVar3))
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    public bool IsSituation_EnemyNotExistInBossAttackRange()
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        int index;
        BattleParty this_03;
        Vector2 VVar4;

        index = 0;
        while (true)
        {
            iVar3 = this.HEMAONHKENF.Count;
            if ((iVar3) <= (index))
            {
                return true;
            }
            this_00 = BattlePartyManager.Instance;
            iVar3 = this.HEMAONHKENF[index];
            this_01 = this_00.GetPawnByUID(iVar3, false);
            if ((this_01) == (null))
            {
                break;
            }
            GVar2 = this_01.GetCharacterTypeEnum();
            if (GVar2 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                this_03 = this.NJOPLFPJECE;
                iVar3 = this_01.GetUID();
                bVar1 = this_03.IsContains_DidActionPawnUIDList(iVar3);
                if (!(bVar1))
                {
                    VVar4 = this_01.GetStandTile();
                    KDKICOPMFKN = this_01.GetCurrentDirection();
                    KJOBEDEELDL = this_01.GetPartyType();
                    iVar3 = this_01.GetAttackRangeTableID();
                    this_02 = BattleUtility.GetTargetListInRange(VVar4, KDKICOPMFKN, KJOBEDEELDL, iVar3, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar3 = this_02.Count;
                    if ((0) < (iVar3))
                    {
                        return false;
                    }
                }
            }
            index = (index) + (1);
        }
        return true;
    }

    public bool IsSituation_Gimmick()
    {
        int iVar1;
        ECHARACTER_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.HEMAONHKENF.Count;
            if ((iVar1) <= (index))
            {
                return true;
            }
            this_00 = BattlePartyManager.Instance;
            iVar1 = this.HEMAONHKENF[index];
            this_01 = this_00.GetPawnByUID(iVar1, false);
            if ((this_01) == (null))
            {
                break;
            }
            GVar2 = this_01.GetCharacterTypeEnum();
            index = (index) + (1);
            if (GVar2 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
            {
                return false;
            }
        }
        return true;
    }

    public bool IsSituation_LowHPMember()
    {
        int iVar1;
        EPARTY_TYPE ALPCFOBOJJK;
        int iVar2;
        int iVar3;
        BattlePartyManager pBVar4;
        List<int> this_00;
        BattlePawn this_01;
        BattlePawnStatus pBVar5;
        int index;

        pBVar4 = BattlePartyManager.Instance;
        ALPCFOBOJJK = this.NJOPLFPJECE.GetPartyType();
        this_00 = pBVar4.GetCurrentRoundFriendAllPawnUIDList(ALPCFOBOJJK, false);
        index = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this_00[index];
            this_01 = pBVar4.GetPawnByUID(iVar2, false);
            pBVar5 = this_01.GetStatus();
            iVar2 = pBVar5.GetHPValue_Current();
            pBVar5 = this_01.GetStatus();
            iVar3 = pBVar5.GetHPValue_Origin();
            iVar1 = 0;
            if ((iVar3) != (0))
            {
                iVar1 = ((iVar2) * (100)) / (iVar3);
            }
            iVar2 = Mathf.FloorToInt(iVar1);
            index = (index) + (1);
        } while ((0x31) < (iVar2));
        return true;
    }

    public bool IsSituation_NoExistEnemyTarget()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        EPARTY_TYPE FBKBDMKMEHE;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        BattlePartyManager pBVar5;
        Stage this_00;
        List<int> this_01;
        BattleParty pBVar6;
        int index;

        pBVar5 = BattlePartyManager.Instance;
        this_00 = Stage.Instance;
        iVar2 = this_00.CurrentRoundIndex;
        this_01 = pBVar5.GetPartyUIDListByRound(iVar2);
        pBVar5 = BattlePartyManager.Instance;
        pBVar6 = pBVar5.GetUserParty();
        iVar2 = pBVar6.GetUID();
        bVar1 = this_01.Contains(iVar2);
        if (!(bVar1))
        {
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetUserParty();
            iVar2 = pBVar6.GetUID();
            this_01.Add(iVar2);
        }
        index = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                return true;
            }
            iVar2 = this_01[index];
            if ((this.NJOPLFPJECE) == (null))
            {
                break;
            }
            iVar3 = this.NJOPLFPJECE.GetUID();
            if ((iVar2) != (iVar3))
            {
                pBVar5 = BattlePartyManager.Instance;
                iVar2 = this_01[index];
                pBVar6 = pBVar5.GetPartyByUID(iVar2);
                FBKBDMKMEHE = pBVar6.GetPartyType();
                OICJEJNOPHB = this.NJOPLFPJECE.GetPartyType();
                GVar4 = BattleUtility.IsFriendOrFoe(FBKBDMKMEHE, OICJEJNOPHB);
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    iVar2 = pBVar6.GetMemberCount(false, false);
                    if ((0) < (iVar2))
                    {
                        return false;
                    }
                }
            }
            index = (index) + (1);
        }
        return true;
    }

    public bool IsSituation_OnlyBossRemain()
    {
        bool bVar1;
        int iVar2;
        ECHARACTER_TYPE GVar3;
        BattlePawn this_00;

        iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
        if ((iVar2) == (1))
        {
            this_00 = this.NJOPLFPJECE.GetMemberByIndex(0, false, false);
            GVar3 = this_00.GetCharacterTypeEnum();
            bVar1 = GVar3 == GameDefine.ECHARACTER_TYPE.BOSS;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public bool IsSituation_OnlyOneRemain()
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        int iVar3;
        BattlePawn this_00;

        this_00 = this.NJOPLFPJECE.GetMemberByIndex(0, false, false);
        GVar2 = this_00.GetCharacterTypeEnum();
        if (GVar2 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
        {
            bVar1 = false;
        }
        else
        {
            iVar3 = this.NJOPLFPJECE.GetMemberCount(false, false);
            bVar1 = (iVar3) == (1);
        }
        return bVar1;
    }

    public int InnerCheckWaitingCoolSkillAndActionPointBoss(int POALDBGOGKE)
    {
        bool bVar1;
        int iVar2;
        List<BattlePawn> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        Pawn this_03;
        int index;
        int IDMNGAEOCBB;
        BattlePawnSkillStr GStack_108;

        this_00 = new();
        iVar2 = Mathf.FloorToInt((POALDBGOGKE) * (0.01f));
        if (iVar2 != 7 && iVar2 != 8)
        {
            index = 0;
            while (true)
            {
                iVar2 = this.HEMAONHKENF.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.HEMAONHKENF[index];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                iVar2 = this_02.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((0) < (iVar2))
                {
                    IDMNGAEOCBB = 0;
                    do
                    {
                        GStack_108 = this_02.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if (((GStack_108.mCoolTime_Current) < (1)) && ((0) < (GStack_108.mWaitingCoolTime_Origin)))
                        {
                            bVar1 = this_02.GetDoingPrepareWaitingCoolSkill();
                            if (bVar1)
                            {
                                bVar1 = this_02.IsPatternMoveAttackType();
                                if (bVar1)
                                {
                                    bVar1 = this_00.Contains(this_02);
                                    if (!(bVar1))
                                    {
                                        this_00.Add(this_02);
                                        break;
                                    }
                                }
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    } while ((IDMNGAEOCBB) < (iVar2));
                }
                index = (index) + (1);
            }
            iVar2 = this_00.Count;
            if ((0) < (iVar2))
            {
                this_03 = this_00[0];
                if ((this_03) != (null))
                {
                    iVar2 = this_03.GetUID();
                    return iVar2;
                }
            }
        }
        return 0;
    }

    public bool DoAction_Skill(int POALDBGOGKE)
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        ECHARACTER_TYPE GVar2;
        bool bVar3;
        GameDefine.EDIRECTION GVar4;
        EPARTY_TYPE GVar5;
        ECHARACTER_TYPE GVar6;
        int iVar7;
        TableManager this_00;
        List<int> pLVar8;
        BattlePartyManager pBVar9;
        BattlePawn this_01;
        BattlePawn this_02;
        List<Vector2> DEGOIHPNKGL;
        List<BattlePawn> this_03;
        List<int> this_04;
        Pawn this_05;
        string pSVar10;
        string pSVar12;
        BattleParty pBVar13;
        int index;
        Dictionary<int, List<Vector2>> this_06;
        int IDMNGAEOCBB;
        Vector2 VVar14;
        Vector2 KOMIJCMCGKM;
        ECHARACTER_TYPE GStack_18c;
        int iStack_170;
        int iStack_16c;
        AI_SkillTableStr GStack_168;
        BattlePawnSkillStr GStack_168_1;
        AI_SkillTableStr GStack_c0;

        GStack_c0 = new();
        this_00 = TableManager.Instance;
        GStack_168 = this_00.GetAIActionTable_Skill(POALDBGOGKE);
        GStack_c0 = GStack_168;
        this.NFPHFNGBNNO.Clear();
        this.LIMCOEJMNKO.Clear();
        this.OJBDBCNOFGB.Clear();
        this_06 = this.CBMGIHBOPDL;
        this_06.Clear();
        bVar3 = this.CheckActiveRate_ActionSkill(ref GStack_c0);
        if (((bVar3) && this.CheckTargetFiltering(ref GStack_c0) && this.CheckHaveSkill(GStack_c0.mTargetFilteringType, GStack_c0.mUseSkillType)))
        {
            pLVar8 = this.CheckSourcePawnExcept(GStack_c0.mSourceExceptTypeList, GStack_c0.mTargetFilteringType);
            bVar3 = this.CheckSourcePawnPriority(GStack_c0.mSourcePriorityTypeList, pLVar8);
            if ((bVar3) && this.CheckTargetPriority(GStack_c0.mTargetPriorityTypeList, GStack_c0.mUseSkillType))
            {
                pBVar9 = BattlePartyManager.Instance;
                this_01 = pBVar9.GetPawnByUID(this.EOABFILGHGC, false);
                pLVar8 = new();
                pBVar9 = BattlePartyManager.Instance;
                this_02 = pBVar9.GetPawnByUID(this.NJDODOEKPFI, false);
                IDMNGAEOCBB = 0;
                GStack_18c = GameDefine.ECHARACTER_TYPE.CHARACTER;
                while (true)
                {
                    iVar7 = this_01.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if ((iVar7) <= (IDMNGAEOCBB))
                    {
                        break;
                    }
                    GStack_168_1 = this_01.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    uVar1 = GStack_168_1.mTargetTypeEnum;
                    DMAOBFPEHBO = GStack_168_1.mRangeTypeEnum;
                    GVar2 = GStack_18c;
                    if (((((GStack_168_1.mWaitingCoolTime_Origin) < (1)) && ((GStack_168_1.mCoolTime_Current) < (1))) && ((GStack_168_1.mIsHideSkill || GStack_168_1.mIsPassive) == false)) && (((GStack_c0.mUseSkillType) == ESKILL_TYPE.PASSIVE_USE_NORMAL_SKILL) || ((GStack_168_1.mTypeEnum) == (GStack_c0.mUseSkillType))))
                    {
                        pBVar9 = BattlePartyManager.Instance;
                        bVar3 = pBVar9.IsEnoughActionPoint(this.NJOPLFPJECE, this.EOABFILGHGC, true, IDMNGAEOCBB, false);
                        if (bVar3)
                        {
                            if ((GStack_c0.mTargetFilteringType) == EAI_SKILL_TARGET_PARTY_TYPE.EMPTY_TILE)
                            {
                                VVar14 = this_01.GetStandTile();
                                GVar4 = this_01.GetCurrentDirection();
                                GVar5 = this_01.GetPartyType();
                                iVar7 = this_01.GetAttackRangeTableID();
                                KOMIJCMCGKM = VVar14;
                                DEGOIHPNKGL = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM, GVar4, GVar5, iVar7, false, DMAOBFPEHBO, uVar1, false, true);
                                VVar14 = this.BNGNNHJJPED;
                                bVar3 = DEGOIHPNKGL.Contains(VVar14, BaseUtil.comparerVector2);
                                if (!(bVar3))
                                {
                                    pSVar10 = string.Concat("AI ë¹?í??ì?¼ ê³ ë¥¼ë?? í??ê²? ì¡°ê±´ê³¼ í??ë??ë²?ì??ê°? ê²¹ì¹?ì§? ì??ì?? ê³ ë¥¼ì?? ì??ë?? ê²?ì?´ ì??ì?? : ", this.KIFGOIBODND);
                                    LogClass.DebugLogWarning(pSVar10, null);
                                    GStack_18c = GVar2;
                                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                    continue;
                                }
                            }
                            else
                            {
                                if ((uVar1) < ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_EXCEPT_ME_AND_GIMMICK)
                                {
                                    if ((uVar1) == ESKILL_TARGET_TYPE.ENEMY_SIDE_EXCEPT_GIMMICK)
                                    {
                                        GVar6 = this_02.GetCharacterTypeEnum();
                                        GVar2 = GVar6;
                                        if (GVar6 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                        {
                                            GStack_18c = GVar2;
                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                            continue;
                                        }
                                    }
                                    else if ((uVar1) == ESKILL_TARGET_TYPE.MY_FRIEND_EXCEPT_ME)
                                    {
                                        bVar3 = this_02 == this_01;
                                        if (bVar3)
                                        {
                                            GVar2 = GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER;
                                            GStack_18c = GVar2;
                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                            continue;
                                        }
                                    }
                                }
                                else
                                {
                                    if ((uVar1) == ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_EXCEPT_ME_AND_GIMMICK)
                                    {
                                        bVar3 = this_02 == this_01;
                                        if (bVar3)
                                        {
                                            GVar2 = GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER;
                                            GStack_18c = GVar2;
                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                            continue;
                                        }
                                    }
                                    else if (uVar1 != ESKILL_TARGET_TYPE.MY_FRIEND_EXCEPT_GIMMICK)
                                    {
                                        goto LAB_018a08c0;
                                    }
                                    GVar6 = this_02.GetCharacterTypeEnum();
                                    GVar2 = GVar6;
                                    if (GVar6 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                    {
                                        GStack_18c = GVar2;
                                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                        continue;
                                    }
                                }
                            LAB_018a08c0:
                                if ((GStack_c0.mTargetFilteringType) != EAI_SKILL_TARGET_PARTY_TYPE.DEAD_MEMBER_FRIENDPARTY_IN_USER_ENEMY)
                                {
                                    VVar14 = this_01.GetStandTile();
                                    GVar4 = this_01.GetCurrentDirection();
                                    GVar5 = this_01.GetPartyType();
                                    iVar7 = this_01.GetAttackRangeTableID();
                                    this_03 = BattleUtility.GetTargetListInRange(VVar14, GVar4, GVar5, iVar7, false, DMAOBFPEHBO, uVar1);
                                    this_04 = new();
                                    index = 0;
                                    while (true)
                                    {
                                        iVar7 = this_03.Count;
                                        if ((iVar7) <= (index))
                                        {
                                            break;
                                        }
                                        this_05 = this_03[index];
                                        iVar7 = this_05.GetUID();
                                        this_04.Add(iVar7);
                                        index = (index) + (1);
                                    }
                                    bVar3 = this_04.Contains(this.NJDODOEKPFI);
                                    GVar2 = GStack_18c;
                                    if (!(bVar3))
                                    {
                                        GStack_18c = GVar2;
                                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                        continue;
                                    }
                                }
                            }
                            bVar3 = pLVar8.Contains(IDMNGAEOCBB);
                            GVar2 = GStack_18c;
                            if (!(bVar3))
                            {
                                pLVar8.Add(IDMNGAEOCBB);
                            }
                        }
                    }
                    GStack_18c = GVar2;
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                }
                iVar7 = pLVar8.Count;
                pSVar10 = string.Empty;
                if ((0) < (iVar7))
                {
                    iVar7 = pLVar8.Count;
                    iVar7 = pLVar8[(iVar7) + (-(1))];
                    this.DAPDPPOKKII = iVar7;
                    if ((this.OLLHKJLKODJ) != (null))
                    {
                        this.OLLHKJLKODJ.SelectPawn(this.EOABFILGHGC);
                        this.OLLHKJLKODJ.SelectSkill(this.DAPDPPOKKII, false);
                        pBVar13 = this.NJOPLFPJECE;
                        if ((GStack_c0.mTargetFilteringType) == EAI_SKILL_TARGET_PARTY_TYPE.EMPTY_TILE)
                        {
                            pBVar13.SelectTileToController(this.BNGNNHJJPED);
                        }
                        else
                        {
                            pBVar13.SelectPawnToController(this.NJDODOEKPFI, false);
                        }
                        return true;
                    }
                }
                if (((GStack_18c) & (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER)) != (GameDefine.ECHARACTER_TYPE.CHARACTER))
                {
                    bVar3 = this_01 != null;
                    if (bVar3)
                    {
                        pSVar10 = this_01.GetName();
                        pSVar10 = UtilityClass.StrFormat("{0}({1})", pSVar10, this_01.GetCharacterTableID());
                        pBVar9 = BattlePartyManager.Instance;
                        iVar7 = this_01.GetPartyUID();
                        pBVar13 = pBVar9.GetPartyByUID(iVar7);
                        iVar7 = pBVar13.GetActionPoint();
                    }
                    else
                    {
                        iVar7 = -(9999);
                    }
                    pSVar12 = string.Empty;
                    bVar3 = this_02 != null;
                    if (bVar3)
                    {
                        pSVar12 = this_02.GetName();
                        pSVar12 = UtilityClass.StrFormat("{0}({1})", pSVar12, this_02.GetCharacterTableID());
                    }
                    iStack_16c = POALDBGOGKE;
                    iStack_170 = iVar7;
                    pSVar10 = UtilityClass.StrFormat("ì?¤í?¬ ì?¸ë?±ì?¤ê°? ì??ì??. AI ë?°ì?´í?° ì?´ì?? AiTableID: {0}, ActionID: {1}, Owner: {2}, Target: {3}, AP: {4}", this.KIFGOIBODND, iStack_16c, pSVar10, pSVar12, iStack_170);
                    LogClass.DebugLogWarning(pSVar10, null);
                }
            }
        }
        return false;
    }

    public bool DoAction_Move(int POALDBGOGKE)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        TableManager this_00;
        BattlePartyManager pBVar4;
        BattlePawn this_02;
        int index;
        List<int> this_03;

        this_00 = TableManager.Instance;
        var auStack_d0 = this_00.GetAIActionTable_Move(POALDBGOGKE);
        var auStack_a0 = auStack_d0;
        this.BEOKLGGGAKM.Clear();
        this.CNPIMPPMLMG.Clear();
        this.IJKMDDFBNKL.Clear();
        pBVar4 = BattlePartyManager.Instance;
        bVar1 = pBVar4.IsApplyActionPointParty(this.NJOPLFPJECE);
        if (bVar1)
        {
            uVar2 = this.NJOPLFPJECE.GetActionPoint();
            if ((uVar2) < (1))
            {
                return false;
            }
        }
        bVar1 = this.CheckActiveRate_ActionMove(ref auStack_a0);
        if (bVar1)
        {
            bVar1 = this.CheckCharacterCount((auStack_a0.mIsCheckMemberOnlyOne) != (false));
            if (bVar1)
            {
                index = 0;
                while (true)
                {
                    iVar3 = this.HEMAONHKENF.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pBVar4 = BattlePartyManager.Instance;
                    iVar3 = this.HEMAONHKENF[index];
                    this_02 = pBVar4.GetPawnByUID(iVar3, false);
                    bVar1 = this_02.IsCanMove();
                    if (bVar1)
                    {
                        bVar1 = this_02.IsFixedMoveType();
                        if (!(bVar1))
                        {
                            this_03 = this.BEOKLGGGAKM;
                            iVar3 = this.HEMAONHKENF[index];
                            this_03.Add(iVar3);
                        }
                    }
                    index = (index) + (1);
                }
                iVar3 = this.BEOKLGGGAKM.Count;
                if (((((0) < (iVar3)) && 
                    (this.CheckMovePawnFiltering(auStack_a0.mSelectPawnFilteringTypeList)) && 
                    (this.CheckDestinationFiltering(auStack_a0.mDestinatonFilteringTypeList)) &&
                    (this.CheckMovePawnPriority(auStack_a0.mSelectPawnPriorityTypeList)) &&
                    (this.CheckDestinationPriority(auStack_a0.mDestintionPriorityTypeList)))))
                {
                    this.OLLHKJLKODJ.SelectPawn(this.LNENNGDCOMH);
                    this.OLLHKJLKODJ.SelectButtonType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.MOVE);
                    this.OLLHKJLKODJ.SelectTile(this.EACFAIMDPIF);
                    return true;
                }
            }
        }
        return false;
    }

    public void DoAction_TurnEnd()
    {
        int AGPPIFAPBJM;
        BattleRule this_00;

        LogClass.DebugLog("í?´ì¢?ë£? AI Actionì?? ì??í?´ í?´ì?´ ë??ë?¨", LogClass.EDEBUG_CATEGORY.DEBUG_AI, 0, null);
        this_00 = BattleRule.Instance;
        AGPPIFAPBJM = this.NJOPLFPJECE.GetUID();
        this_00.NotifyTurnEnd(AGPPIFAPBJM);
        return;
    }

    public bool InnerCheckExistActionMember_WaitingCool()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE GVar3;
        int iVar4;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar5;
        int ONPGFEFNHOP;
        int LAGADCPBHJG;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        List<int> this_02;
        BattlePawn pBVar6;
        Pawn this_03;
        BattleParty this_04;
        BattlePawn this_05;
        int iVar7;
        BattleController this_06;
        Vector2 VVar8;
        BattlePawnSkillStr GStack_118;

        iVar7 = 0;
        while (true)
        {
            iVar2 = this.HEMAONHKENF.Count;
            if ((iVar2) <= (iVar7))
            {
                break;
            }
            this_00 = BattlePartyManager.Instance;
            iVar2 = this.HEMAONHKENF[iVar7];
            this_05 = this_00.GetPawnByUID(iVar2, false);
            iVar2 = this_05.GetWaitingCoolSkillIndex();
            if ((-(1)) < (iVar2))
            {
                GStack_118 = this_05.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((GStack_118.mCoolTime_Current) < (1))
                {
                    goto LAB_0188c3e8;
                }
            }
            iVar7 = (iVar7) + (1);
        }
        this_05 = null;
        iVar2 = -(1);
    LAB_0188c3e8:
        bVar1 = this_05 != null;
        if (((-(1)) < (iVar2)) && (bVar1))
        {
            bVar1 = this_05.IsCanUseSkill(false, false);
            if (bVar1)
            {
                GStack_118 = this_05.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                VVar8 = this_05.GetStandTile();
                KDKICOPMFKN = this_05.GetCurrentDirection();
                GVar3 = this_05.GetPartyType();
                iVar4 = this_05.GetAttackRangeTableID();
                this_01 = BattleUtility.GetTargetListInRange(VVar8, KDKICOPMFKN, GVar3, iVar4, false, GStack_118.mRangeTypeEnum, GStack_118.mTargetTypeEnum);
                iVar4 = this_01.Count;
                if ((0) < (iVar4))
                {
                    this_02 = new();
                    iVar7 = 0;
                    while (true)
                    {
                        iVar4 = this_01.Count;
                        if ((iVar4) <= (iVar7))
                        {
                            break;
                        }
                        GVar3 = this_05.GetPartyType();
                        pBVar6 = this_01[iVar7];
                        OICJEJNOPHB = pBVar6.GetPartyType();
                        GVar5 = BattleUtility.IsFriendOrFoe(GVar3, OICJEJNOPHB);
                        if (GVar5 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                        {
                            pBVar6 = this_01[iVar7];
                            bVar1 = pBVar6.IsAppliedSpell(GameDefine.ESPELL_TYPE.HIDE, false);
                            if (!(bVar1))
                            {
                                this_03 = this_01[iVar7];
                                iVar4 = this_03.GetUID();
                                this_02.Add(iVar4);
                            }
                        }
                        iVar7 = (iVar7) + (1);
                    }
                    iVar4 = this_02.Count;
                    if ((0) < (iVar4))
                    {
                        ONPGFEFNHOP = this_02.Count;
                        iVar4 = Random_BaseInt(0, ONPGFEFNHOP);
                        this_06 = this.OLLHKJLKODJ;
                        LAGADCPBHJG = this_05.GetUID();
                        this_06.SelectPawn(LAGADCPBHJG);
                        this.OLLHKJLKODJ.SelectSkill(iVar2, true);
                        this_04 = this.NJOPLFPJECE;
                        iVar2 = this_02[iVar4];
                        this_04.SelectPawnToController(iVar2, true);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public bool CheckSourcePawnPriority(List<EAI_SKILL_SOURCE_PRIORITY_TYPE> PHBAHAEGAOO, List<int> JCFBJOPCLCP)
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        int iVar2;
        bool bVar3;
        bool bVar4;
        int iVar5;
        ECHARACTER_TYPE GVar7;
        int iVar8;
        int iVar9;
        GameDefine.EDIRECTION GVar10;
        EPARTY_TYPE GVar11;
        int uVar12;
        int iVar13;
        BattlePawnStatus pBVar14;
        BattleParty pBVar15;
        List<int> this_00 = new();
        BattlePartyManager pBVar16;
        BattlePawn pBVar17;
        List<BattlePawn> pLVar18;
        BattlePawn JKGLKJNPHNO;
        UPTutorialManager pUVar19;
        List<int> this_01;
        int iVar20;
        Vector2 KOMIJCMCGKM;
        Vector2 KOMIJCMCGKM_00;
        Vector2 VVar21;
        int iStack_138;
        int iStack_134;
        BattlePawnSkillStr GStack_120;
        int iStack_74;

        iStack_74 = 0;
        iVar5 = JCFBJOPCLCP.Count;
        if ((iVar5) < (1))
        {
            bVar3 = false;
        }
        else
        {
            iVar5 = this.NJOPLFPJECE.GetAIPriorityMemberPawnUID();
            if ((0) < (iVar5))
            {
                bVar3 = JCFBJOPCLCP.Contains(iVar5);
                if (bVar3)
                {
                    bVar3 = this.NJOPLFPJECE.IsContains_DidActionPawnUIDList(iVar5);
                    if (!(bVar3))
                    {
                        this.EOABFILGHGC = iVar5;
                        return true;
                    }
                }
            }
            iStack_138 = 0;
            bVar3 = false;
            while (true)
            {
                iVar5 = PHBAHAEGAOO.Count;
                if (((iVar5) <= (iStack_138)) || (bVar3))
                {
                    break;
                }
                var IVar6 = PHBAHAEGAOO[iStack_138];
                switch (IVar6)
                {
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.CURRENT_ATTACK_MAX_MEMBER:
                        iVar13 = 0;
                        iVar5 = 0;
                        while (true)
                        {
                            iVar9 = JCFBJOPCLCP.Count;
                            if ((iVar9) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar9 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar9, false);
                            pBVar14 = pBVar17.GetStatus();
                            iVar9 = pBVar14.GetAttackValue_Current();
                            if ((iVar5) <= (iVar9))
                            {
                                pBVar14 = pBVar17.GetStatus();
                                iVar5 = pBVar14.GetAttackValue_Current();
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar9 = JCFBJOPCLCP.Count;
                            if ((iVar9) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar9 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar9, false);
                            pBVar14 = pBVar17.GetStatus();
                            iVar9 = pBVar14.GetAttackValue_Current();
                            if ((iVar9) == (iVar5))
                            {
                                this_00.Add(iVar13);
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        break;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.CAN_COOP_MEMBER:
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar15 = this.NJOPLFPJECE;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            bVar4 = pBVar15.IsCoopAvailable(iVar5, 0, this.NJDODOEKPFI);
                            if (bVar4)
                            {
                                bVar4 = this_00.Contains(iVar13);
                                if (!(bVar4))
                                {
                                    this_00.Add(iVar13);
                                }
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        iVar5 = this_00.Count;
                        if ((iVar5) < (1))
                        {
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        pUVar19 = UPTutorialManager.Instance;
                        bVar4 = pUVar19.IsRunning;
                        if (!(bVar4))
                        {
                            iVar13 = 0;
                            iVar5 = 0;
                            while (true)
                            {
                                iVar9 = this_00.Count;
                                if ((iVar9) <= (iVar13))
                                {
                                    break;
                                }
                                pBVar16 = BattlePartyManager.Instance;
                                iVar9 = this_00[iVar13];
                                iVar9 = JCFBJOPCLCP[iVar9];
                                pBVar17 = pBVar16.GetPawnByUID(iVar9, false);
                                pBVar14 = pBVar17.GetStatus();
                                iVar9 = pBVar14.GetAttackValue_Current();
                                if ((iVar5) <= (iVar9))
                                {
                                    pBVar14 = pBVar17.GetStatus();
                                    iVar5 = pBVar14.GetAttackValue_Current();
                                }
                                iVar13 = (iVar13) + (1);
                            }
                            this_01 = new();
                            iVar13 = 0;
                            while (true)
                            {
                                iVar9 = this_00.Count;
                                if ((iVar9) <= (iVar13))
                                {
                                    break;
                                }
                                pBVar16 = BattlePartyManager.Instance;
                                iVar9 = this_00[iVar13];
                                iVar9 = JCFBJOPCLCP[iVar9];
                                pBVar17 = pBVar16.GetPawnByUID(iVar9, false);
                                pBVar14 = pBVar17.GetStatus();
                                iVar9 = pBVar14.GetAttackValue_Current();
                                if ((iVar9) == (iVar5))
                                {
                                    iVar9 = this_00[iVar13];
                                    this_01.Add(iVar9);
                                }
                                iVar13 = (iVar13) + (1);
                            }
                            iVar5 = this_01.Count;
                            if ((0) < (iVar5))
                            {
                                uVar12 = this_01.Count;
                                iVar5 = Random_BaseInt(0, uVar12);
                                this_00 = this_01;
                                iVar13 = this_00[iVar5];
                                iVar5 = JCFBJOPCLCP[iVar13];
                                this.EOABFILGHGC = iVar5;
                                bVar3 = true;
                                iStack_138 = (iStack_138) + (1);
                                continue;
                            }
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        iVar5 = 0;
                        iVar13 = this_00[iVar5];
                        iVar5 = JCFBJOPCLCP[iVar13];
                        this.EOABFILGHGC = iVar5;
                        bVar3 = true;
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.CURRENT_HP_MAX_MEMBER:
                        iVar13 = 0;
                        iVar5 = 0;
                        while (true)
                        {
                            iVar9 = JCFBJOPCLCP.Count;
                            if ((iVar9) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar9 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar9, false);
                            pBVar14 = pBVar17.GetStatus();
                            iVar9 = pBVar14.GetHPValue_Current();
                            if ((iVar5) <= (iVar9))
                            {
                                pBVar14 = pBVar17.GetStatus();
                                iVar5 = pBVar14.GetHPValue_Current();
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar9 = JCFBJOPCLCP.Count;
                            if ((iVar9) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar9 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar9, false);
                            pBVar14 = pBVar17.GetStatus();
                            iVar9 = pBVar14.GetHPValue_Current();
                            if ((iVar9) == (iVar5))
                            {
                                this_00.Add(iVar13);
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        break;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.RANDOM:
                        pUVar19 = UPTutorialManager.Instance;
                        bVar3 = pUVar19.IsRunning;
                        if (!(bVar3))
                        {
                            uVar12 = JCFBJOPCLCP.Count;
                            iVar13 = Random_BaseInt(0, uVar12);
                            iVar5 = JCFBJOPCLCP[iVar13];
                            this.EOABFILGHGC = iVar5;
                            bVar3 = true;
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        iVar13 = 0;
                        iVar5 = JCFBJOPCLCP[iVar13];
                        this.EOABFILGHGC = iVar5;
                        bVar3 = true;
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.BOSS_CHARACTER:
                        iVar13 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            GVar7 = pBVar17.GetCharacterTypeEnum();
                            if (GVar7 == (GameDefine.ECHARACTER_TYPE.BOSS))
                            {
                                break;
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        if (iVar5 <= iVar13)
                        {
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        iVar5 = JCFBJOPCLCP[iVar13];
                        this.EOABFILGHGC = iVar5;
                        bVar3 = true;
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.NOT_EXIST_ENEMY_IN_ATTACKRANGE:
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            VVar21 = pBVar17.GetStandTile();
                            GVar10 = pBVar17.GetCurrentDirection();
                            GVar11 = pBVar17.GetPartyType();
                            iVar5 = pBVar17.GetAttackRangeTableID();
                            KOMIJCMCGKM = VVar21;
                            pLVar18 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM, GVar10, GVar11, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar5 = pLVar18.Count;
                            if ((iVar5) < (1))
                            {
                                bVar4 = this_00.Contains(iVar13);
                                if (!(bVar4))
                                {
                                    this_00.Add(iVar13);
                                }
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        iVar5 = this_00.Count;
                        if ((0) < (iVar5))
                        {
                            pUVar19 = UPTutorialManager.Instance;
                            bVar3 = pUVar19.IsRunning;
                            if (bVar3)
                            {
                                iVar5 = 0;
                                iVar13 = this_00[iVar5];
                                iVar5 = JCFBJOPCLCP[iVar13];
                                this.EOABFILGHGC = iVar5;
                                bVar3 = true;
                                iStack_138 = (iStack_138) + (1);
                                continue;
                            }
                            uVar12 = this_00.Count;
                            iVar5 = Random_BaseInt(0, uVar12);
                            iVar13 = this_00[iVar5];
                            iVar5 = JCFBJOPCLCP[iVar13];
                            this.EOABFILGHGC = iVar5;
                            bVar3 = true;
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.NOT_BOSS_CHARACTER:
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            GVar7 = pBVar17.GetCharacterTypeEnum();
                            if (GVar7 != (GameDefine.ECHARACTER_TYPE.BOSS))
                            {
                                bVar4 = this_00.Contains(iVar13);
                                if (!(bVar4))
                                {
                                    this_00.Add(iVar13);
                                }
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        iVar5 = this_00.Count;
                        if ((0) < (iVar5))
                        {
                            pUVar19 = UPTutorialManager.Instance;
                            bVar3 = pUVar19.IsRunning;
                            if (bVar3)
                            {
                                iVar5 = 0;
                                iVar13 = this_00[iVar5];
                                iVar5 = JCFBJOPCLCP[iVar13];
                                this.EOABFILGHGC = iVar5;
                                bVar3 = true;
                                iStack_138 = (iStack_138) + (1);
                                continue;
                            }
                            uVar12 = this_00.Count;
                            iVar5 = Random_BaseInt(0, uVar12);
                            iVar13 = this_00[iVar5];
                            iVar5 = JCFBJOPCLCP[iVar13];
                            this.EOABFILGHGC = iVar5;
                            bVar3 = true;
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.CURRENT_ATTACK_MIN_MEMBER:
                        iVar13 = 0;
                        iVar8 = 9999999;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            pBVar14 = pBVar17.GetStatus();
                            iVar5 = pBVar14.GetAttackValue_Current();
                            if ((iVar5) <= (iVar8))
                            {
                                pBVar14 = pBVar17.GetStatus();
                                iVar8 = pBVar14.GetAttackValue_Current();
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            pBVar14 = pBVar17.GetStatus();
                            iVar5 = pBVar14.GetAttackValue_Current();
                            if ((iVar5) == (iVar8))
                            {
                                this_00.Add(iVar13);
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        break;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.EXIST_MANY_ENEMY_IN_ATTACKRANGE_AND_ENABLE_RANGE_ATTACK_SKILL:
                        this_00 = new();
                        iVar13 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = pBVar17.GetPartyUID();
                            pBVar15 = pBVar16.GetPartyByUID(iVar5);
                            VVar21 = pBVar17.GetStandTile();
                            GVar10 = pBVar17.GetCurrentDirection();
                            GVar11 = pBVar17.GetPartyType();
                            iVar5 = pBVar17.GetAttackRangeTableID();
                            KOMIJCMCGKM_00 = VVar21;
                            pLVar18 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_00, GVar10, GVar11, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar5 = pLVar18.Count;
                            if ((1) < (iVar5))
                            {
                                bVar4 = this_00.Contains(iVar13);
                                if (!(bVar4))
                                {
                                    iVar5 = pBVar17.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                    if ((0) < (iVar5))
                                    {
                                        iVar8 = 0;
                                        do
                                        {
                                            GStack_120 = pBVar17.GetNormalSkill(iVar8, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                            iVar2 = GStack_120.mUseAP;
                                            iVar20 = GStack_120.mCoolTime_Current;
                                            if ((((GStack_120.mTargetCount) == (100)) && ((GStack_120.mTypeEnum) == ESKILL_TYPE.DAMAGE)) && ((GStack_120.mIsHideSkill) == (false)))
                                            {
                                                bVar4 = pBVar17.IsCanUseSkill(false, false);
                                                if (((iVar20) < (1)) && (bVar4))
                                                {
                                                    iVar9 = pBVar15.GetActionPoint();
                                                    if ((iVar2) <= (iVar9))
                                                    {
                                                        this_00.Add(iVar13);
                                                        break;
                                                    }
                                                }
                                            }
                                            iVar8 = (iVar8) + (1);
                                        } while ((iVar8) < (iVar5));
                                    }
                                }
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        iVar5 = this_00.Count;
                        if ((0) < (iVar5))
                        {
                            pUVar19 = UPTutorialManager.Instance;
                            bVar3 = pUVar19.IsRunning;
                            if (bVar3)
                            {
                                iVar5 = 0;
                                iVar13 = this_00[iVar5];
                                iVar5 = JCFBJOPCLCP[iVar13];
                                this.EOABFILGHGC = iVar5;
                                bVar3 = true;
                                iStack_138 = (iStack_138) + (1);
                                continue;
                            }
                            uVar12 = this_00.Count;
                            iVar5 = Random_BaseInt(0, uVar12);
                            iVar13 = this_00[iVar5];
                            iVar5 = JCFBJOPCLCP[iVar13];
                            this.EOABFILGHGC = iVar5;
                            bVar3 = true;
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    case EAI_SKILL_SOURCE_PRIORITY_TYPE.CURRENT_EXPECT_DAMAGE_MAX_MEMBER:
                        this_00 = new();
                        iVar13 = 0;
                        iStack_134 = 0;
                        while (true)
                        {
                            iVar5 = JCFBJOPCLCP.Count;
                            if ((iVar5) <= (iVar13))
                            {
                                break;
                            }
                            pBVar16 = BattlePartyManager.Instance;
                            iVar5 = JCFBJOPCLCP[iVar13];
                            pBVar17 = pBVar16.GetPawnByUID(iVar5, false);
                            bVar4 = pBVar17.IsCanUseSkill(false, false);
                            if (bVar4)
                            {
                                iVar5 = pBVar17.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                if ((0) < (iVar5))
                                {
                                    iVar8 = 0;
                                    do
                                    {
                                        GStack_120 = pBVar17.GetNormalSkill(iVar8, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                        iVar2 = GStack_120.mUseAP;
                                        uVar1 = GStack_120.mTargetTypeEnum;
                                        DMAOBFPEHBO = GStack_120.mRangeTypeEnum;
                                        iVar20 = GStack_120.mCoolTime_Current;
                                        if ((GStack_120.mTypeEnum) == ESKILL_TYPE.DAMAGE)
                                        {
                                            iVar9 = this.NJOPLFPJECE.GetActionPoint();
                                            if (((iVar20) < (1)) && ((iVar2) <= (iVar9)))
                                            {
                                                VVar21 = pBVar17.GetStandTile();
                                                GVar10 = pBVar17.GetCurrentDirection();
                                                GVar11 = pBVar17.GetPartyType();
                                                iVar9 = pBVar17.GetAttackRangeTableID();
                                                pLVar18 = BattleUtility.GetTargetListInRange(VVar21, GVar10, GVar11, iVar9, false, DMAOBFPEHBO, uVar1);
                                                iVar20 = 0;
                                                do
                                                {
                                                    iVar9 = this.LIMCOEJMNKO.Count;
                                                    if ((iVar9) <= (iVar20))
                                                    {
                                                        goto code_r0x018a3568;
                                                    }
                                                    pBVar16 = BattlePartyManager.Instance;
                                                    iVar9 = this.LIMCOEJMNKO[iVar20];
                                                    JKGLKJNPHNO = pBVar16.GetPawnByUID(iVar9, false);
                                                    bVar4 = pLVar18.Contains(JKGLKJNPHNO);
                                                    iVar20 = (iVar20) + (1);
                                                } while (!(bVar4));
                                                iStack_74 = 0;
                                                BattleUtility.SimulateRemainHP_ApplyDamage(pBVar17, JKGLKJNPHNO, iVar8, ref iStack_74);
                                                iVar20 = iStack_74;
                                                if ((iStack_134) < (iStack_74))
                                                {
                                                    this_00.Clear();
                                                    this_00.Add(iVar13);
                                                    iStack_134 = iVar20;
                                                }
                                                else if (iStack_74 == iStack_134)
                                                {
                                                    bVar4 = this_00.Contains(iVar13);
                                                    if (!(bVar4))
                                                    {
                                                        this_00.Add(iVar13);
                                                    }
                                                }
                                            }
                                        }
                                    code_r0x018a3568:
                                        iVar8 = (iVar8) + (1);
                                    } while ((iVar8) != (iVar5));
                                }
                            }
                            iVar13 = (iVar13) + (1);
                        }
                        iVar5 = this_00.Count;
                        if ((iVar5) < (1))
                        {
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        pUVar19 = UPTutorialManager.Instance;
                        bVar3 = pUVar19.IsRunning;
                        if (bVar3)
                        {
                            iVar5 = 0;
                            iVar13 = this_00[iVar5];
                            iVar5 = JCFBJOPCLCP[iVar13];
                            this.EOABFILGHGC = iVar5;
                            bVar3 = true;
                            iStack_138 = (iStack_138) + (1);
                            continue;
                        }
                        uVar12 = this_00.Count;
                        iVar5 = Random_BaseInt(0, uVar12);
                        iVar13 = this_00[iVar5];
                        iVar5 = JCFBJOPCLCP[iVar13];
                        this.EOABFILGHGC = iVar5;
                        bVar3 = true;
                        iStack_138 = (iStack_138) + (1);
                        continue;
                    default:
                        iStack_138 = (iStack_138) + (1);
                        continue;
                }
                iVar5 = this_00.Count;
                if ((0) < (iVar5))
                {
                    pUVar19 = UPTutorialManager.Instance;
                    bVar3 = pUVar19.IsRunning;
                    if (bVar3)
                    {
                        iVar5 = 0;
                    }
                    else
                    {
                        uVar12 = this_00.Count;
                        iVar5 = Random_BaseInt(0, uVar12);
                    }
                    iVar13 = this_00[iVar5];
                    iVar5 = JCFBJOPCLCP[iVar13];
                    this.EOABFILGHGC = iVar5;
                    bVar3 = true;
                }
                iStack_138 = (iStack_138) + (1);
            }
        }
        return bVar3;
    }

    public bool CheckActiveRate_ActionSkill(ref AI_SkillTableStr ENOOFDPLHGO)
    {
        bool bVar1;
        int iVar2;
        UPTutorialManager this_00;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            iVar2 = Random_BaseInt(0, 100);
            bVar1 = (iVar2) <= (ENOOFDPLHGO.mActiveRate);
        }
        return bVar1;
    }

    public bool CheckCharacterCount(bool BNALBMODIAN)
    {
        int iVar1;
        if (BNALBMODIAN)
        {
            iVar1 = this.NJOPLFPJECE.GetMemberCount(false, false);
            if ((iVar1) == (1))
            {
                return false;
            }
        }
        return true;
    }

    public bool CheckHaveSkill(GameDefine.EAI_SKILL_TARGET_PARTY_TYPE MJJNDEPMIBF, ESKILL_TYPE PLCPAKDCNKK)
    {
        bool bVar1;
        if (MJJNDEPMIBF == EAI_SKILL_TARGET_PARTY_TYPE.EMPTY_TILE)
        {
            bVar1 = this.CheckHaveSkill_TargetTile(PLCPAKDCNKK);
            if (bVar1)
            {
                return true;
            }
        }
        else
        {
            bVar1 = this.CheckHaveSkill_TargetPawn(PLCPAKDCNKK);
            if (bVar1)
            {
                return true;
            }
        }
        return false;
    }

    public bool CheckMovePawnPriority(List<EAI_MOVE_CHARACTER_PRIORITY_TYPE> OPBFMDKJPKI)
    {
        bool bVar1;
        int iVar2;
        int index;

        iVar2 = this.NJOPLFPJECE.GetAIPriorityMemberPawnUID();
        if ((0) < (iVar2))
        {
            bVar1 = this.BEOKLGGGAKM.Contains(iVar2);
            if (bVar1)
            {
                bVar1 = this.NJOPLFPJECE.IsContains_DidActionPawnUIDList(iVar2);
                if (!(bVar1))
                {
                    this.LNENNGDCOMH = iVar2;
                    return true;
                }
            }
        }
        index = 0;
        bVar1 = false;
        while (true)
        {
            iVar2 = OPBFMDKJPKI.Count;
            if (((iVar2) <= (index)) || ((bVar1) == (true)))
            {
                break;
            }
            var BVar3 = OPBFMDKJPKI[index];
            switch (BVar3)
            {
                case EAI_MOVE_CHARACTER_PRIORITY_TYPE.CURRENT_HP_MIN_MEMBER:
                    bVar1 = this.Priority_CurrentHPMinMember();
                    break;
                case EAI_MOVE_CHARACTER_PRIORITY_TYPE.CURRENT_HP_MAX_MEMBER:
                    bVar1 = this.Priority_CurentHPMaxMember();
                    break;
                case EAI_MOVE_CHARACTER_PRIORITY_TYPE.CURRENT_ATTACK_MAX_MEMBER:
                    bVar1 = this.Priority_CurrentAttackMaxMember();
                    break;
                case EAI_MOVE_CHARACTER_PRIORITY_TYPE.RANDOM:
                    this.Priority_RandomMember();
                    bVar1 = true;
                    break;
            }
            index = (index) + (1);
        }
        return bVar1;
    }

    public bool CheckTargetFiltering(ref AI_SkillTableStr ENOOFDPLHGO)
    {
        bool bVar1;
        bVar1 = this.InnerCheckTargetFiltering_Party(ENOOFDPLHGO.mTargetFilteringType);
        if (bVar1
            && this.InnerCheckTargetFiltering_Type(ENOOFDPLHGO.mTargetFilteringType_Detail)
            && this.InnerCheckTargetFiltering_MustHaveSpell(ENOOFDPLHGO.mMustHaveSpellTypeList)
            && this.InnerCheckTargetFiltering_MustHaveCategoryType01(ENOOFDPLHGO.mMustHaveSpellCategoryType01)
            && this.InnerCheckTargetFiltering_MustNotHaveSpell(ENOOFDPLHGO.mMustNotHaveSpellTypeList)
        )
        {
            bVar1 = this.InnerCheckTargetFiltering_MustNotHaveCategoryType01(ENOOFDPLHGO.mMustNotHaveSpellCategoryType01);
            return bVar1;
        }
        return false;
    }

    public bool CheckActiveRate_ActionMove(ref AI_MoveTableStr BJEOJJAALCC)
    {
        bool bVar1;
        int iVar2;
        UPTutorialManager this_00;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            iVar2 = Random_BaseInt(0, 100);
            bVar1 = (iVar2) <= (BJEOJJAALCC.mActiveRate);
        }
        return bVar1;
    }

    public bool CheckDestinationPriority(List<EAI_MOVE_POSITION_PRIORITY_TYPE> LGNHAHDHBCP)
    {
        bool bVar1;
        int iVar3;
        int index;

        index = 0;
        bVar1 = false;
        while (true)
        {
            iVar3 = LGNHAHDHBCP.Count;
            if (((iVar3) <= (index)) || ((bVar1) == (true)))
            {
                break;
            }
            var BVar2 = LGNHAHDHBCP[index];
            switch (BVar2)
            {
                case EAI_MOVE_POSITION_PRIORITY_TYPE.NOT_IN_FOE_RANGE:
                    bVar1 = this.Priority_NotInFoeRangeTile();
                    break;
                case EAI_MOVE_POSITION_PRIORITY_TYPE.IN_FOE_RANGE:
                    bVar1 = this.Priority_InFoeRangeTile();
                    break;
                case EAI_MOVE_POSITION_PRIORITY_TYPE.CAN_ATTACK_NEXT_RANGE:
                    bVar1 = this.Priority_CanAttackNextRangeTile();
                    break;
                case EAI_MOVE_POSITION_PRIORITY_TYPE.RANDOM:
                    this.Priority_RandomTile();
                    bVar1 = true;
                    break;
                case EAI_MOVE_POSITION_PRIORITY_TYPE.CLOSE_TARGET_IN_RANGE:
                    bVar1 = this.Priority_CloseTargetInRange();
                    break;
                case EAI_MOVE_POSITION_PRIORITY_TYPE.MAX_Y_POSITION:
                    bVar1 = this.Priority_MaxY_Position();
                    break;
            }
            index = (index) + (1);
        }
        return bVar1;
    }

    public bool CheckDestinationFiltering(List<EAI_MOVE_POSITION_TYPE> HNAAILLBFIL)
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE GVar3;
        int uVar5;
        List<int> this_00;
        List<Vector2> this_01;
        BattlePartyManager this_02;
        BattlePawn this_03;
        List<Vector2> this_04;
        List<Vector2> this_05;
        List<bool> this_06;
        List<Vector2> this_07;
        Dictionary<int, List<Vector2>> this_08;
        List<int> this_09;
        List<Vector2> pLVar7;
        int iVar8;
        Vector2 VVar9;
        List<Vector2> pLStack_d8;
        List<Vector2> pLStack_d0;
        List<Vector2> pLStack_c8;
        List<Vector2> pLStack_c0;
        List<Vector2> pLStack_b8;
        List<Vector2> pLStack_b0;
        List<Vector2> pLStack_a8;
        List<Vector2> pLStack_a0;
        List<Vector2> pLStack_98;
        List<Vector2> pLStack_90;
        List<Vector2> pLStack_80;
        int iStack_74;

        iVar2 = HNAAILLBFIL.Count;
        if ((iVar2) < (1))
        {
            return false;
        }
        this_00 = new();
        this_01 = new();
        iStack_74 = 0;
        do
        {
            iVar2 = this.BEOKLGGGAKM.Count;
            if ((iVar2) <= (iStack_74))
            {
                iVar8 = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    this_09 = this.BEOKLGGGAKM;
                    if ((iVar2) <= (iVar8))
                    {
                        iVar2 = this_09.Count;
                        if ((iVar2) < (1))
                        {
                            return false;
                        }
                        this.CNPIMPPMLMG.Clear();
                        iVar8 = 0;
                        while (true)
                        {
                            iVar2 = this_01.Count;
                            pLVar7 = this.CNPIMPPMLMG;
                            if ((iVar2) <= (iVar8))
                            {
                                iVar2 = pLVar7.Count;
                                return (0) < (iVar2);
                            }
                            VVar9 = this_01[iVar8];
                            if ((pLVar7) == (null))
                            {
                                break;
                            }
                            pLVar7.Add(VVar9);
                            iVar8 = (iVar8) + (1);
                        }
                    }
                    iVar2 = this_00[iVar8];
                    if ((this_09) == (null))
                    {
                        break;
                    }
                    this_09.Remove(iVar2);
                    iVar8 = (iVar8) + (1);
                }
            }
            pLVar7 = new();
            this_02 = BattlePartyManager.Instance;
            iVar2 = this.BEOKLGGGAKM[iStack_74];
            this_03 = this_02.GetPawnByUID(iVar2, false);
            VVar9 = this_03.GetStandTile();
            KDKICOPMFKN = this_03.GetCurrentDirection();
            GVar3 = this_03.GetPartyType();
            iVar2 = this_03.GetAttackRangeTableID();
            this_04 = BattleUtility.GetAttackRangeTileList(VVar9, KDKICOPMFKN, GVar3, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
            pLStack_80 = new();
            pLStack_90 = new();
            pLStack_98 = new();
            pLStack_a0 = new();
            pLStack_a8 = new();
            pLStack_b0 = new();
            pLStack_b8 = new();
            pLStack_c0 = new();
            pLStack_c8 = new();
            pLStack_d0 = new();
            pLStack_d8 = new();
            this_05 = new();
            this_06 = new();
            iVar8 = 0xc;
            do
            {
                this_06.Add(false);
                iVar8 = (iVar8) + (-(1));
            } while ((iVar8) != (0));
            iVar8 = 0;
            while (true)
            {
                iVar2 = HNAAILLBFIL.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                var BVar4 = HNAAILLBFIL[iVar8];
                switch (BVar4)
                {
                    case EAI_MOVE_POSITION_TYPE.NOT_WARNING_TILE_RANGE:
                        GVar3 = this.NJOPLFPJECE.GetPartyType();
                        if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
                        {
                            bVar1 = this.CheckWaitingCoolTimeSkill_AllRange();
                            if (bVar1)
                            {
                                return false;
                            }
                        }
                        else
                        {
                            GVar3 = this.NJOPLFPJECE.GetPartyType();
                            if (GVar3 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
                            {
                                bVar1 = this.CheckWaitingCoolTimeSkill_AllRange();
                                if (bVar1)
                                {
                                    return false;
                                }
                            }
                        }
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_NotWarningTileRangeTile(iVar2);
                        this_06[0] = true;
                        pLStack_80 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.NOT_FOE_RANGE:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_NotFoeRange(iVar2);
                        this_06[1] = true;
                        pLStack_90 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.MANY_MEMBER_RANGE:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_ManyMemberRange(iVar2);
                        this_06[2] = true;
                        pLStack_98 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.CURRENT_HP_30_LESS_IN_FOE_RANGE_CAN_ATTACK_NEXT_TURN:
                        uVar5 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_InDangerMemberNextTurn(uVar5);
                        this_06[3] = true;
                        pLStack_a0 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.CAN_COOP_NEXT_TURN:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_CanCoopNextTurn(iVar2);
                        this_06[4] = true;
                        pLStack_a8 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.CAN_ATTACK_NEXT_TURN:
                        uVar5 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_CanAttackNextTurn(uVar5);
                        this_06[5] = true;
                        pLStack_b0 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.IN_FOE_RANGE:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_InFoeRange(iVar2);
                        this_06[6] = true;
                        pLStack_b8 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.IN_MY_RANGE:
                        uVar5 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_InMyRange(uVar5);
                        this_06[7] = true;
                        pLStack_c0 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.NOT_FRIEND_RANGE:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_NotFriendRange(iVar2);
                        this_06[8] = true;
                        pLStack_c8 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.CAN_ATTACK_PRIORITY_TARGET_NEXT_TURN:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_CanAttackPriorityTargetNextTurn(iVar2);
                        this_06[9] = true;
                        pLStack_d0 = this_07;
                        break;
                    case EAI_MOVE_POSITION_TYPE.FOR_CAN_BIG_BOSS_ATTACK:
                        iVar2 = this.BEOKLGGGAKM[iStack_74];
                        this_07 = this.Filter_ForCanBigBossAttack(iVar2);
                        this_06[10] = true;
                        pLStack_d8 = this_07;
                        break;
                    default:
                        iVar8 = (iVar8) + (1);
                        continue;
                }
                iVar2 = this_07.Count;
                if ((iVar2) < (1))
                {
                    break;
                }
                iVar8 = (iVar8) + (1);
            }
            iVar2 = pLStack_80.Count;
            if ((iVar2) < (1)
                && 0 >= pLStack_90.Count
                && 0 >= pLStack_98.Count
                && 0 >= pLStack_a0.Count
                && 0 >= pLStack_a8.Count
                && 0 >= pLStack_b0.Count
                && 0 >= pLStack_b8.Count
                && 0 >= pLStack_c0.Count
                && 0 >= pLStack_c8.Count
                && 0 >= pLStack_d0.Count
                && 0 >= pLStack_d8.Count
                && 0 >= this_05.Count
                && 0 >= pLStack_90.Count
            )
            {
                iVar2 = this.BEOKLGGGAKM[iStack_74];
                bVar1 = this_00.Contains(iVar2);
                if (!(bVar1))
                {
                    iVar2 = this.BEOKLGGGAKM[iStack_74];
                    this_00.Add(iVar2);
                }
            }
            else
            {
                iVar8 = 0;
                while (true)
                {
                    iVar2 = this_04.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    VVar9 = this_04[iVar8];
                    bVar1 = this_06[0];
                    if (!bVar1 || pLStack_80.Contains(VVar9, BaseUtil.comparerVector2))
                    {
                        bVar1 = this_06[1];
                        if (bVar1)
                        {
                            bVar1 = pLStack_90.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[2];
                        if (bVar1)
                        {
                            bVar1 = pLStack_98.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[3];
                        if (bVar1)
                        {
                            bVar1 = pLStack_a0.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[4];
                        if (bVar1)
                        {
                            bVar1 = pLStack_a8.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[5];
                        if (bVar1)
                        {
                            bVar1 = pLStack_b0.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[6];
                        if (bVar1)
                        {
                            bVar1 = pLStack_b8.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[7];
                        if (bVar1)
                        {
                            bVar1 = pLStack_c0.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[8];
                        if (bVar1)
                        {
                            bVar1 = pLStack_c8.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[9];
                        if (bVar1)
                        {
                            bVar1 = pLStack_d0.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[10];
                        if (bVar1)
                        {
                            bVar1 = pLStack_d8.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = this_06[0xb];
                        if (bVar1)
                        {
                            bVar1 = this_05.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                iVar8 = (iVar8) + (1);
                                continue;
                            }
                        }
                        bVar1 = pLVar7.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            pLVar7.Add(VVar9);
                        }
                    }
                    iVar8 = (iVar8) + (1);
                }
            }
            iVar2 = pLVar7.Count;
            if ((iVar2) < (1))
            {
                iVar2 = this.BEOKLGGGAKM[iStack_74];
                bVar1 = this_00.Contains(iVar2);
                if (!(bVar1))
                {
                    iVar2 = this.BEOKLGGGAKM[iStack_74];
                    this_00.Add(iVar2);
                }
            }
            else
            {
                this_08 = this.IJKMDDFBNKL;
                iVar2 = this.BEOKLGGGAKM[iStack_74];
                this_08.Add(iVar2, pLVar7);
                iVar8 = 0;
                while (true)
                {
                    iVar2 = pLVar7.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    VVar9 = pLVar7[iVar8];
                    bVar1 = this_01.Contains(VVar9, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar9 = pLVar7[iVar8];
                        this_01.Add(VVar9);
                    }
                    iVar8 = (iVar8) + (1);
                }
            }
            iStack_74 = (iStack_74) + (1);
        } while (true);
    }

    public bool CheckMovePawnFiltering(List<EAI_MOVE_CHARACTER_TYPE> FLFBEGFBFAP)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        EPARTY_TYPE GVar5;
        int iVar6;
        List<int> pLVar7;
        List<int> this_00;
        List<bool> this_01;
        List<int> this_02;
        List<int> pLVar8;
        List<int> pLVar10;
        int index;
        List<int> pLStack_a0;
        List<int> pLStack_98;
        List<int> pLStack_90;
        List<int> pLStack_88;
        List<int> pLStack_80;
        List<int> pLStack_78;
        List<int> pLStack_70;
        List<int> pLStack_68;

        iVar3 = FLFBEGFBFAP.Count;
        if ((0) < (iVar3))
        {
            pLStack_a0 = new();
            pLVar7 = new();
            pLStack_70 = new();
            pLStack_78 = new();
            pLStack_80 = new();
            pLStack_88 = new();
            pLStack_90 = new();
            this_00 = new();
            pLStack_98 = new();
            pLStack_68 = new();
            this_01 = new();
            iVar6 = 10;
            do
            {
                this_01.Add(false);
                iVar6 = (iVar6) + (-(1));
            } while ((iVar6) != (0));
            this_02 = new();
            index = 0;
            while (true)
            {
                iVar3 = FLFBEGFBFAP.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                var BVar4 = FLFBEGFBFAP[index];
                switch (BVar4)
                {
                    case EAI_MOVE_CHARACTER_TYPE.FOE_IN_RANGE_MEMBER:
                        GVar5 = this.NJOPLFPJECE.GetPartyType();
                        if (GVar5 == (GameDefine.EPARTY_TYPE.USER))
                        {
                            bVar2 = this.CheckWaitingCoolTimeSkill_AllRange();
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        else
                        {
                            GVar5 = this.NJOPLFPJECE.GetPartyType();
                            if (GVar5 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
                            {
                                bVar2 = this.CheckWaitingCoolTimeSkill_AllRange();
                                if (bVar2)
                                {
                                    return false;
                                }
                            }
                        }
                        pLVar8 = this.Filter_FoeInRangeMember();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[0] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_a0 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.CURRENT_HP_30_LESS_MEMBER:
                        pLVar8 = this.Filter_LowHPMember();
                        if ((pLVar8) != (null))
                        {
                            this_01[1] = true;
                            iVar3 = pLVar8.Count;
                            if ((0) < (iVar3))
                            {
                                iVar6 = 0;
                                do
                                {
                                    iVar3 = pLVar8[iVar6];
                                    bVar2 = this_02.Contains(iVar3);
                                    if (!(bVar2))
                                    {
                                        iVar3 = pLVar8[iVar6];
                                        this_02.Add(iVar3);
                                    }
                                    iVar6 = (iVar6) + (1);
                                    iVar3 = pLVar8.Count;
                                } while ((iVar6) < (iVar3));
                            }
                            iVar6 = pLVar8.Count;
                            pLVar7 = pLVar8;
                            if ((iVar6) < (1))
                            {
                                return false;
                            }
                            index = (index) + (1);
                            continue;
                        }
                        return pLVar8 != null;
                    case EAI_MOVE_CHARACTER_TYPE.CURRENT_HP_30_OVER_MEMBER:
                        pLVar8 = this.Filter_HighHPMember();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[2] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_70 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.NOT_FOE_IN_RANGE_MEMBER:
                        pLVar8 = this.Filter_NotFoeInRangeMember();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[3] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_78 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.CAN_MOVE_MEMBER:
                        pLVar8 = this.Filter_CanMoveMember();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[4] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_80 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.ENEMY_IN_RANGE_MAYBE_CAN_DIE_MY_MEMBER_TARGET_EXCEPT_OBSTACLE_GIMMICK:
                        pLVar8 = this.Filter_EnemyInRangeMaybeCanDieMyMember();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[5] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_88 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.BOSS_CHARACTER:
                        pLVar8 = this.Filter_BossCharacter();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[6] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_90 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.MY_MEMBER_IN_WARNING_TILE:
                        GVar5 = this.NJOPLFPJECE.GetPartyType();
                        if (GVar5 == (GameDefine.EPARTY_TYPE.USER))
                        {
                            bVar2 = this.CheckWaitingCoolTimeSkill_AllRange();
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        else
                        {
                            GVar5 = this.NJOPLFPJECE.GetPartyType();
                            if (GVar5 == (GameDefine.EPARTY_TYPE.USER_FRIEND))
                            {
                                bVar2 = this.CheckWaitingCoolTimeSkill_AllRange();
                                if (bVar2)
                                {
                                    return false;
                                }
                            }
                        }
                        pLVar8 = this.Filter_MyMemberInWarningTile();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[7] = true;
                        iVar3 = pLVar8.Count;
                        this_00 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.MY_MEMBER_NOT_EXIST_PRIORITY_TARGET_IN_RANGE:
                        pLVar8 = this.Filter_NotExistPriorityTargetRangeMember();
                        if ((pLVar8) == (null))
                        {
                            return pLVar8 != null;
                        }
                        this_01[8] = true;
                        iVar3 = pLVar8.Count;
                        pLStack_98 = pLVar8;
                        if ((0) < (iVar3))
                        {
                            iVar6 = 0;
                            do
                            {
                                iVar3 = pLVar8[iVar6];
                                bVar2 = this_02.Contains(iVar3);
                                if (!(bVar2))
                                {
                                    iVar3 = pLVar8[iVar6];
                                    this_02.Add(iVar3);
                                }
                                iVar6 = (iVar6) + (1);
                                iVar3 = pLVar8.Count;
                            } while ((iVar6) < (iVar3));
                        }
                        break;
                    case EAI_MOVE_CHARACTER_TYPE.MY_MEMBER_NOT_EXIST_NEXUS_IN_RANGE:
                        pLVar8 = this.Filter_NotNexusInRangeMember();
                        if ((pLVar8) != (null))
                        {
                            this_01[9] = true;
                            iVar3 = pLVar8.Count;
                            if ((0) < (iVar3))
                            {
                                iVar6 = 0;
                                do
                                {
                                    iVar3 = pLVar8[iVar6];
                                    bVar2 = this_02.Contains(iVar3);
                                    if (!(bVar2))
                                    {
                                        iVar3 = pLVar8[iVar6];
                                        this_02.Add(iVar3);
                                    }
                                    iVar6 = (iVar6) + (1);
                                    iVar3 = pLVar8.Count;
                                } while ((iVar6) < (iVar3));
                            }
                            iVar3 = pLVar8.Count;
                            pLStack_68 = pLVar8;
                            if ((0) < (iVar3))
                            {
                                index = (index) + (1);
                                continue;
                            }
                            return false;
                        }
                        return pLVar8 != null;
                    default:
                        index = (index) + (1);
                        continue;
                }
                iVar6 = pLVar8.Count;
                pLVar8 = pLVar7;
                pLVar7 = pLVar8;
                if ((iVar6) < (1))
                {
                    return false;
                }
                index = (index) + (1);
            }
            pLVar8 = new();
            iVar6 = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (iVar6))
                {
                    break;
                }
                pLVar10 = pLStack_a0;
                var pLVar10_b = pLStack_a0 != null;
                if ((pLStack_a0) != (null))
                {
                    iVar3 = pLStack_a0.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_a0.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLVar7) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLVar7.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLVar7.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLStack_70) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLStack_70.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_70.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLStack_78) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLStack_78.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_78.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLStack_80) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLStack_80.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_80.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLStack_88) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLStack_88.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_88.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLStack_90) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLStack_90.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_90.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((this_00) != (null)) && !pLVar10_b)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = this_00.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if (((pLStack_98) != (null)) && !pLVar10_b)
                {
                    iVar3 = pLStack_98.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10_b = false;
                    }
                    else
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLStack_98.Contains(iVar3);
                        pLVar10_b = !bVar2;
                    }
                }
                if ((((pLStack_68) == (null)) || pLVar10_b) || pLStack_68.Count < 1)
                {
                    if (pLVar10_b)
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLVar8.Contains(iVar3);
                        if (!(bVar2))
                        {
                            iVar3 = this_02[iVar6];
                            pLVar8.Add(iVar3);
                        }
                    }
                }
                else
                {
                    iVar3 = this_02[iVar6];
                    bVar2 = pLStack_68.Contains(iVar3);
                    if (!(bVar2))
                    {
                        iVar3 = this_02[iVar6];
                        bVar2 = pLVar8.Contains(iVar3);
                        if (!(bVar2))
                        {
                            iVar3 = this_02[iVar6];
                            pLVar8.Add(iVar3);
                        }
                    }
                }
                iVar6 = (iVar6) + (1);
            }
            iVar6 = 0;
            while (true)
            {
                iVar3 = pLVar8.Count;
                if ((iVar3) <= (iVar6))
                {
                    break;
                }
                iVar3 = pLVar8[iVar6];
                this_02.Remove(iVar3);
                iVar6 = (iVar6) + (1);
            }
            if (((this_02) != (null)) && 0 < this_02.Count)
            {
                pLVar8.Clear();
                iVar6 = 0;
                do
                {
                    iVar3 = this.BEOKLGGGAKM.Count;
                    if ((iVar3) <= (iVar6))
                    {
                        iVar6 = 0;
                        while (true)
                        {
                            iVar3 = pLVar8.Count;
                            if ((iVar3) <= (iVar6))
                            {
                                break;
                            }
                            pLVar7 = this.BEOKLGGGAKM;
                            iVar3 = pLVar8[iVar6];
                            pLVar7.Remove(iVar3);
                            iVar6 = (iVar6) + (1);
                        }
                        return pLVar8 != null;
                    }
                    iVar3 = this.BEOKLGGGAKM[iVar6];
                    bVar2 = this_02.Contains(iVar3);
                    if (bVar2)
                    {
                        iVar1 = this.NDJPCFEKJKL;
                        iVar3 = this.BEOKLGGGAKM[iVar6];
                        if ((iVar1) == (iVar3))
                        {
                            iVar3 = this.BEOKLGGGAKM[iVar6];
                            bVar2 = pLVar8.Contains(iVar3);
                            if (!(bVar2))
                            {
                                iVar3 = this.BEOKLGGGAKM[iVar6];
                                pLVar8.Add(iVar3);
                            }
                        }
                    }
                    else
                    {
                        iVar3 = this.BEOKLGGGAKM[iVar6];
                        bVar2 = pLVar8.Contains(iVar3);
                        if (!(bVar2))
                        {
                            iVar3 = this.BEOKLGGGAKM[iVar6];
                            pLVar8.Add(iVar3);
                        }
                    }
                    iVar6 = (iVar6) + (1);
                } while (true);
            }
        }
        pLVar8 = null;
        return pLVar8 != null;
    }

    public List<int> CheckSourcePawnExcept(List<EAI_SKILL_SOURCE_EXCEPT_TYPE> KGHIMPICBBD, GameDefine.EAI_SKILL_TARGET_PARTY_TYPE CNEKKOKCCLA)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        EPARTY_TYPE ALPCFOBOJJK;
        List<int> this_00;
        bool uVar6;
        List<Vector2> pLVar7;
        List<int> pLVar8;
        List<int> pLVar9;
        BattlePartyManager pBVar10;
        List<Vector2> this_01;
        BattlePawn pBVar11;
        BattleParty pBVar12;
        int iVar13;
        int iVar14;
        
        this_00 = new();
        if (CNEKKOKCCLA == EAI_SKILL_TARGET_PARTY_TYPE.EMPTY_TILE)
        {
            var auStack_118 = this.CBMGIHBOPDL.GetEnumerator(); 
            var pDStack_a0 = auStack_118;
            uVar6 = pDStack_a0.MoveNext();
            while (uVar6)
            {
                var auVar15 = pDStack_a0.Current;
                var auStack_b0 = auVar15;
                pLVar7 = auStack_b0.Value;
                iVar13 = 0;
                while (true)
                {
                    iVar4 = pLVar7.Count;
                    if ((iVar4) <= (iVar13))
                    {
                        break;
                    }
                    auVar15 = pDStack_a0.Current;
                    auStack_b0 = auVar15;
                    iVar4 = auStack_b0.Key;
                    bVar2 = this_00.Contains(iVar4);
                    if (!(bVar2))
                    {
                        iVar14 = this.NDJPCFEKJKL;
                        auVar15 = pDStack_a0.Current;
                        auStack_b0 = auVar15;
                        iVar3 = auStack_b0.Key;
                        if ((iVar14) != (iVar3))
                        {
                            pBVar12 = this.NJOPLFPJECE;
                            auVar15 = pDStack_a0.Current;
                            auStack_b0 = auVar15;
                            iVar4 = auStack_b0.Key;
                            bVar2 = pBVar12.IsContains_DidActionPawnUIDList(iVar4);
                            if (!(bVar2))
                            {
                                auVar15 = pDStack_a0.Current;
                                auStack_b0 = auVar15;
                                iVar4 = auStack_b0.Key;
                                this_00.Add(iVar4);
                            }
                        }
                    }
                    iVar13 = (iVar13) + (1);
                }
                uVar6 = pDStack_a0.MoveNext();
            }
        }
        else
        {
            var auStack_118 = this.OJBDBCNOFGB.GetEnumerator();
            var pDStack_e0 = auStack_118;
            uVar6 = pDStack_e0.MoveNext();
            while (uVar6)
            {
                var auVar15 = pDStack_e0.Current;
                var auStack_f0 = auVar15;
                pLVar8 = auStack_f0.Value;
                iVar13 = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (iVar13))
                    {
                        break;
                    }
                    auVar15 = pDStack_e0.Current;
                    auStack_f0 = auVar15;
                    iVar4 = auStack_f0.Key;
                    bVar2 = this_00.Contains(iVar4);
                    if (!(bVar2))
                    {
                        iVar14 = this.NDJPCFEKJKL;
                        auVar15 = pDStack_e0.Current;
                        auStack_f0 = auVar15;
                        iVar3 = auStack_f0.Key;
                        if ((iVar14) != (iVar3))
                        {
                            pBVar12 = this.NJOPLFPJECE;
                            auVar15 = pDStack_e0.Current;
                            auStack_f0 = auVar15;
                            iVar4 = auStack_f0.Key;
                            bVar2 = pBVar12.IsContains_DidActionPawnUIDList(iVar4);
                            if (!(bVar2))
                            {
                                auVar15 = pDStack_e0.Current;
                                auStack_f0 = auVar15;
                                iVar4 = auStack_f0.Key;
                                this_00.Add(iVar4);
                            }
                        }
                    }
                    iVar13 = (iVar13) + (1);
                }
                uVar6 = pDStack_e0.MoveNext();
            }
        }
        iVar4 = this_00.Count;
        if ((0) < (iVar4))
        {
            pLVar8 = new();
            iVar13 = 0;
            while (true)
            {
                iVar4 = KGHIMPICBBD.Count;
                if ((iVar4) <= (iVar13))
                {
                    break;
                }
                var IVar5 = KGHIMPICBBD[iVar13];
                if ((IVar5) == EAI_SKILL_SOURCE_EXCEPT_TYPE.STAND_IN_WARNING_TILE)
                {
                    pBVar10 = BattlePartyManager.Instance;
                    ALPCFOBOJJK = this.NJOPLFPJECE.GetPartyType();
                    pLVar9 = pBVar10.GetCurrentRoundFoeAllPawnUIDList(ALPCFOBOJJK, false);
                    pLVar7 = new();
                    iVar14 = 0;
                    while (true)
                    {
                        iVar4 = pLVar9.Count;
                        if ((iVar4) <= (iVar14))
                        {
                            break;
                        }
                        pBVar10 = BattlePartyManager.Instance;
                        iVar4 = pLVar9[iVar14];
                        pBVar11 = pBVar10.GetPawnByUID(iVar4, false);
                        this_01 = pBVar11.GetWarningTileList();
                        iVar3 = 0;
                        while (true)
                        {
                            iVar4 = this_01.Count;
                            if ((iVar4) <= (iVar3))
                            {
                                break;
                            }
                            var VVar16 = this_01[iVar3];
                            bVar2 = pLVar7.Contains(VVar16, BaseUtil.comparerVector2);
                            if (!(bVar2))
                            {
                                VVar16 = this_01[iVar3];
                                pLVar7.Add(VVar16);
                            }
                            iVar3 = (iVar3) + (1);
                        }
                        iVar14 = (iVar14) + (1);
                    }
                    iVar14 = 0;
                    while (true)
                    {
                        iVar4 = this_00.Count;
                        if ((iVar4) <= (iVar14))
                        {
                            break;
                        }
                        pBVar10 = BattlePartyManager.Instance;
                        iVar4 = this_00[iVar14];
                        pBVar11 = pBVar10.GetPawnByUID(iVar4, false);
                        var VVar16 = pBVar11.GetStandTile();
                        bVar2 = pLVar7.Contains(VVar16, BaseUtil.comparerVector2);
                        if (bVar2)
                        {
                            iVar4 = pBVar11.GetUID();
                            bVar2 = pLVar8.Contains(iVar4);
                            if (!(bVar2))
                            {
                                iVar4 = pBVar11.GetUID();
                                pLVar8.Add(iVar4);
                            }
                        }
                        iVar14 = (iVar14) + (1);
                    }
                }
                else if (IVar5 == EAI_SKILL_SOURCE_EXCEPT_TYPE.ONLY_ONE_ACTION_PAWN)
                {
                    pLVar9 = this.NJOPLFPJECE.GetNotDidActionPawnUIDList();
                    iVar4 = this.NJOPLFPJECE.GetMemberCount(true, false);
                    if ((1) < (iVar4))
                    {
                        iVar4 = pLVar9.Count;
                        if ((iVar4) == (1))
                        {
                            iVar4 = pLVar9[0];
                            bVar2 = pLVar8.Contains(iVar4);
                            if (!(bVar2))
                            {
                                iVar4 = pLVar9[0];
                                pLVar8.Add(iVar4);
                            }
                        }
                    }
                }
                iVar13 = (iVar13) + (1);
            }
            iVar13 = 0;
            while (true)
            {
                iVar4 = pLVar8.Count;
                if ((iVar4) <= (iVar13))
                {
                    break;
                }
                iVar4 = pLVar8[iVar13];
                this_00.Remove(iVar4);
                iVar13 = (iVar13) + (1);
            }
        }
        return this_00;
    }

    public bool CheckTargetPriority(List<EAI_SKILL_TARGET_PRIORITY_TYPE> MNOIFEEDIFE, ESKILL_TYPE NLGCCFOANGG)
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        bool bVar2;
        int iVar3;
        int iVar5;
        int uVar6;
        int iVar7;
        int iVar8;
        GameDefine.EDIRECTION GVar9;
        EPARTY_TYPE GVar10;
        int iVar11;
        GameDefine.EFRIEND_FOE_TYPE PIPGNBENFIO;
        ESKILL_TYPE uVar12;
        List<Vector2> pLVar13;
        List<Vector2> this_00;
        List<Vector2> this_01;
        List<int> pLVar14;
        Dictionary<int, int> this_02;
        List<Vector2> pLVar15;
        bool uVar16;
        Stage pSVar17;
        List<int> this_03;
        List<Vector2> pLVar18;
        List<int> pLVar19;
        UPTutorialManager pUVar20;
        BattlePartyManager pBVar21;
        BattlePawn pBVar22;
        List<BattlePawn> pLVar23;
        Pawn pPVar24;
        BattlePawn this_04;
        RandomClass this_05;
        int iVar25;
        int item;
        bool uVar26;
        Vector2 VVar30;

        iVar3 = this.NFPHFNGBNNO.Count;
        if ((iVar3) < (1))
        {
            pLVar14 = new();
            pBVar21 = BattlePartyManager.Instance;
            pBVar22 = pBVar21.GetPawnByUID(this.EOABFILGHGC, false);
            iVar3 = pBVar22.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            pLVar19 = new();
            if ((0) < (iVar3))
            {
                iVar25 = 0;
                do
                {
                    var auStack_158 = pBVar22.GetNormalSkill(iVar25, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    uVar1 = auStack_158.mTargetTypeEnum;
                    DMAOBFPEHBO = auStack_158.mRangeTypeEnum;
                    iVar7 = auStack_158.mTableID;
                    uVar12 = auStack_158.mTypeEnum;
                    if (((((auStack_158.mWaitingCoolTime_Current) < (1)) 
                        && ((auStack_158.mCoolTime_Current) < (1))) 
                        && ((auStack_158.mIsHideSkill) == (false))) 
                        && (((auStack_158.mWaitingCoolTime_Origin) < (1)) 
                        && ((NLGCCFOANGG == ESKILL_TYPE.PASSIVE_USE_NORMAL_SKILL) || ((uVar12) == NLGCCFOANGG))))
                    {
                        pBVar21 = BattlePartyManager.Instance;
                        bVar2 = pBVar21.IsEnoughActionPoint(this.NJOPLFPJECE, this.EOABFILGHGC, true, iVar25, false);
                        if (bVar2)
                        {
                            VVar30 = pBVar22.GetStandTile();
                            GVar9 = pBVar22.GetCurrentDirection();
                            GVar10 = pBVar22.GetPartyType();
                            iVar11 = pBVar22.GetAttackRangeTableID();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GVar9, GVar10, iVar11, false, DMAOBFPEHBO, uVar1);
                            iVar11 = pLVar23.Count;
                            if (((uVar1) == ESKILL_TARGET_TYPE.MY_FRIEND_USER_ENEMY_PARTY_DEAD_MEMBER) && ((iVar11) < (1)))
                            {
                                GVar10 = pBVar22.GetPartyType();
                                PIPGNBENFIO = BattleUtility.IsFriendOrFoe(GVar10, GameDefine.EPARTY_TYPE.USER);
                                pLVar23 = BattleUtility.GetDeadPawnList(PIPGNBENFIO);
                            }
                            iVar8 = 0;
                            while (true)
                            {
                                iVar11 = pLVar23.Count;
                                if ((iVar11) <= (iVar8))
                                {
                                    break;
                                }
                                pPVar24 = pLVar23[iVar8];
                                iVar11 = pPVar24.GetUID();
                                bVar2 = pLVar19.Contains(iVar11);
                                if (!(bVar2))
                                {
                                    pPVar24 = pLVar23[iVar8];
                                    iVar11 = pPVar24.GetUID();
                                    bVar2 = pBVar22.CheckProvocation(iVar11);
                                    if (bVar2)
                                    {
                                        if ((uVar12) != ESKILL_TYPE.DAMAGE)
                                        {
                                            this_04 = pLVar23[iVar8];
                                            bVar2 = this_04.IsExistSpellBySkillTableID(iVar7);
                                            if (bVar2)
                                            {
                                                iVar8 = (iVar8) + (1);
                                                continue;
                                            }
                                        }
                                        pPVar24 = pLVar23[iVar8];
                                        iVar11 = pPVar24.GetUID();
                                        pLVar19.Add(iVar11);
                                    }
                                }
                                iVar8 = (iVar8) + (1);
                            }
                        }
                    }
                    iVar25 = (iVar25) + (1);
                } while ((iVar25) != (iVar3));
            }
            iVar3 = pLVar19.Count;
            if ((iVar3) < (1))
            {
                return false;
            }
            iVar3 = pLVar19.Count;
            if ((0) < (iVar3))
            {
                iVar25 = 0;
                while (true)
                {
                    iVar3 = this.LIMCOEJMNKO.Count;
                    if ((iVar3) <= (iVar25))
                    {
                        break;
                    }
                    iVar3 = this.LIMCOEJMNKO[iVar25];
                    bVar2 = pLVar19.Contains(iVar3);
                    if (!(bVar2))
                    {
                        iVar3 = this.LIMCOEJMNKO[iVar25];
                        bVar2 = pLVar14.Contains(iVar3);
                        if (!(bVar2))
                        {
                            iVar3 = this.LIMCOEJMNKO[iVar25];
                            pLVar14.Add(iVar3);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar3 = pLVar14.Count;
                    pLVar19 = this.LIMCOEJMNKO;
                    if ((iVar3) <= (iVar25))
                    {
                        break;
                    }
                    iVar3 = pLVar14[iVar25];
                    pLVar19.Remove(iVar3);
                    iVar25 = (iVar25) + (1);
                }
                iVar3 = pLVar19.Count;
                if ((iVar3) < (1))
                {
                    return false;
                }
            }
        }
        pLVar13 = new();
        this_00 = new();
        this_01 = new();
        pLVar14 = new();
        iVar25 = 0;
        while (true)
        {
            iVar3 = this.LIMCOEJMNKO.Count;
            if ((iVar3) <= (iVar25))
            {
                break;
            }
            iVar3 = this.LIMCOEJMNKO[iVar25];
            pLVar14.Add(iVar3);
            iVar25 = (iVar25) + (1);
        }
        iVar25 = 0;
        bVar2 = false;
        do
        {
            iVar3 = MNOIFEEDIFE.Count;
            if ((iVar3) <= (iVar25))
            {
                iVar3 = this.NFPHFNGBNNO.Count;
                if ((iVar3) < (1))
                {
                    iVar3 = pLVar14.Count;
                    if ((iVar3) == (1))
                    {
                        iVar3 = 0;
                    }
                    else
                    {
                        iVar3 = pLVar14.Count;
                        if ((iVar3) < (2))
                        {
                            return bVar2;
                        }
                        this_05 = RandomClass.Instance;
                        iVar3 = pLVar14.Count;
                        iVar3 = this_05.Random_BaseInt(0, iVar3, false);
                    }
                    iVar3 = pLVar14[iVar3];
                    this.NJDODOEKPFI = iVar3;
                }
                else if (!bVar2)
                {
                    pUVar20 = UPTutorialManager.Instance;
                    bVar2 = pUVar20.IsRunning;
                    pLVar13 = this.NFPHFNGBNNO;
                    if (bVar2)
                    {
                        iVar3 = 0;
                    }
                    else
                    {
                        iVar3 = Random_BaseInt(0, pLVar13.Count);
                        pLVar13 = this.NFPHFNGBNNO;
                    }
                    VVar30 = pLVar13[iVar3];
                    this.BNGNNHJJPED.x = VVar30.x;
                    this.BNGNNHJJPED.y = VVar30.y;
                }
                return true;
            }
            var IVar4 = MNOIFEEDIFE[iVar25];
            if ((IVar4) != EAI_SKILL_TARGET_PRIORITY_TYPE.ENEMY_IN_RANGE_EMPTY_TILE)
            {
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.CENTER_MAP_EMPTY_TILE)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.FRIEND_OVERLAP_MAX_EMPTY_TILE)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.ENEMY_OUT_RANGE_EMPTY_TILE)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_ROOK)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_BISHOP)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_KING)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_KNIGHT)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_QUEEN)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_FIX)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_ROOK)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_BISHOP)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_KING)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_KNIGHT)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_QUEEN)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_FIX)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                if ((IVar4) == EAI_SKILL_TARGET_PRIORITY_TYPE.ENEMY_ATTACK_RANGE_EMPTY_TILE)
                {
                    goto LAB_018a3ed8;
                }
                IVar4 = MNOIFEEDIFE[iVar25];
                pLVar19 = this.InnerCheckTargetPriority(IVar4, pLVar14);
                iVar3 = pLVar19.Count;
                if ((0) < (iVar3))
                {
                    pLVar14.Clear();
                }
                iVar8 = 0;
                while (true)
                {
                    iVar3 = pLVar19.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        break;
                    }
                    iVar3 = pLVar19[iVar8];
                    pLVar14.Add(iVar3);
                    iVar8 = (iVar8) + (1);
                }
                iVar25 = (iVar25) + (1);
                continue;
            }
        LAB_018a3ed8:
            if (bVar2)
            {
                bVar2 = true;
                iVar3 = this.NFPHFNGBNNO.Count;
                if ((iVar3) < (1))
                {
                    iVar3 = pLVar14.Count;
                    if ((iVar3) == (1))
                    {
                        iVar3 = 0;
                    }
                    else
                    {
                        iVar3 = pLVar14.Count;
                        if ((iVar3) < (2))
                        {
                            return bVar2;
                        }
                        this_05 = RandomClass.Instance;
                        iVar3 = pLVar14.Count;
                        iVar3 = this_05.Random_BaseInt(0, iVar3, false);
                    }
                    iVar3 = pLVar14[iVar3];
                    this.NJDODOEKPFI = iVar3;
                }
                else if (!bVar2)
                {
                    pUVar20 = UPTutorialManager.Instance;
                    bVar2 = pUVar20.IsRunning;
                    pLVar13 = this.NFPHFNGBNNO;
                    if (bVar2)
                    {
                        iVar3 = 0;
                    }
                    else
                    {
                        iVar3 = Random_BaseInt(0, pLVar13.Count);
                        pLVar13 = this.NFPHFNGBNNO;
                    }
                    VVar30 = pLVar13[iVar3];
                    this.BNGNNHJJPED.x = VVar30.x;
                    this.BNGNNHJJPED.y = VVar30.y;
                }
                return true;
            }
            IVar4 = MNOIFEEDIFE[iVar25];
            bVar2 = false;
            pLVar15 = this_00;
            switch (IVar4)
            {
                case EAI_SKILL_TARGET_PRIORITY_TYPE.ENEMY_IN_RANGE_EMPTY_TILE:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        this_00.Add(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    pLVar19 = new();
                    pBVar21 = BattlePartyManager.Instance;
                    GVar10 = this.NJOPLFPJECE.GetPartyType();
                    pLVar19 = pBVar21.GetCurrentRoundFoeAllPawnUIDList(GVar10, false);
                    pLVar13.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = pLVar19.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pBVar21 = BattlePartyManager.Instance;
                        iVar3 = pLVar19[iVar8];
                        pBVar22 = pBVar21.GetPawnByUID(iVar3, false);
                        VVar30 = pBVar22.GetStandTile();
                        GVar9 = pBVar22.GetCurrentDirection();
                        GVar10 = pBVar22.GetPartyType();
                        iVar3 = pBVar22.GetAttackRangeTableID();
                        pLVar18 = BattleUtility.GetAttackRangeTileList(VVar30, GVar9, GVar10, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        iVar5 = 0;
                        while (true)
                        {
                            iVar3 = pLVar18.Count;
                            if ((iVar3) <= (iVar5))
                            {
                                break;
                            }
                            pSVar17 = Stage.Instance;
                            VVar30 = pLVar18[iVar5];
                            iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                            if ((iVar3) < (1))
                            {
                                VVar30 = pLVar18[iVar5];
                                bVar2 = pLVar13.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = pLVar18[iVar5];
                                    pLVar13.Add(VVar30);
                                }
                            }
                            iVar5 = (iVar5) + (1);
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    this_01.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this_00.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this_00[iVar8];
                        bVar2 = pLVar13.Contains(VVar30, BaseUtil.comparerVector2);
                        if (!(bVar2))
                        {
                            VVar30 = this_00[iVar8];
                            bVar2 = this_01.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                            if (!(bVar2))
                            {
                                VVar30 = this_00[iVar8];
                                this_01.Add(VVar30);
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this_01[iVar8];
                        this_00.Remove(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    iVar3 = this_00.Count;
                    if ((0) < (iVar3))
                    {
                        pUVar20 = UPTutorialManager.Instance;
                        bVar2 = pUVar20.IsRunning;
                        if (bVar2)
                        {
                            iVar3 = 0;
                        }
                        else
                        {
                            uVar6 = this_00.Count;
                            iVar3 = Random_BaseInt(0, uVar6);
                        }
                        VVar30 = pLVar15[iVar3];
                        bVar2 = true;
                        this.BNGNNHJJPED = VVar30;
                        iVar25 = (iVar25) + (1);
                        continue;
                    }
                    bVar2 = false;
                    iVar25 = (iVar25) + (1);
                    continue;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.CENTER_MAP_EMPTY_TILE:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        this_00.Add(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this_00.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this_00[iVar8];
                        if ((VVar30.x) < (1.0f))
                        {
                            VVar30 = this_00[iVar8];
                            bVar2 = this_01.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                            if (!(bVar2))
                            {
                                VVar30 = this_00[iVar8];
                                this_01.Add(VVar30);
                            }
                        }
                        else
                        {
                            VVar30 = this_00[iVar8];
                            if ((3.0f) < (VVar30.x))
                            {
                                VVar30 = this_00[iVar8];
                                bVar2 = this_01.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this_00[iVar8];
                                    this_01.Add(VVar30);
                                }
                            } else
                            {
                                VVar30 = this_00[iVar8];
                                if ((VVar30.y) < (1.0f))
                                {
                                    VVar30 = this_00[iVar8];
                                    bVar2 = this_01.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                    if (!(bVar2))
                                    {
                                        VVar30 = this_00[iVar8];
                                        this_01.Add(VVar30);
                                    }
                                } else
                                {
                                    VVar30 = this_00[iVar8];
                                    if ((5.0f) < (VVar30.y))
                                    {
                                        VVar30 = this_00[iVar8];
                                        bVar2 = this_01.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                        if (!(bVar2))
                                        {
                                            VVar30 = this_00[iVar8];
                                            this_01.Add(VVar30);
                                        }
                                    }
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this_01[iVar8];
                        this_00.Remove(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    iVar3 = this_00.Count;
                    if ((0) < (iVar3))
                    {
                        pUVar20 = UPTutorialManager.Instance;
                        bVar2 = pUVar20.IsRunning;
                        if (bVar2)
                        {
                            iVar3 = 0;
                        }
                        else
                        {
                            uVar6 = this_00.Count;
                            iVar3 = Random_BaseInt(0, uVar6);
                        }
                        VVar30 = pLVar15[iVar3];
                        bVar2 = true;
                        this.BNGNNHJJPED = VVar30;
                        iVar25 = (iVar25) + (1);
                        continue;
                    }
                    bVar2 = false;
                    iVar25 = (iVar25) + (1);
                    continue;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.FRIEND_OVERLAP_MAX_EMPTY_TILE:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        this_00.Add(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    iVar3 = this.NJOPLFPJECE.GetMemberCount(false, false);
                    this_02 = new();
                    if ((0) < (iVar3))
                    {
                        iVar8 = 0;
                        do
                        {
                            pBVar22 = this.NJOPLFPJECE.GetMemberByIndex(iVar8, false, false);
                            VVar30 = pBVar22.GetStandTile();
                            GVar9 = pBVar22.GetCurrentDirection();
                            GVar10 = pBVar22.GetPartyType();
                            iVar7 = pBVar22.GetAttackRangeTableID();
                            pLVar15 = BattleUtility.GetAttackRangeTileList(VVar30, GVar9, GVar10, iVar7, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                            iVar5 = 0;
                            while (true)
                            {
                                iVar7 = this_00.Count;
                                if ((iVar7) <= (iVar5))
                                {
                                    break;
                                }
                                VVar30 = this_00[iVar5];
                                bVar2 = pLVar15.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                if (bVar2)
                                {
                                    bVar2 = this_02.ContainsKey(iVar5);
                                    if (bVar2)
                                    {
                                        iVar7 = this_02[iVar5];
                                        this_02[iVar5] = (iVar7) + (1);
                                    }
                                    else
                                    {
                                        this_02.Add(iVar5, 1);
                                    }
                                }
                                iVar5 = (iVar5) + (1);
                            }
                            iVar8 = (iVar8) + (1);
                        } while ((iVar8) != (iVar3));
                    }
                    var auStack_158 = this_02.GetEnumerator();
                    iVar8 = 0;
                    var uStack_b0 = auStack_158;
                    uVar26 = uStack_b0.MoveNext();
                    while (uVar26)
                    {
                        var uStack_88 = uStack_b0.Current;
                        iVar5 = uStack_88.Value;
                        if ((iVar8) < (iVar5))
                        {
                            uStack_88 = uStack_b0.Current;
                            iVar8 = uStack_88.Value;
                        }
                        uVar26 = uStack_b0.MoveNext();
                    }
                    if ((1) < (iVar8))
                    {
                        pLVar15 = new();
                        auStack_158 = this_02.GetEnumerator();
                        uStack_b0 = auStack_158;
                        uVar16 = uStack_b0.MoveNext();
                        while (uVar16)
                        {
                            var uStack_88 = uStack_b0.Current;
                            iVar5 = uStack_88.Value;
                            if ((iVar5) == (iVar8))
                            {
                                uStack_88 = uStack_b0.Current;
                                iVar3 = uStack_88.Key;
                                VVar30 = this_00[iVar3];
                                pLVar15.Add(VVar30);
                            }
                            uVar16 = uStack_b0.MoveNext();
                        }
                        iVar3 = pLVar15.Count;
                        if ((iVar3) < (1))
                        {
                            bVar2 = false;
                            iVar25 = (iVar25) + (1);
                            continue;
                        }
                        pUVar20 = UPTutorialManager.Instance;
                        bVar2 = pUVar20.IsRunning;
                        if (bVar2)
                        {
                            iVar3 = 0;
                            VVar30 = pLVar15[iVar3];
                            bVar2 = true;
                            this.BNGNNHJJPED = VVar30;
                            iVar25 = (iVar25) + (1);
                            continue;
                        }
                        uVar6 = pLVar15.Count;
                        iVar3 = Random_BaseInt(0, uVar6);
                        VVar30 = pLVar15[iVar3];
                        bVar2 = true;
                        this.BNGNNHJJPED = VVar30;
                        iVar25 = (iVar25) + (1);
                        continue;
                    }
                    bVar2 = false;
                    iVar25 = (iVar25) + (1);
                    continue;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.ENEMY_OUT_RANGE_EMPTY_TILE:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        this_00.Add(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    pBVar21 = BattlePartyManager.Instance;
                    GVar10 = this.NJOPLFPJECE.GetPartyType();
                    pLVar19 = pBVar21.GetCurrentRoundFoeAllPawnUIDList(GVar10, false);
                    pLVar13.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = pLVar19.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pBVar21 = BattlePartyManager.Instance;
                        iVar3 = pLVar19[iVar8];
                        pBVar22 = pBVar21.GetPawnByUID(iVar3, false);
                        VVar30 = pBVar22.GetStandTile();
                        GVar9 = pBVar22.GetCurrentDirection();
                        GVar10 = pBVar22.GetPartyType();
                        iVar3 = pBVar22.GetAttackRangeTableID();
                        pLVar18 = BattleUtility.GetAttackRangeTileList(VVar30, GVar9, GVar10, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        iVar5 = 0;
                        while (true)
                        {
                            iVar3 = pLVar18.Count;
                            if ((iVar3) <= (iVar5))
                            {
                                break;
                            }
                            pSVar17 = Stage.Instance;
                            VVar30 = pLVar18[iVar5];
                            iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                            if ((iVar3) < (1))
                            {
                                VVar30 = pLVar18[iVar5];
                                bVar2 = pLVar13.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = pLVar18[iVar5];
                                    pLVar13.Add(VVar30);
                                }
                            }
                            iVar5 = (iVar5) + (1);
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    this_01.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this_00.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this_00[iVar8];
                        bVar2 = pLVar13.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                        if (bVar2)
                        {
                            VVar30 = this_00[iVar8];
                            bVar2 = this_01.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                            if (!(bVar2))
                            {
                                VVar30 = this_00[iVar8];
                                this_01.Add(VVar30);
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        VVar30 = this_01[iVar8];
                        this_00.Remove(VVar30);
                        iVar8 = (iVar8) + (1);
                    }
                    iVar3 = this_00.Count;
                    if ((0) < (iVar3))
                    {
                        pUVar20 = UPTutorialManager.Instance;
                        bVar2 = pUVar20.IsRunning;
                        if (bVar2)
                        {
                            iVar3 = 0;
                        }
                        else
                        {
                            uVar6 = this_00.Count;
                            iVar3 = Random_BaseInt(0, uVar6);
                        }
                        VVar30 = pLVar15[iVar3];
                        bVar2 = true;
                        this.BNGNNHJJPED = VVar30;
                        iVar25 = (iVar25) + (1);
                        continue;
                    }
                    bVar2 = false;
                    iVar25 = (iVar25) + (1);
                    continue;
                default:
                    iVar25 = (iVar25) + (1);
                    continue;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_ROOK:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x65, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_BISHOP:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x66, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_KING:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x67, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_KNIGHT:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x68, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_QUEEN:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x69, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_FIX:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x2c3, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_ROOK:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x65, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.MY_FRIEND);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_BISHOP:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x66, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.MY_FRIEND);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_KING:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x67, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.MY_FRIEND);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_KNIGHT:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x68, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.MY_FRIEND);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_QUEEN:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x69, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.MY_FRIEND);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_FIX:
                    this_00.Clear();
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        iVar3 = pSVar17.GetCurrentMapTile(VVar30);
                        if ((iVar3) < (1))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            GVar10 = this.NJOPLFPJECE.GetPartyType();
                            pLVar23 = BattleUtility.GetTargetListInRange(VVar30, GameDefine.EDIRECTION.DIRECTION_UP, GVar10, 0x2c3, false, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.MY_FRIEND);
                            iVar3 = pLVar23.Count;
                            if ((0) < (iVar3))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar30 = this.NFPHFNGBNNO[iVar8];
                                    this_00.Add(VVar30);
                                }
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    break;
                case EAI_SKILL_TARGET_PRIORITY_TYPE.ENEMY_ATTACK_RANGE_EMPTY_TILE:
                    this_00.Clear();
                    pLVar19 = new();
                    pBVar21 = BattlePartyManager.Instance;
                    GVar10 = this.NJOPLFPJECE.GetPartyType();
                    this_03 = pBVar21.GetCurrentRoundFoeAllPawnUIDList(GVar10, false);
                    iVar8 = 0;
                    while (true)
                    {
                        iVar3 = this.NFPHFNGBNNO.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        pBVar21 = BattlePartyManager.Instance;
                        pBVar22 = pBVar21.GetPawnByUID(this.EOABFILGHGC, false);
                        VVar30 = this.NFPHFNGBNNO[iVar8];
                        GVar9 = pBVar22.GetCurrentDirection();
                        GVar10 = pBVar22.GetPartyType();
                        iVar3 = pBVar22.GetAttackRangeTableID();
                        pLVar18 = BattleUtility.GetAttackRangeTileList(VVar30, GVar9, GVar10, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        iVar5 = 0;
                        item = 0;
                        while (true)
                        {
                            iVar3 = this_03.Count;
                            if ((iVar3) <= (iVar5))
                            {
                                break;
                            }
                            pBVar21 = BattlePartyManager.Instance;
                            iVar3 = this_03[iVar5];
                            pBVar22 = pBVar21.GetPawnByUID(iVar3, false);
                            VVar30 = pBVar22.GetStandTile();
                            bVar2 = pLVar18.Contains<Vector2>(VVar30, BaseUtil.comparerVector2);
                            item = (item) + (bVar2 ? 1 : 0);
                            iVar5 = (iVar5) + (1);
                        }
                        if ((0) < (item))
                        {
                            VVar30 = this.NFPHFNGBNNO[iVar8];
                            bVar2 = this_00.Contains(VVar30, BaseUtil.comparerVector2);
                            if (!(bVar2))
                            {
                                VVar30 = this.NFPHFNGBNNO[iVar8];
                                this_00.Add(VVar30);
                                pLVar19.Add(item);
                            }
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    iVar3 = this_00.Count;
                    if ((iVar3) < (1))
                    {
                        bVar2 = false;
                        iVar25 = (iVar25) + (1);
                        continue;
                    }
                    iVar8 = 0;
                    iVar3 = 0;
                    while (true)
                    {
                        iVar7 = pLVar19.Count;
                        if ((iVar7) <= (iVar8))
                        {
                            break;
                        }
                        iVar7 = pLVar19[iVar8];
                        if ((iVar3) < (iVar7))
                        {
                            iVar3 = pLVar19[iVar8];
                        }
                        iVar8 = (iVar8) + (1);
                    }
                    iVar8 = pLVar19.Count;
                    while (-1 < --iVar8)
                    {
                        iVar7 = pLVar19[iVar8];
                        if ((iVar7) < (iVar3))
                        {
                            this_00.RemoveAt(iVar8);
                            pLVar19.RemoveAt(iVar8);
                        }
                    }
                    pUVar20 = UPTutorialManager.Instance;
                    bVar2 = pUVar20.IsRunning;
                    if (bVar2)
                    {
                        iVar3 = 0;
                        VVar30 = pLVar15[iVar3];
                        bVar2 = true;
                        this.BNGNNHJJPED = VVar30;
                        iVar25 = (iVar25) + (1);
                        continue;
                    }
                    uVar6 = this_00.Count;
                    iVar3 = Random_BaseInt(0, uVar6);
                    VVar30 = pLVar15[iVar3];
                    bVar2 = true;
                    this.BNGNNHJJPED = VVar30;
                    iVar25 = (iVar25) + (1);
                    continue;
            }
            iVar3 = this_00.Count;
            if ((iVar3) < (1))
            {
                bVar2 = false;
            }
            else
            {
                pUVar20 = UPTutorialManager.Instance;
                bVar2 = pUVar20.IsRunning;
                if (bVar2)
                {
                    iVar3 = 0;
                }
                else
                {
                    uVar6 = this_00.Count;
                    iVar3 = Random_BaseInt(0, uVar6);
                }
                VVar30 = pLVar15[iVar3];
                bVar2 = true;
                this.BNGNNHJJPED = VVar30;
            }
            iVar25 = (iVar25) + (1);
        } while (true);
    }

    public bool CheckHaveSkill_TargetPawn(ESKILL_TYPE NLGCCFOANGG)
    {
        Dictionary<int, List<int>> ppDVar1;
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar2;
        ESKILL_TYPE uVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        BattlePawn this_00;
        BattlePartyManager pBVar8;
        BattlePawn this_01;
        BattlePawnStatus this_02;
        List<BattlePawn> this_03;
        List<int> pLVar9;
        Pawn this_04;
        List<int> pLVar10;
        bool uVar11;
        List<int> this_05;
        BattleParty pBVar12;
        Dictionary<int, List<int>> pDVar13;
        int iVar14;
        int IDMNGAEOCBB;
        int iVar15;
        Vector2 VVar17;
        Dictionary<int, List<int>>.Enumerator pDStack_a0;

        iVar5 = this.NJOPLFPJECE.GetMemberCount(false, false);
        if ((0) < (iVar5))
        {
            iVar14 = 0;
            ppDVar1 = this.OJBDBCNOFGB;
            do
            {
                this_00 = this.NJOPLFPJECE.GetMemberByIndex(iVar14, false, false);
                pBVar12 = this.NJOPLFPJECE;
                iVar6 = this_00.GetUID();
                bVar4 = pBVar12.IsContains_DidActionPawnUIDList(iVar6);
                if (!(bVar4))
                {
                    bVar4 = this_00.IsCanUseSkill(false, false);
                    if (bVar4)
                    {
                        iVar6 = this_00.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if ((0) < (iVar6))
                        {
                            IDMNGAEOCBB = 0;
                            do
                            {
                                var auStack_158 = this_00.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                uVar3 = auStack_158.mTypeEnum;
                                uVar2 = auStack_158.mTargetTypeEnum;
                                DMAOBFPEHBO = auStack_158.mRangeTypeEnum;
                                if (((((auStack_158.mWaitingCoolTime_Current) < (1)) 
                                    && ((auStack_158.mCoolTime_Current) < (1))) 
                                    && ((auStack_158.mIsHideSkill) == (false))) 
                                    && (((auStack_158.mWaitingCoolTime_Origin) < (1)) 
                                    && ((NLGCCFOANGG == ESKILL_TYPE.PASSIVE_USE_NORMAL_SKILL) || ((auStack_158.mTypeEnum) == NLGCCFOANGG))))
                                {
                                    pBVar8 = BattlePartyManager.Instance;
                                    pBVar12 = this.NJOPLFPJECE;
                                    iVar7 = this_00.GetUID();
                                    bVar4 = pBVar8.IsEnoughActionPoint(pBVar12, iVar7, true, IDMNGAEOCBB, false);
                                    if (bVar4)
                                    {
                                        if ((uVar3) < ESKILL_TYPE.REVIVAL)
                                        {
                                            VVar17 = this_00.GetStandTile();
                                            KDKICOPMFKN = this_00.GetCurrentDirection();
                                            KJOBEDEELDL = this_00.GetPartyType();
                                            iVar7 = this_00.GetAttackRangeTableID();
                                            this_03 = BattleUtility.GetTargetListInRange(VVar17, KDKICOPMFKN, KJOBEDEELDL, iVar7, false, DMAOBFPEHBO, uVar2);
                                            pLVar9 = new();
                                            iVar15 = 0;
                                            while (true)
                                            {
                                                iVar7 = this_03.Count;
                                                if ((iVar7) <= (iVar15))
                                                {
                                                    break;
                                                }
                                                this_04 = this_03[iVar15];
                                                iVar7 = this_04.GetUID();
                                                pLVar9.Add(iVar7);
                                                iVar15 = (iVar15) + (1);
                                            }
                                            iVar15 = 0;
                                            while (true)
                                            {
                                                iVar7 = pLVar9.Count;
                                                if ((iVar7) <= (iVar15))
                                                {
                                                    break;
                                                }
                                                pLVar10 = this.LIMCOEJMNKO;
                                                iVar7 = pLVar9[iVar15];
                                                bVar4 = pLVar10.Contains(iVar7);
                                                if (bVar4)
                                                {
                                                    pDVar13 = ppDVar1;
                                                    iVar7 = this_00.GetUID();
                                                    bVar4 = pDVar13.ContainsKey(iVar7);
                                                    if (bVar4)
                                                    {
                                                        pDVar13 = ppDVar1;
                                                        iVar7 = this_00.GetUID();
                                                        pLVar10 = pDVar13[iVar7];
                                                        iVar7 = pLVar9[iVar15];
                                                        bVar4 = pLVar10.Contains(iVar7);
                                                        if (!(bVar4))
                                                        {
                                                            iVar7 = pLVar9[iVar15];
                                                            pLVar10.Add(iVar7);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        pLVar10 = new();
                                                        iVar7 = pLVar9[iVar15];
                                                        pLVar10.Add(iVar7);
                                                        pDVar13 = ppDVar1;
                                                        iVar7 = this_00.GetUID();
                                                        pDVar13.Add(iVar7, pLVar10);
                                                    }
                                                }
                                                iVar15 = (iVar15) + (1);
                                            }
                                        }
                                        else
                                        {
                                            iVar15 = 0;
                                            while (true)
                                            {
                                                iVar7 = this.LIMCOEJMNKO.Count;
                                                if ((iVar7) <= (iVar15))
                                                {
                                                    break;
                                                }
                                                pBVar8 = BattlePartyManager.Instance;
                                                iVar7 = this.LIMCOEJMNKO[iVar15];
                                                this_01 = pBVar8.GetPawnByUID(iVar7, false);
                                                this_02 = this_01.GetStatus();
                                                iVar7 = this_02.GetHPValue_Current();
                                                if ((iVar7) < (1))
                                                {
                                                    pDVar13 = ppDVar1;
                                                    iVar7 = this_00.GetUID();
                                                    bVar4 = pDVar13.ContainsKey(iVar7);
                                                    if (bVar4)
                                                    {
                                                        pDVar13 = ppDVar1;
                                                        iVar7 = this_00.GetUID();
                                                        pLVar9 = pDVar13[iVar7];
                                                        iVar7 = this.LIMCOEJMNKO[iVar15];
                                                        bVar4 = pLVar9.Contains(iVar7);
                                                        if (!(bVar4))
                                                        {
                                                            iVar7 = this.LIMCOEJMNKO[iVar15];
                                                            pLVar9.Add(iVar7);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        pLVar9 = new();
                                                        iVar7 = this.LIMCOEJMNKO[iVar15];
                                                        pLVar9.Add(iVar7);
                                                        pDVar13 = ppDVar1;
                                                        iVar7 = this_00.GetUID();
                                                        pDVar13.Add(iVar7, pLVar9);
                                                    }
                                                }
                                                iVar15 = (iVar15) + (1);
                                            }
                                        }
                                    }
                                }
                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                            } while ((IDMNGAEOCBB) != (iVar6));
                        }
                    }
                }
                iVar14 = (iVar14) + (1);
            } while ((iVar14) != (iVar5));
        }
        var auStack_158_1 = this.OJBDBCNOFGB.GetEnumerator();
        pDStack_a0 = auStack_158_1;
        pLVar9 = new();
        pLVar10 = new();
        uVar11 = pDStack_a0.MoveNext();
        while (uVar11)
        {
            var auStack_b0 = pDStack_a0.Current;
            this_05 = auStack_b0.Value;
            iVar14 = 0;
            while (true)
            {
                iVar5 = this_05.Count;
                if ((iVar5) <= (iVar14))
                {
                    break;
                }
                iVar5 = this_05[iVar14];
                bVar4 = pLVar9.Contains(iVar5);
                if (!(bVar4))
                {
                    iVar5 = this_05[iVar14];
                    pLVar9.Add(iVar5);
                }
                iVar14 = (iVar14) + (1);
            }
            uVar11 = pDStack_a0.MoveNext();
        }
        iVar14 = 0;
        while (true)
        {
            iVar5 = this.LIMCOEJMNKO.Count;
            if ((iVar5) <= (iVar14))
            {
                iVar14 = 0;
                while (true)
                {
                    iVar5 = pLVar10.Count;
                    pLVar9 = this.LIMCOEJMNKO;
                    if ((iVar5) <= (iVar14))
                    {
                        iVar5 = pLVar9.Count;
                        return (0) < (iVar5);
                    }
                    iVar5 = pLVar10[iVar14];
                    if ((pLVar9) == (null))
                    {
                        break;
                    }
                    bVar4 = pLVar9.Contains(iVar5);
                    if (bVar4)
                    {
                        pLVar9 = this.LIMCOEJMNKO;
                        iVar5 = pLVar10[iVar14];
                        pLVar9.Remove(iVar5);
                    }
                    iVar14 = (iVar14) + (1);
                }
            }
            iVar5 = this.LIMCOEJMNKO[iVar14];
            if ((pLVar9) == (null))
            {
                break;
            }
            bVar4 = pLVar9.Contains(iVar5);
            if (!(bVar4))
            {
                iVar5 = this.LIMCOEJMNKO[iVar14];
                bVar4 = pLVar10.Contains(iVar5);
                if (!(bVar4))
                {
                    iVar5 = this.LIMCOEJMNKO[iVar14];
                    pLVar10.Add(iVar5);
                }
            }
            iVar14 = (iVar14) + (1);
        }
        return false;
    }

    public bool CheckHaveSkill_TargetTile(ESKILL_TYPE NLGCCFOANGG)
    {
        Dictionary<int, List<Vector2>> ppDVar1;
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        BattlePawn this_00;
        BattlePartyManager this_01;
        List<Vector2> pLVar7;
        Stage this_02;
        List<Vector2> pLVar8;
        bool uVar9;
        List<Vector2> this_03;
        BattleParty pBVar10;
        Dictionary<int, List<Vector2>> pDVar11;
        int iVar12;
        int IDMNGAEOCBB;
        int index;
        Vector2 VVar14;
        Dictionary<int, List<Vector2>>.Enumerator pDStack_a0;

        iVar4 = this.NJOPLFPJECE.GetMemberCount(false, false);
        if ((0) < (iVar4))
        {
            ppDVar1 = this.CBMGIHBOPDL;
            iVar12 = 0;
            do
            {
                this_00 = this.NJOPLFPJECE.GetMemberByIndex(iVar12, false, false);
                pBVar10 = this.NJOPLFPJECE;
                iVar5 = this_00.GetUID();
                bVar3 = pBVar10.IsContains_DidActionPawnUIDList(iVar5);
                if (!(bVar3))
                {
                    bVar3 = this_00.IsCanUseSkill(false, false);
                    if (bVar3)
                    {
                        iVar5 = this_00.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if ((0) < (iVar5))
                        {
                            IDMNGAEOCBB = 0;
                            do
                            {
                                var auStack_158 = this_00.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                uVar2 = auStack_158.mTargetTypeEnum;
                                DMAOBFPEHBO = auStack_158.mRangeTypeEnum;
                                if (((((auStack_158.mWaitingCoolTime_Current) < (1))
                                    && ((auStack_158.mCoolTime_Current) < (1)))
                                    && ((auStack_158.mIsHideSkill) == (false)))
                                    && (((auStack_158.mWaitingCoolTime_Origin) < (1))
                                    && ((NLGCCFOANGG == ESKILL_TYPE.PASSIVE_USE_NORMAL_SKILL) || ((auStack_158.mTypeEnum) == NLGCCFOANGG))))
                                {
                                    this_01 = BattlePartyManager.Instance;
                                    pBVar10 = this.NJOPLFPJECE;
                                    iVar6 = this_00.GetUID();
                                    bVar3 = this_01.IsEnoughActionPoint(pBVar10, iVar6, true, IDMNGAEOCBB, false);
                                    if (bVar3)
                                    {
                                        VVar14 = this_00.GetStandTile();
                                        KDKICOPMFKN = this_00.GetCurrentDirection();
                                        KJOBEDEELDL = this_00.GetPartyType();
                                        iVar6 = this_00.GetAttackRangeTableID();
                                        pLVar7 = BattleUtility.GetAttackRangeTileList(VVar14, KDKICOPMFKN, KJOBEDEELDL, iVar6, false, DMAOBFPEHBO, uVar2, false, true);
                                        index = 0;
                                        while (true)
                                        {
                                            iVar6 = pLVar7.Count;
                                            if ((iVar6) <= (index))
                                            {
                                                break;
                                            }
                                            this_02 = Stage.Instance;
                                            VVar14 = pLVar7[index];
                                            iVar6 = this_02.GetCurrentMapTile(VVar14);
                                            if ((iVar6) < (1))
                                            {
                                                pLVar8 = this.NFPHFNGBNNO;
                                                VVar14 = pLVar7[index];
                                                bVar3 = pLVar8.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                                                if (bVar3)
                                                {
                                                    pDVar11 = ppDVar1;
                                                    iVar6 = this_00.GetUID();
                                                    bVar3 = pDVar11.ContainsKey(iVar6);
                                                    if (bVar3)
                                                    {
                                                        pDVar11 = ppDVar1;
                                                        iVar6 = this_00.GetUID();
                                                        pLVar8 = pDVar11[iVar6];
                                                        VVar14 = pLVar7[index];
                                                        bVar3 = pLVar8.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                                                        if (!(bVar3))
                                                        {
                                                            VVar14 = pLVar7[index];
                                                            pLVar8.Add(VVar14);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        pLVar8 = new();
                                                        VVar14 = pLVar7[index];
                                                        pLVar8.Add(VVar14);
                                                        pDVar11 = ppDVar1;
                                                        iVar6 = this_00.GetUID();
                                                        pDVar11.Add(iVar6, pLVar8);
                                                    }
                                                }
                                            }
                                            index = (index) + (1);
                                        }
                                    }
                                }
                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                            } while ((IDMNGAEOCBB) != (iVar5));
                        }
                    }
                }
                iVar12 = (iVar12) + (1);
            } while ((iVar12) != (iVar4));
        }
        var auStack_158_1 = this.CBMGIHBOPDL.GetEnumerator();
        pDStack_a0 = auStack_158_1;
        pLVar7 = new();
        pLVar8 = new();
        uVar9 = pDStack_a0.MoveNext();
        while (uVar9)
        {
            var auStack_b0 = pDStack_a0.Current;
            this_03 = auStack_b0.Value;
            iVar12 = 0;
            while (true)
            {
                iVar4 = this_03.Count;
                if ((iVar4) <= (iVar12))
                {
                    break;
                }
                VVar14 = this_03[iVar12];
                bVar3 = pLVar7.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                if (!(bVar3))
                {
                    VVar14 = this_03[iVar12];
                    pLVar7.Add(VVar14);
                }
                iVar12 = (iVar12) + (1);
            }
            uVar9 = pDStack_a0.MoveNext();
        }
        iVar12 = 0;
        do
        {
            iVar4 = this.NFPHFNGBNNO.Count;
            if ((iVar4) <= (iVar12))
            {
                iVar12 = 0;
                do
                {
                    iVar4 = pLVar8.Count;
                    pLVar7 = this.NFPHFNGBNNO;
                    if ((iVar4) <= (iVar12))
                    {
                        iVar4 = pLVar7.Count;
                        return (0) < (iVar4);
                    }
                    VVar14 = pLVar8[iVar12];
                    bVar3 = pLVar7.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                    if (bVar3)
                    {
                        pLVar7 = this.NFPHFNGBNNO;
                        VVar14 = pLVar8[iVar12];
                        pLVar7.Remove(VVar14);
                    }
                    iVar12 = (iVar12) + (1);
                } while (true);
            }
            VVar14 = this.NFPHFNGBNNO[iVar12];
            bVar3 = pLVar7.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
            if (!(bVar3))
            {
                VVar14 = this.NFPHFNGBNNO[iVar12];
                bVar3 = pLVar8.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                if (!(bVar3))
                {
                    VVar14 = this.NFPHFNGBNNO[iVar12];
                    pLVar8.Add(VVar14);
                }
            }
            iVar12 = (iVar12) + (1);
        } while (true);
    }

    public bool CheckWaitingCoolTimeSkill_AllRange()
    {
        bool bVar1;
        EPARTY_TYPE ALPCFOBOJJK;
        int iVar2;
        BattlePartyManager pBVar3;
        List<int> this_00;
        BattlePawn this_01;
        int index;
        BattlePawnSkillStr GStack_108;

        pBVar3 = BattlePartyManager.Instance;
        ALPCFOBOJJK = this.NJOPLFPJECE.GetPartyType();
        this_00 = pBVar3.GetCurrentRoundFoeAllPawnUIDList(ALPCFOBOJJK, false);
        index = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this_00[index];
            this_01 = pBVar3.GetPawnByUID(iVar2, false);
            bVar1 = this_01 != null;
            if (bVar1)
            {
                bVar1 = this_01.IsActiveWaitingCoolSkill();
                if (bVar1)
                {
                    GStack_108 = this_01.GetWaitingCoolTimeSkill();
                    if ((GStack_108.mRangeTypeEnum) == ESKILL_RANGE_TYPE.ALL)
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public List<int> Filter_BossCharacter()
    {
        int iVar1;
        ECHARACTER_TYPE GVar2;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<int> pLVar3;
        int index;

        iVar1 = this.BEOKLGGGAKM.Count;
        if ((iVar1) < (1))
        {
            pLVar3 = null;
        }
        else
        {
            this_00 = new();
            index = 0;
            do
            {
                iVar1 = this.BEOKLGGGAKM.Count;
                if ((iVar1) <= (index))
                {
                    iVar1 = this_00.Count;
                    pLVar3 = null;
                    if ((0) < (iVar1))
                    {
                        pLVar3 = this_00;
                    }
                    return pLVar3;
                }
                this_01 = BattlePartyManager.Instance;
                iVar1 = this.BEOKLGGGAKM[index];
                this_02 = this_01.GetPawnByUID(iVar1, false);
                GVar2 = this_02.GetCharacterTypeEnum();
                index = (index) + (1);
            } while (GVar2 != (GameDefine.ECHARACTER_TYPE.BOSS));
            iVar1 = this_02.GetUID();
            this_00.Add(iVar1);
            iVar1 = this_00.Count;
            pLVar3 = null;
            if ((0) < (iVar1))
            {
                pLVar3 = this_00;
            }
        }
        return pLVar3;
    }

    public List<Vector2> Filter_CanAttackPriorityTargetNextTurn(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        int iVar5;
        List<Vector2> pLVar6;
        List<Vector2> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<Vector2> this_03;
        List<Vector2> this_04;
        Stage pSVar7;
        List<BattlePawn> this_05;
        List<BattlePawn> this_06;
        Pawn this_07;
        BattlePawn this_08;
        BattlePawnStatus this_09;
        BattlePawn pDVar8;
        int iVar9;
        int index;
        Vector2 VVar10;

        pLVar6 = new();
        this_00 = new();
        pLVar6.Clear();
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPawnByUID(PFHNJGECLJK, false);
        VVar10 = this_02.GetStandTile();
        GVar2 = this_02.GetCurrentDirection();
        GVar3 = this_02.GetPartyType();
        iVar4 = this_02.GetAttackRangeTableID();
        this_03 = BattleUtility.GetAttackRangeTileList(VVar10, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        this_04 = new();
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            pSVar7 = Stage.Instance;
            VVar10 = this_03[iVar9];
            iVar4 = pSVar7.GetCurrentMapTile(VVar10);
            if ((0) < (iVar4))
            {
                VVar10 = this_03[iVar9];
                this_04.Add(VVar10);
            }
            iVar9 = (iVar9) + (1);
        }
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_04.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            VVar10 = this_04[iVar9];
            this_03.Remove(VVar10);
            iVar9 = (iVar9) + (1);
        }
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            pSVar7 = Stage.Instance;
            VVar10 = this_03[iVar9];
            iVar4 = pSVar7.GetCurrentMapTile(VVar10);
            if ((iVar4) < (1))
            {
                VVar10 = this_03[iVar9];
                bVar1 = pLVar6.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar10 = this_03[iVar9];
                    pLVar6.Add(VVar10);
                }
            }
            iVar9 = (iVar9) + (1);
        }
        iVar9 = 0;
        while (true)
        {
            iVar4 = pLVar6.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            VVar10 = pLVar6[iVar9];
            GVar2 = this_02.GetCurrentDirection();
            GVar3 = this_02.GetPartyType();
            iVar4 = this_02.GetAttackRangeTableID();
            this_05 = BattleUtility.GetTargetListInRange(VVar10, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
            this_06 = new();
            iVar4 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
            if ((0) < (iVar4))
            {
                index = 0;
                while (true)
                {
                    iVar4 = this_05.Count;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    this_07 = this_05[index];
                    iVar4 = this_07.GetUID();
                    iVar5 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
                    if ((iVar4) == (iVar5))
                    {
                        this_08 = this_05[index];
                        this_09 = this_08.GetStatus();
                        iVar4 = this_09.GetHPValue_Current();
                        if ((0) < (iVar4))
                        {
                            pDVar8 = this_05[index];
                            bVar1 = this_06.Contains(pDVar8);
                            if (!(bVar1))
                            {
                                pDVar8 = this_05[index];
                                this_06.Add(pDVar8);
                            }
                        }
                    }
                    index = (index) + (1);
                }
            }
            iVar4 = this_06.Count;
            if ((0) < (iVar4))
            {
                VVar10 = pLVar6[iVar9];
                bVar1 = this_00.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar10 = pLVar6[iVar9];
                    this_00.Add(VVar10);
                }
            }
            iVar9 = (iVar9) + (1);
        }
        pLVar6 = new();
        iVar9 = 0;
        do
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar9))
            {
                return pLVar6;
            }
            VVar10 = this_03[iVar9];
            bVar1 = this_00.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
            if (bVar1)
            {
                VVar10 = this_03[iVar9];
                bVar1 = pLVar6.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar10 = this_03[iVar9];
                    pLVar6.Add(VVar10);
                }
            }
            iVar9 = (iVar9) + (1);
        } while (true);
    }

    public List<Vector2> Filter_CanCoopNextTurn(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        ECHARACTER_TYPE GVar5;
        int iVar6;
        List<Vector2> pLVar7;
        List<Vector2> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<Vector2> this_03;
        List<Vector2> this_04;
        Stage pSVar8;
        List<BattlePawn> pLVar9;
        List<BattlePawn> this_05;
        BattlePawnStatus this_06;
        BattlePawn pBVar10;
        BattlePawn pDVar11;
        int iVar12;
        int iVar13;
        int index;
        Vector2 VVar14;

        pLVar7 = new();
        this_00 = new();
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPawnByUID(PFHNJGECLJK, false);
        VVar14 = this_02.GetStandTile();
        GVar2 = this_02.GetCurrentDirection();
        GVar3 = this_02.GetPartyType();
        iVar4 = this_02.GetAttackRangeTableID();
        this_03 = BattleUtility.GetAttackRangeTileList(VVar14, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        this_04 = new();
        iVar12 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar12))
            {
                break;
            }
            pSVar8 = Stage.Instance;
            VVar14 = this_03[iVar12];
            iVar4 = pSVar8.GetCurrentMapTile(VVar14);
            if ((0) < (iVar4))
            {
                VVar14 = this_03[iVar12];
                this_04.Add(VVar14);
            }
            iVar12 = (iVar12) + (1);
        }
        iVar12 = 0;
        while (true)
        {
            iVar4 = this_04.Count;
            if ((iVar4) <= (iVar12))
            {
                break;
            }
            VVar14 = this_04[iVar12];
            this_03.Remove(VVar14);
            iVar12 = (iVar12) + (1);
        }
        iVar12 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar12))
            {
                break;
            }
            pSVar8 = Stage.Instance;
            VVar14 = this_03[iVar12];
            iVar4 = pSVar8.GetCurrentMapTile(VVar14);
            if ((iVar4) < (1))
            {
                VVar14 = this_03[iVar12];
                bVar1 = pLVar7.Contains(VVar14, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar14 = this_03[iVar12];
                    pLVar7.Add(VVar14);
                }
            }
            iVar12 = (iVar12) + (1);
        }
        iVar12 = 0;
        do
        {
            iVar4 = pLVar7.Count;
            if ((iVar4) <= (iVar12))
            {
                pLVar7 = new();
                iVar12 = 0;
                do
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (iVar12))
                    {
                        return pLVar7;
                    }
                    VVar14 = this_03[iVar12];
                    bVar1 = this_00.Contains(VVar14, BaseUtil.comparerVector2);
                    if (bVar1)
                    {
                        VVar14 = this_03[iVar12];
                        bVar1 = pLVar7.Contains(VVar14, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar14 = this_03[iVar12];
                            pLVar7.Add(VVar14);
                        }
                    }
                    iVar12 = (iVar12) + (1);
                } while (true);
            }
            VVar14 = pLVar7[iVar12];
            GVar2 = this_02.GetCurrentDirection();
            GVar3 = this_02.GetPartyType();
            iVar4 = this_02.GetAttackRangeTableID();
            pLVar9 = BattleUtility.GetTargetListInRange(VVar14, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
            this_05 = new();
            iVar13 = 0;
            while (true)
            {
                iVar4 = pLVar9.Count;
                if ((iVar4) <= (iVar13))
                {
                    break;
                }
                pBVar10 = pLVar9[iVar13];
                GVar5 = pBVar10.GetCharacterTypeEnum();
                if (GVar5 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                {
                    pBVar10 = pLVar9[iVar13];
                    iVar4 = pBVar10.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if ((0) < (iVar4))
                    {
                        pBVar10 = pLVar9[iVar13];
                        this_06 = pBVar10.GetStatus();
                        iVar4 = this_06.GetHPValue_Current();
                        if ((0) < (iVar4))
                        {
                            pDVar11 = pLVar9[iVar13];
                            bVar1 = this_05.Contains(pDVar11);
                            if (!(bVar1))
                            {
                                pDVar11 = pLVar9[iVar13];
                                this_05.Add(pDVar11);
                            }
                        }
                        iVar13 = (iVar13) + (1);
                        continue;
                    }
                }
                else
                {
                    pBVar10 = pLVar9[iVar13];
                    this_06 = pBVar10.GetStatus();
                    iVar4 = this_06.GetHPValue_Current();
                    if ((0) < (iVar4))
                    {
                        pDVar11 = pLVar9[iVar13];
                        bVar1 = this_05.Contains(pDVar11);
                        if (!(bVar1))
                        {
                            pDVar11 = pLVar9[iVar13];
                            this_05.Add(pDVar11);
                        }
                    }
                }
                iVar13 = (iVar13) + (1);
            }
            iVar4 = this.NJOPLFPJECE.GetMemberCount(false, false);
            if ((0) < (iVar4))
            {
                iVar13 = 0;
                do
                {
                    pBVar10 = this.NJOPLFPJECE.GetMemberByIndex(iVar13, false, false);
                    bVar1 = pBVar10 == this_02;
                    if (!(bVar1))
                    {
                        VVar14 = pBVar10.GetStandTile();
                        GVar2 = pBVar10.GetCurrentDirection();
                        GVar3 = pBVar10.GetPartyType();
                        iVar6 = pBVar10.GetAttackRangeTableID();
                        pLVar9 = BattleUtility.GetTargetListInRange(VVar14, GVar2, GVar3, iVar6, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                        index = 0;
                        while (true)
                        {
                            iVar6 = this_05.Count;
                            if ((iVar6) <= (index))
                            {
                                break;
                            }
                            pDVar11 = this_05[index];
                            bVar1 = pLVar9.Contains(pDVar11);
                            index = (index) + (1);
                            if (bVar1)
                            {
                                VVar14 = pLVar7[iVar12];
                                bVar1 = this_00.Contains(VVar14, BaseUtil.comparerVector2);
                                if (!(bVar1))
                                {
                                    VVar14 = pLVar7[iVar12];
                                    this_00.Add(VVar14);
                                }
                                goto LAB_01895668;
                            }
                        }
                    }
                    iVar13 = (iVar13) + (1);
                } while ((iVar13) < (iVar4));
            }
        LAB_01895668:
            iVar12 = (iVar12) + (1);
        } while (true);
    }

    public List<int> Filter_CanMoveMember()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<Vector2> this_03;
        Stage this_04;
        List<int> this_05;
        int iVar3;
        int index;
        Vector2 VVar4;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            this_05 = null;
        }
        else
        {
            this_00 = new();
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar3];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.MUTATION, false);
                if (!(bVar1))
                {
                    bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.SILENT, false);
                    if (!(bVar1))
                    {
                        VVar4 = this_02.GetStandTile();
                        KDKICOPMFKN = this_02.GetCurrentDirection();
                        KJOBEDEELDL = this_02.GetPartyType();
                        iVar2 = this_02.GetAttackRangeTableID();
                        this_03 = BattleUtility.GetAttackRangeTileList(VVar4, KDKICOPMFKN, KJOBEDEELDL, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        index = 0;
                        do
                        {
                            iVar2 = this_03.Count;
                            if ((iVar2) <= (index))
                            {
                                iVar2 = this.BEOKLGGGAKM[iVar3];
                                bVar1 = this_00.Contains(iVar2);
                                if (!(bVar1))
                                {
                                    iVar2 = this.BEOKLGGGAKM[iVar3];
                                    this_00.Add(iVar2);
                                }
                                break;
                            }
                            this_04 = Stage.Instance;
                            VVar4 = this_03[index];
                            iVar2 = this_04.GetCurrentMapTile(VVar4);
                            index = (index) + (1);
                        } while ((iVar2) != (0));
                    }
                }
                iVar3 = (iVar3) + (1);
            }
            this_05 = new();
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                iVar2 = this.BEOKLGGGAKM[iVar3];
                this_05.Add(iVar2);
                iVar3 = (iVar3) + (1);
            }
            iVar3 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                iVar2 = this_00[iVar3];
                this_05.Remove(iVar2);
                iVar3 = (iVar3) + (1);
            }
        }
        return this_05;
    }

    public List<int> Filter_EnemyInRangeMaybeCanDieMyMember()
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        bool bVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar5;
        int iVar6;
        BattlePartyManager pBVar7;
        List<int> pLVar8;
        List<int> this_00;
        List<int> this_01;
        BattlePawn this_02;
        List<BattlePawn> this_03;
        BattlePawn pBVar9;
        BattlePawnStatus this_04;
        Pawn pPVar10;
        int iVar11;
        int IDMNGAEOCBB;
        int index;
        Vector2 VVar12;
        BattlePawnSkillStr GStack_120;
        int iStack_74;

        iStack_74 = 0;
        iVar3 = this.BEOKLGGGAKM.Count;
        if ((iVar3) < (1))
        {
            pLVar8 = null;
        }
        else
        {
            pBVar7 = BattlePartyManager.Instance;
            GVar4 = this.NJOPLFPJECE.GetPartyType();
            pLVar8 = pBVar7.GetCurrentRoundFoeAllPawnUIDList(GVar4, false);
            this_00 = new();
            this_01 = new();
            iVar11 = 0;
            while (true)
            {
                iVar3 = pLVar8.Count;
                if ((iVar3) <= (iVar11))
                {
                    break;
                }
                pBVar7 = BattlePartyManager.Instance;
                iVar3 = pLVar8[iVar11];
                this_02 = pBVar7.GetPawnByUID(iVar3, false);
                iVar3 = this_02.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((0) < (iVar3))
                {
                    IDMNGAEOCBB = 0;
                    do
                    {
                        GStack_120 = this_02.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        uVar1 = GStack_120.mTargetTypeEnum;
                        DMAOBFPEHBO = GStack_120.mRangeTypeEnum;
                        if ((((GStack_120.mWaitingCoolTime_Current) < (1)) && ((GStack_120.mCoolTime_Current) < (1))) && ((GStack_120.mIsHideSkill) == (false)))
                        {
                            VVar12 = this_02.GetStandTile();
                            KDKICOPMFKN = this_02.GetCurrentDirection();
                            GVar4 = this_02.GetPartyType();
                            iVar5 = this_02.GetAttackRangeTableID();
                            this_03 = BattleUtility.GetTargetListInRange(VVar12, KDKICOPMFKN, GVar4, iVar5, false, DMAOBFPEHBO, uVar1);
                            index = 0;
                            while (true)
                            {
                                iVar5 = this_03.Count;
                                if ((iVar5) <= (index))
                                {
                                    break;
                                }
                                pBVar9 = this_03[index];
                                iVar5 = pBVar9.GetPartyUID();
                                iVar6 = this.NJOPLFPJECE.GetUID();
                                if ((iVar5) == (iVar6))
                                {
                                    pBVar9 = this_03[index];
                                    this_04 = pBVar9.GetStatus();
                                    iVar5 = this_04.GetHPValue_Current();
                                    if ((0) < (iVar5))
                                    {
                                        iStack_74 = 0;
                                        pBVar9 = this_03[index];
                                        iVar5 = BattleUtility.SimulateRemainHP_ApplyDamage(this_02, pBVar9, IDMNGAEOCBB, ref iStack_74);
                                        if ((iVar5) < (1))
                                        {
                                            pPVar10 = this_03[index];
                                            iVar5 = pPVar10.GetUID();
                                            bVar2 = this_00.Contains(iVar5);
                                            if (!(bVar2))
                                            {
                                                pPVar10 = this_03[index];
                                                iVar5 = pPVar10.GetUID();
                                                this_00.Add(iVar5);
                                            }
                                        }
                                    }
                                }
                                index = (index) + (1);
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    } while ((IDMNGAEOCBB) != (iVar3));
                }
                iVar11 = (iVar11) + (1);
            }
            iVar11 = 0;
            while (true)
            {
                iVar3 = this.BEOKLGGGAKM.Count;
                if ((iVar3) <= (iVar11))
                {
                    break;
                }
                iVar3 = this.BEOKLGGGAKM[iVar11];
                bVar2 = this_00.Contains(iVar3);
                if (!(bVar2))
                {
                    iVar3 = this.BEOKLGGGAKM[iVar11];
                    bVar2 = this_01.Contains(iVar3);
                    if (!(bVar2))
                    {
                        iVar3 = this.BEOKLGGGAKM[iVar11];
                        this_01.Add(iVar3);
                    }
                }
                iVar11 = (iVar11) + (1);
            }
            pLVar8 = new();
            iVar11 = 0;
            while (true)
            {
                iVar3 = this.BEOKLGGGAKM.Count;
                if ((iVar3) <= (iVar11))
                {
                    break;
                }
                iVar3 = this.BEOKLGGGAKM[iVar11];
                pLVar8.Add(iVar3);
                iVar11 = (iVar11) + (1);
            }
            iVar11 = 0;
            while (true)
            {
                iVar3 = this_01.Count;
                if ((iVar3) <= (iVar11))
                {
                    break;
                }
                iVar3 = this_01[iVar11];
                pLVar8.Remove(iVar3);
                iVar11 = (iVar11) + (1);
            }
        }
        return pLVar8;
    }

    public List<int> Filter_FoeInRangeMember()
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar3;
        List<int> pLVar4;
        BattlePartyManager pBVar5;
        List<int> pLVar6;
        BattlePawn pBVar7;
        List<BattlePawn> this_00;
        Pawn pPVar8;
        List<Vector2> this_01;
        Stage this_02;
        int iVar9;
        int iVar10;
        Vector2 VVar11;

        pLVar4 = new();
        pBVar5 = BattlePartyManager.Instance;
        GVar2 = this.NJOPLFPJECE.GetPartyType();
        pLVar6 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GVar2, false);
        iVar9 = 0;
        while (true)
        {
            iVar3 = pLVar6.Count;
            if ((iVar3) <= (iVar9))
            {
                pLVar6 = new();
                iVar9 = 0;
                while (true)
                {
                    iVar3 = this.BEOKLGGGAKM.Count;
                    if ((iVar3) <= (iVar9))
                    {
                        break;
                    }
                    iVar3 = this.BEOKLGGGAKM[iVar9];
                    bVar1 = pLVar4.Contains(iVar3);
                    if (!(bVar1))
                    {
                        iVar3 = this.BEOKLGGGAKM[iVar9];
                        pLVar6.Add(iVar3);
                    }
                    iVar9 = (iVar9) + (1);
                }
                pLVar4 = new();
                iVar9 = 0;
                while (true)
                {
                    iVar3 = this.BEOKLGGGAKM.Count;
                    if ((iVar3) <= (iVar9))
                    {
                        break;
                    }
                    iVar3 = this.BEOKLGGGAKM[iVar9];
                    pLVar4.Add(iVar3);
                    iVar9 = (iVar9) + (1);
                }
                iVar9 = 0;
                while (true)
                {
                    iVar3 = pLVar6.Count;
                    if ((iVar3) <= (iVar9))
                    {
                        return pLVar4;
                    }
                    iVar3 = pLVar6[iVar9];
                    if ((pLVar4) == (null))
                    {
                        break;
                    }
                    pLVar4.Remove(iVar3);
                    iVar9 = (iVar9) + (1);
                }
            }
            pBVar5 = BattlePartyManager.Instance;
            iVar3 = pLVar6[iVar9];
            pBVar7 = pBVar5.GetPawnByUID(iVar3, false);
            if ((pBVar7) == (null))
            {
                break;
            }
            bVar1 = pBVar7.IsCanUseSkill(false, false);
            if (bVar1)
            {
                VVar11 = pBVar7.GetStandTile();
                KDKICOPMFKN = pBVar7.GetCurrentDirection();
                GVar2 = pBVar7.GetPartyType();
                iVar3 = pBVar7.GetAttackRangeTableID();
                this_00 = BattleUtility.GetTargetListInRange(VVar11, KDKICOPMFKN, GVar2, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                iVar10 = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (iVar10))
                    {
                        break;
                    }
                    pPVar8 = this_00[iVar10];
                    iVar3 = pPVar8.GetUID();
                    bVar1 = pLVar4.Contains(iVar3);
                    if (!(bVar1))
                    {
                        pPVar8 = this_00[iVar10];
                        iVar3 = pPVar8.GetUID();
                        pLVar4.Add(iVar3);
                    }
                    iVar10 = (iVar10) + (1);
                }
                bVar1 = pBVar7.IsActiveWaitingCoolSkill();
                if (bVar1)
                {
                    this_01 = pBVar7.GetWarningTileList();
                    iVar10 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar10))
                        {
                            break;
                        }
                        this_02 = Stage.Instance;
                        VVar11 = this_01[iVar10];
                        iVar3 = this_02.GetCurrentMapTile(VVar11);
                        if (((0) < (iVar3)) && ((iVar3) != (10000)))
                        {
                            pBVar5 = BattlePartyManager.Instance;
                            pBVar7 = pBVar5.GetPawnByUID(iVar3, false);
                            bVar1 = pBVar7 != null;
                            if (bVar1)
                            {
                                iVar3 = pBVar7.GetUID();
                                bVar1 = pLVar4.Contains(iVar3);
                                if (!(bVar1))
                                {
                                    iVar3 = pBVar7.GetUID();
                                    pLVar4.Add(iVar3);
                                }
                            }
                        }
                        iVar10 = (iVar10) + (1);
                    }
                }
            }
            iVar9 = (iVar9) + (1);
        }
        return pLVar4;
    }

    public List<Vector2> Filter_ForCanBigBossAttack(int PFHNJGECLJK)
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar3;
        ECHAR_ATTACK_RANGE_TYPE GVar4;
        BattlePartyManager this_00;
        BattlePawn pBVar5;
        List<Vector2> this_01;
        List<Vector2> this_02;
        List<Vector2> this_03;
        Stage this_04;
        int iVar6;
        int iVar7;
        float fVar8;
        float fVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        Vector2 VVar14;
        Vector2 VStack_a8;
        float fVar13;

        iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
        this_00 = BattlePartyManager.Instance;
        pBVar5 = this_00.GetPawnByUID(PFHNJGECLJK, false);
        this_01 = new();
        VVar14 = pBVar5.GetStandTile();
        KDKICOPMFKN = pBVar5.GetCurrentDirection();
        KJOBEDEELDL = pBVar5.GetPartyType();
        iVar3 = pBVar5.GetAttackRangeTableID();
        this_02 = BattleUtility.GetAttackRangeTileList(VVar14, KDKICOPMFKN, KJOBEDEELDL, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        if ((0) < (iVar2))
        {
            iVar6 = 0;
            fVar11 = 1.0f;
            fVar12 = 2.0f;
            fVar13 = 2.0f;
            do
            {
                pBVar5 = this.NJOPLFPJECE.GetMemberByIndex(iVar6, false, false);
                iVar3 = pBVar5.GetUID();
                if ((iVar3) == (PFHNJGECLJK))
                {
                    iVar6 = (iVar6) + (1);
                    continue;
                }
                this_03 = new();
                iVar7 = 0;
                while (true)
                {
                    iVar3 = this_02.Count;
                    if ((iVar3) <= (iVar7))
                    {
                        break;
                    }
                    this_04 = Stage.Instance;
                    VVar14 = this_02[iVar7];
                    iVar3 = this_04.GetCurrentMapTile(VVar14);
                    if ((0) < (iVar3))
                    {
                        VVar14 = this_02[iVar7];
                        this_03.Add(VVar14);
                    }
                    iVar7 = (iVar7) + (1);
                }
                iVar7 = 0;
                while (true)
                {
                    iVar3 = this_03.Count;
                    if ((iVar3) <= (iVar7))
                    {
                        break;
                    }
                    VVar14 = this_03[iVar7];
                    this_02.Remove(VVar14);
                    iVar7 = (iVar7) + (1);
                }
                VVar14 = pBVar5.GetStandTile();
                fVar9 = VVar14.y;
                fVar8 = VVar14.x;
                this_03.Clear();
                GVar4 = pBVar5.GetAttackRangeTypeEnum();
                switch (GVar4)
                {
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.ROOK:
                        VStack_a8 = new(fVar8, (fVar9) + (1.0f));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        VStack_a8 = new(fVar8, (fVar9) + (2.0f));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        fVar10 = 3.0f;
                        fVar10 = (fVar9) + (fVar10);
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                        VStack_a8 = new(fVar8 - 1, (fVar9) + (1.0f));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        fVar10 = (fVar9) + (2.0f);
                        VStack_a8 = new(fVar8 - 2, (fVar10));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        VStack_a8 = new((fVar8) + (1.0f), (fVar9) + (1.0f));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        fVar9 = fVar12;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        fVar8 = (fVar8) + (fVar9);
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KING:
                        VStack_a8 = new(fVar8, (fVar9) + (1.0f));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        fVar10 = fVar13;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        fVar10 = (fVar9) + (fVar10);
                        break;
                    default:
                        iVar7 = 0;
                        while (true)
                        {
                            iVar3 = this_03.Count;
                            if ((iVar3) <= (iVar7))
                            {
                                break;
                            }
                            VVar14 = this_03[iVar7];
                            bVar1 = this_01.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                VVar14 = this_03[iVar7];
                                this_01.Add(VVar14);
                            }
                            iVar7 = (iVar7) + (1);
                        }
                        iVar6 = (iVar6) + (1);
                        continue;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN:
                        VStack_a8 = new(fVar8, (fVar9) + (1.0f));
                        fVar10 = fVar9 + 1;
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        VStack_a8 = new(fVar8 - 1, (fVar10));
                        VVar14 = VStack_a8;
                        bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                        VVar14 = VStack_a8;
                        fVar9 = fVar11;
                        if (bVar1)
                        {
                            bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                this_03.Add(VStack_a8);
                            }
                        }
                        fVar8 = (fVar8) + (fVar9);
                        break;
                }
                VStack_a8 = new(fVar8, fVar10);
                VVar14 = VStack_a8;
                bVar1 = this_02.Contains(VVar14, BaseUtil.comparerVector2);
                VVar14 = VStack_a8;
                if (bVar1)
                {
                    bVar1 = this_03.Contains(VVar14, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        this_03.Add(VStack_a8);
                    }
                }
                iVar7 = 0;
                while (true)
                {
                    iVar3 = this_03.Count;
                    if ((iVar3) <= (iVar7))
                    {
                        break;
                    }
                    VVar14 = this_03[iVar7];
                    bVar1 = this_01.Contains<Vector2>(VVar14, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar14 = this_03[iVar7];
                        this_01.Add(VVar14);
                    }
                    iVar7 = (iVar7) + (1);
                }
                iVar6 = (iVar6) + (1);
            } while ((iVar6) != (iVar2));
        }
        iVar6 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar6))
            {
                return this_02;
            }
            VVar14 = this_01[iVar6];
            if ((this_02) == (null))
            {
                break;
            }
            this_02.Remove(VVar14);
            iVar6 = (iVar6) + (1);
        }
        return this_02;
    }

    public List<int> Filter_HighHPMember()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        BattlePawnStatus pBVar4;
        List<int> this_03;
        int iVar5;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            this_03 = null;
        }
        else
        {
            this_00 = new();
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar5];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                pBVar4 = this_02.GetStatus();
                iVar2 = pBVar4.GetHPValue_Current();
                pBVar4 = this_02.GetStatus();
                iVar3 = pBVar4.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar3) != (0))
                {
                    iVar1 = ((iVar2) * (100)) / (iVar3);
                }
                iVar2 = Mathf.FloorToInt(iVar1);
                if ((iVar2) < (0x1e))
                {
                    iVar2 = this.BEOKLGGGAKM[iVar5];
                    this_00.Add(iVar2);
                }
                iVar5 = (iVar5) + (1);
            }
            this_03 = new();
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                iVar2 = this.BEOKLGGGAKM[iVar5];
                this_03.Add(iVar2);
                iVar5 = (iVar5) + (1);
            }
            iVar5 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                iVar2 = this_00[iVar5];
                this_03.Remove(iVar2);
                iVar5 = (iVar5) + (1);
            }
        }
        return this_03;
    }

    public List<Vector2> Filter_InFoeRange(int PFHNJGECLJK)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameDefine.EDIRECTION GVar3;
        int iVar4;
        ECHARACTER_TYPE GVar5;
        List<Vector2> this_00;
        BattlePartyManager pBVar6;
        List<int> this_01;
        BattlePawn pBVar7;
        List<Vector2> this_02;
        List<Vector2> pLVar8;
        Stage pSVar9;
        int iVar10;
        int index;
        Vector2 VVar11;

        this_00 = new();
        pBVar6 = BattlePartyManager.Instance;
        GVar2 = this.NJOPLFPJECE.GetPartyType();
        this_01 = pBVar6.GetCurrentRoundFoeAllPawnUIDList(GVar2, false);
        pBVar6 = BattlePartyManager.Instance;
        pBVar7 = pBVar6.GetPawnByUID(PFHNJGECLJK, false);
        VVar11 = pBVar7.GetStandTile();
        GVar3 = pBVar7.GetCurrentDirection();
        GVar2 = pBVar7.GetPartyType();
        iVar4 = pBVar7.GetAttackRangeTableID();
        this_02 = BattleUtility.GetAttackRangeTileList(VVar11, GVar3, GVar2, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        pLVar8 = new();
        iVar10 = 0;
        while (true)
        {
            iVar4 = this_02.Count;
            if ((iVar4) <= (iVar10))
            {
                break;
            }
            pSVar9 = Stage.Instance;
            VVar11 = this_02[iVar10];
            iVar4 = pSVar9.GetCurrentMapTile(VVar11);
            if ((0) < (iVar4))
            {
                VVar11 = this_02[iVar10];
                pLVar8.Add(VVar11);
            }
            iVar10 = (iVar10) + (1);
        }
        iVar10 = 0;
        while (true)
        {
            iVar4 = pLVar8.Count;
            if ((iVar4) <= (iVar10))
            {
                break;
            }
            VVar11 = pLVar8[iVar10];
            this_02.Remove(VVar11);
            iVar10 = (iVar10) + (1);
        }
        iVar10 = 0;
        do
        {
            iVar4 = this_01.Count;
            if ((iVar4) <= (iVar10))
            {
                pLVar8 = new();
                iVar10 = 0;
                while (true)
                {
                    iVar4 = this_02.Count;
                    if ((iVar4) <= (iVar10))
                    {
                        return pLVar8;
                    }
                    VVar11 = this_02[iVar10];
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    bVar1 = this_00.Contains(VVar11);
                    if (bVar1)
                    {
                        VVar11 = this_02[iVar10];
                        bVar1 = pLVar8.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar11 = this_02[iVar10];
                            pLVar8.Add(VVar11);
                        }
                    }
                    iVar10 = (iVar10) + (1);
                }
            }
            pBVar6 = BattlePartyManager.Instance;
            iVar4 = this_01[iVar10];
            pBVar7 = pBVar6.GetPawnByUID(iVar4, false);
            GVar5 = pBVar7.GetCharacterTypeEnum();
            if (GVar5 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
            {
                iVar4 = pBVar7.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                if ((0) < (iVar4))
                {
                    VVar11 = pBVar7.GetStandTile();
                    GVar3 = pBVar7.GetCurrentDirection();
                    GVar2 = pBVar7.GetPartyType();
                    iVar4 = pBVar7.GetAttackRangeTableID();
                    pLVar8 = BattleUtility.GetAttackRangeTileList(VVar11, GVar3, GVar2, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                    index = 0;
                    while (true)
                    {
                        iVar4 = pLVar8.Count;
                        if ((iVar4) <= (index))
                        {
                            break;
                        }
                        pSVar9 = Stage.Instance;
                        VVar11 = pLVar8[index];
                        iVar4 = pSVar9.GetCurrentMapTile(VVar11);
                        if ((iVar4) < (1))
                        {
                            VVar11 = pLVar8[index];
                            bVar1 = this_00.Contains(VVar11);
                            if (!(bVar1))
                            {
                                VVar11 = pLVar8[index];
                                this_00.Add(VVar11);
                            }
                        }
                        index = (index) + (1);
                    }
                }
            }
            else
            {
                VVar11 = pBVar7.GetStandTile();
                GVar3 = pBVar7.GetCurrentDirection();
                GVar2 = pBVar7.GetPartyType();
                iVar4 = pBVar7.GetAttackRangeTableID();
                pLVar8 = BattleUtility.GetAttackRangeTileList(VVar11, GVar3, GVar2, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                index = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    pSVar9 = Stage.Instance;
                    VVar11 = pLVar8[index];
                    iVar4 = pSVar9.GetCurrentMapTile(VVar11);
                    if ((iVar4) < (1))
                    {
                        VVar11 = pLVar8[index];
                        bVar1 = this_00.Contains(VVar11);
                        if (!(bVar1))
                        {
                            VVar11 = pLVar8[index];
                            this_00.Add(VVar11);
                        }
                    }
                    index = (index) + (1);
                }
            }
            iVar10 = (iVar10) + (1);
        } while (true);
    }

    public List<int> Filter_LowHPMember()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        BattlePawnStatus pBVar4;
        List<int> this_03;
        int iVar5;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            this_03 = null;
        }
        else
        {
            this_00 = new();
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar5];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                pBVar4 = this_02.GetStatus();
                iVar2 = pBVar4.GetHPValue_Current();
                pBVar4 = this_02.GetStatus();
                iVar3 = pBVar4.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar3) != (0))
                {
                    iVar1 = ((iVar2) * (100)) / (iVar3);
                }
                iVar2 = Mathf.FloorToInt(iVar1);
                if ((0x1d) < (iVar2))
                {
                    iVar2 = this.BEOKLGGGAKM[iVar5];
                    this_00.Add(iVar2);
                }
                iVar5 = (iVar5) + (1);
            }
            this_03 = new();
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                iVar2 = this.BEOKLGGGAKM[iVar5];
                this_03.Add(iVar2);
                iVar5 = (iVar5) + (1);
            }
            iVar5 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                iVar2 = this_00[iVar5];
                this_03.Remove(iVar2);
                iVar5 = (iVar5) + (1);
            }
        }
        return this_03;
    }

    public List<Vector2> Filter_ManyMemberRange(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        int iVar5;
        BattlePartyManager pBVar6;
        BattlePawn pBVar7;
        List<Vector2> this_00;
        List<Vector2> this_01;
        List<int> this_02;
        List<Vector2> pLVar8;
        Dictionary<int, int> this_03;
        List<Vector2> this_04;
        Stage pSVar9;
        bool uVar10;
        int iVar11;
        int index;
        Vector2 VVar12;
        Dictionary<int, int>.Enumerator pDStack_90;

        pBVar6 = BattlePartyManager.Instance;
        pBVar7 = pBVar6.GetPawnByUID(PFHNJGECLJK, false);
        VVar12 = pBVar7.GetStandTile();
        GVar2 = pBVar7.GetCurrentDirection();
        GVar3 = pBVar7.GetPartyType();
        iVar4 = pBVar7.GetAttackRangeTableID();
        this_00 = BattleUtility.GetAttackRangeTileList(VVar12, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        this_01 = new();
        iVar11 = 0;
        do
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (iVar11))
            {
                iVar11 = 0;
                while (true)
                {
                    iVar4 = this_01.Count;
                    if ((iVar4) <= (iVar11))
                    {
                        pBVar6 = BattlePartyManager.Instance;
                        GVar3 = this.NJOPLFPJECE.GetPartyType();
                        this_02 = pBVar6.GetCurrentRoundFriendAllPawnUIDList(GVar3, false);
                        pLVar8 = new();
                        this_03 = new();
                        iVar11 = 0;
                        while (true)
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar11))
                            {
                                this_01.Clear();
                                var auStack_b8 = this_03.GetEnumerator();
                                pDStack_90 = auStack_b8;
                                uVar10 = pDStack_90.MoveNext();
                                while (uVar10)
                                {
                                    var uStack_98 = pDStack_90.Current;
                                    iVar4 = uStack_98.Key;
                                    iVar5 = this_03[iVar4];
                                    if ((iVar5) < (2))
                                    {
                                        VVar12 = pLVar8[iVar4];
                                        bVar1 = this_01.Contains<Vector2>(VVar12, BaseUtil.comparerVector2);
                                        if (!(bVar1))
                                        {
                                            VVar12 = pLVar8[iVar4];
                                            this_01.Add(VVar12);
                                        }
                                    }
                                    uVar10 = pDStack_90.MoveNext();
                                }
                                pLVar8 = new();
                                iVar11 = 0;
                                while (true)
                                {
                                    iVar4 = this_00.Count;
                                    if ((iVar4) <= (iVar11))
                                    {
                                        iVar11 = 0;
                                        while (true)
                                        {
                                            iVar4 = this_01.Count;
                                            if ((iVar4) <= (iVar11))
                                            {
                                                return pLVar8;
                                            }
                                            VVar12 = this_01[iVar11];
                                            if ((pLVar8) == (null))
                                            {
                                                break;
                                            }
                                            pLVar8.Remove(VVar12);
                                            iVar11 = (iVar11) + (1);
                                        }
                                    }
                                    VVar12 = this_00[iVar11];
                                    if ((pLVar8) == (null))
                                    {
                                        break;
                                    }
                                    pLVar8.Add(VVar12);
                                    iVar11 = (iVar11) + (1);
                                }
                            }
                            pBVar6 = BattlePartyManager.Instance;
                            iVar4 = this_02[iVar11];
                            pBVar7 = pBVar6.GetPawnByUID(iVar4, false);
                            if ((pBVar7) == (null))
                            {
                                break;
                            }
                            VVar12 = pBVar7.GetStandTile();
                            GVar2 = pBVar7.GetCurrentDirection();
                            GVar3 = pBVar7.GetPartyType();
                            iVar4 = pBVar7.GetAttackRangeTableID();
                            this_04 = BattleUtility.GetAttackRangeTileList(VVar12, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                            index = 0;
                            while (true)
                            {
                                iVar4 = this_04.Count;
                                if ((iVar4) <= (index))
                                {
                                    break;
                                }
                                pSVar9 = Stage.Instance;
                                VVar12 = this_04[index];
                                iVar4 = pSVar9.GetCurrentMapTile(VVar12);
                                if ((iVar4) < (1))
                                {
                                    VVar12 = this_04[index];
                                    bVar1 = pLVar8.Contains<Vector2>(VVar12, BaseUtil.comparerVector2);
                                    VVar12 = this_04[index];
                                    if (bVar1)
                                    {
                                        iVar4 = pLVar8.IndexOf(VVar12);
                                        iVar5 = this_03[iVar4];
                                        this_03[iVar4] = (iVar5) + (1);
                                    }
                                    else
                                    {
                                        pLVar8.Add(VVar12);
                                        iVar4 = pLVar8.Count;
                                        this_03.Add((iVar4) + (-(1)), 1);
                                    }
                                }
                                index = (index) + (1);
                            }
                            iVar11 = (iVar11) + (1);
                        }
                    }
                    VVar12 = this_01[iVar11];
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    this_00.Remove(VVar12);
                    iVar11 = (iVar11) + (1);
                }
            }
            pSVar9 = Stage.Instance;
            VVar12 = this_00[iVar11];
            iVar4 = pSVar9.GetCurrentMapTile(VVar12);
            if ((0) < (iVar4))
            {
                VVar12 = this_00[iVar11];
                this_01.Add(VVar12);
            }
            iVar11 = (iVar11) + (1);
        } while (true);
    }

    public List<int> Filter_MyMemberInWarningTile()
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        Stage this_03;
        List<int> pLVar3;
        int index;
        Vector2 ILFONPCPNGD;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            pLVar3 = null;
        }
        else
        {
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[index];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                this_03 = Stage.Instance;
                ILFONPCPNGD = this_02.GetStandTile();
                bVar1 = this_03.IsWarningTile(ILFONPCPNGD);
                if (bVar1)
                {
                    iVar2 = this_02.GetUID();
                    bVar1 = this_00.Contains(iVar2);
                    if (!(bVar1))
                    {
                        iVar2 = this_02.GetUID();
                        this_00.Add(iVar2);
                    }
                }
                index = (index) + (1);
            }
            iVar2 = this_00.Count;
            pLVar3 = null;
            if ((0) < (iVar2))
            {
                pLVar3 = this_00;
            }
        }
        return pLVar3;
    }

    public List<int> Filter_NotExistPriorityTargetRangeMember()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar3;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<BattlePawn> this_03;
        Pawn this_04;
        int index;
        int index_00;
        Vector2 VVar4;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            this_00 = null;
        }
        else
        {
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[index];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.MUTATION, false);
                if (!(bVar1))
                {
                    bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.SILENT, false);
                    if (!(bVar1))
                    {
                        VVar4 = this_02.GetStandTile();
                        KDKICOPMFKN = this_02.GetCurrentDirection();
                        KJOBEDEELDL = this_02.GetPartyType();
                        iVar2 = this_02.GetAttackRangeTableID();
                        this_03 = BattleUtility.GetTargetListInRange(VVar4, KDKICOPMFKN, KJOBEDEELDL, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                        iVar2 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
                        if ((iVar2) < (1))
                        {

                            iVar2 = this.BEOKLGGGAKM[index];
                            this_00.Add(iVar2);
                        }
                        else
                        {
                            index_00 = 0;
                            do
                            {
                                iVar2 = this_03.Count;
                                if ((iVar2) <= (index_00))
                                {
                                    iVar2 = this.BEOKLGGGAKM[index];
                                    this_00.Add(iVar2);
                                    break;
                                }
                                this_04 = this_03[index_00];
                                iVar2 = this_04.GetUID();
                                iVar3 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
                                index_00 = (index_00) + (1);
                            } while ((iVar2) != (iVar3));
                        }
                    }
                }
                index = (index) + (1);
            }
        }
        return this_00;
    }

    public List<int> Filter_NotFoeInRangeMember()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<BattlePawn> this_03;
        int index;
        Vector2 VVar3;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            this_00 = null;
        }
        else
        {
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[index];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.MUTATION, false);
                if (!(bVar1))
                {
                    bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.SILENT, false);
                    if (!(bVar1))
                    {
                        VVar3 = this_02.GetStandTile();
                        KDKICOPMFKN = this_02.GetCurrentDirection();
                        KJOBEDEELDL = this_02.GetPartyType();
                        iVar2 = this_02.GetAttackRangeTableID();
                        this_03 = BattleUtility.GetTargetListInRange(VVar3, KDKICOPMFKN, KJOBEDEELDL, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                        iVar2 = this_03.Count;
                        if ((iVar2) < (1))
                        {
                            iVar2 = this.BEOKLGGGAKM[index];
                            this_00.Add(iVar2);
                        }
                    }
                }
                index = (index) + (1);
            }
        }
        return this_00;
    }

    public List<Vector2> Filter_NotFoeRange(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        BattlePartyManager pBVar5;
        BattlePawn pBVar6;
        List<Vector2> this_00;
        List<Vector2> pLVar7;
        Stage this_01;
        List<int> this_02;
        List<Vector2> pLVar8;
        int iVar9;
        int index;
        Vector2 VVar10;
        pBVar5 = BattlePartyManager.Instance;
        pBVar6 = pBVar5.GetPawnByUID(PFHNJGECLJK, false);
        VVar10 = pBVar6.GetStandTile();
        GVar2 = pBVar6.GetCurrentDirection();
        GVar3 = pBVar6.GetPartyType();
        iVar4 = pBVar6.GetAttackRangeTableID();
        this_00 = BattleUtility.GetAttackRangeTileList(VVar10, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        pLVar7 = new();
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            this_01 = Stage.Instance;
            VVar10 = this_00[iVar9];
            iVar4 = this_01.GetCurrentMapTile(VVar10);
            if ((0) < (iVar4))
            {
                VVar10 = this_00[iVar9];
                pLVar7.Add(VVar10);
            }
            iVar9 = (iVar9) + (1);
        }
        iVar9 = 0;
        while (true)
        {
            iVar4 = pLVar7.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            VVar10 = pLVar7[iVar9];
            this_00.Remove(VVar10);
            iVar9 = (iVar9) + (1);
        }
        pLVar7 = new();
        pBVar5 = BattlePartyManager.Instance;
        GVar3 = this.NJOPLFPJECE.GetPartyType();
        this_02 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GVar3, false);
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_02.Count;
            if ((iVar4) <= (iVar9))
            {
                pLVar8 = new();
                iVar9 = 0;
                while (true)
                {
                    iVar4 = this_00.Count;
                    if ((iVar4) <= (iVar9))
                    {
                        return pLVar8;
                    }
                    VVar10 = this_00[iVar9];
                    if ((pLVar7) == (null))
                    {
                        break;
                    }
                    bVar1 = pLVar7.Contains(VVar10);
                    if (!(bVar1))
                    {
                        VVar10 = this_00[iVar9];
                        bVar1 = pLVar8.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar10 = this_00[iVar9];
                            pLVar8.Add(VVar10);
                        }
                    }
                    iVar9 = (iVar9) + (1);
                }
            }
            pBVar5 = BattlePartyManager.Instance;
            iVar4 = this_02[iVar9];
            pBVar6 = pBVar5.GetPawnByUID(iVar4, false);
            if ((pBVar6) == (null))
            {
                break;
            }
            bVar1 = pBVar6.IsCanUseSkill(false, false);
            if (bVar1)
            {
                VVar10 = pBVar6.GetStandTile();
                GVar2 = pBVar6.GetCurrentDirection();
                GVar3 = pBVar6.GetPartyType();
                iVar4 = pBVar6.GetAttackRangeTableID();
                pLVar8 = BattleUtility.GetAttackRangeTileList(VVar10, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                index = 0;
                while (true)
                {
                    iVar4 = pLVar8.Count;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    VVar10 = pLVar8[index];
                    bVar1 = pLVar7.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar10 = pLVar8[index];
                        pLVar7.Add(VVar10);
                    }
                    index = (index) + (1);
                }
            }
            iVar9 = (iVar9) + (1);
        }
        return null;
    }

    public List<Vector2> Filter_NotFriendRange(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        ECHAR_ATTACK_RANGE_TYPE GVar5;
        BattlePartyManager pBVar6;
        BattlePawn this_00;
        List<Vector2> this_01;
        List<Vector2> pLVar7;
        Stage this_02;
        List<int> this_03;
        BattlePawn this_04;
        List<Vector2> pLVar8;
        int iVar9;
        int index;
        Vector2 VVar10;

        pBVar6 = BattlePartyManager.Instance;
        this_00 = pBVar6.GetPawnByUID(PFHNJGECLJK, false);
        VVar10 = this_00.GetStandTile();
        GVar2 = this_00.GetCurrentDirection();
        GVar3 = this_00.GetPartyType();
        iVar4 = this_00.GetAttackRangeTableID();
        this_01 = BattleUtility.GetAttackRangeTileList(VVar10, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        pLVar7 = new();
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_01.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            this_02 = Stage.Instance;
            VVar10 = this_01[iVar9];
            iVar4 = this_02.GetCurrentMapTile(VVar10);
            if ((0) < (iVar4))
            {
                VVar10 = this_01[iVar9];
                pLVar7.Add(VVar10);
            }
            iVar9 = (iVar9) + (1);
        }
        iVar9 = 0;
        while (true)
        {
            iVar4 = pLVar7.Count;
            if ((iVar4) <= (iVar9))
            {
                break;
            }
            VVar10 = pLVar7[iVar9];
            this_01.Remove(VVar10);
            iVar9 = (iVar9) + (1);
        }
        pLVar7 = new();
        pBVar6 = BattlePartyManager.Instance;
        GVar3 = this.NJOPLFPJECE.GetPartyType();
        this_03 = pBVar6.GetCurrentRoundFriendAllPawnUIDList(GVar3, false);
        iVar9 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar9))
            {
                pLVar8 = new();
                iVar9 = 0;
                do
                {
                    iVar4 = this_01.Count;
                    if ((iVar4) <= (iVar9))
                    {
                        return pLVar8;
                    }
                    VVar10 = this_01[iVar9];
                    bVar1 = pLVar7.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar10 = this_01[iVar9];
                        bVar1 = pLVar8.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar10 = this_01[iVar9];
                            pLVar8.Add(VVar10);
                        }
                    }
                    iVar9 = (iVar9) + (1);
                } while (true);
            }
            pBVar6 = BattlePartyManager.Instance;
            iVar4 = this_03[iVar9];
            this_04 = pBVar6.GetPawnByUID(iVar4, false);
            if ((this_04) == (null))
            {
                break;
            }
            bVar1 = this_04.IsCanUseSkill(false, false);
            if (bVar1)
            {
                bVar1 = this_00 == this_04;
                if (!(bVar1))
                {
                    GVar5 = this_04.GetAttackRangeTypeEnum();
                    if (GVar5 != ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
                    {
                        VVar10 = this_04.GetStandTile();
                        GVar2 = this_04.GetCurrentDirection();
                        GVar3 = this_04.GetPartyType();
                        iVar4 = this_04.GetAttackRangeTableID();
                        pLVar8 = BattleUtility.GetAttackRangeTileList(VVar10, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        index = 0;
                        while (true)
                        {
                            iVar4 = pLVar8.Count;
                            if ((iVar4) <= (index))
                            {
                                break;
                            }
                            VVar10 = pLVar8[index];
                            bVar1 = pLVar7.Contains<Vector2>(VVar10, BaseUtil.comparerVector2);
                            if (!(bVar1))
                            {
                                VVar10 = pLVar8[index];
                                pLVar7.Add(VVar10);
                            }
                            index = (index) + (1);
                        }
                    }
                }
            }
            iVar9 = (iVar9) + (1);
        }
        return null;
    }

    public List<int> Filter_NotNexusInRangeMember()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn pBVar3;
        List<BattlePawn> this_02;
        int index;
        int index_00;
        Vector2 VVar4;

        iVar2 = this.BEOKLGGGAKM.Count;
        if ((iVar2) < (1))
        {
            this_00 = null;
        }
        else
        {
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[index];
                pBVar3 = this_01.GetPawnByUID(iVar2, false);
                bVar1 = pBVar3.IsAppliedSpell(GameDefine.ESPELL_TYPE.MUTATION, false);
                if (!(bVar1))
                {
                    bVar1 = pBVar3.IsAppliedSpell(GameDefine.ESPELL_TYPE.SILENT, false);
                    if (!(bVar1))
                    {
                        VVar4 = pBVar3.GetStandTile();
                        KDKICOPMFKN = pBVar3.GetCurrentDirection();
                        KJOBEDEELDL = pBVar3.GetPartyType();
                        iVar2 = pBVar3.GetAttackRangeTableID();
                        this_02 = BattleUtility.GetTargetListInRange(VVar4, KDKICOPMFKN, KJOBEDEELDL, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                        index_00 = 0;
                        do
                        {
                            iVar2 = this_02.Count;
                            if ((iVar2) <= (index_00))
                            {
                                iVar2 = this.BEOKLGGGAKM[index];
                                this_00.Add(iVar2);
                                break;
                            }
                            pBVar3 = this_02[index_00];
                            bVar1 = pBVar3.IsNexus();
                            index_00 = (index_00) + (1);
                        } while (!(bVar1));
                    }
                }
                index = (index) + (1);
            }
        }
        return this_00;
    }

    public List<Vector2> Filter_NotWarningTileRangeTile(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE GVar2;
        int iVar3;
        BattlePartyManager pBVar4;
        BattlePawn pBVar5;
        List<Vector2> this_00;
        List<Vector2> pLVar6;
        Stage this_01;
        List<int> this_02;
        List<Vector2> pLVar7;
        int iVar8;
        int index;
        Vector2 VVar9;

        pBVar4 = BattlePartyManager.Instance;
        pBVar5 = pBVar4.GetPawnByUID(PFHNJGECLJK, false);
        VVar9 = pBVar5.GetStandTile();
        KDKICOPMFKN = pBVar5.GetCurrentDirection();
        GVar2 = pBVar5.GetPartyType();
        iVar3 = pBVar5.GetAttackRangeTableID();
        this_00 = BattleUtility.GetAttackRangeTileList(VVar9, KDKICOPMFKN, GVar2, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        pLVar6 = new();
        iVar8 = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (iVar8))
            {
                break;
            }
            this_01 = Stage.Instance;
            VVar9 = this_00[iVar8];
            iVar3 = this_01.GetCurrentMapTile(VVar9);
            if ((0) < (iVar3))
            {
                VVar9 = this_00[iVar8];
                pLVar6.Add(VVar9);
            }
            iVar8 = (iVar8) + (1);
        }
        iVar8 = 0;
        while (true)
        {
            iVar3 = pLVar6.Count;
            if ((iVar3) <= (iVar8))
            {
                break;
            }
            VVar9 = pLVar6[iVar8];
            this_00.Remove(VVar9);
            iVar8 = (iVar8) + (1);
        }
        pLVar6 = new();
        pBVar4 = BattlePartyManager.Instance;
        GVar2 = this.NJOPLFPJECE.GetPartyType();
        this_02 = pBVar4.GetCurrentRoundFoeAllPawnUIDList(GVar2, false);
        iVar8 = 0;
        while (true)
        {
            iVar3 = this_02.Count;
            if ((iVar3) <= (iVar8))
            {
                pLVar7 = new();
                iVar8 = 0;
                do
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        return pLVar7;
                    }
                    VVar9 = this_00[iVar8];
                    bVar1 = pLVar6.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar9 = this_00[iVar8];
                        pLVar7.Add(VVar9);
                    }
                    iVar8 = (iVar8) + (1);
                } while (true);
            }
            pBVar4 = BattlePartyManager.Instance;
            iVar3 = this_02[iVar8];
            pBVar5 = pBVar4.GetPawnByUID(iVar3, false);
            if ((pBVar5) == (null))
            {
                break;
            }
            bVar1 = pBVar5.IsActiveWaitingCoolSkill();
            if (bVar1)
            {
                pLVar7 = pBVar5.GetWarningTileList();
                index = 0;
                while (true)
                {
                    iVar3 = pLVar7.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    VVar9 = pLVar7[index];
                    bVar1 = pLVar6.Contains<Vector2>(VVar9, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar9 = pLVar7[index];
                        pLVar6.Add(VVar9);
                    }
                    index = (index) + (1);
                }
            }
            iVar8 = (iVar8) + (1);
        }
        return null;
    }

    public bool InnerCheckTargetFiltering_MustHaveCategoryType01(GameDefine.ESPELL_CATEGORY_TYPE_01 AMHMPDOGDKN)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        int iVar3;
        List<int> pLVar4;

        if (AMHMPDOGDKN == ESPELL_CATEGORY_TYPE_01.NONE)
        {
            bVar1 = true;
        }
        else
        {
            this_00 = new();
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.LIMCOEJMNKO.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.LIMCOEJMNKO[iVar3];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                bVar1 = this_02.IsAppliedSpellCategoryType01(AMHMPDOGDKN, true);
                if (!(bVar1))
                {
                    iVar2 = this.LIMCOEJMNKO[iVar3];
                    bVar1 = this_00.Contains(iVar2);
                    if (!(bVar1))
                    {
                        iVar2 = this.LIMCOEJMNKO[iVar3];
                        this_00.Add(iVar2);
                    }
                }
                iVar3 = (iVar3) + (1);
            }
            iVar3 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                pLVar4 = this.LIMCOEJMNKO;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                iVar2 = this_00[iVar3];
                bVar1 = pLVar4.Contains(iVar2);
                if (bVar1)
                {
                    pLVar4 = this.LIMCOEJMNKO;
                    iVar2 = this_00[iVar3];
                    pLVar4.Remove(iVar2);
                }
                iVar3 = (iVar3) + (1);
            }
            iVar2 = pLVar4.Count;
            bVar1 = (0) < (iVar2);
        }
        return bVar1;
    }

    public bool InnerCheckTargetFiltering_MustHaveSpell(List<ESPELL_TYPE> ILOIFLPHHJM)
    {
        bool bVar1;
        int iVar2;
        ESPELL_TYPE IEGGLGCEPOI;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        int iVar3;
        List<int> pLVar4;
        int index;
        iVar2 = ILOIFLPHHJM.Count;
        if ((iVar2) < (1))
        {
            bVar1 = true;
        }
        else
        {
            this_00 = new();
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.LIMCOEJMNKO.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                index = 0;
                while (true)
                {
                    iVar2 = ILOIFLPHHJM.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    this_01 = BattlePartyManager.Instance;
                    iVar2 = this.LIMCOEJMNKO[iVar3];
                    this_02 = this_01.GetPawnByUID(iVar2, false);
                    IEGGLGCEPOI = ILOIFLPHHJM[index];
                    bVar1 = this_02.IsAppliedSpell(IEGGLGCEPOI, true);
                    if (!(bVar1))
                    {
                        iVar2 = this.LIMCOEJMNKO[iVar3];
                        bVar1 = this_00.Contains(iVar2);
                        if (!(bVar1))
                        {
                            iVar2 = this.LIMCOEJMNKO[iVar3];
                            this_00.Add(iVar2);
                        }
                    }
                    index = (index) + (1);
                }
                iVar3 = (iVar3) + (1);
            }
            iVar3 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                pLVar4 = this.LIMCOEJMNKO;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                iVar2 = this_00[iVar3];
                bVar1 = pLVar4.Contains(iVar2);
                if (bVar1)
                {
                    pLVar4 = this.LIMCOEJMNKO;
                    iVar2 = this_00[iVar3];
                    pLVar4.Remove(iVar2);
                }
                iVar3 = (iVar3) + (1);
            }
            iVar2 = pLVar4.Count;
            bVar1 = (0) < (iVar2);
        }
        return bVar1;
    }

    public bool InnerCheckTargetFiltering_MustNotHaveCategoryType01(GameDefine.ESPELL_CATEGORY_TYPE_01 NFJNEGAKPOB)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        int iVar3;
        List<int> pLVar4;

        if (NFJNEGAKPOB == ESPELL_CATEGORY_TYPE_01.NONE)
        {
            bVar1 = true;
        }
        else
        {
            this_00 = new();
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.LIMCOEJMNKO.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.LIMCOEJMNKO[iVar3];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                bVar1 = this_02.IsAppliedSpellCategoryType01(NFJNEGAKPOB, true);
                if (bVar1)
                {
                    iVar2 = this.LIMCOEJMNKO[iVar3];
                    bVar1 = this_00.Contains(iVar2);
                    if (!(bVar1))
                    {
                        iVar2 = this.LIMCOEJMNKO[iVar3];
                        this_00.Add(iVar2);
                    }
                }
                iVar3 = (iVar3) + (1);
            }
            iVar3 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                pLVar4 = this.LIMCOEJMNKO;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                iVar2 = this_00[iVar3];
                bVar1 = pLVar4.Contains(iVar2);
                if (bVar1)
                {
                    pLVar4 = this.LIMCOEJMNKO;
                    iVar2 = this_00[iVar3];
                    pLVar4.Remove(iVar2);
                }
                iVar3 = (iVar3) + (1);
            }
            iVar2 = pLVar4.Count;
            bVar1 = (0) < (iVar2);
        }
        return bVar1;
    }

    public bool InnerCheckTargetFiltering_MustNotHaveSpell(List<ESPELL_TYPE> IKGPJEDENLA)
    {
        bool bVar1;
        int iVar2;
        ESPELL_TYPE IEGGLGCEPOI;
        List<int> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        int iVar3;
        List<int> pLVar4;
        int index;

        iVar2 = IKGPJEDENLA.Count;
        if ((iVar2) < (1))
        {
            bVar1 = true;
        }
        else
        {
            this_00 = new();
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.LIMCOEJMNKO.Count;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                this_01 = BattlePartyManager.Instance;
                iVar2 = this.LIMCOEJMNKO[iVar3];
                this_02 = this_01.GetPawnByUID(iVar2, false);
                index = 0;
                while (true)
                {
                    iVar2 = IKGPJEDENLA.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    IEGGLGCEPOI = IKGPJEDENLA[index];
                    bVar1 = this_02.IsAppliedSpell(IEGGLGCEPOI, true);
                    if (bVar1)
                    {
                        iVar2 = this.LIMCOEJMNKO[iVar3];
                        bVar1 = this_00.Contains(iVar2);
                        if (!(bVar1))
                        {
                            iVar2 = this.LIMCOEJMNKO[iVar3];
                            this_00.Add(iVar2);
                        }
                    }
                    index = (index) + (1);
                }
                iVar3 = (iVar3) + (1);
            }
            iVar3 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                pLVar4 = this.LIMCOEJMNKO;
                if ((iVar2) <= (iVar3))
                {
                    break;
                }
                iVar2 = this_00[iVar3];
                bVar1 = pLVar4.Contains(iVar2);
                if (bVar1)
                {
                    pLVar4 = this.LIMCOEJMNKO;
                    iVar2 = this_00[iVar3];
                    pLVar4.Remove(iVar2);
                }
                iVar3 = (iVar3) + (1);
            }
            iVar2 = pLVar4.Count;
            bVar1 = (0) < (iVar2);
        }
        return bVar1;
    }

    public bool InnerCheckTargetFiltering_Party(GameDefine.EAI_SKILL_TARGET_PARTY_TYPE PICPEHEAEFF)
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        EPARTY_TYPE GVar3;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        List<int> this_00;
        List<BattlePawn> this_01;
        Pawn this_02;
        BattleParty pBVar8;
        Stage pSVar9;
        BattlePartyManager pBVar10;
        BattlePawn pBVar11;
        int iVar12;
        List<int> pLVar13;
        int iVar14;
        Vector2 VStack_78;

        this_00 = new();
        switch (PICPEHEAEFF)
        {
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.FOE_INCLUDE_GIMMICK:
                pBVar10 = BattlePartyManager.Instance;
                GVar3 = this.NJOPLFPJECE.GetPartyType();
                this_00 = pBVar10.GetCurrentRoundFoeAllPawnUIDList(GVar3, false);
                break;
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.FOE_EXCLUDE_GIMMICK:
                pBVar10 = BattlePartyManager.Instance;
                GVar3 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar10.GetCurrentRoundFoeAllPawnUIDList(GVar3, false);
                iVar12 = 0;
                while (true)
                {
                    iVar7 = pLVar13.Count;
                    if ((iVar7) <= (iVar12))
                    {
                        break;
                    }
                    pBVar10 = BattlePartyManager.Instance;
                    iVar7 = pLVar13[iVar12];
                    pBVar11 = pBVar10.GetPawnByUID(iVar7, false);
                    GVar2 = pBVar11.GetCharacterTypeEnum();
                    if (GVar2 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                    {
                        iVar7 = pLVar13[iVar12];
                        this_00.Add(iVar7);
                    }
                    iVar12 = (iVar12) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.FRIEND_INCLUDE_GIMMICK:
                pBVar10 = BattlePartyManager.Instance;
                GVar3 = this.NJOPLFPJECE.GetPartyType();
                this_00 = pBVar10.GetCurrentRoundFriendAllPawnUIDList(GVar3, false);
                break;
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.FRIEND_EXCLUDE_GIMMICK:
                pBVar10 = BattlePartyManager.Instance;
                GVar3 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar10.GetCurrentRoundFriendAllPawnUIDList(GVar3, false);
                iVar12 = 0;
                while (true)
                {
                    iVar7 = pLVar13.Count;
                    if ((iVar7) <= (iVar12))
                    {
                        break;
                    }
                    pBVar10 = BattlePartyManager.Instance;
                    iVar7 = pLVar13[iVar12];
                    pBVar11 = pBVar10.GetPawnByUID(iVar7, false);
                    GVar2 = pBVar11.GetCharacterTypeEnum();
                    if (GVar2 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                    {
                        iVar7 = pLVar13[iVar12];
                        this_00.Add(iVar7);
                    }
                    iVar12 = (iVar12) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.FOE_FRIEND_INCLUDE_GIMMICK:
                pBVar10 = BattlePartyManager.Instance;
                this_01 = pBVar10.GetCurrentRoundAllPawnList(false);
                iVar12 = 0;
                while (true)
                {
                    iVar7 = this_01.Count;
                    if ((iVar7) <= (iVar12))
                    {
                        break;
                    }
                    this_02 = this_01[iVar12];
                    iVar7 = this_02.GetUID();
                    this_00.Add(iVar7);
                    iVar12 = (iVar12) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.DEAD_MEMBER_FRIENDPARTY_IN_USER_ENEMY:
                GVar3 = this.NJOPLFPJECE.GetPartyType();
                GVar4 = BattleUtility.IsFriendOrFoe(GVar3, GameDefine.EPARTY_TYPE.USER);
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar8 = pBVar10.GetEnemyParty();
                    iVar7 = pBVar8.GetDeadMemberCount(false);
                    if ((0) < (iVar7))
                    {
                        iVar12 = 0;
                        do
                        {
                            pBVar11 = pBVar8.GetDeadMemberByIndex(iVar12, false);
                            bVar1 = pBVar11.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                            if (!(bVar1))
                            {
                                iVar5 = pBVar11.GetUID();
                                this_00.Add(iVar5);
                            }
                            iVar12 = (iVar12) + (1);
                        } while ((iVar7) != (iVar12));
                    }
                }
                else if (GVar4 == GameDefine.EFRIEND_FOE_TYPE.FRIEND)
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar8 = pBVar10.GetUserParty();
                    iVar7 = pBVar8.GetDeadMemberCount(false);
                    if ((0) < (iVar7))
                    {
                        iVar12 = 0;
                        do
                        {
                            pBVar11 = pBVar8.GetDeadMemberByIndex(iVar12, false);
                            bVar1 = pBVar11.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                            if (!(bVar1))
                            {
                                iVar5 = pBVar11.GetUID();
                                this_00.Add(iVar5);
                            }
                            iVar12 = (iVar12) + (1);
                        } while ((iVar7) != (iVar12));
                    }
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_PARTY_TYPE.EMPTY_TILE:
                pSVar9 = Stage.Instance;
                iVar7 = pSVar9.GetCurrentMapWidth();
                pSVar9 = Stage.Instance;
                iVar5 = pSVar9.GetCurrentMapHeight();
                if ((0) < (iVar7))
                {
                    iVar12 = 0;
                    do
                    {
                        if ((0) < (iVar5))
                        {
                            iVar14 = 0;
                            do
                            {
                                VStack_78 = new(iVar12, iVar14);
                                pSVar9 = Stage.Instance;
                                iVar6 = pSVar9.GetCurrentMapTile(VStack_78);
                                if ((iVar6) < (1))
                                {
                                    this.NFPHFNGBNNO.Add(VStack_78);
                                }
                                iVar14 = (iVar14) + (1);
                            } while ((iVar5) != (iVar14));
                        }
                        iVar12 = (iVar12) + (1);
                    } while ((iVar12) != (iVar7));
                }
                break;
        }
        iVar12 = 0;
        while (true)
        {
            iVar7 = this_00.Count;
            if ((iVar7) <= (iVar12))
            {
                iVar7 = this.LIMCOEJMNKO.Count;
                if ((iVar7) < (1))
                {
                    iVar7 = this.NFPHFNGBNNO.Count;
                    bVar1 = (0) < (iVar7);
                }
                else
                {
                    bVar1 = true;
                }
                return bVar1;
            }
            pBVar10 = BattlePartyManager.Instance;
            iVar7 = this_00[iVar12];
            pBVar11 = pBVar10.GetPawnByUID(iVar7, false);
            if ((pBVar11) == (null))
            {
                break;
            }
            bVar1 = pBVar11.IsAppliedSpell(GameDefine.ESPELL_TYPE.HIDE, false);
            if (!(bVar1))
            {
                pLVar13 = this.LIMCOEJMNKO;
                iVar7 = this_00[iVar12];
                pLVar13.Add(iVar7);
            }
            iVar12 = (iVar12) + (1);
        }
        return false;
    }

    public bool Priority_CanAttackNextRangeTile()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION GVar3;
        EPARTY_TYPE GVar4;
        int iVar5;
        ECHARACTER_TYPE GVar6;
        int ONPGFEFNHOP;
        List<Vector2> this_00;
        UPTutorialManager this_01;
        List<Vector2> pLVar7;
        BattlePawn this_02;
        List<Vector2> pLVar8;
        Stage this_03;
        List<BattlePawn> this_04;
        BattlePawn pBVar9;
        BattlePawnStatus this_05;
        int iVar10;
        int index;
        int index_00;
        Vector2 VVar11;

        this_00 = this.IJKMDDFBNKL[this.LNENNGDCOMH];
        this_01 = UPTutorialManager.Instance;
        bVar1 = this_01.IsRunning;
        if (bVar1)
        {
            iVar2 = 0;
            pLVar7 = this_00;
        }
        else
        {
            pLVar7 = new();
            iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
            if ((0) < (iVar2))
            {
                iVar10 = 0;
                do
                {
                    this_02 = this.NJOPLFPJECE.GetMemberByIndex(iVar10, false, false);
                    bVar1 = this_02.IsCanAction();
                    if (bVar1)
                    {
                        VVar11 = this_02.GetStandTile();
                        GVar3 = this_02.GetCurrentDirection();
                        GVar4 = this_02.GetPartyType();
                        iVar5 = this_02.GetAttackRangeTableID();
                        pLVar8 = BattleUtility.GetAttackRangeTileList(VVar11, GVar3, GVar4, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        index = 0;
                        bVar1 = false;
                        while (true)
                        {
                            iVar5 = pLVar8.Count;
                            if ((iVar5) <= (index))
                            {
                                break;
                            }
                            this_03 = Stage.Instance;
                            VVar11 = pLVar8[index];
                            iVar5 = this_03.GetCurrentMapTile(VVar11);
                            if ((iVar5) < (1))
                            {
                                VVar11 = pLVar8[index];
                                GVar3 = this_02.GetCurrentDirection();
                                GVar4 = this_02.GetPartyType();
                                iVar5 = this_02.GetAttackRangeTableID();
                                this_04 = BattleUtility.GetTargetListInRange(VVar11, GVar3, GVar4, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                                index_00 = 0;
                                while (true)
                                {
                                    iVar5 = this_04.Count;
                                    if ((iVar5) <= (index_00))
                                    {
                                        break;
                                    }
                                    pBVar9 = this_04[index_00];
                                    this_05 = pBVar9.GetStatus();
                                    iVar5 = this_05.GetHPValue_Current();
                                    if ((0) < (iVar5))
                                    {
                                        pBVar9 = this_04[index_00];
                                        GVar6 = pBVar9.GetCharacterTypeEnum();
                                        if (GVar6 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                        {
                                            goto LAB_0189a624;
                                        }
                                        pBVar9 = this_04[index_00];
                                        iVar5 = pBVar9.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                        if ((0) < (iVar5))
                                        {
                                            goto LAB_0189a624;
                                        }
                                    }
                                    index_00 = (index_00) + (1);
                                }
                                if (!(bVar1))
                                {
                                    bVar1 = false;
                                    goto LAB_0189a70c;
                                }
                            LAB_0189a624:
                                VVar11 = pLVar8[index];
                                bVar1 = pLVar7.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                                if (!(bVar1))
                                {
                                    VVar11 = pLVar8[index];
                                    pLVar7.Add(VVar11);
                                }
                                bVar1 = true;
                            }
                        LAB_0189a70c:
                            index = (index) + (1);
                        }
                    }
                    iVar10 = (iVar10) + (1);
                } while ((iVar10) != (iVar2));
            }
            pLVar8 = new();
            iVar10 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                VVar11 = this_00[iVar10];
                bVar1 = pLVar7.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar11 = this_00[iVar10];
                    bVar1 = pLVar8.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar11 = this_00[iVar10];
                        pLVar8.Add(VVar11);
                    }
                }
                iVar10 = (iVar10) + (1);
            }
            pLVar7 = new();
            iVar10 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                VVar11 = this_00[iVar10];
                pLVar7.Add(VVar11);
                iVar10 = (iVar10) + (1);
            }
            iVar10 = 0;
            while (true)
            {
                iVar2 = pLVar8.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                VVar11 = pLVar8[iVar10];
                pLVar7.Remove(VVar11);
                iVar10 = (iVar10) + (1);
            }
            iVar2 = pLVar7.Count;
            if ((iVar2) < (1))
            {
                return false;
            }
            ONPGFEFNHOP = pLVar7.Count;
            iVar2 = Random_BaseInt(0, ONPGFEFNHOP);
        }
        VVar11 = pLVar7[iVar2];
        this.EACFAIMDPIF.x = VVar11.x;
        this.EACFAIMDPIF.y = VVar11.y;
        return true;
    }

    public bool Priority_CloseTargetInRange()
    {
        bool bVar1;
        EPARTY_TYPE ALPCFOBOJJK;
        ECHARACTER_TYPE GVar2;
        int iVar3;
        int uVar4;
        BattlePartyManager pBVar5;
        List<int> pLVar6;
        BattlePawn pBVar7;
        List<BattlePawn> this_00;
        UPTutorialManager pUVar8;
        List<Vector2> this_01;
        int iVar9;
        float fVar10;
        float fVar11;
        Vector2 VVar12;
        Vector2 VVar13;
        Vector3 VVar14;
        Vector3 VVar15;

        pBVar5 = BattlePartyManager.Instance;
        ALPCFOBOJJK = this.NJOPLFPJECE.GetPartyType();
        pLVar6 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(ALPCFOBOJJK, false);
        pBVar5 = BattlePartyManager.Instance;
        pBVar7 = pBVar5.GetPawnByUID(this.LNENNGDCOMH, false);
        VVar12 = pBVar7.GetCurrent2DPosition();
        fVar11 = 99999.0f;
        iVar9 = 0;
        do
        {
            iVar3 = pLVar6.Count;
            if ((iVar3) <= (iVar9))
            {
                this_00 = new();
                iVar9 = 0;
                while (true)
                {
                    iVar3 = pLVar6.Count;
                    if ((iVar3) <= (iVar9))
                    {
                        break;
                    }
                    pBVar5 = BattlePartyManager.Instance;
                    iVar3 = pLVar6[iVar9];
                    pBVar7 = pBVar5.GetPawnByUID(iVar3, false);
                    VVar13 = pBVar7.GetCurrent2DPosition();
                    fVar10 = Vector2.Distance(VVar12, VVar13);
                    if ((fVar10) == (fVar11))
                    {
                        this_00.Add(pBVar7);
                    }
                    iVar9 = (iVar9) + (1);
                }
                iVar3 = this_00.Count;
                if ((iVar3) < (1))
                {
                    bVar1 = false;
                }
                else
                {
                    pUVar8 = UPTutorialManager.Instance;
                    bVar1 = pUVar8.IsRunning;
                    if (bVar1)
                    {
                        iVar3 = 0;
                    }
                    else
                    {
                        uVar4 = this_00.Count;
                        iVar3 = Random_BaseInt(0, uVar4);
                    }
                    pBVar7 = this_00[iVar3];
                    VVar12 = pBVar7.GetStandTile();
                    this_01 = this.IJKMDDFBNKL[this.LNENNGDCOMH];
                    fVar11 = 99999.0f;
                    iVar9 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar9))
                        {
                            break;
                        }
                        VVar14 = BattleUtility.ConvertTileToWorldPos(VVar12);
                        VVar13 = this_01[iVar9];
                        VVar15 = BattleUtility.ConvertTileToWorldPos(VVar13);
                        fVar10 = Vector3.Distance(VVar14, VVar15);
                        if ((fVar11) <= (fVar10))
                        {
                            fVar10 = fVar11;
                        }
                        fVar11 = fVar10;
                        iVar9 = (iVar9) + (1);
                    }
                    pLVar6 = new();
                    iVar9 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar9))
                        {
                            break;
                        }
                        VVar14 = BattleUtility.ConvertTileToWorldPos(VVar12);
                        VVar13 = this_01[iVar9];
                        VVar15 = BattleUtility.ConvertTileToWorldPos(VVar13);
                        fVar10 = Vector3.Distance(VVar14, VVar15);
                        if ((fVar10) == (fVar11))
                        {
                            pLVar6.Add(iVar9);
                        }
                        iVar9 = (iVar9) + (1);
                    }
                    pUVar8 = UPTutorialManager.Instance;
                    bVar1 = pUVar8.IsRunning;
                    if (bVar1)
                    {
                        iVar3 = 0;
                    }
                    else
                    {
                        uVar4 = pLVar6.Count;
                        iVar3 = Random_BaseInt(0, uVar4);
                    }
                    iVar3 = pLVar6[iVar3];
                    VVar12 = this_01[iVar3];
                    bVar1 = true;
                    this.EACFAIMDPIF.x = VVar12.x;
                    this.EACFAIMDPIF.y = VVar12.y;
                }
                return bVar1;
            }
            pBVar5 = BattlePartyManager.Instance;
            iVar3 = pLVar6[iVar9];
            pBVar7 = pBVar5.GetPawnByUID(iVar3, false);
            GVar2 = pBVar7.GetCharacterTypeEnum();
            if (GVar2 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
            {
                iVar3 = pBVar7.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if ((0) < (iVar3))
                {
                    VVar13 = pBVar7.GetCurrent2DPosition();
                    fVar10 = Vector2.Distance(VVar12, VVar13);
                    if ((fVar10) < (fVar11))
                    {
                        fVar11 = fVar10;
                    }
                }
            }
            else
            {
                VVar13 = pBVar7.GetCurrent2DPosition();
                fVar10 = Vector2.Distance(VVar12, VVar13);
                if ((fVar10) < (fVar11))
                {
                    fVar11 = fVar10;
                }
            }
            iVar9 = (iVar9) + (1);
        } while (true);
    }

    public bool Priority_CurentHPMaxMember()
    {
        bool bVar1;
        int iVar2;
        int ONPGFEFNHOP;
        int iVar3;
        UPTutorialManager this_00;
        List<int> this_01;
        BattlePartyManager pBVar4;
        BattlePawn pBVar5;
        BattlePawnStatus pBVar6;
        List<int> this_02;
        int iVar7;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            this_02 = this.BEOKLGGGAKM;
            iVar3 = 0;
        }
        else
        {
            this_01 = new();
            iVar7 = 0;
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar7))
                {
                    break;
                }
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar7];
                pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                pBVar6 = pBVar5.GetStatus();
                iVar2 = pBVar6.GetHPValue_Current();
                if ((iVar3) < (iVar2))
                {
                    pBVar6 = pBVar5.GetStatus();
                    iVar3 = pBVar6.GetHPValue_Current();
                }
                iVar7 = (iVar7) + (1);
            }
            iVar7 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar7))
                {
                    break;
                }
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar7];
                pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                pBVar6 = pBVar5.GetStatus();
                iVar2 = pBVar6.GetHPValue_Current();
                if ((iVar2) == (iVar3))
                {
                    this_01.Add(iVar7);
                }
                iVar7 = (iVar7) + (1);
            }
            iVar3 = this_01.Count;
            if ((iVar3) < (1))
            {
                return false;
            }
            ONPGFEFNHOP = this_01.Count;
            iVar3 = Random_BaseInt(0, ONPGFEFNHOP);
            this_02 = this.BEOKLGGGAKM;
            iVar3 = this_01[iVar3];
        }
        iVar3 = this_02[iVar3];
        this.LNENNGDCOMH = iVar3;
        return true;
    }

    public bool Priority_CurrentAttackMaxMember()
    {
        bool bVar1;
        int iVar2;
        int ONPGFEFNHOP;
        int iVar3;
        UPTutorialManager this_00;
        List<int> this_01;
        BattlePartyManager pBVar4;
        BattlePawn pBVar5;
        BattlePawnStatus pBVar6;
        List<int> this_02;
        int iVar7;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            this_02 = this.BEOKLGGGAKM;
            iVar3 = 0;
        }
        else
        {
            this_01 = new();
            iVar7 = 0;
            iVar3 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar7))
                {
                    break;
                }
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar7];
                pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                pBVar6 = pBVar5.GetStatus();
                iVar2 = pBVar6.GetAttackValue_Current();
                if ((iVar3) < (iVar2))
                {
                    pBVar6 = pBVar5.GetStatus();
                    iVar3 = pBVar6.GetAttackValue_Current();
                }
                iVar7 = (iVar7) + (1);
            }
            iVar7 = 0;
            while (true)
            {
                iVar2 = this.BEOKLGGGAKM.Count;
                if ((iVar2) <= (iVar7))
                {
                    break;
                }
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = this.BEOKLGGGAKM[iVar7];
                pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                pBVar6 = pBVar5.GetStatus();
                iVar2 = pBVar6.GetAttackValue_Current();
                if ((iVar2) == (iVar3))
                {
                    this_01.Add(iVar7);
                }
                iVar7 = (iVar7) + (1);
            }
            iVar3 = this_01.Count;
            if ((iVar3) < (1))
            {
                return false;
            }
            ONPGFEFNHOP = this_01.Count;
            iVar3 = Random_BaseInt(0, ONPGFEFNHOP);
            this_02 = this.BEOKLGGGAKM;
            iVar3 = this_01[iVar3];
        }
        iVar3 = this_02[iVar3];
        this.LNENNGDCOMH = iVar3;
        return true;
    }

    public bool Priority_CurrentHPMinMember()
    {
        bool bVar1;
        int iVar2;
        int ONPGFEFNHOP;
        int iVar3;
        UPTutorialManager this_00;
        List<int> this_01;
        BattlePartyManager pBVar4;
        BattlePawn pBVar5;
        BattlePawnStatus pBVar6;
        List<int> this_02;
        int iVar7;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            this_02 = this.BEOKLGGGAKM;
            iVar3 = 0;
        }
        else
        {
            this_01 = new();
            iVar7 = 0;
            iVar2 = 9999999;
            while (true)
            {
                iVar3 = this.BEOKLGGGAKM.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                pBVar4 = BattlePartyManager.Instance;
                iVar3 = this.BEOKLGGGAKM[iVar7];
                pBVar5 = pBVar4.GetPawnByUID(iVar3, false);
                pBVar6 = pBVar5.GetStatus();
                iVar3 = pBVar6.GetHPValue_Current();
                if ((iVar3) < (iVar2))
                {
                    pBVar6 = pBVar5.GetStatus();
                    iVar2 = pBVar6.GetHPValue_Current();
                }
                iVar7 = (iVar7) + (1);
            }
            iVar7 = 0;
            while (true)
            {
                iVar3 = this.BEOKLGGGAKM.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                pBVar4 = BattlePartyManager.Instance;
                iVar3 = this.BEOKLGGGAKM[iVar7];
                pBVar5 = pBVar4.GetPawnByUID(iVar3, false);
                pBVar6 = pBVar5.GetStatus();
                iVar3 = pBVar6.GetHPValue_Current();
                if ((iVar3) == (iVar2))
                {
                    this_01.Add(iVar7);
                }
                iVar7 = (iVar7) + (1);
            }
            iVar3 = this_01.Count;
            if ((iVar3) < (1))
            {
                return false;
            }
            ONPGFEFNHOP = this_01.Count;
            iVar3 = Random_BaseInt(0, ONPGFEFNHOP);
            this_02 = this.BEOKLGGGAKM;
            iVar3 = this_01[iVar3];
        }
        iVar3 = this_02[iVar3];
        this.LNENNGDCOMH = iVar3;
        return true;
    }

    public bool Priority_InFoeRangeTile()
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar3;
        int ONPGFEFNHOP;
        List<Vector2> this_00;
        UPTutorialManager this_01;
        List<Vector2> pLVar4;
        BattlePartyManager pBVar5;
        List<int> this_02;
        BattlePawn this_03;
        Stage this_04;
        List<Vector2> pLVar6;
        int iVar7;
        int index;
        Vector2 VVar8;

        this_00 = this.IJKMDDFBNKL[this.LNENNGDCOMH];
        this_01 = UPTutorialManager.Instance;
        bVar1 = this_01.IsRunning;
        if (bVar1)
        {
            VVar8 = this_00[0];
        }
        else
        {
            pLVar4 = new();
            pBVar5 = BattlePartyManager.Instance;
            GVar2 = this.NJOPLFPJECE.GetPartyType();
            this_02 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GVar2, false);
            iVar7 = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                pBVar5 = BattlePartyManager.Instance;
                iVar3 = this_02[iVar7];
                this_03 = pBVar5.GetPawnByUID(iVar3, false);
                VVar8 = this_03.GetStandTile();
                KDKICOPMFKN = this_03.GetCurrentDirection();
                GVar2 = this_03.GetPartyType();
                iVar3 = this_03.GetAttackRangeTableID();
                pLVar6 = BattleUtility.GetAttackRangeTileList(VVar8, KDKICOPMFKN, GVar2, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                index = 0;
                while (true)
                {
                    iVar3 = pLVar6.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_04 = Stage.Instance;
                    VVar8 = pLVar6[index];
                    iVar3 = this_04.GetCurrentMapTile(VVar8);
                    if ((iVar3) < (1))
                    {
                        VVar8 = pLVar6[index];
                        bVar1 = pLVar4.Contains<Vector2>(VVar8, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar8 = pLVar6[index];
                            pLVar4.Add(VVar8);
                        }
                    }
                    index = (index) + (1);
                }
                iVar7 = (iVar7) + (1);
            }
            pLVar6 = new();
            iVar7 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                VVar8 = this_00[iVar7];
                bVar1 = pLVar4.Contains<Vector2>(VVar8, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar8 = this_00[iVar7];
                    bVar1 = pLVar6.Contains<Vector2>(VVar8, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar8 = this_00[iVar7];
                        pLVar6.Add(VVar8);
                    }
                }
                iVar7 = (iVar7) + (1);
            }
            pLVar4 = new();
            iVar7 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                VVar8 = this_00[iVar7];
                pLVar4.Add(VVar8);
                iVar7 = (iVar7) + (1);
            }
            iVar7 = 0;
            while (true)
            {
                iVar3 = pLVar6.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                VVar8 = pLVar6[iVar7];
                pLVar4.Remove(VVar8);
                iVar7 = (iVar7) + (1);
            }
            iVar3 = pLVar4.Count;
            if ((iVar3) < (1))
            {
                return false;
            }
            ONPGFEFNHOP = pLVar4.Count;
            iVar3 = Random_BaseInt(0, ONPGFEFNHOP);
            VVar8 = pLVar4[iVar3];
        }
        this.EACFAIMDPIF.x = VVar8.x;
        this.EACFAIMDPIF.y = VVar8.y;
        return true;
    }

    public bool Priority_MaxY_Position()
    {
        bool bVar1;
        int iVar2;
        int ONPGFEFNHOP;
        List<Vector2> this_00;
        UPTutorialManager this_01;
        List<int> this_02;
        int iVar3;
        int iVar4;
        Vector2 VVar5;

        this_00 = this.IJKMDDFBNKL[this.LNENNGDCOMH];
        iVar2 = this_00.Count;
        if ((iVar2) != (0))
        {
            this_01 = UPTutorialManager.Instance;
            bVar1 = this_01.IsRunning;
            if (bVar1)
            {
                iVar2 = 0;
            }
            else
            {
                iVar3 = 0;
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (iVar3))
                    {
                        break;
                    }
                    VVar5 = this_00[iVar3];
                    if ((iVar4) < (VVar5.y))
                    {
                        VVar5 = this_00[iVar3];
                        iVar4 = (int) VVar5.y;
                    }
                    iVar3 = (iVar3) + (1);
                }
                this_02 = new();
                iVar3 = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (iVar3))
                    {
                        break;
                    }
                    VVar5 = this_00[iVar3];
                    if ((VVar5.y) == (iVar4))
                    {
                        this_02.Add(iVar3);
                    }
                    iVar3 = (iVar3) + (1);
                }
                iVar2 = this_02.Count;
                if ((iVar2) < (1))
                {
                    return false;
                }
                ONPGFEFNHOP = this_02.Count;
                iVar2 = Random_BaseInt(0, ONPGFEFNHOP);
                iVar2 = this_02[iVar2];
            }
            VVar5 = this_00[iVar2];
            iVar2 = 1;
            this.EACFAIMDPIF = VVar5;
        }
        return iVar2 != 0;
    }

    public bool Priority_NotInFoeRangeTile()
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar3;
        int ONPGFEFNHOP;
        List<Vector2> this_00;
        UPTutorialManager this_01;
        List<Vector2> pLVar4;
        BattlePartyManager pBVar5;
        List<int> this_02;
        BattlePawn this_03;
        Stage this_04;
        List<Vector2> pLVar6;
        int iVar7;
        int index;
        Vector2 VVar8;

        this_00 = this.IJKMDDFBNKL[this.LNENNGDCOMH];
        this_01 = UPTutorialManager.Instance;
        bVar1 = this_01.IsRunning;
        if (bVar1)
        {
            VVar8 = this_00[0];
        }
        else
        {
            pLVar4 = new();
            pBVar5 = BattlePartyManager.Instance;
            GVar2 = this.NJOPLFPJECE.GetPartyType();
            this_02 = pBVar5.GetCurrentRoundFoeAllPawnUIDList(GVar2, false);
            iVar7 = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                pBVar5 = BattlePartyManager.Instance;
                iVar3 = this_02[iVar7];
                this_03 = pBVar5.GetPawnByUID(iVar3, false);
                VVar8 = this_03.GetStandTile();
                KDKICOPMFKN = this_03.GetCurrentDirection();
                GVar2 = this_03.GetPartyType();
                iVar3 = this_03.GetAttackRangeTableID();
                pLVar6 = BattleUtility.GetAttackRangeTileList(VVar8, KDKICOPMFKN, GVar2, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                index = 0;
                while (true)
                {
                    iVar3 = pLVar6.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_04 = Stage.Instance;
                    VVar8 = pLVar6[index];
                    iVar3 = this_04.GetCurrentMapTile(VVar8);
                    if ((iVar3) < (1))
                    {
                        VVar8 = pLVar6[index];
                        bVar1 = pLVar4.Contains<Vector2>(VVar8, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar8 = pLVar6[index];
                            pLVar4.Add(VVar8);
                        }
                    }
                    index = (index) + (1);
                }
                iVar7 = (iVar7) + (1);
            }
            pLVar6 = new();
            iVar7 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                VVar8 = this_00[iVar7];
                bVar1 = pLVar4.Contains<Vector2>(VVar8, BaseUtil.comparerVector2);
                if (bVar1)
                {
                    VVar8 = this_00[iVar7];
                    bVar1 = pLVar6.Contains<Vector2>(VVar8, BaseUtil.comparerVector2);
                    if (!(bVar1))
                    {
                        VVar8 = this_00[iVar7];
                        pLVar6.Add(VVar8);
                    }
                }
                iVar7 = (iVar7) + (1);
            }
            pLVar4 = new();
            iVar7 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                VVar8 = this_00[iVar7];
                pLVar4.Add(VVar8);
                iVar7 = (iVar7) + (1);
            }
            iVar7 = 0;
            while (true)
            {
                iVar3 = pLVar6.Count;
                if ((iVar3) <= (iVar7))
                {
                    break;
                }
                VVar8 = pLVar6[iVar7];
                pLVar4.Remove(VVar8);
                iVar7 = (iVar7) + (1);
            }
            iVar3 = pLVar4.Count;
            if ((iVar3) < (1))
            {
                return false;
            }
            ONPGFEFNHOP = pLVar4.Count;
            iVar3 = Random_BaseInt(0, ONPGFEFNHOP);
            VVar8 = pLVar4[iVar3];
        }
        this.EACFAIMDPIF = VVar8;
        return true;
    }

    public bool Priority_RandomMember()
    {
        bool bVar1;
        int ONPGFEFNHOP;
        int iVar2;
        UPTutorialManager this_00;
        List<int> this_01;

        this_00 = UPTutorialManager.Instance;
        if ((this_00) != (null))
        {
            bVar1 = this_00.IsRunning;
            this_01 = this.BEOKLGGGAKM;
            if (bVar1)
            {
                iVar2 = 0;
            }
            else
            {
                ONPGFEFNHOP = this_01.Count;
                iVar2 = Random_BaseInt(0, ONPGFEFNHOP);
                this_01 = this.BEOKLGGGAKM;
            }
            iVar2 = this_01[iVar2];
            this.LNENNGDCOMH = iVar2;
            return true;
        }
        return false;
    }

    public bool Priority_RandomTile()
    {
        bool bVar1;
        int ONPGFEFNHOP;
        int index;
        List<Vector2> this_00;
        UPTutorialManager this_01;
        Vector2 VVar2;

        this_00 = this.IJKMDDFBNKL[this.LNENNGDCOMH];
        this_01 = UPTutorialManager.Instance;
        bVar1 = this_01.IsRunning;
        if (bVar1)
        {
            index = 0;
        }
        else
        {
            ONPGFEFNHOP = this_00.Count;
            index = Random_BaseInt(0, ONPGFEFNHOP);
        }
        VVar2 = this_00[index];
        this.EACFAIMDPIF = VVar2;
        return true;
    }

    public bool InnerCheckTargetFiltering_Type(GameDefine.EAI_SKILL_TARGET_TYPE EGPPCBMDBIB)
    {
        int iVar1;
        GameDefine.ESKILL_RANGE_TYPE GVar2;
        ESKILL_TARGET_TYPE uVar3;
        bool bVar4;
        int JAGFKANNONE;
        int iVar5;
        ECHARACTER_TYPE GVar6;
        int iVar7;
        EPARTY_TYPE GVar8;
        GameDefine.EDIRECTION GVar9;
        EPARTY_TYPE GVar10;
        GameDefine.EFRIEND_FOE_TYPE GVar11;
        int iVar12;
        List<int> this_00;
        List<int> pLVar13;
        List<int> pLVar14;
        List<Vector2> this_01;
        List<Vector2> pLVar15;
        List<Vector2> pLVar16;
        Stage pSVar17;
        BattlePawn pBVar18;
        BattlePartyManager pBVar19;
        BattlePawn pBVar20;
        List<BattlePawn> pLVar21;
        BattlePawnStatus pBVar22;
        Pawn pPVar23;
        BattleParty pBVar24;
        int iVar25;
        int iVar26;
        List<int> ppLVar27;
        int iVar28;
        Vector2 KOMIJCMCGKM;
        Vector2 KOMIJCMCGKM_00;
        Vector2 KOMIJCMCGKM_01;
        Vector2 KOMIJCMCGKM_02;
        Vector2 KOMIJCMCGKM_03;
        Vector2 KOMIJCMCGKM_04;
        Vector2 KOMIJCMCGKM_05;
        Vector2 KOMIJCMCGKM_06;
        Vector2 VVar34;
        Vector2 KOMIJCMCGKM_07;
        BattlePawnSkillStr GStack_138;

        this_00 = new();
        pLVar13 = new();
        pLVar14 = new();
        this_01 = new();
        pLVar15 = new();
        switch (EGPPCBMDBIB)
        {
            case GameDefine.EAI_SKILL_TARGET_TYPE.CAN_COOP_ATTACK_TARGET:
                pLVar13 = new();
                iVar12 = this.NJOPLFPJECE.GetMemberCount(false, false);
                if ((0) < (iVar12))
                {
                    iVar25 = 0;
                    ppLVar27 = this.LIMCOEJMNKO;
                    do
                    {
                        pBVar20 = this.NJOPLFPJECE.GetMemberByIndex(iVar25, false, false);
                        bVar4 = pBVar20.IsCanUseSkill(false, false);
                        if (bVar4)
                        {
                            iVar7 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            if ((0) < (iVar7))
                            {
                                iVar28 = 0;
                                do
                                {
                                    GStack_138 = pBVar20.GetNormalSkill(iVar28, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                    uVar3 = GStack_138.mTargetTypeEnum;
                                    GVar2 = GStack_138.mRangeTypeEnum;
                                    if (((((GStack_138.mTypeEnum) == ESKILL_TYPE.DAMAGE) && ((GStack_138.mWaitingCoolTime_Origin) < (1))) && ((GStack_138.mCoolTime_Current) < (1))) && ((GStack_138.mIsHideSkill) == (false)))
                                    {
                                        pBVar19 = BattlePartyManager.Instance;
                                        pBVar24 = this.NJOPLFPJECE;
                                        iVar5 = pBVar20.GetUID();
                                        bVar4 = pBVar19.IsEnoughActionPoint(pBVar24, iVar5, true, iVar28, false);
                                        if (bVar4)
                                        {
                                            VVar34 = pBVar20.GetStandTile();
                                            GVar9 = pBVar20.GetCurrentDirection();
                                            GVar8 = pBVar20.GetPartyType();
                                            iVar5 = pBVar20.GetAttackRangeTableID();
                                            KOMIJCMCGKM = VVar34;
                                            pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM, GVar9, GVar8, iVar5, false, GVar2, uVar3);
                                            pLVar14 = new();
                                            iVar26 = 0;
                                            while (true)
                                            {
                                                iVar5 = pLVar21.Count;
                                                if ((iVar5) <= (iVar26))
                                                {
                                                    break;
                                                }
                                                pPVar23 = pLVar21[iVar26];
                                                iVar5 = pPVar23.GetUID();
                                                pLVar14.Add(iVar5);
                                                iVar26 = (iVar26) + (1);
                                            }
                                            iVar26 = 0;
                                            while (true)
                                            {
                                                iVar5 = ppLVar27.Count;
                                                if ((iVar5) <= (iVar26))
                                                {
                                                    break;
                                                }
                                                iVar5 = ppLVar27[iVar26];
                                                bVar4 = pLVar14.Contains(iVar5);
                                                if (bVar4)
                                                {
                                                    pBVar24 = this.NJOPLFPJECE;
                                                    iVar5 = pBVar20.GetUID();
                                                    JAGFKANNONE = ppLVar27[iVar26];
                                                    bVar4 = pBVar24.IsCoopAvailable(iVar5, iVar28, JAGFKANNONE);
                                                    if (bVar4)
                                                    {
                                                        iVar5 = ppLVar27[iVar26];
                                                        bVar4 = pLVar13.Contains(iVar5);
                                                        if (!(bVar4))
                                                        {
                                                            iVar5 = ppLVar27[iVar26];
                                                            pLVar13.Add(iVar5);
                                                        }
                                                    }
                                                }
                                                iVar26 = (iVar26) + (1);
                                            }
                                        }
                                    }
                                    iVar28 = (iVar28) + (1);
                                } while ((iVar28) != (iVar7));
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    } while ((iVar25) != (iVar12));
                }
                ppLVar27 = this.LIMCOEJMNKO;
                iVar25 = 0;
                while (true)
                {
                    iVar12 = ppLVar27.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    iVar12 = ppLVar27[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (!(bVar4))
                    {
                        iVar12 = ppLVar27[iVar25];
                        bVar4 = this_00.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = ppLVar27[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = ppLVar27;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = ppLVar27;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.CURRENT_HP_50_LESS_TARGET:
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    pBVar22 = pBVar20.GetStatus();
                    iVar12 = pBVar22.GetHPValue_Current();
                    pBVar22 = pBVar20.GetStatus();
                    iVar7 = pBVar22.GetHPValue_Origin();
                    iVar28 = 0;
                    if ((iVar7) != (0))
                    {
                        iVar28 = ((iVar12) * (100)) / (iVar7);
                    }
                    iVar12 = Mathf.FloorToInt(iVar28);
                    if ((0x31) < (iVar12))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        this_00.Add(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.CURRENT_HP_50_LESS_FRIEND_IN_RANGE_TARGET:
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    iVar28 = 0;
                    while (true)
                    {
                        iVar12 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if ((iVar12) <= (iVar28))
                        {
                            break;
                        }
                        GStack_138 = pBVar20.GetNormalSkill(iVar28, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        uVar3 = GStack_138.mTargetTypeEnum;
                        GVar2 = GStack_138.mRangeTypeEnum;
                        if ((((GStack_138.mWaitingCoolTime_Current) < (1)) && ((GStack_138.mCoolTime_Current) < (1))) && ((GStack_138.mIsHideSkill) == (false)))
                        {
                            pBVar19 = BattlePartyManager.Instance;
                            iVar12 = pBVar20.GetPartyUID();
                            pBVar24 = pBVar19.GetPartyByUID(iVar12);
                            pBVar19 = BattlePartyManager.Instance;
                            iVar12 = pBVar20.GetUID();
                            bVar4 = pBVar19.IsEnoughActionPoint(pBVar24, iVar12, true, iVar28, false);
                            if (bVar4)
                            {
                                VVar34 = pBVar20.GetStandTile();
                                GVar9 = pBVar20.GetCurrentDirection();
                                GVar8 = pBVar20.GetPartyType();
                                iVar12 = pBVar20.GetAttackRangeTableID();
                                KOMIJCMCGKM_00 = VVar34;
                                pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_00, GVar9, GVar8, iVar12, false, GVar2, uVar3);
                                iVar26 = 0;
                                while (true)
                                {
                                    iVar12 = pLVar21.Count;
                                    if ((iVar12) <= (iVar26))
                                    {
                                        break;
                                    }
                                    pBVar18 = pLVar21[iVar26];
                                    pBVar22 = pBVar18.GetStatus();
                                    iVar12 = pBVar22.GetHPValue_Current();
                                    if ((0) < (iVar12))
                                    {
                                        pBVar18 = pLVar21[iVar26];
                                        pBVar22 = pBVar18.GetStatus();
                                        iVar12 = pBVar22.GetHPValue_Current();
                                        pBVar18 = pLVar21[iVar26];
                                        pBVar22 = pBVar18.GetStatus();
                                        iVar7 = pBVar22.GetHPValue_Origin();
                                        iVar1 = 0;
                                        if ((iVar7) != (0))
                                        {
                                            iVar1 = ((iVar12) * (100)) / (iVar7);
                                        }
                                        iVar12 = Mathf.FloorToInt(iVar1);
                                        pBVar18 = pLVar21[iVar26];
                                        GVar8 = pBVar18.GetPartyType();
                                        GVar10 = this.NJOPLFPJECE.GetPartyType();
                                        GVar11 = BattleUtility.IsFriendOrFoe(GVar8, GVar10);
                                        if (((iVar12) < (0x32)) && (GVar11 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND)))
                                        {
                                            iVar12 = this.LIMCOEJMNKO[iVar25];
                                            bVar4 = this_00.Contains(iVar12);
                                            if (!(bVar4))
                                            {
                                                iVar12 = this.LIMCOEJMNKO[iVar25];
                                                this_00.Add(iVar12);
                                            }
                                            goto code_r0x018a9dc4;
                                        }
                                    }
                                    iVar26 = (iVar26) + (1);
                                }
                            }
                        }
                        iVar28 = (iVar28) + (1);
                    }
                code_r0x018a9dc4:
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (!(bVar4))
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.FRIEND_IN_RANGE_TARGET:
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    iVar28 = 0;
                    while (true)
                    {
                        iVar12 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if ((iVar12) <= (iVar28))
                        {
                            break;
                        }
                        GStack_138 = pBVar20.GetNormalSkill(iVar28, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        uVar3 = GStack_138.mTargetTypeEnum;
                        GVar2 = GStack_138.mRangeTypeEnum;
                        if ((((GStack_138.mWaitingCoolTime_Current) < (1)) && ((GStack_138.mCoolTime_Current) < (1))) && ((GStack_138.mIsHideSkill) == (false)))
                        {
                            pBVar19 = BattlePartyManager.Instance;
                            iVar12 = pBVar20.GetPartyUID();
                            pBVar24 = pBVar19.GetPartyByUID(iVar12);
                            pBVar19 = BattlePartyManager.Instance;
                            iVar12 = pBVar20.GetUID();
                            bVar4 = pBVar19.IsEnoughActionPoint(pBVar24, iVar12, true, iVar28, false);
                            if (bVar4)
                            {
                                VVar34 = pBVar20.GetStandTile();
                                GVar9 = pBVar20.GetCurrentDirection();
                                GVar8 = pBVar20.GetPartyType();
                                iVar12 = pBVar20.GetAttackRangeTableID();
                                KOMIJCMCGKM_01 = VVar34;
                                pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_01, GVar9, GVar8, iVar12, false, GVar2, uVar3);
                                iVar26 = 0;
                                while (true)
                                {
                                    iVar12 = pLVar21.Count;
                                    if ((iVar12) <= (iVar26))
                                    {
                                        break;
                                    }
                                    pBVar18 = pLVar21[iVar26];
                                    pBVar22 = pBVar18.GetStatus();
                                    iVar12 = pBVar22.GetHPValue_Current();
                                    if ((0) < (iVar12))
                                    {
                                        pBVar18 = pLVar21[iVar26];
                                        GVar8 = pBVar18.GetPartyType();
                                        GVar10 = this.NJOPLFPJECE.GetPartyType();
                                        GVar11 = BattleUtility.IsFriendOrFoe(GVar8, GVar10);
                                        if (GVar11 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                                        {
                                            iVar12 = this.LIMCOEJMNKO[iVar25];
                                            bVar4 = this_00.Contains(iVar12);
                                            if (!(bVar4))
                                            {
                                                iVar12 = this.LIMCOEJMNKO[iVar25];
                                                this_00.Add(iVar12);
                                            }
                                            goto code_r0x018aa394;
                                        }
                                    }
                                    iVar26 = (iVar26) + (1);
                                }
                            }
                        }
                        iVar28 = (iVar28) + (1);
                    }
                code_r0x018aa394:
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (!(bVar4))
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.MAYBE_CAN_DIE_TARGET:
                pLVar13 = new();
                iVar12 = this.NJOPLFPJECE.GetMemberCount(false, false);
                if ((0) < (iVar12))
                {
                    iVar25 = 0;
                    ppLVar27 = this.LIMCOEJMNKO;
                    do
                    {
                        pBVar20 = this.NJOPLFPJECE.GetMemberByIndex(iVar25, false, false);
                        bVar4 = pBVar20.IsCanUseSkill(false, false);
                        if (bVar4)
                        {
                            iVar7 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            if ((0) < (iVar7))
                            {
                                iVar28 = 0;
                                do
                                {
                                    GStack_138 = pBVar20.GetNormalSkill(iVar28, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                    uVar3 = GStack_138.mTargetTypeEnum;
                                    GVar2 = GStack_138.mRangeTypeEnum;
                                    if ((((GStack_138.mWaitingCoolTime_Current) < (1)) && ((GStack_138.mCoolTime_Current) < (1))) && ((GStack_138.mIsHideSkill) == (false)))
                                    {
                                        pBVar19 = BattlePartyManager.Instance;
                                        pBVar24 = this.NJOPLFPJECE;
                                        iVar5 = pBVar20.GetUID();
                                        bVar4 = pBVar19.IsEnoughActionPoint(pBVar24, iVar5, true, iVar28, false);
                                        if (bVar4)
                                        {
                                            VVar34 = pBVar20.GetStandTile();
                                            GVar9 = pBVar20.GetCurrentDirection();
                                            GVar8 = pBVar20.GetPartyType();
                                            iVar5 = pBVar20.GetAttackRangeTableID();
                                            KOMIJCMCGKM_02 = VVar34;
                                            pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_02, GVar9, GVar8, iVar5, false, GVar2, uVar3);
                                            pLVar14 = new();
                                            iVar26 = 0;
                                            while (true)
                                            {
                                                iVar5 = pLVar21.Count;
                                                if ((iVar5) <= (iVar26))
                                                {
                                                    break;
                                                }
                                                pPVar23 = pLVar21[iVar26];
                                                iVar5 = pPVar23.GetUID();
                                                pLVar14.Add(iVar5);
                                                iVar26 = (iVar26) + (1);
                                            }
                                            iVar26 = 0;
                                            while (true)
                                            {
                                                iVar5 = ppLVar27.Count;
                                                if ((iVar5) <= (iVar26))
                                                {
                                                    break;
                                                }
                                                pBVar19 = BattlePartyManager.Instance;
                                                iVar5 = ppLVar27[iVar26];
                                                pBVar18 = pBVar19.GetPawnByUID(iVar5, false);
                                                iVar5 = ppLVar27[iVar26];
                                                bVar4 = pLVar14.Contains(iVar5);
                                                if (bVar4)
                                                {
                                                    var uStack_88 = 0;
                                                    iVar5 = BattleUtility.SimulateRemainHP_ApplyDamage(pBVar20, pBVar18, iVar28, ref uStack_88);
                                                    if ((iVar5) < (1))
                                                    {
                                                        iVar5 = ppLVar27[iVar26];
                                                        bVar4 = pLVar13.Contains(iVar5);
                                                        if (!(bVar4))
                                                        {
                                                            iVar5 = ppLVar27[iVar26];
                                                            pLVar13.Add(iVar5);
                                                        }
                                                    }
                                                }
                                                iVar26 = (iVar26) + (1);
                                            }
                                        }
                                    }
                                    iVar28 = (iVar28) + (1);
                                } while ((iVar28) != (iVar7));
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    } while ((iVar25) != (iVar12));
                }
                ppLVar27 = this.LIMCOEJMNKO;
                iVar25 = 0;
                while (true)
                {
                    iVar12 = ppLVar27.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    iVar12 = ppLVar27[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (!(bVar4))
                    {
                        iVar12 = ppLVar27[iVar25];
                        bVar4 = this_00.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = ppLVar27[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = ppLVar27;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = ppLVar27;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.ENEMY_IN_RANGE_FRIEND_TARGET:
                pBVar19 = BattlePartyManager.Instance;
                GVar8 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar19.GetCurrentRoundFoeAllPawnUIDList(GVar8, false);
                iVar25 = 0;
                while (true)
                {
                    iVar12 = pLVar13.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = pLVar13[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    VVar34 = pBVar20.GetStandTile();
                    GVar9 = pBVar20.GetCurrentDirection();
                    GVar8 = pBVar20.GetPartyType();
                    iVar12 = pBVar20.GetAttackRangeTableID();
                    KOMIJCMCGKM_03 = VVar34;
                    pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_03, GVar9, GVar8, iVar12, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar28 = 0;
                    while (true)
                    {
                        iVar12 = pLVar21.Count;
                        if ((iVar12) <= (iVar28))
                        {
                            break;
                        }
                        pBVar20 = pLVar21[iVar28];
                        pBVar22 = pBVar20.GetStatus();
                        iVar12 = pBVar22.GetHPValue_Current();
                        if ((0) < (iVar12))
                        {
                            pPVar23 = pLVar21[iVar28];
                            iVar12 = pPVar23.GetUID();
                            bVar4 = pLVar14.Contains(iVar12);
                            if (!(bVar4))
                            {
                                pPVar23 = pLVar21[iVar28];
                                iVar12 = pPVar23.GetUID();
                                pLVar14.Add(iVar12);
                            }
                        }
                        iVar28 = (iVar28) + (1);
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    bVar4 = pLVar14.Contains(iVar12);
                    if (!(bVar4))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        bVar4 = this_00.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.ENEMY_IN_RANGE_EMPTY_TILE:
                pLVar13.Clear();
                pBVar19 = BattlePartyManager.Instance;
                GVar8 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar19.GetCurrentRoundFoeAllPawnUIDList(GVar8, false);
                pLVar15.Clear();
                iVar25 = 0;
                while (true)
                {
                    iVar12 = pLVar13.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = pLVar13[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    VVar34 = pBVar20.GetStandTile();
                    GVar9 = pBVar20.GetCurrentDirection();
                    GVar8 = pBVar20.GetPartyType();
                    iVar12 = pBVar20.GetAttackRangeTableID();
                    pLVar16 = BattleUtility.GetAttackRangeTileList(VVar34, GVar9, GVar8, iVar12, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                    iVar28 = 0;
                    while (true)
                    {
                        iVar12 = pLVar16.Count;
                        if ((iVar12) <= (iVar28))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar34 = pLVar16[iVar28];
                        iVar12 = pSVar17.GetCurrentMapTile(VVar34);
                        if ((iVar12) < (1))
                        {
                            VVar34 = pLVar16[iVar28];
                            bVar4 = pLVar15.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                            if (!(bVar4))
                            {
                                VVar34 = pLVar16[iVar28];
                                pLVar15.Add(VVar34);
                            }
                        }
                        iVar28 = (iVar28) + (1);
                    }
                    iVar25 = (iVar25) + (1);
                }
                this_01.Clear();
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.NFPHFNGBNNO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    VVar34 = this.NFPHFNGBNNO[iVar25];
                    bVar4 = pLVar15.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                    if (!(bVar4))
                    {
                        VVar34 = this.NFPHFNGBNNO[iVar25];
                        bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                        if (!(bVar4))
                        {
                            VVar34 = this.NFPHFNGBNNO[iVar25];
                            this_01.Add(VVar34);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_01.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar15 = this.NFPHFNGBNNO;
                    VVar34 = this_01[iVar25];
                    pLVar15.Remove(VVar34);
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.CENTER_MAP_EMPTY_TILE:
                iVar25 = 0;
                do
                {
                    iVar12 = this.NFPHFNGBNNO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        iVar25 = 0;
                        while (true)
                        {
                            iVar12 = this_01.Count;
                            if ((iVar12) <= (iVar25))
                            {
                                break;
                            }
                            pLVar15 = this.NFPHFNGBNNO;
                            VVar34 = this_01[iVar25];
                            pLVar15.Remove(VVar34);
                            iVar25 = (iVar25) + (1);
                        }
                        break;
                    }
                    VVar34 = this.NFPHFNGBNNO[iVar25];
                    if ((VVar34.x) < (1.0f))
                    {
                        VVar34 = this.NFPHFNGBNNO[iVar25];
                        bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                        if (!(bVar4))
                        {
                            VVar34 = this.NFPHFNGBNNO[iVar25];
                            this_01.Add(VVar34);
                        }
                    }
                    else
                    {
                        VVar34 = this.NFPHFNGBNNO[iVar25];
                        if ((3.0f) < (VVar34.x))
                        {
                            VVar34 = this.NFPHFNGBNNO[iVar25];
                            bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                            if (!(bVar4))
                            {
                                VVar34 = this.NFPHFNGBNNO[iVar25];
                                this_01.Add(VVar34);
                            }
                        } else
                        {
                            VVar34 = this.NFPHFNGBNNO[iVar25];
                            if ((VVar34.y) < (1.0f))
                            {
                                VVar34 = this.NFPHFNGBNNO[iVar25];
                                bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                                if (!(bVar4))
                                {
                                    VVar34 = this.NFPHFNGBNNO[iVar25];
                                    this_01.Add(VVar34);
                                }
                            } else
                            {
                                VVar34 = this.NFPHFNGBNNO[iVar25];
                                if ((5.0f) < (VVar34.y))
                                {
                                    VVar34 = this.NFPHFNGBNNO[iVar25];
                                    bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                                    if (!(bVar4))
                                    {
                                        VVar34 = this.NFPHFNGBNNO[iVar25];
                                        this_01.Add(VVar34);
                                    }
                                }
                            }
                        }
                    }
                    iVar25 = (iVar25) + (1);
                } while (true);
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.MEMBER_RANGE_EMPTY_TILE:
                iVar12 = this.HEMAONHKENF.Count;
                if ((0) < (iVar12))
                {
                    pLVar15 = new();
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this.HEMAONHKENF.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        pBVar19 = BattlePartyManager.Instance;
                        iVar12 = this.HEMAONHKENF[iVar25];
                        pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                        VVar34 = pBVar20.GetStandTile();
                        GVar9 = pBVar20.GetCurrentDirection();
                        GVar8 = pBVar20.GetPartyType();
                        iVar12 = pBVar20.GetAttackRangeTableID();
                        pLVar16 = BattleUtility.GetAttackRangeTileList(VVar34, GVar9, GVar8, iVar12, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                        iVar28 = 0;
                        while (true)
                        {
                            iVar12 = pLVar16.Count;
                            if ((iVar12) <= (iVar28))
                            {
                                break;
                            }
                            pSVar17 = Stage.Instance;
                            VVar34 = pLVar16[iVar28];
                            iVar12 = pSVar17.GetCurrentMapTile(VVar34);
                            if ((iVar12) < (1))
                            {
                                VVar34 = pLVar16[iVar28];
                                bVar4 = pLVar15.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                                if (!(bVar4))
                                {
                                    VVar34 = pLVar16[iVar28];
                                    pLVar15.Add(VVar34);
                                }
                            }
                            iVar28 = (iVar28) + (1);
                        }
                        iVar25 = (iVar25) + (1);
                    }
                    this_01.Clear();
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this.NFPHFNGBNNO.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        VVar34 = this.NFPHFNGBNNO[iVar25];
                        bVar4 = pLVar15.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                        if (!(bVar4))
                        {
                            VVar34 = this.NFPHFNGBNNO[iVar25];
                            bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                            if (!(bVar4))
                            {
                                VVar34 = this.NFPHFNGBNNO[iVar25];
                                this_01.Add(VVar34);
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    }
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this_01.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        pLVar15 = this.NFPHFNGBNNO;
                        VVar34 = this_01[iVar25];
                        pLVar15.Remove(VVar34);
                        iVar25 = (iVar25) + (1);
                    }
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.ENEMY_OUT_RANGE_EMPTY_TILE:
                pBVar19 = BattlePartyManager.Instance;
                GVar8 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar19.GetCurrentRoundFoeAllPawnUIDList(GVar8, false);
                pLVar15.Clear();
                iVar25 = 0;
                while (true)
                {
                    iVar12 = pLVar13.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = pLVar13[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    VVar34 = pBVar20.GetStandTile();
                    GVar9 = pBVar20.GetCurrentDirection();
                    GVar8 = pBVar20.GetPartyType();
                    iVar12 = pBVar20.GetAttackRangeTableID();
                    pLVar16 = BattleUtility.GetAttackRangeTileList(VVar34, GVar9, GVar8, iVar12, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                    iVar28 = 0;
                    while (true)
                    {
                        iVar12 = pLVar16.Count;
                        if ((iVar12) <= (iVar28))
                        {
                            break;
                        }
                        pSVar17 = Stage.Instance;
                        VVar34 = pLVar16[iVar28];
                        iVar12 = pSVar17.GetCurrentMapTile(VVar34);
                        if ((iVar12) < (1))
                        {
                            VVar34 = pLVar16[iVar28];
                            bVar4 = pLVar15.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                            if (!(bVar4))
                            {
                                VVar34 = pLVar16[iVar28];
                                pLVar15.Add(VVar34);
                            }
                        }
                        iVar28 = (iVar28) + (1);
                    }
                    iVar25 = (iVar25) + (1);
                }
                this_01.Clear();
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.NFPHFNGBNNO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    VVar34 = this.NFPHFNGBNNO[iVar25];
                    bVar4 = pLVar15.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                    if (bVar4)
                    {
                        VVar34 = this.NFPHFNGBNNO[iVar25];
                        bVar4 = this_01.Contains<Vector2>(VVar34, BaseUtil.comparerVector2);
                        if (!(bVar4))
                        {
                            VVar34 = this.NFPHFNGBNNO[iVar25];
                            this_01.Add(VVar34);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_01.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar15 = this.NFPHFNGBNNO;
                    VVar34 = this_01[iVar25];
                    pLVar15.Remove(VVar34);
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.ENEMY_IN_RANGE_MAYBE_CAN_DIE_MY_MEMBER_TARGET_EXCEPT_OBSTACLE_GIMMICK:
                pBVar19 = BattlePartyManager.Instance;
                GVar8 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar19.GetCurrentRoundFoeAllPawnUIDList(GVar8, false);
                iVar25 = 0;
                while (true)
                {
                    iVar12 = pLVar13.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = pLVar13[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    iVar12 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if ((0) < (iVar12))
                    {
                        iVar28 = 0;
                        do
                        {
                            GStack_138 = pBVar20.GetNormalSkill(iVar28, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            uVar3 = GStack_138.mTargetTypeEnum;
                            GVar2 = GStack_138.mRangeTypeEnum;
                            if ((((GStack_138.mWaitingCoolTime_Current) < (1)) && ((GStack_138.mCoolTime_Current) < (1))) && ((GStack_138.mIsHideSkill) == (false)))
                            {
                                pBVar19 = BattlePartyManager.Instance;
                                iVar7 = pBVar20.GetPartyUID();
                                pBVar24 = pBVar19.GetPartyByUID(iVar7);
                                pBVar19 = BattlePartyManager.Instance;
                                iVar7 = pBVar20.GetUID();
                                bVar4 = pBVar19.IsEnoughActionPoint(pBVar24, iVar7, true, iVar28, false);
                                if (bVar4)
                                {
                                    VVar34 = pBVar20.GetStandTile();
                                    GVar9 = pBVar20.GetCurrentDirection();
                                    GVar8 = pBVar20.GetPartyType();
                                    iVar7 = pBVar20.GetAttackRangeTableID();
                                    KOMIJCMCGKM_04 = VVar34;
                                    pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_04, GVar9, GVar8, iVar7, false, GVar2, uVar3);
                                    iVar26 = 0;
                                    while (true)
                                    {
                                        iVar7 = pLVar21.Count;
                                        if ((iVar7) <= (iVar26))
                                        {
                                            break;
                                        }
                                        pBVar18 = pLVar21[iVar26];
                                        iVar7 = pBVar18.GetPartyUID();
                                        iVar5 = this.NJOPLFPJECE.GetUID();
                                        if ((iVar7) == (iVar5))
                                        {
                                            pBVar18 = pLVar21[iVar26];
                                            pBVar22 = pBVar18.GetStatus();
                                            iVar7 = pBVar22.GetHPValue_Current();
                                            if ((0) < (iVar7))
                                            {
                                                var uStack_88 = 0;
                                                pBVar18 = pLVar21[iVar26];
                                                iVar7 = BattleUtility.SimulateRemainHP_ApplyDamage(pBVar20, pBVar18, iVar28, ref uStack_88);
                                                if ((iVar7) < (1))
                                                {
                                                    pPVar23 = pLVar21[iVar26];
                                                    iVar7 = pPVar23.GetUID();
                                                    bVar4 = pLVar14.Contains(iVar7);
                                                    if (!(bVar4))
                                                    {
                                                        pPVar23 = pLVar21[iVar26];
                                                        iVar7 = pPVar23.GetUID();
                                                        pLVar14.Add(iVar7);
                                                    }
                                                }
                                            }
                                        }
                                        iVar26 = (iVar26) + (1);
                                    }
                                }
                            }
                            iVar28 = (iVar28) + (1);
                        } while ((iVar28) != (iVar12));
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar12 = pLVar14.Count;
                if ((iVar12) < (1))
                {
                    this.LIMCOEJMNKO.Clear();
                }
                else
                {
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this.LIMCOEJMNKO.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        bVar4 = pLVar14.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            bVar4 = this_00.Contains(iVar12);
                            if (!(bVar4))
                            {
                                iVar12 = this.LIMCOEJMNKO[iVar25];
                                this_00.Add(iVar12);
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    }
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this_00.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        bVar4 = pLVar13.Contains(iVar12);
                        if (!(bVar4))
                        {
                            pLVar13 = this.LIMCOEJMNKO;
                            iVar12 = this_00[iVar25];
                            pLVar13.Remove(iVar12);
                        }
                        iVar25 = (iVar25) + (1);
                    }
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.ATTACKRANGE_IN_FOE_TARGET:
                pLVar13 = new();
                iVar12 = this.NJOPLFPJECE.GetMemberCount(false, false);
                if ((0) < (iVar12))
                {
                    iVar25 = 0;
                    do
                    {
                        pBVar20 = this.NJOPLFPJECE.GetMemberByIndex(iVar25, false, false);
                        bVar4 = pBVar20.IsCanUseSkill(false, false);
                        if (bVar4)
                        {
                            iVar7 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            if ((0) < (iVar7))
                            {
                                iVar28 = 0;
                                do
                                {
                                    GStack_138 = pBVar20.GetNormalSkill(iVar28, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                    GVar2 = GStack_138.mRangeTypeEnum;
                                    if ((((GStack_138.mWaitingCoolTime_Current) < (1)) && ((GStack_138.mCoolTime_Current) < (1))) && ((GStack_138.mIsHideSkill) == (false)))
                                    {
                                        pBVar19 = BattlePartyManager.Instance;
                                        pBVar24 = this.NJOPLFPJECE;
                                        iVar5 = pBVar20.GetUID();
                                        bVar4 = pBVar19.IsEnoughActionPoint(pBVar24, iVar5, true, iVar28, false);
                                        if (bVar4)
                                        {
                                            VVar34 = pBVar20.GetStandTile();
                                            GVar9 = pBVar20.GetCurrentDirection();
                                            GVar8 = pBVar20.GetPartyType();
                                            iVar5 = pBVar20.GetAttackRangeTableID();
                                            KOMIJCMCGKM_05 = VVar34;
                                            pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_05, GVar9, GVar8, iVar5, false, GVar2, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                                            iVar26 = 0;
                                            while (true)
                                            {
                                                iVar5 = pLVar21.Count;
                                                if ((iVar5) <= (iVar26))
                                                {
                                                    break;
                                                }
                                                pPVar23 = pLVar21[iVar26];
                                                iVar5 = pPVar23.GetUID();
                                                bVar4 = pLVar13.Contains(iVar5);
                                                if (!(bVar4))
                                                {
                                                    pPVar23 = pLVar21[iVar26];
                                                    iVar5 = pPVar23.GetUID();
                                                    pLVar13.Add(iVar5);
                                                }
                                                iVar26 = (iVar26) + (1);
                                            }
                                        }
                                    }
                                    iVar28 = (iVar28) + (1);
                                } while ((iVar28) != (iVar7));
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    } while ((iVar25) != (iVar12));
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (!(bVar4))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        bVar4 = this_00.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.EXIST_ENEMY_IN_ATTACKRANGE_FRIEND_TARGET:
                pLVar13 = new();
                iVar12 = this.NJOPLFPJECE.GetMemberCount(false, false);
                if ((0) < (iVar12))
                {
                    iVar25 = 0;
                    do
                    {
                        pBVar20 = this.NJOPLFPJECE.GetMemberByIndex(iVar25, false, false);
                        bVar4 = pBVar20.IsCanUseSkill(false, false);
                        if (bVar4)
                        {
                            VVar34 = pBVar20.GetStandTile();
                            GVar9 = pBVar20.GetCurrentDirection();
                            GVar8 = pBVar20.GetPartyType();
                            iVar7 = pBVar20.GetAttackRangeTableID();
                            KOMIJCMCGKM_06 = VVar34;
                            pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_06, GVar9, GVar8, iVar7, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                            iVar7 = pLVar21.Count;
                            if ((0) < (iVar7))
                            {
                                iVar7 = pBVar20.GetUID();
                                bVar4 = pLVar13.Contains(iVar7);
                                if (!(bVar4))
                                {
                                    iVar7 = pBVar20.GetUID();
                                    pLVar13.Add(iVar7);
                                }
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    } while ((iVar12) != (iVar25));
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (!(bVar4))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        bVar4 = this_00.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.BOSS_IN_RANGE_ENEMY_TARGET:
                iVar12 = this.NJOPLFPJECE.GetMemberCount(false, false);
                if ((0) < (iVar12))
                {
                    iVar25 = 0;
                    do
                    {
                        pBVar20 = this.NJOPLFPJECE.GetMemberByIndex(iVar25, false, false);
                        bVar4 = pBVar20.GetIsBoss();
                        if (bVar4)
                        {
                            goto code_r0x018ad590;
                        }
                        iVar25 = (iVar25) + (1);
                    } while ((iVar25) < (iVar12));
                }
                pBVar20 = null;
            code_r0x018ad590:
                bVar4 = pBVar20 != null;
                if (bVar4)
                {
                    VVar34 = pBVar20.GetStandTile();
                    GVar9 = pBVar20.GetCurrentDirection();
                    GVar8 = pBVar20.GetPartyType();
                    iVar12 = pBVar20.GetAttackRangeTableID();
                    KOMIJCMCGKM_07 = VVar34;
                    pLVar21 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM_07, GVar9, GVar8, iVar12, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = pLVar21.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        pBVar20 = pLVar21[iVar25];
                        pBVar22 = pBVar20.GetStatus();
                        iVar12 = pBVar22.GetHPValue_Current();
                        if ((0) < (iVar12))
                        {
                            GVar8 = this.NJOPLFPJECE.GetPartyType();
                            pBVar20 = pLVar21[iVar25];
                            GVar10 = pBVar20.GetPartyType();
                            GVar11 = BattleUtility.IsFriendOrFoe(GVar8, GVar10);
                            if (GVar11 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                            {
                                pPVar23 = pLVar21[iVar25];
                                iVar12 = pPVar23.GetUID();
                                bVar4 = pLVar14.Contains(iVar12);
                                if (!(bVar4))
                                {
                                    pPVar23 = pLVar21[iVar25];
                                    iVar12 = pPVar23.GetUID();
                                    pLVar14.Add(iVar12);
                                }
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    }
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this.LIMCOEJMNKO.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        bVar4 = pLVar14.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            bVar4 = this_00.Contains(iVar12);
                            if (!(bVar4))
                            {
                                iVar12 = this.LIMCOEJMNKO[iVar25];
                                this_00.Add(iVar12);
                            }
                        }
                        iVar25 = (iVar25) + (1);
                    }
                    iVar25 = 0;
                    while (true)
                    {
                        iVar12 = this_00.Count;
                        if ((iVar12) <= (iVar25))
                        {
                            break;
                        }
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        bVar4 = pLVar13.Contains(iVar12);
                        if (bVar4)
                        {
                            pLVar13 = this.LIMCOEJMNKO;
                            iVar12 = this_00[iVar25];
                            pLVar13.Remove(iVar12);
                        }
                        iVar25 = (iVar25) + (1);
                    }
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.PRIORITY_TARGET:
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    iVar12 = pBVar20.GetUID();
                    iVar7 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
                    if ((iVar12) != (iVar7))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        this_00.Add(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.GIMMICK_EXCEPT_OBSTACLE:
                iVar25 = 0;
                do
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        iVar25 = 0;
                        while (true)
                        {
                            iVar12 = this_00.Count;
                            if ((iVar12) <= (iVar25))
                            {
                                break;
                            }
                            pLVar13 = this.LIMCOEJMNKO;
                            iVar12 = this_00[iVar25];
                            bVar4 = pLVar13.Contains(iVar12);
                            if (bVar4)
                            {
                                pLVar13 = this.LIMCOEJMNKO;
                                iVar12 = this_00[iVar25];
                                pLVar13.Remove(iVar12);
                            }
                            iVar25 = (iVar25) + (1);
                        }
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    GVar6 = pBVar20.GetCharacterTypeEnum();
                    if (GVar6 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                    {
                        iVar12 = pBVar20.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        if ((iVar12) < (1))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    else
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        this_00.Add(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                } while (true);
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.NEXUS:
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    bVar4 = pBVar20.IsNexus();
                    if (!(bVar4))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        this_00.Add(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_TYPE.CURRENT_HP_50_LESS_AND_ENEMY_IN_RANGE_FRIEND_TARGET:
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    pBVar22 = pBVar20.GetStatus();
                    iVar12 = pBVar22.GetHPValue_Current();
                    pBVar22 = pBVar20.GetStatus();
                    iVar7 = pBVar22.GetHPValue_Origin();
                    iVar28 = 0;
                    if ((iVar7) != (0))
                    {
                        iVar28 = ((iVar12) * (100)) / (iVar7);
                    }
                    iVar12 = Mathf.FloorToInt(iVar28);
                    if ((0x31) < (iVar12))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        this_00.Add(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                this_00.Clear();
                pBVar19 = BattlePartyManager.Instance;
                GVar8 = this.NJOPLFPJECE.GetPartyType();
                pLVar13 = pBVar19.GetCurrentRoundFoeAllPawnUIDList(GVar8, false);
                iVar25 = 0;
                while (true)
                {
                    iVar12 = pLVar13.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pBVar19 = BattlePartyManager.Instance;
                    iVar12 = pLVar13[iVar25];
                    pBVar20 = pBVar19.GetPawnByUID(iVar12, false);
                    VVar34 = pBVar20.GetStandTile();
                    GVar9 = pBVar20.GetCurrentDirection();
                    GVar8 = pBVar20.GetPartyType();
                    iVar12 = pBVar20.GetAttackRangeTableID();
                    pLVar21 = BattleUtility.GetTargetListInRange(VVar34, GVar9, GVar8, iVar12, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                    iVar28 = 0;
                    while (true)
                    {
                        iVar12 = pLVar21.Count;
                        if ((iVar12) <= (iVar28))
                        {
                            break;
                        }
                        pBVar20 = pLVar21[iVar28];
                        pBVar22 = pBVar20.GetStatus();
                        iVar12 = pBVar22.GetHPValue_Current();
                        if ((0) < (iVar12))
                        {
                            pPVar23 = pLVar21[iVar28];
                            iVar12 = pPVar23.GetUID();
                            bVar4 = pLVar14.Contains(iVar12);
                            if (!(bVar4))
                            {
                                pPVar23 = pLVar21[iVar28];
                                iVar12 = pPVar23.GetUID();
                                pLVar14.Add(iVar12);
                            }
                        }
                        iVar28 = (iVar28) + (1);
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this.LIMCOEJMNKO.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    iVar12 = this.LIMCOEJMNKO[iVar25];
                    bVar4 = pLVar14.Contains(iVar12);
                    if (!(bVar4))
                    {
                        iVar12 = this.LIMCOEJMNKO[iVar25];
                        bVar4 = this_00.Contains(iVar12);
                        if (!(bVar4))
                        {
                            iVar12 = this.LIMCOEJMNKO[iVar25];
                            this_00.Add(iVar12);
                        }
                    }
                    iVar25 = (iVar25) + (1);
                }
                iVar25 = 0;
                while (true)
                {
                    iVar12 = this_00.Count;
                    if ((iVar12) <= (iVar25))
                    {
                        break;
                    }
                    pLVar13 = this.LIMCOEJMNKO;
                    iVar12 = this_00[iVar25];
                    bVar4 = pLVar13.Contains(iVar12);
                    if (bVar4)
                    {
                        pLVar13 = this.LIMCOEJMNKO;
                        iVar12 = this_00[iVar25];
                        pLVar13.Remove(iVar12);
                    }
                    iVar25 = (iVar25) + (1);
                }
                this_00.Clear();
                break;
        }
        this_00.Clear();
        iVar12 = this.LIMCOEJMNKO.Count;
        if ((iVar12) < (1))
        {
            iVar12 = this.NFPHFNGBNNO.Count;
            bVar4 = (0) < (iVar12);
        }
        else
        {
            bVar4 = true;
        }
        return bVar4;
    }

    public List<Vector2> Filter_CanAttackNextTurn(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION GVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        ECHARACTER_TYPE GVar5;
        List<Vector2> pLVar6;
        List<Vector2> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<Vector2> this_03;
        List<Vector2> this_04;
        Stage pSVar7;
        List<BattlePawn> this_05;
        List<BattlePawn> this_06;
        BattlePawn pBVar8;
        BattlePawnStatus this_07;
        BattlePawn pDVar9;
        int iVar10;
        int index;
        Vector2 VVar11;

        pLVar6 = new();
        this_00 = new();
        pLVar6.Clear();
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPawnByUID(PFHNJGECLJK, false);
        VVar11 = this_02.GetStandTile();
        GVar2 = this_02.GetCurrentDirection();
        GVar3 = this_02.GetPartyType();
        iVar4 = this_02.GetAttackRangeTableID();
        this_03 = BattleUtility.GetAttackRangeTileList(VVar11, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        this_04 = new();
        iVar10 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar10))
            {
                break;
            }
            pSVar7 = Stage.Instance;
            VVar11 = this_03[iVar10];
            iVar4 = pSVar7.GetCurrentMapTile(VVar11);
            if ((0) < (iVar4))
            {
                VVar11 = this_03[iVar10];
                this_04.Add(VVar11);
            }
            iVar10 = (iVar10) + (1);
        }
        iVar10 = 0;
        while (true)
        {
            iVar4 = this_04.Count;
            if ((iVar4) <= (iVar10))
            {
                break;
            }
            VVar11 = this_04[iVar10];
            this_03.Remove(VVar11);
            iVar10 = (iVar10) + (1);
        }
        iVar10 = 0;
        while (true)
        {
            iVar4 = this_03.Count;
            if ((iVar4) <= (iVar10))
            {
                break;
            }
            pSVar7 = Stage.Instance;
            VVar11 = this_03[iVar10];
            iVar4 = pSVar7.GetCurrentMapTile(VVar11);
            if ((iVar4) < (1))
            {
                VVar11 = this_03[iVar10];
                bVar1 = pLVar6.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar11 = this_03[iVar10];
                    pLVar6.Add(VVar11);
                }
            }
            iVar10 = (iVar10) + (1);
        }
        iVar10 = 0;
        do
        {
            iVar4 = pLVar6.Count;
            if ((iVar4) <= (iVar10))
            {
                pLVar6 = new();
                iVar10 = 0;
                do
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (iVar10))
                    {
                        return pLVar6;
                    }
                    VVar11 = this_03[iVar10];
                    bVar1 = this_00.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                    if (bVar1)
                    {
                        VVar11 = this_03[iVar10];
                        bVar1 = pLVar6.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                        if (!(bVar1))
                        {
                            VVar11 = this_03[iVar10];
                            pLVar6.Add(VVar11);
                        }
                    }
                    iVar10 = (iVar10) + (1);
                } while (true);
            }
            VVar11 = pLVar6[iVar10];
            GVar2 = this_02.GetCurrentDirection();
            GVar3 = this_02.GetPartyType();
            iVar4 = this_02.GetAttackRangeTableID();
            this_05 = BattleUtility.GetTargetListInRange(VVar11, GVar2, GVar3, iVar4, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
            this_06 = new();
            index = 0;
            while (true)
            {
                iVar4 = this_05.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                pBVar8 = this_05[index];
                GVar5 = pBVar8.GetCharacterTypeEnum();
                if (GVar5 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                {
                    pBVar8 = this_05[index];
                    iVar4 = pBVar8.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if ((0) < (iVar4))
                    {
                        pBVar8 = this_05[index];
                        this_07 = pBVar8.GetStatus();
                        iVar4 = this_07.GetHPValue_Current();
                        if ((0) < (iVar4))
                        {
                            pDVar9 = this_05[index];
                            bVar1 = this_06.Contains(pDVar9);
                            if (!(bVar1))
                            {
                                pDVar9 = this_05[index];
                                this_06.Add(pDVar9);
                            }
                        }
                    }
                }
                else
                {
                    pBVar8 = this_05[index];
                    this_07 = pBVar8.GetStatus();
                    iVar4 = this_07.GetHPValue_Current();
                    if ((0) < (iVar4))
                    {
                        pDVar9 = this_05[index];
                        bVar1 = this_06.Contains(pDVar9);
                        if (!(bVar1))
                        {
                            pDVar9 = this_05[index];
                            this_06.Add(pDVar9);
                        }
                    }
                }
                index = (index) + (1);
            }
            iVar4 = this_06.Count;
            if ((0) < (iVar4))
            {
                VVar11 = pLVar6[iVar10];
                bVar1 = this_00.Contains<Vector2>(VVar11, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar11 = pLVar6[iVar10];
                    this_00.Add(VVar11);
                }
            }
            iVar10 = (iVar10) + (1);
        } while (true);
    }

    public List<Vector2> Filter_InDangerMemberNextTurn(int PFHNJGECLJK)
    {
        int iVar1;
        bool bVar2;
        GameDefine.EDIRECTION GVar3;
        EPARTY_TYPE GVar4;
        int iVar5;
        int iVar6;
        List<Vector2> pLVar7;
        List<Vector2> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<Vector2> this_03;
        List<Vector2> this_04;
        Stage pSVar8;
        List<BattlePawn> pLVar9;
        List<BattlePawn> this_05;
        BattlePawn pDVar10;
        BattlePawn pBVar11;
        BattlePawnStatus pBVar12;
        int iVar13;
        int iVar14;
        int index;
        Vector2 VVar15;

        pLVar7 = new();
        this_00 = new();
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPawnByUID(PFHNJGECLJK, false);
        VVar15 = this_02.GetStandTile();
        GVar3 = this_02.GetCurrentDirection();
        GVar4 = this_02.GetPartyType();
        iVar5 = this_02.GetAttackRangeTableID();
        this_03 = BattleUtility.GetAttackRangeTileList(VVar15, GVar3, GVar4, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        this_04 = new();
        iVar13 = 0;
        while (true)
        {
            iVar5 = this_03.Count;
            if ((iVar5) <= (iVar13))
            {
                break;
            }
            pSVar8 = Stage.Instance;
            VVar15 = this_03[iVar13];
            iVar5 = pSVar8.GetCurrentMapTile(VVar15);
            if ((0) < (iVar5))
            {
                VVar15 = this_03[iVar13];
                this_04.Add(VVar15);
            }
            iVar13 = (iVar13) + (1);
        }
        iVar13 = 0;
        while (true)
        {
            iVar5 = this_04.Count;
            if ((iVar5) <= (iVar13))
            {
                break;
            }
            VVar15 = this_04[iVar13];
            this_03.Remove(VVar15);
            iVar13 = (iVar13) + (1);
        }
        iVar13 = 0;
        while (true)
        {
            iVar5 = this_03.Count;
            if ((iVar5) <= (iVar13))
            {
                break;
            }
            pSVar8 = Stage.Instance;
            VVar15 = this_03[iVar13];
            iVar5 = pSVar8.GetCurrentMapTile(VVar15);
            if ((iVar5) < (1))
            {
                VVar15 = this_03[iVar13];
                bVar2 = pLVar7.Contains<Vector2>(VVar15, BaseUtil.comparerVector2);
                if (!(bVar2))
                {
                    VVar15 = this_03[iVar13];
                    pLVar7.Add(VVar15);
                }
            }
            iVar13 = (iVar13) + (1);
        }
        iVar13 = 0;
        do
        {
            iVar5 = pLVar7.Count;
            if ((iVar5) <= (iVar13))
            {
                pLVar7 = new();
                iVar13 = 0;
                do
                {
                    iVar5 = this_03.Count;
                    if ((iVar5) <= (iVar13))
                    {
                        return pLVar7;
                    }
                    VVar15 = this_03[iVar13];
                    bVar2 = this_00.Contains<Vector2>(VVar15, BaseUtil.comparerVector2);
                    if (!(bVar2))
                    {
                        VVar15 = this_03[iVar13];
                        bVar2 = pLVar7.Contains<Vector2>(VVar15, BaseUtil.comparerVector2);
                        if (!(bVar2))
                        {
                            VVar15 = this_03[iVar13];
                            pLVar7.Add(VVar15);
                        }
                    }
                    iVar13 = (iVar13) + (1);
                } while (true);
            }
            VVar15 = pLVar7[iVar13];
            GVar3 = this_02.GetCurrentDirection();
            GVar4 = this_02.GetPartyType();
            iVar5 = this_02.GetAttackRangeTableID();
            pLVar9 = BattleUtility.GetTargetListInRange(VVar15, GVar3, GVar4, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
            this_05 = new();
            iVar14 = 0;
            while (true)
            {
                iVar5 = pLVar9.Count;
                if ((iVar5) <= (iVar14))
                {
                    break;
                }
                pBVar11 = pLVar9[iVar14];
                pBVar12 = pBVar11.GetStatus();
                iVar5 = pBVar12.GetHPValue_Current();
                if ((0) < (iVar5))
                {
                    pDVar10 = pLVar9[iVar14];
                    bVar2 = this_05.Contains(pDVar10);
                    if (!(bVar2))
                    {
                        pDVar10 = pLVar9[iVar14];
                        this_05.Add(pDVar10);
                    }
                }
                iVar14 = (iVar14) + (1);
            }
            iVar14 = 0;
            while (true)
            {
                iVar5 = this_05.Count;
                if ((iVar5) <= (iVar14))
                {
                    break;
                }
                pBVar11 = this_05[iVar14];
                VVar15 = pBVar11.GetStandTile();
                pBVar11 = this_05[iVar14];
                GVar3 = pBVar11.GetCurrentDirection();
                pBVar11 = this_05[iVar14];
                GVar4 = pBVar11.GetPartyType();
                pBVar11 = this_05[iVar14];
                iVar5 = pBVar11.GetAttackRangeTableID();
                pLVar9 = BattleUtility.GetTargetListInRange(VVar15, GVar3, GVar4, iVar5, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                index = 0;
                while (true)
                {
                    iVar5 = pLVar9.Count;
                    if ((iVar5) <= (index))
                    {
                        break;
                    }
                    pBVar11 = pLVar9[index];
                    pBVar12 = pBVar11.GetStatus();
                    iVar5 = pBVar12.GetHPValue_Current();
                    if ((0) < (iVar5))
                    {
                        pBVar11 = pLVar9[index];
                        pBVar12 = pBVar11.GetStatus();
                        iVar5 = pBVar12.GetHPValue_Current();
                        pBVar11 = pLVar9[index];
                        pBVar12 = pBVar11.GetStatus();
                        iVar6 = pBVar12.GetHPValue_Origin();
                        iVar1 = 0;
                        if ((iVar6) != (0))
                        {
                            iVar1 = ((iVar5) * (100)) / (iVar6);
                        }
                        iVar5 = Mathf.FloorToInt(iVar1);
                        if ((iVar5) < (0x1e))
                        {
                            VVar15 = pLVar7[iVar13];
                            bVar2 = this_00.Contains<Vector2>(VVar15, BaseUtil.comparerVector2);
                            if (!(bVar2))
                            {
                                VVar15 = pLVar7[iVar13];
                                this_00.Add(VVar15);
                            }
                            goto LAB_01894a28;
                        }
                    }
                    index = (index) + (1);
                }
                iVar14 = (iVar14) + (1);
            }
        LAB_01894a28:
            iVar13 = (iVar13) + (1);
        } while (true);
    }

    public List<Vector2> Filter_InMyRange(int PFHNJGECLJK)
    {
        bool bVar1;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar2;
        List<Vector2> this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        List<Vector2> pLVar3;
        List<Vector2> this_03;
        Stage pSVar4;
        int iVar5;
        Vector2 VVar6;

        this_00 = new();
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPawnByUID(PFHNJGECLJK, false);
        VVar6 = this_02.GetStandTile();
        KDKICOPMFKN = this_02.GetCurrentDirection();
        KJOBEDEELDL = this_02.GetPartyType();
        iVar2 = this_02.GetAttackRangeTableID();
        pLVar3 = BattleUtility.GetAttackRangeTileList(VVar6, KDKICOPMFKN, KJOBEDEELDL, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
        this_03 = new();
        iVar5 = 0;
        while (true)
        {
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (iVar5))
            {
                break;
            }
            pSVar4 = Stage.Instance;
            VVar6 = pLVar3[iVar5];
            iVar2 = pSVar4.GetCurrentMapTile(VVar6);
            if ((0) < (iVar2))
            {
                VVar6 = pLVar3[iVar5];
                this_03.Add(VVar6);
            }
            iVar5 = (iVar5) + (1);
        }
        iVar5 = 0;
        while (true)
        {
            iVar2 = this_03.Count;
            if ((iVar2) <= (iVar5))
            {
                break;
            }
            VVar6 = this_03[iVar5];
            pLVar3.Remove(VVar6);
            iVar5 = (iVar5) + (1);
        }
        iVar5 = 0;
        while (true)
        {
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (iVar5))
            {
                break;
            }
            pSVar4 = Stage.Instance;
            VVar6 = pLVar3[iVar5];
            iVar2 = pSVar4.GetCurrentMapTile(VVar6);
            if ((iVar2) < (1))
            {
                VVar6 = pLVar3[iVar5];
                bVar1 = this_00.Contains<Vector2>(VVar6, BaseUtil.comparerVector2);
                if (!(bVar1))
                {
                    VVar6 = pLVar3[iVar5];
                    this_00.Add(VVar6);
                }
            }
            iVar5 = (iVar5) + (1);
        }
        pLVar3 = new();
        iVar5 = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (iVar5))
            {
                return pLVar3;
            }
            VVar6 = this_00[iVar5];
            if ((pLVar3) == (null))
            {
                break;
            }
            pLVar3.Add(VVar6);
            iVar5 = (iVar5) + (1);
        }
        return pLVar3;
    }

    public List<int> InnerCheckTargetPriority(GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE EPDPJOKPMNN, List<int> BONIGDDLPGB)
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int key;
        int iVar3;
        int iVar4;
        int iVar5;
        ECHARACTER_TYPE GVar6;
        List<int> this_00;
        List<int> pLVar7;
        BattlePartyManager pBVar8;
        BattlePawn pBVar9;
        UPTutorialManager pUVar10;
        Dictionary<int, int> this_01;
        List<BattlePawn> this_02;
        Pawn pPVar11;
        bool uVar12;
        BattlePawnStatus pBVar13;
        GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO;
        Vector2 VVar14;
        BattlePawnSkillStr auStack_140;

        this_00 = new();
        if ((BONIGDDLPGB) == (null))
        {
            return this_00;
        }
        iVar2 = BONIGDDLPGB.Count;
        if ((iVar2) < (1))
        {
            return this_00;
        }
        pLVar7 = new();
        if (EAI_SKILL_TARGET_PRIORITY_TYPE.NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_FIX < (EPDPJOKPMNN))
        {
            if ((EPDPJOKPMNN) == (GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.PRIORITY_TARGET))
            {
                iVar2 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                iVar2 = BONIGDDLPGB.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                iVar3 = 0;
                while (true)
                {
                    pBVar8 = BattlePartyManager.Instance;
                    iVar2 = BONIGDDLPGB[iVar3];
                    pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                    iVar2 = pBVar9.GetUID();
                    if ((this.NJOPLFPJECE) == (null))
                    {
                        break;
                    }
                    iVar5 = this.NJOPLFPJECE.GetAIPriorityTargetPawnUID();
                    if ((iVar2) == (iVar5))
                    {
                        iVar2 = pBVar9.GetUID();
                        this_00.Add(iVar2);
                    }
                    iVar3 = (iVar3) + (1);
                    iVar2 = BONIGDDLPGB.Count;
                    if ((iVar2) <= (iVar3))
                    {
                        return this_00;
                    }
                }
            }
            if ((EPDPJOKPMNN) == (GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.GIMMICK_EXCEPT_OBSTACLE))
            {
                pLVar7 = new();
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        GVar6 = pBVar9.GetCharacterTypeEnum();
                        if (GVar6 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                        {
                            iVar2 = pBVar9.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            if ((0) < (iVar2))
                            {
                                iVar2 = BONIGDDLPGB[iVar3];
                                pLVar7.Add(iVar2);
                            }
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                BONIGDDLPGB = pLVar7;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
            }
            else
            {
                if ((EPDPJOKPMNN) != (GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.NEXUS))
                {
                    return this_00;
                }
                pLVar7 = new();
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        bVar1 = pBVar9.IsNexus();
                        if (bVar1)
                        {
                            iVar2 = BONIGDDLPGB[iVar3];
                            pLVar7.Add(iVar2);
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                BONIGDDLPGB = pLVar7;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
            }
            iVar2 = 0;
            iVar2 = BONIGDDLPGB[iVar2];
            pLVar7 = this_00;
            pLVar7.Add(iVar2);
            return this_00;
        }
        switch (EPDPJOKPMNN)
        {
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.DAMAGE_UP_SPELL_HAVE_TARGET:
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        bVar1 = pBVar9.IsAppliedSpell(GameDefine.ESPELL_TYPE.TARGET_DAMAGE_UP, false);
                        if (bVar1)
                        {
                            iVar2 = BONIGDDLPGB[iVar3];
                            bVar1 = pLVar7.Contains(iVar2);
                            if (!(bVar1))
                            {
                                iVar2 = BONIGDDLPGB[iVar3];
                                pLVar7.Add(iVar2);
                            }
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                iVar2 = pLVar7[0];
                pLVar7.Add(iVar2);
                return this_00;
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.DEFENSE_DOWN_SPELL_HAVE_TARGET:
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        bVar1 = pBVar9.IsAppliedSpell(GameDefine.ESPELL_TYPE.DEFENSE_DOWN, false);
                        if (bVar1)
                        {
                            iVar2 = BONIGDDLPGB[iVar3];
                            bVar1 = pLVar7.Contains(iVar2);
                            if (!(bVar1))
                            {
                                iVar2 = BONIGDDLPGB[iVar3];
                                pLVar7.Add(iVar2);
                            }
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                iVar2 = pLVar7[0];
                pLVar7.Add(iVar2);
                return this_00;
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.CURRENT_HP_MIN_TARGET:
                iVar3 = 9999999;
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar4 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar4];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        pBVar13 = pBVar9.GetStatus();
                        iVar2 = pBVar13.GetHPValue_Current();
                        if ((iVar2) <= (iVar3))
                        {
                            pBVar13 = pBVar9.GetStatus();
                            iVar3 = pBVar13.GetHPValue_Current();
                        }
                        iVar4 = (iVar4) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar4) < (iVar2));
                }
                pLVar7 = new();
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar4 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar4];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        pBVar13 = pBVar9.GetStatus();
                        iVar2 = pBVar13.GetHPValue_Current();
                        if ((iVar2) == (iVar3))
                        {
                            pLVar7.Add(iVar4);
                        }
                        iVar4 = (iVar4) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar4) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        iVar2 = BONIGDDLPGB[iVar2];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.CURRENT_HP_MAX_TARGET:
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        pBVar13 = pBVar9.GetStatus();
                        iVar2 = pBVar13.GetHPValue_Current();
                        if ((-(1)) < (iVar2))
                        {
                            pBVar13 = pBVar9.GetStatus();
                            pBVar13.GetHPValue_Current();
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                pLVar7 = new();
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        pBVar13 = pBVar9.GetStatus();
                        iVar2 = pBVar13.GetHPValue_Current();
                        if ((iVar2) == (0))
                        {
                            pLVar7.Add(iVar3);
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        iVar2 = BONIGDDLPGB[iVar2];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                break;
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.MAX_COOP_JOIN_COUNT_TARGET:
                this_01 = new();
                iVar2 = this.NJOPLFPJECE.GetMemberCount(false, false);
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar9 = this.NJOPLFPJECE.GetMemberByIndex(iVar3, false, false);
                        bVar1 = pBVar9.IsCanUseSkill(false, false);
                        if (bVar1)
                        {
                            auStack_140 = pBVar9.GetCoopAttackSkill();
                            DMAOBFPEHBO = auStack_140.mRangeTypeEnum;
                            if (((0) < (auStack_140.mTableID)) && ((auStack_140.mIsHideSkill) == (false)))
                            {
                                DFJNGGIOHHO = auStack_140.mTargetTypeEnum;
                                VVar14 = pBVar9.GetStandTile();
                                KDKICOPMFKN = pBVar9.GetCurrentDirection();
                                KJOBEDEELDL = pBVar9.GetPartyType();
                                iVar5 = pBVar9.GetAttackRangeTableID();
                                this_02 = BattleUtility.GetTargetListInRange(VVar14, KDKICOPMFKN, KJOBEDEELDL, iVar5, false, DMAOBFPEHBO, DFJNGGIOHHO);
                                iVar4 = 0;
                                while (true)
                                {
                                    iVar5 = this_02.Count;
                                    if ((iVar5) <= (iVar4))
                                    {
                                        break;
                                    }
                                    pPVar11 = this_02[iVar4];
                                    iVar5 = pPVar11.GetUID();
                                    bVar1 = BONIGDDLPGB.Contains(iVar5);
                                    if (bVar1)
                                    {
                                        pPVar11 = this_02[iVar4];
                                        iVar5 = pPVar11.GetUID();
                                        bVar1 = this_01.ContainsKey(iVar5);
                                        pPVar11 = this_02[iVar4];
                                        iVar5 = pPVar11.GetUID();
                                        if (bVar1)
                                        {
                                            iVar5 = this_01[iVar5];
                                            pPVar11 = this_02[iVar4];
                                            key = pPVar11.GetUID();
                                            this_01[key] = (iVar5) + (1);
                                        }
                                        else
                                        {
                                            this_01.Add(iVar5, 1);
                                        }
                                    }
                                    iVar4 = (iVar4) + (1);
                                }
                            }
                        }
                        iVar3 = (iVar3) + (1);
                    } while ((iVar3) != (iVar2));
                }
                var auStack_140_1 = this_01.GetEnumerator();
                var uStack_90 = auStack_140_1;
                iVar3 = 0;
                uVar12 = uStack_90.MoveNext();
                while (uVar12)
                {
                    var uStack_98 = uStack_90.Current;
                    iVar4 = uStack_98.Value;
                    if ((iVar3) <= (iVar4))
                    {
                        uStack_98 = uStack_90.Current;
                        iVar3 = uStack_98.Value;
                    }
                    uVar12 = uStack_90.MoveNext();
                }
                if ((iVar3) < (1))
                {
                    return this_00;
                }
                auStack_140_1 = this_01.GetEnumerator();
                uStack_90 = auStack_140_1;
                BONIGDDLPGB = new();
                uVar12 = uStack_90.MoveNext();
                while (uVar12)
                {
                    var uStack_98 = uStack_90.Current;
                    iVar4 = uStack_98.Value;
                    if ((iVar4) == (iVar3))
                    {
                        uStack_98 = uStack_90.Current;
                        iVar2 = uStack_98.Key;
                        BONIGDDLPGB.Add(iVar2);
                    }
                    uVar12 = uStack_90.MoveNext();
                }
                iVar2 = BONIGDDLPGB.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = BONIGDDLPGB.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = BONIGDDLPGB[iVar3];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                iVar2 = 0;
                iVar2 = BONIGDDLPGB[iVar2];
                pLVar7 = this_00;
                pLVar7.Add(iVar2);
                return this_00;
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.CURRENT_ATTACK_MAX_TARGET:
                iVar2 = BONIGDDLPGB.Count;
                if ((iVar2) < (1))
                {
                    iVar2 = 0;
                }
                else
                {
                    iVar2 = 0;
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar5 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar5, false);
                        pBVar13 = pBVar9.GetStatus();
                        iVar5 = pBVar13.GetAttackValue_Current();
                        if ((iVar2) <= (iVar5))
                        {
                            pBVar13 = pBVar9.GetStatus();
                            iVar2 = pBVar13.GetAttackValue_Current();
                        }
                        iVar3 = (iVar3) + (1);
                        iVar5 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar5));
                }
                pLVar7 = new();
                iVar5 = BONIGDDLPGB.Count;
                if ((0) < (iVar5))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar5 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar5, false);
                        pBVar13 = pBVar9.GetStatus();
                        iVar5 = pBVar13.GetAttackValue_Current();
                        if ((iVar5) == (iVar2))
                        {
                            pLVar7.Add(iVar3);
                        }
                        iVar3 = (iVar3) + (1);
                        iVar5 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar5));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        iVar2 = BONIGDDLPGB[iVar2];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                break;
            default:
                return this_00;
            case GameDefine.EAI_SKILL_TARGET_PRIORITY_TYPE.OBSTACLE_GIMMICK:
                pLVar7 = new();
                iVar2 = BONIGDDLPGB.Count;
                if ((0) < (iVar2))
                {
                    iVar3 = 0;
                    do
                    {
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = BONIGDDLPGB[iVar3];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        GVar6 = pBVar9.GetCharacterTypeEnum();
                        if (GVar6 == (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                        {
                            iVar2 = pBVar9.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                            if ((iVar2) < (1))
                            {
                                iVar2 = pBVar9.GetUID();
                                pLVar7.Add(iVar2);
                            }
                        }
                        iVar3 = (iVar3) + (1);
                        iVar2 = BONIGDDLPGB.Count;
                    } while ((iVar3) < (iVar2));
                }
                iVar2 = pLVar7.Count;
                if ((iVar2) < (1))
                {
                    return this_00;
                }
                pUVar10 = UPTutorialManager.Instance;
                bVar1 = pUVar10.IsRunning;
                BONIGDDLPGB = pLVar7;
                if (!(bVar1))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        iVar2 = pLVar7.Count;
                        if ((iVar2) <= (iVar3))
                        {
                            return this_00;
                        }
                        iVar2 = pLVar7[iVar3];
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        this_00.Add(iVar2);
                        iVar3 = (iVar3) + (1);
                    }
                }
                iVar2 = 0;
                iVar2 = BONIGDDLPGB[iVar2];
                pLVar7 = this_00;
                pLVar7.Add(iVar2);
                return this_00;
        }
        iVar2 = pLVar7[0];
        iVar2 = BONIGDDLPGB[iVar2];
        pLVar7 = this_00;
        pLVar7.Add(iVar2);
        return this_00;
    }

}