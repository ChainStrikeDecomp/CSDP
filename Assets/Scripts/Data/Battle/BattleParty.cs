using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleParty
{
    private const int IABMINHBDFM = 2;
    private GameDefine.EPARTY_TYPE BHJLJAGLKLO;
    public GameDefine.EPARTY_TYPE LOHAAKJEKDK;
    public BattleController OLLHKJLKODJ;
    private WeakReference LLENMADDOLI;
    public int FAAMEPPGLAJ;
    private bool DNIKGCOGGJD;
    private int NGIGBBMBJFB;
    private int EGCLGMGOJHH;
    private GameDefine.BattlePawnStatStr PFILMOFNBNE;
    private List<int> DGMCDKPANPE;
    private List<int> LGABNHJKCEG;
    private List<int> PDPINFFHALN;
    private List<int> OGHFENEDLJG;
    public bool HMJJCCNAMAO;
    private bool LGMJPBGNDOB;
    private bool AEIJALINIAJ;
    private bool JPJEGFMPCKA;
    private int DEFDPFEDBGL;
    private int MFPECPMJAEF;
    private int DJNAHDGNPGK;
    private int KFIHJBINFON;
    private int OHJCGBDFCJO;
    private GameDefine.ETURN_START_TYPE LJBJLCNOLLK;
    private bool KEGCPGBKMAD;
    public bool FCFJANJDLCN;
    private bool NLHDENBIAKF;
    private GameDefine.ObjectBuffInfoStr FLHEBFNEFHG;
    private GameDefine.ObjectBuffInfoStr GDIBNNELOEC;
    private int PDPODKMDLOD;
    private int NBHFPHBGCBC;
    private List<int> IEHGODOGFPJ;
    private WaitForSeconds KGEOFMGCKGM;
    private int OLEMIJPGFBC;
    private int LGMKAEKPHOI;
    private int DGCAJDFNEIH;
    private int CFBHHFIMKAF;
    private List<int> GOPPHBPBLCK;
    private bool GKPGLEMPEIG;
    private bool OGDMHOCDAPG;
    private int GCHKLJCILNK;
    private bool HCHPDHCCKBN;
    private int HBCEKNIMMEA;
    private float HOKJFJGNJHI;
    private EffectData OBMIMKKGFKO;
    private EffectData MCNEOIBBMAK;
    private EffectData NLJIICHJONN;
    public GameObject[] mShareDamageObjectArray;
    public SkinnedMeshRenderer[] mShareDamageLineSkinnedMeshRendererArray;
    public Transform[] mShareDamageLineTransformArray;
    public int mShareDamageLineIndex;

    public void OnDestroy()
    {
        BattleController obj;
        List<int> pLVar1;

        obj = this.OLLHKJLKODJ;
        this.LLENMADDOLI = null;
        this.NGIGBBMBJFB = 0;
        this.EGCLGMGOJHH = 0;
        this.PDPODKMDLOD = 0;
        if ((obj) != (null))
        {
            UnityEngine.Object.Destroy(obj);
            this.OLLHKJLKODJ = null;
        }
        this.LGABNHJKCEG.Clear();
        this.LGABNHJKCEG = null;
        this.DGMCDKPANPE.Clear();
        this.DGMCDKPANPE = null;
        this.PDPINFFHALN.Clear();
        this.PDPINFFHALN = null;
        this.OGHFENEDLJG.Clear();
        pLVar1 = this.FLHEBFNEFHG.mSkillLevelList;
        this.OGHFENEDLJG = null;
        pLVar1.Clear();
        pLVar1 = this.FLHEBFNEFHG.mSkillTableIDList;
        pLVar1.Clear();
        pLVar1 = this.GDIBNNELOEC.mSkillLevelList;
        pLVar1.Clear();
        pLVar1 = this.GDIBNNELOEC.mSkillTableIDList;
        pLVar1.Clear();
        this.IEHGODOGFPJ.Clear();
        return;
    }

    public void OnUpdate()
    {
        throw new NotImplementedException();
    }

    public BattleParty()
    {
        WaitForSeconds this_00;
        GameObject[] pGVar1;
        SkinnedMeshRenderer[] pSVar2;
        Transform[] pTVar3;
        List<int> pLVar4;
        WeakReference this_01;

        this_00 = new(0.4f);
        this.KGEOFMGCKGM = this_00;
        pGVar1 = new GameObject[10];
        this.mShareDamageObjectArray = pGVar1;
        pSVar2 = new SkinnedMeshRenderer[10];
        this.mShareDamageLineSkinnedMeshRendererArray = pSVar2;
        pTVar3 = new Transform[10];
        this.mShareDamageLineTransformArray = pTVar3;
        this.FAAMEPPGLAJ = 0;
        pLVar4 = new();
        this.LGABNHJKCEG = pLVar4;
        pLVar4 = new();
        this.DGMCDKPANPE = pLVar4;
        this.BHJLJAGLKLO = 0;
        this.LOHAAKJEKDK = 0;
        this.OLLHKJLKODJ = null;
        this_01 = new(this);
        this.LLENMADDOLI = this_01;
        this.DNIKGCOGGJD = false;
        this.PDPODKMDLOD = 0;
        pLVar4 = new();
        this.IEHGODOGFPJ = pLVar4;
        this.OGDMHOCDAPG = false;
        this.HCHPDHCCKBN = false;
        this.HBCEKNIMMEA = 0;
        this.HOKJFJGNJHI = 0.0f;
        this.DEFDPFEDBGL = 0;
        this.MFPECPMJAEF = 0;
        this.DJNAHDGNPGK = 0;
        this.NBHFPHBGCBC = 0;
        this.OLEMIJPGFBC = 0;
        this.LGMKAEKPHOI = 0;
        pLVar4 = new();
        this.PDPINFFHALN = pLVar4;
        pLVar4 = new();
        this.OGHFENEDLJG = pLVar4;
        this.mShareDamageLineIndex = 0;
        this.DGCAJDFNEIH = 0;
        this.CFBHHFIMKAF = 0;
        this.FLHEBFNEFHG.mSkillTableIDList = null;
        this.FLHEBFNEFHG.mSkillLevelList = null;
        this.HMJJCCNAMAO = false;
        this.LGMJPBGNDOB = false;
        this.AEIJALINIAJ = false;
        this.JPJEGFMPCKA = false;
        this.NLHDENBIAKF = false;
        this.KEGCPGBKMAD = false;
        this.FCFJANJDLCN = false;
        this.LJBJLCNOLLK = 0;
        pLVar4 = new();
        this.FLHEBFNEFHG.mSkillLevelList = pLVar4;
        pLVar4 = new();
        this.FLHEBFNEFHG.mSkillTableIDList = pLVar4;
        this.GDIBNNELOEC.mSkillTableIDList = null;
        this.GDIBNNELOEC.mSkillLevelList = null;
        pLVar4 = new();
        this.GDIBNNELOEC.mSkillLevelList = pLVar4;
        pLVar4 = new();
        this.GDIBNNELOEC.mSkillTableIDList = pLVar4;
        pLVar4 = new();
        this.GOPPHBPBLCK = pLVar4;
        this.GKPGLEMPEIG = true;
        return;
    }

    public BattleController.EControlType GetControllerType()
    {
        return OLLHKJLKODJ.HFHOBOHMKPC;
    }

    public void HideNotUserPawnInfo()
    {
        if ((this.LOHAAKJEKDK) != GameDefine.EPARTY_TYPE.USER)
        {
            return;
        }
        if ((this.OLLHKJLKODJ) != (null))
        {
            OLLHKJLKODJ.HideNotUserPawnInfo();
            return;
        }
    }

    public BattlePawn GetMemberByIndex(int IDMNGAEOCBB, bool ABIOPGBEPPF, bool FKOICDLLEKK)
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        object[] args;
        string message;
        string ppSVar8;
        List<int> this_00;
        int iVar9;
        int local_6c;
        int local_68;

        if (FKOICDLLEKK)
        {
            iVar2 = this.DGMCDKPANPE.Count;
            if (!(ABIOPGBEPPF))
            {
                this_00 = new();
                iVar9 = 0;
                while (true)
                {
                    iVar2 = this.DGMCDKPANPE.Count;
                    if ((iVar2) <= (iVar9))
                    {
                        break;
                    }
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.DGMCDKPANPE[iVar9];
                    pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                    bVar1 = pBVar4.IsDead();
                    if (!(bVar1))
                    {
                        iVar2 = this.DGMCDKPANPE[iVar9];
                        this_00.Add(iVar2);
                    }
                    iVar9 = (iVar9) + (1);
                }
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar2 = this_00.Count;
                    if ((IDMNGAEOCBB) < (iVar2))
                    {
                        pBVar3 = BattlePartyManager.Instance;
                        iVar2 = this_00[IDMNGAEOCBB];
                        if ((pBVar3) != (null))
                        {
                            pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                            return pBVar4;
                        }
                        return null;
                    }
                }
                args = new object[6];
                ppSVar8 = "GetMemberByIndex error 2 : ";
                args[0] = ppSVar8;
                args[1] = LOHAAKJEKDK.ToString();
                args[2] = ", ";
                local_68 = this.FAAMEPPGLAJ;
                args[3] = local_68.ToString();
                args[4] = ", ";
                local_6c = IDMNGAEOCBB;
                if ((5) < (args.Length))
                {
                    args[5] = local_6c.ToString();
                    message = string.Concat(args);
                    LogClass.DebugLogError(message, null);
                    return null;
                }
            }
            if (((IDMNGAEOCBB) < (0)) || ((iVar2) <= (IDMNGAEOCBB)))
            {
                args = new object[6];
                ppSVar8 = "GetMemberByIndex error 1 : ";
                args[0] = ppSVar8;
                args[1] = LOHAAKJEKDK.ToString();
                args[2] = ", ";
                local_68 = this.FAAMEPPGLAJ;
                args[3] = local_68.ToString();
                args[4] = ", ";
                local_6c = IDMNGAEOCBB;
                if ((5) < (args.Length))
                {
                    args[5] = local_6c.ToString();
                    message = string.Concat(args);
                    LogClass.DebugLogError(message, null);
                    return null;
                }
            }
            pBVar3 = BattlePartyManager.Instance;
            this_00 = this.DGMCDKPANPE;
        }
        else
        {
            iVar2 = this.LGABNHJKCEG.Count;
            if (!(ABIOPGBEPPF))
            {
                this_00 = new();
                iVar9 = 0;
                while (true)
                {
                    iVar2 = this.LGABNHJKCEG.Count;
                    if ((iVar2) <= (iVar9))
                    {
                        break;
                    }
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.LGABNHJKCEG[iVar9];
                    pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                    bVar1 = pBVar4.IsDead();
                    if (!(bVar1))
                    {
                        iVar2 = this.LGABNHJKCEG[iVar9];
                        this_00.Add(iVar2);
                    }
                    iVar9 = (iVar9) + (1);
                }
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar2 = this_00.Count;
                    if ((IDMNGAEOCBB) < (iVar2))
                    {
                        pBVar3 = BattlePartyManager.Instance;
                        iVar2 = this_00[IDMNGAEOCBB];
                        if ((pBVar3) != (null))
                        {
                            pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                            return pBVar4;
                        }
                        return null;
                    }
                }
                args = new object[6];
                ppSVar8 = "GetMemberByIndex error 2 : ";
                args[0] = ppSVar8;
                args[1] = LOHAAKJEKDK.ToString();
                args[2] = ", ";
                local_68 = this.FAAMEPPGLAJ;
                args[3] = local_68.ToString();
                args[4] = ", ";
                local_6c = IDMNGAEOCBB;
                if ((5) < (args.Length))
                {
                    args[5] = local_6c.ToString();
                    message = string.Concat(args);
                    LogClass.DebugLogError(message, null);
                    return null;
                }
            }
            if (((IDMNGAEOCBB) < (0)) || ((iVar2) <= (IDMNGAEOCBB)))
            {
                args = new object[6];
                ppSVar8 = "GetMemberByIndex error 1 : ";
                args[0] = ppSVar8;
                args[1] = LOHAAKJEKDK.ToString();
                args[2] = ", ";
                local_68 = this.FAAMEPPGLAJ;
                args[3] = local_68.ToString();
                args[4] = ", ";
                local_6c = IDMNGAEOCBB;
                if ((5) < (args.Length))
                {
                    args[5] = local_6c.ToString();
                    message = string.Concat(args);
                    LogClass.DebugLogError(message, null);
                    return null;
                }
            }
            pBVar3 = BattlePartyManager.Instance;
            this_00 = this.LGABNHJKCEG;
        }
        iVar2 = this_00[IDMNGAEOCBB];
        if ((pBVar3) != (null))
        {
            pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
            return pBVar4;
        }
        return null;
    }

    public int GetMemberCount(bool ABIOPGBEPPF, bool FKOICDLLEKK)
    {
        bool bVar1;
        int b;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        int iVar5;

        if (FKOICDLLEKK)
        {
            b = this.DGMCDKPANPE.Count;
            if (ABIOPGBEPPF)
            {
                return b;
            }
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.DGMCDKPANPE.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.DGMCDKPANPE[iVar5];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                bVar1 = pBVar4.IsDead();
                b = (b) - (bVar1 ? 1 : 0);
                iVar5 = (iVar5) + (1);
            }
        }
        else
        {
            b = this.LGABNHJKCEG.Count;
            if (ABIOPGBEPPF)
            {
                return b;
            }
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.LGABNHJKCEG.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.LGABNHJKCEG[iVar5];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                bVar1 = pBVar4.IsDead();
                b = (b) - (bVar1 ? 1 : 0);
                iVar5 = (iVar5) + (1);
            }
        }
        iVar2 = Mathf.Max(0, b);
        return iVar2;
    }

    public GameDefine.EPARTY_TYPE GetPartyType()
    {
        return this.LOHAAKJEKDK;
    }

    public int GetUID()
    {
        return this.FAAMEPPGLAJ;
    }

    public bool IsMultiActionMode()
    {
        return this.FCFJANJDLCN;
    }

    public void EnableController()
    {
        this.OLLHKJLKODJ.EnableInput();
        return;
    }

    public List<int> GetDidActionPawnUIDList()
    {
        return this.OGHFENEDLJG;
    }

    public bool IsContains_DidActionPawnUIDList(int LAGADCPBHJG)
    {
        bool bVar1;
        bVar1 = this.OGHFENEDLJG.Contains(LAGADCPBHJG);
        return bVar1;
    }

    public void SelectPawnToController(int LAGADCPBHJG, bool HNNIELBALEA)
    {
        bool bVar1;
        int iVar2;
        int IDMNGAEOCBB;
        int OPDMOBPPOEK;
        BattlePartyManager pBVar3;
        BattlePawn this_00;
        BattlePawn this_01;
        BattlePawnStatus this_02;
        BattleParty NPOJGFKGIFE;
        GameDefine.BattlePawnSkillStr local_f8;

        pBVar3 = BattlePartyManager.Instance;
        this_00 = pBVar3.GetPawnByUID(this.EGCLGMGOJHH, false);
        pBVar3 = BattlePartyManager.Instance;
        this_01 = pBVar3.GetPawnByUID(LAGADCPBHJG, false);
        bVar1 = this_00 != null;
        if (bVar1)
        {
            this_02 = this_01.GetStatus();
            iVar2 = this_02.GetHPValue_Current();
            if ((iVar2) < (1))
            {
                IDMNGAEOCBB = this_00.GetCurrentActiveSkillIndex();
                local_f8 = this_00.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if (local_f8.mTypeEnum == GameDefine.ESKILL_TYPE.REVIVAL)
                {
                    if ((this.OLLHKJLKODJ.DPCAGCLAIDP) == GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
                    {
                        pBVar3 = BattlePartyManager.Instance;
                        NPOJGFKGIFE = this.GetReference();
                        iVar2 = this.EGCLGMGOJHH;
                        if ((this_00) != (null))
                        {
                            OPDMOBPPOEK = this_00.GetCurrentActiveSkillIndex();
                            var local_f8_v = new Vector2(-(1.0f), -(1.0f));
                            if ((pBVar3) != (null))
                            {
                                pBVar3.NotifyBattleDecideEnd(NPOJGFKGIFE, iVar2, LAGADCPBHJG, OPDMOBPPOEK, local_f8_v, HNNIELBALEA, false, false);
                                return;
                            }
                        }
                    }
                }
            }
        }
        if ((this.OLLHKJLKODJ) != (null))
        {
            this.OLLHKJLKODJ.SelectPawn(LAGADCPBHJG);
            return;
        }
    }

    public void SetPriorityTargetAuto_ByTargetAIOption()
    {
        this.OLLHKJLKODJ.SetPriorityTargetAuto_ByTargetAIOption();
        return;
    }

    public void SetSelectButtonControlType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE HCNOMMIKGGP)
    {
        this.OLLHKJLKODJ.SelectButtonType(HCNOMMIKGGP);
        return;
    }

    public int GetActionPoint()
    {
        return this.DEFDPFEDBGL;
    }

    public int GetActionPointDefault()
    {
        return this.MFPECPMJAEF;
    }

    public BattleParty GetReference()
    {
        BattleParty pBVar2;
        WeakReference pWVar3;

        pWVar3 = this.LLENMADDOLI;
        if ((pWVar3) != (null))
        {
            pBVar2 = pWVar3.Target as BattleParty;
            return pBVar2;
        }
        return null;
    }

    public void ResetSelectPawn()
    {
        bool bVar1;
        int LAGADCPBHJG;
        BattlePartyManager this_00;
        BattlePawn this_01;
        UI_Battle pUVar2;

        if ((this.EGCLGMGOJHH) != (0))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.EGCLGMGOJHH, false);
            this_01.SetSelect(false);
            LAGADCPBHJG = this_01.GetUID();
            bVar1 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
            if (!(bVar1))
            {
                this_01.SetVisibleEffect_Selectable(true);
            }
        }
        this.EGCLGMGOJHH = 0;
        pUVar2 = UI_Battle.Instance;
        pUVar2.ShowCharInfo(this.EGCLGMGOJHH);
        if ((this.LOHAAKJEKDK) != GameDefine.EPARTY_TYPE.USER)
        {
            return;
        }
        pUVar2 = UI_Battle.Instance;
        pUVar2.ShowPortraits(true);
        return;
    }

    internal int GetDeadMemberCount(bool FKOICDLLEKK)
    {
        throw new NotImplementedException();
    }

    internal BattlePawn GetSelectPawn()
    {
        throw new NotImplementedException();
    }

    internal void HideAllShareDamageLine()
    {
        throw new NotImplementedException();
    }

    internal void SelectSkillToController(int OPDMOBPPOEK)
    {
        throw new NotImplementedException();
    }

    public void SetForceClickTilePosForTutorial(Vector2 ILFONPCPNGD)
    {
        this.OLLHKJLKODJ.SetForceClickTilePosForTutorial(ILFONPCPNGD);
        return;
    }

    public List<int> GetCanActionMemberList()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        List<int> this_00;
        BattlePawn this_01;
        int IDMNGAEOCBB;
        List<int> this_02;

        this_00 = new();
        iVar3 = this.GetMemberCount(false, false);
        if ((0) < (iVar3))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_01 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                bVar2 = this_01.IsActiveSkillCoolTimeZero();
                if (bVar2)
                {
                    bVar2 = this_01.IsExistTargetActiveSkill();
                    if (!(bVar2))
                    {
                        bVar2 = this_01.IsFixedMoveType();
                        if (!(bVar2))
                        {
                            bVar2 = this_01.IsExistMoveTileInRange();
                            if (bVar2)
                            {
                                bVar2 = this_01.IsMoveLock();
                                if (!(bVar2))
                                {
                                    goto LAB_01a021e4;
                                }
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                        continue;
                    }
                    iVar1 = this.DEFDPFEDBGL;
                    iVar4 = this_01.GetMinimumNeedAP_UsableSkill();
                    if ((iVar1) < (iVar4))
                    {
                        bVar2 = this_01.IsFixedMoveType();
                        if (!(bVar2))
                        {
                            bVar2 = this_01.IsExistMoveTileInRange();
                            if (bVar2)
                            {
                                bVar2 = this_01.IsMoveLock();
                                if (!(bVar2))
                                {
                                    goto LAB_01a021e4;
                                }
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                        continue;
                    }
                LAB_01a021e4:
                    bVar2 = this_01.IsActiveWaitingCoolSkill();
                    if (!(bVar2))
                    {
                        bVar2 = this_01.IsActive_CoopWaitingCoolSkill();
                        if (!(bVar2))
                        {
                            this_02 = this.OGHFENEDLJG;
                            iVar4 = this_01.GetUID();
                            bVar2 = this_02.Contains(iVar4);
                            if (!(bVar2))
                            {
                                bVar2 = this_01.IsCanAction();
                                if (bVar2)
                                {
                                    bVar2 = this_01.IsCanUseSkill(false, false);
                                    if (!(bVar2))
                                    {
                                        bVar2 = this_01.IsCanMove();
                                        if (!(bVar2))
                                        {
                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                            continue;
                                        }
                                    }
                                    bVar2 = this_01.IsCanUseSkill(false, false);
                                    if (!(bVar2))
                                    {
                                        bVar2 = this_01.IsFixedMoveType();
                                        if (bVar2)
                                        {
                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                            continue;
                                        }
                                    }
                                    iVar4 = this_01.GetUID();
                                    this_00.Add(iVar4);
                                }
                            }
                        }
                    }
                }
                else
                {
                    bVar2 = this_01.IsFixedMoveType();
                    if (!(bVar2))
                    {
                        bVar2 = this_01.IsExistMoveTileInRange();
                        if (bVar2)
                        {
                            bVar2 = this_01.IsMoveLock();
                            if (!(bVar2))
                            {
                                bVar2 = this_01.IsActiveWaitingCoolSkill();
                                if (!(bVar2))
                                {
                                    bVar2 = this_01.IsActive_CoopWaitingCoolSkill();
                                    if (!(bVar2))
                                    {
                                        this_02 = this.OGHFENEDLJG;
                                        iVar4 = this_01.GetUID();
                                        bVar2 = this_02.Contains(iVar4);
                                        if (!(bVar2))
                                        {
                                            bVar2 = this_01.IsCanAction();
                                            if (bVar2)
                                            {
                                                bVar2 = this_01.IsCanUseSkill(false, false);
                                                if (!(bVar2))
                                                {
                                                    bVar2 = this_01.IsCanMove();
                                                    if (!(bVar2))
                                                    {
                                                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                        continue;
                                                    }
                                                }
                                                bVar2 = this_01.IsCanUseSkill(false, false);
                                                if (!(bVar2))
                                                {
                                                    bVar2 = this_01.IsFixedMoveType();
                                                    if (bVar2)
                                                    {
                                                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                        continue;
                                                    }
                                                }
                                                iVar4 = this_01.GetUID();
                                                this_00.Add(iVar4);
                                            }
                                        }
                                    }
                                }
                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                continue;
                            }
                        }
                    }
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar3) != (IDMNGAEOCBB));
        }
        return this_00;
    }

}
