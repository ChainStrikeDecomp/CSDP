using hive;
using MiniJSON;
using Quest;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static GameDefine;
using static Goto.ToMove;
using static UPResourceManager;
using static UPSceneManager;

public class NetworkManager : MonoSingletonT<NetworkManager>
{
    public const int SERVER_ERROR_GROUP_VALUE_MIN = 0;
    public const int SERVER_EXPLICIT_CODE_ERROR = 100;
    public const int SERVER_WRONG_ACCESS_ERROR_VALUE_GROUP_MIN = 300;
    public const int SERVER_WRONG_ACCESS_ERROR_VALU_GROUP_MAX = 799;
    public const int SERVER_CUSTOM_ERROR_VALUE_GROUP_MIN = 800;
    public const int SERVER_CUSTOM_ERROR_VALU_GROUP_MAX = 999;
    public const int SERVER_RESTART_NEED_ERROR_VALUE_GROUP_MIN = 1000;
    public const int SERVER_RESTART_AND_CUSTOM_MESSAGE_NEED_ERROR_VALUE_GROUP_MIN = 2000;
    private static ObscuredString ACGONNBJCEM;
    private const int CHFCLKHAKOG = 2;
    private readonly ObscuredString EGNJEEOLBCG;
    private readonly ObscuredString JPJMBJFDEML;
    private readonly ObscuredString PHCLANJGKDK;
    private readonly ObscuredString BBDGBIEDJKL;
    private readonly ObscuredString PLCDBMKHBGD;
    private readonly ObscuredString JELHPEOFPAP;
    private readonly ObscuredString AJCDMIIPNCI;
    private readonly ObscuredString PJBMPLGGEKM;
    private readonly ObscuredString BPHENKLGELD;
    private readonly ObscuredString MAOBHPJMAFL;
    private readonly ObscuredString NFGMKEAPDIH;
    private readonly ObscuredString ONFOKFOCACO;
    private readonly ObscuredString DJNFECIOGAH;
    private readonly ObscuredString GCIKGJAMLDO;
    private readonly ObscuredString KGPLIICFKGM;
    private Queue<HttpData> DKBBPNEHDHE;
    private bool CHOBDJOILOD;
    private float LABBEOJFELA;
    private NetworkReachability NBHJNBMGHPM;
    private Coroutine ODCMLPPKNCD;
    private float IAPGLLJEPLF;
    private string KEPBIBAPLMB;
    private Crypto EDGCFKEPJNP;
    private Crypto IGLFLMBDIBK;
    private WWW LKJPCJAMNKC;
    private ObscuredString _JCLBMIOMBGI_k__BackingField = new("");
    private static int _NDFNDFFCLMB_k__BackingField;
    private ObscuredInt _NKEIEJOBOIB_k__BackingField;
    private int DBFOLKNEPPM;

    public enum ErrorActionType
    {
        CodeError = -1,
        None = 0,
        ReStart = 1,
        Custom = 2,
        Quit = 3
    }

    public enum ESERVER_ERROR_CUSTOM_MESSAGE
    {
        GUILD_EXIST = 801,
        GUILD_NOT_EXIST = 802,
        NICKNAME_ALREADY_EXISTS = 803,
        FRIEND_COUNT_IS_MAX_TARGET = 804,
        FRIEND_REQUEST_RECEIVE_COUNT_MAX = 805,
        GUILD_REQUEST_JOIN_EXIST = 806,
        GUILD_MEMBER_MAX = 807,
        FRIEND_REQUEST_ALREADY_EXIST_RECEIVE = 808,
        FRIEND_REQUEST_USER_DATA_NOT_EXIST = 809,
        FRIEND_COUNT_IS_MAX = 810,
        GUILD_WITHDRAW_FAIL = 812,
        COMMENT_WRITE_NOT_ANYONE = 814,
        COMMENT_NOT_MATCH = 815,
        FRIENDSHIP_ALREADY_EXIST = 816,
        FRIEND_REQUEST_ALREADY_EXIST_SEND = 817,
        FRIEND_REAL_TIME_PVP_MY_CHARACTER_LACK = 818,
        FRIEND_REAL_TIME_PVP_ENEMY_CHARACTER_LACK = 819,
        FRIEND_REQUEST_NOT_EXIST = 820,
        FRIENDSHIP_NOT_EXIST = 821,
        FRIENDSHIP_POINT_CAN_NOT_SEND_TIME = 822,
        FRIENDSHIP_POINT_IS_MAX = 823,
        FRIEND_REQUEST_SEND_COUNT_MAX = 824,
        FRIEND_ADD_MAX = 825,
        FRIEND_DELETE_MAX = 826,
        FRIEND_CHARACTER_NOT_AVAILABLE = 827,
        DUNGEON_ENTER_LIMIT_COUNT_REMAIN = 828,
        DUNGEON_ENTER_PURCHASE_COUNT_LACK = 829,
        NICKNAME_IS_TOO_SHORT = 830,
        NICKNAME_IS_OVER_LONG = 831,
        NICKNAME_CONTAINS_INVALID_WORDS = 832,
        GUILD_NAME_IS_TOO_SHORT = 833,
        GUILD_NAME_IS_OVER_LONG = 834,
        GUILD_NAME_CONTAINS_INVALID_WORDS = 835,
        COMMENT_ALREADY_LIKE = 840,
        COMMENT_NOT_EXIST = 843,
        USER_RESET_ERROR_GUILD_MEMBER = 845,
        GUILD_ATTENDANCE_ALREADY_CHECK = 846,
        GUILD_ATTENDANCE_NO_REAWARD = 848,
        GUILD_ATTENDANCE_ALREADY_REWARD = 849,
        DUNGEON_CONTINUE_COUNT_ERROR = 851,
        CHARACTER_SLOT_MAX = 852,
        EQUIPMENT_SLOT_MAX = 853,
        RELIC_SLOT_MAX = 854,
        FRIEND_REAL_TIME_PVP_MY_VERSION_ERROR = 855,
        FRIEND_REAL_TIME_PVP_FRIEND_VERSION_ERROR = 856,
        GUILD_BATTLE_ENTRY_USER_REENTRANCE = 857,
        GUILD_BATTLE_ENTRY_USER_INVALID_DEPORT = 858,
        GUILD_BATTLE_ENTRY_USER_INVALID_WITHDRAW = 859,
        GUILD_USER_ALREADY_REQUEST_CANCEL = 860,
        GUILD_MASTER_ALREADY_WITHDRAW = 861,
        GUILD_NOT_SAME = 862,
        COSTUME_SLOT_MAX = 863,
        GUILD_JOIN_TYPE_CHANGE = 864,
        LEVEL_UP_PACKAGE_TOO_LOW_LEVEL = 865,
        WORLD_BOSS_ATTACK_SEASON_TIME_OVER_ERROR = 866,
        WORLD_BOSS_ATTACK_SEASON_ERROR = 867,
        WORLD_BOSS_ATTACK_DECK_BAN_ERROR = 868,
        WORLD_BOSS_ATTACK_DECK_ERROR = 869,
        GUILD_JOIN_TYPE_CHANGE_DIRECTLY = 871,
        WEEK_DUNGEON_ERROR = 880,
        WORLDBOSS_END_SEASON = 890,
        WORLDBOSS_CLOSED = 891,
        BATTLE_OUT_OF_DATE = 893,
        IAP_COMMON_ERROR = 900,
        IAP_RECEIPT_CONFIRM_TIMEOUT_ERROR = 901,
        SERVER_CUSTOM_MESSAGE_AND_RESTART = 997,
        SERVER_CUSTOM_MESSAGE = 998,
        CLOSE_CONTENTS = 999
    }

    public enum ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART
    {
        AUTH_V4_ERROR = 1000,
        DATA_PAGE_NOT_EXIST = 1001,
        GOODS_TYPE_NOT_EXIST = 1002,
        DESIGN_PAGE_NOT_EXIST = 1003,
        DESIGN_DATA_ERROR = 1004,
        USER_DATA_NOT_EXIST = 1005,
        GAME_DATA_NOT_EXIST = 1006,
        SERVICE_MAINTENANCE = 1007,
        SESSION_EXPIRED = 1008,
        INVALID_RESOURCE_VERSION = 1010,
        DB_FAILED = 1011,
        CACHE_FAILED = 1012,
        REDIS_FAILED = 1013,
        SYSTEM_ERROR = 1015,
        HTTP_REQUEST_FAILED = 1016,
        API_PARAM_DATA_EMPTY = 1018,
        REAL_TIME_PVP_ERROR = 1019,
        DUNGEON_ERROR = 1020,
        AUTH_V4_BLOCK = 1100
    }

    public enum ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART
    {
        MULTI_LOGIN = 2001,
        LOW_PATCH_VERSION = 2002,
        CHECK_SERVER_BLOCK = 2003,
        MIN_BATTLE_TIME = 2004,
        MANY_PACKET_SENT = 2005,
        APPGUARD_STATUS_FAILED = 2007,
        FUNCTION_VERSION_ERROR = 2008,
        SERVER_IS_CLOSED = 2009,
        DIFFERENT_APP_VERSION = 2100
    }

    public enum ServerType
    {
        NONE = 0,
        DEV = 1,
        QA = 2,
        STAGING = 3,
        SERVICE = 4,
        QA2 = 5
    }

    public static string SessionKey
    {
        get
        {
            string pSVar1;
            ObscuredString value;
            value = NetworkManager.ACGONNBJCEM;
            pSVar1 = value;
            return pSVar1;
        }
    }

    public GameDefine.EGAME_SERVER GameServerType 
    { 
        get
        {
            bool bVar1;
            EGAME_SERVER GVar2;

            bVar1 = IsValidGameServer;
            if (!(bVar1))
            {
                GameServerType = GameDefine.EGAME_SERVER.NONE;
            }
            GVar2 = (EGAME_SERVER) LocalPlayerData.GetInt(LocalPlayerData.Type.GAME_SERVER);
            return GVar2;
        }

        set
        {
#if CSDP_CUSTOM_SERVER_LIST
            // don't write local server to localplayerdata.
            if (value != EGAME_SERVER.GLOBAL)
                LocalPlayerData.SetData_3(LocalPlayerData.Type.GAME_SERVER, (int)value);
#else
            LocalPlayerData.SetData_3(LocalPlayerData.Type.GAME_SERVER, (int)value);
#endif
        }
    }

    public bool IsValidGameServer
    {
        get
        {
            bool bVar1;
            ServerType NVar2;
            NVar2 = EditorGameOption.ServerType;
            if (NVar2 == NetworkManager.ServerType.SERVICE || NVar2 == NetworkManager.ServerType.STAGING || NVar2 == NetworkManager.ServerType.QA || NVar2 == NetworkManager.ServerType.DEV)
            {
                bVar1 = true;
            }
            else
            {
                NVar2 = EditorGameOption.ServerType;
                bVar1 = (NVar2) == (NetworkManager.ServerType.QA2);
            }
            return bVar1;
        }
    }

    public string CurrentServerURL { get => this._JCLBMIOMBGI_k__BackingField; }

    public bool CanSelectGameServerType
    {
        get
        {
            bool bVar1;
            EGAME_SERVER GVar2;

            bVar1 = this.IsValidGameServer;
            if (bVar1)
            {
                GVar2 = this.GameServerType;
                bVar1 = (GVar2) == EGAME_SERVER.NONE;
            }
            else
            {
                bVar1 = false;
            }
            return bVar1;
        }
    }

    public ObscuredInt PacketCount { get => _NKEIEJOBOIB_k__BackingField; set => _NKEIEJOBOIB_k__BackingField = value; }

    public static int SequenceKey { get => _NDFNDFFCLMB_k__BackingField; set => _NDFNDFFCLMB_k__BackingField = value; }

    public Crypto GetDefaultCrypto()
    {
        return this.IGLFLMBDIBK;
    }

    public void Release()
    {
        int iVar1;
        string pSVar2;
        HttpData[] pHVar3;
        string MOBPMGIGFHI;
        int uVar5;
        int local_44;

        local_44 = 0;
        UtilityClass.DeviceTestLogger("NetworkManager Release", "");
        if ((this.DKBBPNEHDHE) != (null))
        {
            iVar1 = this.DKBBPNEHDHE.Count;
            if ((0) < (iVar1))
            {
                local_44 = this.DKBBPNEHDHE.Count;
                pSVar2 = local_44.ToString();
                UtilityClass.DeviceTestLogger("NetworkManager Release Packets", pSVar2);
                pHVar3 = this.DKBBPNEHDHE.ToArray();
                uVar5 = 0;
                while (true)
                {
                    if ((pHVar3.Length) <= (uVar5))
                    {
                        break;
                    }
                    local_44 = (uVar5) + (1);
                    pSVar2 = local_44.ToString();
                    MOBPMGIGFHI = pHVar3[uVar5].API_Name;
                    UtilityClass.DeviceTestLogger(pSVar2, MOBPMGIGFHI);
                    uVar5 = (uVar5) + (1);
                }
            }
        }
        this.Stop_Messaging(true);
        return;
    }

    public void Stop_Messaging(bool EJDMEIKMJLJ)
    {
        SceneType UVar1;
        UIManager this_00;
        UPSceneManager this_01;
        TimeController this_02;
        ObscuredInt OVar2;

        if ((this.LKJPCJAMNKC) != (null))
        {
            this.LKJPCJAMNKC.Dispose();
            this.LKJPCJAMNKC = null;
        }
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        if ((this.ODCMLPPKNCD) != (null))
        {
            this.StopCoroutine(this.ODCMLPPKNCD);
            this.ODCMLPPKNCD = null;
        }
        this.LABBEOJFELA = 0.0f;
        this.CHOBDJOILOD = false;
        OVar2 = 0;
        this._NKEIEJOBOIB_k__BackingField = OVar2;
        this.KEPBIBAPLMB = String.Empty;
        this_01 = UPSceneManager.Instance;
        UVar1 = this_01.CurrentSceneType;
        if (((UVar1) != (SceneType.Battle)) || (!(EJDMEIKMJLJ)))
        {
            return;
        }
        this_02 = TimeController.Instance;
        this_02.NotifyGameStop(true, 0.0f);
        return;
    }

    public bool SendPacket<T>(T BMNGCPCMGPJ, Action<Dictionary<string, object>> DEIHIEHAEBC, bool BMFGGHICFHL)
        where T : HttpData
    {
        bool bVar2;
        int iVar3;
        string pSVar4;
        bool uVar5;
        HttpData this_00;
        string pSVar6;
        Delegate pDVar7;
        string ppSVar10;
        float fVar11;
        Queue<HttpData>.Enumerator local_88;
        Queue<HttpData>.Enumerator local_70;

        if (((this.ODCMLPPKNCD) == (null)) && (BMFGGHICFHL))
        {
            pSVar4 = BMNGCPCMGPJ.API_Name;
            pSVar4 = string.Concat("Not working network message-loop!! (try insert api : {0})", pSVar4);
        }
        else
        {
            if (!(BMFGGHICFHL))
            {
                if ((DEIHIEHAEBC) != (null))
                {
                    pDVar7 = Delegate.Combine(BMNGCPCMGPJ.OnReceiveDataEvent, DEIHIEHAEBC);
                    BMNGCPCMGPJ.OnReceiveDataEvent = pDVar7 as Action<Dictionary<string, object>>;
                }
                this.DKBBPNEHDHE.Enqueue(BMNGCPCMGPJ);
                fVar11 = Time.realtimeSinceStartup;
                this.IAPGLLJEPLF = fVar11;
                pSVar4 = BMNGCPCMGPJ.API_Name;
                this.KEPBIBAPLMB = pSVar4;
                bVar2 = UtilityClass.IsShowLog();
                if (bVar2)
                {
                    pSVar4 = BMNGCPCMGPJ.API_Name;
                    pSVar6 = BMNGCPCMGPJ.ToJson();
                    pSVar4 = UtilityClass.StrFormat("Send Data [{2}.{0}] : {1}", pSVar4, pSVar6, this.DKBBPNEHDHE.Count.ToString());
                    LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                }
                return true;
            }
            local_88 = this.DKBBPNEHDHE.GetEnumerator();
            local_70 = local_88;
            do
            {
                uVar5 = local_70.MoveNext();
                if (!uVar5)
                {
                    fVar11 = Time.realtimeSinceStartup;
                    if ((0.1) <= ((fVar11) - (this.IAPGLLJEPLF)))
                    {
                        if ((DEIHIEHAEBC) != (null))
                        {
                            pDVar7 = Delegate.Combine(BMNGCPCMGPJ.OnReceiveDataEvent, DEIHIEHAEBC);
                            BMNGCPCMGPJ.OnReceiveDataEvent = pDVar7 as Action<Dictionary<string, object>>;
                        }
                        this.DKBBPNEHDHE.Enqueue(BMNGCPCMGPJ);
                        fVar11 = Time.realtimeSinceStartup;
                        this.IAPGLLJEPLF = fVar11;
                        pSVar4 = BMNGCPCMGPJ.API_Name;
                        this.KEPBIBAPLMB = pSVar4;
                        bVar2 = UtilityClass.IsShowLog();
                        if (bVar2)
                        {
                            pSVar4 = BMNGCPCMGPJ.API_Name;
                            pSVar6 = BMNGCPCMGPJ.ToJson();
                            pSVar4 = UtilityClass.StrFormat("Send Data [{2}.{0}] : {1}", pSVar4, pSVar6, this.DKBBPNEHDHE.Count.ToString());
                            LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                        }
                        return true;
                    }
                    pSVar4 = BMNGCPCMGPJ.API_Name;
                    iVar3 = pSVar4.CompareTo(this.KEPBIBAPLMB);
                    if ((iVar3) != (0))
                    {
                        if ((DEIHIEHAEBC) != (null))
                        {
                            pDVar7 = Delegate.Combine(BMNGCPCMGPJ.OnReceiveDataEvent, DEIHIEHAEBC);
                            BMNGCPCMGPJ.OnReceiveDataEvent = pDVar7 as Action<Dictionary<string, object>>;
                        }
                        this.DKBBPNEHDHE.Enqueue(BMNGCPCMGPJ);
                        fVar11 = Time.realtimeSinceStartup;
                        this.IAPGLLJEPLF = fVar11;
                        pSVar4 = BMNGCPCMGPJ.API_Name;
                        this.KEPBIBAPLMB = pSVar4;
                        bVar2 = UtilityClass.IsShowLog();
                        if (bVar2)
                        {
                            pSVar4 = BMNGCPCMGPJ.API_Name;
                            pSVar6 = BMNGCPCMGPJ.ToJson();
                            pSVar4 = UtilityClass.StrFormat("Send Data [{2}.{0}] : {1}", pSVar4, pSVar6, this.DKBBPNEHDHE.Count.ToString());
                            LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                        }
                        return true;
                    }
                    pSVar4 = BMNGCPCMGPJ.API_Name;
                    ppSVar10 = "Took too long to send packet ({0})";
                    pSVar4 = UtilityClass.StrFormat(ppSVar10, pSVar4);
                    UtilityClass.DeviceTestLogger(pSVar4, string.Empty);
                    return false;
                }
                this_00 = local_70.Current;
                pSVar4 = this_00.API_Name;
                pSVar6 = BMNGCPCMGPJ.API_Name;
                iVar3 = pSVar4.CompareTo(pSVar6);
            } while ((iVar3) != (0));
            pSVar4 = BMNGCPCMGPJ.API_Name;
            ppSVar10 = "Failed to send packet ({0})";
            pSVar4 = UtilityClass.StrFormat(ppSVar10, pSVar4);
        }
        UtilityClass.DeviceTestLogger(pSVar4, string.Empty);
        return false;
    }


    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public NetworkManager()
    {
        this.EGNJEEOLBCG = "http://localhost:8080/Game/gateway.php";
        this.JPJMBJFDEML = "https://testqa-projects.com2us.net/Game/gateway.php";
        this.PHCLANJGKDK = "https://testqa2-projects.com2us.net/Game/gateway.php";
        this.BBDGBIEDJKL = "https://staging-chainstrike-gb.qpyou.cn/Game/gateway.php";
        this.PLCDBMKHBGD = "https://staging-chainstrike-sea.qpyou.cn/Game/gateway.php";
        this.JELHPEOFPAP = "https://staging-chainstrike-jp.qpyou.cn/Game/gateway.php";
        this.AJCDMIIPNCI = "https://staging-chainstrike-kr.qpyou.cn/Game/gateway.php";
        this.PJBMPLGGEKM = "https://staging-chainstrike-eu.qpyou.cn/Game/gateway.php";
        this.BPHENKLGELD = "https://staging-chainstrike-cn.qpyou.cn/Game/gateway.php";
        // edited for CSDP
        this.MAOBHPJMAFL = "http://localhost:8080/Game/gateway.php";
        this.NFGMKEAPDIH = "https://cspserver.com/Game/gateway.php";

        this.ONFOKFOCACO = "https://chainstrike-jp.qpyou.cn/Game/gateway.php";
        this.DJNFECIOGAH = "https://chainstrike-kr.qpyou.cn/Game/gateway.php";
        this.GCIKGJAMLDO = "https://chainstrike-eu.qpyou.cn/Game/gateway.php";
        this.KGPLIICFKGM = "https://chainstrike-cn.qpyou.cn/Game/gateway.php";
        this.DKBBPNEHDHE = new();
        this.KEPBIBAPLMB = String.Empty;
        this.EDGCFKEPJNP = new();
        this.IGLFLMBDIBK = new();
        this.DBFOLKNEPPM = -(1);

        ACGONNBJCEM = "unknown";
        return;
    }

    public bool CheckNetworkState()
    {
        NetworkReachability NVar1;
        NetworkReachability NVar2;

        NVar2 = this.NBHJNBMGHPM;
        NVar1 = Application.internetReachability;
        if ((NVar2) == (NVar1))
        {
            NVar2 = this.NBHJNBMGHPM;
        }
        else
        {
            NVar2 = Application.internetReachability;
            this.NBHJNBMGHPM = NVar2;
        }
        return (NVar2) != (NetworkReachability.NotReachable);
    }

    public static void SetSessionKey(string LHMIFGOPIPP)
    {
        ObscuredString pOVar1;

        pOVar1 = LHMIFGOPIPP;
        NetworkManager.ACGONNBJCEM = pOVar1;
        return;
    }

    public GameDefine.EGAME_SERVER GetGameServerTypeByAccessedIP()
    {
        bool bVar1;
        EGAME_SERVER GVar2;
        TableManager this_00;
        string ILJAGCFPJKN;

        ILJAGCFPJKN = String.Empty;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            ILJAGCFPJKN = Configuration.getHiveCountry();
        }
        this_00 = TableManager.Instance;
        GVar2 = this_00.GetGameServerTypeByCounteryCode(ILJAGCFPJKN);
        return GVar2;
    }

    public String GetStagingServerURL()
    {
        bool bVar1;
        EGAME_SERVER GVar2;
        ObscuredString a;
        string pSVar3;

        GVar2 = this.GameServerType;
        if (GVar2 == EGAME_SERVER.NONE)
        {
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                GVar2 = GetGameServerTypeByAccessedIP();
            }
            else
            {
                GVar2 = EGAME_SERVER.NONE;
            }
            GameServerType = GVar2;
        }
        pSVar3 = String.Empty;
        GVar2 = this.GameServerType;
        switch (GVar2)
        {
            case GameDefine.EGAME_SERVER.GLOBAL:
                a = this.BBDGBIEDJKL;
                break;
            case GameDefine.EGAME_SERVER.ASIA:
                a = this.PLCDBMKHBGD;
                break;
            case GameDefine.EGAME_SERVER.EUROPE:
                a = this.PJBMPLGGEKM;
                break;
            case GameDefine.EGAME_SERVER.JAPAN:
                a = this.JELHPEOFPAP;
                break;
            case GameDefine.EGAME_SERVER.KOREA:
                a = this.AJCDMIIPNCI;
                break;
            case GameDefine.EGAME_SERVER.CHINA:
                a = this.BPHENKLGELD;
                break;
            default:
                return pSVar3;
        }
        bVar1 = a == null;
        if (!(bVar1))
        {
            if ((a) != (null))
            {
                pSVar3 = a;
                return pSVar3;
            }
        }
        return null;
    }

    public String GetServiceServerURL()
    {
        bool bVar1;
        EGAME_SERVER GVar2;
        ObscuredString a;
        string pSVar3;

        GVar2 = this.GameServerType;
        if (GVar2 == EGAME_SERVER.NONE)
        {
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                GVar2 = GetGameServerTypeByAccessedIP();
            }
            else
            {
                GVar2 = EGAME_SERVER.NONE;
            }
            GameServerType = GVar2;
        }
        pSVar3 = String.Empty;
        GVar2 = this.GameServerType;
        switch (GVar2)
        {
            case GameDefine.EGAME_SERVER.GLOBAL:
                a = this.MAOBHPJMAFL;
                break;
            case GameDefine.EGAME_SERVER.ASIA:
                a = this.NFGMKEAPDIH;
                break;
            case GameDefine.EGAME_SERVER.EUROPE:
                a = this.GCIKGJAMLDO;
                break;
            case GameDefine.EGAME_SERVER.JAPAN:
                a = this.ONFOKFOCACO;
                break;
            case GameDefine.EGAME_SERVER.KOREA:
                a = this.DJNFECIOGAH;
                break;
            case GameDefine.EGAME_SERVER.CHINA:
                a = this.KGPLIICFKGM;
                break;
            default:
                return pSVar3;
        }
        bVar1 = a == null;
        if (!(bVar1))
        {
            if ((a) != (null))
            {
                pSVar3 = a;
                return pSVar3;
            }
        }
        return null;
    }

    public void Init()
    {
        bool bVar2;
        EGAME_SERVER GVar3;
        string plVar4;
        string pSVar6;
        CommonMessageBox this_00;
        ObscuredString pOVar10;
        ServerType NStack_44;

        NStack_44 = ServerType.NONE;
        UtilityClass.DeviceTestLogger("Initialize NetworkManager", "");
        this.EDGCFKEPJNP.Init();
        this.IGLFLMBDIBK.Init();
        this.DKBBPNEHDHE.Clear();
        NetworkManager.SetSessionKey("unknown");
        NetworkManager.SequenceKey = 0;
        this.DBFOLKNEPPM = -(1);
        this.Stop_Messaging(true);
        NStack_44 = EditorGameOption.ServerType;
        switch (NStack_44)
        {
            case ServerType.DEV:
                bVar2 = EditorGameOption.IsForceHttp;
                pOVar10 = this.EGNJEEOLBCG;
                if (!(bVar2))
                {
                    break;
                }
                pSVar6 = pOVar10;
                bVar2 = pSVar6.Contains("https://");
                if (bVar2)
                {
                    pSVar6 = pSVar6.Replace("https://", "http://");
                }
                pOVar10 = pSVar6;
                this._JCLBMIOMBGI_k__BackingField = pOVar10;
                break;
            case ServerType.QA:
                pOVar10 = this.JPJMBJFDEML;
                this._JCLBMIOMBGI_k__BackingField = pOVar10;
                break;
            case ServerType.STAGING:
                pSVar6 = this.GetStagingServerURL();
                pOVar10 = pSVar6;
                this._JCLBMIOMBGI_k__BackingField = pOVar10;
                break;
            case ServerType.SERVICE:
                pSVar6 = this.GetServiceServerURL();
                pOVar10 = pSVar6;
                this._JCLBMIOMBGI_k__BackingField = pOVar10;
                break;
            case ServerType.QA2:
                pOVar10 = this.PHCLANJGKDK;
                this._JCLBMIOMBGI_k__BackingField = pOVar10;
                break;
            default:
                break;
        }
        NStack_44 = EditorGameOption.ServerType;
        plVar4 = NStack_44.ToString();
        if ((plVar4) != (null))
        {
            UtilityClass.DeviceTestLogger("EditorServerType", plVar4);
            GVar3 = this.GameServerType;
            plVar4 = GVar3.ToString();
            if ((plVar4) != (null))
            {
                UtilityClass.DeviceTestLogger("GameServerType", plVar4);
                pOVar10 = this._JCLBMIOMBGI_k__BackingField;
                pSVar6 = pOVar10;
                UtilityClass.DeviceTestLogger("Server URL", pSVar6);
                pSVar6 = this._JCLBMIOMBGI_k__BackingField;
                bVar2 = string.IsNullOrEmpty(pSVar6);
                if (bVar2)
                {
                    this_00 = CommonMessageBox.Instance;
                    this_00.ShowDebug("NetworkManager Server URL is empty!!", "");
                }
                else
                {
                    this.Run_Messaging();
                }
                return;
            }
        }
    }

    public void Run_Messaging()
    {
        IEnumerator routine;
        Coroutine pCVar1;
        TimeController this_00;

        this.Stop_Messaging(true);
        routine = this.HttpMessageLoop();
        pCVar1 = this.StartCoroutine(routine);
        this.ODCMLPPKNCD = pCVar1;
        this_00 = TimeController.Instance;
        this_00.NotifyGameStop(false, 0.0f);
        return;
    }

    public short ParseHeaderSize(byte[] HHHAAPFAKPI)
    {
        short iVar1;
        byte[] value;
        byte[] src;

        value = new byte[2];
        src = this.LKJPCJAMNKC.bytes;
        Buffer.BlockCopy(src, 0, value, 0, 2);
        iVar1 = BitConverter.ToInt16(value, 0);
        return iVar1;
    }

    public void ParseHeader(short CKKALJLDLIN, out int MCPHJNEHNDK, out ErrorActionType IEPLACCKBHM)
    {
        bool bVar3;
        int LNENGBAHBKI;
        int iVar4;
        ErrorActionType NVar5;
        byte[] dst;
        byte[] src;
        Encoding pEVar6;
        string pSVar7;
        Dictionary<string, object> this_00;
        object pUVar8;

        MCPHJNEHNDK = -(1);
        IEPLACCKBHM = NetworkManager.ErrorActionType.None;
        dst = new byte[CKKALJLDLIN];
        src = this.LKJPCJAMNKC.bytes;
        Buffer.BlockCopy(src, 2, dst, 0, CKKALJLDLIN);
        pEVar6 = Encoding.UTF8;
        pSVar7 = pEVar6.GetString(dst);
        this_00 = Json.Deserialize(pSVar7) as Dictionary<string, object>;
        if ((this_00) != (null))
        {
            bVar3 = this_00.ContainsKey("key");
            if (bVar3)
            {
                pUVar8 = this_00["key"];
                pSVar7 = Convert.ToString(pUVar8);
                NetworkManager.SetSessionKey(pSVar7);
            }
            bVar3 = this_00.ContainsKey("seq");
            if (bVar3)
            {
                pUVar8 = this_00["seq"];
                LNENGBAHBKI = Convert.ToInt32(pUVar8);
                iVar4 = NetworkManager.SequenceKey;
                if ((iVar4) < (LNENGBAHBKI))
                {
                    NetworkManager.SequenceKey = LNENGBAHBKI;
                }
            }
            bVar3 = this_00.ContainsKey("error");
            if (!(bVar3))
            {
                return;
            }
            pUVar8 = this_00["error"];
            iVar4 = Convert.ToInt32(pUVar8);
            if (((iVar4) != (200)) && this_00.ContainsKey("type"))
            {
                pUVar8 = this_00["type"];
                NVar5 = (ErrorActionType) Convert.ToInt32(pUVar8);
                IEPLACCKBHM = NVar5;
            }
            MCPHJNEHNDK = iVar4;
            return;
        }
        IEPLACCKBHM = NetworkManager.ErrorActionType.CodeError;
        return;
    }

    public byte[] ParseBody(byte[] NPCGMCIPLPE, int CKKALJLDLIN)
    {
        int count;
        byte[] pBVar1;
        byte[] src;

        pBVar1 = this.LKJPCJAMNKC.bytes;
        count = ((-(2)) - (CKKALJLDLIN)) + (pBVar1.Length);
        pBVar1 = new byte[count];
        src = this.LKJPCJAMNKC.bytes;
        Buffer.BlockCopy(src, (CKKALJLDLIN) + (2), pBVar1, 0, count);
        pBVar1 = this.EDGCFKEPJNP.AES128Decrypt(pBVar1);
        return pBVar1;
    }

    public string BodyToJsonData(byte[] NIALLLEJJJA)
    {
        bool bVar1;
        Dictionary<string, string> pDVar2;
        string a;
        Encoding pEVar3;
        string pSVar4;
        byte[] pBStack_38;

        pBStack_38 = null;
        pDVar2 = this.LKJPCJAMNKC.responseHeaders;
        bVar1 = pDVar2.ContainsKey("Content-Encoding");
        if (bVar1)
        {
            pDVar2 = this.LKJPCJAMNKC.responseHeaders;
            a = pDVar2["Content-Encoding"];
            bVar1 = a == "bzip2";
            if (bVar1)
            {
                pBStack_38 = null;
                UtilityClass.Decompress(NIALLLEJJJA, pBStack_38);
                pEVar3 = Encoding.UTF8;
                NIALLLEJJJA = pBStack_38;
                pSVar4 = pEVar3.GetString(NIALLLEJJJA);
                return pSVar4;
            }
        }
        pEVar3 = Encoding.UTF8;
        pSVar4 = pEVar3.GetString(NIALLLEJJJA);
        return pSVar4;
    }

    public void ReceivedDataProcessing(HttpData BMNGCPCMGPJ, string IHAILAEAGNN)
    {
        bool bVar2;
        int iVar3;
        string pSVar4;
        Dictionary<string, object> this_00;
        Dictionary<string, object> pUVar5;
        long NIFEPNMEMNN;
        UserInfo pUVar6;
        Dictionary<string, object> GDCDAPAAKAG;
        Action<Dictionary<string, object>> this_01;
        DateTime DStack_38;

        DStack_38 = new();
        pSVar4 = UtilityClass.StrFormat("ReceivedDataProccessing : {0}", IHAILAEAGNN);
        LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
        bVar2 = string.IsNullOrEmpty(IHAILAEAGNN);
        if (bVar2)
        {
            pSVar4 = BMNGCPCMGPJ.API_Name;
            pSVar4 = UtilityClass.StrFormat("Answered json string is NullOrEmpty. HttpName is {0}", pSVar4);
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        this_00 = BMNGCPCMGPJ.JsonToData(IHAILAEAGNN);
        if ((this_00) == (null))
        {
            pSVar4 = "receiveData is null";
            LogClass.DebugLogError(pSVar4, null);
            return;
        }
        bVar2 = this_00.ContainsKey("server_tick");
        if (bVar2)
        {
            NIFEPNMEMNN = Convert.ToInt64(this_00["server_tick"]);
            ServerTimeInfo.SetServerTime(NIFEPNMEMNN);
            DStack_38 = ServerTimeInfo.GetDateTimeMidNightInToday();
            pSVar4 = DStack_38.ToString();
            UtilityClass.DeviceTestLogger("MidNight DateTime", pSVar4);
        }
        bVar2 = this_00.ContainsKey("goods");
        if (bVar2)
        {
            pUVar6 = UserInfo.Instance;
            GDCDAPAAKAG = this_00["goods"] as Dictionary<string, object>;
            pUVar6.ParseUserData(GDCDAPAAKAG);
        }
        iVar3 = Convert.ToInt32(this_00["error_code"]);
        if ((iVar3) != (200))
        {
            return;
        }
        this_01 = BMNGCPCMGPJ.OnReceiveDataEvent;
        if ((this_01) != (null))
        {
            pUVar5 = this_00["result"] as Dictionary<string, object>;
            this_01.Invoke(pUVar5);
        }

        bVar2 = this_00.ContainsKey("quest_achievement_update_list");
        if (bVar2)
        {
            Manager.Update(this_00);
            Manager.UpdateLimited(this_00);
        }
        pUVar6 = UserInfo.Instance;
        pUVar6.SetDungeonEnterLimit(this_00);
        pUVar6 = UserInfo.Instance;
        pUVar6.SetShopObjList(this_00);
        bVar2 = BMNGCPCMGPJ.IsUpdateUI;
        if (!(bVar2))
        {
            return;
        }
        UpdateToTargets();
        return;
    }

    public void UpdateToTargets()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.UpdateContents();
        return;
    }

    public void UnLockScreen()
    {
        int iVar1;
        UIManager this_00;
        ObscuredInt OVar2;

        OVar2 = this._NKEIEJOBOIB_k__BackingField;
        iVar1 = OVar2;
        if ((0) < (iVar1))
        {
            return;
        }
        OVar2 = 0;
        this._NKEIEJOBOIB_k__BackingField = OVar2;
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        return;
    }

    public void ShowErrorTextLog(string LHHOMOBODPM, string MOBPMGIGFHI)
    {
        ServerType NVar2;
        RuntimePlatform RVar3;
        string message;

        NVar2 = EditorGameOption.ServerType;
        if ((NVar2) != (NetworkManager.ServerType.SERVICE))
        {
            message = UtilityClass.StrFormat("{0} : {1}", LHHOMOBODPM, MOBPMGIGFHI);
            RVar3 = Application.platform;
            if ((((RVar3) != (RuntimePlatform.Android)) && ((RVar3) != (RuntimePlatform.IPhonePlayer))) || EditorGameOption.IsShowLog)
            {
                Debug.LogWarning(message);
                return;
            }
        }
        return;
    }

    public IEnumerator HttpMessageLoop()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        HttpData IPFHGPNCKBM = null;
        WWW FDAHLKDMMGJ = null;

        int CKKALJLDLIN;
        bool bVar2;
        short CKKALJLDLIN_00;
        int iVar3;
        ObscuredString value;
        string pSVar4;
        byte[] pBVar5;
        object IBCMBJBAJOD;
        NetworkManager this_00;
        WWW pWVar7;
        HttpData pHVar8;
        HttpData ppHVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        ObscuredInt OVar13;
        int iStack_64;
        ErrorActionType NStack_48;
        int iStack_44;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                this_00 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        break;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        iVar3 = this_00.DKBBPNEHDHE.Count;
                        if (((0) < (iVar3)) && ((this_00.CHOBDJOILOD) == (false)))
                        {
                            pHVar8 = this_00.DKBBPNEHDHE.Peek();
                            IPFHGPNCKBM = pHVar8;
                            bVar2 = this_00.CheckNetworkState();
                            if (bVar2)
                            {
                                fVar10 = Time.realtimeSinceStartup;
                                this_00.LABBEOJFELA = fVar10;
                                bVar2 = IPFHGPNCKBM.IsRetryPacket;
                                this_00.CHOBDJOILOD = bVar2;
                                bVar2 = IPFHGPNCKBM.IsShowIndicator;
                                if (bVar2)
                                {
                                    this_00.LockScreen();
                                }
                                value = this_00.CurrentServerURL;
                                pSVar4 = value;
#if CSDP_EXTEND_URLS
                                // continue to use CurrentServerURL unless the ServiceUrl has been received.
                                if (!string.IsNullOrEmpty(DecompDefine.Instance.ServiceUrl))
                                {
                                    pSVar4 = DecompDefine.Instance.ServiceUrl;
                                }
#endif
                                pBVar5 = this_00.MakePostData(IPFHGPNCKBM);
                                pWVar7 = new(pSVar4, pBVar5);
                                this_00.LKJPCJAMNKC = pWVar7;
                                FDAHLKDMMGJ = pWVar7;
                                DKPPOLODFOJ = -(3);
                                bVar2 = this_00.LKJPCJAMNKC.isDone;
                                if (bVar2)
                                {
                                    pWVar7 = this_00.LKJPCJAMNKC;
                                    DKPPOLODFOJ = 3;
                                    HNDLHAEMIJF = pWVar7;
                                    yield return HNDLHAEMIJF; continue;
                                }
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 2;
                                yield return HNDLHAEMIJF; continue;
                            }
                            bVar2 = IPFHGPNCKBM.IsRetryPacket;
                            if (bVar2)
                            {
                                this_00.ShowRetry(IPFHGPNCKBM, false);
                                yield break;
                            }
                            bVar2 = this_00.DKBBPNEHDHE.Contains(IPFHGPNCKBM);
                            if (bVar2)
                            {
                                this_00.DKBBPNEHDHE.Dequeue();
                            }
                        }
                        break;
                    case 2:
                        DKPPOLODFOJ = -(3);
                        fVar10 = Time.realtimeSinceStartup;
                        fVar12 = this_00.LABBEOJFELA;
                        fVar11 = IPFHGPNCKBM.TimeOutSecond;
                        if (((fVar10) - (fVar12)) <= (fVar11))
                        {
                            bVar2 = this_00.LKJPCJAMNKC.isDone;
                            if (bVar2)
                            {
                                pWVar7 = this_00.LKJPCJAMNKC;
                                DKPPOLODFOJ = 3;
                                HNDLHAEMIJF = pWVar7;
                                yield return HNDLHAEMIJF; continue;
                            }
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        if ((this_00.CHOBDJOILOD) == (false))
                        {
                            UtilityClass.DeviceTestLogger("NetworkManager restart messaging", "");
                            bVar2 = this_00.DKBBPNEHDHE.Contains(IPFHGPNCKBM);
                            if (bVar2)
                            {
                                this_00.DKBBPNEHDHE.Dequeue();
                            }
                            this_00.Run_Messaging();
                        }
                        else
                        {
                            UtilityClass.DeviceTestLogger("NetworkManager retry messaging", "");
                            this_00.ShowRetry(IPFHGPNCKBM, true);
                        }
                        if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                        yield break;
                    case 3:
                        DKPPOLODFOJ = -(3);
                        this_00.LABBEOJFELA = 0.0f;
                        this_00.CHOBDJOILOD = false;
                        ppHVar9 = IPFHGPNCKBM;
                        bVar2 = ppHVar9.IsShowIndicator;
                        if (bVar2)
                        {
                            OVar13 = this_00.PacketCount;
                            OVar13--;
                            this_00.PacketCount = OVar13;
                        }
                        pSVar4 = this_00.LKJPCJAMNKC.error;
                        bVar2 = string.IsNullOrEmpty(pSVar4);
                        pWVar7 = this_00.LKJPCJAMNKC;
                        if (bVar2)
                        {
                            pBVar5 = pWVar7.bytes;
                            CKKALJLDLIN_00 = this_00.ParseHeaderSize(pBVar5);
                            CKKALJLDLIN = CKKALJLDLIN_00;
                            if ((0) < (CKKALJLDLIN))
                            {
                                pBVar5 = this_00.LKJPCJAMNKC.bytes;
                                if (((CKKALJLDLIN) + (2)) <= (pBVar5.Length))
                                {
                                    this_00.ParseHeader(CKKALJLDLIN_00, out iStack_44, out NStack_48);
                                    pSVar4 = ppHVar9.API_Name;
                                    iStack_64 = NetworkManager.SequenceKey;
                                    IBCMBJBAJOD = iStack_64.ToString();
                                    pSVar4 = UtilityClass.StrFormat("api({0}), cur_seq({1})", pSVar4, IBCMBJBAJOD);
                                    UtilityClass.DeviceTestLogger("RecvPacket", pSVar4);
                                    if ((iStack_44) == (200))
                                    {
                                        pBVar5 = this_00.LKJPCJAMNKC.bytes;
                                        pBVar5 = this_00.ParseBody(pBVar5, CKKALJLDLIN);
                                        if ((pBVar5) == (null))
                                        {
                                            UtilityClass.DeviceTestLogger("RecvPacket ParseBody is null", "");
                                        }
                                        else
                                        {
                                            pHVar8 = ppHVar9;
                                            pSVar4 = this_00.BodyToJsonData(pBVar5);
                                            this_00.ReceivedDataProcessing(pHVar8, pSVar4);
                                        }
                                    }
                                    else
                                    {
                                        if (iStack_44 == 998 || iStack_44 == 997)
                                        {
                                            pBVar5 = this_00.LKJPCJAMNKC.bytes;
                                            pBVar5 = this_00.ParseBody(pBVar5, CKKALJLDLIN);
                                            if ((pBVar5) != (null))
                                            {
                                                pHVar8 = ppHVar9;
                                                pSVar4 = this_00.BodyToJsonData(pBVar5);
                                            }
                                        }
                                        this_00.ErrorAction(NStack_48, iStack_44, ppHVar9, pSVar4);
                                    }
                                    bVar2 = this_00.DKBBPNEHDHE.Contains(ppHVar9);
                                    if (bVar2)
                                    {
                                        this_00.DKBBPNEHDHE.Dequeue();
                                    }
                                    this_00.UnLockScreen();
                                    if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                                    ppHVar9 = null;
                                    FDAHLKDMMGJ = null;

                                    bVar2 = true;
                                    HNDLHAEMIJF = null;
                                    DKPPOLODFOJ = 1;
                                    yield return HNDLHAEMIJF; continue;
                                }
                            }
                            this_00.ErrorAction(NetworkManager.ErrorActionType.ReStart, 1999, ppHVar9);
                            UtilityClass.DeviceTestLogger("ErrorAction Restart Networking", "");
                        }
                        else
                        {
                            pSVar4 = pWVar7.error;
                            this_00.ShowErrorTextLog("WWW Error", pSVar4);
                            bVar2 = ppHVar9.IsRetryPacket;
                            if (bVar2)
                            {
                                LogClass.DebugLogWarning($"Failed to run messaging for URL: {pWVar7.url} packet: {ppHVar9.API_Name} {pSVar4}", this);
                                this_00.ShowRetry(ppHVar9, true);
                                if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                                yield break;
                            }
                        }
                        bVar2 = this_00.DKBBPNEHDHE.Contains(ppHVar9);
                        if (bVar2)
                        {
                            this_00.DKBBPNEHDHE.Dequeue();
                        }
                        this_00.UnLockScreen();
                        if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                        ppHVar9 = null;
                        FDAHLKDMMGJ = null;
                        break;
                }
                bVar2 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar2 = false;
            }
            if (bVar2)
            {
                yield return HNDLHAEMIJF; continue;
            }
            else
            {
                yield break;
            }
        }

    }

    public void LockScreen()
    {
        bool bVar1;
        UIManager pUVar2;
        BaseSubUI x;
        ObscuredInt OVar3;

        pUVar2 = UIManager.Instance;
        x = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Indicator);
        bVar1 = x == null;
        if (bVar1)
        {
            pUVar2 = UIManager.Instance;
            pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Indicator);
        }
        OVar3 = this._NKEIEJOBOIB_k__BackingField;
        OVar3++;
        this._NKEIEJOBOIB_k__BackingField = OVar3;
        return;
    }

    public byte[] MakePostData(HttpData HHHAAPFAKPI)
    {
        bool bVar1;
        int LNENGBAHBKI;
        UPCrashReport this_00;
        object pOVar2;
        object IBCMBJBAJOD;
        string pSVar3;
        Encoding pEVar4;
        Array src;
        byte[] src_00;
        byte[] pBVar5;
        byte[] dst;
        Crypto this_01;
        int iStack_54;
        int iStack_48;
        int iStack_44;

        bVar1 = HHHAAPFAKPI.IsRetryPacket;
        if (bVar1)
        {
            LNENGBAHBKI = NetworkManager.SequenceKey;
            bVar1 = (LNENGBAHBKI) < (1);
            if (((0) < (LNENGBAHBKI)) && ((LNENGBAHBKI) < (this.DBFOLKNEPPM)))
            {
                this_00 = UPCrashReport.Instance;
                iStack_44 = this.DBFOLKNEPPM;
                pOVar2 = iStack_44.ToString();
                iStack_48 = LNENGBAHBKI;
                IBCMBJBAJOD = iStack_48.ToString();
                pSVar3 = UtilityClass.StrFormat("Something is wrong in NetworkManager MakePostData! [ before:{0}, cur:{1} ]", pOVar2, IBCMBJBAJOD);
                this_00.RequestCrashReport(pSVar3);
                bVar1 = false;
            }
        }
        else
        {
            LNENGBAHBKI = -(1);
            bVar1 = true;
        }
        HHHAAPFAKPI.SetHeaderValue<Int32>("seq", LNENGBAHBKI);
        if (!(bVar1))
        {
            this.DBFOLKNEPPM = LNENGBAHBKI;
        }
        pEVar4 = Encoding.UTF8;
        pSVar3 = HHHAAPFAKPI.ToJsonHeader();
        src = pEVar4.GetBytes(pSVar3);
        src_00 = BitConverter.GetBytes(src.Length);
        this_01 = this.EDGCFKEPJNP;
        pEVar4 = Encoding.UTF8;
        pSVar3 = HHHAAPFAKPI.ToJson();
        pBVar5 = pEVar4.GetBytes(pSVar3);
        pBVar5 = this_01.AES128Encrypt(pBVar5);
        dst = new byte[src.Length + src_00.Length + pBVar5.Length];
        Buffer.BlockCopy(src_00, 0, dst, 0, src_00.Length);
        Buffer.BlockCopy(src, 0, dst, src_00.Length, src.Length);
        Buffer.BlockCopy(pBVar5, 0, dst, src.Length + src_00.Length, pBVar5.Length);
        pSVar3 = HHHAAPFAKPI.API_Name;
        iStack_54 = LNENGBAHBKI;
        pOVar2 = iStack_54.ToString();
        pSVar3 = UtilityClass.StrFormat("api({0}), cur_seq({1})", pSVar3, pOVar2);
        UtilityClass.DeviceTestLogger("SendPacket", pSVar3);
        return dst;
    }

    public void ShowRetry(HttpData BMNGCPCMGPJ, bool AKBNGBFODPG)
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox pCVar3;
        string NIALLLEJJJA;
        string AACDGMKJPIM;
        string AHFAENKFOJE;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("http_resend");
        if ((!(bVar1)) && (AKBNGBFODPG))
        {
            bVar1 = BMNGCPCMGPJ.IsAbleResend();
            if (bVar1)
            {
                BMNGCPCMGPJ.OnResended();
                this.Stop_Messaging(false);
                this.Invoke("Run_Messaging", 0.1f);
                return;
            }
        }
        pCVar3 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0003");
        pTVar2 = TableManager.Instance;
        AACDGMKJPIM = pTVar2.GetDescription("common_msg0018");
        pTVar2 = TableManager.Instance;
        AHFAENKFOJE = pTVar2.GetDescription("common0003");
        pCVar3 = pCVar3.ShowYesNo_1(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, "common0011", "common0012", MessageBoxAction_Retry);
        pCVar3.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
        this.Stop_Messaging(true);
        return;
    }

    public void MessageBoxAction_Retry(UI_MessageBox.Action HPKAGJKGDMC)
    {
        UPSceneManager this_00;

        if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
        {
            this.Run_Messaging();
            return;
        }
        this_00 = UPSceneManager.Instance;
        this_00.GameStart(true);
        return;
    }


    public void ErrorAction(ErrorActionType OMFLOJFMKNO, int GGENKBKPLEH, HttpData KKAOONEPGPD, string jsonData = "")
    {
        bool bVar4;
        object pOVar5;
        object IBCMBJBAJOD;
        string pSVar6;
        RealTimePvPManager this_00;
        CommonMessageBox pCVar8;
        TableManager pTVar9;
        string pSVar10;
        WorldBossAttackManager pWVar11;
        string ppSVar12;
        string pSVar14;
        int local_68;
        ErrorActionType local_64;

        pSVar14 = String.Empty;
        local_64 = OMFLOJFMKNO;
        pOVar5 = local_64.ToString();
        local_68 = GGENKBKPLEH;
        IBCMBJBAJOD = local_68.ToString();
        pSVar6 = UtilityClass.StrFormat("ErrorAction type:{0}, errorCode:{1}", pOVar5, IBCMBJBAJOD);
        UtilityClass.DeviceTestLogger(pSVar6, "");
        if ((GGENKBKPLEH) < (0))
        {
            pTVar9 = TableManager.Instance;
            pSVar14 = pTVar9.GetDescription("invalid_network_0001");
            pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
            pCVar8 = CommonMessageBox.Instance;
            pTVar9 = TableManager.Instance;
            pSVar6 = pTVar9.GetDescription("common0003");
            pSVar10 = "";
            pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
            pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
            return;
        }
        if ((OMFLOJFMKNO) == (NetworkManager.ErrorActionType.Quit))
        {
            if ((GGENKBKPLEH) != (0x834))
            {
                return;
            }
            pCVar8 = CommonMessageBox.Instance;
            pTVar9 = TableManager.Instance;
            pSVar14 = pTVar9.GetDescription("server_msg0045");
            pTVar9 = TableManager.Instance;
            pSVar6 = pTVar9.GetDescription("common0003");
            pSVar10 = "";
            pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) => Application.Quit());
            pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
            return;
        }
        if ((OMFLOJFMKNO) != (NetworkManager.ErrorActionType.Custom))
        {
            if ((OMFLOJFMKNO) != (NetworkManager.ErrorActionType.ReStart))
            {
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            }
            this.Stop_Messaging(true);
            local_64 = (ErrorActionType) GGENKBKPLEH;
            pOVar5 = (int) local_64;
            bVar4 = Enum.IsDefined(typeof(ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART), pOVar5);
            if (((GGENKBKPLEH) == (0x3f0)) && (bVar4))
            {
                this.EDGCFKEPJNP.Init();
                this_00 = RealTimePvPManager.Instance;
                this_00.Reset();
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0010");
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("common_msg0004");
                pTVar9 = TableManager.Instance;
                pSVar10 = pTVar9.GetDescription("common0003");
                pCVar8.ShowOk(pSVar14, pSVar6, pSVar10, (PIMCCONDLBI) =>
                {
                    UPSceneManager.Instance.GameStart(true);
                });
                return;
            }
            if ((GGENKBKPLEH) < (2000))
            {
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("common_msg0017");
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) =>
                    {
                        if (PIMCCONDLBI != UI_MessageBox.Action.OKorNO)
                        {
                            return;
                        }

                        UPSceneManager.Instance.IsReboot = true;
                        UPSceneManager.Instance.GameStart(true);
                    });
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            }
            local_64 = (ErrorActionType) GGENKBKPLEH;
            pOVar5 = (int)local_64;
            bVar4 = Enum.IsDefined(typeof(ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART), pOVar5);
            if (!(bVar4))
            {
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) =>
                    {
                        if (PIMCCONDLBI != UI_MessageBox.Action.OKorNO)
                        {
                            return;
                        }

                        UPSceneManager.Instance.IsReboot = true;
                        UPSceneManager.Instance.GameStart(true);
                    });
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            }
            switch ((ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART) GGENKBKPLEH)
            {
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.MULTI_LOGIN:
                    bVar4 = EditorGameOption.IsReplayMode;
                    if (bVar4)
                    {
                        return;
                    }
                    pSVar14 = EditorGameOption.ReplayRealTimePvpMatchKey;
                    bVar4 = string.IsNullOrEmpty(pSVar14);
                    if (!(bVar4))
                    {
                        pSVar14 = EditorGameOption.ReplayRealTimePvpUserID;
                        bVar4 = string.IsNullOrEmpty(pSVar14);
                        if (!(bVar4))
                        {
                            return;
                        }
                    }
                    bVar4 = HiveV4Info.IsGuestUser;
                    if (!(bVar4))
                    {
                        AuthV4.signOut((NOOCCCJJMLB) =>
                        {
                            HiveV4Info.IsShowIDPList = true;
                            HiveV4Info.IsBlockCreateGuestUser = true;
                        });
                    }
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("server_msg0009");
                    GGENKBKPLEH = 0x7d1;
                    break;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.LOW_PATCH_VERSION:
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("common_msg0002");
                    GGENKBKPLEH = 0x7d2;
                    break;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.CHECK_SERVER_BLOCK:
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("server_msg0030");
                    GGENKBKPLEH = 0x7d3;
                    break;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.MIN_BATTLE_TIME:
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("battle0020");
                    GGENKBKPLEH = 0x7d4;
                    break;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.MANY_PACKET_SENT:
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("invalid_network_0001");
                    GGENKBKPLEH = 0x7d5;
                    break;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.APPGUARD_STATUS_FAILED:
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.FUNCTION_VERSION_ERROR:
                    bVar4 = string.IsNullOrEmpty(pSVar14);
                    if (!(bVar4))
                    {
                        pCVar8 = CommonMessageBox.Instance;
                        pTVar9 = TableManager.Instance;
                        pSVar6 = pTVar9.GetDescription("common0003");
                        pSVar10 = "";
                        pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) =>
                        {
                            if (PIMCCONDLBI != UI_MessageBox.Action.OKorNO)
                            {
                                return;
                            }

                            UPSceneManager.Instance.IsReboot = true;
                            UPSceneManager.Instance.GameStart(true);
                        });
                        pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                    }
                    return;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.SERVER_IS_CLOSED:
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("server_msg0043");
                    GGENKBKPLEH = 0x7d8;
                    break;
                case ESERVER_ERROR_CUSTOM_MESSAGE_AND_RESTART.DIFFERENT_APP_VERSION:
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("server_msg0044");
                    GGENKBKPLEH = 0x7d9;
                    break;
                default:
                    if ((GGENKBKPLEH) == (0x834))
                    {
                        pTVar9 = TableManager.Instance;
                        pSVar14 = pTVar9.GetDescription("common_msg0002");
                        pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, 0x834);
                        pCVar8 = CommonMessageBox.Instance;
                        pTVar9 = TableManager.Instance;
                        pSVar6 = pTVar9.GetDescription("common0003");
                        pSVar10 = "";
                        pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) =>
                        {
                            UPSceneManager.Instance.IsReboot = true;
                            UPSceneManager.Instance.GameStart(true);
                        });
                        pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                    }
                    bVar4 = string.IsNullOrEmpty(pSVar14);
                    if (!(bVar4))
                    {
                        pCVar8 = CommonMessageBox.Instance;
                        pTVar9 = TableManager.Instance;
                        pSVar6 = pTVar9.GetDescription("common0003");
                        pSVar10 = "";
                        pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) =>
                        {
                            if (PIMCCONDLBI != UI_MessageBox.Action.OKorNO)
                            {
                                return;
                            }

                            UPSceneManager.Instance.IsReboot = true;
                            UPSceneManager.Instance.GameStart(true);
                        });
                        pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                    }
                    return;
            }
            pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
            bVar4 = string.IsNullOrEmpty(pSVar14);
            if (!(bVar4))
            {
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("common0003");
                pSVar10 = "";
                pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (PIMCCONDLBI) =>
                {
                    if (PIMCCONDLBI != UI_MessageBox.Action.OKorNO)
                    {
                        return;
                    }

                    UPSceneManager.Instance.IsReboot = true;
                    UPSceneManager.Instance.GameStart(true);
                });
                pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
            }
            return;
        }
        if ((GGENKBKPLEH) == (100))
        {
            pTVar9 = TableManager.Instance;
            pSVar14 = pTVar9.GetDescription("server_msg0040");
            GGENKBKPLEH = 100;
            pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
            bVar4 = string.IsNullOrEmpty(pSVar14);
            if (!(bVar4))
            {
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("common0003");
                pSVar10 = "";
                pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
            }
            return;
        }
        if ((GGENKBKPLEH - 300) >= 0 && (GGENKBKPLEH - 300) < (500))
        {
            pTVar9 = TableManager.Instance;
            ppSVar12 = "invalid_condition_0001";
            pSVar14 = pTVar9.GetDescription(ppSVar12);
            pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
            bVar4 = string.IsNullOrEmpty(pSVar14);
            if (!(bVar4))
            {
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("common0003");
                pSVar10 = "";
                pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
            }
            return;
        }
        local_64 = (ErrorActionType) GGENKBKPLEH;
        pOVar5 = (int) local_64;
        bVar4 = Enum.IsDefined(typeof(ESERVER_ERROR_CUSTOM_MESSAGE), pOVar5);
        pSVar6 = "";
        if (!(bVar4))
        {
            bVar4 = Application.isEditor;
            if (bVar4)
            {
                ppSVar12 = "Unknown Error({0})";
            }
            else
            {
                ppSVar12 = "Unknown Error";
            }
            pSVar14 = ppSVar12;
            pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
            bVar4 = string.IsNullOrEmpty(pSVar14);
            if (!(bVar4))
            {
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("common0003");
                pSVar10 = "";
                pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
            }
            return;
        }
        switch ((ESERVER_ERROR_CUSTOM_MESSAGE) GGENKBKPLEH)
        {
            case ESERVER_ERROR_CUSTOM_MESSAGE.SERVER_CUSTOM_MESSAGE_AND_RESTART:
                var messageJson = Json.Deserialize(jsonData) as Dictionary<string, object>;
                var bodyJson = messageJson["result"] as Dictionary<string, object>;
                pCVar8 = CommonMessageBox.Instance;
                pCVar8 = pCVar8.ShowOk("Server Error", bodyJson["custom_message"] as string, pSVar6, (PIMCCONDLBI) =>
                {
                    if (PIMCCONDLBI != UI_MessageBox.Action.OKorNO)
                    {
                        return;
                    }

                    UPSceneManager.Instance.IsReboot = true;
                    UPSceneManager.Instance.GameStart(true);
                });
                pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.SERVER_CUSTOM_MESSAGE:
                messageJson = Json.Deserialize(jsonData) as Dictionary<string, object>;
                bodyJson = messageJson["result"] as Dictionary<string, object>;
                pCVar8 = CommonMessageBox.Instance;
                pCVar8 = pCVar8.ShowOk("Server Error", bodyJson["custom_message"] as string, pSVar6, null);
                pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_create_17");
                GGENKBKPLEH = 0x321;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_NOT_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_search_06");
                GGENKBKPLEH = 0x322;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.NICKNAME_ALREADY_EXISTS:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("common_msg0021");
                GGENKBKPLEH = 0x323;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_COUNT_IS_MAX_TARGET:
                pSVar14 = KKAOONEPGPD.API_Name;
                bVar4 = pSVar14.Equals("FriendRequestAccept");
                if (bVar4)
                {
                    pSVar6 = ((HttpData_FriendRequestAccept) KKAOONEPGPD).GetNicknameForErrorMsg();
                }
                else
                {
                    pSVar14 = KKAOONEPGPD.API_Name;
                    bVar4 = pSVar14.Equals("FriendRequestSend");
                    if (bVar4)
                    {
                        pSVar6 = ((HttpData_FriendRequestSend) KKAOONEPGPD).GetNicknameForErrorMsg();
                    }
                }
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_invite_error_03");
                pSVar14 = UtilityClass.StrFormat(pSVar14, pSVar6);
                GGENKBKPLEH = 0x324;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_RECEIVE_COUNT_MAX:
                pSVar14 = KKAOONEPGPD.API_Name;
                bVar4 = pSVar14.Equals("FriendRequestAccept");
                if (bVar4)
                {
                    pSVar6 = ((HttpData_FriendRequestAccept)KKAOONEPGPD).GetNicknameForErrorMsg();
                }
                else
                {
                    pSVar14 = KKAOONEPGPD.API_Name;
                    bVar4 = pSVar14.Equals("FriendRequestSend");
                    if (bVar4)
                    {
                        pSVar6 = ((HttpData_FriendRequestSend)KKAOONEPGPD).GetNicknameForErrorMsg();
                    }
                }
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_invite_error_04");
                pSVar14 = UtilityClass.StrFormat(pSVar14, pSVar6);
                GGENKBKPLEH = 0x325;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_REQUEST_JOIN_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_info_08");
                GGENKBKPLEH = 0x326;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_MEMBER_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_request_04");
                GGENKBKPLEH = 0x327;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_ALREADY_EXIST_RECEIVE:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_request_already_exist_receive");
                GGENKBKPLEH = 0x328;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_USER_DATA_NOT_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_invite_03");
                GGENKBKPLEH = 0x329;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_COUNT_IS_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_count_is_max");
                GGENKBKPLEH = 0x32a;
                break;
            default:
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_WITHDRAW_FAIL:
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_NOT_SAME:
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("common_msg0020");
                pSVar6 = "";
                pSVar10 = pSVar6;
                pCVar8.ShowOk(pSVar14, pSVar6, pSVar10, (JPJMAICOPIE) =>
                {
                    NetworkManager this_00;
                    HttpData_GetGuildUser BMNGCPCMGPJ;

                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(0);
                    this_00.SendPacket<HttpData_GetGuildUser>(BMNGCPCMGPJ, (CABEIFEDMFA) =>
                    {
                        bool bVar2;
                        UserInfo this_00;
                        UIManager pUVar3;
                        UI_Community this_01;

                        this_00 = UserInfo.Instance;
                        this_00.SetGuildInfo(CABEIFEDMFA);
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
                        bVar2 = this_01 != null;
                        if (!(bVar2))
                        {
                            return;
                        }
                        pUVar3 = UIManager.Instance;
                        if ((pUVar3) != (null))
                        {
                            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Guild_Master_Popup);
                            if ((this_01) != (null))
                            {
                                this_01.SetGuildToggle();
                                return;
                            }
                        }
                    }, true);
                    return;
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.COMMENT_WRITE_NOT_ANYONE:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("collection_txt_0009");
                pSVar14 = UtilityClass.StrFormat(pSVar14, "");
                GGENKBKPLEH = 0x32e;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.COMMENT_NOT_MATCH:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("collection_txt_0011");
                GGENKBKPLEH = 0x32f;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIENDSHIP_ALREADY_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friendship_already_exist");
                GGENKBKPLEH = 0x330;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_ALREADY_EXIST_SEND:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_request_already_exist_send");
                GGENKBKPLEH = 0x331;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REAL_TIME_PVP_MY_CHARACTER_LACK:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("arena_0075");
                GGENKBKPLEH = 0x332;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REAL_TIME_PVP_ENEMY_CHARACTER_LACK:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("arena_0088");
                GGENKBKPLEH = 0x333;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_NOT_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_request_not_exist");
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, 0x334);
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = "";
                pSVar10 = pSVar6;
                pCVar8.ShowOk(pSVar14, pSVar6, pSVar10, (JPJMAICOPIE) =>
                {
                    UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Community);
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIENDSHIP_NOT_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friendship_not_exist");
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, 0x335);
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, (HAIGDEJKPGC) =>
                    {
                        bool bVar2;
                        UIManager this_00;
                        UI_Ready this_01;
                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                        {
                            return;
                        }
                        this_00 = UIManager.Instance;
                        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
                        bVar2 = this_01 != null;
                        if (!(bVar2))
                        {
                            return;
                        }
                        this_01.ReFriendRepresentativeList();
                        return;
                    });
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIENDSHIP_POINT_CAN_NOT_SEND_TIME:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_present_01");
                GGENKBKPLEH = 0x336;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIENDSHIP_POINT_IS_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("letter_present_max_01");
                GGENKBKPLEH = 0x337;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REQUEST_SEND_COUNT_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_invite_error_02");
                GGENKBKPLEH = 0x338;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_ADD_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_invite_error_01");
                GGENKBKPLEH = 0x339;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_DELETE_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("friend_delete_02");
                GGENKBKPLEH = 0x33a;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_CHARACTER_NOT_AVAILABLE:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("battleready0007");
                GGENKBKPLEH = 0x33b;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.DUNGEON_ENTER_LIMIT_COUNT_REMAIN:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0021");
                GGENKBKPLEH = 0x33c;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.DUNGEON_ENTER_PURCHASE_COUNT_LACK:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0022");
                GGENKBKPLEH = 0x33d;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.NICKNAME_IS_TOO_SHORT:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0023");
                GGENKBKPLEH = 0x33e;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.NICKNAME_IS_OVER_LONG:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0024");
                GGENKBKPLEH = 0x33f;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.NICKNAME_CONTAINS_INVALID_WORDS:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0025");
                GGENKBKPLEH = 0x340;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_NAME_IS_TOO_SHORT:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0026");
                GGENKBKPLEH = 0x341;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_NAME_IS_OVER_LONG:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0027");
                GGENKBKPLEH = 0x342;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_NAME_CONTAINS_INVALID_WORDS:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0028");
                GGENKBKPLEH = 0x343;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.COMMENT_ALREADY_LIKE:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("collection_txt_0012");
                GGENKBKPLEH = 0x348;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.COMMENT_NOT_EXIST:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("collection_txt_0015");
                GGENKBKPLEH = 0x34b;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.USER_RESET_ERROR_GUILD_MEMBER:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("game_option_074");
                GGENKBKPLEH = 0x34d;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_ATTENDANCE_ALREADY_CHECK:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_attendance_10");
                GGENKBKPLEH = 0x34e;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_ATTENDANCE_NO_REAWARD:
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_ATTENDANCE_ALREADY_REWARD:
                pTVar9 = TableManager.Instance;
                ppSVar12 = "training_mission_0004";
                pSVar14 = pTVar9.GetDescription(ppSVar12);
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.DUNGEON_CONTINUE_COUNT_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0035");
                GGENKBKPLEH = 0x353;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.CHARACTER_SLOT_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("common_msg0013");
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = String.Empty;
                pCVar8.ShowYesNo(pSVar14, pSVar6, pSVar6, (HAIGDEJKPGC) =>
                {
                    ActionPack HOEKIKJFBFP;
                    bool bVar2;
                    SceneType UVar3;
                    UPSceneManager this_00;
                    UIManager pUVar4;
                    UI_Mailbox this_01;
                    UserInfo this_02;
                    FriendRepresentativeObj GStack_260;
                    FriendRepresentativeObj auStack_148;

                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        this_00 = UPSceneManager.Instance;
                        UVar3 = this_00.CurrentSceneType;
                        if ((UVar3) == (UPSceneManager.SceneType.Lobby))
                        {
                            pUVar4 = UIManager.Instance;
                            if ((pUVar4) != (null))
                            {
                                pUVar4.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                return;
                            }
                        }
                        this_02 = UserInfo.Instance;
                        auStack_148 = new();
                        GStack_260 = auStack_148;
                        this_02.mFriendRepObj = GStack_260;
                        HOEKIKJFBFP = new();
                        HOEKIKJFBFP.mType = Goto.Type.Char;
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    else
                    {
                        pUVar4 = UIManager.Instance;
                        bVar2 = pUVar4.IsExistSubUI(UIManager.eSUB_UI.UI_Mailbox);
                        if (bVar2)
                        {
                            pUVar4 = UIManager.Instance;
                            this_01 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Mailbox) as UI_Mailbox;
                            this_01.SetBlock(false);
                            return;
                        }
                    }
                    return;
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.EQUIPMENT_SLOT_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("common_msg0014");
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = String.Empty;
                pCVar8.ShowYesNo(pSVar14, pSVar6, pSVar6, (HAIGDEJKPGC) =>
                {
                    ActionPack HOEKIKJFBFP;
                    bool bVar1;
                    SceneType UVar2;
                    UPSceneManager this_00;
                    TableManager pTVar3;
                    UIManager this_01;
                    UserInfo this_02;
                    FriendRepresentativeObj GStack_260;
                    FriendRepresentativeObj uStack_148;

                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = UPSceneManager.Instance;
                    UVar2 = this_00.CurrentSceneType;
                    if ((UVar2) == (UPSceneManager.SceneType.Lobby))
                    {
                        pTVar3 = TableManager.Instance;
                        bVar1 = pTVar3.IsBlockedFunctionControl("135_7_3");
                        if (bVar1)
                        {
                            this_01 = UIManager.Instance;
                            if ((this_01) != (null))
                            {
                                this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                return;
                            }
                        }
                    }
                    else
                    {
                        this_02 = UserInfo.Instance;
                        uStack_148 = new();
                        GStack_260 = uStack_148;
                        this_02.mFriendRepObj = GStack_260;
                        pTVar3 = TableManager.Instance;
                        bVar1 = pTVar3.IsBlockedFunctionControl("135_7_3");
                        if (bVar1)
                        {
                            HOEKIKJFBFP = new();
                            HOEKIKJFBFP.mType = Goto.Type.Char;
                            HOEKIKJFBFP.mValue1 = 0;
                            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            return;
                        }
                    }
                    HOEKIKJFBFP = new();
                    HOEKIKJFBFP.mType = Goto.Type.Char;
                    HOEKIKJFBFP.mValue1 = 2;
                    UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    return;
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.RELIC_SLOT_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("common_msg0049");
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = String.Empty;
                pCVar8.ShowYesNo(pSVar14, pSVar6, pSVar6, (HAIGDEJKPGC) =>
                {
                    ActionPack HOEKIKJFBFP;
                    bool bVar1;
                    SceneType UVar2;
                    UPSceneManager this_00;
                    TableManager pTVar3;
                    UIManager this_01;
                    UserInfo this_02;
                    FriendRepresentativeObj GStack_260;
                    FriendRepresentativeObj uStack_148;

                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = UPSceneManager.Instance;
                    UVar2 = this_00.CurrentSceneType;
                    if ((UVar2) == (UPSceneManager.SceneType.Lobby))
                    {
                        pTVar3 = TableManager.Instance;
                        bVar1 = pTVar3.IsBlockedFunctionControl("135_7_3");
                        if (bVar1)
                        {
                            this_01 = UIManager.Instance;
                            if ((this_01) != (null))
                            {
                                this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                return;
                            }
                        }
                    }
                    else
                    {
                        this_02 = UserInfo.Instance;
                        uStack_148 = new();
                        GStack_260 = uStack_148;
                        this_02.mFriendRepObj = GStack_260;
                        pTVar3 = TableManager.Instance;
                        bVar1 = pTVar3.IsBlockedFunctionControl("135_7_3");
                        if (bVar1)
                        {
                            HOEKIKJFBFP = new();
                            HOEKIKJFBFP.mType = Goto.Type.Char;
                            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            return;
                        }
                    }
                    HOEKIKJFBFP = new();
                    HOEKIKJFBFP.mType = Goto.Type.Char;
                    HOEKIKJFBFP.mValue1 = 2;
                    HOEKIKJFBFP.mValue2 = 1;
                    UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    return;
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REAL_TIME_PVP_MY_VERSION_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("arena_102");
                GGENKBKPLEH = 0x357;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.FRIEND_REAL_TIME_PVP_FRIEND_VERSION_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("arena_103");
                GGENKBKPLEH = 0x358;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_BATTLE_ENTRY_USER_REENTRANCE:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_default_46");
                GGENKBKPLEH = 0x359;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_BATTLE_ENTRY_USER_INVALID_DEPORT:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_default_39");
                GGENKBKPLEH = 0x35a;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_BATTLE_ENTRY_USER_INVALID_WITHDRAW:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_default_38");
                GGENKBKPLEH = 0x35b;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_USER_ALREADY_REQUEST_CANCEL:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_request_05");
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, 0x35c);
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = "";
                pSVar10 = pSVar6;
                pCVar8.ShowOk(pSVar14, pSVar6, pSVar10, (JPJMAICOPIE) =>
                {
                    NetworkManager this_00;
                    HttpData_GetGuildUser BMNGCPCMGPJ;

                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(0);
                    this_00.SendPacket<HttpData_GetGuildUser>(BMNGCPCMGPJ, (CABEIFEDMFA) =>
                    {
                        bool bVar2;
                        UserInfo this_00;
                        UIManager pUVar3;
                        UI_Community this_01;

                        this_00 = UserInfo.Instance;
                        this_00.SetGuildInfo(CABEIFEDMFA);
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
                        bVar2 = this_01 != null;
                        if (!(bVar2))
                        {
                            return;
                        }
                        pUVar3 = UIManager.Instance;
                        if ((pUVar3) != (null))
                        {
                            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Guild_Master_Popup);
                            if ((this_01) != (null))
                            {
                                this_01.SetGuildToggle();
                                return;
                            }
                        }
                    }, true);
                    return;
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_MASTER_ALREADY_WITHDRAW:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_member_27");
                GGENKBKPLEH = 0x35d;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.COSTUME_SLOT_MAX:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guardianmanage_0612");
                GGENKBKPLEH = 0x35f;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_JOIN_TYPE_CHANGE:
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("guild_info_07_3");
                pSVar10 = "";
                pCVar8.ShowOk(pSVar6, pSVar10, pSVar10, (IHDIMAPMCNH) =>
                {
                    UIManager pUVar1;
                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.OKorNO))
                    {
                        return;
                    }
                    pUVar1 = UIManager.Instance;
                    pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Guild_Info_Popup);
                    pUVar1 = UIManager.Instance;
                    pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Guild_Popup_Research);
                    return;
                });
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.LEVEL_UP_PACKAGE_TOO_LOW_LEVEL:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("training_mission_0009");
                pSVar14 = UtilityClass.StrFormat(pSVar14, "");
                GGENKBKPLEH = 0x361;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WORLD_BOSS_ATTACK_SEASON_TIME_OVER_ERROR:
                pWVar11 = WorldBossAttackManager.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("worldboss_attack_0018");
                bVar4 = pWVar11.PacketErrorCheckInGame(pSVar6);
                if (!(bVar4))
                {
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("worldboss_attack_0018");
                    GGENKBKPLEH = 0x362;
                    break;
                }
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WORLD_BOSS_ATTACK_SEASON_ERROR:
                pWVar11 = WorldBossAttackManager.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("worldboss_attack_0018_1");
                bVar4 = pWVar11.PacketErrorCheckInGame(pSVar6);
                if (!(bVar4))
                {
                    pTVar9 = TableManager.Instance;
                    pSVar14 = pTVar9.GetDescription("worldboss_attack_0018_1");
                    GGENKBKPLEH = 0x363;
                    break;
                }
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WORLD_BOSS_ATTACK_DECK_BAN_ERROR:
                pWVar11 = WorldBossAttackManager.Instance;
                pSVar14 = pWVar11.GetSeasonBanText();
                GGENKBKPLEH = 0x364;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WORLD_BOSS_ATTACK_DECK_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("worldboss_attack_0015");
                GGENKBKPLEH = 0x365;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.GUILD_JOIN_TYPE_CHANGE_DIRECTLY:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_default_107");
                GGENKBKPLEH = 0x367;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WEEK_DUNGEON_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("dungeon_popup_txt_30");
                pSVar14 = UtilityClass.StrFormat(pSVar14, "");
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, 0x370);
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = "";
                pSVar10 = pSVar6;
                pCVar8.ShowOk(pSVar14, pSVar6, pSVar10, (JPJMAICOPIE) =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    BaseSubUI x;
                    pUVar3 = UIManager.Instance;
                    x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    pUVar3 = UIManager.Instance;
                    if ((pUVar3) != (null))
                    {
                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                        return;
                    }
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WORLDBOSS_END_SEASON:
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("worldboss047");
                pSVar10 = "";
                pCVar8.ShowOk(pSVar6, pSVar10, pSVar10, (IHDIMAPMCNH) =>
                {
                    ActionPack HOEKIKJFBFP;
                    GameInfo this_00;
                    StageStr GStack_128;
                    if ((IHDIMAPMCNH) == (UI_MessageBox.Action.OKorNO))
                    {
                        this_00 = GameInfo.Instance;
                        GStack_128 = this_00.CurrentStage;
                        HOEKIKJFBFP = new();
                        HOEKIKJFBFP.mType = Goto.Type.StageNotReady;
                        HOEKIKJFBFP.mValue1 = GStack_128.mID;
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NEXT_STAGE);
                    }
                    return;
                });
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.WORLDBOSS_CLOSED:
                pCVar8 = CommonMessageBox.Instance;
                pTVar9 = TableManager.Instance;
                pSVar6 = pTVar9.GetDescription("arena_0030");
                pSVar10 = "";
                pCVar8.ShowOk(pSVar6, pSVar10, pSVar10, null);
                bVar4 = string.IsNullOrEmpty(pSVar14);
                if (!(bVar4))
                {
                    pCVar8 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar6 = pTVar9.GetDescription("common0003");
                    pSVar10 = "";
                    pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
                    pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
                }
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.BATTLE_OUT_OF_DATE:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("guild_default_41");
                pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, 0x37d);
                pCVar8 = CommonMessageBox.Instance;
                pSVar6 = String.Empty;
                pTVar9 = TableManager.Instance;
                pSVar10 = pTVar9.GetDescription("common0003");
                pCVar8.ShowOk(pSVar14, pSVar6, pSVar10, (PIMCCONDLBI) =>
                {
                    int JCGIFMJPGPO;
                    GuildWarManager pAVar1;
                    HttpData_GuildBattleMain this_00;

                    pAVar1 = GuildWarManager.Instance;
                    JCGIFMJPGPO = (int) pAVar1.mNetworkCurrentStep;
                    this_00 = new(JCGIFMJPGPO, 1000);
                    this.SendPacket<HttpData_GuildBattleMain>(this_00, (KPKFOPLHEJN) =>
                    {
                        GuildWarManager.eSCREEN_TYPE CDHGFNIGNBG;
                        GuildWarManager pGVar1;
                        GuildWarManager this_00;

                        pGVar1 = GuildWarManager.Instance;
                        pGVar1.ParseGuildBattleMain(KPKFOPLHEJN);
                        pGVar1 = GuildWarManager.Instance;
                        this_00 = GuildWarManager.Instance;
                        CDHGFNIGNBG = this_00.GetCurrentStepType();
                        pGVar1.ChangeScreen(CDHGFNIGNBG, false);
                        return;
                    }, true);
                    return;
                });
                return;
            case ESERVER_ERROR_CUSTOM_MESSAGE.IAP_COMMON_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("iap_failed_msg0001");
                GGENKBKPLEH = 900;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.IAP_RECEIPT_CONFIRM_TIMEOUT_ERROR:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0037");
                GGENKBKPLEH = 0x385;
                break;
            case ESERVER_ERROR_CUSTOM_MESSAGE.CLOSE_CONTENTS:
                pTVar9 = TableManager.Instance;
                pSVar14 = pTVar9.GetDescription("server_msg0029");
                GGENKBKPLEH = 999;
                break;
        }
        pSVar14 = UtilityClass.StrFormatErrorCode(pSVar14, GGENKBKPLEH);
        bVar4 = string.IsNullOrEmpty(pSVar14);
        if (!(bVar4))
        {
            pCVar8 = CommonMessageBox.Instance;
            pTVar9 = TableManager.Instance;
            pSVar6 = pTVar9.GetDescription("common0003");
            pSVar10 = "";
            pCVar8 = pCVar8.ShowOk(pSVar14, pSVar10, pSVar6, null);
            pCVar8.SetDepthOnce(CommonMessageBox.DepthDefine.Top);
        }
        return;
    }

    public void SetCryptoKeyIv(string LHMIFGOPIPP, string AOJPLDNMAGN)
    {
        this.EDGCFKEPJNP.SetKey(LHMIFGOPIPP);
        this.EDGCFKEPJNP.SetIv(AOJPLDNMAGN);
        return;
    }

    public bool CheckRunNetwork(bool IPDEGEOGDEJ)
    {
        bool bVar1;
        if ((this.ODCMLPPKNCD) != (null))
        {
            bVar1 = this.CheckNetworkState();
            return bVar1;
        }
        return false;
    }
}
