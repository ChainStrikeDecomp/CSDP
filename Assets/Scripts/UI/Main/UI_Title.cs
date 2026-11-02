using hive;
using Quest;
using SimpleDiskUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;

public class UI_Title : BaseMainUI
{
    private const float CKBLECDPPDI = 5f;
    private const float DBIOGLMHDBM = 47f;
    private const float IPDFKGILPBI = 41f;
    private Transform JLHIHEJMIAM;
    private Transform FNAMHGCOJLM;
    private UILabel ODEKGJMHNBN;
    private UISprite OHEFADAIDCL;
    private UIButton MJGNDHMPOFM;
    private UILabel ECIOCIAMDPL;
    private GameObject IKEOOINJFPJ;
    private UIProgressBar OBDMCCCDIFN;
    private UIProgressBar OPOHODLPIPL;
    private UILabel NLKNMCLJBAE;
    private UILabel IPPJLFDHDHD;
    private GameObject JKKIEBEPAPP;
    private UIProgressBar AKCJFJDEMDA;
    private UIProgressBar HCMMPJHLDDE;
    private UILabel NLHEGMBDPOO;
    private UILabel IJPJLLMOPAL;
    private UILabel EDKCNIHIAFE;
    private UIToggle EKPGEHACNFP;
    private List<object> LDBGMMNJDKE;
    private Vector3 KFGCOHEJOIN;
    private Vector3 KOPLMBODELC;
    private TweenPosition GADPCIINBCC;
    private GameObject IIJIAHMEHLK;
    private bool _PBDPDHNAFFF_k__BackingField;
    private bool _JEEKCDOFJBD_k__BackingField;

    public enum eSTATE
    {
        NONE = 0,
        HIVE_MODULE_INIT = 1,
        SERVER_SELECTION = 2,
        CHECK_MAINTENANCE = 3,
        INIT_PATCH = 4,
        OLD_PATCH = 5,
        NEW_PATCH = 6,
        END_PATCH = 7,
        PREPARE_GAME = 8,
        TOUCH_TO_SCREEN = 9,
        SELECT_LOGIN_TYPE = 10,
        SELECT_NICK_NAME = 11,
        LOGIN = 12
    }

    public override void Awake()
    {
        TableManager this_00;
        UIManager this_01;
        UPSceneManager this_02;

        this_00 = TableManager.Instance;
        this_00.Start_Load_ClientTableData();
        this.Awake_Common();
        this.Awake_Dev();
        this.Awake_Hive();
        this.Awake_Gyro_Background();
        Flag.IsGameLogined = false;
        Flag.NextTutorialID = 0;
        this_01 = UIManager.Instance;
        this_01.SettingDeviceScreen();
        base.Awake();
        this_02 = UPSceneManager.Instance;
        this_02.EndFade(null, 0.5f);
        return;
    }

    public void Awake_Common()
    {
        bool bVar2;
        Transform pTVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager this_00;
        string pSVar6;
        string pSVar7;
        GameObject pGVar8;
        UIProgressBar pUVar9;
        UISprite AFGHGGHIJIN;
        GameInfo this_01;
        string ppSVar12;
        GameDefine.ELANGUAGE_TYPE uStack_44;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Group_Common");
        pTVar4 = pTVar3.Find("CopyRight");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        pSVar6 = this_00.GetDescription("copyright0001");
        pSVar7 = UPVersionInfo.AppVersion;
        pSVar6 = UtilityClass.StrFormat(pSVar6, pSVar7);
        pUVar5.text = pSVar6;
        pGVar8 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, true);
        pTVar4 = pTVar3.Find("ProcessingText");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.ODEKGJMHNBN = pUVar5;
        pGVar8 = pUVar5.gameObject;
        pGVar8.SetActive(false);
        this.SetProcessingText(String.Empty);
        pTVar4 = pTVar3.Find("Gauge_Patch");
        pGVar8 = pTVar4.gameObject;
        this.IKEOOINJFPJ = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = pTVar3.Find("Gauge_Patch/progressbar_Base/progressbar");
        pUVar9 = pTVar4.GetComponent<UIProgressBar>();
        this.OBDMCCCDIFN = pUVar9;
        pTVar4 = pTVar3.Find("Gauge_Patch/progressbar_Sub/progressbar");
        pUVar9 = pTVar4.GetComponent<UIProgressBar>();
        this.OPOHODLPIPL = pUVar9;
        pTVar4 = pTVar3.Find("Gauge_Patch/progressbar_Sub/Label_Desc");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.NLKNMCLJBAE = pUVar5;
        pUVar5.text = String.Empty;
        pTVar4 = pTVar3.Find("Gauge_Patch/progressbar_Sub/Label_Per");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.IPPJLFDHDHD = pUVar5;
        pTVar4 = pTVar3.Find("Gauge_Loading");
        pGVar8 = pTVar4.gameObject;
        this.JKKIEBEPAPP = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = pTVar3.Find("Gauge_Loading/progressbar_Base/progressbar");
        pUVar9 = pTVar4.GetComponent<UIProgressBar>();
        this.AKCJFJDEMDA = pUVar9;
        pUVar9.value = 0.0f;
        pTVar4 = this.AKCJFJDEMDA.transform;
        pTVar4 = pTVar4.parent;
        pGVar8 = pTVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, true);
        pTVar4 = pTVar3.Find("Gauge_Loading/progressbar_Sub/progressbar");
        pUVar9 = pTVar4.GetComponent<UIProgressBar>();
        this.HCMMPJHLDDE = pUVar9;
        pUVar9.value = 0.0f;
        pTVar4 = this.HCMMPJHLDDE.transform;
        pTVar4 = pTVar4.parent;
        pGVar8 = pTVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, true);
        pTVar4 = pTVar3.Find("Label_ServerInfo");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.EDKCNIHIAFE = pUVar5;
        pGVar8 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar4 = pTVar3.Find("VersionText");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.NLHEGMBDPOO = pUVar5;
        pGVar8 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar3 = pTVar3.Find("GameTitle");
        AFGHGGHIJIN = pTVar3.GetComponent<UISprite>();
        this_01 = GameInfo.Instance;
        pSVar6 = this_01.CurrentLanguage;
        uStack_44 = GameDefine.ELANGUAGE_TYPE.Korean;
        pSVar7 = uStack_44.ToString();
        bVar2 = pSVar6.Equals(pSVar7);
        if (bVar2)
        {
            ppSVar12 = "Remain/UI/Atlas/atlas_patch_image03_A#logo_kor";
        }
        else
        {
            uStack_44 = GameDefine.ELANGUAGE_TYPE.Japanese;
            bVar2 = pSVar6.Equals(pSVar7);
            if (bVar2)
            {
                ppSVar12 = "Remain/UI/Atlas/atlas_patch_image02_A#logo_jpn";
            }
            else
            {
                uStack_44 = GameDefine.ELANGUAGE_TYPE.ChineseSimplified;
                bVar2 = pSVar6.Equals(pSVar7);
                if (bVar2)
                {
                    ppSVar12 = "Remain/UI/Atlas/atlas_patch_image04_A#logo_zhcn";
                }
                else
                {
                    uStack_44 = GameDefine.ELANGUAGE_TYPE.ChineseTraditional;
                    bVar2 = pSVar6.Equals(pSVar7);
                    if (bVar2)
                    {
                        ppSVar12 = "Remain/UI/Atlas/atlas_patch_image05_A#logo_zhtw";
                    }
                    else
                    {
                        ppSVar12 = "Remain/UI/Atlas/atlas_patch_image01_A#logo_eng";
                    }
                }
            }
        }
        UIUtilityClass.SetSprite(ppSVar12, AFGHGGHIJIN);
        return;
    }

    public void SetProcessingText(string NNAHIDHNOAG)
    {
        bool bVar2;
        GameDefine.EDevicePerformanceType GVar3;
        UPResourceManager this_00;
        GameObject pGVar4;
        UILabel pUVar5;

        GVar3 = DeviceInfo.GetDeviceMemoryType();
        if ((GVar3) < (GameDefine.EDevicePerformanceType.Normal))
        {
            this_00 = UPResourceManager.Instance;
            this_00.ClearMemoryAndResource();
        }
        bVar2 = string.IsNullOrEmpty(NNAHIDHNOAG);
        pUVar5 = this.ODEKGJMHNBN;
        if (bVar2)
        {
            bVar2 = pUVar5 != null;
            if (!(bVar2))
            {
                return;
            }
            pGVar4 = this.ODEKGJMHNBN.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pUVar5 = this.ODEKGJMHNBN;
            NNAHIDHNOAG = String.Empty;
        }
        else
        {
            bVar2 = pUVar5 != null;
            if (!(bVar2))
            {
                return;
            }
            pGVar4 = this.ODEKGJMHNBN.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
            pUVar5 = this.ODEKGJMHNBN;
        }
        pUVar5.text = NNAHIDHNOAG;
        return;
    }

    public void Awake_Dev()
    {
        Transform pTVar1;
        UIButton pUVar2;
        GameObject pGVar4;
        List<EventDelegate> pLVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Group_Dev");
        this.JLHIHEJMIAM = pTVar1;
        pTVar1 = pTVar1.Find("Button_OtherLogin");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar2.onClick;
        EventDelegate.Set(pLVar5, OnClick_OtherLogin);
        pGVar4 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar1 = this.JLHIHEJMIAM.Find("Button_Development_Account_Init");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar2.onClick;
        EventDelegate.Set(pLVar5, () => ResetAccount(true));
        pGVar4 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar1 = this.JLHIHEJMIAM.Find("Button_Normal_Account_Init");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar2.onClick;
        EventDelegate.Set(pLVar5, () => ResetAccount(false));
        pGVar4 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar1 = this.JLHIHEJMIAM.Find("Button_Login");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar5 = pUVar2.onClick;
        EventDelegate.Set(pLVar5, OnClick_LoginNormal);
        pGVar4 = pUVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar1 = this.JLHIHEJMIAM.Find("Button_Login_Dev");
        pGVar4 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public void OnClick_OtherLogin()
    {
        LocalPlayerData.Clear(LocalPlayerData.Type.ID);
        this.ShowInputId();
        return;
    }

    public void ShowInputId()
    {
        UIManager this_00;
        UI_InputId this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_InputId) as UI_InputId;
        this_01.Init(() =>
        {
            this.SetState(eSTATE.SELECT_LOGIN_TYPE);
        });
    }

    public void OnClick_LoginNormal()
    {
        this.SetState(eSTATE.LOGIN);
        return;
    }

    public void ShowRetryMessagebox(int NLIBLALIJLA, int MCPHJNEHNDK, eSTATE HLEFALDKLEJ)
    {
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        CommonMessageBox this_01;
        TableManager pTVar1;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;
        int iStack_48;
        int iStack_44;

        AACDGMKJPIM = String.Empty;
        if (((NLIBLALIJLA) != (0)) && ((MCPHJNEHNDK) != (0)))
        {
            iStack_44 = NLIBLALIJLA;
            IPJKHGDPJFJ = iStack_44.ToString();
            iStack_48 = Mathf.Abs(MCPHJNEHNDK);
            IBCMBJBAJOD = iStack_48.ToString();
            AACDGMKJPIM = UtilityClass.StrFormat("{0}{1:D3}", IPJKHGDPJFJ, IBCMBJBAJOD);
        }
        this_01 = CommonMessageBox.Instance;
        pTVar1 = TableManager.Instance;
        NIALLLEJJJA = pTVar1.GetDescription("common_msg0003");
        pTVar1 = TableManager.Instance;
        AHFAENKFOJE = pTVar1.GetDescription("common0003");
        this_01.ShowYesNo_1(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, "common0011", "common0012", (IHDIMAPMCNH) =>
        {
            RuntimePlatform RVar1;
            if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
            {
                this.SetState(HLEFALDKLEJ);
                return;
            }
            RVar1 = Application.platform;
            if (((RVar1) != (RuntimePlatform.Android)) && ((RVar1) != (RuntimePlatform.IPhonePlayer)))
            {
                Debug.Log("Unknown runtimeplatform during retry");
                return;
            }
            Application.Quit();
            return;
        });
        return;
    }

    public void SetHiveConfigue()
    {
        bool bVar1;
        ZoneType IFCEJPFBFAP;
        bVar1 = EditorGameOption.IsValidAccountSimulatorInEditor;
        if (bVar1)
        {
            return;
        }
        IFCEJPFBFAP = EditorGameOption.HiveServerZoneType;
        Configuration.setZone(IFCEJPFBFAP);
        Analytics.setEnableTracker(TrackingType.ADJUST, false);
        Analytics.setEnableTracker(TrackingType.SINGULAR, true);
        Configuration.setUseLog(false);
        HiveV4Info.SetEngagementListener();
        HiveV4Info.SetEngagementReady(false);
        return;
    }

    public void PrintProjectStartOptionState()
    {
        string pSVar2;
        bool auStack_28;
        ZoneType ZStack_24;

        UtilityClass.DeviceTestLogger("----------- Game Starting Option ------------", "");
        ZStack_24 = EditorGameOption.HiveServerZoneType;
        pSVar2 = ZStack_24.ToString();
        UtilityClass.DeviceTestLogger("Hive Server Zone", pSVar2);
        auStack_28 = EditorGameOption.IsValidTutorial;
        pSVar2 = auStack_28.ToString();
        UtilityClass.DeviceTestLogger("Use Tutorial", pSVar2);
        auStack_28 = EditorGameOption.UseCrashReporter;
        pSVar2 = auStack_28.ToString();
        UtilityClass.DeviceTestLogger("Use CrashReport", pSVar2);
        auStack_28 = EditorGameOption.IsValid_HiveModule;
        pSVar2 = auStack_28.ToString();
        UtilityClass.DeviceTestLogger("Enable Hive Module", pSVar2);
        auStack_28 = EditorGameOption.IsAbiMode;
        pSVar2 = auStack_28.ToString();
        UtilityClass.DeviceTestLogger("Enable Abi Mode", pSVar2);
        UtilityClass.DeviceTestLogger("------------------------------------------", "");
        return;
    }

    public void SetLoadingProgress(float JEFBFBMCNKI, float FJILJOGBAGA)
    {
        this.HCMMPJHLDDE.value = JEFBFBMCNKI;
        if ((FJILJOGBAGA) < (0.0))
        {
            return;
        }
        this.AKCJFJDEMDA.value = FJILJOGBAGA;
        return;
    }

    public void GyroInit()
    {
        bool value;
        Gyroscope this_00;
        Transform this_01;
        Vector3 VVar1;

        this_00 = Input.gyro;
        value = SystemInfo.supportsGyroscope;
        this_00.enabled = value;
        this._PBDPDHNAFFF_k__BackingField = value;
        this._JEEKCDOFJBD_k__BackingField = true;
        if (value)
        {
            this_01 = this.IIJIAHMEHLK.transform;
            VVar1 = this_01.localPosition;
            this.KFGCOHEJOIN.x = VVar1.x;
            this.KFGCOHEJOIN.y = VVar1.y;
            this.KFGCOHEJOIN.z = VVar1.z;
            this._JEEKCDOFJBD_k__BackingField = true;
        }
        return;
    }

    public void OnHiveCB_AuthV4SignIn_Auto(ResultAPI NOOCCCJJMLB, AuthV4.PlayerInfo KDGECNELKLF)
    {
        bool bVar1;
        RuntimePlatform FPLGEJNOGJI;
        int MCPHJNEHNDK;

        if ((NOOCCCJJMLB) == (null))
        {
            MCPHJNEHNDK = 1;
        }
        else
        {
            if ((NOOCCCJJMLB.errorCode) < (0))
            {
                this.TryExplicitLogin();
                return;
            }
            bVar1 = HiveV4Info.SetPlayerInfo(KDGECNELKLF);
            if (bVar1)
            {
                FPLGEJNOGJI = Application.platform;
                HiveV4Info.CheckValidMarketAccount(FPLGEJNOGJI, (FCEDIHAGPFE) =>
                {
                    if (FCEDIHAGPFE)
                    {
                        SetState(eSTATE.TOUCH_TO_SCREEN);
                    }
                });
                return;
            }
            MCPHJNEHNDK = 2;
        }
        this.ShowRetryMessagebox(0x1f, MCPHJNEHNDK, UI_Title.eSTATE.SERVER_SELECTION);
        return;
    }

    public void SetState(eSTATE DJGCFHHJPLL)
    {
        bool bVar2;
        GameDefine.EGAME_SERVER GVar3;
        NetworkManager.ServerType LFEDPDGKNNK;
        AuthV4.ProviderType NCPMFIEDBCB;
        RuntimePlatform RVar4;
        List<AuthV4.ProviderType> this_01;
        GameObject pGVar8;
        NetworkManager pNVar10;
        IEnumerator pIVar11;
        UIManager pUVar12;
        UI_InputNickName this_04;
        AuthV4.PlayerInfo PHCIOFDAIAM;
        UI_Start_Server_Popup this_07;
        TableManager this_08;
        UPSceneManager this_09;
        object pOVar15;
        object IBCMBJBAJOD;
        AuthV4.onAuthV4SignIn this_10;
        CommonMessageBox this_11;
        string pSVar16;
        eSTATE UVar17;
        int NLIBLALIJLA;
        bool auStack_54;
        eSTATE UStack_4c;
        RuntimePlatform uStack_48;
        string pMVar6;

        UStack_4c = DJGCFHHJPLL;
        pMVar6 = UStack_4c.ToString();
        UtilityClass.DeviceTestLogger("Title State", pMVar6);
        switch (UStack_4c)
        {
            case eSTATE.HIVE_MODULE_INIT:
                pNVar10 = NetworkManager.Instance;
                pMVar6 = null;
                bVar2 = pNVar10.CheckNetworkState();
                if (!(bVar2))
                {
                    NLIBLALIJLA = 10;
                    UVar17 = eSTATE.HIVE_MODULE_INIT;
                    this.ShowRetryMessagebox(NLIBLALIJLA, 1, UVar17);
                    return;
                }
                SetHiveConfigue();
                PrintProjectStartOptionState();
                pGVar8 = this.IKEOOINJFPJ;
                UtilityClass.SetActiveSafe(pGVar8, false);
                UtilityClass.SetActiveSafe(this.JKKIEBEPAPP, false);
                pMVar6 = "";
                this.SetProcessingText("");
                this.SetLoadingProgress(0.0f, 0.0f);
                HiveV4Info.Init();
                bVar2 = EditorGameOption.IsValidAccountSimulatorInEditor;
                if (!(bVar2))
                {
                    UtilityClass.DeviceTestLogger("AuthV4.setup called", "");
                    AuthV4.setup((NOOCCCJJMLB, JBIMPBCBKLC, ACHBPJJFJIJ, LBOEAHJPDGD) =>
                    {
                        string pSVar1;
                        object IPJKHGDPJFJ;
                        UPSceneManager PDEKLKOLGOG;
                        bool auStack_44;

                        if (((NOOCCCJJMLB) != (null)) && ((LBOEAHJPDGD) != (null)))
                        {
                            pSVar1 = NOOCCCJJMLB.toString();
                            UtilityClass.DeviceTestLogger("AuthV4.setup result", pSVar1);
                            auStack_44 = JBIMPBCBKLC;
                            IPJKHGDPJFJ = auStack_44.ToString();
                            pSVar1 = UtilityClass.StrFormat("isAutoSignIn({0}), did({1}), ", IPJKHGDPJFJ, ACHBPJJFJIJ);
                            UtilityClass.DeviceTestLogger("AuthV4.setup result info", pSVar1);
                            if ((NOOCCCJJMLB.errorCode) < (0))
                            {
                                this.ShowRetryMessagebox(0x28, (int) NOOCCCJJMLB.errorCode, eSTATE.HIVE_MODULE_INIT);
                            }
                            else
                            {
                                HiveV4Info.SetProviderList(LBOEAHJPDGD);
                                PDEKLKOLGOG = UPSceneManager.Instance;
                                AuthV4.setProviderChangedListener(PDEKLKOLGOG.onAuthV4SetProviderChangedListener);
                                this.SetState(eSTATE.SERVER_SELECTION);
                            }
                            return;
                        }
                        this.ShowRetryMessagebox(0x1e, 1, eSTATE.HIVE_MODULE_INIT);
                        return;
                    });
                    return;
                }
                this_01 = new();
                this_01.Add(AuthV4.ProviderType.HIVE);
                this_01.Add(AuthV4.ProviderType.FACEBOOK);
                this_01.Add(AuthV4.ProviderType.GOOGLE);
                HiveV4Info.SetProviderList(this_01);
                UVar17 = eSTATE.SERVER_SELECTION;
                SetState(UVar17);
                break;
            case eSTATE.SERVER_SELECTION:
                // this needs to be reset when the selected server changes.
                DecompDefine.Instance.ServiceUrl = string.Empty;
                State.IsLogined = false;
                HiveV4Info.StartSetting();
                pSVar16 = Application.persistentDataPath;
                UtilityClass.DeviceTestLogger("Application.persistentDataPath", pSVar16);
                pNVar10 = NetworkManager.Instance;
                pMVar6 = null;
                bVar2 = pNVar10.CheckNetworkState();
                if (!(bVar2))
                {
                    NLIBLALIJLA = 0xc;
                    UVar17 = eSTATE.SERVER_SELECTION;
                    ShowRetryMessagebox(NLIBLALIJLA, 1, UVar17);
                    return;
                }
                bVar2 = HiveV4Info.IsIP_China;
                if (bVar2)
                {
                    pNVar10 = NetworkManager.Instance;
                    GVar3 = pNVar10.GameServerType;
                    if (GVar3 != GameDefine.EGAME_SERVER.CHINA)
                    {
                        pNVar10 = NetworkManager.Instance;
                        GVar3 = pNVar10.GameServerType;
                        if (GVar3 != GameDefine.EGAME_SERVER.NONE)
                        {
                            bVar2 = EditorGameOption.IsValid_HiveModule;
                            if ((bVar2) && AuthV4.isAutoSignIn())
                            {
                                UtilityClass.DeviceTestLogger("called signOut", "");
                                AuthV4.signOut((NOOCCCJJMLB) =>
                                {
                                    string MOBPMGIGFHI;
                                    NetworkManager this_00;
                                    UPSceneManager this_01;

                                    MOBPMGIGFHI = NOOCCCJJMLB.toString();
                                    UtilityClass.DeviceTestLogger("called signOut", MOBPMGIGFHI);
                                    this_00 = NetworkManager.Instance;
                                    this_00.GameServerType = GameDefine.EGAME_SERVER.NONE;
                                    HiveV4Info.IsShowIDPList = true;
                                    LocalPlayerData.ResetLocalDataByAccount();
                                    this_01 = UPSceneManager.Instance;
                                    this_01.GameStart(true);
                                    return;
                                });
                                return;
                            }
                            pNVar10 = NetworkManager.Instance;
                            if ((pNVar10) != (null))
                            {
                                pNVar10.GameServerType = GameDefine.EGAME_SERVER.NONE;
                                HiveV4Info.IsShowIDPList = true;
                                LocalPlayerData.ResetLocalDataByAccount();
                                this_09 = UPSceneManager.Instance;
                                if ((this_09) != (null))
                                {
                                    this_09.GameStart(true);
                                    return;
                                }
                            }
                        }
                    }
                    bVar2 = true;
                    pMVar6 = null;
                    HiveV4Info.IsBlockCreateGuestUser = bVar2;
                }
                else
                {
                    bVar2 = HiveV4Info.IsShowIDPList;
                    if (!(bVar2))
                    {
                        bVar2 = false;
                        pMVar6 = null;
                        HiveV4Info.IsBlockCreateGuestUser = bVar2;
                    }
                }
                this.GyroInit();
                HiveV4Info.SetHiveLanguage();
                pNVar10 = NetworkManager.Instance;
                bVar2 = pNVar10.CanSelectGameServerType;
                if (bVar2)
                {
                    pUVar12 = UIManager.Instance;
                    this_07 = pUVar12.CreateSubUI(UIManager.eSUB_UI.UI_Start_Server_Popup) as UI_Start_Server_Popup;
                    bVar2 = this_07 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    if ((this_07) != (null))
                    {
                        this_07.Show(() =>
                        {
                            bool bVar1;
                            NetworkManager.ServerType LFEDPDGKNNK;
                            NetworkManager this_00;
                            TableManager this_01;
                            eSTATE DJGCFHHJPLL;

                            LFEDPDGKNNK = EditorGameOption.ServerType;
                            this_00 = NetworkManager.Instance;
                            this_00.Init();
                            HiveV4Info.SetHiveServerInfo(LFEDPDGKNNK);
                            this_01 = TableManager.Instance;
                            bVar1 = this_01.IsBlockedFunctionControl("109001");
                            if (bVar1)
                            {
                                DJGCFHHJPLL = eSTATE.INIT_PATCH;
                            }
                            else
                            {
                                DJGCFHHJPLL = eSTATE.CHECK_MAINTENANCE;
                            }
                            NetworkManager.Instance.SendPacket<HttpData_GetGameUrls>(new(EditorGameOption.ServerType), (response) =>
                            {
                                DecompDefine.Instance.AuthUrl = response["auth_url"] as string;
                                DecompDefine.Instance.PromotionUrl = response["promotion_url"] as string;
                                DecompDefine.Instance.ServiceUrl = response["service_url"] as string;
                                DecompDefine.Instance.CdnUrl = response["cdn_url"] as string;
                                DecompDefine.Instance.ReportUrl = response["report_url"] as string;
                                DecompDefine.Instance.ChatWebUrl = response["chat_web_url"] as string;

                                SetState(DJGCFHHJPLL);
                            }, false);
                            return;
                        });
                        return;
                    }
                }
                LFEDPDGKNNK = EditorGameOption.ServerType;
                pNVar10 = NetworkManager.Instance;
                pNVar10.Init();
                HiveV4Info.SetHiveServerInfo(LFEDPDGKNNK);
                this_08 = TableManager.Instance;
                bVar2 = this_08.IsBlockedFunctionControl("109001");
                if (bVar2)
                {
                    UVar17 = eSTATE.INIT_PATCH;
                }
                else
                {
                    UVar17 = eSTATE.CHECK_MAINTENANCE;
                }
#if CSDP_EXTEND_URLS
                NetworkManager.Instance.SendPacket<HttpData_GetGameUrls>(new(EditorGameOption.ServerType), (response) =>
                {
                    DecompDefine.Instance.AuthUrl = response["auth_url"] as string;
                    DecompDefine.Instance.PromotionUrl = response["promotion_url"] as string;
                    DecompDefine.Instance.ServiceUrl = response["service_url"] as string;
                    DecompDefine.Instance.CdnUrl = response["cdn_url"] as string;
                    DecompDefine.Instance.ReportUrl = response["report_url"] as string;
                    DecompDefine.Instance.ChatWebUrl = response["chat_web_url"] as string;

                    SetState(UVar17);
                }, false);
#else
                SetState(UVar17);
#endif
                break;
            case eSTATE.CHECK_MAINTENANCE:
                bVar2 = EditorGameOption.IsValid_HiveModule;
                if (bVar2)
                {
                    UtilityClass.DeviceTestLogger("hive checkMaintenance called", "");
                    AuthV4.checkMaintenance(true, (NOOCCCJJMLB, HKAAIBDODHA) =>
                    {
                        UtilityClass.DeviceTestLogger("hive checkMaintenance result", NOOCCCJJMLB.toString());
                        if (-1 < (int) NOOCCCJJMLB.errorCode)
                        {
                            SetState(eSTATE.INIT_PATCH);
                            return;
                        }
                        ShowRetryMessagebox(0x29, (int) NOOCCCJJMLB.errorCode, eSTATE.SERVER_SELECTION);
                    });
                }
                break;
            case eSTATE.INIT_PATCH:
                bVar2 = EditorGameOption.IsValid_HiveModule;
                if (bVar2)
                {
                    pGVar8 = this.FNAMHGCOJLM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pIVar11 = this.UpdateNetworkState();
                    this.StartCoroutine(pIVar11);
                    bVar2 = EditorGameOption.IsLoadCdn;
                    if (bVar2)
                    {
                        UVar17 = eSTATE.NEW_PATCH;
                        SetState(UVar17);
                        break;
                    }
                }
                else
                {
                    bVar2 = EditorGameOption.IsLoadCdn;
                    if (bVar2)
                    {
                        UVar17 = eSTATE.NEW_PATCH;
                        SetState(UVar17);
                        break;
                    }
                    pGVar8 = this.JKKIEBEPAPP;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                }
                UVar17 = eSTATE.OLD_PATCH;
                SetState(UVar17);
                break;
            case eSTATE.OLD_PATCH:
                this.SetProcessingText("[Dev] Table asset loading starts now.");
                pIVar11 = this.StartLoadingAssetTables();
                StartCoroutine(pIVar11);
                break;
            case eSTATE.NEW_PATCH:
                PHelper.CheckPatch(PatchEventHandler);
                break;
            case eSTATE.END_PATCH:
                this.SetProcessingText("");
                pGVar8 = this.IKEOOINJFPJ;
                UtilityClass.SetActiveSafe(pGVar8, false);
                bVar2 = EditorGameOption.IsBattleToolMode;
                if ((bVar2) || EditorGameOption.IsReplayMode)
                {
                    UVar17 = eSTATE.LOGIN;
                }
                else
                {
                    UVar17 = eSTATE.PREPARE_GAME;
                }
                SetState(UVar17);
                break;
            case eSTATE.PREPARE_GAME:
                pIVar11 = this.PreLoadResources();
                this.StartCoroutine(pIVar11);
                break;
            case eSTATE.TOUCH_TO_SCREEN:
                bVar2 = EditorGameOption.IsValid_HiveModule;
                if (bVar2)
                {
                    pSVar16 = PromotionType.BANNER.ToString();
                    UtilityClass.DeviceTestLogger("called showPromotion", pSVar16);
                    Promotion.showPromotion(PromotionType.BANNER, false, (NOOCCCJJMLB, PLILONFOCFF) =>
                    {
                        string MOBPMGIGFHI;
                        GameObject pGVar1;

                        MOBPMGIGFHI = NOOCCCJJMLB.toString();
                        UtilityClass.DeviceTestLogger("responsed showPromotion", MOBPMGIGFHI);
                        pGVar1 = this.FNAMHGCOJLM.gameObject;
                        UtilityClass.SetActiveSafe(pGVar1, true);
                        pGVar1 = this.MJGNDHMPOFM.gameObject;
                        UtilityClass.SetActiveSafe(pGVar1, true);
                        pGVar1 = this.ECIOCIAMDPL.gameObject;
                        UtilityClass.SetActiveSafe(pGVar1, true);
                        if ((this._PBDPDHNAFFF_k__BackingField) != (false))
                        {
                            this.GyroReset(false);
                            return;
                        }
                        return;
                    });
                }
                else
                {
                    pGVar8 = this.FNAMHGCOJLM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pGVar8 = this.MJGNDHMPOFM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pGVar8 = this.ECIOCIAMDPL.gameObject;
                    pMVar6 = null;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    if ((this._PBDPDHNAFFF_k__BackingField) != (false))
                    {
                        this.GyroReset(false);
                    }
                }
                break;
            case eSTATE.SELECT_LOGIN_TYPE:
                pGVar8 = this.JKKIEBEPAPP;
                UtilityClass.SetActiveSafe(pGVar8, false);
                pUVar12 = UIManager.Instance;
                pUVar12.DeleteSubUI(UIManager.eSUB_UI.UI_InputId);
                pNVar10 = NetworkManager.Instance;
                pMVar6 = null;
                bVar2 = pNVar10.CheckNetworkState();
                if (!(bVar2))
                {
                    NLIBLALIJLA = 0xd;
                    UVar17 = eSTATE.SELECT_LOGIN_TYPE;
                    ShowRetryMessagebox(NLIBLALIJLA, 1, UVar17);
                    return;
                }
                bVar2 = EditorGameOption.IsValidAccountSimulatorInEditor;
                if (bVar2)
                {
                    bVar2 = HiveV4Info.IsShowIDPList;
                    if (bVar2)
                    {
                        this.TryExplicitLogin();
                        return;
                    }
                }
                else
                {
                    bVar2 = EditorGameOption.IsValid_HiveModule;
                    if (!(bVar2))
                    {
                        if ((this.JLHIHEJMIAM) != (null))
                        {
                            pGVar8 = this.JLHIHEJMIAM.gameObject;
                            UtilityClass.SetActiveSafe(pGVar8, true);
                            return;
                        }
                    }
                    bVar2 = HiveV4Info.HasIDPList;
                    if (!(bVar2))
                    {
                        NLIBLALIJLA = 0x21;
                        UVar17 = eSTATE.HIVE_MODULE_INIT;
                        ShowRetryMessagebox(NLIBLALIJLA, 1, UVar17);
                        return;
                    }
                    bVar2 = HiveV4Info.IsChangedGameServer;
                    if (!(bVar2))
                    {
                        bVar2 = AuthV4.isAutoSignIn();
                        pOVar15 = bVar2.ToString();
                        auStack_54 = HiveV4Info.IsShowIDPList;
                        IBCMBJBAJOD = auStack_54.ToString();
                        pMVar6 = UtilityClass.StrFormat("isAutoSignIn:{0}, is_show_idp_list:{1}", pOVar15, IBCMBJBAJOD);
                        UtilityClass.DeviceTestLogger("HIVE Account Parameter States", pMVar6);
                        bVar2 = AuthV4.isAutoSignIn();
                        if (bVar2)
                        {
                            this_10 = OnHiveCB_AuthV4SignIn_Auto;
                            NCPMFIEDBCB = AuthV4.ProviderType.AUTO;
                        }
                        else
                        {
                            bVar2 = HiveV4Info.IsShowIDPList;
                            if (bVar2)
                            {
                                TryExplicitLogin();
                                return;
                            }
                            RVar4 = Application.platform;
                            if ((RVar4) == (RuntimePlatform.IPhonePlayer))
                            {
                                this_10 = OnHiveCB_AuthV4SignIn_Implicit;
                                NCPMFIEDBCB = AuthV4.ProviderType.APPLE;
                            }
                            else
                            {
                                if ((RVar4) != (RuntimePlatform.Android))
                                {
                                    this_11 = CommonMessageBox.Instance;
                                    uStack_48 = Application.platform;
                                    pOVar15 = uStack_48.ToString();
                                    pSVar16 = UtilityClass.StrFormat("Unknown signin with application platform {0}", pOVar15);
                                    if ((this_11) != (null))
                                    {
                                        this_11.ShowDebug(pSVar16, "");
                                        return;
                                    }
                                }
                                this_10 = OnHiveCB_AuthV4SignIn_Implicit;
                                NCPMFIEDBCB = AuthV4.ProviderType.GOOGLE;
                            }
                        }
                        AuthV4.signIn(NCPMFIEDBCB, this_10);
                        return;
                    }
                    HiveV4Info.IsChangedGameServer = false;
                    PHCIOFDAIAM = AuthV4.getPlayerInfo();
                    bVar2 = HiveV4Info.SetPlayerInfo(PHCIOFDAIAM);
                    if (!(bVar2))
                    {
                        UVar17 = eSTATE.HIVE_MODULE_INIT;
                        SetState(UVar17);
                        break;
                    }
                }
                UVar17 = eSTATE.TOUCH_TO_SCREEN;
                this.SetState(UVar17);
                break;
            case eSTATE.SELECT_NICK_NAME:
                pUVar12 = UIManager.Instance;
                this_04 = pUVar12.CreateSubUI(UIManager.eSUB_UI.UI_InputNickName) as UI_InputNickName;
                this_04.Init(StartGotoLobby);
                break;
            case eSTATE.LOGIN:
                bVar2 = EditorGameOption.IsValid_HiveModule;
                if ((bVar2) || EditorGameOption.IsValidAccountSimulatorInEditor)
                {
                    pGVar8 = this.MJGNDHMPOFM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, false);
                    pGVar8 = this.ECIOCIAMDPL.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, false);
                    HiveV4Info.InitMarket(() =>
                    {
                        NetworkManager this_00;
                        HttpData_Login BMNGCPCMGPJ;

                        this_00 = NetworkManager.Instance;
                        BMNGCPCMGPJ = new();
                        this_00.SendPacket<HttpData_Login>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
                        {
                            bool bVar3;
                            UserInfo pUVar4;
                            LoadingTimeProfiler pLVar5;
                            SystemOption this_00;
                            GameInfo pGVar6;
                            ChatManager pCVar7;
                            CommonMessageBox this_01;
                            List<object> pLVar8;
                            PvPManager this_02;
                            RealTimePvPManager this_03;
                            object value;
                            GameDefine.UserInfoObj GStack_128;

                            pUVar4 = UserInfo.Instance;
                            pUVar4.Init();
                            pLVar5 = LoadingTimeProfiler.Instance;
                            pLVar5.Init();
                            this_00 = SystemOption.Instance;
                            this_00.Init();
                            pUVar4 = UserInfo.Instance;
                            pUVar4.ParseAccountInfo(IHDIMAPMCNH);
                            pGVar6 = GameInfo.Instance;
                            pGVar6.UpdateStageClearedInformation();
                            pUVar4 = UserInfo.Instance;
                            pUVar4.SetCollectionStoryRewardCount(IHDIMAPMCNH);
                            pCVar7 = ChatManager.Instance;
                            pCVar7.Init();
                            pCVar7 = ChatManager.Instance;
                            pCVar7.ClearHistory();
                            this_01 = CommonMessageBox.Instance;
                            this_01.Init();
                            Manager.Parse(IHDIMAPMCNH);
                            Manager.ParseLimited(IHDIMAPMCNH);
                            pUVar4 = UserInfo.Instance;
                            GStack_128 = pUVar4.UserInfoObj;
                            Flag.IsGameLogined = (0) < (GStack_128.mUserId);
                            Flag.IsOpenning = false;
                            HiveV4Info.IsShowIDPList = false;
                            pLVar8 = IHDIMAPMCNH["tutorial_list"] as List<object>;
                            this.LDBGMMNJDKE = pLVar8;
                            pLVar5 = LoadingTimeProfiler.Instance;
                            pLVar5.ProfilingLoad("Title Scene!!");
                            pLVar5 = LoadingTimeProfiler.Instance;
                            pLVar5.ProfilingLoad("Title Scene!!");
                            pGVar6 = GameInfo.Instance;
                            pGVar6.InitGMSNoticeObj();
                            this_02 = PvPManager.Instance;
                            pLVar8 = IHDIMAPMCNH["battle_season_list"] as List<object>;
                            this_02.SetSeasons(pLVar8);
                            bVar3 = IHDIMAPMCNH.ContainsKey("real_time_list");
                            if (bVar3)
                            {
                                pLVar8 = IHDIMAPMCNH["real_time_list"] as List<object>;
                            }
                            else
                            {
                                pLVar8 = null;
                            }
                            this_03 = RealTimePvPManager.Instance;
                            this_03.SetOpenTimeList(pLVar8);
                            value = IHDIMAPMCNH["new_user"];
                            bVar3 = Convert.ToBoolean(value);
                            if (bVar3)
                            {
                                UtilityClass.DeviceTestLogger("Resetting local data for new user", "");
                                LocalPlayerData.ResetLocalDataByAccount();
                                pGVar6 = GameInfo.Instance;
                                pGVar6.Init();
                                this.SetState(eSTATE.SELECT_NICK_NAME);
                            }
                            else
                            {
                                this.StartGotoLobby();
                            }
                            return;
                        }, true);
                        return;
                    }, false);
                }
                else
                {
                    pGVar8 = this.JLHIHEJMIAM.gameObject;
                    pMVar6 = null;
                    UtilityClass.SetActiveSafe(pGVar8, false);
                    this.Login();
                }
                break;
        }
        return;
    }

    public void PatchEventHandler(Patch.Enum.State IINBFAGPPKF, object KMMBCADGIMN, object EEODNPGKBDI, object ODICDFOPJHL, object DIEIMAPCLDP, object KEDHDPLMHFG, object KHAOBCDNMPF)
    {
        string CNBCFCIFIHL;
        bool bVar2;
        int iVar3;
        float fVar4;
        int uVar5;
        PCore pPVar6;
        UIManager pUVar7;
        string pSVar8;
        TableManager pTVar9;
        IEnumerator routine;
        UI_Patch this_01;
        object IPJKHGDPJFJ;
        string pSVar10;
        CommonMessageBox pCVar11;
        string ppSVar14;
        int OKOKNBHEDAN;
        string pSVar16;
        GameObject pGVar17;
        int CEHKNNDHKHG;
        UILabel this_02;
        float fVar20;
        int iStack_68;
        int iStack_64;
        float fStack_58;
        int iStack_54;

        iStack_54 = 0;
        switch (IINBFAGPPKF)
        {
            case Patch.Enum.State.Check:
                pTVar9 = TableManager.Instance;
                ppSVar14 = "common_patch0001";
                pSVar8 = pTVar9.GetDescription(ppSVar14);
                this.SetProcessingText(pSVar8);
                break;
            case Patch.Enum.State.Ready:
                this.SetProcessingText(string.Empty);
                fVar4 = Convert.ToInt32(KMMBCADGIMN);
                fVar20 = (fVar4) + ((1024 * 1024) - 1);
                if ((-(1)) < (fVar4))
                {
                    fVar20 = fVar4;
                }
                fVar20 = ((int) fVar20) >> 20;
                if ((0) < (fVar4))
                {
                    fVar20 = Mathf.Max(fVar20, 1);
                    fVar4 = fVar20;
                }
                iVar3 = HasAvailableSpace((int) fVar20);
                if ((-(1)) < (iVar3))
                {
                    pTVar9 = TableManager.Instance;
                    bVar2 = pTVar9.IsBlockedFunctionControl("patch_popsize");
                    if (bVar2)
                    {
                        pTVar9 = TableManager.Instance;
                        iVar3 = pTVar9.GetBlockedFunctionControlInt("patch_popsize");
                    }
                    /*
                    else
                    {
                        iVar3 = 1;
                    }
                    */
                    pGVar17 = this.IKEOOINJFPJ;
                    UtilityClass.SetActiveSafe(pGVar17, (fVar20) < (iVar3));
                    if ((fVar20) < (iVar3))
                    {
                        PHelper.StartPatch();
                        return;
                    }
                    pTVar9 = TableManager.Instance;
                    pSVar8 = pTVar9.GetDescription("server_msg0012");
                    fStack_58 = fVar20;
                    pSVar8 = UtilityClass.StrFormat(pSVar8, fStack_58.ToString());
                    pCVar11 = CommonMessageBox.Instance;
                    CNBCFCIFIHL = "common0008";
                    pSVar10 = "common0001";
                    pSVar16 = string.Empty;
                    if ((pCVar11) != (null))
                    {
                        pCVar11.ShowSelectTwo(pSVar8, pSVar16, pSVar16, CNBCFCIFIHL, pSVar10, (HAIGDEJKPGC) =>
                        {
                            UPSceneManager this_00;
                            UIManager this_01;

                            if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Select_2))
                            {
                                this_01 = UIManager.Instance;
                                this_01.CreateSubUI(UIManager.eSUB_UI.UI_Patch);
                                return;
                            }
                            if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Select_1))
                            {
                                return;
                            }
                            this_00 = UPSceneManager.Instance;
                            this_00.ChangeScene(UPSceneManager.SceneType.Logo, false, null);
                            return;
                        });
                        return;
                    }
                }
                pCVar11 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar8 = pTVar9.GetDescription("title0012");
                iStack_54 = Mathf.Abs(iVar3);
                IPJKHGDPJFJ = iStack_54.ToString();
                pSVar8 = UtilityClass.StrFormat(pSVar8, IPJKHGDPJFJ);
                pSVar16 = String.Empty;
                pTVar9 = TableManager.Instance;
                pSVar10 = pTVar9.GetDescription("common0003");
                pCVar11.ShowOk(pSVar8, pSVar16, pSVar10, (PIMCCONDLBI) =>
                {
                    RuntimePlatform RVar1;
                    if ((PIMCCONDLBI) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    RVar1 = Application.platform;
                    if (((RVar1) != (RuntimePlatform.Android)) && ((RVar1) != (RuntimePlatform.IPhonePlayer)))
                    {
                        LogClass.DebugLog("Running non-phone, will not exit", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                        return;
                    }
                    Application.Quit();
                    return;
                });
                break;
            case Patch.Enum.State.Download:
                if ((KMMBCADGIMN) != (null))
                {
                    uVar5 = Convert.ToInt32(KMMBCADGIMN);
                    KMMBCADGIMN = uVar5;
                }
                if ((EEODNPGKBDI) != (null))
                {
                    uVar5 = Convert.ToInt32(EEODNPGKBDI);
                    EEODNPGKBDI = uVar5;
                }
                if ((ODICDFOPJHL) != (null))
                {
                    ODICDFOPJHL = Convert.ToInt64(ODICDFOPJHL);
                }
                if ((DIEIMAPCLDP) != (null))
                {
                    DIEIMAPCLDP = Convert.ToInt64(DIEIMAPCLDP);
                }
                bVar2 = this.IKEOOINJFPJ.activeSelf;
                CEHKNNDHKHG = (int) EEODNPGKBDI;
                OKOKNBHEDAN = (int) KMMBCADGIMN;
                if (bVar2)
                {
                    if ((CEHKNNDHKHG) == (0))
                    {
                        fVar20 = 0.0f;
                    }
                    else
                    {
                        fVar20 = ((float) OKOKNBHEDAN) / ((float) CEHKNNDHKHG);
                    }
                    this.OBDMCCCDIFN.value = fVar20;
                    this_02 = this.IPPJLFDHDHD;
                    fStack_58 = this.OBDMCCCDIFN.value;
                    fStack_58 = (fStack_58) * (100.0f);
                    iStack_64 = OKOKNBHEDAN;
                    iStack_68 = CEHKNNDHKHG;
                    pSVar8 = string.Format("{0:F1}% ({1}/{2})", fStack_58, iStack_64, iStack_68);
                    if ((this_02) != (null))
                    {
                        this_02.text = pSVar8;
                        fVar20 = 0.0f;
                        if (((ODICDFOPJHL) != (null)))
                        {
                            fVar20 = 0.0f;
                            if (DIEIMAPCLDP != null)
                            {
                                long tODICDFOPJHL = (long)ODICDFOPJHL;
                                long tDIEIMAPCLDP = (long)DIEIMAPCLDP;
                                fVar20 = ((float)tODICDFOPJHL) / ((float)tDIEIMAPCLDP);
                            }
                        }
                        if ((this.OPOHODLPIPL) != (null))
                        {
                            this.OPOHODLPIPL.value = fVar20;
                            return;
                        }
                    }
                }
                pUVar7 = UIManager.Instance;
                this_01 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Patch) as UI_Patch;
                bVar2 = this_01 != null;
                if (bVar2)
                {
                    this_01.UpdateData(OKOKNBHEDAN, CEHKNNDHKHG, (long) ODICDFOPJHL, (long) DIEIMAPCLDP);
                }
                break;
            case Patch.Enum.State.CheckVoice:
                pPVar6 = PCore.Instance;
                pPVar6.ConfirmVoice();
                break;
            case Patch.Enum.State.PrepareGameData:
                pPVar6 = PCore.Instance;
                pPVar6.PrepareGameDataToUseAssetBundleFiles();
                break;
            case Patch.Enum.State.MakeInfo:
                pGVar17 = this.IKEOOINJFPJ;
                UtilityClass.SetActiveSafe(pGVar17, false);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Patch);
                UtilityClass.SetActiveSafe(this.JKKIEBEPAPP, true);
                iVar3 = Convert.ToInt32(KMMBCADGIMN);
                if ((iVar3) == (2))
                {
                    pTVar9 = TableManager.Instance;
                    ppSVar14 = "title0006";
                    pSVar8 = pTVar9.GetDescription(ppSVar14);
                    this.SetProcessingText(pSVar8);
                    break;
                }
                pSVar8 = string.Empty;
                if ((iVar3) == (1))
                {
                    pTVar9 = TableManager.Instance;
                    ppSVar14 = "title0005";
                    pSVar8 = pTVar9.GetDescription(ppSVar14);
                    this.SetProcessingText(pSVar8);
                    break;
                }
                this.SetProcessingText(pSVar8);
                break;
            case Patch.Enum.State.Complete:
                if ((KMMBCADGIMN) != (null))
                {
                    pSVar8 = Convert.ToString(KMMBCADGIMN);
                    UPVersionInfo.ClientPatchVersion = pSVar8;
                }
                pTVar9 = TableManager.Instance;
                bVar2 = pTVar9.IsBlockedFunctionControl("109001");
                if ((bVar2) && EditorGameOption.IsValid_HiveModule)
                {
                    UtilityClass.DeviceTestLogger("hive checkMaintenance called", string.Empty);
                    AuthV4.checkMaintenance(true, (NOOCCCJJMLB, HKAAIBDODHA) =>
                    {
                        IEnumerator routine;

                        UtilityClass.DeviceTestLogger("hive checkMaintenance result", NOOCCCJJMLB.toString());
                        if ((-(1)) < ((int)NOOCCCJJMLB.errorCode))
                        {
                            routine = this.ReadyResources();
                            this.StartCoroutine(routine);
                            return;
                        }
                        this.ShowRetryMessagebox(0x29, (int) NOOCCCJJMLB.errorCode, UI_Title.eSTATE.SERVER_SELECTION);
                        return;
                    });
                }
                else
                {
                    routine = this.ReadyResources();
                    this.StartCoroutine(routine);
                }
                break;
            case Patch.Enum.State.Error:
                pSVar16 = String.Empty;
                pSVar8 = pSVar16;
                if ((KMMBCADGIMN) != (null))
                {
                    pSVar8 = Convert.ToString(KMMBCADGIMN);
                }
                if ((EEODNPGKBDI) != (null))
                {
                    pSVar16 = Convert.ToString(EEODNPGKBDI);
                }
                pCVar11 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar10 = pTVar9.GetDescription("common0003");
                pCVar11.ShowOk(pSVar8, pSVar16, pSVar10, (PIMCCONDLBI) =>
                {
                    UPSceneManager this_00;
                    if ((PIMCCONDLBI) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    this_00 = UPSceneManager.Instance;
                    this_00.GameStart(true);
                    return;
                });
                break;
        }
        return;
    }

    private void OnHiveCB_AuthV4SignIn_Implicit(ResultAPI NOOCCCJJMLB, AuthV4.PlayerInfo KDGECNELKLF)
    {
        throw new NotImplementedException();
    }

    public IEnumerator StartLoadingAssetTables()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        TableManager this_00;
        IEnumerator routine;
        Coroutine pCVar1;
        UI_Title this_01;
        GameObject BGPFPBHEKJL;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.SetLoadingProgress(0.0f, 0.8f);
                this_01.SetState(UI_Title.eSTATE.END_PATCH);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                BGPFPBHEKJL = this_01.JKKIEBEPAPP;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                this_00 = TableManager.Instance;
                if ((this_00) != (null))
                {
                    routine = this_00.Load_LocalTableData_Binary();
                    pCVar1 = this_01.StartCoroutine(routine);
                    HNDLHAEMIJF = pCVar1;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }

    }

    public void StartGotoLobby()
    {
        bool bVar2;
        int iVar3;
        int MJPJNPPHDMD;
        NetworkManager pNVar4;
        HttpData_SetCalculateAllBattle pHVar5;
        HttpData_CollectionInfo pHVar5_1;
        PvPManager this_01;
        UIManager this_02;
        Dictionary<string, object> this_03;
        UPCrashReport this_04;
        object value;
        string message;
        UPTutorialManager this_05;
        IEnumerator routine;
        int index;
        List<object> this_06;
        int iStack_64;

        pNVar4 = NetworkManager.Instance;
        pHVar5 = new();
        pNVar4.SendPacket<HttpData_SetCalculateAllBattle>(pHVar5, null, true);
        pNVar4 = NetworkManager.Instance;
        pHVar5_1 = new();
        pNVar4.SendPacket<HttpData_CollectionInfo>(pHVar5_1, ReceiveGetCharCollectionRange, false);
        this_01 = PvPManager.Instance;
        this_01.SendGetBattleDeck();
        SoundHelper.Stop(UPSoundManager.Type.Bg);
        this_02 = UIManager.Instance;
        this_02.DeleteSubUI(UIManager.eSUB_UI.UI_InputNickName);
        bVar2 = EditorGameOption.IsValidTutorial;
        if (bVar2)
        {
            var method_00 = new List<int>();
            this_06 = this.LDBGMMNJDKE;
            if ((this_06) != (null))
            {
                index = 0;
                while (true)
                {
                    iVar3 = this_06.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_03 = this.LDBGMMNJDKE[index] as Dictionary<string, object>;
                    if ((this_03) == (null))
                    {
                        this_04 = UPCrashReport.Instance;
                        this_04.RequestCrashReport("Couldn't get details out of login response!");
                    }
                    else
                    {
                        bVar2 = this_03.ContainsKey("tutorial_id");
                        if (bVar2)
                        {
                            value = this_03["tutorial_id"];
                            iVar3 = Convert.ToInt32(value);
                            method_00.Add(iVar3);
                            iStack_64 = iVar3;
                            message = UtilityClass.StrFormat("[tutorial clear id] {0}", iStack_64.ToString());
                            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                            if ((iVar3) == (99))
                            {
                                bVar2 = method_00.Contains(10);
                                if (!(bVar2))
                                {
                                    UtilityClass.DeviceTestLogger("missing tutorial ID 10 in list, adding", "");
                                    method_00.Add(10);
                                }
                            }
                        }
                    }
                    this_06 = this.LDBGMMNJDKE;
                    index = (index) + (1);
                }
            }
            this_05 = UPTutorialManager.Instance;
            iVar3 = EditorGameOption.TutorialCustomNumberMin;
            MJPJNPPHDMD = EditorGameOption.TutorialCustomNumberMax;
            this_05.Init(method_00, iVar3, MJPJNPPHDMD);
        }
        routine = this.GoToLobby();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator GoToLobby()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        GameObject BGPFPBHEKJL;
        UPSceneManager this_00;
        UI_Title this_01;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_01 = this;
                DKPPOLODFOJ = -(1);
                bVar1 = Flag.IsOpenning;
                if (bVar1)
                {
                    BGPFPBHEKJL = this_01.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                }
                else
                {
                    this_00 = UPSceneManager.Instance;
                    this_00.ChangeScene(UPSceneManager.SceneType.Lobby, true, null);
                }
                this_01.GyroStop();
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void GyroStop()
    {
        Gyroscope this_00;

        this.StopAllCoroutines();
        this._JEEKCDOFJBD_k__BackingField = true;
        this_00 = Input.gyro;
        this._PBDPDHNAFFF_k__BackingField = false;
        this_00.enabled = false;
        return;
    }


    public void ReceiveGetCharCollectionRange(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar1;
        UserInfo this_00;
        Dictionary<int, List<int>> IOGPDGMAHAP;

        pUVar1 = UserInfo.Instance;
        pUVar1.SetCharGroupIDDirectionList(GDCDAPAAKAG);
        pUVar1 = UserInfo.Instance;
        this_00 = UserInfo.Instance;
        IOGPDGMAHAP = this_00.GetCharGroupIDDirectionList();
        pUVar1.AllCharDirectionSetting(IOGPDGMAHAP);
        return;
    }


    public IEnumerator PreLoadResources()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float AAKGHMNGDNI = 0;

        bool bVar3;
        GameDefine.EDevicePerformanceType GVar4;
        int iVar5;
        UI_Title this_00;
        GameInfo this_01;
        WaitForSecondsRealtime this_02;
        UPResourceManager pUVar6;
        string pSVar7;
        object[] BHHJNHCDMPF;
        TableManager pTVar8;
        GameDefine.ChapterGroup HKOKDPMCGKH;
        int iVar11;
        UI_Title this_03;
        float fVar12;
        float fVar13;
        GameDefine.PlacementTableStr GVar14;
        GameDefine.CharRscTableStr GStack_790;
        GameDefine.CharacterTableStr GStack_708;
        GameDefine.CharacterPlacementTableStr GStack_650;
        float fStack_74;
        GameDefine.ChapterStr GStack_650_1;
        GameDefine.ChapterStr auStack_108;
        GameDefine.StageStr auStack_2f0;

        GameDefine.ChapterIndex GGMINFBKGON = GameDefine.ChapterIndex.None;
        float PHDPEJLNBNL = 0;

        this_00 = this;
        while (true)
        {
            fStack_74 = 0.0f;
            if ((5) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_03 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    LogClass.DebugLog("UI_Title PreLoadResources step 1", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    pTVar8 = TableManager.Instance;
                    pSVar7 = pTVar8.GetDescription("title0017");
                    this_03.SetProcessingText(pSVar7);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF;
                    continue;
                case 1:
                    DKPPOLODFOJ = -(1);
                    LogClass.DebugLog("UI_Title PreLoadResources step 2", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    this_00.PreLoadResources_Character();
                    fVar12 = Time.realtimeSinceStartup;
                    AAKGHMNGDNI = fVar12;
                    GVar4 = DeviceInfo.GetDeviceMemoryType();
                    if ((GVar4) < (GameDefine.EDevicePerformanceType.Normal))
                    {
                        pUVar6 = UPResourceManager.Instance;
                        pUVar6.ClearMemoryAndResource();
                        this_03.SetProcessingText(string.Empty);
                        this_03.SetLoadingProgress(1.0f, 1.0f);
                        iVar5 = 2;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = iVar5;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    LogClass.DebugLog("UI_Title PreLoadResources step 2 high performance", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    pUVar6 = UPResourceManager.Instance;
                    pUVar6.PreloadResource("UI/Texture/rank_a");
                    pUVar6 = UPResourceManager.Instance;
                    pUVar6.PreloadResource("UI/Texture/rank_b");
                    pUVar6 = UPResourceManager.Instance;
                    pUVar6.PreloadResource("UI/Texture/rank_s");
                    pUVar6 = UPResourceManager.Instance;
                    pUVar6.PreloadResource("BG/Prefab/bg_stage/Map_Stage_Rank");
                    PHDPEJLNBNL = 0;
                    if ((LocalPlayerData.mSeason2) != (false))
                    {
                        break;
                    }
                    this_01 = GameInfo.Instance;
                    this_01.CurrentChapterGroup = GameDefine.ChapterGroup.ChapterGroup1;
                    pTVar8 = TableManager.Instance;
                    bVar3 = pTVar8.IsBlockedFunctionControl("season2map");
                    if (bVar3)
                    {
                        pTVar8 = TableManager.Instance;
                        HKOKDPMCGKH = GameDefine.ChapterGroup.ChapterGroup1;
                    }
                    else
                    {
                        bVar3 = EditorGameOption.IsSeason2Story;
                        if (!(bVar3))
                        {
                            pTVar8 = TableManager.Instance;
                            HKOKDPMCGKH = GameDefine.ChapterGroup.ChapterGroup1;
                        } else
                        {
                            pTVar8 = TableManager.Instance;
                            HKOKDPMCGKH = GameDefine.ChapterGroup.ChapterGroup2;
                        }
                    }
                    iVar5 = pTVar8.GetChapterMaxCount(HKOKDPMCGKH);
                    iVar11 = 1;
                    GGMINFBKGON = GameDefine.ChapterIndex.Chapter1;
                    PHDPEJLNBNL = iVar5;
                code_r0x01aee5c0:
                    if (iVar11 <= PHDPEJLNBNL)
                    {
                        pTVar8 = TableManager.Instance;
                        GStack_650_1 = pTVar8.GetChapter(GameDefine.ChapterType.NormalBattle, GGMINFBKGON, GameDefine.ComplexType.NORMAL);
                        auStack_108 = GStack_650_1;
                        pUVar6 = UPResourceManager.Instance;
                        bVar3 = pUVar6.PreloadResource(auStack_108.mMapResourceName);
                        if (!(bVar3))
                        {
                            pSVar7 = UtilityClass.StrFormat("failed preload target name : ( {0} )", auStack_108.mMapResourceName);
                            LogClass.DebugLogError(pSVar7, null);
                        }
                        pTVar8 = TableManager.Instance;
                        auStack_2f0 = pTVar8.GetStage(auStack_108.mID, GameDefine.StageIndex.Stage9);
                        pTVar8 = TableManager.Instance;
                        iVar5 = auStack_2f0.mRoundTableIDList.Count;
                        GVar14 = pTVar8.GetPlacementTable(auStack_2f0, (iVar5) + (-(1)));
                        pTVar8 = TableManager.Instance;
                        GStack_650 = GVar14.mCharacterPlacementList[0];
                        GStack_708 = pTVar8.GetCharacterTable(GStack_650.mCharacterTableID);
                        pTVar8 = TableManager.Instance;
                        GStack_790 = pTVar8.GetCharRscTable(GStack_708.mID);
                        pUVar6 = UPResourceManager.Instance;
                        bVar3 = pUVar6.PreloadResource(GStack_790.mPortraitDirection);
                        if (!(bVar3))
                        {
                            pSVar7 = UtilityClass.StrFormat("failed preload target name : ( {0} )", GStack_790.mPortraitDirection);
                            LogClass.DebugLogError(pSVar7, null);
                        }
                        fVar12 = ((int)GGMINFBKGON) / (PHDPEJLNBNL);
                        this_03.SetLoadingProgress(fVar12, ((fVar12) * (0.19f)) + (0.8f));
                        HNDLHAEMIJF = null;
                        iVar5 = 3;
                        DKPPOLODFOJ = iVar5;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    break;
                default:
                    DKPPOLODFOJ = -(1);
                    SetState(eSTATE.SELECT_LOGIN_TYPE);
                    yield break;
                case 3:
                    iVar11 = ((int)GGMINFBKGON) + (1);
                    DKPPOLODFOJ = -(1);
                    GGMINFBKGON = (GameDefine.ChapterIndex) iVar11;
                    if ((iVar11) != (0xd))
                    {
                        goto code_r0x01aee5c0;
                    }
                    break;
                case 4:
                    DKPPOLODFOJ = -(1);
                    LogClass.DebugLog("UI_Title PreLoadResources step 3", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    fVar12 = Time.realtimeSinceStartup;
                    if (((fVar12) - (AAKGHMNGDNI)) < (2.0f))
                    {
                        fVar12 = Time.realtimeSinceStartup;
                        fVar13 = AAKGHMNGDNI;
                        this_02 = new((2.0f) - ((fVar12) - (fVar13)));
                        HNDLHAEMIJF = this_02;
                        iVar5 = 5;
                        DKPPOLODFOJ = iVar5;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    if (this_03 != null)
                    {
                        this_03.SetState(UI_Title.eSTATE.SELECT_LOGIN_TYPE);
                        yield break;
                    }
                    break;
            }
            pUVar6 = UPResourceManager.Instance;
            pUVar6.PreloadResource("UI/Prefab/UI_Lobby");
            fStack_74 = Time.realtimeSinceStartup;
            fStack_74 = (fStack_74) - (AAKGHMNGDNI);
            pSVar7 = fStack_74.ToString();
            pSVar7 = string.Concat("data preload elapsed time : ", pSVar7);
            BHHJNHCDMPF = new object[0];
            pSVar7 = UtilityClass.StrFormat(pSVar7, BHHJNHCDMPF);
            LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            this_03.SetProcessingText(string.Empty);
            this_03.SetLoadingProgress(1.0f, 1.0f);
            HNDLHAEMIJF = null;
            iVar5 = 4;
            DKPPOLODFOJ = iVar5;
            yield return HNDLHAEMIJF;
            continue;
        }
    }

    public void Login()
    {
        NetworkManager this_00;
        HttpData_Login BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_Login>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
        {
            byte bVar1;
            ushort uVar2;
            bool bVar3;
            UserInfo pUVar4;
            LoadingTimeProfiler pLVar5;
            SystemOption this_00;
            GameInfo pGVar6;
            ChatManager pCVar7;
            CommonMessageBox this_01;
            List<object> pLVar8;
            PvPManager this_02;
            RealTimePvPManager this_03;
            object value;
            GameDefine.UserInfoObj GStack_128;

            pUVar4 = UserInfo.Instance;
            pUVar4.Init();
            pLVar5 = LoadingTimeProfiler.Instance;
            pLVar5.Init();
            this_00 = SystemOption.Instance;
            this_00.Init();
            pUVar4 = UserInfo.Instance;
            pUVar4.ParseAccountInfo(IHDIMAPMCNH);
            pGVar6 = GameInfo.Instance;
            pGVar6.UpdateStageClearedInformation();
            pUVar4 = UserInfo.Instance;
            pUVar4.SetCollectionStoryRewardCount(IHDIMAPMCNH);
            pCVar7 = ChatManager.Instance;
            pCVar7.Init();
            pCVar7 = ChatManager.Instance;
            pCVar7.ClearHistory();
            this_01 = CommonMessageBox.Instance;
            this_01.Init();
            Manager.Parse(IHDIMAPMCNH);
            Manager.ParseLimited(IHDIMAPMCNH);
            pUVar4 = UserInfo.Instance;
            GStack_128 = pUVar4.UserInfoObj;
            Flag.IsGameLogined = (0) < (GStack_128.mUserId);
            Flag.IsOpenning = false;
            HiveV4Info.IsShowIDPList = false;
            pLVar8 = IHDIMAPMCNH["tutorial_list"] as List<object>;
            this.LDBGMMNJDKE = pLVar8;
            pLVar5 = LoadingTimeProfiler.Instance;
            pLVar5.ProfilingLoad("Title Scene!!");
            pLVar5 = LoadingTimeProfiler.Instance;
            pLVar5.ProfilingLoad("Title Scene!!");
            pGVar6 = GameInfo.Instance;
            pGVar6.InitGMSNoticeObj();
            this_02 = PvPManager.Instance;
            pLVar8 = IHDIMAPMCNH["battle_season_list"] as List<object>;
            this_02.SetSeasons(pLVar8);
            bVar3 = IHDIMAPMCNH.ContainsKey("real_time_list");
            if (bVar3)
            {
                this_03 = RealTimePvPManager.Instance;
                pLVar8 = IHDIMAPMCNH["real_time_list"] as List<object>;
            }
            else
            {
                this_03 = RealTimePvPManager.Instance;
                pLVar8 = null;
            }
            this_03.SetOpenTimeList(pLVar8);
            value = IHDIMAPMCNH["new_user"];
            bVar3 = Convert.ToBoolean(value);
            if (bVar3)
            {
                UtilityClass.DeviceTestLogger("UI_Title Login", "New User set for login");
                LocalPlayerData.ResetLocalDataByAccount();
                pGVar6 = GameInfo.Instance;
                pGVar6.Init();
                this.SetState(UI_Title.eSTATE.SELECT_NICK_NAME);
            }
            else
            {
                this.StartGotoLobby();
            }
            return;
        }, true);
        return;
    }

    public void GyroReset(bool ALFDNGGKJLE)
    {
        bool bVar2;
        Transform this_00;
        TweenPosition pTVar3;
        float fVar4;
        Vector3 VVar5;

        this._JEEKCDOFJBD_k__BackingField = true;
        pTVar3 = this.GADPCIINBCC;
        bVar2 = pTVar3 == null;
        if (bVar2)
        {
            pTVar3 = TweenPosition.Begin<TweenPosition>(this.IIJIAHMEHLK, 1.0f, 0.0f);
            this.GADPCIINBCC = pTVar3;
        }
        else
        {
            pTVar3 = this.GADPCIINBCC;
        }
        bVar2 = pTVar3 != null;
        if (!(bVar2))
        {
            return;
        }
        this_00 = this.IIJIAHMEHLK.transform;
        VVar5 = this_00.localPosition;
        this.GADPCIINBCC.from = VVar5;
        this.GADPCIINBCC.to = this.KFGCOHEJOIN;
        fVar4 = 1.0f;
        if (!(ALFDNGGKJLE))
        {
            fVar4 = 0.1f;
        }
        this.GADPCIINBCC.duration = fVar4;
        this.GADPCIINBCC.ignoreTimeScale = false;
        pTVar3 = this.GADPCIINBCC;
        pTVar3.SetOnFinished(() =>
        {
            Gyroscope this_00 = Input.gyro;
            Vector3 VVar1 = this_00.gravity;
            GameObject this_02 = IIJIAHMEHLK;
            KOPLMBODELC = VVar1;
            Transform this_01 = this_02.transform;
            this_01.localPosition = KFGCOHEJOIN;
            _JEEKCDOFJBD_k__BackingField = false;
        });
        this.GADPCIINBCC.ResetToBeginning();
        this.GADPCIINBCC.PlayForward();
        return;
    }

    public void ResetAccount(bool PDCDGALEANO)
    {
        string AACDGMKJPIM;
        string AHFAENKFOJE;
        string pSVar2;
        CommonMessageBox this_00;
        string ppSVar3;

        if (PDCDGALEANO)
        {
            pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.ID);
            ppSVar3 = "ResetAccount devAccount\n{0}";
        }
        else
        {
            pSVar2 = LocalPlayerData.GetString(LocalPlayerData.Type.ID);
            ppSVar3 = "ResetAccount normalAccount\n{0}";
        }
        pSVar2 = UtilityClass.StrFormat(ppSVar3, pSVar2);
        this_00 = CommonMessageBox.Instance;
        AHFAENKFOJE = "Reset";
        AACDGMKJPIM = "Cancel";
        this_00.ShowYesNo(pSVar2, AACDGMKJPIM, AHFAENKFOJE, (HNPFJKKICPF) =>
        {
            NetworkManager this_00;
            HttpData_Login BMNGCPCMGPJ;

            if ((HNPFJKKICPF) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_00.SendPacket<HttpData_Login>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
            {
                UserInfo pUVar1;
                NetworkManager this_00;
                HttpData_DBReset BMNGCPCMGPJ;

                pUVar1 = UserInfo.Instance;
                pUVar1.ParseAccountInfo(IHDIMAPMCNH);
                pUVar1 = UserInfo.Instance;
                pUVar1.SetCollectionStoryRewardCount(IHDIMAPMCNH);
                this_00 = NetworkManager.Instance;
                BMNGCPCMGPJ = new();
                this_00.SendPacket<HttpData_DBReset>(BMNGCPCMGPJ, (IHDIMAPMCNH) =>
                {
                    string NIALLLEJJJA;
                    string AACDGMKJPIM;
                    GameInfo pGVar1;
                    CommonMessageBox this_00;
                    string AHFAENKFOJE;

                    pGVar1 = GameInfo.Instance;
                    pGVar1.RemoveMyPartyMemberAll();
                    pGVar1 = GameInfo.Instance;
                    pGVar1.DeleteMyPartySlotPos();
                    LocalPlayerData.ResetLocalDataByAccount();
                    this_00 = CommonMessageBox.Instance;
                    AHFAENKFOJE = String.Empty;
                    AACDGMKJPIM = "Player data has been reset.";
                    NIALLLEJJJA = "Player data has been reset.";
                    this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (DGNOEHBADFA) =>
                    {
                        UPSceneManager this_00;
                        this_00 = UPSceneManager.Instance;
                        this_00.GameStart(true);
                    });
                    return;
                }, false);
                return;
            }, true);
            return;
        });
        return;
    }

    public void Awake_Hive()
    {
        Transform pTVar1;
        UISprite this_00;
        GameObject pGVar2;
        UIButton this_01;
        UILabel pUVar3;
        TableManager this_03;
        string LNENGBAHBKI;
        UIToggle this_04;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Group_Hive");
        this.FNAMHGCOJLM = pTVar1;
        pTVar1 = pTVar1.Find("NetworkState");
        this_00 = pTVar1.GetComponent<UISprite>();
        this.OHEFADAIDCL = this_00;
        pGVar2 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.FNAMHGCOJLM.Find("TouchToStart");
        this_01 = pTVar1.GetComponent<UIButton>();
        this.MJGNDHMPOFM = this_01;
        pGVar2 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        GKMEFHBPPKM = this.MJGNDHMPOFM.onClick;
        EventDelegate.Set(GKMEFHBPPKM, OnClick_TouchToStart);
        pTVar1 = this.FNAMHGCOJLM.Find("TouchToStartText");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.ECIOCIAMDPL = pUVar3;
        this_03 = TableManager.Instance;
        LNENGBAHBKI = this_03.GetDescription("title0003");
        pUVar3.text = LNENGBAHBKI;
        pGVar2 = this.ECIOCIAMDPL.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.FNAMHGCOJLM.Find("Toggle_Development");
        this_04 = pTVar1.GetComponent<UIToggle>();
        this.EKPGEHACNFP = this_04;
        pGVar2 = this_04.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.FNAMHGCOJLM.Find("HiveSDKVersionText");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.IJPJLLMOPAL = pUVar3;
        pGVar2 = pUVar3.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.IJPJLLMOPAL.text = String.Empty;
        return;
    }

    private void OnClick_TouchToStart()
    {
        this.SetState(eSTATE.LOGIN);
    }

    public void Awake_Gyro_Background()
    {
        int iVar1;
        int iVar2;
        Transform pTVar3;
        GameObject this_00;
        Camera this_01;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Group_Gyro");
        pTVar3 = pTVar3.Find("camera_pos");
        this_00 = pTVar3.gameObject;
        this.IIJIAHMEHLK = this_00;
        this_01 = this_00.GetComponentInChildren<Camera>();
        iVar1 = Screen.width;
        iVar2 = Screen.height;
        bool tmpValue = (0.7f) < ((iVar1) / (iVar2));
        // note: this section likely to be wrong.
        //this_01.fieldOfView = 47.0f + ((tmpValue ? 1 : 0) * (4));
        this_01.fieldOfView = tmpValue ? 41.0f : 47.0f;
        return;
    }

    public void Start()
    {
        bool bVar3;
        UIManager pUVar4;
        BaseSubUI x;
        GameObject pGVar5;
        UPSceneManager pUVar6;
        eSTATE DJGCFHHJPLL;

        pUVar4 = UIManager.Instance;
        x = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar3 = x != null;
        if (bVar3)
        {
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Community_Chat);
        }
        pGVar5 = this.JLHIHEJMIAM.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pGVar5 = this.FNAMHGCOJLM.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        SoundHelper.PlayDirect(UPSoundManager.Type.Bg, "Remain/Sound/Bg/bgm_loading", true);
        bVar3 = EditorGameOption.IsValid_HiveModule;
        if ((bVar3) || EditorGameOption.IsValidAccountSimulatorInEditor)
        {
            pUVar6 = UPSceneManager.Instance;
            bVar3 = pUVar6.IsReboot;
            if (bVar3)
            {
                pUVar6 = UPSceneManager.Instance;
                pUVar6.IsReboot = false;
            }
            else
            {
                pUVar6 = UPSceneManager.Instance;
                bVar3 = pUVar6.IsStartedFirstScene;
                if (!(bVar3))
                {
                    bVar3 = HiveV4Info.IsShowIDPList;
                    if (!(bVar3))
                    {
                        DJGCFHHJPLL = eSTATE.SERVER_SELECTION;
                        this.SetState(DJGCFHHJPLL);
                        return;
                    }
                }
            }
            DJGCFHHJPLL = eSTATE.HIVE_MODULE_INIT;
        }
        else
        {
            DJGCFHHJPLL = eSTATE.SERVER_SELECTION;
        }
        this.SetState(DJGCFHHJPLL);
        return;
    }

    public void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }

    public void Update()
    {
        Vector3 value;
        bool bVar1;
        Gyroscope pGVar2;
        Transform this_00;
        UnityEngine.Object x;
        float fVar6;
        float fVar7;
        float fVar8;
        Vector3 VVar9;
        Vector3 VVar10;
        Vector3 other;
        Vector3 VStack_70;

        x = this.IIJIAHMEHLK;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        if ((this._PBDPDHNAFFF_k__BackingField) == (false))
        {
            return;
        }
        if ((this._JEEKCDOFJBD_k__BackingField) != (false))
        {
            return;
        }
        pGVar2 = Input.gyro;
        bVar1 = pGVar2.enabled;
        if (!(bVar1))
        {
            return;
        }
        pGVar2 = Input.gyro;
        VVar9 = pGVar2.gravity;
        if ((0.0) <= (VVar9.y))
        {
            this.GyroReset(true);
            return;
        }
        pGVar2 = Input.gyro;
        VVar9 = pGVar2.gravity;
        fVar6 = this.KOPLMBODELC.y;
        if ((Mathf.Abs(fVar6)) < (Mathf.Abs(VVar9.y)))
        {
            fVar7 = this.KOPLMBODELC.z;
            fVar8 = this.KOPLMBODELC.x;
            VStack_70 = new(0, -1, 0);
            VVar9.z = VStack_70.z;
            VVar9.x = VStack_70.x;
            VVar9.y = VStack_70.y;
            VVar10.y = fVar6;
            VVar10.x = fVar8;
            VVar10.z = fVar7;
            VVar10 -= VVar9;
            if ((fVar6) <= (0.5))
            {
                if ((fVar6) <= (0.001))
                {
                    fVar6 = 5.0f;
                }
                else
                {
                    fVar6 = ((1.0f) - (fVar6)) * (5.0f);
                }
            } else
            {
                fVar6 = 1.0f;
            }
        } else
        {
            fVar6 = 1.0f;
        }
        fVar7 = this.KOPLMBODELC.x;
        fVar8 = this.KOPLMBODELC.y;
        VVar9 = this.KOPLMBODELC;
        pGVar2 = Input.gyro;
        VVar10 = pGVar2.gravity;
        VVar9 -= VVar10;
        if ((this.IIJIAHMEHLK) != (null))
        {
            this_00 = this.IIJIAHMEHLK.transform;
            other.z = this.KFGCOHEJOIN.z;
            other.x = ((fVar7) * (5.0f)) + (this.KFGCOHEJOIN.x);
            other.y = ((fVar6) * ((fVar8) * (5.0f))) + (this.KFGCOHEJOIN.y);
            VStack_70 = other;
            if ((this_00) != (null))
            {
                value = VStack_70;
                this_00.localPosition = value;
                return;
            }
        }
    }

    public UI_Title()
    {
        Vector3 VVar1;

        VVar1 = Vector3.zero;
        this.KFGCOHEJOIN = VVar1;
        VVar1 = Vector3.zero;
        this.KOPLMBODELC = VVar1;
    }

    public void PreLoadResources_Character()
    {
        UPResourceManager this_00;
        int iVar1;
        iVar1 = 3;
        while (true)
        {
            this_00 = UPResourceManager.Instance;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.PreLoadBattlePawnResource_SaveData();
            iVar1 = (iVar1) + (-(1));
            if ((iVar1) == (0))
            {
                return;
            }
        }
    }

    public void TryExplicitLogin()
    {
        bool bVar2;
        UIManager this_00;
        UI_Login_Account this_01;
        CommonMessageBox this_02;
        TableManager pTVar3;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;

        bVar2 = HiveV4Info.HasIDPList;
        if (!(bVar2))
        {
            this_02 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("client_title0017");
            AACDGMKJPIM = String.Empty;
            pTVar3 = TableManager.Instance;
            AHFAENKFOJE = pTVar3.GetDescription("common0003");
            this_02.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (PIMCCONDLBI) =>
            {
                RuntimePlatform RVar1;
                if ((PIMCCONDLBI) != (UI_MessageBox.Action.OKorNO))
                {
                    return;
                }
                RVar1 = Application.platform;
                if (((RVar1) != (RuntimePlatform.Android)) && ((RVar1) != (RuntimePlatform.IPhonePlayer)))
                {
                    LogClass.DebugLog("Non-mobile", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    return;
                }
                Application.Quit();
                return;
            });
            UtilityClass.DeviceTestLogger("Hive has no IDP list, cannot run explicit login", "");
            return;
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Login_Account) as UI_Login_Account;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.Init(OnHiveCB_AuthV4SignIn_Explicit);
            return;
        }
        return;
    }

    private void OnHiveCB_AuthV4SignIn_Explicit(ResultAPI NOOCCCJJMLB, AuthV4.PlayerInfo KDGECNELKLF)
    {
        int iVar1;
        bool bVar2;
        AuthV4.ProviderType AVar3;
        RuntimePlatform FPLGEJNOGJI;
        string pSVar4;
        CommonMessageBox pCVar5;
        TableManager pTVar6;
        int MCPHJNEHNDK;
        string ppSVar9;
        ResultAPI.ErrorCode piVar10;

        if ((NOOCCCJJMLB) == (null))
        {
            MCPHJNEHNDK = 1;
            this.ShowRetryMessagebox(0x21, MCPHJNEHNDK, UI_Title.eSTATE.SERVER_SELECTION);
            return;
        }
        var method_00 = NOOCCCJJMLB.toString();
        UtilityClass.DeviceTestLogger("OnHiveCB_AuthV4SignIn_Explicit", method_00);
        piVar10 = NOOCCCJJMLB.errorCode;
        iVar1 = (int) piVar10;
        if ((-(1)) < (iVar1))
        {
            bVar2 = HiveV4Info.SetPlayerInfo(KDGECNELKLF);
            if (!(bVar2))
            {
                MCPHJNEHNDK = 2;
                this.ShowRetryMessagebox(0x21, MCPHJNEHNDK, UI_Title.eSTATE.SERVER_SELECTION);
                return;
            }
            pSVar4 = KDGECNELKLF.toString();
            UtilityClass.DeviceTestLogger(" > PlayerInfo", pSVar4);
            AVar3 = HiveV4Info.LastAttemptedProviderType;
            if ((AVar3) != (AuthV4.ProviderType.APPLE))
            {
                AVar3 = HiveV4Info.LastAttemptedProviderType;
                if ((AVar3) != (AuthV4.ProviderType.GOOGLE))
                {
                    FPLGEJNOGJI = Application.platform;
                    HiveV4Info.CheckValidMarketAccount(FPLGEJNOGJI, (FCEDIHAGPFE) =>
                    {
                        if (FCEDIHAGPFE)
                        {
                            SetState(eSTATE.TOUCH_TO_SCREEN);
                        }
                    });
                    return;
                }
            }
            State.IsLogined = true;
            FPLGEJNOGJI = Application.platform;
            HiveV4Info.CheckValidMarketAccount(FPLGEJNOGJI, (FCEDIHAGPFE) =>
            {
                if (FCEDIHAGPFE)
                {
                    SetState(eSTATE.TOUCH_TO_SCREEN);
                }
            });
            return;
        }
        if ((iVar1) == (-(3)))
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            ppSVar9 = "server_msg0038";
            method_00 = pTVar6.GetDescription(ppSVar9);
            pSVar4 = string.Empty;
        }
        else
        {
            if ((iVar1) == (-(5)))
            {
                pCVar5 = CommonMessageBox.Instance;
                pTVar6 = TableManager.Instance;
                ppSVar9 = "common_msg0022";
                method_00 = pTVar6.GetDescription(ppSVar9);
                pSVar4 = string.Empty;
                pCVar5.ShowOk(method_00, pSVar4, string.Empty, null);
                this.TryExplicitLogin();
                return;
            }
            if ((iVar1) == (-(6)))
            {
                AVar3 = HiveV4Info.LastAttemptedProviderType;
                if ((AVar3) == (AuthV4.ProviderType.APPLE))
                {
                    pCVar5 = CommonMessageBox.Instance;
                    pTVar6 = TableManager.Instance;
                    pSVar4 = pTVar6.GetDescription("game_option_071");
                    pCVar5 = pCVar5.ShowOk(pSVar4, string.Empty, string.Empty, null);
                    pCVar5.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                this.TryExplicitLogin();
                return;
            }
            pCVar5 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            method_00 = pTVar6.GetDescription("server_msg0041");
            pSVar4 = piVar10.ToString();
        }
        pCVar5.ShowOk(method_00, pSVar4, string.Empty, null);
        this.TryExplicitLogin();
        return;
    }

    public IEnumerator UpdateNetworkState()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        string AACDGMKJPIM;
        bool bVar1;
        NetworkReachability NVar2;
        CommonMessageBox this_00;
        TableManager pTVar3;
        string AHFAENKFOJE;
        GameObject BGPFPBHEKJL;
        string pSVar4;
        string ppSVar5;
        UISprite pUVar7;
        UI_Title pUVar8;
        Color CVar9;

        NetworkReachability FIIGNNHJDJO = NetworkReachability.NotReachable;

        while (true)
        {
            if ((DKPPOLODFOJ) != (1))
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                FIIGNNHJDJO = NetworkReachability.NotReachable;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF;
                continue;
            }
            pUVar8 = this;
            DKPPOLODFOJ = -(1);
            NVar2 = Application.internetReachability;
            if ((FIIGNNHJDJO) == (NVar2))
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF;
                continue;
            }
            FIIGNNHJDJO = NVar2;
            NVar2 = Application.internetReachability;
            if ((NVar2) == (NetworkReachability.ReachableViaLocalAreaNetwork))
            {
                pUVar7 = pUVar8.OHEFADAIDCL;
                ppSVar5 = "icon_wifi";
                pUVar7.spriteName = ppSVar5;
                pUVar7 = pUVar8.OHEFADAIDCL;
                CVar9 = Color.white;
                pUVar7.color = CVar9;
            }
            else
            {
                if ((NVar2) == (NetworkReachability.ReachableViaCarrierDataNetwork))
                {
                    pUVar7 = pUVar8.OHEFADAIDCL;
                    ppSVar5 = "icon_3g";
                    pUVar7.spriteName = ppSVar5;
                    pUVar7 = pUVar8.OHEFADAIDCL;
                    CVar9 = Color.white;
                    pUVar7.color = CVar9;

                    BGPFPBHEKJL = pUVar8.OHEFADAIDCL.gameObject;
                    pSVar4 = pUVar8.OHEFADAIDCL.spriteName;
                    bVar1 = string.IsNullOrEmpty(pSVar4);
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF;
                    continue;
                }
                pUVar8.OHEFADAIDCL.spriteName = "icon_wifi";
                pUVar7 = pUVar8.OHEFADAIDCL;
                CVar9 = Color.red;
                pUVar7.color = CVar9;
                this_00 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar4 = pTVar3.GetDescription("common_msg0022");
                pTVar3 = TableManager.Instance;
                AHFAENKFOJE = pTVar3.GetDescription("common0003");
                AACDGMKJPIM = "";
                this_00.ShowOk(pSVar4, AACDGMKJPIM, AHFAENKFOJE, (PIMCCONDLBI) =>
                {
                    UPSceneManager this_00;
                    if ((PIMCCONDLBI) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    this_00 = UPSceneManager.Instance;
                    this_00.GameStart(true);
                    return;
                });
            }
            BGPFPBHEKJL = pUVar8.OHEFADAIDCL.gameObject;
            pSVar4 = pUVar8.OHEFADAIDCL.spriteName;
            bVar1 = string.IsNullOrEmpty(pSVar4);
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF;
            continue;
        }
    }

    internal void SetStateForTest(eSTATE DJGCFHHJPLL) => SetState(DJGCFHHJPLL);

    public IEnumerator ReadyResources()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        PCore this_00;
        TableManager this_01;
        IEnumerator pIVar2;
        Coroutine pCVar3;
        int iVar4 = 0;
        UI_Title this_02;
        int uStack_24;

        while (true)
        {
            if ((DKPPOLODFOJ) < (7))
            {
                this_02 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        uStack_24 = 1;
                        this_02.PatchEventHandler(Patch.Enum.State.MakeInfo, uStack_24, null, null, null, null, null);
                        HNDLHAEMIJF = null;
                        iVar4 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        this_00 = PCore.Instance;
                        pIVar2 = this_00.ReadyAssetBundls_New();
                        pCVar3 = this_02.StartCoroutine(pIVar2);
                        HNDLHAEMIJF = pCVar3;
                        iVar4 = 3;
                        break;
                    case 3:
                        iVar4 = 4;
                        HNDLHAEMIJF = null;
                        break;
                    case 4:
                        DKPPOLODFOJ = -(1);
                        this_01 = TableManager.Instance;
                        pIVar2 = this_01.Load_AssetBundlesTableData();
                        pCVar3 = this_02.StartCoroutine(pIVar2);
                        HNDLHAEMIJF = pCVar3;
                        iVar4 = 5;
                        break;
                    case 5:
                        DKPPOLODFOJ = -(1);
                        this_02.SetLoadingProgress(0.0f, 0.8f);
                        HNDLHAEMIJF = null;
                        iVar4 = 6;
                        break;
                    case 6:
                        DKPPOLODFOJ = -(1);
                        this_02.SetState(UI_Title.eSTATE.END_PATCH);
                        bVar1 = false;
                        if (bVar1)
                        {
                            yield return HNDLHAEMIJF;
                            continue;
                        } else
                        {
                            yield break;
                        }
                }
                DKPPOLODFOJ = iVar4;
                bVar1 = true;
            }
            else
            {
                bVar1 = false;
            }

            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public int HasAvailableSpace(int GFFPNHPIELE)
    {
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        string LHHOMOBODPM;
        float fStack_34;
        int iStack_28;
        int iStack_24;

        iStack_24 = GFFPNHPIELE;
#if UNITY_EDITOR
        iStack_28 = DiskUtils.CheckAvailableSpace();
#elif UNITY_ANDROID
        iStack_28 = DiskUtils.CheckAvailableSpace(true);
#else
        iStack_28 = DiskUtils.CheckAvailableSpace();
#endif
        fStack_34 = ((GFFPNHPIELE) * (0.05f)) + (GFFPNHPIELE);
        IPJKHGDPJFJ = iStack_24.ToString();
        IBCMBJBAJOD = iStack_28.ToString();
        FJIFEIABLFE = fStack_34.ToString();
        LHHOMOBODPM = UtilityClass.StrFormat("Required space : {0}MB / Available space : {1}MB / With buffer : {2}MB", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE);
        UtilityClass.DeviceTestLogger(LHHOMOBODPM, string.Empty);
        return (iStack_28) - ((int)fStack_34);
    }

}