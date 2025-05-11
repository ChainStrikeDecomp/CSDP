using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Experimental;
using static UnityEngine.Application;

public class UPSceneManager : MonoSingletonT<UPSceneManager>
{
    private SceneType DCLNBFFHNEK;
    private Fading MEPPHPJJEOP;
    private AssetBundle BCNHBBFEDCM;
    private float MMECLOILOIJ;
    private WaitForSeconds MNFMKJOMONH;
    private WaitForSeconds LHMCCDDIIOJ;
    private DateTime _HNINDLMLJOL_k__BackingField;
    private SceneType _HHHPCDLDNOP_k__BackingField;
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
        Action this_07;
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
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.MessageBox);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.MessageBox_HighDepth);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.Loading_Server);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.Fading);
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
        }, 0.1, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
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
                    if ((PIMCCONDLBI) != (UI_MessageBox_Action__Enum_OKorNO))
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
}
