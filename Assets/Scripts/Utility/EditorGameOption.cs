using System;
using UnityEngine;

public class EditorGameOption : MonoBehaviour
{
    public NetworkManager.ServerType mServerType;
    public bool mIsValidTutorial;
    public int mTutorialCustomNumberMin;
    public int mTutorialCustomNumberMax;
    public bool mTutorialDontClear;
    public bool mUse3DMapTest;
    public bool mIsBattleToolMode;
    public bool mIsShowDevButton;
    public bool mIsHiveDevelopment;
    public bool mIsMemoryProfile;
    public bool mIsEnableReporter;
    public bool mIsMiniProfiler;
    public bool mShowIngameCharUid;
    public bool mUseCrashReport;
    public UnityEngine.Object mReplayFile;
    public bool mReplayAI;
    public bool mProtoBufRealTimePvp;
    public string mReplayRealTimePvpUserID;
    public string mReplayRealTimePvpMatchKey;
    public bool mUseHive;
    public bool mIsAbiMode;
    public bool mIsShowLog;
    public RealTimePvPManager.ArenaConnectType mArenaConnectType;
    public bool mIsDetailProfile;
    public GameDefine.EDevicePerformanceType mDevicePerformanceType;
    public GameObject mHockeyAppObject_Android;
    public GameObject mHockeyAppObject_iOS;
    public GameObject mHockeyAppObject_iOS_Universal;
    public bool mIsForceHttp;
    public bool mIsValidHockeyApp;
    public bool mIsIOSUniversal;
    public bool mIsSeason2Story;
    public bool mIsSeason2;
    public ZoneType mHiveServerZoneType;
    public GameDefine.EditorRuntimePlatform mCDNPlatformForEditor;
    public NetworkManager.ServerType mCDNServerTypeForEditor;
    public string mCDNVersionForEditor;
    public bool mIsValidAccountSimulatorInEditor;
    public bool mIsLoginChina;
    public string mServerAppVersion;
    public bool mIsForceGuildWar;
    public bool mIsTempDungeonWeek;
    public string mLocalKey;

    public static NetworkManager.ServerType _JMNGHHPFDNC_k__BackingField;
    private static bool _OFLECHNGCFH_k__BackingField;
    private static bool _EKPNMLCKLKL_k__BackingField;
    private static bool _LAHMBCNDGDK_k__BackingField;
    private static bool _MPOBFHDHOFL_k__BackingField;
    private static UnityEngine.Object _OJKAHBJEAAD_k__BackingField;
    private static bool _GOPCLJJECFB_k__BackingField;
    private static string _FPADLENFOLL_k__BackingField;
    private static string _OFCJDJLFPOL_k__BackingField;
    public static bool _MLPPGBJPKGB_k__BackingField;
    private static bool _PEICHBEAIPB_k__BackingField;
    private static bool _FACEHKNEPOL_k__BackingField;
    private static bool _ABPKAEIBDDM_k__BackingField;
    private static bool _POJICBKNIFN_k__BackingField;
    private static RealTimePvPManager.ArenaConnectType _BEAPAHHMCKC_k__BackingField;
    private static bool _IAEHLKMPOEM_k__BackingField;
    private static GameDefine.EDevicePerformanceType _DOOAMLNKBEF_k__BackingField;
    private static bool _OGLLMFOJFIG_k__BackingField;
    private static bool _OPCAPMIBPOK_k__BackingField;
    private static GameObject _PHCDDEOPEDC_k__BackingField;
    private static GameObject _MGDFLBMCONA_k__BackingField;
    private static GameObject _BEFGAKJNNBO_k__BackingField;
    private static bool _PDKPEFJPKNO_k__BackingField;
    private static bool _PGKBJBADLPL_k__BackingField;
    private static bool _CAPPKEHEGMG_k__BackingField;
    private static bool _IOAHJPELPCD_k__BackingField;
    private static bool _NHLCMGGMFHK_k__BackingField;
    private static ZoneType _EELPIEAEMNH_k__BackingField;
    private static GameDefine.EditorRuntimePlatform _FEEFGNECOGO_k__BackingField;
    private static NetworkManager.ServerType _LEMEEAODMND_k__BackingField;
    private static string _LBBCCKNJBLG_k__BackingField;
    private static string _NEBIFOJOPBA_k__BackingField;
    private static bool _KCJAOHMPOBI_k__BackingField;
    private static bool _AACGAJHJPAE_k__BackingField;

    public static string LocalKey { get; set; }

    public static bool IsValid_HiveModule
    {
        get
        {
            return EditorGameOption._OGLLMFOJFIG_k__BackingField;
        }

    }


    public static NetworkManager.ServerType ServerType
    {
        get
        {
#if UNITY_EDITOR
            return NetworkManager.ServerType.DEV;
#else
            return EditorGameOption._JMNGHHPFDNC_k__BackingField;
#endif
        }

        set
        {
            EditorGameOption._JMNGHHPFDNC_k__BackingField = value;
        }
    }


    public static bool IsBattleToolMode
    {
        get
        {
            return EditorGameOption._MLPPGBJPKGB_k__BackingField;
        }

        set
        {
            EditorGameOption._MLPPGBJPKGB_k__BackingField = value;
        }
    }


    public static bool IsValidAccountSimulatorInEditor
    {
        get
        {
            return false;
        }
    }


    public static bool IsLoginChina
    {
        get
        {
            return false;
        }
    }


    public static bool IsValidTutorial
    {
        get
        {
            return EditorGameOption._OFLECHNGCFH_k__BackingField;
        }

        set
        {
            EditorGameOption._OFLECHNGCFH_k__BackingField = value;
        }
    }


    public static bool IsValidHockeyApp
    {
        get
        {
            return EditorGameOption._EKPNMLCKLKL_k__BackingField;
        }

        set
        {
            EditorGameOption._EKPNMLCKLKL_k__BackingField = value;
        }
    }


    public static bool IsIOSUniversal
    {
        get
        {
            return EditorGameOption._LAHMBCNDGDK_k__BackingField;
        }

        set
        {
            EditorGameOption._LAHMBCNDGDK_k__BackingField = value;
        }
    }


    public static int TutorialCustomNumberMin
    {
        get
        {
            return 0;
        }
    }


    public static int TutorialCustomNumberMax
    {
        get
        {
            return 0;
        }
    }


    public static bool TutorialDontClear
    {
        get
        {
            return false;
        }
    }


    public static bool IsReplayMode
    {
        get
        {
            return EditorGameOption._MPOBFHDHOFL_k__BackingField;
        }

        set
        {
            EditorGameOption._MPOBFHDHOFL_k__BackingField = value;
        }
    }


    public static UnityEngine.Object ReplayFile
    {
        get
        {
            return EditorGameOption._OJKAHBJEAAD_k__BackingField;
        }

        set
        {
            EditorGameOption._OJKAHBJEAAD_k__BackingField = value;
        }
    }


    public static bool ProtoBufRealTimePvp
    {
        get
        {
            return EditorGameOption._GOPCLJJECFB_k__BackingField;
        }

        set
        {
            EditorGameOption._GOPCLJJECFB_k__BackingField = value;
        }
    }


    public static String ReplayRealTimePvpUserID
    {
        get
        {
            return EditorGameOption._FPADLENFOLL_k__BackingField;
        }

        set
        {
            EditorGameOption._FPADLENFOLL_k__BackingField = value;
        }
    }


    public static String ReplayRealTimePvpMatchKey
    {
        get
        {
            return EditorGameOption._OFCJDJLFPOL_k__BackingField;
        }

        set
        {
            EditorGameOption._OFCJDJLFPOL_k__BackingField = value;
        }
    }


    public static bool IsProfile
    {
        get
        {
            return EditorGameOption._PEICHBEAIPB_k__BackingField;
        }

        set
        {
            EditorGameOption._PEICHBEAIPB_k__BackingField = value;
        }
    }


    public static bool UseCrashReporter
    {
        get
        {
            return EditorGameOption._FACEHKNEPOL_k__BackingField;
        }

        set
        {
            EditorGameOption._FACEHKNEPOL_k__BackingField = value;
        }
    }


    public static bool UseMiniProfiler
    {
        get
        {
            return EditorGameOption._ABPKAEIBDDM_k__BackingField;
        }

        set
        {
            EditorGameOption._ABPKAEIBDDM_k__BackingField = value;
        }
    }


    public static bool ShowIngameCharUid
    {
        get
        {
            return EditorGameOption._POJICBKNIFN_k__BackingField;
        }

        set
        {
            EditorGameOption._POJICBKNIFN_k__BackingField = value;
        }
    }


    public static RealTimePvPManager.ArenaConnectType ArenaConnectType
    {
        get
        {
            return EditorGameOption._BEAPAHHMCKC_k__BackingField;
        }

        set
        {
            EditorGameOption._BEAPAHHMCKC_k__BackingField = value;
        }
    }


    public static bool IsDetailProfile
    {
        get
        {
            return EditorGameOption._IAEHLKMPOEM_k__BackingField;
        }

        set
        {
            EditorGameOption._IAEHLKMPOEM_k__BackingField = value;
        }
    }


    public static GameDefine.EDevicePerformanceType DevicePerformanceType
    {
        get
        {
            return EditorGameOption._DOOAMLNKBEF_k__BackingField;
        }

        set
        {
            EditorGameOption._DOOAMLNKBEF_k__BackingField = value;
        }
    }


    public static bool IsLoadCdn
    {
        get
        {
            return true;
        }

    }


    public static bool UseHive
    {
        get
        {
            return EditorGameOption._OGLLMFOJFIG_k__BackingField;
        }

        set
        {
            EditorGameOption._OGLLMFOJFIG_k__BackingField = value;
        }
    }


    public static bool ReplayAI
    {
        get
        {
            return EditorGameOption._OPCAPMIBPOK_k__BackingField;
        }

        set
        {
            EditorGameOption._OPCAPMIBPOK_k__BackingField = value;
        }
    }


    public static GameObject HockeyAppObject_Android
    {
        get
        {
            return EditorGameOption._PHCDDEOPEDC_k__BackingField;
        }

        set
        {
            EditorGameOption._PHCDDEOPEDC_k__BackingField = value;
        }
    }


    public static GameObject HockeyAppObject_iOS
    {
        get
        {
            return EditorGameOption._MGDFLBMCONA_k__BackingField;
        }

        set
        {
            EditorGameOption._MGDFLBMCONA_k__BackingField = value;
        }
    }


    public static GameObject HockeyAppObject_iOS_Universal
    {
        get
        {
            return EditorGameOption._BEFGAKJNNBO_k__BackingField;
        }

        set
        {
            EditorGameOption._BEFGAKJNNBO_k__BackingField = value;
        }
    }


    public static bool IsAbiMode
    {
        get
        {
            return EditorGameOption._PDKPEFJPKNO_k__BackingField;
        }

        set
        {
            EditorGameOption._PDKPEFJPKNO_k__BackingField = value;
        }
    }


    public static bool IsShowLog
    {
        get
        {
            return EditorGameOption._PGKBJBADLPL_k__BackingField;
        }

        set
        {
            EditorGameOption._PGKBJBADLPL_k__BackingField = value;
        }
    }


    public static bool IsForceHttp
    {
        get
        {
#if UNITY_EDITOR
            return true;
#else
            return EditorGameOption._CAPPKEHEGMG_k__BackingField;
#endif
        }

        set
        {
            EditorGameOption._CAPPKEHEGMG_k__BackingField = value;
        }
    }


    public static bool IsSeason2Story
    {
        get
        {
            return EditorGameOption._IOAHJPELPCD_k__BackingField;
        }

        set
        {
            EditorGameOption._IOAHJPELPCD_k__BackingField = value;
        }
    }


    public static bool IsSeason2
    {
        get
        {
            return EditorGameOption._NHLCMGGMFHK_k__BackingField;
        }

        set
        {
            EditorGameOption._NHLCMGGMFHK_k__BackingField = value;
        }
    }


    public static GameDefine.EditorRuntimePlatform CDNPlatformForEditor
    {
        get
        {
            return EditorGameOption._FEEFGNECOGO_k__BackingField;
        }

        set
        {
            EditorGameOption._FEEFGNECOGO_k__BackingField = value;
        }
    }


    public static NetworkManager.ServerType CDNServerTypeForEditor
    {
        get
        {
            return EditorGameOption._LEMEEAODMND_k__BackingField;
        }

        set
        {
            EditorGameOption._LEMEEAODMND_k__BackingField = value;
        }
    }


    public static String CDNVersionForEditor
    {
        get
        {
            return EditorGameOption._LBBCCKNJBLG_k__BackingField;
        }

        set
        {
            EditorGameOption._LBBCCKNJBLG_k__BackingField = value;
        }
    }


    public static String ServerAppVersion
    {
        get
        {
            return EditorGameOption._NEBIFOJOPBA_k__BackingField;
        }

        set
        {
            EditorGameOption._NEBIFOJOPBA_k__BackingField = value;
        }
    }


    public static bool IsForceGuildWar
    {
        get
        {
            return EditorGameOption._KCJAOHMPOBI_k__BackingField;
        }

        set
        {
            EditorGameOption._KCJAOHMPOBI_k__BackingField = value;
        }
    }


    public static bool IsTempDungeonWeek
    {
        get
        {
            return EditorGameOption._AACGAJHJPAE_k__BackingField;
        }

        set
        {
            EditorGameOption._AACGAJHJPAE_k__BackingField = value;
        }
    }

    public static ZoneType HiveServerZoneType
    {
        get
        {
            return EditorGameOption._EELPIEAEMNH_k__BackingField;
        }

        set
        {
            EditorGameOption._EELPIEAEMNH_k__BackingField = value;
        }
    }

    public void CheckServerType()
    {
        EditorGameOption._JMNGHHPFDNC_k__BackingField = NetworkManager.ServerType.SERVICE;
        return;
    }


    public void CheckValudTutorial()
    {
        EditorGameOption._OFLECHNGCFH_k__BackingField = true;
        return;
    }


    public void CheckValidHockeyApp()
    {
        EditorGameOption._EKPNMLCKLKL_k__BackingField = false;
        return;
    }


    public void CheckIOSUniversal()
    {
        bool bVar1;
        bVar1 = this.mIsIOSUniversal;
        EditorGameOption._LAHMBCNDGDK_k__BackingField = bVar1;
        return;
    }


    public void CheckCheatMode()
    {
        return;
    }


    public void CheckAbiMode()
    {
        bool bVar1;
        bVar1 = this.mIsAbiMode;
        EditorGameOption._PDKPEFJPKNO_k__BackingField = bVar1;
        return;
    }


    public void CheckIsShowLog()
    {
        EditorGameOption._PGKBJBADLPL_k__BackingField = mIsShowLog;
        return;
    }


    public void CheckHiveZone()
    {
        EditorGameOption._EELPIEAEMNH_k__BackingField = ZoneType.REAL;
        return;
    }


    public void CheckShowGameCharUID()
    {
        bool bVar1;
        bVar1 = this.mShowIngameCharUid;
        EditorGameOption._POJICBKNIFN_k__BackingField = bVar1;
        return;
    }


    public void Awake()
    {
        bool bVar2;
        bool cVar5;
        UnityEngine.Object pOVar6;
        String pSVar7;
        GameObject pGVar8;

        EditorGameOption._JMNGHHPFDNC_k__BackingField = this.mServerType;
        EditorGameOption._OFLECHNGCFH_k__BackingField = true;
        EditorGameOption._EKPNMLCKLKL_k__BackingField = false;
        bVar2 = this.mIsIOSUniversal;
        EditorGameOption._LAHMBCNDGDK_k__BackingField = bVar2;
        bVar2 = this.mIsAbiMode;
        EditorGameOption._PDKPEFJPKNO_k__BackingField = bVar2;
        EditorGameOption._PGKBJBADLPL_k__BackingField = mIsShowLog;
        EditorGameOption._EELPIEAEMNH_k__BackingField = ZoneType.REAL;
        bVar2 = this.mShowIngameCharUid;
        EditorGameOption._POJICBKNIFN_k__BackingField = bVar2;
        bVar2 = this.mIsBattleToolMode;
        EditorGameOption._MLPPGBJPKGB_k__BackingField = bVar2;
        pOVar6 = this.mReplayFile;
        EditorGameOption._OJKAHBJEAAD_k__BackingField = pOVar6;
        pOVar6 = EditorGameOption._OJKAHBJEAAD_k__BackingField;
        bVar2 = pOVar6 == null;
        EditorGameOption._MPOBFHDHOFL_k__BackingField = !bVar2;
        bVar2 = this.mProtoBufRealTimePvp;
        EditorGameOption._GOPCLJJECFB_k__BackingField = bVar2;
        pSVar7 = this.mReplayRealTimePvpUserID;
        EditorGameOption._FPADLENFOLL_k__BackingField = pSVar7;
        pSVar7 = this.mReplayRealTimePvpMatchKey;
        EditorGameOption._OFCJDJLFPOL_k__BackingField = pSVar7;
        ParticleSystem p;
        if ((EditorGameOption._MPOBFHDHOFL_k__BackingField) == (false))
        {
            cVar5 = EditorGameOption._MLPPGBJPKGB_k__BackingField;
        }
        else
        {
            cVar5 = false;
        }
        EditorGameOption._MLPPGBJPKGB_k__BackingField = cVar5;
        bVar2 = this.mIsMemoryProfile;
        EditorGameOption._PEICHBEAIPB_k__BackingField = bVar2;
        bVar2 = this.mIsMiniProfiler;
        EditorGameOption._ABPKAEIBDDM_k__BackingField = bVar2;
        EditorGameOption._BEAPAHHMCKC_k__BackingField = this.mArenaConnectType;
        bVar2 = this.mUseHive;
        EditorGameOption._OGLLMFOJFIG_k__BackingField = bVar2;
        bVar2 = this.mReplayAI;
        EditorGameOption._OPCAPMIBPOK_k__BackingField = bVar2;
        pGVar8 = this.mHockeyAppObject_Android;
        EditorGameOption._PHCDDEOPEDC_k__BackingField = pGVar8;
        pGVar8 = this.mHockeyAppObject_iOS;
        EditorGameOption._MGDFLBMCONA_k__BackingField = pGVar8;
        pGVar8 = this.mHockeyAppObject_iOS_Universal;
        EditorGameOption._BEFGAKJNNBO_k__BackingField = pGVar8;
        bVar2 = this.mIsDetailProfile;
        EditorGameOption._IAEHLKMPOEM_k__BackingField = bVar2;
        EditorGameOption._DOOAMLNKBEF_k__BackingField = this.mDevicePerformanceType;
        bVar2 = this.mUseCrashReport;
        EditorGameOption._FACEHKNEPOL_k__BackingField = bVar2;
        bVar2 = this.mIsForceHttp;
        EditorGameOption._CAPPKEHEGMG_k__BackingField = bVar2;
        bVar2 = this.mIsSeason2Story;
        EditorGameOption._IOAHJPELPCD_k__BackingField = bVar2;
        bVar2 = this.mIsSeason2;
        EditorGameOption._NHLCMGGMFHK_k__BackingField = bVar2;
        bVar2 = this.mIsTempDungeonWeek;
        EditorGameOption._AACGAJHJPAE_k__BackingField = bVar2;
        EditorGameOption._FEEFGNECOGO_k__BackingField = this.mCDNPlatformForEditor;
        EditorGameOption._LEMEEAODMND_k__BackingField = this.mCDNServerTypeForEditor;
        pSVar7 = this.mCDNVersionForEditor;
        EditorGameOption._LBBCCKNJBLG_k__BackingField = pSVar7;
        pSVar7 = this.mServerAppVersion;
        EditorGameOption._NEBIFOJOPBA_k__BackingField = pSVar7;

        EditorGameOption.LocalKey = mLocalKey;
        return;
    }

    public void OnEnable()
    {
        bool bVar1;
        UPResourceManager pUVar2;
        UnityEngine.Object pOVar3;
        BattleToolManager this_00;
        GameObject this_01;
        UIManager this_02;

        if ((EditorGameOption._ABPKAEIBDDM_k__BackingField) != (false))
        {
            pUVar2 = UPResourceManager.Instance;
            pOVar3 = pUVar2.LoadResource<UnityEngine.Object>("GameData/Prefab/Canvas", null, 1, null, UPSoundManager.Type.None);
            bVar1 = pOVar3;
            if (bVar1)
            {
                pOVar3.name = "MiniProfiler";
                pOVar3 = Instantiate(pOVar3);
                DontDestroyOnLoad(pOVar3);
            }
        }
        if ((EditorGameOption._MLPPGBJPKGB_k__BackingField) != (false))
        {
            this_00 = BattleToolManager.Instance;
            this_00.Init();
        }
        pUVar2 = UPResourceManager.Instance;
        this_01 = pUVar2.LoadResource<GameObject>("Remain/UI/Prefab/UIManager", null, -1, null, UPSoundManager.Type.None);
        this_02 = this_01.AddComponent<UIManager>();
        if ((this_02) != (null))
        {
            this_02.Init();
            return;
        }
    }

    void EditorGameOption_OnEnable() { /* failed decompile! */ }

    public void Start()
    {
        return;
    }


    public EditorGameOption()
    {
        this.mServerType = NetworkManager.ServerType.SERVICE;
        this.mIsValidTutorial = true;
        this.mDevicePerformanceType = GameDefine.EDevicePerformanceType.Low;
        this.mIsValidHockeyApp = true;
        this.mHiveServerZoneType = ZoneType.REAL;
        this.mServerAppVersion = String.Empty;
        return;
    }
}
