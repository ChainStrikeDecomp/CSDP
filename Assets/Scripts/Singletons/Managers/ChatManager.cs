using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System;
using UnityEngine;
using System.Collections;
using System.Linq;
using static GameDefine;
using System.Net;
using MiniJSON;
using static UPResourceManager;
using static TCPDefine;

public class ChatManager : MonoSingletonT<ChatManager>
{
    public const int PINGFAILED_RECONNECT_LIMIT = 3;
    public const int PINGSUCCESS_INITIALIZE_COUNT = 6;
    public const int CHAT_ACQUIRE_CHAR_GRADE = 5;
    public const int CHAT_EVOLUTION_CHAR_GRADE = 5;
    public const int CHAT_MAKE_ITEM_LEGEND = 4;
    public const int CHAT_ENCHANT_ITEM_GRADE = 15;
    public const int GET_USERINFO_COUNT_MAX = 100;
    public const int CHAT_OBJECT_MAX = 50;
    private int MGHNOINFHGE;
    private long JOGMCOHGNON;
    private int KCODIHEFHPB;
    private int BBPFGHKIIJK;
    private int KFKPBDBNEDG;
    private int AMGHMBMKLIA;
    private long BPBMBIBLEDL;
    private TCPDefine.ChatServerInfoStr NPKIENNJJDE;
    private float KNNPMEMLDMF;
    private BinaryReader GIKMGBFMIIM;
    private TCPChatClient CJDKBBEHMPP;
    private List<HistoryStr> DPILPBMGPOH;
    private NetworkReachability NBHJNBMGHPM;
    private Dictionary<long, int> JHFGBCJIJLL;
    private Action<List<TCPDefine.UserChatInfo>> IMKKGHMOJCE;
    private float JCLLMKIDJEM;
    private IEnumerator DCLAGNHPHIF;
    private IEnumerator LOACONEHGNL;
    public TCPDefine.CHAT_TYPE mChatTabType;
    private Action NCKKHMBCJEL;
    private float BFJOOHINOCO;
    private List<TCPDefine.UserChatInfo> IDJCGAOCLPF;
    private bool CKBHIJHKPOO;
    private List<long> MPBPFHKHCHO;
    private List<long> FGGGFONMJLO;
    private List<GameObject> BFLMAANJMBN;
    private WaitForSeconds KCOEGDNPFJE;
    private WWW LKJPCJAMNKC;
    private Dictionary<long, List<MessageInfo>> GPEJMJEMAJF;
    private Dictionary<long, WhisperTimeStamp> AJPMPBHBDLC;
    private Dictionary<long, bool> EKGPKBJOIPC;
    private List<GuildMessageInfo> GNKDBDPNBGH;
    private IEnumerator EJIAAAMNIEO;
    private Queue<ICommonChatWebPacket> ELFMMBCFMGH;
    private Action MLGGBJFANOP;
    private float IAPGLLJEPLF;
    private string KEPBIBAPLMB;
    private float LABBEOJFELA;
    private bool _KKAMMBONPBI_k__BackingField;
    private WaitForSecondsRealtime OGHGGILHAJN;

    public struct HistoryStr
    {
        public TCPDefine.CHAT_TYPE type;
        public TCPDefine.CHAT_ACQUIRE_TYPE acquireType;
        public string nickname;
        public string label1;
        public string label2;
        public string itemName;
        public string charName;
        public int objectGrade;
        public bool isObjectAwaken;
        public GameDefine.ELEGEND_CHAR_TYPE legendType;
        public Action objectAction;
        public long userID;
        public long whisperID;
        public GameDefine.CharacterObj charObj;
        public GameDefine.EquipmentObj equipObj;
        public long guildUID;
        public GameDefine.GuildInfoObj guildInfoObj;
        public int guildWarDay;
        public long guildWarOpponentUserID;
        public string guildWarOpponentUserNickname;
    }

    public struct MessageInfo
    {
        public long type;
        public long timestamp;
        public string chat_msg;
    }

    public struct GuildMessageInfo
    {
        public string chat_date;
        public string chat_msg;
    }

    public struct WhisperTimeStamp
    {
        public long message_count;
        public long read_timestamp;
        public long last_timestamp;
        public long del_timestamp;
    }

    public bool IsAlived
    {
        get
        {
            if (CJDKBBEHMPP != null)
            {
                if (CJDKBBEHMPP.IsConnected)
                {
                    return _KKAMMBONPBI_k__BackingField;
                }
            }
            return false;
        }
    }

    public void CloseMainUI()
    {
        bool bVar2;
        UIManager this_00;
        UI_Community_Chat this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_01 != null;
        if (!(bVar2))
        {
            return;
        }
        this_01.Stop_AllCoroutines();
        this_01.Close();
        return;
    }

    public void Awake()
    {
        GameObject target;
        WaitForSecondsRealtime this_00;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        this_00 = new(300.0f);
        this.OGHGGILHAJN = this_00;
        this.StartCoroutine("GMSNoticeCheckCoroutine");
        return;
    }

    public new void OnDestroy()
    {
        bool bVar1;
        BinaryReader pBVar2;
        TCPChatClient x;

        this._KKAMMBONPBI_k__BackingField = false;
        x = this.CJDKBBEHMPP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.CJDKBBEHMPP.DisConnect();
            this.CJDKBBEHMPP = null;
        }
        pBVar2 = this.GIKMGBFMIIM;
        if ((pBVar2) != (null))
        {
            pBVar2.Close();
            this.GIKMGBFMIIM = null;
        }
        if ((this.DCLAGNHPHIF) != (null))
        {
            this.StopCoroutine(this.DCLAGNHPHIF);
            this.DCLAGNHPHIF = null;
        }
        if ((this.EJIAAAMNIEO) != (null))
        {
            this.ELFMMBCFMGH.Clear();
            this.StopCoroutine(this.EJIAAAMNIEO);
            this.EJIAAAMNIEO = null;
        }
        return;
    }

    public void Update()
    {
        UIManager this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        float fVar1;

        if ((this.IMKKGHMOJCE) != (null))
        {
            fVar1 = Time.realtimeSinceStartup;
            if ((10.0) < ((fVar1) - (this.JCLLMKIDJEM)))
            {
                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                NIALLLEJJJA = this_02.GetDescription("common_msg0019");
                this_01.ShowOk(NIALLLEJJJA, "", "", null);
                this.IMKKGHMOJCE = null;
            }
        }
        return;
    }

    internal void OpenMainUI()
    {
        throw new NotImplementedException();
    }

    internal void ClearHistory()
    {
        this.DPILPBMGPOH.Clear();
        return;
    }

    public void Init()
    {
        UIManager this_00;
        UserInfo pUVar1;
        NetworkManager this_01;
        HttpData_GetChatServerInfo this_02;
        UserInfoObj local_1d0;
        UserInfoObj auStack_108;

        this.BFLMAANJMBN.Clear();
        this_00 = UIManager.Instance;
        this_00.SubscribeWhisperBadgeInMainUI();
        if (((this.NPKIENNJJDE.mResult) == (100)) || ((this.NPKIENNJJDE.mWaitSeconds) < (1)))
        {
            this.Clear();
            pUVar1 = UserInfo.Instance;
            local_1d0 = pUVar1.UserInfoObj;
            auStack_108 = local_1d0;

            if (auStack_108.mChannel != null)
            {
                pUVar1 = UserInfo.Instance;
                local_1d0 = pUVar1.UserInfoObj;
                if ((0) < (local_1d0.mUserId))
                {
                    this_01 = NetworkManager.Instance;
                    pUVar1 = UserInfo.Instance;
                    local_1d0 = pUVar1.UserInfoObj;
                    this_02 = new(local_1d0.mUserId);
                    this_01.SendPacket<HttpData_GetChatServerInfo>(this_02, (OLPFONMJOEE) =>
                    {
                        int iVar1;
                        int iVar2;
                        int iVar3;
                        bool bVar4;
                        IEnumerator routine;
                        UserInfo pUVar5;
                        Transform this_00;
                        TCPChatClient pTVar6;
                        GameObject this_01;
                        MemoryStream this_02;
                        BinaryReader this_03;
                        string this_05;
                        string BGJPPJGAGKJ;
                        ChatServerInfoStr auStack_190;
                        ChatServerInfoStr TStack_c0;
                        ChatServerInfoStr uStack80 = new();

                        auStack_190 = new();
                        Inlined.FUN_01968820(ref auStack_190, uStack80, OLPFONMJOEE);
                        this.NPKIENNJJDE = auStack_190;
                        if ((((this.NPKIENNJJDE.mResult) == (100)) || ((this.NPKIENNJJDE.mWaitSeconds) < (1))) || ((this.LOACONEHGNL) == (null)))
                        {
                            pUVar5 = UserInfo.Instance;
                            var auStack_190_guild = pUVar5.mGuildUserInfo;
                            iVar3 = this.NPKIENNJJDE.mResult;
                            this.AMGHMBMKLIA = (int)auStack_190_guild.mGuildUID;
                            if ((iVar3) == (100))
                            {
                                this_00 = this.transform;
                                pTVar6 = this_00.GetComponent<TCPChatClient>();
                                this.CJDKBBEHMPP = pTVar6;
                                bVar4 = pTVar6 == null;
                                if (bVar4)
                                {
                                    this_01 = this.gameObject;
                                    pTVar6 = this_01.AddComponent<TCPChatClient>();
                                    this.CJDKBBEHMPP = pTVar6;
                                    pTVar6.mOnConnectedAction = null;
                                    this.CJDKBBEHMPP.mOnReceiveEventHandler = null;
                                }
                                pTVar6 = this.CJDKBBEHMPP;
                                bVar4 = pTVar6 != null;
                                if (bVar4)
                                {
                                    auStack_190 = this.NPKIENNJJDE;
                                    TStack_c0 = auStack_190;
                                    bVar4 = this.CJDKBBEHMPP.Initialize(TStack_c0);
                                    if (bVar4)
                                    {
                                        this_02 = new();
                                        this_03 = new(this_02);
                                        iVar1 = this.NPKIENNJJDE.mGameServerID;
                                        iVar2 = this.NPKIENNJJDE.mLoginKey;
                                        this.GIKMGBFMIIM = this_03;
                                        this.MGHNOINFHGE = 1;
                                        this.KCODIHEFHPB = iVar1;
                                        this.BBPFGHKIIJK = iVar2;
                                        pUVar5 = UserInfo.Instance;
                                        var auStack_190_user = pUVar5.UserInfoObj;
                                        pTVar6 = this.CJDKBBEHMPP;
                                        this.JOGMCOHGNON = auStack_190_user.mUserId;
                                        if ((pTVar6) != (null))
                                        {
                                            pTVar6.mOnConnectedAction = (Action) Delegate.Combine(pTVar6.mOnConnectedAction, (Action) OnConnected);
                                            pTVar6 = this.CJDKBBEHMPP;
                                            if ((pTVar6) != (null))
                                            {
                                                pTVar6.mOnReceiveEventHandler = (Action<byte[]>)Delegate.Combine(pTVar6.mOnReceiveEventHandler, (Action<byte[]>)OnEventHandler_Receive);
                                                if ((this.CJDKBBEHMPP) != (null))
                                                {
                                                    this.CJDKBBEHMPP.Connect();
                                                    return;
                                                }
                                            }
                                        }
                                    }
                                }
                                BGJPPJGAGKJ = "TCPChatClient is not initialized?";
                            }
                            else
                            {
                                this_05 = UtilityClass.StrFormat("Error when connecting to chat server! Code : {0}", iVar3.ToString());
                                BGJPPJGAGKJ = this_05;
                            }
                            DebugLog(BGJPPJGAGKJ);
                        }
                        else
                        {
                            routine = this.ChatServerReconnection();
                            this.LOACONEHGNL = routine;
                            this.StartCoroutine(routine);
                        }
                        return;
                    }, false);
                }
            }
        }
        else
        {
            LogClass.DebugLog("ChatManager Init result was not successful", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        return;
    }

    public void OnEventHandler_Receive(byte[] HHHAAPFAKPI)
    {
        throw new NotImplementedException();
    }

    public IEnumerator ChatServerReconnection()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        ChatManager this_01;
        int iVar1;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.LOACONEHGNL = null;
                this_01.NPKIENNJJDE.mWaitSeconds = 0;
                this_01.ReConnect(true);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01) != (null))
                {
                    iVar1 = this_01.NPKIENNJJDE.mWaitSeconds;
                    this_00 = new(iVar1);
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void OnConnected()
    {
        int LIAENGNIAKF;
        int MJFNDOOFDLO;
        int GOHJHOGGJHF;
        int EPDMKHIJJIG;
        ELANGUAGE_TYPE LFANJNNBBJA;
        UserInfo this_00;
        long FDGPNENJPBH;
        UserInfoObj GStack_1e0;
        UserInfoObj GStack_118;

        GStack_118 = new();
        GOHJHOGGJHF = this.MGHNOINFHGE;
        FDGPNENJPBH = this.JOGMCOHGNON;
        LIAENGNIAKF = this.KCODIHEFHPB;
        MJFNDOOFDLO = this.BBPFGHKIIJK;
        EPDMKHIJJIG = this.KFKPBDBNEDG;
        this_00 = UserInfo.Instance;
        GStack_1e0 = this_00.UserInfoObj;
        GStack_118 = GStack_1e0;
        LFANJNNBBJA = GStack_118.GetLanguage();
        this.SendLogin(GOHJHOGGJHF, FDGPNENJPBH, LIAENGNIAKF, MJFNDOOFDLO, EPDMKHIJJIG, (int)LFANJNNBBJA, this.AMGHMBMKLIA);
        return;
    }

    public void SendLogin(int GOHJHOGGJHF, long FDGPNENJPBH, int LIAENGNIAKF, int MJFNDOOFDLO, int EPDMKHIJJIG, int LFANJNNBBJA, int AJCAHKJMNJA)
    {
        int FFKGAOKGKID;
        int FFKGAOKGKID_00;
        int FFKGAOKGKID_01;
        int FFKGAOKGKID_02;
        int FFKGAOKGKID_03;
        int FFKGAOKGKID_04;
        long FFKGAOKGKID_05;

        FFKGAOKGKID = IPAddress.HostToNetworkOrder(GOHJHOGGJHF);
        FFKGAOKGKID_05 = IPAddress.HostToNetworkOrder(FDGPNENJPBH);
        FFKGAOKGKID_00 = IPAddress.HostToNetworkOrder(LIAENGNIAKF);
        FFKGAOKGKID_01 = IPAddress.HostToNetworkOrder(MJFNDOOFDLO);
        FFKGAOKGKID_02 = IPAddress.HostToNetworkOrder(EPDMKHIJJIG);
        FFKGAOKGKID_03 = IPAddress.HostToNetworkOrder(LFANJNNBBJA);
        FFKGAOKGKID_04 = IPAddress.HostToNetworkOrder(AJCAHKJMNJA);
        this.CJDKBBEHMPP.BeginPack(TCPDefine.PACKET_ID.LOGIN_V2_REQ);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_05);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_01);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_02);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_03);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_04);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public void DebugLog(string BGJPPJGAGKJ)
    {
        LogClass.DebugLogWarning(BGJPPJGAGKJ, null);
        return;
    }

    public void Clear()
    {
        bool bVar1;
        BinaryReader pBVar2;
        TCPChatClient x;

        this._KKAMMBONPBI_k__BackingField = false;
        x = this.CJDKBBEHMPP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.CJDKBBEHMPP.DisConnect();
            this.CJDKBBEHMPP = null;
        }
        pBVar2 = this.GIKMGBFMIIM;
        if ((pBVar2) != (null))
        {
            pBVar2.Close();
            this.GIKMGBFMIIM = null;
        }
        if ((this.DCLAGNHPHIF) != (null))
        {
            this.StopCoroutine(this.DCLAGNHPHIF);
            this.DCLAGNHPHIF = null;
        }
        if ((this.EJIAAAMNIEO) != (null))
        {
            this.ELFMMBCFMGH.Clear();
            this.StopCoroutine(this.EJIAAAMNIEO);
            this.EJIAAAMNIEO = null;
        }
        return;
    }

    public ChatManager()
    {
        List<HistoryStr> this_00;
        Dictionary<long, int> this_01;
        List<TCPDefine.UserChatInfo> this_02;
        List<long> pLVar1;

        this_00 = new();
        this.DPILPBMGPOH = this_00;
        this_01 = new();
        this.JHFGBCJIJLL = this_01;
        this.mChatTabType = TCPDefine.CHAT_TYPE.NORMAL;
        this_02 = new();
        this.IDJCGAOCLPF = this_02;
        pLVar1 = new();
        this.MPBPFHKHCHO = pLVar1;
        pLVar1 = new();
        this.FGGGFONMJLO = pLVar1;

        // FUN_0175d008
        BFLMAANJMBN = new();
        KCOEGDNPFJE = new(1.0f);
        GPEJMJEMAJF = new();
        AJPMPBHBDLC = new();
        EKGPKBJOIPC = new();
        GNKDBDPNBGH = new();
        ELFMMBCFMGH = new();
        KEPBIBAPLMB = string.Empty;
        return;
    }

    public void LeaveGuildChatChannel()
    {
        this.SendChangeGuild(0);
        return;
    }

    public void SendChangeGuild(int AJCAHKJMNJA)
    {
        bool bVar1;
        int iVar2;
        long FFKGAOKGKID;
        long FFKGAOKGKID_00;
        TCPChatClient x;

        x = this.CJDKBBEHMPP;
        bVar1 = x == null;
        if ((bVar1) || !IsAlived)
        {
            this.NCKKHMBCJEL = () => SendChangeGuild(AJCAHKJMNJA);
            this.ReConnect(true);
            return;
        }
        this.AMGHMBMKLIA = AJCAHKJMNJA;
        iVar2 = AJCAHKJMNJA;
        iVar2 = IPAddress.HostToNetworkOrder(iVar2);
        FFKGAOKGKID = IPAddress.HostToNetworkOrder(this.JOGMCOHGNON);
        FFKGAOKGKID_00 = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        this.CJDKBBEHMPP.BeginPack(TCPDefine.PACKET_ID.GUILD_NUM_CHANGE_REQ);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.PackInt32(iVar2);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public void ReConnect(bool NMPELCKAGDH)
    {
        if ((this.DCLAGNHPHIF) != (null))
        {
            this.StopCoroutine(this.DCLAGNHPHIF);
            this.DCLAGNHPHIF = null;
        }
        if ((this.EJIAAAMNIEO) != (null))
        {
            this.StopCoroutine(this.EJIAAAMNIEO);
            this.EJIAAAMNIEO = null;
        }
        this.Init();
        return;
    }

    public void SendPacket()
    {
        bool bVar1;
        TCPChatClient x;

        x = this.CJDKBBEHMPP;
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.CJDKBBEHMPP.IsConnected;
            if (bVar1)
            {
                this.CJDKBBEHMPP.SendPacket();
                return;
            }
        }
        LogClass.DebugLog("ChatManager :: SendPacket (mTcpClient is null!)", LogClass.EDEBUG_CATEGORY.DEBUG_TCP, 0, null);
        MakeDisconnectAlarm();
        this.ReConnect(true);
        return;
    }

    internal void EnterGuildChatChannel()
    {
        throw new NotImplementedException();
    }

    public void MakeDisconnectAlarm()
    {
        bool bVar2;
        UIManager this_00;
        UI_Community_Chat this_01;
        TableManager this_02;
        string NNAHIDHNOAG;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            bVar2 = this_01.IsActive();
            if (bVar2)
            {
                this_02 = TableManager.Instance;
                NNAHIDHNOAG = this_02.GetDescription("chat_sys_002");
                this_01.AddAlarmChat(NNAHIDHNOAG);
            }
        }
        return;
    }

    public void AddAlarmToHistory(string EAIBJKNEMJL)
    {
        Dictionary<string, object> this_00;
        UserInfo this_01;
        string JBMDFANLJNF;
        int local_1e0;
        int local_1dc;
        UserInfoObj GStack_1d8;
        int local_10c;
        UserInfoObj auStack_108;

        auStack_108 = new();
        this_00 = new();
        local_10c = 0x82;
        this_00["chat_type"] = local_10c;
        this_00["message"] = EAIBJKNEMJL;
        this_01 = UserInfo.Instance;
        GStack_1d8 = this_01.UserInfoObj;
        auStack_108 = GStack_1d8;
        local_1dc = Inlined.UserInfoObj_GetLanguageCode(auStack_108);
        this_00["lang_code"] = local_1dc;
        this_00["nickname"] = String.Empty;
        local_1e0 = 0;
        this_00["userId"] = local_1e0;
        JBMDFANLJNF = Json.Serialize(this_00);
        this.AddHistory(JBMDFANLJNF, TCPDefine.CHAT_TYPE.NORMAL);
        return;
    }

    public bool AddHistory(string JBMDFANLJNF, TCPDefine.CHAT_TYPE MIKGDGFOFFE)
    {
        bool bVar2;
        Dictionary<string, object> this_00;

        this_00 = Json.Deserialize(JBMDFANLJNF) as Dictionary<string, object>;
        if ((this_00) != (null))
        {
            bVar2 = this_00.ContainsKey("message");
            if (bVar2)
            {
                bVar2 = this.AddHistoryStr(this_00, MIKGDGFOFFE);
                return bVar2;
            }
        }
        return false;
    }

    private bool AddHistoryStr(Dictionary<string, object> HHHAAPFAKPI, TCPDefine.CHAT_TYPE MIKGDGFOFFE)
    {
        throw new NotImplementedException();
    }

    public void SubscribeWhisper(GameObject DFHNONAEDNG)
    {
        bool bVar1;
        bVar1 = this.BFLMAANJMBN.Contains(DFHNONAEDNG);
        if (bVar1)
        {
            return;
        }
        this.BFLMAANJMBN.Add(DFHNONAEDNG);
        return;
    }

    public void UnSubscribeWhisper(GameObject DFHNONAEDNG)
    {
        bool bVar1;
        bVar1 = this.BFLMAANJMBN.Contains(DFHNONAEDNG);
        if (!(bVar1))
        {
            return;
        }
        this.BFLMAANJMBN.Remove(DFHNONAEDNG);
        return;
    }

    public IEnumerator GMSNoticeCheckCoroutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        long iVar1;
        GameInfo pPVar2;
        GameInfo pGVar3;
        WaitForSecondsRealtime pWVar4;
        ChatManager pCVar5;

        while (true)
        {
            pCVar5 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                iVar1 = ServerTimeInfo.TempGetUnixTimeStamp();
                pPVar2 = GameInfo.Instance;
                if ((0) < pPVar2.mGMSChatFixObj.mEndtime)
                {
                    pPVar2 = GameInfo.Instance;
                    if ((pPVar2.mGMSChatFixObj.mEndtime) < (iVar1))
                    {
                        pGVar3 = GameInfo.Instance;
                        pGVar3.RemoveGMSNotice_ChatFix();
                    }
                }
                pPVar2 = GameInfo.Instance;
                if ((0) < (pPVar2.mGMSDisplayFixObj.mEndtime))
                {
                    pPVar2 = GameInfo.Instance;
                    if ((pPVar2.mGMSDisplayFixObj.mEndtime) < (iVar1))
                    {
                        pGVar3 = GameInfo.Instance;
                        pGVar3.RemoveGMSNotice_DisplayFix();
                    }
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
            }
            if ((pCVar5) != (null))
            {
                pWVar4 = pCVar5.OGHGGILHAJN;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public bool IsActive()
    {
        bool bVar2;
        UIManager this_00;
        BaseSubUI x;
        GameObject this_01;

        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = x != null;
        if (!(bVar2))
        {
            return false;
        }
        this_01 = x.gameObject;
        if ((this_01) != (null))
        {
            bVar2 = this_01.activeSelf;
            return bVar2;
        }
        return false;
    }

    public void SendFriendShipRealtimePvp(TCPRealTimePVPDefine.EFRIEND_SHIP_REALTIME_PVP_TYPE BKEGFIFDIOL, GameDefine.FRIENDLY_PVP_TYPE OMFLOJFMKNO)
    {
        Dictionary<string, object> this_00;
        UserInfo pUVar2;
        RealTimePvPManager pRVar3;
        string ANHFBLBMMPK;
        GameDefine.FriendShipBattleInfo GVar4;
        long local_2d0;
        UserInfoObj GStack_2c8;
        long local_200;
        UserInfoObj local_1f8;
        GameDefine.FRIENDLY_PVP_TYPE local_130;
        TCPRealTimePVPDefine.EFRIEND_SHIP_REALTIME_PVP_TYPE local_68;

        this_00 = new();
        this_00["chat_type"] = 10;
        local_68 = BKEGFIFDIOL;
        this_00["SendFriendShipRealtimePvp"] = local_68;
        pUVar2 = UserInfo.Instance;
        var local_130_1 = pUVar2.UserInfoObj;
        this_00["nickname"] = local_130_1.mGameNickName;
        pUVar2 = UserInfo.Instance;
        local_1f8 = pUVar2.UserInfoObj;
        local_200 = local_1f8.mUserId;
        this_00["userId"] = local_200;
        pUVar2 = UserInfo.Instance;
        GStack_2c8 = pUVar2.UserInfoObj;
        this_00["user_global_Id"] = GStack_2c8.mUserGlobalId;
        pRVar3 = RealTimePvPManager.Instance;
        GVar4 = pRVar3.FriendShipBattleInfo;
        local_2d0 = GVar4.mUserID;
        this_00["battle_user_id"] = local_2d0;
        pRVar3 = RealTimePvPManager.Instance;
        GVar4 = pRVar3.FriendShipBattleInfo;
        this_00["battle_user_global_id"] = GVar4.mUserGlobalID;
        if ((BKEGFIFDIOL) < TCPRealTimePVPDefine.EFRIEND_SHIP_REALTIME_PVP_TYPE.BATTLE_RESPONSE_OK)
        {
            local_130 = OMFLOJFMKNO;
            this_00["friendly_pvp_type"] = local_130;
        }
        ANHFBLBMMPK = Json.Serialize(this_00);
        pRVar3 = RealTimePvPManager.Instance;
        GVar4 = pRVar3.FriendShipBattleInfo;
        this.SendFriendPvpRequest(ANHFBLBMMPK, GVar4.mUserID);
        return;
    }

    private void SendFriendPvpRequest(string aNHFBLBMMPK, long mUserID)
    {
        throw new NotImplementedException();
    }
}