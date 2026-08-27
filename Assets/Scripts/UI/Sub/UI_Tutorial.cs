using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Tutorial.Classes;
using static UPSceneManager;

public class UI_Tutorial : BaseSubUI
{
    private Transform LCOAPFFMBFK;
    private GUIDialogue EGNFNKIKKLI;
    private GUIPopupImage NAGFLMFJENJ;
    private GUIInputSet LBMNPGNJJHB;
    private Classes.Pack FNEDCPPCJAL;
    private Classes.Step AMHMOLPLJAG;
    private Coroutine PELFDMHLJOI;
    private UIButton MOOBOCKCODD;
    private bool _GDMFIOLKKOL_k__BackingField;
    private bool _HONPDFGGOOM_k__BackingField;
    private bool _OOGFIOCPJLL_k__BackingField;
    private int _AOKLCGNDJOD_k__BackingField;
    private bool _CNDCNEDGJNG_k__BackingField;
    private Coroutine KGPLHCACAAM;

    public bool IsActive
    {
        get => this._GDMFIOLKKOL_k__BackingField;
        set => this._GDMFIOLKKOL_k__BackingField = value;
    }

    public bool HasTarget
    {
        get
        {
            return AMHMOLPLJAG != null && !string.IsNullOrEmpty(AMHMOLPLJAG.mTargetObjectName);
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        GUIDialogue this_00;
        GUIPopupImage this_01;
        Callback pEVar2;
        GUIInputSet this_02;
        UIButton pUVar3;
        UILabel this_03;
        TableManager this_04;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Dialogue");
        this_00 = new(pTVar1);
        this.EGNFNKIKKLI = this_00;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Explan_Popup");
        this_01 = new(pTVar1);
        this.NAGFLMFJENJ = this_01;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_InputSet");
        pEVar2 = OnClicked_Step;
        this_02 = new(pTVar1, pEVar2);
        this.LBMNPGNJJHB = this_02;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_InputSet/TransformPosition");
        this.LCOAPFFMBFK = pTVar1;
        pTVar1 = this.LOOBBJGDEEF.Find("Panel_Skip/Button_Skip");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        this.MOOBOCKCODD = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Panel_Skip/Button_Skip/Label");
        this_03 = pTVar1.GetComponent<UILabel>();
        this_04 = TableManager.Instance;
        LNENGBAHBKI = this_04.GetDescription("common0065");
        this_03.text = (LNENGBAHBKI);
        GKMEFHBPPKM = this.MOOBOCKCODD.onClick;
        pEVar2 = ClickPrequelSkip;
        EventDelegate.Set(GKMEFHBPPKM, pEVar2);
        this.ShowButtonPrequelSkip(false);
        return;
    }

    public void Run(Pack HHHAAPFAKPI)
    {
        this.FNEDCPPCJAL = HHHAAPFAKPI;
        this._AOKLCGNDJOD_k__BackingField = 0;
        this._GDMFIOLKKOL_k__BackingField = true;
        this._HONPDFGGOOM_k__BackingField = true;
        this._OOGFIOCPJLL_k__BackingField = true;
        this.SetBlock(true);
        return;
    }
    public void Update()
    {
        bool bVar1;
        SceneType UVar2;
        UPSceneManager this_00;
        UI_Tutorial this_01;
        Step this_02;
        UIManager this_03;
        IEnumerator routine;

        this_00 = UPSceneManager.Instance;
        UVar2 = this_00.CurrentSceneType;
        if ((((UVar2) != (UPSceneManager.SceneType.BattleLoading)) && ((this.FNEDCPPCJAL) != (null))) && ((this._GDMFIOLKKOL_k__BackingField) != (false)))
        {
            if ((this.AMHMOLPLJAG) != (null))
            {
                bVar1 = this.AMHMOLPLJAG.IsWait;
                if (!(bVar1))
                {
                    this._OOGFIOCPJLL_k__BackingField = true;
                }
            }
            if ((this._OOGFIOCPJLL_k__BackingField) != (false))
            {
                if ((this.AMHMOLPLJAG) != (null))
                {
                    SoundHelper.Stop(UPSoundManager.Type.Voice);
                    this.AMHMOLPLJAG.ExecutePostActions();
                    this.AMHMOLPLJAG = null;
                }
                this_01 = this;
                this.Init();
                if ((this._CNDCNEDGJNG_k__BackingField) == (false))
                {
                    this_01.SetBlock(true);
                    bVar1 = UPSceneManager.IsExclusive;
                    if (!(bVar1))
                    {
                        this_02 = this.FNEDCPPCJAL.GetAt(this._AOKLCGNDJOD_k__BackingField);
                        if ((this_02) == (null))
                        {
                            LogClass.DebugLog("[Tutorial] Finished!!!", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                            this.Finished();
                        }
                        else
                        {
                            bVar1 = this_02.IsMatchs();
                            if (bVar1)
                            {
                                this_03 = UIManager.Instance;
                                this_03.BeginTutorial();
                                routine = this.DelayCheckToRun(this_02);
                                this.StartCoroutine(routine);
                            }
                        }
                        Flag.IsStepSuccess = (true);
                        return;
                    }
                }
                else
                {
                    this._OOGFIOCPJLL_k__BackingField = false;
                }
            }
        }
        return;
    }

    private IEnumerator DelayCheckToRun(Step BCNHBNINJPN)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        UI_Tutorial __4__this = this;
        Step step = BCNHBNINJPN;
        GameObject JIBJDBLMKPB = null;
        List<GameObject> AJFBDCJLACF = null;
        int EDLAHANBHJC = 0;
        string[] LCAFBPNLPHC = null;

        int iVar1;
        bool bVar3;
        int iVar4;
        GameObject pOVar5;
        GameObject item;
        string pSVar7;
        WaitForSeconds pWVar8;
        UIManager this_04;
        UI_Collection this_01;
        List<GameObject> this_03;
        char[] separator;
        string str1;
        UI_Tutorial this_05;
        string[] pSVar9;
        Step pCVar10;
        Step pCVar11;

        while (true)
        {
            if ((4) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_05 = __4__this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    this_05._OOGFIOCPJLL_k__BackingField = false;
                    pCVar10 = step;
                    this_05.AMHMOLPLJAG = pCVar10;
                    pCVar10.ExecuteEnterActions();
                    this_05._AOKLCGNDJOD_k__BackingField = (this_05._AOKLCGNDJOD_k__BackingField) + (1);
                    iVar4 = UPTutorialManager.SystemDelayValue;
                    if ((iVar4) != (0))
                    {
                        iVar4 = UPTutorialManager.SystemDelayValue;
                        pWVar8 = new((iVar4) * (0.001f));
                        HNDLHAEMIJF = pWVar8;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    break;
                case 1:
                    DKPPOLODFOJ = -(1);
                    break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    pSVar7 = step.mTargetObjectName;
                    iVar4 = pSVar7.CompareTo("search_valkyrja");
                    if ((iVar4) == (0))
                    {
                        this_04 = UIManager.Instance;
                        this_01 = this_04.GetCurrentMainUI() as UI_Collection;
                        bVar3 = this_01 != null;
                        if (bVar3)
                        {
                            pOVar5 = this_01.GetValkyrie();
                            JIBJDBLMKPB = pOVar5;
                        } else
                        {
                            pOVar5 = JIBJDBLMKPB;
                        }
                    }
                    else
                    {
                        pOVar5 = GameObject.Find(step.mTargetObjectName);
                        JIBJDBLMKPB = pOVar5;
                    }
                    bVar3 = pOVar5 != null;
                    pSVar7 = step.mTargetObjectName;
                    str1 = "DelayCheckToRun FocusType Area";
                    if (bVar3)
                    {
                        pSVar7 = string.Concat("DelayCheckToRun step2 : ", pSVar7);
                        LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                        if (this_05 != null)
                        {
                            this_05.Show(this_05.AMHMOLPLJAG, JIBJDBLMKPB, AJFBDCJLACF);
                            UPTutorialManager.SystemDelayValue = 0;
                            yield break;
                        }
                    }
                    pSVar7 = string.Concat(pSVar7, str1);
                    LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    iVar4 = 2;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar4;
                    yield return HNDLHAEMIJF;
                    continue;
                case 3:
                    DKPPOLODFOJ = -(1);
                    pOVar5 = GameObject.Find(step.mTargetObjectName);
                    JIBJDBLMKPB = pOVar5;
                    bVar3 = pOVar5 != null;
                    pSVar7 = step.mTargetObjectName;
                    if (bVar3)
                    {
                        pSVar7 = string.Concat("DelayCheckToRun FocusType Brim : ", pSVar7);
                        LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                        if (this_05 != null)
                        {
                            this_05.Show(this_05.AMHMOLPLJAG, JIBJDBLMKPB, AJFBDCJLACF);
                            UPTutorialManager.SystemDelayValue = 0;
                            yield break;
                        }
                    }
                    pSVar7 = string.Concat(pSVar7, " DelayCheckToRun step3");
                    LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    iVar1 = (EDLAHANBHJC) + (1);
                    EDLAHANBHJC = iVar1;
                    if ((9) < (iVar1))
                    {
                        if (this_05 != null)
                        {
                            this_05.Show(this_05.AMHMOLPLJAG, JIBJDBLMKPB, AJFBDCJLACF);
                            UPTutorialManager.SystemDelayValue = 0;
                            yield break;
                        }
                    }
                    pWVar8 = new(0.1f);
                    HNDLHAEMIJF = pWVar8;
                    iVar4 = 3;
                    DKPPOLODFOJ = iVar4;
                    yield return HNDLHAEMIJF;
                    continue;
                case 4:
                    pSVar9 = LCAFBPNLPHC;
                    DKPPOLODFOJ = -(1);
                    item = GameObject.Find(pSVar9[EDLAHANBHJC]);
                    bVar3 = item != null;
                    pSVar9 = LCAFBPNLPHC;
                    if (bVar3)
                    {
                        pSVar7 = string.Concat("DelayCheckToRun FocusType Tile : ", pSVar9[EDLAHANBHJC]);
                        LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                        AJFBDCJLACF.Add(item);
                    }
                    else
                    {
                        pSVar7 = string.Concat(pSVar9[EDLAHANBHJC], " DelayCheckToRun step4.");
                        LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    }
                    iVar1 = (EDLAHANBHJC) + (1);
                    EDLAHANBHJC = iVar1;
                    pSVar9 = LCAFBPNLPHC;
                    if ((iVar1) < (pSVar9.Length))
                    {
                        pWVar8 = new(0.1f);
                        HNDLHAEMIJF = pWVar8;
                        iVar4 = 4;
                        DKPPOLODFOJ = iVar4;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    LCAFBPNLPHC = null;
                    if (this_05 != null)
                    {
                        this_05.Show(this_05.AMHMOLPLJAG, JIBJDBLMKPB, AJFBDCJLACF);
                        UPTutorialManager.SystemDelayValue = 0;
                        yield break;
                    }
                    break;
            }
            pCVar10 = step;
            JIBJDBLMKPB = null;
            AJFBDCJLACF = null;
            if ((pCVar10.mFocusType) == Tutorial.Enum.UIFocusType.Area)
            {
                bVar3 = string.IsNullOrEmpty(pCVar10.mTargetObjectName);
                if (!(bVar3))
                {
                    pSVar7 = "FocusType Area : ";
                    str1 = step.mTargetObjectName;
                    pSVar7 = string.Concat(pSVar7, str1);
                    LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    iVar4 = 2;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar4;
                    yield return HNDLHAEMIJF;
                    continue;
                }
            }
            else
            {
                pCVar11 = step;
                if ((pCVar10.mFocusType) == Tutorial.Enum.UIFocusType.Brim)
                {
                    bVar3 = string.IsNullOrEmpty(pCVar11.mTargetObjectName);
                    if (!(bVar3))
                    {
                        pSVar7 = string.Concat("FocusType Brim : ", step.mTargetObjectName);
                        LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                        EDLAHANBHJC = 0;
                        pWVar8 = new(0.1f);
                        HNDLHAEMIJF = pWVar8;
                        iVar4 = 3;
                        DKPPOLODFOJ = iVar4;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                }
                else
                {
                    if ((pCVar11.mFocusType) != Tutorial.Enum.UIFocusType.MultiBrim)
                    {
                        if ((step.mFocusType) != Tutorial.Enum.UIFocusType.ObjAtoZBrim)
                        {
                            if ((step.mFocusType) != Tutorial.Enum.UIFocusType.ObjAtoZBrimOverSize)
                            {
                                if (this_05 != null)
                                {
                                    this_05.Show(this_05.AMHMOLPLJAG, JIBJDBLMKPB, AJFBDCJLACF);
                                    UPTutorialManager.SystemDelayValue = 0;
                                    yield break;
                                }
                            }
                        }
                    }
                    this_03 = new();
                    AJFBDCJLACF = this_03;
                    bVar3 = string.IsNullOrEmpty(step.mTargetObjectName);
                    if (!(bVar3))
                    {
                        pSVar7 = step.mTargetObjectName;
                        pSVar7 = Convert.ToString(pSVar7);
                        separator = new char[1];
                        separator[0] = ';';
                        pSVar9 = pSVar7.Split(separator);
                        LCAFBPNLPHC = pSVar9;
                        pSVar7 = string.Concat("FocusType Tile : ", step.mTargetObjectName);
                        LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                        iVar1 = 0;
                        EDLAHANBHJC = 0;
                        pSVar9 = LCAFBPNLPHC;
                        if ((iVar1) < (pSVar9.Length))
                        {
                            pWVar8 = new(0.1f);
                            HNDLHAEMIJF = pWVar8;
                            iVar4 = 4;
                            DKPPOLODFOJ = iVar4;
                            yield return HNDLHAEMIJF;
                            continue;
                        }
                        LCAFBPNLPHC = null;
                    }
                }
            }
            if (this_05 != null)
            {
                this_05.Show(this_05.AMHMOLPLJAG, JIBJDBLMKPB, AJFBDCJLACF);
                UPTutorialManager.SystemDelayValue = 0;
                yield break;
            }
        }

    }

    private void Show(Classes.Step BCNHBNINJPN, GameObject DAPDGJDNJHE = null, List<GameObject> MNGAHALLHNK = null)
    {
        Tutorial.Enum.InputType piVar1;
        Tutorial.Enum.UIFocusType piVar2;
        Tutorial.Enum.InputType JMDCIGGGIBF;
        bool bVar4;
        SceneType UVar5;
        int iVar7;
        UI_Tutorial pUVar8;
        object FJIFEIABLFE;
        object KJBEPNIOLDN;
        int iVar6;
        string pSVar10;
        UPSceneManager pUVar11;
        BattlePartyManager pBVar12;
        Transform pTVar13;
        Transform[] pTVar14;
        BoxCollider pMVar16;
        Camera pCVar17;
        UIManager pUVar18;
        UICamera pUVar20;
        Camera pUVar19;
        char[] separator;
        string[] pSVar21;
        Camera this_01;
        Vector2[] FLHHFGNJAJF;
        Vector2[] IBEJCJOEGFO;
        BoxCollider[] plVar10;
        BoxCollider[] plVar22;
        GameObject pDVar23;
        TableManager this_02;
        Step method_00;
        uint uVar25;
        Vector2 pVVar26;
        int uVar27;
        float pfVar28;
        long lVar29;
        BoxCollider pOVar30;
        BoxCollider ppBVar31;
        GUIInputSet pGVar32;
        float fVar33;
        float fVar34;
        float fVar39;
        float fVar49;
        float uVar15;
        Vector2 VVar50;
        Vector2 VVar51;
        Vector3 VVar52;
        Vector3 VVar53;
        Vector3 VVar54;
        Vector3 value;
        Vector3 a;
        Vector3 a_00;
        Vector3 a_01;
        Vector2 IBEJCJOEGFO_00;
        Vector2 IBEJCJOEGFO_01;
        Vector2 b;
        Vector2 b_00;
        Vector2 VStack_c8;
        Vector2 VStack_c0;
        Vector2 VStack_b8;
        Vector2 VStack_b0;
        Vector2 VStack_a8;

        float uVar36;
        float uVar35;
        float uVar40;

        method_00 = BCNHBNINJPN;
        pUVar8 = this;
        this.Init();
        this._CNDCNEDGJNG_k__BackingField = false;
        this._HONPDFGGOOM_k__BackingField = true;
        pUVar8.SetBlock(false);
        if ((BCNHBNINJPN) == (null))
        {
            LogClass.DebugLog("[Show] tutorial step is null", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
            return;
        }
        piVar1 = BCNHBNINJPN.mInputState;
        FJIFEIABLFE = piVar1.ToString();
        piVar2 = BCNHBNINJPN.mFocusType;
        KJBEPNIOLDN = piVar2.ToString();
        pSVar10 = UtilityClass.StrFormat("[Info] ID({0}), Order({1}), InputType({2}), FocusType({3})", BCNHBNINJPN.mID, BCNHBNINJPN.mOrder, FJIFEIABLFE, KJBEPNIOLDN);
        LogClass.DebugLog(pSVar10, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
        pUVar11 = UPSceneManager.Instance;
        UVar5 = pUVar11.CurrentSceneType;
        if ((UVar5) == (UPSceneManager.SceneType.Battle))
        {
            pBVar12 = BattlePartyManager.Instance;
            bVar4 = (piVar2) != Tutorial.Enum.UIFocusType.Tile;
        }
        else
        {
            pBVar12 = BattlePartyManager.Instance;
            bVar4 = false;
        }
        pBVar12.SetForcePlayerInputOffForTutorial(bVar4);
        bVar4 = BCNHBNINJPN.IsShow_UI;
        if (!(bVar4))
        {
            return;
        }
        VStack_a8 = Vector2.zero;
        VStack_b0 = new(30.0f, 30.0f);
        bVar4 = DAPDGJDNJHE != null;
        if (bVar4)
        {
            VVar52 = Vector3.zero;
            fVar49 = VVar52.y;
            fVar33 = VVar52.x;
            uVar15 = VVar52.z;
            iVar6 = DAPDGJDNJHE.layer;
            pSVar10 = LayerMask.LayerToName(iVar6);
            iVar6 = pSVar10.CompareTo("MapObject");
            pTVar13 = DAPDGJDNJHE.transform;
            if ((iVar6) == (0))
            {
                VVar52 = pTVar13.position;
                pCVar17 = Camera.main;
                VVar52 = pCVar17.WorldToScreenPoint(VVar52);
                pUVar18 = UIManager.Instance;
                pUVar20 = pUVar18.mUiCamera;
                pUVar19 = pUVar20.GetComponent<Camera>();
                VVar52 = pUVar19.ScreenToWorldPoint(VVar52);
                VVar53 = new(VVar52.x, VVar52.y, 0);
                this.LCOAPFFMBFK.position = VVar53;
                VVar52 = this.LCOAPFFMBFK.localPosition;
                VStack_a8 = new(VVar52.x, VVar52.y);
                VStack_b0 = new(50.0f, 50.0f);
            }
            else
            {
                pTVar14 = pTVar13.GetComponentsInParent<Transform>();
                uVar27 = 0;
                VVar54 = new();
                while (true)
                {
                    if ((pTVar14.Length) <= (uVar27))
                    {
                        break;
                    }
                    pTVar13 = pTVar14[uVar27].transform;
                    VVar52 = pTVar13.localPosition;
                    VVar54.y = fVar49;
                    VVar54.x = fVar33;
                    VVar54 += VVar52;
                    fVar49 = VVar54.y;
                    fVar33 = VVar54.x;
                    uVar27 = (uVar27) + (1);
                }
                VStack_a8 = new(fVar33, fVar49);
                pMVar16 = DAPDGJDNJHE.GetComponentInChildren<BoxCollider>();
                bVar4 = pMVar16 != null;
                if (bVar4)
                {
                    VVar52 = pMVar16.size;
                    VVar53 = pMVar16.size;
                    VVar54 = pMVar16.center;
                    VStack_b0 = new(VVar52.x, (VVar53.y) + (VVar54.y));
                    fVar33 = VStack_a8.x;
                    VVar52 = pMVar16.center;
                    fVar49 = VStack_a8.y;
                    VVar53 = pMVar16.center;
                    VStack_a8 = new((fVar33) + (VVar52.x), (fVar49) + (VVar53.y));
                }
                if ((piVar2) != Tutorial.Enum.UIFocusType.Brim)
                {
                    JMDCIGGGIBF = piVar1;
                    bVar4 = SetEventToTutorial(DAPDGJDNJHE, JMDCIGGGIBF, OnClicked_Step);
                    if (!(bVar4))
                    {
                        MonoBehaviour.print("Failed to send event to tutorial. UITriggerEvent or UIButton");
                    }
                }
            }
        }
        this.LBMNPGNJJHB.Show_InputLayer_Click = true;
        this.LBMNPGNJJHB.Show_InputLayer_Motion = false;
        switch (piVar2)
        {
            case Tutorial.Enum.UIFocusType.Area:
                pGVar32 = this.LBMNPGNJJHB;
                fVar33 = VStack_a8.x;
                fVar49 = VStack_a8.y;
                fVar34 = VStack_b0.x;
                fVar39 = VStack_b0.y;
                break;
            case Tutorial.Enum.UIFocusType.Brim:
                bVar4 = DAPDGJDNJHE != null;
                VVar51 = VStack_a8;
                VVar50 = VStack_b0;
                if (bVar4)
                {
                    pGVar32 = this.LBMNPGNJJHB;
                    VStack_c0 = new(25.0f, 25.0f);
                    uVar35 = VVar50.x;
                    VVar50 += VStack_c0;
                    IBEJCJOEGFO_01.x = uVar35;
                    IBEJCJOEGFO_01.y = VStack_b0.y;
                    pGVar32.ShowBrim(VVar51, IBEJCJOEGFO_01);
                }
                pGVar32 = this.LBMNPGNJJHB;
                bVar4 = true;
                pGVar32.Show_InputLayer_Click = bVar4;
                goto LAB_01afbc80;
            case Tutorial.Enum.UIFocusType.Tile:
                pUVar11 = UPSceneManager.Instance;
                UVar5 = pUVar11.CurrentSceneType;
                if ((UVar5) != (UPSceneManager.SceneType.Battle))
                {
                    goto LAB_01afbc80;
                }
                pSVar10 = BCNHBNINJPN.mTargetObjectName;
                pSVar10 = Convert.ToString(pSVar10);
                separator = new char[1];
                separator[0] = ';';
                pSVar21 = pSVar10.Split(separator);
                if ((pSVar21.Length) < (2))
                {
                    goto LAB_01afbc80;
                }
                iVar6 = int.Parse(pSVar21[0]);
                iVar7 = int.Parse(pSVar21[1]);
                VStack_b8 = new(iVar6, iVar7);
                pBVar12 = BattlePartyManager.Instance;
                pBVar12.SetForceClickTilePosForTutorial(VStack_b8);
                VVar50 = VStack_b8;
                VVar52 = BattleUtility.ConvertTileToWorldPos(VVar50);
                pCVar17 = Camera.main;
                VVar52 = pCVar17.WorldToScreenPoint(VVar52);
                pUVar18 = UIManager.Instance;
                pUVar20 = pUVar18.mUiCamera;
                this_01 = pUVar20.GetComponent<Camera>();
                VVar52 = this_01.ScreenToWorldPoint(VVar52);
                value = new(VVar52.x, VVar52.y);
                this.LCOAPFFMBFK.position = value;
                VVar52 = this.LCOAPFFMBFK.localPosition;
                VStack_a8 = VVar52;
                pGVar32 = this.LBMNPGNJJHB;
                VStack_c0 = new(VStack_a8.x, VStack_a8.y);
                VStack_c8 = new(100.0f, 100.0f);
                fVar33 = VStack_c0.x;
                fVar49 = VStack_c0.y;
                fVar34 = VStack_c8.x;
                fVar39 = VStack_c8.y;
                break;
            case Tutorial.Enum.UIFocusType.MultiBrim:
                pGVar32 = this.LBMNPGNJJHB;
                iVar6 = MNGAHALLHNK.Count;
                pGVar32.InitMultiBrim(iVar6);
                VVar52 = Vector3.zero;
                iVar6 = MNGAHALLHNK.Count;
                FLHHFGNJAJF = new Vector2[iVar6];
                iVar6 = MNGAHALLHNK.Count;
                IBEJCJOEGFO = new Vector2[iVar6];
                iVar6 = MNGAHALLHNK.Count;
                plVar10 = new BoxCollider[iVar6];
                uVar27 = 0;
                while (true)
                {
                    iVar6 = MNGAHALLHNK.Count;
                    if ((iVar6) <= (uVar27))
                    {
                        break;
                    }
                    VVar52 = Vector3.zero;
                    uVar15 = VVar52.z;
                    fVar49 = VVar52.y;
                    fVar33 = VVar52.x;
                    pDVar23 = MNGAHALLHNK[uVar27];
                    pTVar13 = pDVar23.transform;
                    pTVar14 = pTVar13.GetComponentsInParent<Transform>();
                    uVar25 = 0;
                    while (true)
                    {
                        if ((pTVar14.Length) <= (uVar25))
                        {
                            break;
                        }
                        pTVar13 = pTVar14[uVar25].transform;
                        VVar52 = pTVar13.localPosition;
                        a.y = fVar49;
                        a.x = fVar33;
                        a.z = uVar15;
                        a += VVar52;
                        // WARN: this was added by hand. a guess at the correct functionality.
                        fVar33 = a.x;
                        fVar49 = a.y;
                        uVar15 = a.z;
                        uVar25 = (uVar25) + (1);
                    }
                    VStack_c0 = new(fVar33, fVar49);
                    FLHHFGNJAJF[uVar27].x = VStack_c0.x;
                    FLHHFGNJAJF[uVar27].y = VStack_c0.y;
                    pDVar23 = MNGAHALLHNK[uVar27];
                    pMVar16 = pDVar23.GetComponentInChildren<BoxCollider>();
                    plVar10[uVar27] = pMVar16;
                    ppBVar31 = plVar10[uVar27];
                    VVar52 = ppBVar31.size;
                    VVar53 = ppBVar31.size;
                    VVar54 = ppBVar31.center;
                    VStack_c0 = new(VVar52.x, (VVar53.y) + (VVar54.y));
                    IBEJCJOEGFO[uVar27].x = VStack_c0.x;
                    IBEJCJOEGFO[uVar27].y = VStack_c0.y;
                    fVar33 = FLHHFGNJAJF[uVar27].x;
                    VVar52 = ppBVar31.center;
                    fVar49 = FLHHFGNJAJF[uVar27].y;
                    VVar53 = ppBVar31.center;
                    VStack_c8 = new((fVar33) + (VVar52.x), (fVar49) + (VVar53.y));
                    pVVar26.x = VStack_c8.x;
                    pfVar28 = VStack_c8.y;
                    uVar27 = (uVar27) + (1);
                }
                if ((MNGAHALLHNK) != (null))
                {
                    this.LBMNPGNJJHB.ShowMultiBrim(FLHHFGNJAJF, IBEJCJOEGFO);
                }
                pGVar32 = this.LBMNPGNJJHB;
                bVar4 = true;
                pGVar32.Show_InputLayer_Click = bVar4;
                goto LAB_01afbc80;
            case Tutorial.Enum.UIFocusType.ObjAtoZBrim:
                VVar52 = Vector3.zero;
                VVar50 = Vector2.zero;
                iVar6 = MNGAHALLHNK.Count;
                plVar22 = new BoxCollider[iVar6];
                uVar27 = 0;
                uVar15 = 0;
                uVar40 = 0;
                uVar35 = 0;
                uVar36 = 0;
                float uVar45 = 0;
                while (true)
                {
                    iVar6 = MNGAHALLHNK.Count;
                    if ((iVar6) <= (uVar27))
                    {
                        break;
                    }
                    pDVar23 = MNGAHALLHNK[uVar27];
                    pTVar13 = pDVar23.transform;
                    pTVar14 = pTVar13.GetComponentsInParent<Transform>();
                    uVar25 = 0;
                    while (true)
                    {
                        if ((pTVar14.Length) <= (uVar25))
                        {
                            break;
                        }
                        pTVar13 = pTVar14[uVar25].transform;
                        VVar52 = pTVar13.localPosition;
                        a_00.x = uVar15;
                        a_00.y = uVar40;
                        a_00.z = uVar45;
                        a_00 += VVar52;
                        // WARN: this was added by hand. a guess at the correct functionality.
                        uVar15 = a_00.x;
                        uVar40 = a_00.y;
                        uVar45 = a_00.z;
                        uVar25 = (uVar25) + (1);
                    }
                    pDVar23 = MNGAHALLHNK[uVar27];
                    pMVar16 = pDVar23.GetComponentInChildren<BoxCollider>();
                    lVar29 = uVar27;
                    uVar27 = (uVar27) + (1);
                    plVar22[lVar29] = pMVar16;
                }
                pOVar30 = plVar22[4];
                bVar4 = pOVar30 != null;
                if (bVar4)
                {
                    pTVar13 = plVar22[4].transform;
                    VVar52 = pTVar13.localPosition;
                    VVar50 = VVar52;
                    pTVar13 = plVar22[5].transform;
                    VVar52 = pTVar13.localPosition;
                    VVar51 = VVar52;
                    b = VVar51;
                    fVar33 = Vector2.Distance(VVar50, b);
                    pTVar13 = plVar22[4].transform;
                    VVar52 = pTVar13.localPosition;
                    pTVar13 = plVar22[5].transform;
                    VVar53 = pTVar13.localPosition;
                    fVar49 = UtilityClass.GetMinusAbsResult(Mathf.Abs(VVar52.x), Mathf.Abs(VVar53.x));
                    fVar34 = 0.0f;
                    if ((5.0) <= (fVar49))
                    {
                        VVar52 = plVar22[4].size;
                        fVar34 = VVar52.x;
                    }
                    pTVar13 = plVar22[4].transform;
                    VVar52 = pTVar13.localPosition;
                    pTVar13 = plVar22[5].transform;
                    VVar53 = pTVar13.localPosition;
                    fVar49 = UtilityClass.GetMinusAbsResult(Mathf.Abs(VVar52.y), Mathf.Abs(VVar53.y));
                    fVar39 = 0.0f;
                    if ((5.0) <= (fVar49))
                    {
                        VVar52 = plVar22[4].size;
                        fVar39 = VVar52.y;
                        fVar49 = VVar52.x;
                    }
                    uVar35 = fVar49;
                    if ((5.0) <= (fVar34))
                    {
                        uVar36 = (fVar33) + (fVar34);
                    }
                    else
                    {
                        VVar52 = plVar22[4].size;
                        uVar35 = VVar52.x;
                        uVar36 = uVar35;
                    }
                    if ((5.0) <= (fVar39))
                    {
                        uVar35 = (fVar33) + (fVar39);
                    }
                    else
                    {
                        VVar52 = plVar22[4].size;
                        uVar35 = VVar52.y;
                    }
                }
                if (MNGAHALLHNK != null)
                {
                    pGVar32 = this.LBMNPGNJJHB;
                    iVar6 = MNGAHALLHNK.Count;
                    iVar7 = MNGAHALLHNK.Count;
                    VStack_c0 = new((uVar15) / (iVar6), (uVar40) / (iVar7));
                    VVar50.x = uVar36;
                    VVar50.y = uVar35;
                    pGVar32.ShowBrim(VStack_c0, VVar50);
                }
                pGVar32 = this.LBMNPGNJJHB;
                bVar4 = true;
                pGVar32.Show_InputLayer_Click = bVar4;
                goto LAB_01afbc80;
            case Tutorial.Enum.UIFocusType.ObjAtoZBrimOverSize:
                VVar52 = Vector3.zero;
                VVar50 = Vector2.zero;
                iVar6 = MNGAHALLHNK.Count;
                plVar22 = new BoxCollider[iVar6];
                uVar27 = 0;
                uVar15 = 0;
                uVar40 = 0;
                uVar45 = 0;
                uVar35 = 0;
                uVar36 = 0;
                while (true)
                {
                    iVar6 = MNGAHALLHNK.Count;
                    if ((iVar6) <= (uVar27))
                    {
                        break;
                    }
                    pDVar23 = MNGAHALLHNK[uVar27];
                    pTVar13 = pDVar23.transform;
                    pTVar14 = pTVar13.GetComponentsInParent<Transform>();
                    uVar25 = 0;
                    while (true)
                    {
                        if ((pTVar14.Length) <= (uVar25))
                        {
                            break;
                        }
                        pTVar13 = pTVar14[uVar25].transform;
                        VVar52 = pTVar13.localPosition;
                        a_01.x = uVar15;
                        a_01.y = uVar40;
                        a_01.z = uVar45;
                        a_01 += VVar52;
                        // WARN: this was added by hand. a guess at the correct functionality.
                        uVar15 = a_01.x;
                        uVar40 = a_01.y;
                        uVar45 = a_01.z;
                        uVar25 = (uVar25) + (1);
                    }
                    pDVar23 = MNGAHALLHNK[uVar27];
                    pMVar16 = pDVar23.GetComponentInChildren<BoxCollider>();
                    lVar29 = uVar27;
                    uVar27 = (uVar27) + (1);
                    plVar22[lVar29] = pMVar16;
                }
                pOVar30 = plVar22[4];
                bVar4 = pOVar30 != null;
                if (bVar4)
                {
                    pTVar13 = plVar22[4].transform;
                    VVar52 = pTVar13.localPosition;
                    VVar50 = VVar52;
                    pTVar13 = plVar22[5].transform;
                    VVar52 = pTVar13.localPosition;
                    VVar51 = VVar52;
                    b_00 = VVar51;
                    fVar33 = Vector2.Distance(VVar50, b_00);
                    pTVar13 = plVar22[4].transform;
                    VVar52 = pTVar13.localPosition;
                    pTVar13 = plVar22[5].transform;
                    VVar53 = pTVar13.localPosition;
                    fVar34 = UtilityClass.GetMinusAbsResult(Mathf.Abs(VVar52.x), Mathf.Abs(VVar53.x));
                    fVar49 = 0.0f;
                    if ((5.0) <= (fVar34))
                    {
                        VVar52 = plVar22[4].size;
                        fVar49 = VVar52.x;
                    }
                    pTVar13 = plVar22[4].transform;
                    VVar52 = pTVar13.localPosition;
                    pTVar13 = plVar22[5].transform;
                    VVar53 = pTVar13.localPosition;
                    fVar34 = UtilityClass.GetMinusAbsResult(Mathf.Abs(VVar52.y), Mathf.Abs(VVar53.y));
                    fVar39 = 0.0f;
                    if ((5.0) <= (fVar34))
                    {
                        VVar52 = plVar22[4].size;
                        fVar39 = VVar52.y;
                        fVar34 = VVar52.x;
                    }
                    if ((5.0) <= (fVar49))
                    {
                        fVar49 = (fVar33) + (fVar49);
                    }
                    else
                    {
                        VVar52 = plVar22[4].size;
                        fVar34 = VVar52.x;
                        fVar49 = fVar34;
                    }
                    if ((5.0) <= (fVar39))
                    {
                        fVar33 = (fVar33) + (fVar39);
                    }
                    else
                    {
                        VVar52 = plVar22[4].size;
                        fVar33 = VVar52.y;
                    }
                    uVar36 = (fVar49) + (50.0f);
                    uVar35 = (fVar33) + (50.0f);
                }
                if (MNGAHALLHNK != null)
                {
                    pGVar32 = this.LBMNPGNJJHB;
                    iVar6 = MNGAHALLHNK.Count;
                    iVar7 = MNGAHALLHNK.Count;
                    VStack_c0 = new((uVar15) / (iVar6), (uVar40) / (iVar7));
                    VVar50.x = uVar36;
                    VVar50.y = uVar35;
                    pGVar32.ShowBrim(VStack_c0, VVar50);
                }
                pGVar32 = this.LBMNPGNJJHB;
                bVar4 = true;
                pGVar32.Show_InputLayer_Click = bVar4;
                goto LAB_01afbc80;
            default:
                goto LAB_01afbc80;
        }
        VVar51.y = fVar49;
        VVar51.x = fVar33;
        IBEJCJOEGFO_00.y = fVar39;
        IBEJCJOEGFO_00.x = fVar34;
        pGVar32.ShowDimmers(VVar51, IBEJCJOEGFO_00);
        pGVar32 = this.LBMNPGNJJHB;
        bVar4 = false;
        pGVar32.Show_InputLayer_Click = bVar4;
    LAB_01afbc80:
        if (piVar1 == Tutorial.Enum.InputType.FlickDown)
        {
            this.LBMNPGNJJHB.Show_InputLayer_Click = false;
            this.LBMNPGNJJHB.Show_InputLayer_Motion = true;
        }
        bVar4 = Tutorial.Const.IsNotNone(BCNHBNINJPN.mIndicatorType);
        if (bVar4)
        {
            if ((BCNHBNINJPN.mIndicatorType) == (2))
            {
                this.LBMNPGNJJHB.ShowLongTouch(VStack_a8);
            }
            else if (BCNHBNINJPN.mIndicatorType == 1)
            {
                this.LBMNPGNJJHB.ShowTouch(VStack_a8);
            }
        }
        this_02 = TableManager.Instance;
        if ((this_02) != (null))
        {
            pSVar10 = this_02.GetDescription(BCNHBNINJPN.mDialogueTextID);
            bVar4 = string.IsNullOrEmpty(pSVar10);
            if (bVar4)
            {
                LogClass.DebugLog("No dialogue text for description", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
            }
            else
            {
                this.EGNFNKIKKLI.ShowText(pSVar10, BCNHBNINJPN.mPortraitSpriteName, (int)BCNHBNINJPN.mDialogueYOffset);
                SoundHelper.Play(BCNHBNINJPN.mVoiceSoundTableID, 0.0f);
            }
            bVar4 = string.IsNullOrEmpty(BCNHBNINJPN.mPopupImage);
            if (!(bVar4))
            {
                this.NAGFLMFJENJ.ShowPopup(BCNHBNINJPN.mPopupImage);
            }
            return;
        }
    }

    public bool SetEventToTutorial(GameObject JKGLKJNPHNO, Tutorial.Enum.InputType JMDCIGGGIBF, Callback OMONMPKPNFA)
    {
        bool bVar1;
        UIEventTrigger pMVar2;
        string pSVar3;
        List<EventDelegate> GKMEFHBPPKM;

        if ((JMDCIGGGIBF) == (Tutorial.Enum.InputType.Click))
        {
            pMVar2 = JKGLKJNPHNO.GetComponentInChildren<UIEventTrigger>();
            bVar1 = pMVar2 != null;
            if (bVar1)
            {
                pSVar3 = pMVar2.name;
                pSVar3 = string.Concat("[UIEventTrigger] Add post-processing for the input event : ", pSVar3);
                LogClass.DebugLog(pSVar3, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                GKMEFHBPPKM = pMVar2.onClick;
            }
            else
            {
                var pMVar2_bt = JKGLKJNPHNO.GetComponentInChildren<UIButton>();
                bVar1 = pMVar2_bt != null;
                if (!(bVar1))
                {
                    return false;
                }
                pSVar3 = pMVar2_bt.name;
                pSVar3 = string.Concat("[UIButton] Add post-processing for the input event : ", pSVar3);
                LogClass.DebugLog(pSVar3, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                GKMEFHBPPKM = pMVar2_bt.onClick;
            }
            EventDelegate.Add(GKMEFHBPPKM, OMONMPKPNFA);
            bVar1 = true;
        }
        else
        {
            if ((JMDCIGGGIBF) == (Tutorial.Enum.InputType.LongTouch))
            {
                pMVar2 = JKGLKJNPHNO.GetComponentInChildren<UIEventTrigger>();
                bVar1 = pMVar2 != null;
                if (bVar1)
                {
                    pSVar3 = pMVar2.name;
                    pSVar3 = string.Concat("[UIEventTrigger] Add post-processing for the input event : ", pSVar3);
                    LogClass.DebugLog(pSVar3, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    //GKMEFHBPPKM = pMVar2.onLongTouch;
                    //EventDelegate.Add(GKMEFHBPPKM, OMONMPKPNFA);
                    //return true;
                }
            }
            bVar1 = false;
        }
        return bVar1;
    }


    public void Init()
    {
        SceneType UVar1;
        GameObject BGPFPBHEKJL;
        UPSceneManager this_00;
        UIManager pUVar2;

        this.EGNFNKIKKLI.Visible = (false);
        this.NAGFLMFJENJ.Visible = (false);
        this.LBMNPGNJJHB.Visible = (false);
        this.LBMNPGNJJHB.Show_InputLayer_Click = (false);
        this.LBMNPGNJJHB.Show_InputLayer_Motion = (false);
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.CalculateSize(BGPFPBHEKJL, out float local_38, out float local_38_2);
        this.LBMNPGNJJHB.Init(local_38, local_38_2);
        if ((this.KGPLHCACAAM) != (null))
        {
            this.StopCoroutine(this.KGPLHCACAAM);
            this.KGPLHCACAAM = null;
        }
        this_00 = UPSceneManager.Instance;
        UVar1 = this_00.CurrentSceneType;
        if ((UVar1) == (UPSceneManager.SceneType.Lobby))
        {
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Login_Reward_Popup);
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Limitedgoods);
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Event_S_Rank);
        }
        return;
    }

    public void ShowButtonPrequelSkip(bool PDGPAHHFJCA)
    {
        GameObject this_00;
        this_00 = this.MOOBOCKCODD.gameObject;
        this_00.SetActive(PDGPAHHFJCA);
        return;
    }

    public void Finished()
    {
        SceneType UVar1;
        UPSceneManager this_00;
        BattlePartyManager this_01;
        UI_Tutorial this_02;
        UIManager this_03;

        this_00 = UPSceneManager.Instance;
        UVar1 = this_00.CurrentSceneType;
        if ((UVar1) == (SceneType.Battle))
        {
            this_01 = BattlePartyManager.Instance;
            this_01.SetForcePlayerInputOffForTutorial(false);
        }
        this_02 = this;
        this.StopCoroutine("DelayCheckToRun");
        this._GDMFIOLKKOL_k__BackingField = false;
        this.FNEDCPPCJAL = null;
        this_02.SetBlock(false);
        Flag.Init();
        this_03 = UIManager.Instance;
        this_03.EndTutorial();
        return;
    }

    public void Clear()
    {
        this.Finished();
        this.Init();
        return;
    }

    public void SetBlock(bool ADKDOLJJAHD)
    {
        bool bVar2;
        UIManager pUVar3;
        BaseSubUI pBVar4;

        if (ADKDOLJJAHD)
        {
            pUVar3 = UIManager.Instance;
            pBVar4 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_TutorialBlock);
            bVar2 = pBVar4 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TutorialBlock);
                return;
            }
        }
        else
        {
            pUVar3 = UIManager.Instance;
            pBVar4 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_TutorialBlock);
            bVar2 = pBVar4 != null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TutorialBlock);
                return;
            }
        }
        return;
    }

    public void ClickPrequelSkip()
    {
        bool bVar1;
        CommonMessageBox this_00;
        TableManager pTVar2;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;

        bVar1 = Flag.IsOpenning;
        if (!(bVar1))
        {
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common0061");
        AACDGMKJPIM = String.Empty;
        pTVar2 = TableManager.Instance;
        AHFAENKFOJE = pTVar2.GetDescription("common0003");
        this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (PIMCCONDLBI) =>
        {
            UPTutorialManager this_00;
            BattleRule this_01;
            NetworkManager this_02;
            HttpData_PrequelSkip BMNGCPCMGPJ;

            if ((PIMCCONDLBI) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            Flag.IsSkipPrequelBattle = true;
            this_00 = UPTutorialManager.Instance;
            this_00.Skip();
            this_01 = BattleRule.Instance;
            this_01.StartSuccessRoundForTutorial();
            this_02 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_02.SendPacket<HttpData_PrequelSkip>(BMNGCPCMGPJ, null, true);
            return;
        });
        return;
    }


    private void OnClicked_Step()
    {
        this.DoInput(Tutorial.Enum.InputType.Click);
        return;
    }

    public bool DoInput(Tutorial.Enum.InputType IINBFAGPPKF)
    {
        string pSVar2;
        string ppSVar4;
        string ppSVar5;
        bool local_28;
        Tutorial.Enum.InputType local_24;

        local_24 = IINBFAGPPKF;
        local_28 = false;
        pSVar2 = local_24.ToString();
        UtilityClass.DeviceTestLogger("Tutorial DoInput Function - parameter", pSVar2);
        local_28 = this._HONPDFGGOOM_k__BackingField;
        pSVar2 = Inlined.FUN_01240194(local_28);
        UtilityClass.DeviceTestLogger("Tutorial DoInput Function - can input?", pSVar2);
        if ((this.AMHMOLPLJAG) == (null))
        {
            ppSVar4 = "Tutorial DoInput Function - falied #1";
            ppSVar5 = "mCurrentStep-value is null";
        }
        else
        {
            if ((this.AMHMOLPLJAG.mInputState) == (local_24))
            {
                local_28 = this._HONPDFGGOOM_k__BackingField;
                this._OOGFIOCPJLL_k__BackingField = local_28;
                if ((local_28) != (false))
                {
                    this._HONPDFGGOOM_k__BackingField = false;
                }
                pSVar2 = Inlined.FUN_01240194(local_28);
                UtilityClass.DeviceTestLogger("Tutorial DoInput Function - is next?", pSVar2);
                return (this._OOGFIOCPJLL_k__BackingField) != (false);
            }
            ppSVar4 = "Tutorial DoInput Function - falied #2";
            ppSVar5 = "current-state and param-state are different";
        }
        UtilityClass.DeviceTestLogger(ppSVar4, ppSVar5);
        return false;
    }


    public bool IsInputType(Tutorial.Enum.InputType IINBFAGPPKF, string IDOAPEIBAAG)
    {
        bool bVar1;
        int iVar2;
        Step pCVar3;
        string this_00;

        bVar1 = string.IsNullOrEmpty(IDOAPEIBAAG);
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            this_00 = this.AMHMOLPLJAG.mTargetObjectName;
            iVar2 = this_00.CompareTo(IDOAPEIBAAG);
            bVar1 = (iVar2) == (0);
        }
        pCVar3 = this.AMHMOLPLJAG;
        if ((pCVar3) != (null))
        {
            return (pCVar3.mInputState) == (IINBFAGPPKF) && bVar1;
        }
        return false;
    }


    public void ShowDescription(int NELNOEAKPOH)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        string value;
        IEnumerator routine;
        Coroutine pCVar3;
        Step pCVar4;

        this_00 = TableManager.Instance;
        value = this_00.GetDescription(this.AMHMOLPLJAG.mDialogueTextID);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            LogClass.DebugLog("Description value was null for dialogue", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
            return;
        }
        if ((this.PELFDMHLJOI) != (null))
        {
            this.StopCoroutine(this.PELFDMHLJOI);
            this.PELFDMHLJOI = null;
            this.EGNFNKIKKLI.Reset();
        }
        if ((this.AMHMOLPLJAG.mID) != (0xd))
        {
            if ((this.AMHMOLPLJAG.mID) != (0xe))
            {
                if ((this.AMHMOLPLJAG.mID) != (0xf))
                {
                    if ((this.AMHMOLPLJAG.mID) != (0x10))
                    {
                        pCVar4 = this.AMHMOLPLJAG;
                        if ((this.EGNFNKIKKLI) != (null))
                        {
                            routine = this.EGNFNKIKKLI.ShowTextDelay(value, pCVar4.mVoiceSoundTableID, pCVar4.mPortraitSpriteName, (int)pCVar4.mDialogueYOffset, NELNOEAKPOH);
                            pCVar3 = this.StartCoroutine(routine);
                            this.PELFDMHLJOI = pCVar3;
                            return;
                        }
                        return;
                    }
                }
            }
        }
        iVar2 = Flag.GoalReachedCount;
        if ((3) < (iVar2))
        {
            return;
        }
        pCVar4 = this.AMHMOLPLJAG;
        if ((this.EGNFNKIKKLI) != (null))
        {
            routine = this.EGNFNKIKKLI.ShowTextDelay(value, pCVar4.mVoiceSoundTableID, pCVar4.mPortraitSpriteName, (int)pCVar4.mDialogueYOffset, NELNOEAKPOH);
            pCVar3 = this.StartCoroutine(routine);
            this.PELFDMHLJOI = pCVar3;
            return;
        }
    }

    public void UpdateToServer()
    {
        int KAGLLNMMLAM;
        int GOMAJNBMHGC;
        NetworkManager this_01;
        UserInfo this_02;
        HttpData_SetTutorial this_03;
        Step pCVar1;
        UserInfoObj GStack_118;

        LogClass.DebugLog("[Client To Server] Send HttpData_SetTutorial", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
        this.Init();
        this._CNDCNEDGJNG_k__BackingField = (0) < (this.AMHMOLPLJAG.mRewardID);
        this.FNEDCPPCJAL.IsClosed = true;
        this_01 = NetworkManager.Instance;
        this_02 = UserInfo.Instance;
        GStack_118 = this_02.UserInfoObj;
        pCVar1 = this.AMHMOLPLJAG;
        KAGLLNMMLAM = pCVar1.mOrder;
        GOMAJNBMHGC = pCVar1.mID;
        this_03 = new(GStack_118.mUserId, GOMAJNBMHGC, KAGLLNMMLAM);
        // this.AMHMOLPLJAG.mID
        this_01.SendPacket<HttpData_SetTutorial>(this_03, (GDCDAPAAKAG) =>
        {
            EGAME_GOODS_TYPE uVar1;
            bool bVar3;
            Dictionary<string, object> GDCDAPAAKAG_00;
            CommonMessageBox this_00;
            UserInfo pUVar4;
            UIManager this_01;
            UI_Popup_Reward this_02;
            TableManager pTVar6;
            string GAFAKDPMIEG;
            string JOPFAMBEBEI;
            List<RewardItemObj.Item> this_04;
            int iVar7;
            RewardItemObj LDINNJBBFJJ;
            EquipmentObj GStack_360;
            CharacterObj GStack_318;
            EquipmentObj auStack_258;
            RewardItemObj.Item auStack_198;

            bVar3 = EditorGameOption.IsValid_HiveModule;
            if (bVar3)
            {
                iVar7 = this.AMHMOLPLJAG.mID;
                if ((iVar7) == (0x8c))
                {
                    MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_1);
                    iVar7 = this.AMHMOLPLJAG.mID;
                }
                if ((iVar7) == (0xaa))
                {
                    MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_2);
                    iVar7 = this.AMHMOLPLJAG.mID;
                }
                if ((iVar7) == (0xbe))
                {
                    MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_3);
                }
            }
            if (this.AMHMOLPLJAG.mID == (99))
            {
                Flag.IsEndedOpenningBattle = true;
            }
            if (((GDCDAPAAKAG) == (null)) || !GDCDAPAAKAG.ContainsKey("reward_item"))
            {
                this_00 = CommonMessageBox.Instance;
                if ((this_00) != (null))
                {
                    this_00.ShowDebug("HttpData_SetTutorial did not provide a reward_item value in the dictionary.", "");
                    return;
                }
            }
            GDCDAPAAKAG_00 = GDCDAPAAKAG["reward_item"] as Dictionary<string, object>;
            if ((GDCDAPAAKAG_00) != (null))
            {
                LogClass.DebugLog("[Server To Client] Success Reward", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                LDINNJBBFJJ = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, false);
                this_04 = LDINNJBBFJJ.mReward_item_obj_list;
                uVar1 = LDINNJBBFJJ.mItemType;
                if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pUVar4 = UserInfo.Instance;
                    auStack_198 = this_04[0];
                    auStack_258 = auStack_198.mEquipObj;
                    GStack_360 = auStack_258;
                    pUVar4.AddNewEquip(GStack_360);
                }
                else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                {
                    pUVar4 = UserInfo.Instance;
                    auStack_198 = this_04[0];
                    var auStack_258_ch = auStack_198.mCharObj;
                    GStack_318 = auStack_258_ch;
                    pUVar4.AddNewChar(GStack_318);
                    pUVar4 = UserInfo.Instance;
                    pUVar4.SetCollectionStoryRewardCount(GDCDAPAAKAG);
                }
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                bVar3 = this_02 != null;
                if (bVar3)
                {
                    pTVar6 = TableManager.Instance;
                    GAFAKDPMIEG = pTVar6.GetDescription("tutorial_reward_01");
                    pTVar6 = TableManager.Instance;
                    JOPFAMBEBEI = pTVar6.GetDescription("tutorial_reward_02");
                    this_02.Init(GAFAKDPMIEG, JOPFAMBEBEI, LDINNJBBFJJ, OnClicked_Reward, 0, string.Empty);
                }
                this._CNDCNEDGJNG_k__BackingField = true;
                return;
            }
            _CNDCNEDGJNG_k__BackingField = false;
            LogClass.DebugLog("[Server To Client] No reward info.(Only Update ID)", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
            return;
        }, false);
        return;
    }

    public void SetOrder(int IDMNGAEOCBB)
    {
        this._AOKLCGNDJOD_k__BackingField = IDMNGAEOCBB - 1;
        return;
    }

    public void OnClicked_Reward()
    {
        this.Init();
        this._OOGFIOCPJLL_k__BackingField = true;
        this._CNDCNEDGJNG_k__BackingField = false;
        return;
    }


}