using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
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
            LocalPlayerData.SetData_3(LocalPlayerData.Type.GAME_SERVER, (int)value);
        }
    }

    public bool IsValidGameServer
    {
        get
        {
            bool bVar1;
            ServerType NVar2;
            NVar2 = EditorGameOption.ServerType;
            if (NVar2 == NetworkManager.ServerType.SERVICE || NVar2 == NetworkManager.ServerType.STAGING || NVar2 == NetworkManager.ServerType.QA)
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
        Action<Dictionary<string, object>> pDVar7;
        object FJIFEIABLFE;
        string ppSVar10;
        float fVar11;
        Queue<HttpData>.Enumerator local_88;
        int local_87;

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
                    pDVar7 = Delegate.Combine(BMNGCPCMGPJ.OnReceiveDataEvent, DEIHIEHAEBC) as Action<Dictionary<string, object>>;
                    BMNGCPCMGPJ.OnReceiveDataEvent = pDVar7;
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
                    local_87 = this.DKBBPNEHDHE.Count;
                    FJIFEIABLFE = local_87.ToString();
                    pSVar4 = UtilityClass.StrFormat("Send Data [{2}.{0}] : {1}", pSVar4, pSVar6, FJIFEIABLFE);
                    LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                }
                return true;
            }
            local_88 = this.DKBBPNEHDHE.GetEnumerator();
            do
            {
                uVar5 = local_88.MoveNext();
                if (uVar5)
                {
                    fVar11 = Time.realtimeSinceStartup;
                    if ((0.1f) <= ((fVar11) - (this.IAPGLLJEPLF)))
                    {
                        if ((DEIHIEHAEBC) != (null))
                        {
                            pDVar7 = Delegate.Combine(BMNGCPCMGPJ.OnReceiveDataEvent, DEIHIEHAEBC) as Action<Dictionary<string, object>>;
                            BMNGCPCMGPJ.OnReceiveDataEvent = pDVar7;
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
                            local_87 = this.DKBBPNEHDHE.Count;
                            FJIFEIABLFE = local_87.ToString();
                            pSVar4 = UtilityClass.StrFormat("Send Data [{2}.{0}] : {1}", pSVar4, pSVar6, FJIFEIABLFE);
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
                            pDVar7 = Delegate.Combine(BMNGCPCMGPJ.OnReceiveDataEvent, DEIHIEHAEBC) as Action<Dictionary<string, object>>;
                            BMNGCPCMGPJ.OnReceiveDataEvent = pDVar7;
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
                            local_87 = this.DKBBPNEHDHE.Count;
                            FJIFEIABLFE = local_87.ToString();
                            pSVar4 = UtilityClass.StrFormat("Send Data [{2}.{0}] : {1}", pSVar4, pSVar6, FJIFEIABLFE);
                            LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                        }
                        return true;
                    }
                    pSVar4 = BMNGCPCMGPJ.API_Name;
                    ppSVar10 = "Took too long to send packet ({0})";
                    pSVar4 = UtilityClass.StrFormat(ppSVar10, pSVar4);
                    UtilityClass.DeviceTestLogger(pSVar4, "");
                    return false;
                }
                this_00 = local_88.Current;
                pSVar4 = this_00.API_Name;
                pSVar6 = BMNGCPCMGPJ.API_Name;
                iVar3 = pSVar4.CompareTo(pSVar6);
            } while ((iVar3) != (0));
            pSVar4 = BMNGCPCMGPJ.API_Name;
            ppSVar10 = "Failed to send packet ({0})";
            pSVar4 = UtilityClass.StrFormat(ppSVar10, pSVar4);
        }
        UtilityClass.DeviceTestLogger(pSVar4, "");
        return false;
    }


    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public NetworkManager()
    {
        this.EGNJEEOLBCG = "https://test-projects.com2us.net/Game/gateway.php";
        this.JPJMBJFDEML = "https://testqa-projects.com2us.net/Game/gateway.php";
        this.PHCLANJGKDK = "https://testqa2-projects.com2us.net/Game/gateway.php";
        this.BBDGBIEDJKL = "https://staging-chainstrike-gb.qpyou.cn/Game/gateway.php";
        this.PLCDBMKHBGD = "https://staging-chainstrike-sea.qpyou.cn/Game/gateway.php";
        this.JELHPEOFPAP = "https://staging-chainstrike-jp.qpyou.cn/Game/gateway.php";
        this.AJCDMIIPNCI = "https://staging-chainstrike-kr.qpyou.cn/Game/gateway.php";
        this.PJBMPLGGEKM = "https://staging-chainstrike-eu.qpyou.cn/Game/gateway.php";
        this.BPHENKLGELD = "https://staging-chainstrike-cn.qpyou.cn/Game/gateway.php";
        this.MAOBHPJMAFL = "https://chainstrike-gb.qpyou.cn/Game/gateway.php";
        this.NFGMKEAPDIH = "https://chainstrike-sea.qpyou.cn/Game/gateway.php";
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
}
