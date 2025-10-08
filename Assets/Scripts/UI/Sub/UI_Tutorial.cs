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

    private new void Awake()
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
        throw new NotImplementedException();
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

    private void ClickPrequelSkip()
    {
        throw new NotImplementedException();
    }

    private void OnClicked_Step()
    {
        throw new NotImplementedException();
    }

    internal bool IsInputType(Tutorial.Enum.InputType IINBFAGPPKF, string IDOAPEIBAAG = "")
    {
        throw new NotImplementedException();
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
            byte bVar2;
            bool bVar3;
            Dictionary<string, object> GDCDAPAAKAG_00;
            CommonMessageBox this_00;
            UserInfo pUVar4;
            UIManager this_01;
            UI_Popup_Reward this_02;
            TableManager pTVar6;
            string GAFAKDPMIEG;
            string JOPFAMBEBEI;
            Action this_03;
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