using Goto;
using hive;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Experimental;
using static GameDefine;
using static UIManager;
using static UnityEngine.Application;
using static UPResourceManager;

public class UPSceneManager : MonoSingletonT<UPSceneManager>
{
    private SceneType DCLNBFFHNEK;
    private Fading MEPPHPJJEOP;
    private AssetBundle BCNHBBFEDCM;
    private float MMECLOILOIJ;
    private WaitForSeconds MNFMKJOMONH;
    private WaitForSeconds LHMCCDDIIOJ;
    public DateTime _HNINDLMLJOL_k__BackingField;
    public SceneType _HHHPCDLDNOP_k__BackingField;
    private SceneType _KLKFKHIODIG_k__BackingField;
    private bool _ECKKCFMOKDH_k__BackingField;
    private bool _CGIJAEJGPLG_k__BackingField;
    private bool _LOADCGBLDIO_k__BackingField;
    private static bool _GGMMLBIPFII_k__BackingField;
    private static bool _EEFMAEONFPK_k__BackingField;
    private static bool _HPKEOEJELAN_k__BackingField;
    private bool LDAMCNHHLOH;

    public enum SceneType
    {
        None = 0,
        Start = 1,
        Logo = 2,
        Title = 3,
        Lobby = 4,
        BattleLoading = 5,
        Battle = 6,
        Max = 7
    }

    public DateTime RefreshTime
    {
        get => _HNINDLMLJOL_k__BackingField;
    }

    public static bool IsExclusive
    {
        get
        {
            if (_GGMMLBIPFII_k__BackingField == false)
            {
                if (_HPKEOEJELAN_k__BackingField == false)
                {
                    return _EEFMAEONFPK_k__BackingField != false;
                }
            }
            return true;
        }
    }

    public bool CanBackFunction
    {
        get
        {
            SceneType uVar1;
            bool bVar3;
            RealTimePvPManager.EREALTIMEPVP_STATE RVar4;
            UIManager pUVar5;
            UI_Fading this_00;
            BaseSubUI x;
            RealTimePvPManager this_01;

            pUVar5 = UIManager.Instance;
            this_00 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
            bVar3 = this_00 != null;
            if (bVar3)
            {
                bVar3 = this_00.IsRunning;
                if (bVar3)
                {
                    return false;
                }
            }
            pUVar5 = UIManager.Instance;
            x = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Block) as UI_Block;
            bVar3 = x != null;
            if (bVar3)
            {
                bVar3 = x.isActiveAndEnabled;
                if (bVar3)
                {
                    return false;
                }
            }
            bVar3 = UPSceneManager.IsExclusive;
            if (bVar3)
            {
                return false;
            }
            this_01 = RealTimePvPManager.Instance;
            if ((this_01) != (null))
            {
                RVar4 = this_01.GetRealTimePvpState();
                uVar1 = this._HHHPCDLDNOP_k__BackingField;
                if ((RVar4) == (RealTimePvPManager.EREALTIMEPVP_STATE.NONE))
                {
                    if ((uVar1) == (SceneType.Title))
                    {
                        return true;
                    }
                }
                else if (uVar1 != SceneType.Battle)
                {
                    return false;
                }
                return (((int)uVar1) | (2)) == (6);
            }
            return false;
        }
    }

    public SceneType CurrentSceneType
    {
        get => this._HHHPCDLDNOP_k__BackingField;
        set => this._HHHPCDLDNOP_k__BackingField = value;
    }

    public SceneType LoadSceneCompleteType
    {
        get => _KLKFKHIODIG_k__BackingField;
        set => _KLKFKHIODIG_k__BackingField = value;
    }

    public bool IsReboot
    {
        get => _LOADCGBLDIO_k__BackingField;
        set => _LOADCGBLDIO_k__BackingField = value;
    }

    public bool IsStartedFirstScene { get => _CGIJAEJGPLG_k__BackingField; }

    public void Awake()
    {
        GameObject this_00;
        Fading this_01;
        AppDomain this_03;

        DontDestroyOnLoad(this);
        this_00 = this.gameObject;
        this_01 = this_00.AddComponent<Fading>();
        this.MEPPHPJJEOP = this_01;
        this_01.Init();
        this.MMECLOILOIJ = 0.0f;
        this.LDAMCNHHLOH = false;
        SceneManager.sceneLoaded += SceneLoaded;
        this_03 = AppDomain.CurrentDomain;
        this_03.UnhandledException += UnHandledException;
        Application.logMessageReceived += LogMessageHandler;
        return;
    }

    public void GameStart(bool GCDIAOPMIMD)
    {
        bool bVar1;
        UIManager pUVar2;
        RealTimePvPManager pRVar3;
        GameInfo this_00;
        UserInfo this_01;
        TableManager this_02;
        ChatManager this_03;
        NetworkManager this_04;
        UPTutorialManager this_05;
        UPResourceManager this_06;
        UnityEngine.Object x;

        if ((this._KLKFKHIODIG_k__BackingField) == SceneType.BattleLoading)
        {
            this.LDAMCNHHLOH = true;
            pUVar2 = UIManager.Instance;
            pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            pRVar3 = RealTimePvPManager.Instance;
            pRVar3.MatchingUserDisConnected();
            return;
        }
        this._ECKKCFMOKDH_k__BackingField = true;
        this._CGIJAEJGPLG_k__BackingField = true;
        this_00 = GameInfo.Instance;
        this_00.Init();
        this_01 = UserInfo.Instance;
        this_01.Init();
        pRVar3 = RealTimePvPManager.Instance;
        pRVar3.Init();
        if (GCDIAOPMIMD)
        {
            pRVar3 = RealTimePvPManager.Instance;
            pRVar3.Disconnect(RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING);
            pRVar3 = RealTimePvPManager.Instance;
            pRVar3.Disconnect(RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE);
        }
        ToMove.Clear();
        pUVar2 = UIManager.Instance;
        pUVar2.SetLanguage();
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_MessageBox);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_MessageBox_HighDepth);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Loading_Server);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Fading);
        this_02 = TableManager.Instance;
        bVar1 = this_02.IsBlockedFunctionControl("chat_auto_close_disable");
        if (!(bVar1))
        {
            this_03 = ChatManager.Instance;
            this_03.CloseMainUI();
        }
        if (!(GCDIAOPMIMD))
        {
            this.ChangeScene(UPSceneManager.SceneType.Logo, false, null);
            return;
        }
        UICamera.ignoreAllEvents = true;
        this._CGIJAEJGPLG_k__BackingField = false;
        this_04 = NetworkManager.Instance;
        this_04.Release();
        this_05 = UPTutorialManager.Instance;
        this_05.Release();
        this_06 = UPResourceManager.Instance;
        this_06.Release();
        pRVar3 = RealTimePvPManager.Instance;
        pRVar3.Reset();
        x = this.BCNHBBFEDCM;
        bVar1 = x != null;
        if (bVar1)
        {
            this.BCNHBBFEDCM.Unload(true);
            this.BCNHBBFEDCM = null;
        }
        this.BeginFade(() =>
        {
            UPSceneManager.Instance.ChangeScene(UPSceneManager.SceneType.Title, false, null);
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void EndFade(Action CLMJEMIFADL, float OJGPLCECPJI)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Fading this_00;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
            if ((this_00) != (null))
            {
                this_00.BeginFade(UI_Fading.eDIRECTION.BACKWARD, OJGPLCECPJI, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE, CLMJEMIFADL);
                UPSceneManager._EEFMAEONFPK_k__BackingField = false;
                return;
            }
        }
        else if (this_00 != null)
        {
            this_00.BeginFade(UI_Fading.eDIRECTION.BACKWARD, OJGPLCECPJI, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE, CLMJEMIFADL);
            UPSceneManager._EEFMAEONFPK_k__BackingField = false;
            return;
        }
    }


    private void LogMessageHandler(string JHKCJFBIDOI, string KGLABNIDGKH, LogType OMFLOJFMKNO)
    {
        bool bVar1;
        UPCrashReport this_00;
        string pSVar2;
        CommonMessageBox this_01;
        TableManager pTVar3;
        string AHFAENKFOJE;
        LogType OMFLOJFMKNO_00;
        string AACDGMKJPIM;

        OMFLOJFMKNO_00 = OMFLOJFMKNO;
        if ((OMFLOJFMKNO) == (LogType.Exception))
        {
            UtilityClass.DeviceTestLogger("success catch exception message!\n", JHKCJFBIDOI);
            UtilityClass.DeviceTestLogger("exception detail message,\n", KGLABNIDGKH);
            bVar1 = EditorGameOption.UseCrashReporter;
            if (bVar1)
            {
                this_00 = UPCrashReport.Instance;
                this_00.RequestCrashReport_1(JHKCJFBIDOI, KGLABNIDGKH, OMFLOJFMKNO_00);
            }
            pSVar2 = JHKCJFBIDOI.ToLower();
            bVar1 = pSVar2.Contains("webexception");
            if (bVar1)
            {
                this_01 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar2 = pTVar3.GetDescription("common_msg0019");
                AACDGMKJPIM = String.Empty;
                pTVar3 = TableManager.Instance;
                AHFAENKFOJE = pTVar3.GetDescription("common0003");
                this_01.ShowOk(pSVar2, AACDGMKJPIM, AHFAENKFOJE, (PIMCCONDLBI) =>
                {
                    if ((PIMCCONDLBI) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    GameStart(true);
                });
                return;
            }
        }
        return;
    }

    public void BeginFade(Action CLMJEMIFADL, float OJGPLCECPJI, bool AFDKOAIAINK, GameDefine.ELOADING_DESCRIPTION_TYPE JBJAIONCGEF)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Fading this_00;
        float fVar4;

        UPSceneManager._EEFMAEONFPK_k__BackingField = true;
        fVar4 = RealTime.time;
        this.MMECLOILOIJ = fVar4;
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
        }

        if (this_00 != null)
        {
            this_00.BeginFade(UI_Fading.eDIRECTION.FORWARD, OJGPLCECPJI, AFDKOAIAINK, JBJAIONCGEF, CLMJEMIFADL);
            return;
        }
    }

    public void ChangeScene(SceneType EGPPCBMDBIB, bool KAIGIGINLLJ, Action CEHDOIIFLBC)
    {
        SceneType iVar1;
        LoadingTimeProfiler pLVar2;
        object[] pGVar3;
        string pSVar4;
        string ppSVar5;

        /*
        this_00 = thunk_FUN_00c5ba84(UPSceneManager_c_DisplayClass56_0__TypeInfo);
        this_00._ctor();
        this_00[1].monitor = EGPPCBMDBIB;
        this_00[1].klass = this;
        this_00[2].klass = CEHDOIIFLBC;
        */
        pLVar2 = LoadingTimeProfiler.Instance;
        pGVar3 = Array.Empty<object>();
        pSVar4 = UtilityClass.StrFormat("--------------ChangeScene Start-------------", pGVar3);
        pLVar2.ProfilingLoad(pSVar4);
        pLVar2 = LoadingTimeProfiler.Instance;
        pGVar3 = Array.Empty<object>();
        pSVar4 = UtilityClass.StrFormat("--------------ChangeScene Start-------------", pGVar3);
        pLVar2.ProfilingLoad(pSVar4);
        pLVar2 = LoadingTimeProfiler.Instance;
        pGVar3 = Array.Empty<object>();
        pSVar4 = UtilityClass.StrFormat("--------------ChangeScene Total", pGVar3);
        pLVar2.ProfilingLoad(pSVar4);
        if ((UPSceneManager._GGMMLBIPFII_k__BackingField) == (false))
        {
            iVar1 = EGPPCBMDBIB;
            if (((iVar1) == (this._HHHPCDLDNOP_k__BackingField)) && ((this._CGIJAEJGPLG_k__BackingField) != (false)))
            {
                ppSVar5 = "same scene";
            }
            else
            {
                if (((int)(iVar1) - (1)) >= 0 && ((int)(iVar1) - (1)) < (5))
                {
                    PreProcessor();
                    this.SceneFadeOut(KAIGIGINLLJ, () => UPSceneManager_c_DisplayClass56_0__ChangeScene_b__0(iVar1, CEHDOIIFLBC));
                    return;
                }
                ppSVar5 = "can not change the scene";
            }
        }
        else
        {
            ppSVar5 = "It was duplicate requests for Scene-Change.";
        }
        LogClass.DebugLogWarning(ppSVar5, null);
        return;
    }

    public void PreProcessor()
    {
        bool bVar1;
        UPTutorialManager pUVar2;

        UPSceneManager._GGMMLBIPFII_k__BackingField = true;
        pUVar2 = UPTutorialManager.Instance;
        bVar1 = pUVar2.IsRunning;
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = UPTutorialManager.Instance;
        pUVar2.SetBlock(true);
        return;
    }


    private void UPSceneManager_c_DisplayClass56_0__ChangeScene_b__0(SceneType targetType, Action this_02)
    {
        string MIKHKKCGIMP;
        GameDefine.ESTAGE_TYPE GVar1;
        EGRAPHIC_QUALITY_TYPE ADLPCDMADGD;
        BattleCamera this_00;
        GameInfo this_01;
        RealTimePvPManager pRVar2;
        SystemOption pSVar3;
        IEnumerator routine;
        UPSceneManager pUVar4;

        if ((_HHHPCDLDNOP_k__BackingField) == (SceneType.Battle))
        {
            this_00 = BattleCamera.Instance;
            this_00.Release();
            BattleComponents.Release();
            this_01 = GameInfo.Instance;
            GVar1 = this_01.GetStageType();
            if (GVar1 == GameDefine.ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                pRVar2 = RealTimePvPManager.Instance;
                pRVar2.Disconnect(RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE);
                pRVar2 = RealTimePvPManager.Instance;
                pRVar2.Disconnect(RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING);
            }
        }
        pUVar4 = this;
        pUVar4.DCLNBFFHNEK = pUVar4._HHHPCDLDNOP_k__BackingField;
        this._HHHPCDLDNOP_k__BackingField = targetType;
        if ((this.DCLNBFFHNEK) == SceneType.Title)
        {
            pSVar3 = SystemOption.Instance;
            pSVar3.InitResolution_Once();
            pSVar3 = SystemOption.Instance;
            ADLPCDMADGD = (GameDefine.EGRAPHIC_QUALITY_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_RESOLUTION);
            pSVar3.ChangeGraphicResolution(ADLPCDMADGD, false);
        }
        MIKHKKCGIMP = "Change";
        pUVar4 = this;
        if ((this_02) == (null))
        {
            this_02 = () => UPSceneManager_c_DisplayClass56_0__ChangeScene_b__1(targetType, null);
        }
        routine = pUVar4.LoadSceneAsync(MIKHKKCGIMP, this_02);
        pUVar4.StartCoroutine(routine);
        return;
    }

    private void UPSceneManager_c_DisplayClass56_0__ChangeScene_b__1(SceneType targetType, Action this_02)
    {
        UPResourceManager this_00;
        string MIKHKKCGIMP;
        IEnumerator routine;
        UPSceneManager this_01;

        this_00 = UPResourceManager.Instance;
        this_00.ResetResource(false);
        this_01 = this;
        MIKHKKCGIMP = targetType.ToString();
        if ((this_02) == (null))
        {
            this_02 = () => UPSceneManager_c_DisplayClass56_0__ChangeScene_b__2(targetType, null);
        }
        routine = this_01.LoadSceneAsync(MIKHKKCGIMP, this_02);
        this_01.StartCoroutine(routine);
        return;
    }

    private void UPSceneManager_c_DisplayClass56_0__ChangeScene_b__2(SceneType targetType, Action postProcessing)
    {
        LoadingTimeProfiler this_00;
        object[] BHHJNHCDMPF;
        string BGJPPJGAGKJ;

        this._KLKFKHIODIG_k__BackingField = targetType;
        this.SceneChanged(targetType);
        this_00 = LoadingTimeProfiler.Instance;
        BHHJNHCDMPF = Array.Empty<object>();
        BGJPPJGAGKJ = UtilityClass.StrFormat("--------------ChangeScene Total", BHHJNHCDMPF);
        this_00.ProfilingLoad(BGJPPJGAGKJ);
        if ((postProcessing) != (null))
        {
            postProcessing.Invoke();
            return;
        }
        return;
    }

    public void SceneChanged(SceneType BJFMBAICGCD)
    {
        string IPJKHGDPJFJ;
        string IBCMBJBAJOD;
        string MOBPMGIGFHI;
        SceneType iStack_38;
        SceneType iStack_34;

        iStack_34 = this.DCLNBFFHNEK;
        IPJKHGDPJFJ = iStack_34.ToString();
        iStack_38 = this._HHHPCDLDNOP_k__BackingField;
        IBCMBJBAJOD = iStack_38.ToString();
        MOBPMGIGFHI = UtilityClass.StrFormat("scene changed : {0} -> {1}", IPJKHGDPJFJ, IBCMBJBAJOD);
        UtilityClass.DeviceTestLogger("SceneChanged", MOBPMGIGFHI);
        if ((BJFMBAICGCD) != (SceneType.Battle))
        {
            this.SceneFadeIn(null);
        }
        return;
    }

    public void SceneFadeIn(Action CLMJEMIFADL)
    {
        bool bVar1;
        IEnumerator routine;
        Fading x;

        x = this.MEPPHPJJEOP;
        bVar1 = x != null;
        if (bVar1)
        {
            routine = this.SceneFade(-(1), CLMJEMIFADL);
            this.StartCoroutine(routine);
            return;
        }
        if ((CLMJEMIFADL) != (null))
        {
            CLMJEMIFADL.Invoke();
            return;
        }
        return;
    }

    private IEnumerator SceneFade(int KBCLLICLCPN, Action CLMJEMIFADL)
    {
        Action this_00;
        WaitForSeconds pWVar1;
        UPSceneManager pUVar2;

        pUVar2 = this;
        pUVar2.MEPPHPJJEOP.BegineFade(KBCLLICLCPN, 0.1f);
        pWVar1 = pUVar2.MNFMKJOMONH;
        yield return pWVar1;

        this_00 = CLMJEMIFADL;
        if ((this_00) != (null))
        {
            this_00.Invoke();
        }
    }

    public void SceneFadeOut(bool CLKCOHPNPNC, Action CLMJEMIFADL)
    {
        bool bVar1;
        IEnumerator routine;
        Fading x;

        if (CLKCOHPNPNC)
        {
            x = this.MEPPHPJJEOP;
            bVar1 = x != null;
            if (bVar1)
            {
                routine = this.SceneFade(1, CLMJEMIFADL);
                this.StartCoroutine(routine);
                return;
            }
        }
        if ((CLMJEMIFADL) != (null))
        {
            CLMJEMIFADL.Invoke();
            return;
        }
        return;
    }


    private IEnumerator LoadSceneAsync(string MIKHKKCGIMP, Action CLMJEMIFADL)
    {
        bool bVar2;
        int iVar3;
        Action this_00;
        LoadingTimeProfiler pLVar4;
        StringBuilder this_01;
        UserInfo pPVar5;
        string pSVar8;
        UnityEngine.AsyncOperation this_02;
        string pSVar9;
        UnityEngine.Object pOVar10;
        UPSceneManager pUVar11;
        string NNBKFDJHBCI;

        this_00 = null;
        pSVar9 = MIKHKKCGIMP;
        pUVar11 = this;
        pSVar9 = UtilityClass.StrFormat("ChangeScene LoadSceneAsync: {0}", pSVar9);
        NNBKFDJHBCI = pSVar9;
        pLVar4 = LoadingTimeProfiler.Instance;
        pLVar4.ProfilingLoad(NNBKFDJHBCI);
        this_01 = new();
        bVar2 = MIKHKKCGIMP.Equals("Lobby");
        if (bVar2)
        {
            pPVar5 = UserInfo.Instance;
            bVar2 = string.IsNullOrEmpty(pPVar5._INJAOHBDPNM_k__BackingField);
            if (bVar2)
            {
                this_01.Append(MIKHKKCGIMP);
            }
            else
            {
                pPVar5 = UserInfo.Instance;
                iVar3 = pPVar5._INJAOHBDPNM_k__BackingField.Length;
                if ((iVar3) < (2))
                {
                    this_01.Append(MIKHKKCGIMP);
                }
                else
                {
                    pSVar9 = MIKHKKCGIMP;
                    pPVar5 = UserInfo.Instance;
                    this_01.AppendFormat("{0}_{1}", pSVar9, pPVar5._INJAOHBDPNM_k__BackingField);
                } 
            }
        }
        else
        {
            this_01.Append(MIKHKKCGIMP);
        }
        bVar2 = EditorGameOption.IsLoadCdn;
        if (bVar2)
        {
            pSVar9 = UPSceneManager.SceneType.Start.ToString();
            pSVar8 = this_01.ToString();
            iVar3 = pSVar9.CompareTo(pSVar8);
            if ((iVar3) != (0))
            {
                pSVar9 = UPSceneManager.SceneType.Logo.ToString();
                pSVar8 = this_01.ToString();
                iVar3 = pSVar9.CompareTo(pSVar8);
                if ((iVar3) != (0))
                {
                    pSVar9 = UPSceneManager.SceneType.Title.ToString();
                    pSVar8 = this_01.ToString();
                    iVar3 = pSVar9.CompareTo(pSVar8);
                    if ((iVar3) != (0))
                    {
                        pSVar9 = UPSceneManager.SceneType.Lobby.ToString();
                        pSVar8 = this_01.ToString();
                        iVar3 = pSVar9.CompareTo(pSVar8);
                        if ((iVar3) != (0))
                        {
                            pSVar9 = UPSceneManager.SceneType.BattleLoading.ToString();
                            pSVar8 = this_01.ToString();
                            iVar3 = pSVar9.CompareTo(pSVar8);
                            if ((iVar3) != (0))
                            {
                                pSVar9 = this_01.ToString();
                                bVar2 = pSVar9.Equals("Change");
                                if (!(bVar2))
                                {
                                    pOVar10 = pUVar11.BCNHBBFEDCM;
                                    bVar2 = pOVar10 != null;
                                    if (bVar2)
                                    {
                                        pUVar11.BCNHBBFEDCM.Unload(true);
                                        pUVar11.BCNHBBFEDCM = null;
                                    }
                                    pSVar9 = this_01.ToString();
                                    pOVar10 = PHelper.LoadSceneAsset(pSVar9);
                                    pUVar11.BCNHBBFEDCM = pOVar10 as AssetBundle;
                                }
                            }
                        }
                    }
                }
            }
        }
        pSVar9 = this_01.ToString();
        this_02 = SceneManager.LoadSceneAsync(pSVar9, LoadSceneMode.Single);
        yield return this_02;
        if ((this_02) == (null))
        {
            LogClass.DebugLogWarning("doesn't exist scene", null);
            pLVar4 = LoadingTimeProfiler.Instance;
            pLVar4.ProfilingLoad(NNBKFDJHBCI);
            yield break;
        }

        while (!this_02.isDone)
        {
            yield return null;
        }
        pLVar4 = LoadingTimeProfiler.Instance;
        pLVar4.ProfilingLoad(NNBKFDJHBCI);
        this_00 = CLMJEMIFADL;
        if ((this_00) != (null))
        {
            this_00.Invoke();
            this_00 = null;
        }
    }

    private void UnHandledException(object IDJJDIBNNDJ, UnhandledExceptionEventArgs DINFPBKKGJI)
    {
        Exception pOVar2;
        string pSVar3;
        string pSVar4;

        UtilityClass.DeviceTestLogger("Called UnHandledPatchException", "");
        pOVar2 = DINFPBKKGJI.ExceptionObject as Exception;
        if ((pOVar2) != (null))
        {
            pSVar3 = string.Concat("[UnHandledException_Handler] ", pOVar2.Message);
            pSVar4 = string.Concat("\n", pOVar2.StackTrace);
            UtilityClass.DeviceTestLogger(pSVar3, pSVar4);
            return;
        }
        pSVar3 = "Called UnHandledPatchException Exception: no ExceptionObject provided.";
        pSVar4 = "";
        UtilityClass.DeviceTestLogger(pSVar3, pSVar4);
        return;
    }

    private void SceneLoaded(Scene JLNHJOIDLFH, LoadSceneMode IJHHNJPDEMH)
    {
        int IPJKHGDPJFJ;
        string IBCMBJBAJOD;
        string LHHOMOBODPM;

        IPJKHGDPJFJ = JLNHJOIDLFH.buildIndex;
        IBCMBJBAJOD = JLNHJOIDLFH.name;
        LHHOMOBODPM = UtilityClass.StrFormat("SceneLoaded - bundle index ({0}), scene name({1})", IPJKHGDPJFJ, IBCMBJBAJOD);
        UtilityClass.DeviceTestLogger(LHHOMOBODPM, "");
        UPSceneManager._GGMMLBIPFII_k__BackingField = false;
        return;
    }

    public void onAuthV4SetProviderChangedListener(ResultAPI NOOCCCJJMLB, AuthV4.ProviderInfo IKAPKNLFCHK)
    {
        string MOBPMGIGFHI;

        MOBPMGIGFHI = NOOCCCJJMLB.toString();
        UtilityClass.DeviceTestLogger("Attempt to set provider list", MOBPMGIGFHI);
        if ((IKAPKNLFCHK) != (null))
        {
            HiveV4Info.ShowUISelectProvider(() => { });
            return;
        }
        return;
    }

    public IEnumerator CheckUpdate()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar2;
        UPSceneManager this_00;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if (((this_00._HHHPCDLDNOP_k__BackingField) == UPSceneManager.SceneType.Lobby) && !IsExclusive)
                {
                    this_00.CheckRefreshMidNight(false);
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00.UpdateNextRefreshTime();
            }
            pWVar2 = this_00.LHMCCDDIIOJ;
            DKPPOLODFOJ = 1;
            HNDLHAEMIJF = pWVar2;
            yield return HNDLHAEMIJF; continue;
        }
        
    }

    public bool CheckRefreshMidNight(bool HCMACLEFAAB)
    {
        bool bVar1;
        DateTime d2;
        NetworkManager this_00;
        HttpData_SetRefreshServerInfo BMNGCPCMGPJ;
        Action<Transform> this_01;
        DateTime d1;
        double dVar2;
        TimeSpan TStack_38;

        d1 = this._HNINDLMLJOL_k__BackingField;
        d2 = ServerTimeInfo.GetServerCurrentTime(true);
        TStack_38 = d1 - d2;
        dVar2 = TStack_38.Seconds;
        if ((dVar2) <= (-(1.0)))
        {
            UtilityClass.DeviceTestLogger("CheckRefreshMidNight midnight has passed", "");
            this_00 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_00.SendPacket<HttpData_SetRefreshServerInfo>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
            {
                bool bVar2;
                UserInfo pUVar3;
                object pUVar4;
                WorldBossAttackManager this_00;
                WorldBossAttackManager.WorldBossAttackSeasonObj uStack_c8;
                UIManager pUVar6;
                BaseMainUI x;
                Dictionary<eSUB_UI, BaseSubUI> this_01;
                bool uVar7;
                UnityEngine.Object x_00;
                BaseSubUI this_02;
                GameObject this_03;
                BaseSubUI plVar8;
                Dictionary<UIManager.eSUB_UI, BaseSubUI>.Enumerator auStack_68;
                KeyValuePair<UIManager.eSUB_UI, BaseSubUI> auVar9;

                pUVar3 = UserInfo.Instance;
                pUVar3.SetDungeonEnterLimit(IHDIMAPMCNH);
                pUVar3 = UserInfo.Instance;
                pUVar3.SetShopObjList(IHDIMAPMCNH);
                bVar2 = IHDIMAPMCNH.ContainsKey("world_boss_attack_info");
                if (bVar2)
                {
                    pUVar4 = IHDIMAPMCNH["world_boss_attack_info"];
                    if (pUVar4 != null)
                    {
                        this_00 = WorldBossAttackManager.Instance;
                        var method_00 = IHDIMAPMCNH["world_boss_attack_info"] as Dictionary<string, object>;
                        uStack_c8 = this_00.ParseWorldBossAttackSeasonObj(method_00);
                    }
                }
                this.UpdateNextRefreshTime();
                pUVar6 = UIManager.Instance;
                x = pUVar6.GetCurrentMainUI();
                bVar2 = x != null;
                if (bVar2)
                {
                    x.OnRefreshMidNight();
                }
                pUVar6 = UIManager.Instance;
                this_01 = pUVar6.GetSubUIDictionary();
                auStack_68 = this_01.GetEnumerator();
                uVar7 = auStack_68.MoveNext();
                do
                {
                    if (!uVar7)
                    {
                        return;
                    }
                    auVar9 = auStack_68.Current;
                    x_00 = auVar9.Value;
                    bVar2 = x_00 != null;
                    if (bVar2)
                    {
                        auVar9 = auStack_68.Current;
                        this_02 = auVar9.Value;
                        this_03 = this_02.gameObject;
                        bVar2 = this_03.activeSelf;
                        if (bVar2)
                        {
                            auVar9 = auStack_68.Current;
                            plVar8 = auVar9.Value;
                            plVar8.OnRefreshMidNight();
                        }
                    }
                    uVar7 = auStack_68.MoveNext();
                } while (true);
            }, HCMACLEFAAB);
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void UpdateNextRefreshTime()
    {
        DateTime d2;
        EGAME_SERVER GVar4;
        DateTime d1;
        NetworkManager this_00;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        string MOBPMGIGFHI;
        EGAME_SERVER local_4c;
        DateTime local_48;
        DateTime local_40;
        TimeSpan local_38;
        DateTime local_28;

        local_28 = ServerTimeInfo.GetServerCurrentTime(true);
        local_48 = new(local_28.Year, local_28.Month, local_28.Day, 0, 0, 0);
        local_40 = local_48;
        d1 = local_40 + TimeSpan.FromDays(1);
        d2 = local_28;
        this._HNINDLMLJOL_k__BackingField = d1;
        local_38 = d1 - d2;
        this_00 = NetworkManager.Instance;
        GVar4 = this_00.GameServerType;
        local_4c = GVar4;
        IPJKHGDPJFJ = local_4c.ToString();
        IBCMBJBAJOD = local_28.ToString("yyyy-MM-dd HH:mm:ss");
        FJIFEIABLFE = local_38.ToString();
        MOBPMGIGFHI = UtilityClass.StrFormat("GameServerType:{0} | GameDateTime:{1} | RemainTimeToMidNight:{2}", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE);
        UtilityClass.DeviceTestLogger("SceneManager UpdateNextRefreshTime", MOBPMGIGFHI);
        return;
    }

    public void LoadSceneLobbyOther(string MIKHKKCGIMP, Action CEHDOIIFLBC)
    {
        UPResourceManager this_01;
        IEnumerator routine;

        this_01 = UPResourceManager.Instance;
        this_01.CheckOverAssetsOnMemory();
        routine = this.LoadSceneAsync("Change", () =>
        {
            EDevicePerformanceType GVar1;
            UPResourceManager this_00;
            IEnumerator routine;

            GVar1 = DeviceInfo.GetDeviceMemoryType();
            if ((GVar1) < (GameDefine.EDevicePerformanceType.Low))
            {
                this_00 = UPResourceManager.Instance;
                this_00.ClearMemoryAndResource();
            }
            routine = this.LoadSceneAsync(MIKHKKCGIMP, () =>
            {
                if ((CEHDOIIFLBC) != (null))
                {
                    CEHDOIIFLBC.Invoke();
                    return;
                }
            });
            this.StartCoroutine(routine);
            return;
        });
        this.StartCoroutine(routine);
        return;
    }

    public void LoadPlayScene(string MIKHKKCGIMP, Action CEHDOIIFLBC)
    {
        SceneType iVar1;
        UPResourceManager this_01;
        IEnumerator routine;

        this_01 = UPResourceManager.Instance;
        this_01.CheckOverAssetsOnMemory();
        iVar1 = this._HHHPCDLDNOP_k__BackingField;
        this._HHHPCDLDNOP_k__BackingField = SceneType.Battle;
        this.DCLNBFFHNEK = iVar1;
        routine = this.LoadSceneAsync("Change", () =>
        {
            EDevicePerformanceType GVar1;
            UPResourceManager this_00;
            IEnumerator routine;

            GVar1 = DeviceInfo.GetDeviceMemoryType();
            if ((GVar1) < (GameDefine.EDevicePerformanceType.Normal))
            {
                this_00 = UPResourceManager.Instance;
                this_00.ClearMemoryAndResource();
            }

            routine = this.LoadSceneAsync(MIKHKKCGIMP, () =>
            {
                bool bVar1;
                GameDefine.ESTAGE_TYPE GVar2;
                GameInfo this_00;
                RealTimePvPManager this_01;
                TimeController this_02;
                IEnumerator routine;

                this._KLKFKHIODIG_k__BackingField = SceneType.Battle;
                this.SceneChanged(UPSceneManager.SceneType.Battle);
                this_00 = GameInfo.Instance;
                GVar2 = this_00.GetStageType();
                if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    this_01 = RealTimePvPManager.Instance;
                    bVar1 = this_01.GetDoingSynchronization();
                    if (bVar1)
                    {
                        this_02 = TimeController.Instance;
                        this_02.SetFastMode(true);
                    }
                }
                if (CEHDOIIFLBC != (null))
                {
                    CEHDOIIFLBC.Invoke();
                }
                if ((this._HHHPCDLDNOP_k__BackingField) == SceneType.Battle)
                {
                    if ((this.LDAMCNHHLOH) != (false))
                    {
                        routine = this.CoroutineGameStart();
                        this.StartCoroutine(routine);
                        return;
                    }
                }
                return;
            });
            this.StartCoroutine(routine);
            return;
        });
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator CoroutineGameStart()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSecondsRealtime this_00;
        UIManager this_01;
        UPSceneManager this_02;
        AssetBundle x;
        float fVar2;
        float GKPDDKJCDHD = 1.0f;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                Time.timeScale = GKPDDKJCDHD;
                this_02.LDAMCNHHLOH = false;
                this_02.GameStart(true);
                this_01 = UIManager.Instance;
                this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                x = this_02.BCNHBBFEDCM;
                bVar1 = x != null;
                if (bVar1)
                {
                    this_02.BCNHBBFEDCM.Unload(true);
                    this_02.BCNHBBFEDCM = null;
                }
                fVar2 = Time.timeScale;
                GKPDDKJCDHD = fVar2;
                Time.timeScale = 0.0001f;
                this_00 = new(1.0f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}
