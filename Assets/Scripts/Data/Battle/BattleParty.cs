using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static GameDefine;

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
    public bool AEIJALINIAJ;
    public bool JPJEGFMPCKA;
    public int DEFDPFEDBGL;
    private int MFPECPMJAEF;
    private int DJNAHDGNPGK;
    private int KFIHJBINFON;
    private int OHJCGBDFCJO;
    private GameDefine.ETURN_START_TYPE LJBJLCNOLLK;
    private bool KEGCPGBKMAD;
    public bool FCFJANJDLCN;
    private bool NLHDENBIAKF;
    public GameDefine.ObjectBuffInfoStr FLHEBFNEFHG;
    public GameDefine.ObjectBuffInfoStr GDIBNNELOEC;
    private int PDPODKMDLOD;
    private int NBHFPHBGCBC;
    private List<int> IEHGODOGFPJ;
    private WaitForSeconds KGEOFMGCKGM;
    private int OLEMIJPGFBC;
    private int LGMKAEKPHOI;
    public int DGCAJDFNEIH;
    public int CFBHHFIMKAF;
    private List<int> GOPPHBPBLCK;
    public bool GKPGLEMPEIG;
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
            //UnityEngine.Object.Destroy(obj);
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
        if ((this.OLLHKJLKODJ) != (null))
        {
            this.OLLHKJLKODJ.Tick();
        }
        this.CheckIdleAnim();
        return;
    }

    public void CheckIdleAnim()
    {
        bool bVar1;
        ECHARACTER_TYPE GVar2;
        int iVar3;
        BattlePartyManager pAVar4;
        List<int> this_00;
        RandomClass pRVar5;
        BattlePartyManager pBVar6;
        BattlePawn pBVar7;
        int index;
        float fVar8;

        if (((this.OGDMHOCDAPG) != (false)) && !this.HCHPDHCCKBN)
        {
            pAVar4 = BattlePartyManager.Instance;
            if ((pAVar4.MGCMPNNPOAP) != (this.FAAMEPPGLAJ))
            {
                fVar8 = Time.time;
                if ((this.GCHKLJCILNK) <= ((fVar8) - (this.HOKJFJGNJHI)))
                {
                    this_00 = new();
                    index = 0;
                    while (true)
                    {
                        iVar3 = this.LGABNHJKCEG.Count;
                        if ((iVar3) <= (index))
                        {
                            break;
                        }
                        pBVar6 = BattlePartyManager.Instance;
                        iVar3 = this.LGABNHJKCEG[index];
                        pBVar7 = pBVar6.GetPawnByUID(iVar3, false);
                        bVar1 = pBVar7.IsCanAction();
                        if (bVar1)
                        {
                            bVar1 = pBVar7.IsStandState();
                            if (bVar1)
                            {
                                bVar1 = pBVar7.IsDamageDirection();
                                if (!(bVar1))
                                {
                                    GVar2 = pBVar7.GetCharacterTypeEnum();
                                    if (GVar2 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                    {
                                        bVar1 = pBVar7.GetIsPlayIdleAni();
                                        if (bVar1)
                                        {
                                            iVar3 = this.LGABNHJKCEG[index];
                                            this_00.Add(iVar3);
                                        }
                                    }
                                }
                            }
                        }
                        index = (index) + (1);
                    }
                    pRVar5 = RandomClass.Instance;
                    iVar3 = pRVar5.Random_BaseInt(0, 100, false);
                    if ((iVar3) <= (this.HBCEKNIMMEA))
                    {
                        iVar3 = this_00.Count;
                        if ((0) < (iVar3))
                        {
                            pRVar5 = RandomClass.Instance;
                            iVar3 = this_00.Count;
                            iVar3 = pRVar5.Random_BaseInt(0, iVar3, false);
                            pBVar6 = BattlePartyManager.Instance;
                            iVar3 = this_00[iVar3];
                            pBVar7 = pBVar6.GetPawnByUID(iVar3, false);
                            fVar8 = Time.time;
                            this.HOKJFJGNJHI = fVar8;
                            this.HCHPDHCCKBN = true;
                            pBVar7.NotifyStartIdle();
                            return;
                        }
                    }
                    fVar8 = Time.time;
                    this.HOKJFJGNJHI = fVar8;
                    this.HCHPDHCCKBN = false;
                }
            }
        }
        return;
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
                if (local_f8.mTypeEnum == GameDefine.ESKILL_TYPE.REVIVAL || local_f8.mTypeEnum == GameDefine.ESKILL_TYPE.REVIVAL_ALL)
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

    public int GetDeadMemberCount(bool FKOICDLLEKK)
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        int iVar5;
        int index;

        index = 0;
        if (FKOICDLLEKK)
        {
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.DGMCDKPANPE.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.DGMCDKPANPE[index];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                bVar1 = pBVar4.IsDead();
                iVar5 = (iVar5) + (bVar1 ? 1 : 0);
                index = (index) + (1);
            }
        }
        else
        {
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.LGABNHJKCEG.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.LGABNHJKCEG[index];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                bVar1 = pBVar4.IsDead();
                iVar5 = (iVar5) + (bVar1 ? 1 : 0);
                index = (index) + (1);
            }
        }
        return iVar5;
    }

    public BattlePawn GetSelectPawn()
    {
        BattlePartyManager this_00;
        BattlePawn pBVar1;

        this_00 = BattlePartyManager.Instance;
        pBVar1 = this_00.GetPawnByUID(this.EGCLGMGOJHH, false);
        return pBVar1;
    }


    public void HideAllShareDamageLine()
    {
        GameObject[] pGVar2;
        GameObject BGPFPBHEKJL;
        long lVar3;
        // this might also include NEUTRAL
        if (this.LOHAAKJEKDK == EPARTY_TYPE.USER || this.LOHAAKJEKDK == EPARTY_TYPE.ENEMY)
        {
            lVar3 = 4;
            do
            {
                pGVar2 = this.mShareDamageObjectArray;
                BGPFPBHEKJL = pGVar2[(lVar3) + (-(4))];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                lVar3 = (lVar3) + (1);
            } while ((lVar3) != (0xe));
            this.mShareDamageLineIndex = 0;
        }
        return;
    }


    public void SelectSkillToController(int OPDMOBPPOEK)
    {
        this.OLLHKJLKODJ.SelectSkill(OPDMOBPPOEK, false);
        return;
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

    public BattlePawnStatStr GetAddStatByLeaderSkill()
    {
        return this.PFILMOFNBNE;
    }

    public void Create(EPARTY_TYPE KJOBEDEELDL, int AGPPIFAPBJM, List<JoinBattleCharacterStr> KCBJJNFDEAN, Dictionary<int, List<JoinBattleCharacterStr>> HAAMPIOOBFH)
    {
        ECHAR_ATTACK_RANGE_TYPE bVar1;
        int NJDCKGCDKJM;
        int POPKGMBANNF;
        EPARTY_TYPE uVar2;
        bool bVar3;
        bool bVar4;
        int iVar5;
        GameDefine.EFRIEND_FOE_TYPE GVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        GameDefine.ESTAGE_TYPE GVar10;
        TableManager pTVar11;
        TableManager this_00;
        bool uVar12;
        List<JoinBattleCharacterStr> pLVar13;
        GameInfo this_01;
        UserInfo pUVar14;
        List<ObjectBuffObj> this_02;
        ObjectBuffObj GVar15;
        List<int> pLVar16;
        KeyValuePair<int, List<JoinBattleCharacterStr>> KVar17;
        GameTableDataStr GVar18;
        NexusBuffObj GVar19;
        BattlePawnStatStr GStack_1058;
        CharacterAttackRangeTableStr GStack_fb8;
        CharacterTableStr GStack_f88;
        JoinBattleCharacterStr local_ed0;
        JoinBattleCharacterStr local_ba0;
        JoinBattleCharacterStr auStack_870;
        JoinBattleCharacterStr local_540;
        CharacterTableStr auStack_158;
        KeyValuePair<int, List<JoinBattleCharacterStr>> local_a0;
        Dictionary<int, List<JoinBattleCharacterStr>>.Enumerator local_90;

        this.FAAMEPPGLAJ = AGPPIFAPBJM;
        this.LOHAAKJEKDK = KJOBEDEELDL;
        this.BHJLJAGLKLO = KJOBEDEELDL;
        pTVar11 = TableManager.Instance;
        GVar18 = pTVar11.GetGameInfo(0x927c5, 0);
        this.GCHKLJCILNK = GVar18.mValue01;
        pTVar11 = TableManager.Instance;
        GVar18 = pTVar11.GetGameInfo(0x927c6, 0);
        this.HBCEKNIMMEA = GVar18.mValue01;
        this.PFILMOFNBNE = BattlePawnStatStr.New();
        iVar9 = 0;
        while (true)
        {
            iVar5 = KCBJJNFDEAN.Count;
            if ((iVar5) <= (iVar9))
            {
                break;
            }
            local_540 = KCBJJNFDEAN[iVar9];
            if ((local_540.mIsLeader) != (false))
            {
                local_540 = KCBJJNFDEAN[iVar9];
                iVar5 = local_540.mLeaderSkillTableID;
                auStack_870 = KCBJJNFDEAN[iVar9];
                POPKGMBANNF = auStack_870.mLeaderSkillLevel;
                local_ba0 = KCBJJNFDEAN[iVar9];
                NJDCKGCDKJM = local_ba0.mCharacterTableID;
                pTVar11 = TableManager.Instance;
                this_00 = TableManager.Instance;
                local_ed0 = KCBJJNFDEAN[iVar9];
                GStack_f88 = this_00.GetCharacterTable(local_ed0.mCharacterTableID);
                GStack_fb8 = pTVar11.GetAttackRangeTable(GStack_f88.mAttackRangeTableID);
                bVar1 = GStack_fb8.mAttackRangeTypeEnum;
                GStack_1058 = BattleUtility.GetAddStatByLeaderSkill(bVar1, NJDCKGCDKJM, iVar5, POPKGMBANNF);
                this.PFILMOFNBNE = GStack_1058;
            }
            iVar9 = (iVar9) + (1);
        }
        if (KJOBEDEELDL == GameDefine.EPARTY_TYPE.NEUTRAL || KJOBEDEELDL == GameDefine.EPARTY_TYPE.USER || KJOBEDEELDL == GameDefine.EPARTY_TYPE.ENEMY)
        {
            var local_540_en = HAAMPIOOBFH.GetEnumerator();
            local_90 = local_540_en;
            uVar12 = local_90.MoveNext();
            if (uVar12)
            {
                bVar3 = false;
            LAB_019fc2b4:
                iVar9 = 0;
                do
                {
                    KVar17 = local_90.Current;
                    local_a0 = KVar17;
                    pLVar13 = local_a0.Value;
                    iVar5 = pLVar13.Count;
                    if ((iVar5) <= (iVar9))
                    {
                        uVar12 = local_90.MoveNext();
                        if (!uVar12)
                        {
                            bVar4 = EditorGameOption.IsBattleToolMode;
                            if ((KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER)) && !bVar3 && !bVar4)
                            {
                                pUVar14 = UserInfo.Instance;
                                var auStack_870_nexus = pUVar14.GetNexusObj();
                                pTVar11 = TableManager.Instance;
                                var local_540_chara = pTVar11.GetCharacterTable(auStack_870_nexus.mId);
                                var auStack_210 = local_540_chara;
                                iVar9 = Inlined.FUN_01a25ba4(auStack_210);
                                if ((0) < (iVar9))
                                {
                                    iVar9 = 0;
                                    do
                                    {
                                        iVar5 = Inlined.FUN_01a25c04(auStack_210, iVar9).mSkillTableID;
                                        pLVar16 = this.FLHEBFNEFHG.mSkillTableIDList;
                                        pLVar16.Add(iVar5);
                                        if (auStack_870_nexus.mBuff_list == null)
                                        {
                                            iVar5 = 1;
                                        }
                                        else
                                        {
                                            bVar3 = auStack_870_nexus.mBuff_list.ContainsKey(iVar5);
                                            if (!(bVar3))
                                            {
                                                iVar5 = 1;
                                            }
                                            else
                                            {
                                                GVar19 = auStack_870_nexus.mBuff_list[iVar5];
                                                iVar5 = GVar19.mLevel;
                                            }
                                        }
                                        pLVar16 = this.FLHEBFNEFHG.mSkillLevelList;
                                        pLVar16.Add(iVar5);
                                        iVar9 = (iVar9) + (1);
                                        iVar7 = Inlined.FUN_01a25ba4(auStack_210);
                                    } while ((iVar9) < (iVar7));
                                }
                            }
                            this_01 = GameInfo.Instance;
                            GVar10 = this_01.GetStageType();
                            if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER) && (GVar10 == ESTAGE_TYPE.GUILD_WAR_BOSS))
                            {
                                pUVar14 = UserInfo.Instance;
                                this_02 = pUVar14.mBuffObjs_Totem;
                                if ((this_02) != (null))
                                {
                                    iVar5 = this_02.Count;
                                    if ((0) < (iVar5))
                                    {
                                        iVar9 = 0;
                                        do
                                        {
                                            pLVar16 = this.GDIBNNELOEC.mSkillTableIDList;
                                            GVar15 = this_02[iVar9];
                                            pLVar16.Add(GVar15.mId);
                                            pLVar16 = this.GDIBNNELOEC.mSkillLevelList;
                                            GVar15 = this_02[iVar9];
                                            pLVar16.Add(GVar15.mLevel);
                                            iVar9 = (iVar9) + (1);
                                            iVar5 = this_02.Count;
                                        } while ((iVar9) < (iVar5));
                                    }
                                }
                            }
                            this.CreatePawns(KCBJJNFDEAN, ref this.FLHEBFNEFHG, ref this.GDIBNNELOEC);
                            return;
                        }
                        goto LAB_019fc2b4;
                    }
                    KVar17 = local_90.Current;
                    local_a0 = KVar17;
                    pLVar13 = local_a0.Value;
                    local_540 = pLVar13[iVar9];
                    if ((local_540.mIsNexus) != (false))
                    {
                        KVar17 = local_90.Current;
                        local_a0 = KVar17;
                        pLVar13 = local_a0.Value;
                        local_540 = pLVar13[iVar9];
                        uVar2 = local_540.mPartyTypeEnum;
                        GVar6 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, uVar2);
                        if (GVar6 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                        {
                            pTVar11 = TableManager.Instance;
                            KVar17 = local_90.Current;
                            local_a0 = KVar17;
                            pLVar13 = local_a0.Value;
                            local_540 = pLVar13[iVar9];
                            var auStack_870_chara = pTVar11.GetCharacterTable(local_540.mCharacterTableID);
                            auStack_158 = auStack_870_chara;
                            iVar7 = Inlined.FUN_01a25ba4(auStack_158);
                            if ((0) < (iVar7))
                            {
                                iVar7 = 0;
                                do
                                {
                                    iVar5 = Inlined.FUN_01a25c04(auStack_158, iVar7).mSkillTableID;
                                    pLVar16 = this.FLHEBFNEFHG.mSkillTableIDList;
                                    pLVar16.Add(iVar5);
                                    KVar17 = local_90.Current;
                                    local_a0 = KVar17;
                                    pLVar13 = local_a0.Value;
                                    local_540 = pLVar13[iVar9];
                                    if ((local_540.mNexusBuffSkillDictionary) == (null))
                                    {
                                        iVar5 = 1;
                                    }
                                    else
                                    {
                                        KVar17 = local_90.Current;
                                        local_a0 = KVar17;
                                        pLVar13 = local_a0.Value;
                                        local_540 = pLVar13[iVar9];
                                        bVar3 = local_540.mNexusBuffSkillDictionary.ContainsKey(iVar5);
                                        if (!(bVar3))
                                        {
                                            iVar5 = 1;
                                        } else
                                        {
                                            KVar17 = local_90.Current;
                                            local_a0 = KVar17;
                                            pLVar13 = local_a0.Value;
                                            local_540 = pLVar13[iVar9];
                                            GVar19 = local_540.mNexusBuffSkillDictionary[iVar5];
                                            iVar5 = GVar19.mLevel;
                                        }
                                    }
                                    pLVar16 = this.FLHEBFNEFHG.mSkillLevelList;
                                    pLVar16.Add(iVar5);
                                    iVar7 = (iVar7) + (1);
                                    iVar8 = Inlined.FUN_01a25ba4(auStack_158);
                                } while ((iVar7) < (iVar8));
                            }
                            uVar12 = local_90.MoveNext();
                            bVar3 = true;
                            if (!uVar12)
                            {
                                //EditorGameOption.IsBattleToolMode;
                                this_01 = GameInfo.Instance;
                                GVar10 = this_01.GetStageType();
                                if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER) && (GVar10 == ESTAGE_TYPE.GUILD_WAR_BOSS))
                                {
                                    pUVar14 = UserInfo.Instance;
                                    this_02 = pUVar14.mBuffObjs_Totem;
                                    if ((this_02) != (null))
                                    {
                                        iVar5 = this_02.Count;
                                        if ((0) < (iVar5))
                                        {
                                            iVar9 = 0;
                                            do
                                            {
                                                pLVar16 = this.GDIBNNELOEC.mSkillTableIDList;
                                                GVar15 = this_02[iVar9];
                                                pLVar16.Add(GVar15.mId);
                                                pLVar16 = this.GDIBNNELOEC.mSkillLevelList;
                                                GVar15 = this_02[iVar9];
                                                pLVar16.Add(GVar15.mLevel);
                                                iVar9 = (iVar9) + (1);
                                                iVar5 = this_02.Count;
                                            } while ((iVar9) < (iVar5));
                                        }
                                    }
                                }
                                this.CreatePawns(KCBJJNFDEAN, ref this.FLHEBFNEFHG, ref this.GDIBNNELOEC);
                                return;
                            }
                            goto LAB_019fc2b4;
                        }
                    }
                    iVar9 = (iVar9) + (1);
                } while (true);
            }
        }
        bVar3 = false;
        bVar4 = EditorGameOption.IsBattleToolMode;
        if ((KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER)) && !bVar3 && !bVar4)
        {
            pUVar14 = UserInfo.Instance;
            var auStack_870_nexus = pUVar14.GetNexusObj();
            pTVar11 = TableManager.Instance;
            var local_540_chara = pTVar11.GetCharacterTable(auStack_870_nexus.mId);
            var auStack_210 = local_540_chara;
            iVar9 = Inlined.FUN_01a25ba4(auStack_210);
            if ((0) < (iVar9))
            {
                iVar9 = 0;
                do
                {
                    iVar5 = Inlined.FUN_01a25c04(auStack_210, iVar9).mSkillTableID;
                    pLVar16 = this.FLHEBFNEFHG.mSkillTableIDList;
                    pLVar16.Add(iVar5);
                    if (auStack_870_nexus.mBuff_list == null)
                    {
                        iVar5 = 1;
                    }
                    else
                    {
                        bVar3 = auStack_870_nexus.mBuff_list.ContainsKey(iVar5);
                        if (!(bVar3))
                        {
                            iVar5 = 1;
                        } else
                        {
                            GVar19 = auStack_870_nexus.mBuff_list[iVar5];
                            iVar5 = GVar19.mLevel;
                        }
                    }
                    pLVar16 = this.FLHEBFNEFHG.mSkillLevelList;
                    pLVar16.Add(iVar5);
                    iVar9 = (iVar9) + (1);
                    iVar7 = Inlined.FUN_01a25ba4(auStack_210);
                } while ((iVar9) < (iVar7));
            }
        }
        this_01 = GameInfo.Instance;
        GVar10 = this_01.GetStageType();
        if (KJOBEDEELDL == (GameDefine.EPARTY_TYPE.USER) && (GVar10 == ESTAGE_TYPE.GUILD_WAR_BOSS))
        {
            pUVar14 = UserInfo.Instance;
            this_02 = pUVar14.mBuffObjs_Totem;
            if ((this_02) != (null))
            {
                iVar5 = this_02.Count;
                if ((0) < (iVar5))
                {
                    iVar9 = 0;
                    do
                    {
                        pLVar16 = this.GDIBNNELOEC.mSkillTableIDList;
                        GVar15 = this_02[iVar9];
                        pLVar16.Add(GVar15.mId);
                        pLVar16 = this.GDIBNNELOEC.mSkillLevelList;
                        GVar15 = this_02[iVar9];
                        pLVar16.Add(GVar15.mLevel);
                        iVar9 = (iVar9) + (1);
                        iVar5 = this_02.Count;
                    } while ((iVar9) < (iVar5));
                }
            }
        }
        this.CreatePawns(KCBJJNFDEAN, ref this.FLHEBFNEFHG, ref this.GDIBNNELOEC);
        return;
    }

    public void CreatePawns(List<JoinBattleCharacterStr> AMFBKIGILNH, ref ObjectBuffInfoStr EMIPIOCDLDA, ref ObjectBuffInfoStr FDPMMOGAEEH)
    {
        ECHARACTER_TYPE uVar1;
        int iVar2;
        TableManager this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        BattleParty pBVar3;
        BattleController this_03;
        int index;
        JoinBattleCharacterStr GStack_dd8;
        JoinBattleCharacterStr GStack_aa8;
        CharacterTableStr GStack_778;
        JoinBattleCharacterStr local_6c0;
        JoinBattleCharacterStr GStack_390;

        GStack_390 = new();
        index = 0;
        while (true)
        {
            iVar2 = AMFBKIGILNH.Count;
            if ((iVar2) <= (index))
            {
                this.LoadPartyResource();
                pBVar3 = this.GetReference();
                this_03 = new(pBVar3);
                this.OLLHKJLKODJ = this_03;
                return;
            }
            this_00 = TableManager.Instance;
            local_6c0 = AMFBKIGILNH[index];
            GStack_778 = this_00.GetCharacterTable(local_6c0.mCharacterTableID);
            uVar1 = GStack_778.mCharacterTypeEnum;
            if ((AMFBKIGILNH) == (null))
            {
                break;
            }
            GStack_aa8 = AMFBKIGILNH[index];
            GStack_390 = GStack_aa8;
            this_01 = BattlePartyManager.Instance;
            pBVar3 = this.GetReference();
            this_02 = this_01.CreatePawn(pBVar3, ref GStack_390, ref this.PFILMOFNBNE, ref EMIPIOCDLDA, ref FDPMMOGAEEH);
            iVar2 = this_02.GetUID();
            this.AddMember(iVar2, true);
            GStack_dd8 = AMFBKIGILNH[index];
            if ((GStack_dd8.mIsLeader) != (false))
            {
                iVar2 = this_02.GetUID();
                this.NGIGBBMBJFB = iVar2;
            }
            if ((uVar1) == ECHARACTER_TYPE.BOSS)
            {
                this.DNIKGCOGGJD = true;
            }
            index = (index) + (1);
        }
    }

    public void AddMember(int LAGADCPBHJG, bool HJADNHHFABG)
    {
        bool bVar1;
        if (HJADNHHFABG)
        {
            bVar1 = this.DGMCDKPANPE.Contains(LAGADCPBHJG);
            if (!(bVar1))
            {
                this.DGMCDKPANPE.Add(LAGADCPBHJG);
            }
        }
        bVar1 = this.LGABNHJKCEG.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            return;
        }
        this.LGABNHJKCEG.Add(LAGADCPBHJG);
        return;
    }

    public void LoadPartyResource()
    {
        UPResourceManager pUVar1;
        TableManager pTVar2;
        EffectData pEVar3;
        GameObject pAVar4;
        Transform pTVar6;
        string pSVar7;
        SkinnedMeshRenderer pMVar8;
        GameObject BGPFPBHEKJL;
        CommonRscEnumData.Data pCVar10;
        SkinnedMeshRenderer[] pSVar11;
        GameObject[] pGVar12;
        Transform[] pTVar13;
        ulong uVar14;
        CommonRscStr GStack_80;

        if ((this.LOHAAKJEKDK) == EPARTY_TYPE.ENEMY)
        {
            pUVar1 = UPResourceManager.Instance;
            pTVar2 = TableManager.Instance;
            pCVar10 = CommonRscEnumData.mResourceName_TurnSelect_Enemy;
            GStack_80 = pTVar2.GetCommonRscInfo(pCVar10.mId);
            pEVar3 = pUVar1.LoadComponent<EffectData>(GStack_80.mRsc1, 1, null);
            this.OBMIMKKGFKO = pEVar3;
            if ((this.DNIKGCOGGJD) != (false))
            {
                pUVar1 = UPResourceManager.Instance;
                pTVar2 = TableManager.Instance;
                pCVar10 = CommonRscEnumData.mResourceName_TurnSelect_Boss;
                GStack_80 = pTVar2.GetCommonRscInfo(pCVar10.mId);
                pEVar3 = pUVar1.LoadComponent<EffectData>(GStack_80.mRsc1, 1, null);
                this.MCNEOIBBMAK = pEVar3;
            }
        }
        else if (this.LOHAAKJEKDK == EPARTY_TYPE.USER)
        {
            pUVar1 = UPResourceManager.Instance;
            pTVar2 = TableManager.Instance;
            pCVar10 = CommonRscEnumData.mResourceName_TurnSelect_Player;
            GStack_80 = pTVar2.GetCommonRscInfo(pCVar10.mId);
            pEVar3 = pUVar1.LoadComponent<EffectData>(GStack_80.mRsc1, 1, null);
            this.OBMIMKKGFKO = pEVar3;
        }
        pUVar1 = UPResourceManager.Instance;
        pTVar2 = TableManager.Instance;
        pCVar10 = CommonRscEnumData.mResourceName_DestinationIndicator;
        GStack_80 = pTVar2.GetCommonRscInfo(pCVar10.mId);
        pEVar3 = pUVar1.LoadComponent<EffectData>(GStack_80.mRsc1, 1, null);
        this.NLJIICHJONN = pEVar3;
        if (this.LOHAAKJEKDK == EPARTY_TYPE.NEUTRAL || LOHAAKJEKDK == EPARTY_TYPE.USER || LOHAAKJEKDK == EPARTY_TYPE.ENEMY)
        {
            pTVar2 = TableManager.Instance;
            pCVar10 = CommonRscEnumData.mStr_CoopGuideMarkBoneName;
            GStack_80 = pTVar2.GetCommonRscInfo(pCVar10.mId);
            uVar14 = 0;
            do
            {
                pTVar2 = TableManager.Instance;
                pCVar10 = CommonRscEnumData.mResourceName_ShareDamageGuide;
                GStack_80 = pTVar2.GetCommonRscInfo(pCVar10.mId);
                pSVar7 = GStack_80.mRsc1;
                pGVar12 = this.mShareDamageObjectArray;
                pUVar1 = UPResourceManager.Instance;
                pAVar4 = pUVar1.LoadResourceLimit<GameObject>(pSVar7, null, 5, null);
                pGVar12[uVar14] = pAVar4;
                pGVar12 = this.mShareDamageObjectArray;
                BGPFPBHEKJL = pGVar12[uVar14];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                pGVar12 = this.mShareDamageObjectArray;
                pTVar13 = this.mShareDamageLineTransformArray;
                pTVar6 = pGVar12[uVar14].transform;
                pSVar7 = UtilityClass.StrFormat("attackGuide_range00/root_bone/{0}", GStack_80.mRscInfoStr);
                pTVar6 = pTVar6.Find(pSVar7);
                pTVar13[uVar14] = pTVar6;
                pGVar12 = this.mShareDamageObjectArray;
                pMVar8 = pGVar12[uVar14].GetComponentInChildren<SkinnedMeshRenderer>();
                pSVar11 = this.mShareDamageLineSkinnedMeshRendererArray;
                pSVar11[uVar14] = pMVar8;
                pGVar12 = this.mShareDamageObjectArray;
                UtilityClass.SetActiveSafe(pGVar12[uVar14], false);
                uVar14 = (uVar14) + (1);
            } while ((uVar14) != (10));
        }
        return;
    }

    public BattlePawn GetLeader()
    {
        BattlePartyManager this_00;
        BattlePawn pBVar1;

        this_00 = BattlePartyManager.Instance;
        pBVar1 = this_00.GetPawnByUID(this.NGIGBBMBJFB, false);
        return pBVar1;
    }

    public void NotifyClearRound()
    {
        EDevicePerformanceType GVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn this_01;
        Stage pSVar4;
        GameObject obj;
        UPResourceManager this_02;
        int index;
        List<int> this_03;

        this.OGDMHOCDAPG = false;
        this_03 = this.DGMCDKPANPE;
        index = 0;
        while (true)
        {
            iVar3 = this_03.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            this_00 = BattlePartyManager.Instance;
            iVar3 = this_03[index];
            this_01 = this_00.GetPawnByUID(iVar3, false);
            if ((this_01) == (null))
            {
                break;
            }
            this_01.NotifyClearRound();
            GVar1 = DeviceInfo.GetDeviceMemoryType();
            if ((GVar1) < (GameDefine.EDevicePerformanceType.Normal))
            {
                pSVar4 = Stage.Instance;
                iVar3 = pSVar4.CurrentRoundIndex;
                pSVar4 = Stage.Instance;
                iVar2 = pSVar4.TotalRoundCount;
                if ((iVar3) != ((iVar2) + (-(1))))
                {
                    if (((this.LOHAAKJEKDK) == EPARTY_TYPE.ENEMY_FRIEND) || ((this.LOHAAKJEKDK) == EPARTY_TYPE.ENEMY))
                    {
                        obj = this_01.gameObject;
                        GameObject.Destroy(obj);
                        this_02 = UPResourceManager.Instance;
                        this_02.ClearMemoryAndResource();
                    }
                }
            }
            index = (index) + (1);
        }
    }

    public void NotifyPrepareRound(List<Vector2> NOEJKKEOIFO)
    {
        bool bVar2;
        bool bVar3;
        int iVar4;
        BattlePartyManager this_00;
        BattlePawn this_01;
        Stage pSVar5;
        bool AGPNFNBNJDI;
        int index;
        bool bVar7;
        List<int> this_02;
        Vector2 VVar10;
        Vector2 OIMNJGAIEPN;
        Vector2 IMPDMNPAFLN;
        Vector2 IMPDMNPAFLN_00;
        Vector3 VVar11;
        Vector2 local_88;
        EPARTY_TYPE uVar1;

        this.InitActionPoint();
        this.DEFDPFEDBGL = 0;
        this.DJNAHDGNPGK = 0;
        this.GKPGLEMPEIG = true;
        this.PDPINFFHALN.Clear();
        this.OGHFENEDLJG.Clear();
        this.HMJJCCNAMAO = false;
        this.FCFJANJDLCN = false;
        this.EGCLGMGOJHH = 0;
        this.PDPODKMDLOD = 0;
        this.DGCAJDFNEIH = 0;
        this.CFBHHFIMKAF = 0;
        this.IEHGODOGFPJ.Clear();
        this_02 = this.DGMCDKPANPE;
        index = 0;
        bVar7 = false;
        AGPNFNBNJDI = true;
        do
        {
            iVar4 = this_02.Count;
            if ((iVar4) <= (index))
            {
                this.OLLHKJLKODJ.NotifyPrepareRound();
                return;
            }
            this_00 = BattlePartyManager.Instance;
            iVar4 = this_02[index];
            this_01 = this_00.GetPawnByUID(iVar4, false);
            uVar1 = this.LOHAAKJEKDK;
            pSVar5 = Stage.Instance;
            bVar2 = pSVar5.IsBossAppearDirection();
            bVar3 = this.AEIJALINIAJ;
            pSVar5 = Stage.Instance;
            iVar4 = pSVar5.CurrentWaveIndex;
            if ((iVar4) < (1))
            {
                if (((bVar7 || uVar1 != EPARTY_TYPE.USER || bVar2) && !bVar3) == false)
                {
                    pSVar5 = Stage.Instance;
                    iVar4 = pSVar5.CurrentWaveIndex;
                    if ((iVar4) < (1))
                    {
                        local_88 = new(-1, -1);
                        this_01.NotifyPrepareRound(AGPNFNBNJDI, local_88);
                        bVar7 = false;
                    }
                    else
                    {
                        if (((this.LOHAAKJEKDK) == EPARTY_TYPE.USER) || (((this.LOHAAKJEKDK) == EPARTY_TYPE.USER_FRIEND) && ((this.AEIJALINIAJ) != (false))))
                        {
                            VVar10 = this_01.GetStandTile();
                        }
                        else
                        {
                            VVar10 = NOEJKKEOIFO[index];
                        }
                        OIMNJGAIEPN = VVar10;
                        this_01.NotifyPrepareRound(AGPNFNBNJDI, OIMNJGAIEPN);
                        bVar7 = false;
                    }
                    this_01.PlayLegendLoopEffect();
                    index = (index) + (1);
                    continue;
                }
                local_88 = new(-1, -1);
                this_01.NotifyPrepareRound(AGPNFNBNJDI, local_88);
                bVar3 = this_01.IsDead();
                if (bVar3)
                {
                    bVar7 = true;
                }
                else
                {
                    bVar3 = this_01.GetBigBossShape();
                    if (!(bVar3))
                    {
                        this_01.SetActive(true);
                    }
                    VVar10 = this_01.GetDestTile();
                    this_01.ChangeMyStandTile(VVar10);
                    VVar10 = this_01.GetDestTile();
                    IMPDMNPAFLN = VVar10;
                    VVar11 = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN);
                    this_01.SetStandPosition(VVar11);
                    VVar10 = this_01.GetDestTile();
                    IMPDMNPAFLN_00 = VVar10;
                    VVar11 = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN_00);
                    this_01.SetCurrentPosition(VVar11);
                    bVar7 = true;
                    this_01.GotoState_Stand(true);
                }
            }
            else
            {
                AGPNFNBNJDI = (AGPNFNBNJDI) & ((this.LOHAAKJEKDK) != EPARTY_TYPE.USER);
                if ((this.LOHAAKJEKDK) == EPARTY_TYPE.USER_FRIEND)
                {
                    AGPNFNBNJDI = (AGPNFNBNJDI) & ((this.AEIJALINIAJ) == (false));
                }
                pSVar5 = Stage.Instance;
                iVar4 = pSVar5.CurrentWaveIndex;
                if ((iVar4) < (1))
                {
                    local_88 = new(-1, -1);
                    this_01.NotifyPrepareRound(AGPNFNBNJDI, local_88);
                    bVar7 = false;
                }
                else
                {
                    if (((this.LOHAAKJEKDK) == EPARTY_TYPE.USER) || (((this.LOHAAKJEKDK) == EPARTY_TYPE.USER_FRIEND) && ((this.AEIJALINIAJ) != (false))))
                    {
                        VVar10 = this_01.GetStandTile();
                    }
                    else
                    {
                        VVar10 = NOEJKKEOIFO[index];
                    }
                    OIMNJGAIEPN = VVar10;
                    this_01.NotifyPrepareRound(AGPNFNBNJDI, OIMNJGAIEPN);
                    bVar7 = false;
                }
            }
            this_01.PlayLegendLoopEffect();
            index = (index) + (1);
        } while (true);
    }

    public void InitActionPoint()
    {
        int LILCPCEJMAP;
        TableManager this_00;
        GameInfo this_01;
        Stage this_02;
        StageStr GStack_248;
        RoundTableStr GStack_150;
        StageStr GStack_128;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_128 = this_01.CurrentStage;
        this_02 = Stage.Instance;
        LILCPCEJMAP = this_02.CurrentRoundIndex;
        GStack_248 = GStack_128;
        GStack_150 = this_00.GetRoundTable(GStack_248, LILCPCEJMAP);
        if ((this.LOHAAKJEKDK) != EPARTY_TYPE.ENEMY)
        {
            GStack_150.mOneTurnAP_Enemy = 3;
        }
        if ((this.LOHAAKJEKDK) != EPARTY_TYPE.USER)
        {
            GStack_150.mOneTurnAP_User = GStack_150.mOneTurnAP_Enemy;
        }
        this.DEFDPFEDBGL = GStack_150.mOneTurnAP_User;
        this.MFPECPMJAEF = GStack_150.mOneTurnAP_User;
        this.OHJCGBDFCJO = GStack_150.mOneTurnAP_User;
        return;
    }

    public void ResetCharacterLock(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        int iVar2;
        List<int> pLVar3;

        pLVar3 = this.OGHFENEDLJG;
        iVar2 = IGBLBAECHJP.GetUID();
        bVar1 = pLVar3.Contains(iVar2);
        if (bVar1)
        {
            pLVar3 = this.OGHFENEDLJG;
            iVar2 = IGBLBAECHJP.GetUID();
            pLVar3.Remove(iVar2);
            IGBLBAECHJP.ResetDimmed();
        }
        bVar1 = IGBLBAECHJP.IsDead();
        if (bVar1)
        {
            IGBLBAECHJP.ResetDimmed();
            return;
        }
        return;
    }

    public void SetShareDamagePawnUID(int LAGADCPBHJG)
    {
        this.PDPODKMDLOD = LAGADCPBHJG;
        return;
    }

    public void RemoveMember(int LAGADCPBHJG, bool HJADNHHFABG)
    {
        bool bVar1;
        if (HJADNHHFABG)
        {
            bVar1 = this.DGMCDKPANPE.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.DGMCDKPANPE.Remove(LAGADCPBHJG);
            }
        }
        bVar1 = this.LGABNHJKCEG.Contains(LAGADCPBHJG);
        if (!(bVar1))
        {
            return;
        }
        this.LGABNHJKCEG.Remove(LAGADCPBHJG);
        return;
    }

    public int GetCoopJoinPawnCount()
    {
        int iVar1;

        iVar1 = this.PDPINFFHALN.Count;
        return iVar1;
    }

    public void InitMemberList()
    {
        this.DGMCDKPANPE.Clear();
        this.LGABNHJKCEG.Clear();
        return;
    }

    public void StopDestinationEffect()
    {
        this.NLJIICHJONN.Stop(false);
        return;
    }

    public void AddTotalDamage_Stage(int ABFKJFDHEAK)
    {
        this.NBHFPHBGCBC = (this.NBHFPHBGCBC) + (ABFKJFDHEAK);
        return;
    }

    public int GetCoopJoinPawnUID(int IDMNGAEOCBB)
    {
        int iVar1;
        iVar1 = this.PDPINFFHALN[IDMNGAEOCBB];
        return iVar1;
    }

    public bool IsDelayAddTurnGroup()
    {
        return this.AEIJALINIAJ;
    }

    public bool IsNotTurnParty()
    {
        return false;
    }

    public bool IsSummoned()
    {
        return this.JPJEGFMPCKA;
    }

    public void NotifyDie(int LAGADCPBHJG)
    {
        int iVar1;

        iVar1 = this.GetMemberCount(false, false);
        if (((iVar1) < (1)) && ((this.JPJEGFMPCKA) != (false)))
        {
            this.JPJEGFMPCKA = false;
        }
        if ((this.LGMKAEKPHOI) == (LAGADCPBHJG))
        {
            this.ResetAIPriorityTargetPawnUID();
            return;
        }
        return;
    }

    public void NotifyIdleAnimEnd()
    {
        this.HCHPDHCCKBN = false;
        return;
    }

    public void SetTurnStartTypeEnum(GameDefine.ETURN_START_TYPE BGCCLNPHJEH)
    {
        this.LJBJLCNOLLK = BGCCLNPHJEH;
        return;
    }

    public void NotifyDieImmediate(int LAGADCPBHJG)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        GameInfo this_02;
        UI_Battle this_03;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(LAGADCPBHJG, false);
        GVar2 = this_01.GetPartyType();
        if ((GVar2 == (GameDefine.EPARTY_TYPE.USER)) && ((this.OLEMIJPGFBC) == (LAGADCPBHJG)))
        {
            this.ResetAIPriorityMemberPawnUID();
        }
        this_02 = GameInfo.Instance;
        bVar1 = this_02.IsAutoBattle;
        if (!(bVar1))
        {
            return;
        }
        this_03 = UI_Battle.Instance;
        this_03.ShowPortraits(true);
        return;
    }

    public void ResetAIPriorityTargetPawnUID()
    {
        BattlePartyManager this_00;
        BattlePawn this_01;
        UI_Battle this_02;

        if ((0) < (this.LGMKAEKPHOI))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.LGMKAEKPHOI, false);
            this_01.ResetTargetRimColorValue();
            this_02 = UI_Battle.Instance;
            this_02.ResetAIPriority(this_01);
        }
        this.LGMKAEKPHOI = 0;
        return;
    }

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE GFDCMHJJHFD, List<int> DINOBALBAHA)
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;

        index = 0;
        while (true)
        {
            iVar2 = this.LGABNHJKCEG.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            iVar2 = this.LGABNHJKCEG[index];
            if ((DINOBALBAHA) == (null))
            {
                break;
            }
            bVar1 = DINOBALBAHA.Contains(iVar2);
            if (!(bVar1))
            {
                this_00 = BattlePartyManager.Instance;
                iVar2 = this.LGABNHJKCEG[index];
                this_01 = this_00.GetPawnByUID(iVar2, false);
                this_01.SetScreenEffect(GFDCMHJJHFD);
            }
            index = (index) + (1);
        }
    }

    public void ResetAIPriorityMemberPawnUID()
    {
        BattlePartyManager this_00;
        BattlePawn this_01;
        UI_Battle this_02;

        if ((0) < (this.OLEMIJPGFBC))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.OLEMIJPGFBC, false);
            this_01.ResetTargetRimColorValue();
            this_02 = UI_Battle.Instance;
            this_02.ResetAIPriority(this_01);
        }
        this.OLEMIJPGFBC = 0;
        return;
    }

    public void SetDidActionPawn(int LAGADCPBHJG, bool HEPJGPCANEJ)
    {
        bool bVar1;
        if (((this.FCFJANJDLCN) == (false)) || (HEPJGPCANEJ))
        {
            bVar1 = this.OGHFENEDLJG.Contains(LAGADCPBHJG);
            if (!(bVar1))
            {
                this.OGHFENEDLJG.Add(LAGADCPBHJG);
                return;
            }
        }
        return;
    }

    public void AddAttackToMyParty_AttackerUID_CurrentTurn(int LAGADCPBHJG)
    {
        bool bVar1;
        bVar1 = this.IEHGODOGFPJ.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            return;
        }
        this.IEHGODOGFPJ.Add(LAGADCPBHJG);
        return;
    }

    public int GetShareDamagePawnUID()
    {
        return this.PDPODKMDLOD;
    }

    public bool IsApplySpellCheckByGroupValue(int DHGPFPDGNGL)
    {
        bool bVar1;
        if ((0) < (DHGPFPDGNGL))
        {
            bVar1 = this.GOPPHBPBLCK.Contains(DHGPFPDGNGL);
            if (bVar1)
            {
                return false;
            }
            this.GOPPHBPBLCK.Add(DHGPFPDGNGL);
        }
        return true;
    }

    public void AddActionPoint(int MENFDFHLPON, Vector3 GOHLONFGCHK)
    {
        int iVar1;
        int iVar2;

        iVar1 = (this.DEFDPFEDBGL) + (MENFDFHLPON);
        iVar2 = this.MFPECPMJAEF;
        if ((iVar1) <= (this.MFPECPMJAEF))
        {
            iVar2 = iVar1;
        }
        this.DEFDPFEDBGL = iVar2;
        this.PlayActionPointEffect(GOHLONFGCHK, true);
        return;
    }

    public BattlePawn GetDeadMemberByIndex(int IDMNGAEOCBB, bool FKOICDLLEKK)
    {
        bool bVar1;
        int iVar2;
        List<BattlePawn> this_00;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        object[] args;
        string message;
        int iVar8;
        int local_6c;
        int local_68;

        this_00 = new();
        if (FKOICDLLEKK)
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = this.DGMCDKPANPE.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.DGMCDKPANPE[iVar8];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                bVar1 = pBVar4.IsDead();
                if (bVar1)
                {
                    this_00.Add(pBVar4);
                }
                iVar8 = (iVar8) + (1);
            }
        }
        else
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = this.LGABNHJKCEG.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.LGABNHJKCEG[iVar8];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                bVar1 = pBVar4.IsDead();
                if (bVar1)
                {
                    this_00.Add(pBVar4);
                }
                iVar8 = (iVar8) + (1);
            }
        }
        if ((-(1)) < (IDMNGAEOCBB))
        {
            iVar2 = this_00.Count;
            if ((IDMNGAEOCBB) < (iVar2))
            {
                if ((this_00) != (null))
                {
                    pBVar4 = this_00[IDMNGAEOCBB];
                    return pBVar4;
                }
            }
        }
        args = new object[6];
        args[0] = "GetDeadMemberByIndex error : ";
        args[1] = this.LOHAAKJEKDK;
        args[2] = ", ";
        local_68 = this.FAAMEPPGLAJ;
        args[3] = local_68;
        args[4] = ", ";
        local_6c = IDMNGAEOCBB;
        if ((5) < (args.Length))
        {
            args[5] = local_6c;
            message = string.Concat(args);
            LogClass.DebugLogError(message, null);
            return null;
        }
        return null;
    }

    public bool IsMyMemberByUID(int LAGADCPBHJG)
    {
        bool bVar1;
        bVar1 = this.LGABNHJKCEG.Contains(this.FAAMEPPGLAJ);
        return bVar1;
    }

    public void MinusActionPoint_Default(int ELJMANBLBEM, int NDNFJPIDPDO, Vector3 GOHLONFGCHK)
    {
        int uVar1;

        this.KFIHJBINFON = NDNFJPIDPDO;
        uVar1 = (this.MFPECPMJAEF) - (ELJMANBLBEM);
        this.MFPECPMJAEF = uVar1;
        if ((uVar1) < (this.DEFDPFEDBGL))
        {
            this.DEFDPFEDBGL = uVar1;
        }
        this.PlayActionPointEffect(GOHLONFGCHK, false);
        return;
    }

    public void MinusActionPoint(int ELJMANBLBEM, BattlePawn IGBLBAECHJP)
    {
        if (IGBLBAECHJP != null)
        {
            var bVar2 = IGBLBAECHJP.IsAppliedSpell(ESPELL_TYPE.AP_CONSUME_DECREASE, false);
            if (bVar2)
            {
                var stack8 = IGBLBAECHJP.GetAppliedSpellBySpellType(ESPELL_TYPE.AP_CONSUME_DECREASE);
                ELJMANBLBEM = Mathf.Max(0, ELJMANBLBEM - stack8.mSpellInfo.mChangeValue01);
            }
        }
        var iVar1 = DEFDPFEDBGL - ELJMANBLBEM;
        DEFDPFEDBGL = iVar1;
        DJNAHDGNPGK = DJNAHDGNPGK + ELJMANBLBEM;
        if (iVar1 < 1)
        {
            DEFDPFEDBGL = 0;
        }
        if (LOHAAKJEKDK == EPARTY_TYPE.USER)
        {
            Quest.Manager.Counting(Quest.Enum.HighCond._141, ELJMANBLBEM);
        }
        UI_Battle.Instance.SetAp(LOHAAKJEKDK, DEFDPFEDBGL, false);
    }

    public void RemoveDidActionPawn(int LAGADCPBHJG)
    {
        bool bVar1;
        BattlePartyManager pBVar2;
        BattlePawn pBVar3;

        if ((this.FCFJANJDLCN) != (false))
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetPawnByUID(LAGADCPBHJG, false);
            bVar1 = pBVar3 != null;
            if (bVar1)
            {
                pBVar3.SetDidMoveForMultiActionModeInCurrentTurn(false, false);
                pBVar3.SetDidUseSkillForMultiActionModeInCurrentTurn(false, false);
            }
        }
        bVar1 = this.OGHFENEDLJG.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            this.OGHFENEDLJG.Remove(LAGADCPBHJG);
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetPawnByUID(LAGADCPBHJG, false);
            bVar1 = pBVar3 != null;
            if (bVar1)
            {
                bVar1 = pBVar3.IsDead();
                if (!(bVar1))
                {
                    pBVar3.ResetDimmed();
                    return;
                }
            }
        }
        return;
    }

    public void SetAddCoopDamage_ByCoopAttackBonus(int LNENGBAHBKI)
    {
        this.CFBHHFIMKAF = LNENGBAHBKI;
        return;
    }

    public void SetAddSpellActiveRate_ByCoopAttackBonus(int LNENGBAHBKI)
    {
        if ((this.LOHAAKJEKDK) == EPARTY_TYPE.USER)
        {
            this.DGCAJDFNEIH = LNENGBAHBKI;
        }
        return;
    }

    public void SetCharacterLock(BattlePawn IGBLBAECHJP)
    {
        bool bVar1;
        int iVar2;
        List<int> pLVar3;

        pLVar3 = this.OGHFENEDLJG;
        iVar2 = IGBLBAECHJP.GetUID();
        bVar1 = pLVar3.Contains(iVar2);
        if (!(bVar1))
        {
            pLVar3 = this.OGHFENEDLJG;
            iVar2 = IGBLBAECHJP.GetUID();
            pLVar3.Add(iVar2);
        }
        IGBLBAECHJP.SetDimmed();
        return;
    }

    public void SetShowTurnEndButton(bool EHBAEIFKANF)
    {
        this.HMJJCCNAMAO = EHBAEIFKANF;
        return;
    }

    public int GetAddCoopDamage_ByCoopAttackBonus()
    {
        return this.CFBHHFIMKAF;
    }

    public int GetAddSpellActiveRate_ByCoopAttackBonus()
    {
        return this.DGCAJDFNEIH;
    }

    public void PlayActionPointEffect(Vector3 GOHLONFGCHK, bool CEFIAFAJCNB)
    {
        EPARTY_TYPE bVar1;
        BattleRule this_01;
        BattlePartyManager this_02;

        bVar1 = this.LOHAAKJEKDK;
        this_01 = BattleRule.Instance;
        this_01.AddChangeActionPointPartyUID(this.FAAMEPPGLAJ);
        this_02 = BattlePartyManager.Instance;
        this_02.PlayChangeApProjectile(bVar1 == EPARTY_TYPE.USER || bVar1 == EPARTY_TYPE.USER_FRIEND, GOHLONFGCHK, () =>
        {
            this.EndActionPointEffect(CEFIAFAJCNB != (false));
            return;
        });
        return;
    }

    public void SetDidActionPawn_Revival(int LAGADCPBHJG)
    {
        bool bVar1;
        bVar1 = this.OGHFENEDLJG.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            return;
        }
        this.OGHFENEDLJG.Add(LAGADCPBHJG);
        return;
    }

    public void ShowShareDamageLine(BattlePawn BHKPMLDHBFA, BattlePawn DNKHFPNMGEL)
    {
        Transform pTVar2;
        Material this_00;
        GameObject[] pGVar3;
        GameObject this_01;
        SkinnedMeshRenderer[] pSVar4;
        Transform[] pTVar5;
        Transform this_02;
        Color CVar11;
        Vector3 VVar12;
        Vector3 VVar13;
        Vector3 other;
        Vector3 b;
        Vector3 local_80;

        if (this.LOHAAKJEKDK == EPARTY_TYPE.USER || this.LOHAAKJEKDK == EPARTY_TYPE.ENEMY)
        {
            VVar12 = BHKPMLDHBFA.GetCurrentPosition();
            VVar13 = BHKPMLDHBFA.GetAttackGuideOffset();
            VVar12 = VVar12 + VVar13;
            other.y = VVar12.y;
            VVar13 = DNKHFPNMGEL.GetCurrentPosition();
            other.z = VVar13.z;
            other.x = VVar13.x;
            b = DNKHFPNMGEL.GetAttackGuideOffset();
            VVar13 = VVar13 + b;
            pGVar3 = this.mShareDamageObjectArray;
            pTVar5 = this.mShareDamageLineTransformArray;
            this_01 = pGVar3[this.mShareDamageLineIndex];
            this_02 = pTVar5[this.mShareDamageLineIndex];
            pTVar2 = this_01.transform;
            pTVar2.position = VVar12;
            pTVar2 = this_01.transform;
            local_80 = new(other.x, other.y, other.z);
            VVar12.z = local_80.z;
            VVar12.x = local_80.x;
            VVar12.y = local_80.y;
            pTVar2.LookAt(VVar12);
            this_02.position = VVar13;
            UtilityClass.SetActiveSafe(this_01, true);
            pSVar4 = this.mShareDamageLineSkinnedMeshRendererArray;
            this_00 = pSVar4[this.mShareDamageLineIndex].material;
            CVar11 = Color.red;
            this_00.SetColor("_TintColor", CVar11);
            this.mShareDamageLineIndex = (this.mShareDamageLineIndex) + (1);
        }
        return;
    }

    public void EndActionPointEffect(bool CEFIAFAJCNB)
    {
        UI_Battle this_00;
        BattleRule this_01;

        this_00 = UI_Battle.Instance;
        this_00.SetAp(this.LOHAAKJEKDK, this.DEFDPFEDBGL, !CEFIAFAJCNB);
        this_01 = BattleRule.Instance;
        this_01.NotifyChangeActionPointEnd(this.FAAMEPPGLAJ);
        return;
    }

    public void CheckAllCoopInfo(int GAOMHIDIAED, int KKAIGNGFNCN)
    {
        GameDefine.ESKILL_RANGE_TYPE GVar1;
        ESKILL_TARGET_TYPE uVar2;
        bool bVar3;
        ECHARACTER_TYPE GVar4;
        GameDefine.EDIRECTION GVar5;
        EPARTY_TYPE GVar6;
        int iVar7;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar8;
        int iVar9;
        BattlePartyManager pBVar10;
        BattlePawn this_00;
        BattlePartyManager pAVar11;
        TableManager pTVar12;
        List<BattlePawn> this_01;
        List<BattlePawn> this_02;
        BattlePawn pDVar13;
        BattlePawn pBVar14;
        Pawn pPVar15;
        List<BattlePawn> LFKJKPMBOLJ;
        List<BattlePawn> this_03;
        BattlePawn LADICFBOOEI;
        GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO;
        int index;
        int IDMNGAEOCBB;
        Vector2 VVar16;
        Vector2 KOMIJCMCGKM;
        SkillTableLevelDataStr GStack_208;
        SkillTableStr GStack_180;
        BattlePawnSkillStr local_118;

        pBVar10 = BattlePartyManager.Instance;
        this_00 = pBVar10.GetPawnByUID(GAOMHIDIAED, false);
        bVar3 = this_00 == null;
        if (!(bVar3))
        {
            pAVar11 = BattlePartyManager.Instance;
            if ((pAVar11.MGCMPNNPOAP) == (this.FAAMEPPGLAJ))
            {
                GVar4 = this_00.GetCharacterTypeEnum();
                if (GVar4 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                {
                    bVar3 = this_00.IsCanUseSkill(false, false);
                    if (bVar3)
                    {
                        bVar3 = this_00.IsActiveWaitingCoolSkill();
                        if (!(bVar3))
                        {
                            bVar3 = this_00.IsActive_CoopWaitingCoolSkill();
                            if ((!(bVar3)) && ((1) < (this.DEFDPFEDBGL)))
                            {
                                if ((this.OLLHKJLKODJ.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
                                {
                                    bVar3 = this.OGHFENEDLJG.Contains(GAOMHIDIAED);
                                    if (!(bVar3))
                                    {
                                        local_118 = this_00.GetNormalSkill(KKAIGNGFNCN, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                        uVar2 = local_118.mTargetTypeEnum;
                                        GVar1 = local_118.mRangeTypeEnum;
                                        pTVar12 = TableManager.Instance;
                                        GStack_180 = pTVar12.GetSkillTable(local_118.mTableID);
                                        pTVar12 = TableManager.Instance;
                                        GStack_208 = pTVar12.GetSkillTableLevelData(local_118.mTableID, local_118.mLevel);
                                        if (((uVar2) != (GameDefine.ESKILL_TARGET_TYPE.RANDOM_FOE)) && ((GStack_208.mSkillTypeEnum) == ESKILL_TYPE.DAMAGE))
                                        {
                                            VVar16 = this_00.GetStandTile();
                                            GVar5 = this_00.GetCurrentDirection();
                                            GVar6 = this_00.GetPartyType();
                                            iVar7 = this_00.GetAttackRangeTableID();
                                            LADICFBOOEI = null;
                                            this_01 = BattleUtility.GetTargetListInRange(VVar16, GVar5, GVar6, iVar7, false, GVar1, uVar2);
                                            this_02 = new();
                                            index = 0;
                                            while (true)
                                            {
                                                iVar7 = this_01.Count;
                                                if ((iVar7) <= (index))
                                                {
                                                    break;
                                                }
                                                pDVar13 = this_01[index];
                                                bVar3 = this_00 == pDVar13;
                                                if (!(bVar3))
                                                {
                                                    GVar6 = this_00.GetPartyType();
                                                    pBVar14 = this_01[index];
                                                    OICJEJNOPHB = pBVar14.GetPartyType();
                                                    GVar8 = BattleUtility.IsFriendOrFoe(GVar6, OICJEJNOPHB);
                                                    if (GVar8 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                                                    {
                                                        pPVar15 = this_01[index];
                                                        iVar7 = pPVar15.GetUID();
                                                        bVar3 = this_00.CheckProvocation(iVar7);
                                                        if (bVar3)
                                                        {
                                                            LFKJKPMBOLJ = new();
                                                            iVar7 = this.GetMemberCount(false, false);
                                                            if ((0) < (iVar7))
                                                            {
                                                                IDMNGAEOCBB = 0;
                                                                do
                                                                {
                                                                    LADICFBOOEI = null;
                                                                    pBVar14 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                                                                    bVar3 = pBVar14 == this_00;
                                                                    if (bVar3)
                                                                    {
                                                                        pBVar14.SetVisibleEffect_Selectable(false);
                                                                    }
                                                                    else
                                                                    {
                                                                        LADICFBOOEI = null;
                                                                        bVar3 = pBVar14.IsCanUseSkill(false, false);
                                                                        if (!(bVar3))
                                                                        {
                                                                            pBVar14.SetVisibleEffect_Selectable(false);
                                                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                            continue;
                                                                        }
                                                                        bVar3 = pBVar14.IsActiveWaitingCoolSkill();
                                                                        if (bVar3)
                                                                        {
                                                                            pBVar14.SetVisibleEffect_Selectable(false);
                                                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                            continue;
                                                                        }
                                                                        bVar3 = pBVar14.IsActive_CoopWaitingCoolSkill();
                                                                        if (bVar3)
                                                                        {
                                                                            pBVar14.SetVisibleEffect_Selectable(false);
                                                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                            continue;
                                                                        }
                                                                        GVar4 = pBVar14.GetCharacterTypeEnum();
                                                                        if (GVar4 != (GameDefine.ECHARACTER_TYPE.CHARACTER))
                                                                        {
                                                                            pBVar14.SetVisibleEffect_Selectable(false);
                                                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                            continue;
                                                                        }
                                                                        bVar3 = pBVar14.IsAppliedSpell_NotCoop();
                                                                        if (bVar3)
                                                                        {
                                                                            pBVar14.SetVisibleEffect_Selectable(false);
                                                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                            continue;
                                                                        }
                                                                        pPVar15 = this_01[index];
                                                                        iVar9 = pPVar15.GetUID();
                                                                        bVar3 = pBVar14.CheckProvocation(iVar9);
                                                                        if (!(bVar3))
                                                                        {
                                                                            pBVar14.SetVisibleEffect_Selectable(false);
                                                                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                            continue;
                                                                        }
                                                                        local_118 = pBVar14.GetCoopAttackSkill();
                                                                        GVar1 = local_118.mRangeTypeEnum;
                                                                        DFJNGGIOHHO = local_118.mTargetTypeEnum;
                                                                        VVar16 = pBVar14.GetStandTile();
                                                                        GVar5 = pBVar14.GetCurrentDirection();
                                                                        GVar6 = pBVar14.GetPartyType();
                                                                        iVar9 = pBVar14.GetAttackRangeTableID();
                                                                        LADICFBOOEI = null;
                                                                        KOMIJCMCGKM = VVar16;
                                                                        this_03 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM, GVar5, GVar6, iVar9, false, GVar1, DFJNGGIOHHO);
                                                                        pDVar13 = this_01[index];
                                                                        bVar3 = this_03.Contains(pDVar13);
                                                                        if (((GStack_180.mIsAllPartyMemberCoop) != (false)) || (bVar3))
                                                                        {
                                                                            LFKJKPMBOLJ.Add(pBVar14);
                                                                            bVar3 = this_02.Contains(pBVar14);
                                                                            if (!(bVar3))
                                                                            {
                                                                                this_02.Add(pBVar14);
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            bVar3 = this_02.Contains(pBVar14);
                                                                            if (!(bVar3))
                                                                            {
                                                                                pBVar14.SetVisibleEffect_Selectable(false);
                                                                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                                continue;
                                                                            }
                                                                        }
                                                                    }
                                                                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                } while ((iVar7) != (IDMNGAEOCBB));
                                                            }
                                                            iVar7 = LFKJKPMBOLJ.Count;
                                                            if ((0) < (iVar7))
                                                            {
                                                                pBVar10 = BattlePartyManager.Instance;
                                                                LADICFBOOEI = this_01[index];
                                                                pBVar10.ShowAttackGuide(this_00, LFKJKPMBOLJ, LADICFBOOEI);
                                                            }
                                                        }
                                                    }
                                                }
                                                index = (index) + (1);
                                            }
                                        }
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

    public void SelectSkill(int LAGADCPBHJG, int CGJMPPHBDIJ, bool LKAKPABGANC)
    {
        BattlePartyManager this_00;
        BattlePawn this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(LAGADCPBHJG, false);
        this_01.SetCurrentActiveSkillIndex(CGJMPPHBDIJ, false, LKAKPABGANC);
        return;
    }

    public void HideAllSelectMark()
    {
        int iVar1;
        BattlePawn this_00;
        int IDMNGAEOCBB;

        iVar1 = this.GetMemberCount(false, false);
        if ((0) < (iVar1))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_00 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                this_00.ShowSelectMark(false);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                iVar1 = this.GetMemberCount(false, false);
            } while ((IDMNGAEOCBB) < (iVar1));
        }
        return;
    }

    public void HideSelectableMark()
    {
        int iVar1;
        BattlePawn this_00;
        int IDMNGAEOCBB;

        iVar1 = this.GetMemberCount(true, false);
        if ((0) < (iVar1))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_00 = this.GetMemberByIndex(IDMNGAEOCBB, true, false);
                this_00.SetVisibleEffect_Selectable(false);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar1) != (IDMNGAEOCBB));
        }
        return;
    }

    public void PlayDestinationEffect(Vector2 ADHOAFACOOF)
    {
        Vector3 ELKGHHPHIHC;

        ELKGHHPHIHC = BattleUtility.ConvertTileToWorldPos(ADHOAFACOOF);
        this.NLJIICHJONN.Play_1(null, string.Empty, ELKGHHPHIHC, 1.0f, Vector3.zero, false);
        return;
    }

    public void SetAIPriorityTargetPawnUID(int BHKMHKJDJBJ, bool JCPKKPFAFGE)
    {
        bool bVar1;
        BattlePartyManager pBVar2;
        BattlePawn pBVar3;
        UI_Battle pUVar4;
        GameInfo pGVar5;
        StageStr GStack_138;

        if ((BHKMHKJDJBJ) < (1))
        {
            return;
        }
        if ((this.LGMKAEKPHOI) == (BHKMHKJDJBJ))
        {
            if (!(JCPKKPFAFGE))
            {
                return;
            }
            this.ResetAIPriorityTargetPawnUID();
            return;
        }
        if ((0) < (this.LGMKAEKPHOI))
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetPawnByUID(this.LGMKAEKPHOI, false);
            pBVar3.ResetTargetRimColorValue();
            pUVar4 = UI_Battle.Instance;
            pUVar4.ResetAIPriority(pBVar3);
        }
        this.LGMKAEKPHOI = BHKMHKJDJBJ;
        pBVar2 = BattlePartyManager.Instance;
        pBVar3 = pBVar2.GetPawnByUID(this.LGMKAEKPHOI, false);
        bVar1 = pBVar3.GetIsBoss();
        if (bVar1)
        {
            pGVar5 = GameInfo.Instance;
            GStack_138 = pGVar5.CurrentStage;
            if ((GStack_138.mStage_type) == ESTAGE_TYPE.GUILD_WAR_BOSS)
            {
                pUVar4 = UI_Battle.Instance;
                if ((pUVar4) != (null))
                {
                    pUVar4.SetAIPriority(this.LGMKAEKPHOI);
                    this.ResetAIPriorityMemberPawnUID();
                }
                return;
            }
            pGVar5 = GameInfo.Instance;
            GStack_138 = pGVar5.CurrentStage;
            if ((GStack_138.mStage_type) == ESTAGE_TYPE.WORLD_BOSS)
            {
                pUVar4 = UI_Battle.Instance;
                if ((pUVar4) != (null))
                {
                    pUVar4.SetAIPriority(this.LGMKAEKPHOI);
                    this.ResetAIPriorityMemberPawnUID();
                }
                return;
            }
            pGVar5 = GameInfo.Instance;
            GStack_138 = pGVar5.CurrentStage;
            if ((GStack_138.mStage_type) == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                pUVar4 = UI_Battle.Instance;
                if ((pUVar4) != (null))
                {
                    pUVar4.SetAIPriority(this.LGMKAEKPHOI);
                    this.ResetAIPriorityMemberPawnUID();
                }
                return;
            }
        }
        pBVar3.SetTargetRimColorValue();
        pUVar4 = UI_Battle.Instance;
        if ((pUVar4) != (null))
        {
            pUVar4.SetAIPriority(this.LGMKAEKPHOI);
            this.ResetAIPriorityMemberPawnUID();
        }
        return;
    }

    public void SetAIPriorityMemberPawnUID(int IDMCFKEEFFH)
    {
        bool bVar1;
        BattlePartyManager pBVar2;
        BattlePawn pBVar3;
        UI_Battle pUVar4;

        bVar1 = this.LGABNHJKCEG.Contains(IDMCFKEEFFH);
        if (((IDMCFKEEFFH) < (1)) || (!(bVar1)))
        {
            return;
        }
        if ((this.OLEMIJPGFBC) == (IDMCFKEEFFH))
        {
            this.ResetAIPriorityMemberPawnUID();
            return;
        }
        if ((0) < (this.OLEMIJPGFBC))
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetPawnByUID(this.OLEMIJPGFBC, false);
            pBVar3.ResetTargetRimColorValue();
            pUVar4 = UI_Battle.Instance;
            pUVar4.ResetAIPriority(pBVar3);
        }
        this.OLEMIJPGFBC = IDMCFKEEFFH;
        pBVar2 = BattlePartyManager.Instance;
        pBVar3 = pBVar2.GetPawnByUID(this.OLEMIJPGFBC, false);
        pBVar3.SetTargetRimColorValue();
        pUVar4 = UI_Battle.Instance;
        pUVar4.SetAIPriority(this.OLEMIJPGFBC);
        this.ResetAIPriorityTargetPawnUID();
        return;
    }

    public void SelectTileToController(Vector2 ILFONPCPNGD)
    {
        int GAOMHIDIAED;
        bool bVar1;
        int IDMNGAEOCBB;
        int OPDMOBPPOEK;
        BattlePartyManager pBVar2;
        BattlePawn this_00;
        BattleParty NPOJGFKGIFE;
        BattlePawnSkillStr GStack_f8;

        pBVar2 = BattlePartyManager.Instance;
        this_00 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
        bVar1 = this_00 == null;
        if (!(bVar1))
        {
            IDMNGAEOCBB = this_00.GetCurrentActiveSkillIndex();
            GStack_f8 = this_00.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if (GStack_f8.mTypeEnum == ESKILL_TYPE.REVIVAL || GStack_f8.mTypeEnum == ESKILL_TYPE.REVIVAL_ALL)
            {
                if ((this.OLLHKJLKODJ.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
                {
                    pBVar2 = BattlePartyManager.Instance;
                    NPOJGFKGIFE = this.GetReference();
                    GAOMHIDIAED = this.EGCLGMGOJHH;
                    if ((this_00) != (null))
                    {
                        OPDMOBPPOEK = this_00.GetCurrentActiveSkillIndex();
                        if ((pBVar2) != (null))
                        {
                            pBVar2.NotifyBattleDecideEnd(NPOJGFKGIFE, GAOMHIDIAED, 0, OPDMOBPPOEK, ILFONPCPNGD, false, false, false);
                            return;
                        }
                    }
                }
            }
            this.OLLHKJLKODJ.SelectTile(ILFONPCPNGD);
        }
        return;
    }

    public bool IsFirstTurn()
    {
        return this.GKPGLEMPEIG;
    }

    public bool IsCoopAvailable(int GAOMHIDIAED, int KKAIGNGFNCN, int JAGFKANNONE)
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        bool bVar1;
        EPARTY_TYPE GVar2;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar3;
        ECHARACTER_TYPE GVar4;
        int iVar5;
        GameDefine.EDIRECTION KDKICOPMFKN;
        BattlePartyManager pBVar6;
        BattlePawn pBVar7;
        BattlePawn this_00;
        BattlePartyManager pAVar8;
        TableManager this_01;
        List<int> this_02;
        List<BattlePawn> this_03;
        GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO;
        int IDMNGAEOCBB;
        Vector2 VVar10;
        SkillTableLevelDataStr GStack_1a0;
        BattlePawnSkillStr GStack_118;

        pBVar6 = BattlePartyManager.Instance;
        pBVar7 = pBVar6.GetPawnByUID(GAOMHIDIAED, false);
        pBVar6 = BattlePartyManager.Instance;
        this_00 = pBVar6.GetPawnByUID(JAGFKANNONE, false);
        if ((GAOMHIDIAED) == (JAGFKANNONE))
        {
            return false;
        }
        GVar2 = pBVar7.GetPartyType();
        OICJEJNOPHB = this_00.GetPartyType();
        GVar3 = BattleUtility.IsFriendOrFoe(GVar2, OICJEJNOPHB);
        if (GVar3 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
        {
            bVar1 = pBVar7 == null;
            if (!(bVar1))
            {
                bVar1 = this_00 == null;
                if (!(bVar1))
                {
                    pAVar8 = BattlePartyManager.Instance;
                    if ((pAVar8.MGCMPNNPOAP) == (this.FAAMEPPGLAJ))
                    {
                        GVar4 = pBVar7.GetCharacterTypeEnum();
                        if (GVar4 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                        {
                            bVar1 = pBVar7.IsCanUseSkill(false, false);
                            if (!(bVar1))
                            {
                                return false;
                            }
                            bVar1 = pBVar7.IsActiveWaitingCoolSkill();
                            if (!(bVar1))
                            {
                                bVar1 = pBVar7.IsActive_CoopWaitingCoolSkill();
                                if (!(bVar1))
                                {
                                    bVar1 = pBVar7.CheckProvocation(JAGFKANNONE);
                                    if (bVar1)
                                    {
                                        GStack_118 = pBVar7.GetNormalSkill(KKAIGNGFNCN, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                        this_01 = TableManager.Instance;
                                        GStack_1a0 = this_01.GetSkillTableLevelData(GStack_118.mTableID, GStack_118.mLevel);
                                        if ((GStack_1a0.mSkillTypeEnum) == ESKILL_TYPE.DAMAGE)
                                        {
                                            this_02 = new();
                                            iVar5 = this.GetMemberCount(false, false);
                                            if ((0) < (iVar5))
                                            {
                                                IDMNGAEOCBB = 0;
                                                do
                                                {
                                                    pBVar7 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                                                    iVar5 = pBVar7.GetUID();
                                                    if ((iVar5) != (GAOMHIDIAED))
                                                    {
                                                        bVar1 = pBVar7.IsCanUseSkill(false, false);
                                                        if (bVar1)
                                                        {
                                                            bVar1 = pBVar7.IsActiveWaitingCoolSkill();
                                                            if (!(bVar1))
                                                            {
                                                                bVar1 = pBVar7.IsActive_CoopWaitingCoolSkill();
                                                                if (!(bVar1))
                                                                {
                                                                    GVar4 = pBVar7.GetCharacterTypeEnum();
                                                                    if (GVar4 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                                                                    {
                                                                        GStack_118 = pBVar7.GetCoopAttackSkill();
                                                                        DMAOBFPEHBO = GStack_118.mRangeTypeEnum;
                                                                        DFJNGGIOHHO = GStack_118.mTargetTypeEnum;
                                                                        VVar10 = pBVar7.GetStandTile();
                                                                        KDKICOPMFKN = pBVar7.GetCurrentDirection();
                                                                        GVar2 = pBVar7.GetPartyType();
                                                                        iVar5 = pBVar7.GetAttackRangeTableID();
                                                                        this_03 = BattleUtility.GetTargetListInRange(VVar10, KDKICOPMFKN, GVar2, iVar5, false, DMAOBFPEHBO, DFJNGGIOHHO);
                                                                        bVar1 = this_03.Contains(this_00);
                                                                        if (bVar1)
                                                                        {
                                                                            iVar5 = pBVar7.GetUID();
                                                                            this_02.Add(iVar5);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                    iVar5 = this.GetMemberCount(false, false);
                                                } while ((IDMNGAEOCBB) < (iVar5));
                                            }
                                            if ((this_02) != (null))
                                            {
                                                iVar5 = this_02.Count;
                                                return (0) < (iVar5);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return false;
    }

    public int GetAIPriorityMemberPawnUID()
    {
        return this.OLEMIJPGFBC;
    }

    public List<int> GetNotDidActionPawnUIDList()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        List<int> this_00;
        int index;

        this_00 = new();
        iVar2 = this.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            index = 0;
            do
            {
                iVar3 = this.LGABNHJKCEG[index];
                bVar1 = this.IsContains_DidActionPawnUIDList(iVar3);
                if (!(bVar1))
                {
                    iVar3 = this.LGABNHJKCEG[index];
                    bVar1 = this_00.Contains(iVar3);
                    if (!(bVar1))
                    {
                        iVar3 = this.LGABNHJKCEG[index];
                        this_00.Add(iVar3);
                    }
                }
                index = (index) + (1);
            } while ((iVar2) != (index));
        }
        return this_00;
    }

    public int GetAIPriorityTargetPawnUID()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;

        iVar2 = this.LGMKAEKPHOI;
        if ((0) < (iVar2))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.LGMKAEKPHOI, false);
            bVar1 = this_01 == null;
            if (!(bVar1))
            {
                bVar1 = this_01.IsDead();
                if (!(bVar1))
                {
                    return this.LGMKAEKPHOI;
                }
            }
            iVar2 = 0;
        }
        return iVar2;
    }

    public void DisableController()
    {
        this.OLLHKJLKODJ.DisableInput();
        return;
    }

    public void GotoState_Prepare_PatternAttack(int GAOMHIDIAED)
    {
        BattlePartyManager this_00;
        BattlePawn this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(GAOMHIDIAED, true);
        this_01.GotoState_Prepare_PatternAttack();
        return;
    }

    public void GotoState_StartActiveSkill(int GAOMHIDIAED, int JAGFKANNONE, Vector2 ODLFELLHJPK)
    {
        EPARTY_TYPE bVar1;
        bool bVar2;
        int iVar3;
        int IDAGPABMNKO;
        EPARTY_TYPE GVar4;
        BattlePartyManager this_00;
        BattlePawn this_01;
        DungeonRankMissionManager this_02;
        TableManager this_03;
        UI_Battle pUVar5;
        BattleChartManager this_04;
        BattlePawnSkillStr GStack_2f0;
        SkillTableLevelDataStr GStack_248;
        BattlePawnSkillStr GStack_1c0;
        BattlePawnSkillStr local_118;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(GAOMHIDIAED, false);
        this_02 = DungeonRankMissionManager.Instance;
        bVar1 = this.LOHAAKJEKDK;
        iVar3 = this_01.GetCurrentActiveSkillIndex();
        IDAGPABMNKO = this.PDPINFFHALN.Count;
        this_02.NotifyStartActiveSkill(bVar1, GAOMHIDIAED, iVar3, IDAGPABMNKO);
        if ((0) < (JAGFKANNONE))
        {
            iVar3 = this.PDPINFFHALN.Count;
            if ((0) < (iVar3))
            {
                //this.PDPINFFHALN.Count;
                iVar3 = this_01.GetCurrentActiveSkillIndex();
                bVar2 = this_01.IsShowSkillNameWhenUseSkill(iVar3);
                if (bVar2)
                {
                    pUVar5 = UI_Battle.Instance;
                    iVar3 = this_01.GetCurrentActiveSkillIndex();
                    local_118 = this_01.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    GStack_1c0 = local_118;
                    pUVar5.ShowSkillName(this_01, GStack_1c0);
                }
                GVar4 = this_01.GetPartyType();
                if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
                {
                    Quest.Manager.Counting(Quest.Enum.HighCond._143, 1);
                }
                this_01.GotoState_StartActiveSkill(JAGFKANNONE, true, ODLFELLHJPK);
                this_04 = BattleChartManager.Instance;
                this_04.NotifyUseActiveSkill(GAOMHIDIAED);
                return;
            }
        }
        iVar3 = this_01.GetCurrentActiveSkillIndex();
        local_118 = this_01.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        this_03 = TableManager.Instance;
        GStack_248 = this_03.GetSkillTableLevelData(local_118.mTableID, local_118.mLevel);
        iVar3 = this_01.GetCurrentActiveSkillIndex();
        bVar2 = this_01.IsShowSkillNameWhenUseSkill(iVar3);
        if (bVar2)
        {
            pUVar5 = UI_Battle.Instance;
            iVar3 = this_01.GetCurrentActiveSkillIndex();
            local_118 = this_01.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            GStack_2f0 = local_118;
            pUVar5.ShowSkillName(this_01, GStack_2f0);
        }
        GVar4 = this_01.GetPartyType();
        if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
        {
            Quest.Manager.Counting(Quest.Enum.HighCond._143, 1);
        }
        this_01.GotoState_StartActiveSkill(JAGFKANNONE, false, ODLFELLHJPK);
        this_04 = BattleChartManager.Instance;
        this_04.NotifyUseActiveSkill(GAOMHIDIAED);
        return;
    }

    public void ResetActionPoint()
    {
        int iVar1;
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        int iVar4;
        RealTimePvPManager.ETURN_ORDER RVar5;
        TableManager this_00;
        GameInfo this_01;
        BattleRule this_02;
        RealTimePvPManager pRVar6;
        UI_Battle this_03;
        int uVar7;

        this_00 = TableManager.Instance;
        bVar2 = this_00.IsBlockedFunctionControl("201_7_3");
        if (!(bVar2))
        {
            this_01 = GameInfo.Instance;
            GVar3 = this_01.GetStageType();
            if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                this_02 = BattleRule.Instance;
                iVar4 = this_02.GetUserCurrentSpendTurnCount();
                if ((iVar4) == (1))
                {
                    pRVar6 = RealTimePvPManager.Instance;
                    RVar5 = pRVar6.GetTurnOrder();
                    if (((RVar5) == (RealTimePvPManager.ETURN_ORDER.FIRST)) || ((this.LOHAAKJEKDK) != EPARTY_TYPE.USER))
                    {
                        uVar7 = 2;
                    }
                    else
                    {
                        uVar7 = 3;
                    }
                }
                else if (iVar4 == 0)
                {
                    pRVar6 = RealTimePvPManager.Instance;
                    RVar5 = pRVar6.GetTurnOrder();
                    uVar7 = (int)this.LOHAAKJEKDK;
                    if ((RVar5) == (RealTimePvPManager.ETURN_ORDER.FIRST))
                    {
                        if ((uVar7) != (1))
                        {
                            uVar7 = 2;
                        }
                    }
                    else if (uVar7 == 1)
                    {
                        uVar7 = 2;
                    }
                    else
                    {
                        uVar7 = 1;
                    }
                }
                else
                {
                    uVar7 = this.OHJCGBDFCJO;
                }
                iVar1 = this.OHJCGBDFCJO;
                this.DEFDPFEDBGL = uVar7;
                this.MFPECPMJAEF = uVar7;
                if ((iVar1) < (uVar7))
                {
                    this.DEFDPFEDBGL = iVar1;
                    this.MFPECPMJAEF = iVar1;
                }
                this_03 = UI_Battle.Instance;
                this_03.SetAp(this.LOHAAKJEKDK, this.DEFDPFEDBGL, false);
                return;
            }
        }
        this.DEFDPFEDBGL = this.MFPECPMJAEF;
        this_03 = UI_Battle.Instance;
        this_03.SetAp(this.LOHAAKJEKDK, this.DEFDPFEDBGL, false);
        return;
    }

    public void DoDoubleAction()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager pBVar4;
        DungeonRankMissionManager this_00;
        BattlePawn this_01;
        int IDMNGAEOCBB;
        List<int> this_02;

        this.IEHGODOGFPJ.Clear();
        pBVar4 = BattlePartyManager.Instance;
        pBVar4.HideAllAttackGuide(0);
        pBVar4 = BattlePartyManager.Instance;
        pBVar4.HideAllShareDamageLine();
        this_00 = DungeonRankMissionManager.Instance;
        this_00.NotifyDoubleAction(this.LOHAAKJEKDK);
        this.ResetSelectPawn();
        this.OLLHKJLKODJ.MJEODAJLKPB = 0;
        this.PDPINFFHALN.Clear();
        iVar2 = this.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_01 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                iVar3 = this_01.GetUID();
                bVar1 = this.IsContains_DidActionPawnUIDList(iVar3);
                if (!(bVar1))
                {
                    this_01.SetVisibleEffect_Selectable(true);
                }
                this_01.NotifyEnableTurn(false);
                this_02 = this.OGHFENEDLJG;
                iVar3 = this_01.GetUID();
                bVar1 = this_02.Contains(iVar3);
                if ((((iVar2) != (1)) && (bVar1)) && (LOHAAKJEKDK == EPARTY_TYPE.USER || LOHAAKJEKDK == EPARTY_TYPE.USER_FRIEND))
                {
                    this_01.SetDimmed();
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar2) != (IDMNGAEOCBB));
        }
        return;
    }

    public void EnableTurn(bool HNNOLLPFFIJ)
    {
        EPARTY_TYPE bVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        GameDefine.EFRIEND_FOE_TYPE GVar5;
        int iVar6;
        GameDefine.ESTAGE_TYPE GVar7;
        int LAGADCPBHJG;
        BattlePartyManager pBVar8;
        UI_Battle pUVar9;
        GameInfo pGVar10;
        BattleRule pBVar11;
        TableManager pTVar12;
        BattlePartyManager pAVar13;
        BattlePawn pBVar14;
        GameTableDataStr GVar17;
        StageStr GStack_158;

        Flag.IsBattleMoveEnd = false;
        this.GOPPHBPBLCK.Clear();
        this.IEHGODOGFPJ.Clear();
        this.DJNAHDGNPGK = 0;
        pBVar8 = BattlePartyManager.Instance;
        pBVar8.HideAllAttackGuide(0);
        pBVar8 = BattlePartyManager.Instance;
        pBVar8.HideAllShareDamageLine();
        pUVar9 = UI_Battle.Instance;
        pUVar9.ShowTurnEndButton(false);
        pGVar10 = GameInfo.Instance;
        GStack_158 = pGVar10.CurrentStage;
        if (((GStack_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE) && ((this.KEGCPGBKMAD) == (false)))
        {
            pBVar11 = BattleRule.Instance;
            iVar4 = pBVar11.GetUserCurrentSpendTurnCount();
            pTVar12 = TableManager.Instance;
            GVar17 = pTVar12.GetGameInfo(0x61c10, 0);
            if (((GVar17.mValue01) <= (iVar4)))
            {
                KEGCPGBKMAD = true;
                if (!FCFJANJDLCN)
                {
                    pUVar9 = UI_Battle.Instance;
                    pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, true);
                    this.FCFJANJDLCN = true;
                }
            }
        }
        pGVar10 = GameInfo.Instance;
        GStack_158 = pGVar10.CurrentStage;
        bVar2 = false;
        if ((GStack_158.mRageModeDefaultType) != EDEFAULT_RAGE_MODE_TYPE.ALL)
        {
            // heads up: unrolling the gotos was really hard in this function.
            // it's very likely it will break in some unexpected way.
            if ((GStack_158.mRageModeDefaultType) == EDEFAULT_RAGE_MODE_TYPE.FRIEND)
            {
                bVar1 = this.LOHAAKJEKDK;
                GVar5 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, bVar1);
                bVar2 = GVar5 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND);
            }
            if ((GStack_158.mRageModeDefaultType) == EDEFAULT_RAGE_MODE_TYPE.FOE)
            {
                bVar1 = this.LOHAAKJEKDK;
                GVar5 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, bVar1);
                bVar2 = GVar5 == (GameDefine.EFRIEND_FOE_TYPE.FOE);
            }
            if (!bVar2)
            {
                if (((this.KEGCPGBKMAD) == (false)) && 1 < GetMemberCount(true, true))
                {
                    iVar4 = GetMemberCount(true, true);
                    pTVar12 = TableManager.Instance;
                    bVar3 = pTVar12.IsBlockedFunctionControl("201_7_2");
                    if (bVar3)
                    {
                        iVar6 = this.GetMemberCount(false, true);
                        if ((iVar6) != (1))
                        {
                            this.FCFJANJDLCN = false;
                            pUVar9 = UI_Battle.Instance;
                            pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, false);
                            iVar4 = this.GetMemberCount(false, false);
                            if ((0) < (iVar4))
                            {
                                iVar6 = 0;
                                do
                                {
                                    pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                    pBVar14.SetDidMoveForMultiActionModeInCurrentTurn(false, true);
                                    pBVar14.SetDidUseSkillForMultiActionModeInCurrentTurn(false, true);
                                    iVar6 = (iVar6) + (1);
                                    iVar4 = this.GetMemberCount(false, false);
                                } while ((iVar6) < (iVar4));
                            }
                            this.ResetActionPoint();
                            this.OGHFENEDLJG.Clear();
                            this.HMJJCCNAMAO = false;
                            this.SetTutorialDidActionPawnUIDList();
                            iVar4 = this.GetMemberCount(false, false);
                            if ((0) < (iVar4))
                            {
                                iVar6 = 0;
                                do
                                {
                                    pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                    LAGADCPBHJG = pBVar14.GetUID();
                                    bVar2 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                                    pBVar14.SetVisibleEffect_Selectable(true);
                                    if (bVar2)
                                    {
                                        pBVar14.NotifyEnableTurn(true);
                                    }
                                    else
                                    {
                                        pBVar14.ResetDimmed();
                                        pBVar14.NotifyEnableTurn(false);
                                    }
                                    iVar6 = (iVar6) + (1);
                                } while ((iVar4) != (iVar6));
                            }
                            this.OLLHKJLKODJ.EnableTurn();
                            return;
                        }
                        if ((this.FCFJANJDLCN) == (false))
                        {
                            pUVar9 = UI_Battle.Instance;
                            pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, true);
                        }
                    }
                    else
                    {
                        pGVar10 = GameInfo.Instance;
                        GVar7 = pGVar10.GetStageType();
                        iVar6 = this.GetMemberCount(false, true);
                        if (GVar7 != ESTAGE_TYPE.REALTIME_PVP_STAGE)
                        {
                            if ((iVar6) != (1))
                            {
                                this.FCFJANJDLCN = false;
                                pUVar9 = UI_Battle.Instance;
                                pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, false);
                                iVar4 = this.GetMemberCount(false, false);
                                if ((0) < (iVar4))
                                {
                                    iVar6 = 0;
                                    do
                                    {
                                        pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                        pBVar14.SetDidMoveForMultiActionModeInCurrentTurn(false, true);
                                        pBVar14.SetDidUseSkillForMultiActionModeInCurrentTurn(false, true);
                                        iVar6 = (iVar6) + (1);
                                        iVar4 = this.GetMemberCount(false, false);
                                    } while ((iVar6) < (iVar4));
                                }
                                this.ResetActionPoint();
                                this.OGHFENEDLJG.Clear();
                                this.HMJJCCNAMAO = false;
                                this.SetTutorialDidActionPawnUIDList();
                                iVar4 = this.GetMemberCount(false, false);
                                if ((0) < (iVar4))
                                {
                                    iVar6 = 0;
                                    do
                                    {
                                        pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                        LAGADCPBHJG = pBVar14.GetUID();
                                        bVar2 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                                        pBVar14.SetVisibleEffect_Selectable(true);
                                        if (bVar2)
                                        {
                                            pBVar14.NotifyEnableTurn(true);
                                        }
                                        else
                                        {
                                            pBVar14.ResetDimmed();
                                            pBVar14.NotifyEnableTurn(false);
                                        }
                                        iVar6 = (iVar6) + (1);
                                    } while ((iVar4) != (iVar6));
                                }
                                this.OLLHKJLKODJ.EnableTurn();
                                return;
                            }
                            if ((this.FCFJANJDLCN) == (false))
                            {
                                pUVar9 = UI_Battle.Instance;
                                pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, true);
                            }
                            goto LAB_019fe260_drop;
                        }
                        if ((iVar6) != (1))
                        {
                            pAVar13 = BattlePartyManager.Instance;
                            iVar4 = pAVar13.PEHHOGGPEND.GetMemberCount(false, true);
                            if ((iVar4) == (1))
                            {
                                if (((this.FCFJANJDLCN) == (false)) && GetMemberCount(false, true) == 1)
                                {
                                    iVar4 = GetMemberCount(false, true);
                                    pUVar9 = UI_Battle.Instance;
                                    pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, true);
                                    goto LAB_019fe260_drop;
                                }
                            }
                            else
                            {
                                this.FCFJANJDLCN = false;
                                pUVar9 = UI_Battle.Instance;
                                pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, false);
                                iVar4 = this.GetMemberCount(false, false);
                                if ((0) < (iVar4))
                                {
                                    iVar6 = 0;
                                    do
                                    {
                                        pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                        pBVar14.SetDidMoveForMultiActionModeInCurrentTurn(false, true);
                                        pBVar14.SetDidUseSkillForMultiActionModeInCurrentTurn(false, true);
                                        iVar6 = (iVar6) + (1);
                                        iVar4 = this.GetMemberCount(false, false);
                                    } while ((iVar6) < (iVar4));
                                }
                                this.ResetActionPoint();
                                this.OGHFENEDLJG.Clear();
                                this.HMJJCCNAMAO = false;
                                this.SetTutorialDidActionPawnUIDList();
                                iVar4 = this.GetMemberCount(false, false);
                                if ((0) < (iVar4))
                                {
                                    iVar6 = 0;
                                    do
                                    {
                                        pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                        LAGADCPBHJG = pBVar14.GetUID();
                                        bVar2 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                                        pBVar14.SetVisibleEffect_Selectable(true);
                                        if (bVar2)
                                        {
                                            pBVar14.NotifyEnableTurn(true);
                                        }
                                        else
                                        {
                                            pBVar14.ResetDimmed();
                                            pBVar14.NotifyEnableTurn(false);
                                        }
                                        iVar6 = (iVar6) + (1);
                                    } while ((iVar4) != (iVar6));
                                }
                                this.OLLHKJLKODJ.EnableTurn();
                                return;
                            }
                        }
                        if (((this.FCFJANJDLCN) == (false)) && GetMemberCount(false, true) == 1)
                        {
                            iVar4 = GetMemberCount(false, true);
                            pUVar9 = UI_Battle.Instance;
                            pUVar9.ShowMultiActionMode(this.LOHAAKJEKDK, true);
                        }
                    }
                LAB_019fe260_drop:
                    this.FCFJANJDLCN = true;
                    pGVar10 = GameInfo.Instance;
                    GStack_158 = pGVar10.CurrentStage;
                    if ((((GStack_158.mBattle_mode) != ESTAGE_BATTLE_TYPE.RAGE_MODE) && ((this.NLHDENBIAKF) == (false))))
                    {
                        NLHDENBIAKF = true;
                        if (LOHAAKJEKDK == EPARTY_TYPE.USER)
                        {
                            pBVar11 = BattleRule.Instance;
                            pTVar12 = TableManager.Instance;
                            GVar17 = pTVar12.GetGameInfo(0x927e7, 0);
                            pBVar11.ReduceCurrentRoundLimitTurnCount(GVar17.mValue01);
                            pUVar9 = UI_Battle.Instance;
                            pUVar9.SetTrun();
                            iVar4 = this.GetMemberCount(false, false);
                            if ((0) < (iVar4))
                            {
                                iVar6 = 0;
                                do
                                {
                                    pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                    pBVar14.SetDidMoveForMultiActionModeInCurrentTurn(false, true);
                                    pBVar14.SetDidUseSkillForMultiActionModeInCurrentTurn(false, true);
                                    iVar6 = (iVar6) + (1);
                                    iVar4 = this.GetMemberCount(false, false);
                                } while ((iVar6) < (iVar4));
                            }
                            this.ResetActionPoint();
                            this.OGHFENEDLJG.Clear();
                            this.HMJJCCNAMAO = false;
                            this.SetTutorialDidActionPawnUIDList();
                            iVar4 = this.GetMemberCount(false, false);
                            if ((0) < (iVar4))
                            {
                                iVar6 = 0;
                                do
                                {
                                    pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                                    LAGADCPBHJG = pBVar14.GetUID();
                                    bVar2 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                                    pBVar14.SetVisibleEffect_Selectable(true);
                                    if (bVar2)
                                    {
                                        pBVar14.NotifyEnableTurn(true);
                                    }
                                    else
                                    {
                                        pBVar14.ResetDimmed();
                                        pBVar14.NotifyEnableTurn(false);
                                    }
                                    iVar6 = (iVar6) + (1);
                                } while ((iVar4) != (iVar6));
                            }
                            this.OLLHKJLKODJ.EnableTurn();
                            return;
                        }
                    }
                }
            }
            if (!(bVar2))
            {
                iVar4 = this.GetMemberCount(false, false);
                if ((0) < (iVar4))
                {
                    iVar6 = 0;
                    do
                    {
                        pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                        pBVar14.SetDidMoveForMultiActionModeInCurrentTurn(false, true);
                        pBVar14.SetDidUseSkillForMultiActionModeInCurrentTurn(false, true);
                        iVar6 = (iVar6) + (1);
                        iVar4 = this.GetMemberCount(false, false);
                    } while ((iVar6) < (iVar4));
                }
                this.ResetActionPoint();
                this.OGHFENEDLJG.Clear();
                this.HMJJCCNAMAO = false;
                this.SetTutorialDidActionPawnUIDList();
                iVar4 = this.GetMemberCount(false, false);
                if ((0) < (iVar4))
                {
                    iVar6 = 0;
                    do
                    {
                        pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                        LAGADCPBHJG = pBVar14.GetUID();
                        bVar2 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                        pBVar14.SetVisibleEffect_Selectable(true);
                        if (bVar2)
                        {
                            pBVar14.NotifyEnableTurn(true);
                        }
                        else
                        {
                            pBVar14.ResetDimmed();
                            pBVar14.NotifyEnableTurn(false);
                        }
                        iVar6 = (iVar6) + (1);
                    } while ((iVar4) != (iVar6));
                }
                this.OLLHKJLKODJ.EnableTurn();
                return;
            }
        }
        this.FCFJANJDLCN = true;
        iVar4 = this.GetMemberCount(false, false);
        if ((0) < (iVar4))
        {
            iVar6 = 0;
            do
            {
                pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                pBVar14.SetDidMoveForMultiActionModeInCurrentTurn(false, true);
                pBVar14.SetDidUseSkillForMultiActionModeInCurrentTurn(false, true);
                iVar6 = (iVar6) + (1);
                iVar4 = this.GetMemberCount(false, false);
            } while ((iVar6) < (iVar4));
        }
        this.ResetActionPoint();
        this.OGHFENEDLJG.Clear();
        this.HMJJCCNAMAO = false;
        this.SetTutorialDidActionPawnUIDList();
        iVar4 = this.GetMemberCount(false, false);
        if ((0) < (iVar4))
        {
            iVar6 = 0;
            do
            {
                pBVar14 = this.GetMemberByIndex(iVar6, false, false);
                LAGADCPBHJG = pBVar14.GetUID();
                bVar2 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                pBVar14.SetVisibleEffect_Selectable(true);
                if (bVar2)
                {
                    pBVar14.NotifyEnableTurn(true);
                }
                else
                {
                    pBVar14.ResetDimmed();
                    pBVar14.NotifyEnableTurn(false);
                }
                iVar6 = (iVar6) + (1);
            } while ((iVar4) != (iVar6));
        }
        this.OLLHKJLKODJ.EnableTurn();
        return;
    }

    public List<int> GetAttackToMyParty_AttackerUIDList_CurrentTurn()
    {
        return this.IEHGODOGFPJ;
    }

    public int GetTotalDamage_Stage()
    {
        return this.NBHFPHBGCBC;
    }

    public GameDefine.ETURN_START_TYPE GetTurnStartTypeEnum()
    {
        return this.LJBJLCNOLLK;
    }

    public bool GotoState_StartCoopAttack(int GAOMHIDIAED, int JAGFKANNONE)
    {
        EPARTY_TYPE bVar1;
        int iVar3;
        BattlePartyManager pBVar4;
        BattlePawn this_00;
        BattleRule pBVar5;
        BattlePawn this_01;
        UI_Battle this_02;
        UPResourceManager this_03;
        IEnumerator routine;
        int index;

        if ((0) < (JAGFKANNONE))
        {
            iVar3 = this.PDPINFFHALN.Count;
            if ((0) < (iVar3))
            {
                pBVar4 = BattlePartyManager.Instance;
                this_00 = pBVar4.GetPawnByUID(GAOMHIDIAED, false);
                pBVar5 = BattleRule.Instance;
                pBVar5.AddCoopAttacker(this.PDPINFFHALN);
                index = 0;
                while (true)
                {
                    iVar3 = this.PDPINFFHALN.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pBVar4 = BattlePartyManager.Instance;
                    iVar3 = this.PDPINFFHALN[index];
                    this_01 = pBVar4.GetPawnByUID(iVar3, false);
                    iVar3 = this.PDPINFFHALN[index];
                    this_00.AddCoopJoinUID_EachTurn(iVar3);
                    this_01.GotoState_StartJoinCoop(JAGFKANNONE);
                    this_02 = UI_Battle.Instance;
                    this_02.ShowCoopAtt(this_01);
                    index = (index) + (1);
                }
                pBVar5 = BattleRule.Instance;
                bVar1 = this.LOHAAKJEKDK;
                iVar3 = this.PDPINFFHALN.Count;
                pBVar5.CheckPromote_Type5(bVar1, (iVar3) + (1));
                if ((this.LOHAAKJEKDK) == EPARTY_TYPE.USER)
                {
                    iVar3 = this.PDPINFFHALN.Count;
                    if (((1) < (iVar3)) && Flag.IsOpenning)
                    {
                        Achievement.Clear(0xf);
                    }
                }
                this_03 = UPResourceManager.Instance;
                routine = this.DamageEvent_CoopJoinMembers();
                if ((this_03) != (null))
                {
                    this_03.StartCoroutine(routine);
                    return true;
                }
            }
        }
        return false;
    }

    public bool IsActionGaugeFull()
    {
        return false;
    }

    public void ResetCoopInfo()
    {
        this.PDPINFFHALN.Clear();
        return;
    }

    public void SetEnableCheckIdle(bool HBNJHJGDBHA)
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;
        float fVar2;

        if ((this.LOHAAKJEKDK) != EPARTY_TYPE.USER)
        {
            if (HBNJHJGDBHA)
            {
                this.OGDMHOCDAPG = true;
                this.HCHPDHCCKBN = false;
                fVar2 = Time.time;
                this.HOKJFJGNJHI = fVar2;
            }
            else
            {
                this.OGDMHOCDAPG = false;
                index = 0;
                while (true)
                {
                    iVar1 = this.LGABNHJKCEG.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    this_00 = BattlePartyManager.Instance;
                    iVar1 = this.LGABNHJKCEG[index];
                    this_01 = this_00.GetPawnByUID(iVar1, false);
                    this_01.NotifyEndIdle();
                    index = (index) + (1);
                }
            }
        }
        return;
    }

    public void ChangeControlType(BattleController.EControlType EODEHPPLFGM)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar2;
        GameInfo this_00;
        RealTimePvPManager this_01;

        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        if (GVar1 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_01 = RealTimePvPManager.Instance;
            RVar2 = this_01.GetRealTimePvpState();
            if ((RVar2) != (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
            {
                return;
            }
        }
        this.OLLHKJLKODJ.ChangeControlType(EODEHPPLFGM);
        return;
    }

    public void DisableTurn()
    {
        bool CDBJFFEAKLG;
        int iVar1;
        int LAGADCPBHJG;
        BattlePartyManager pBVar2;
        BattlePawn this_00;
        int iVar4;

        this.DJNAHDGNPGK = 0;
        pBVar2 = BattlePartyManager.Instance;
        pBVar2.HideAllAttackGuide(0);
        pBVar2 = BattlePartyManager.Instance;
        pBVar2.HideAllShareDamageLine();
        this.PDPINFFHALN.Clear();
        this.GOPPHBPBLCK.Clear();
        iVar1 = this.GetMemberCount(true, false);
        if ((0) < (iVar1))
        {
            iVar4 = 0;
            do
            {
                this_00 = this.GetMemberByIndex(iVar4, true, false);
                this_00.SetVisibleEffect_Selectable(false);
                LAGADCPBHJG = this_00.GetUID();
                CDBJFFEAKLG = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG);
                this_00.NotifyDisableTurn(CDBJFFEAKLG);
                iVar4 = (iVar4) + (1);
            } while ((iVar1) != (iVar4));
        }
        this.EGCLGMGOJHH = 0;
        this.OLLHKJLKODJ.DisableTurn();
        this.OGHFENEDLJG.Clear();
        this.HMJJCCNAMAO = false;
        this.SetTutorialDidActionPawnUIDList();
        this.LGMJPBGNDOB = false;
        iVar4 = (this.KFIHJBINFON) + (-(1));
        if (((0) < (this.KFIHJBINFON)))
        {
            KFIHJBINFON = iVar4;
            if (iVar4 < 1)
            {
                this.RollbackActionPoint_Default(false, true);
                return;
            }
        }
        return;
    }

    public bool IsMemberAllDead(bool FKOICDLLEKK)
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        int iVar5;

        if (FKOICDLLEKK)
        {
            iVar2 = this.DGMCDKPANPE.Count;
            if ((0) < (iVar2))
            {
                iVar5 = 0;
                do
                {
                    iVar2 = this.DGMCDKPANPE.Count;
                    if ((iVar2) <= (iVar5))
                    {
                        return true;
                    }
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.DGMCDKPANPE[iVar5];
                    pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                    bVar1 = pBVar4.IsDead();
                    iVar5 = (iVar5) + (1);
                } while (bVar1);
            }
        }
        else
        {
            iVar2 = this.LGABNHJKCEG.Count;
            if ((0) < (iVar2))
            {
                iVar5 = 0;
                do
                {
                    iVar2 = this.LGABNHJKCEG.Count;
                    if ((iVar2) <= (iVar5))
                    {
                        return true;
                    }
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.LGABNHJKCEG[iVar5];
                    pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                    bVar1 = pBVar4.IsDead();
                    iVar5 = (iVar5) + (1);
                } while (bVar1);
            }
        }
        return false;
    }

    public void SetTutorialDidActionPawnUIDList()
    {
        int iVar1;
        BattleRule this_00;
        List<int> this_01;
        int index;
        List<int> this_02;

        if ((this.LOHAAKJEKDK) == EPARTY_TYPE.USER)
        {
            this_00 = BattleRule.Instance;
            this_01 = this_00.GetTutorialUserPartyDidActionPawnUIDList();
            index = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                this_02 = this.OGHFENEDLJG;
                iVar1 = this_01[index];
                this_02.Add(iVar1);
                index = (index) + (1);
            }
        }
        return;
    }

    public int GetSpendActionPoint_OneTurn()
    {
        return this.DJNAHDGNPGK;
    }

    public bool IsMultiActionMode_BattleTypeRage()
    {
        return this.KEGCPGBKMAD;
    }

    public void RollbackActionPoint_Default(bool OGHONBHIFCG, bool OHNONJFECOF)
    {
        int LILCPCEJMAP;
        TableManager this_00;
        GameInfo this_01;
        Stage this_02;
        UI_Battle this_03;
        StageStr GStack_258;
        RoundTableStr GStack_160;
        StageStr GStack_138;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_138 = this_01.CurrentStage;
        this_02 = Stage.Instance;
        LILCPCEJMAP = this_02.CurrentRoundIndex;
        GStack_258 = GStack_138;
        GStack_160 = this_00.GetRoundTable(GStack_258, LILCPCEJMAP);
        if ((this.LOHAAKJEKDK) != (EPARTY_TYPE.ENEMY))
        {
            GStack_160.mOneTurnAP_Enemy = 3;
        }
        if ((this.LOHAAKJEKDK) != (EPARTY_TYPE.USER))
        {
            GStack_160.mOneTurnAP_User = GStack_160.mOneTurnAP_Enemy;
        }
        this.MFPECPMJAEF = GStack_160.mOneTurnAP_User;
        if (OGHONBHIFCG)
        {
            this.DEFDPFEDBGL = GStack_160.mOneTurnAP_User;
        }
        if (OHNONJFECOF)
        {
            this_03 = UI_Battle.Instance;
            this_03.SetAp(this.LOHAAKJEKDK, this.DEFDPFEDBGL, false);
        }
        return;
    }

    public IEnumerator DamageEvent_CoopJoinMembers()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn x;
        WaitForSeconds pWVar3;
        int index;
        List<int> this_01;
        BattleParty pBVar4;

        while (true)
        {
            pBVar4 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01 = pBVar4.PDPINFFHALN;
                if ((this_01) != (null))
                {
                    index = 0;
                    while (true)
                    {
                        iVar2 = this_01.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        this_00 = BattlePartyManager.Instance;
                        iVar2 = pBVar4.PDPINFFHALN[index];
                        x = this_00.GetPawnByUID(iVar2, false);
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            x.OnReceiveAnimEvent("damage");
                        }
                        this_01 = pBVar4.PDPINFFHALN;
                        index = (index) + (1);
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pBVar4) != (null))
                {
                    pWVar3 = pBVar4.KGEOFMGCKGM;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void DisActiveControllerForGameEnd()
    {
        this.OLLHKJLKODJ.SetDisActiveAllInput();
        return;
    }

    public void ResetClickForClickSystemMenu()
    {
        if ((this.OLLHKJLKODJ.HFHOBOHMKPC) == BattleController.EControlType.PLAYER)
        {
            this.HideNotUserPawnInfo();
            return;
        }
        return;
    }

    public EffectData GetSelectMark(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;
        BattlePawn this_00;
        EffectData ppEVar3;
        int index;

        index = 0;
        do
        {
            iVar2 = this.LGABNHJKCEG.Count;
            if ((iVar2) <= (index))
            {
                ppEVar3 = this.OBMIMKKGFKO;
                return ppEVar3;
            }
            iVar2 = this.LGABNHJKCEG[index];
            if ((iVar2) == (LAGADCPBHJG))
            {
                this_00 = this.GetMemberByIndex(index, true, false);
                bVar1 = this_00.GetIsBoss();
                if (bVar1)
                {
                    ppEVar3 = this.MCNEOIBBMAK;
                    return ppEVar3;
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public bool SelectPawn(int LAGADCPBHJG)
    {
        bool bVar1;
        int LAGADCPBHJG_00;
        BattlePartyManager pBVar2;
        BattlePawn pBVar3;
        UI_Battle this_00;
        GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE HCNOMMIKGGP;

        if ((this.EGCLGMGOJHH) == (LAGADCPBHJG))
        {
            return false;
        }
        bVar1 = this.OGHFENEDLJG.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            HCNOMMIKGGP = GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.NONE;
            this.SetSelectButtonControlType(HCNOMMIKGGP);
            if ((0) < (this.EGCLGMGOJHH))
            {
                pBVar2 = BattlePartyManager.Instance;
                pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
                pBVar3.SetSelect(false);
                if ((LAGADCPBHJG) < (1))
                {
                    this.EGCLGMGOJHH = LAGADCPBHJG;
                    return true;
                }
                LAGADCPBHJG_00 = pBVar3.GetUID();
                bVar1 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG_00);
                if (!(bVar1))
                {
                    pBVar3.SetVisibleEffect_Selectable(true);
                }
                this.EGCLGMGOJHH = LAGADCPBHJG;
                this_00 = UI_Battle.Instance;
                this_00.ShowCharInfo(this.EGCLGMGOJHH);
                pBVar2 = BattlePartyManager.Instance;
                pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
                bVar1 = this.OGHFENEDLJG.Contains(this.EGCLGMGOJHH);
                if ((pBVar3) != (null))
                {
                    if (bVar1)
                    {
                        pBVar3.SetSelectDidActionPawn();
                        return true;
                    }
                    pBVar3.SetSelect(true);
                    return true;
                }
                return false;
            }
        }
        else if (0 < this.EGCLGMGOJHH)
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
            bVar1 = pBVar3.GetDidMoveForMultiActionModeInCurrentTurn();
            if (!(bVar1))
            {
                HCNOMMIKGGP = GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.MOVE;
                this.SetSelectButtonControlType(HCNOMMIKGGP);
                if ((0) < (this.EGCLGMGOJHH))
                {
                    pBVar2 = BattlePartyManager.Instance;
                    pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
                    pBVar3.SetSelect(false);
                    if ((LAGADCPBHJG) < (1))
                    {
                        this.EGCLGMGOJHH = LAGADCPBHJG;
                        return true;
                    }
                    LAGADCPBHJG_00 = pBVar3.GetUID();
                    bVar1 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG_00);
                    if (!(bVar1))
                    {
                        pBVar3.SetVisibleEffect_Selectable(true);
                    }
                    this.EGCLGMGOJHH = LAGADCPBHJG;
                    this_00 = UI_Battle.Instance;
                    this_00.ShowCharInfo(this.EGCLGMGOJHH);
                    pBVar2 = BattlePartyManager.Instance;
                    pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
                    bVar1 = this.OGHFENEDLJG.Contains(this.EGCLGMGOJHH);
                    if ((pBVar3) != (null))
                    {
                        if (bVar1)
                        {
                            pBVar3.SetSelectDidActionPawn();
                            return true;
                        }
                        pBVar3.SetSelect(true);
                        return true;
                    }
                    return false;
                }
            }
            else
            {
                if ((0) < (this.EGCLGMGOJHH))
                {
                    pBVar2 = BattlePartyManager.Instance;
                    pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
                    pBVar3.SetSelect(false);
                    if ((LAGADCPBHJG) < (1))
                    {
                        this.EGCLGMGOJHH = LAGADCPBHJG;
                        return true;
                    }
                    LAGADCPBHJG_00 = pBVar3.GetUID();
                    bVar1 = this.IsContains_DidActionPawnUIDList(LAGADCPBHJG_00);
                    if (!(bVar1))
                    {
                        pBVar3.SetVisibleEffect_Selectable(true);
                    }
                    this.EGCLGMGOJHH = LAGADCPBHJG;
                    this_00 = UI_Battle.Instance;
                    this_00.ShowCharInfo(this.EGCLGMGOJHH);
                    pBVar2 = BattlePartyManager.Instance;
                    pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
                    bVar1 = this.OGHFENEDLJG.Contains(this.EGCLGMGOJHH);
                    if ((pBVar3) != (null))
                    {
                        if (bVar1)
                        {
                            pBVar3.SetSelectDidActionPawn();
                            return true;
                        }
                        pBVar3.SetSelect(true);
                        return true;
                    }
                    return false;
                }
            }
        }
        this.EGCLGMGOJHH = LAGADCPBHJG;
        if ((LAGADCPBHJG) < (1))
        {
            return true;
        }
        this_00 = UI_Battle.Instance;
        this_00.ShowCharInfo(this.EGCLGMGOJHH);
        pBVar2 = BattlePartyManager.Instance;
        pBVar3 = pBVar2.GetPawnByUID(this.EGCLGMGOJHH, false);
        bVar1 = this.OGHFENEDLJG.Contains(this.EGCLGMGOJHH);
        if ((pBVar3) != (null))
        {
            if (bVar1)
            {
                pBVar3.SetSelectDidActionPawn();
                return true;
            }
            pBVar3.SetSelect(true);
            return true;
        }
        return false;
    }

    public bool IsCoopAvailableForTutorial(int GAOMHIDIAED, int KKAIGNGFNCN)
    {
        GameDefine.ESKILL_RANGE_TYPE GVar1;
        ESKILL_TARGET_TYPE uVar2;
        bool bVar3;
        GameDefine.EDIRECTION GVar4;
        EPARTY_TYPE GVar5;
        int iVar6;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar7;
        ECHARACTER_TYPE GVar8;
        BattlePartyManager this_00;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        BattlePawn this_03;
        BattlePartyManager pAVar9;
        TableManager this_04;
        List<int> this_05;
        BattlePawn this_06;
        List<BattlePawn> this_07;
        GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO;
        int index;
        int IDMNGAEOCBB;
        Vector2 VVar11;
        Vector2 KOMIJCMCGKM;
        BattlePawnSkillStr local_118;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(GAOMHIDIAED, false);
        local_118 = this_01.GetNormalSkill(KKAIGNGFNCN, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        uVar2 = local_118.mTargetTypeEnum;
        GVar1 = local_118.mRangeTypeEnum;
        VVar11 = this_01.GetStandTile();
        GVar4 = this_01.GetCurrentDirection();
        GVar5 = this_01.GetPartyType();
        iVar6 = this_01.GetAttackRangeTableID();
        this_02 = BattleUtility.GetTargetListInRange(VVar11, GVar4, GVar5, iVar6, false, GVar1, uVar2);
        iVar6 = this_02.Count;
        if ((iVar6) < (1))
        {
            bVar3 = false;
        }
        else
        {
            index = 0;
            do
            {
                iVar6 = this_02.Count;
                if ((iVar6) <= (index))
                {
                    return false;
                }
                this_03 = this_02[index];
                bVar3 = this_01 == this_03;
                if (bVar3)
                {
                    return false;
                }
                GVar5 = this_01.GetPartyType();
                OICJEJNOPHB = this_03.GetPartyType();
                GVar7 = BattleUtility.IsFriendOrFoe(GVar5, OICJEJNOPHB);
                if (GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    return false;
                }
                bVar3 = this_01 == null;
                if (bVar3)
                {
                    return false;
                }
                bVar3 = this_03 == null;
                if (bVar3)
                {
                    return false;
                }
                pAVar9 = BattlePartyManager.Instance;
                if (pAVar9.MGCMPNNPOAP != (this.FAAMEPPGLAJ))
                {
                    return false;
                }
                GVar8 = this_01.GetCharacterTypeEnum();
                if (GVar8 != (GameDefine.ECHARACTER_TYPE.CHARACTER))
                {
                    return false;
                }
                bVar3 = this_01.IsCanUseSkill(false, false);
                if (!(bVar3))
                {
                    return false;
                }
                bVar3 = this_01.IsActiveWaitingCoolSkill();
                if (bVar3)
                {
                    return false;
                }
                bVar3 = this_01.IsActive_CoopWaitingCoolSkill();
                if (bVar3)
                {
                    return false;
                }
                this_04 = TableManager.Instance;
                var local_118_1 = this_04.GetSkillTableLevelData(local_118.mTableID, local_118.mLevel);
                if ((local_118_1.mSkillTypeEnum) != ESKILL_TYPE.DAMAGE)
                {
                    return false;
                }
                this_05 = new();
                iVar6 = this.GetMemberCount(false, false);
                if ((0) < (iVar6))
                {
                    IDMNGAEOCBB = 0;
                    do
                    {
                        this_06 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                        iVar6 = this_06.GetUID();
                        if ((iVar6) != (GAOMHIDIAED))
                        {
                            bVar3 = this_06.IsCanUseSkill(false, false);
                            if (bVar3)
                            {
                                bVar3 = this_06.IsActiveWaitingCoolSkill();
                                if (!(bVar3))
                                {
                                    bVar3 = this_06.IsActive_CoopWaitingCoolSkill();
                                    if (!(bVar3))
                                    {
                                        GVar8 = this_06.GetCharacterTypeEnum();
                                        if (GVar8 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                                        {
                                            local_118 = this_06.GetCoopAttackSkill();
                                            GVar1 = local_118.mRangeTypeEnum;
                                            DFJNGGIOHHO = local_118.mTargetTypeEnum;
                                            VVar11 = this_06.GetStandTile();
                                            GVar4 = this_06.GetCurrentDirection();
                                            GVar5 = this_06.GetPartyType();
                                            iVar6 = this_06.GetAttackRangeTableID();
                                            KOMIJCMCGKM.x = VVar11.x;
                                            KOMIJCMCGKM.y = VVar11.y;
                                            this_07 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM, GVar4, GVar5, iVar6, false, GVar1, DFJNGGIOHHO);
                                            bVar3 = this_07.Contains(this_03);
                                            if (bVar3)
                                            {
                                                iVar6 = this_06.GetUID();
                                                this_05.Add(iVar6);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                        iVar6 = this.GetMemberCount(false, false);
                    } while ((IDMNGAEOCBB) < (iVar6));
                }
                iVar6 = this_05.Count;
                index = (index) + (1);
            } while ((iVar6) < (1));
            bVar3 = true;
        }
        return bVar3;
    }

    public void SetCoopInfo(int GAOMHIDIAED, int KKAIGNGFNCN, int JAGFKANNONE)
    {
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        bool bVar2;
        EPARTY_TYPE GVar3;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        ECHARACTER_TYPE GVar5;
        int iVar6;
        GameDefine.EDIRECTION KDKICOPMFKN;
        BattlePartyManager pBVar7;
        BattlePawn pBVar8;
        BattlePawn this_00;
        BattlePartyManager pAVar9;
        TableManager pTVar10;
        List<BattlePawn> this_01;
        GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO;
        int IDMNGAEOCBB;
        List<int> this_02;
        Vector2 VVar12;
        SkillTableLevelDataStr GStack_208;
        SkillTableStr GStack_180;
        BattlePawnSkillStr local_118;

        pBVar7 = BattlePartyManager.Instance;
        pBVar8 = pBVar7.GetPawnByUID(GAOMHIDIAED, false);
        pBVar7 = BattlePartyManager.Instance;
        this_00 = pBVar7.GetPawnByUID(JAGFKANNONE, false);
        if ((GAOMHIDIAED) != (JAGFKANNONE))
        {
            GVar3 = pBVar8.GetPartyType();
            OICJEJNOPHB = this_00.GetPartyType();
            GVar4 = BattleUtility.IsFriendOrFoe(GVar3, OICJEJNOPHB);
            if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                bVar2 = pBVar8 == null;
                if (!(bVar2))
                {
                    bVar2 = this_00 == null;
                    if (!(bVar2))
                    {
                        pAVar9 = BattlePartyManager.Instance;
                        if ((pAVar9.MGCMPNNPOAP) == (this.FAAMEPPGLAJ))
                        {
                            GVar5 = pBVar8.GetCharacterTypeEnum();
                            if (GVar5 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                            {
                                bVar2 = pBVar8.IsCanUseSkill(false, false);
                                if (bVar2)
                                {
                                    if ((this.OLLHKJLKODJ.DPCAGCLAIDP) == EBATTLE_CONTROLLER_SELECT_TYPE.SKILL)
                                    {
                                        bVar2 = pBVar8.IsActiveWaitingCoolSkill();
                                        if (!(bVar2))
                                        {
                                            bVar2 = pBVar8.IsActive_CoopWaitingCoolSkill();
                                            if (!(bVar2))
                                            {
                                                bVar2 = pBVar8.IsDoingReActSkill();
                                                if (!(bVar2))
                                                {
                                                    local_118 = pBVar8.GetNormalSkill(KKAIGNGFNCN, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                                    uVar1 = local_118.mTargetTypeEnum;
                                                    pTVar10 = TableManager.Instance;
                                                    GStack_180 = pTVar10.GetSkillTable(local_118.mTableID);
                                                    pTVar10 = TableManager.Instance;
                                                    GStack_208 = pTVar10.GetSkillTableLevelData(local_118.mTableID, local_118.mLevel);
                                                    if ((GStack_208.mSkillTypeEnum) == ESKILL_TYPE.DAMAGE)
                                                    {
                                                        this.PDPINFFHALN.Clear();
                                                        iVar6 = GetMemberCount(false, false);
                                                        if (((uVar1) != ESKILL_TARGET_TYPE.RANDOM_FOE) && 0 < iVar6)
                                                        {
                                                            IDMNGAEOCBB = 0;
                                                            do
                                                            {
                                                                pBVar8 = this.GetMemberByIndex(IDMNGAEOCBB, false, false);
                                                                iVar6 = pBVar8.GetUID();
                                                                if ((iVar6) != (GAOMHIDIAED))
                                                                {
                                                                    bVar2 = pBVar8.IsCanUseSkill(false, false);
                                                                    if (bVar2)
                                                                    {
                                                                        bVar2 = pBVar8.IsActiveWaitingCoolSkill();
                                                                        if (!(bVar2))
                                                                        {
                                                                            bVar2 = pBVar8.IsActive_CoopWaitingCoolSkill();
                                                                            if (!(bVar2))
                                                                            {
                                                                                GVar5 = pBVar8.GetCharacterTypeEnum();
                                                                                if (GVar5 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                                                                                {
                                                                                    bVar2 = pBVar8.IsAppliedSpell_NotCoop();
                                                                                    if (!(bVar2))
                                                                                    {
                                                                                        bVar2 = pBVar8.CheckProvocation(JAGFKANNONE);
                                                                                        if (bVar2)
                                                                                        {
                                                                                            local_118 = pBVar8.GetCoopAttackSkill();
                                                                                            DMAOBFPEHBO = local_118.mRangeTypeEnum;
                                                                                            DFJNGGIOHHO = local_118.mTargetTypeEnum;
                                                                                            VVar12 = pBVar8.GetStandTile();
                                                                                            KDKICOPMFKN = pBVar8.GetCurrentDirection();
                                                                                            GVar3 = pBVar8.GetPartyType();
                                                                                            iVar6 = pBVar8.GetAttackRangeTableID();
                                                                                            this_01 = BattleUtility.GetTargetListInRange(VVar12, KDKICOPMFKN, GVar3, iVar6, false, DMAOBFPEHBO, DFJNGGIOHHO);
                                                                                            bVar2 = this_01.Contains(this_00);
                                                                                            if (((GStack_180.mIsAllPartyMemberCoop) != (false)) || (bVar2))
                                                                                            {
                                                                                                this_02 = this.PDPINFFHALN;
                                                                                                iVar6 = pBVar8.GetUID();
                                                                                                this_02.Add(iVar6);
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                                                iVar6 = this.GetMemberCount(false, false);
                                                            } while ((IDMNGAEOCBB) < (iVar6));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        this.PDPINFFHALN.Clear();
                                                    }
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        if ((this.PDPINFFHALN) != (null))
        {
            this.PDPINFFHALN.Clear();
            return;
        }
    }

    public bool IsNexusDead()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;

        iVar2 = this.DGMCDKPANPE.Count;
        if ((0) < (iVar2))
        {
            index = 0;
            while (true)
            {
                iVar2 = this.DGMCDKPANPE.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_00 = BattlePartyManager.Instance;
                iVar2 = this.DGMCDKPANPE[index];
                this_01 = this_00.GetPawnByUID(iVar2, false);
                bVar1 = this_01.IsNexus();
                if (bVar1)
                {
                    bVar1 = this_01.IsDead();
                    if (bVar1)
                    {
                        return true;
                    }
                }
                index = (index) + (1);
            }
        }
        return false;
    }
}
