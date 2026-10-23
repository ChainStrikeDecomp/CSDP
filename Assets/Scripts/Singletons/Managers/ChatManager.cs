using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using static GameDefine;
using static hive.ResultAPI;
using static TCPDefine;
using static UPResourceManager;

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
    private string BBPFGHKIIJK;
    private int KFKPBDBNEDG;
    private int AMGHMBMKLIA;
    private long BPBMBIBLEDL;
    private TCPDefine.ChatServerInfoStr NPKIENNJJDE;
    private float KNNPMEMLDMF;
    private BinaryReader GIKMGBFMIIM;
    private TCPChatClient CJDKBBEHMPP;
    public List<HistoryStr> DPILPBMGPOH;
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

    public void OpenMainUI()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_ChatBar this_00;
        UI_Community_Chat this_01;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_00 != null;
        if (bVar2)
        {
            this_00.SetHide();
        }
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_01 == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        }
        this_01.Init();
        return;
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
                        Inlined.FUN_01968820(ref auStack_190, ref uStack80, OLPFONMJOEE);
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
                                        this.GIKMGBFMIIM = this_03;
                                        this.MGHNOINFHGE = 1;
                                        this.KCODIHEFHPB = iVar1;
                                        this.BBPFGHKIIJK = this.NPKIENNJJDE.mLoginKey;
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
        ushort iVar1;
        PACKET_ID iVar2;
        BinaryReader pBVar3;
        Stream plVar4;
        Stream plVar5;
        Stream plVar6;
        TCPDefine.Pack_Message TVar4;
        TCPDefine.Pack_Value HOEKIKJFBFP;
        float fVar6;
        TCPDefine.Pack_User_Info_List HHHAAPFAKPI_00;
        TCPDefine.Pack_Message_Whisper TStack_e0;
        TCPDefine.Pack_V2_Login TStack_a0;

        if ((HHHAAPFAKPI) == (null))
        {
            return;
        }
        pBVar3 = this.GIKMGBFMIIM;
        if ((pBVar3) == (null))
        {
            return;
        }
        plVar4 = pBVar3.BaseStream;
        plVar4.Seek(0, 0);
        pBVar3 = this.GIKMGBFMIIM;
        plVar5 = pBVar3.BaseStream;
        plVar5.Write(HHHAAPFAKPI, 0, HHHAAPFAKPI.Length);
        pBVar3 = this.GIKMGBFMIIM;
        plVar6 = pBVar3.BaseStream;
        if ((plVar6) != (null))
        {
            plVar6.Seek(0, 0);
            pBVar3 = this.GIKMGBFMIIM;
            iVar1 = pBVar3.ReadUInt16();
            iVar2 = (PACKET_ID)IPAddress.NetworkToHostOrder((short)iVar1);
            if ((iVar2) < PACKET_ID.LOGIN_V2_REQ)
            {
                if ((iVar2) == PACKET_ID.ERROR)
                {
                    var iVar2_00 = Inlined.FUN_01968f58(this.GIKMGBFMIIM);
                    this.RecvError(iVar2_00);
                    return;
                }
                switch (iVar2)
                {
                    case PACKET_ID.PING_RES:
                        Inlined.FUN_01968f58(this.GIKMGBFMIIM);
                        fVar6 = Time.time;
                        this.BFJOOHINOCO = fVar6;
                        break;
                    case PACKET_ID.GROUP_CHANGE_RES:
                        HOEKIKJFBFP = Inlined.FUN_019692d0(this.GIKMGBFMIIM);
                        this.RecvChangeGroup(HOEKIKJFBFP);
                        break;
                    case PACKET_ID.USER_CHAT_NOTIFY:
                    case PACKET_ID.SERVER_CHAT_NOTIFY:
                        TVar4 = Inlined.FUN_01968c08(this.GIKMGBFMIIM);
                        this.RecvChatMessage(TVar4);
                        break;
                    default:
                        if ((iVar2) != (PACKET_ID.USER_CHAT_USER_LIST_RES))
                        {
                            return;
                        }
                        Inlined.FUN_01968f58(this.GIKMGBFMIIM);
                        break;
                    case PACKET_ID.USER_CHAT_RES:
                        Inlined.FUN_01968f58(this.GIKMGBFMIIM);
                        break;
                }
                return;
            }
            if ((iVar2) == PACKET_ID.LOGIN_V2_RES)
            {
                TStack_a0 = Inlined.FUN_019691b8(this.GIKMGBFMIIM);
                this.RecvLogin(TStack_a0);
                return;
            }
            switch (iVar2)
            {
                case PACKET_ID.GUILD_NUM_CHANGE_RES:
                    Inlined.FUN_019692d0(this.GIKMGBFMIIM);
                    return;
                case PACKET_ID.USER_GUILD_CHAT_RES:
                    Inlined.FUN_01968f58(this.GIKMGBFMIIM);
                    return;
                case PACKET_ID.USER_GUILD_CHAT_NOTIFY:
                    TVar4 = Inlined.FUN_01968c08(this.GIKMGBFMIIM);
                    this.RecvGuildChatMessage(TVar4);
                    return;
                case PACKET_ID.USER_INFO_LIST_RES:
                    HHHAAPFAKPI_00 = Inlined.FUN_0196900c(this.GIKMGBFMIIM);
                    this.RecvUserInfoList(HHHAAPFAKPI_00);
                    return;
                default:
                    if ((iVar2) == (PACKET_ID.USER_WHISPER_NOTIFY))
                    {
                        TStack_e0 = Inlined.FUN_01968d7c(this.GIKMGBFMIIM);
                        this.RecvWhisperChatMessage(TStack_e0);
                        return;
                    }
                    return;
            }
        }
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
        string MJFNDOOFDLO;
        int GOHJHOGGJHF;
        int EPDMKHIJJIG;
        ELANGUAGE_TYPE LFANJNNBBJA;
        UserInfo this_00;
        long FDGPNENJPBH;
        UserInfoObj GStack_1e0;
        UserInfoObj GStack_118;

        GStack_118 = new();
        GOHJHOGGJHF = this.MGHNOINFHGE; // channel?
        FDGPNENJPBH = this.JOGMCOHGNON; // user ID
        LIAENGNIAKF = this.KCODIHEFHPB; // game ID
        MJFNDOOFDLO = this.BBPFGHKIIJK; // token 
        EPDMKHIJJIG = this.KFKPBDBNEDG; // ?
        this_00 = UserInfo.Instance;
        GStack_1e0 = this_00.UserInfoObj;
        GStack_118 = GStack_1e0;
        LFANJNNBBJA = GStack_118.GetLanguage();
        this.SendLogin(GOHJHOGGJHF, FDGPNENJPBH, LIAENGNIAKF, MJFNDOOFDLO, EPDMKHIJJIG, (int)LFANJNNBBJA, this.AMGHMBMKLIA);
        return;
    }

    public void SendLogin(int GOHJHOGGJHF, long FDGPNENJPBH, int LIAENGNIAKF, string MJFNDOOFDLO, int EPDMKHIJJIG, int LFANJNNBBJA, int AJCAHKJMNJA)
    {
        int FFKGAOKGKID;
        int FFKGAOKGKID_00;
        int FFKGAOKGKID_02;
        int FFKGAOKGKID_03;
        int FFKGAOKGKID_04;
        long FFKGAOKGKID_05;

        FFKGAOKGKID = IPAddress.HostToNetworkOrder(GOHJHOGGJHF);
        FFKGAOKGKID_05 = IPAddress.HostToNetworkOrder(FDGPNENJPBH);
        FFKGAOKGKID_00 = IPAddress.HostToNetworkOrder(LIAENGNIAKF);
        FFKGAOKGKID_02 = IPAddress.HostToNetworkOrder(EPDMKHIJJIG);
        FFKGAOKGKID_03 = IPAddress.HostToNetworkOrder(LFANJNNBBJA);
        FFKGAOKGKID_04 = IPAddress.HostToNetworkOrder(AJCAHKJMNJA);
        this.CJDKBBEHMPP.BeginPack(TCPDefine.PACKET_ID.LOGIN_V2_REQ);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_05);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.PackUInt16(IPAddress.HostToNetworkOrder((short)MJFNDOOFDLO.Length));
        this.CJDKBBEHMPP.PackChars(MJFNDOOFDLO.ToCharArray());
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

    public void RecvChatMessage(Pack_Message HOEKIKJFBFP)
    {
        bool bVar2;
        ELANGUAGE_TYPE GVar3;
        ELANGUAGE_TYPE GVar4;
        int iVar5;
        Encoding pEVar6;
        string pSVar7;
        Dictionary<string, object> this_00;
        RealTimePvPManager this_01;
        UserInfo this_02;
        UIManager pUVar9;
        UI_Community_Chat this_04;
        UI_ChatBar this_05;
        GameInfo pGVar11;
        HistoryStr PGHADIBGBJC;
        List<HistoryStr> pLVar13;
        HistoryStr CStack_848;
        HistoryStr CStack_680;
        HistoryStr CStack_4b8;
        HistoryStr CStack_2f0;
        UserInfoObj GStack_128;

        pEVar6 = Encoding.UTF8;
        pSVar7 = pEVar6.GetString(HOEKIKJFBFP.mBuffer);
        this_00 = Json.Deserialize(pSVar7) as Dictionary<string, object>;
        bVar2 = this_00.ContainsKey("SendFriendShipRealtimePvp");
        if (bVar2)
        {
            this_01 = RealTimePvPManager.Instance;
            if ((this_01) != (null))
            {
                this_01.Receive_FriendShipBattle(this_00);
                return;
            }
        }
        bVar2 = this_00.ContainsKey("message");
        if ((bVar2) && this_00.ContainsKey("acquireType"))
        {
            bVar2 = this_00.ContainsKey("lang_code");
            if (bVar2)
            {
                var pOVar8 = this.SafeParse(this_00, "lang_code");
                GVar3 = (ELANGUAGE_TYPE)Convert.ToInt32(pOVar8);
                this_02 = UserInfo.Instance;
                GStack_128 = this_02.UserInfoObj;
                GVar4 = GStack_128.GetLanguage();
                if ((GVar3) == (GVar4))
                {
                    pOVar8 = this.SafeParse(this_00, "message");
                    var this_03 = Convert.ToString(pOVar8);
                    pOVar8 = this.SafeParse(this_00, "acquireType");
                    var iVar5_00 = (CHAT_ACQUIRE_TYPE) Convert.ToInt32(pOVar8);
                    if (iVar5_00 == CHAT_ACQUIRE_TYPE.NoticeChat || iVar5_00 == CHAT_ACQUIRE_TYPE.NoticeChatFix || iVar5_00 == CHAT_ACQUIRE_TYPE.NoticeDisplay)
                    {
                        bVar2 = string.IsNullOrEmpty(this_03);
                        if (bVar2)
                        {
                            return;
                        }
                        if (iVar5_00 == CHAT_ACQUIRE_TYPE.NoticeDisplay)
                        {
                            pGVar11 = GameInfo.Instance;
                            if ((pGVar11) != (null))
                            {
                                pGVar11.SetGMSNotice_DisplayFix(this_00);
                                return;
                            }
                        }
                        if (iVar5_00 != CHAT_ACQUIRE_TYPE.NoticeChatFix)
                        {
                            if ((iVar5_00) != CHAT_ACQUIRE_TYPE.NoticeChat)
                            {
                                return;
                            }
                            this.AddNoticeHistoryStr(this_00);
                            return;
                        }
                        pGVar11 = GameInfo.Instance;
                        if ((pGVar11) != (null))
                        {
                            pGVar11.SetGMSNotice_ChatFix(this_00);
                            return;
                        }
                    }
                }
            }
        }
        pEVar6 = Encoding.UTF8;
        pSVar7 = pEVar6.GetString(HOEKIKJFBFP.mBuffer);
        bVar2 = this.AddHistory(pSVar7, CHAT_TYPE.NORMAL);
        if (!(bVar2))
        {
            return;
        }
        pUVar9 = UIManager.Instance;
        this_04 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_04 != null;
        if (bVar2)
        {
            bVar2 = this_04.IsActive();
            if (bVar2)
            {
                pLVar13 = this.DPILPBMGPOH;
                iVar5 = pLVar13.Count;
                CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                if ((this_04) != (null))
                {
                    CStack_4b8 = CStack_2f0;
                    this_04.ParseMessege(CStack_4b8);
                    return;
                }
            }
        }
        pUVar9 = UIManager.Instance;
        this_05 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_05 != null;
        if ((bVar2) && ((this.mChatTabType) != CHAT_TYPE.GUILD))
        {
            pLVar13 = this.DPILPBMGPOH;
            iVar5 = pLVar13.Count;
            CStack_2f0 = pLVar13[(iVar5) + (-(1))];
            CStack_680 = CStack_2f0;
            PGHADIBGBJC = CStack_680;
        }
        else
        {
            bVar2 = this_05 != null;
            if (!(bVar2))
            {
                return;
            }
            if ((this.mChatTabType) != CHAT_TYPE.GUILD)
            {
                return;
            }
            pLVar13 = this.DPILPBMGPOH;
            iVar5 = pLVar13.Count;
            CStack_2f0 = pLVar13[(iVar5) + (-(1))];
            if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_DAY_START)
            {
                pLVar13 = this.DPILPBMGPOH;
                iVar5 = pLVar13.Count;
                CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_DAT_WIN)
                {
                    pLVar13 = this.DPILPBMGPOH;
                    iVar5 = pLVar13.Count;
                    CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                    if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_DAY_LOSE)
                    {
                        pLVar13 = this.DPILPBMGPOH;
                        iVar5 = pLVar13.Count;
                        CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                        if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_START)
                        {
                            pLVar13 = this.DPILPBMGPOH;
                            iVar5 = pLVar13.Count;
                            CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                            if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_WIN)
                            {
                                pLVar13 = this.DPILPBMGPOH;
                                iVar5 = pLVar13.Count;
                                CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                                if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_LOSE)
                                {
                                    pLVar13 = this.DPILPBMGPOH;
                                    iVar5 = pLVar13.Count;
                                    CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                                    if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_GUARDIAN_START)
                                    {
                                        pLVar13 = this.DPILPBMGPOH;
                                        iVar5 = pLVar13.Count;
                                        CStack_2f0 = pLVar13[(iVar5) + (-(1))];
                                        if ((CStack_2f0.type) != CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END)
                                        {
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            pLVar13 = this.DPILPBMGPOH;
            iVar5 = pLVar13.Count;
            CStack_2f0 = pLVar13[(iVar5) + (-(1))];
            CStack_848 = CStack_2f0;
            PGHADIBGBJC = CStack_848;
        }
        this_05.SetMessage(PGHADIBGBJC);
        return;
    }

    public void RecvChangeGroup(Pack_Value HOEKIKJFBFP)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Community_Chat this_00;
        TableManager pTVar5;
        string pSVar6;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        bVar2 = this_00 != null;
        if (bVar2)
        {
            bVar2 = this_00.IsActive();
            if (bVar2)
            {
                if ((HOEKIKJFBFP.result) == (1))
                {
                    this.KFKPBDBNEDG = HOEKIKJFBFP.value;
                    if ((this_00) != (null))
                    {
                        this_00.JoinChannel(HOEKIKJFBFP.value);
                        return;
                    }
                }
                this_00.JoinChannel(this.KFKPBDBNEDG);
                pTVar5 = TableManager.Instance;
                if ((pTVar5) != (null))
                {
                    pSVar6 = pTVar5.GetDescription("chat_error_0001");
                    if ((this_00) != (null))
                    {
                        this_00.AddAlarmChat(pSVar6);
                        return;
                    }
                }
            }
        }
        pTVar5 = TableManager.Instance;
        if ((pTVar5) != (null))
        {
            pSVar6 = pTVar5.GetDescription("chat_error_0001");
            this.AddAlarmToHistory(pSVar6);
            return;
        }
    }

    public void RecvUserInfoList(Pack_User_Info_List HHHAAPFAKPI)
    {
        UIManager this_00;

        var uStack_30 = HHHAAPFAKPI;
        var this_01 = this.IMKKGHMOJCE;
        if ((this_01) != (null))
        {
            var obj = Inlined.FUN_01968ffc(uStack_30);
            this_01.Invoke(obj);
            this.IMKKGHMOJCE = null;
        }
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        return;
    }

    public void RecvWhisperChatMessage(Pack_Message_Whisper HOEKIKJFBFP)
    {
        bool bVar2;
        int iVar3;
        Encoding pEVar4;
        string json;
        Dictionary<string, object> this_00;
        RealTimePvPManager this_01;
        object value;
        long NCBKBOGDOJO;
        UserInfo this_02;
        UIManager pUVar5;
        UI_Community_Chat this_03;
        UI_ChatBar this_04;
        List<HistoryStr> pLVar8;
        HistoryStr CStack_5a8;
        HistoryStr CStack_3e0;
        HistoryStr CStack_218;

        pEVar4 = Encoding.UTF8;
        json = pEVar4.GetString(HOEKIKJFBFP.mBuffer);
        this_00 = Json.Deserialize(json) as Dictionary<string, object>;
        bVar2 = this_00.ContainsKey("SendFriendShipRealtimePvp");
        if (bVar2)
        {
            this_01 = RealTimePvPManager.Instance;
            if ((this_01) != (null))
            {
                this_01.Receive_FriendShipBattle(this_00);
                return;
            }
        }
        bVar2 = this_00.ContainsKey("userId");
        if (!(bVar2))
        {
            return;
        }
        value = this_00["userId"];
        NCBKBOGDOJO = Convert.ToInt64(value);
        this_02 = UserInfo.Instance;
        bVar2 = this_02.IsChatBlockUser(NCBKBOGDOJO);
        if (bVar2)
        {
            return;
        }
        if ((json) != (null))
        {
            this.AddHistory(json, CHAT_TYPE.WHISPHER);
        }
        pUVar5 = UIManager.Instance;
        this_03 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_03 != null;
        if (bVar2)
        {
            pLVar8 = this.DPILPBMGPOH;
            iVar3 = pLVar8.Count;
            CStack_218 = pLVar8[(iVar3) + (-(1))];
            if ((this_03) != (null))
            {
                CStack_3e0 = CStack_218;
                this_03.ParseMessege(CStack_3e0);
                return;
            }
        }
        pUVar5 = UIManager.Instance;
        this_04 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_04 != null;
        if (bVar2)
        {
            pLVar8 = this.DPILPBMGPOH;
            iVar3 = pLVar8.Count;
            CStack_218 = pLVar8[(iVar3) + (-(1))];
            CStack_5a8 = CStack_218;
            this_04.SetMessage(CStack_5a8);
        }
        return;
    }

    public void RecvError(int ENOCHPMEMBI)
    {
        string this_00;
        string str1;
        UIManager this_01;
        string ppSVar1;
        CHAT_ID_ERROR iStack_24;

        iStack_24 = (CHAT_ID_ERROR)ENOCHPMEMBI;
        switch (iStack_24)
        {
            case CHAT_ID_ERROR.ERROR_SAME_USER_CONNECT:
                ppSVar1 = "Same user is already connected to chat.";
                break;
            case CHAT_ID_ERROR.ERROR_INVALID_USER:
                ppSVar1 = "User does not exist or has invalid access token.";
                break;
            case CHAT_ID_ERROR.ERROR_INVALID_SERVER_ID:
                ppSVar1 = "Server does not exist or rejected the chat action.";
                break;
            case CHAT_ID_ERROR.ERROR_MAX_USER:
                ppSVar1 = "Chat is full.";
                break;
            case CHAT_ID_ERROR.ERROR_MANY_CHAT_MSG:
                ppSVar1 = "Too many messages.";
                break;
            default:
                str1 = Inlined.FUN_024e61d4(ENOCHPMEMBI);
                this_00 = string.Concat("chatting error occurred : ", str1);
                ppSVar1 = this_00;
                break;
        }
        this.DebugLog(ppSVar1);
        this.MakeDisconnectAlarm();
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        this.ReConnect(true);
        return;
    }

    public void RecvGuildChatMessage(Pack_Message HOEKIKJFBFP)
    {
        bool bVar2;
        int iVar3;
        Encoding pEVar4;
        string JBMDFANLJNF;
        UIManager pUVar5;
        UI_Community_Chat this_00;
        UI_ChatBar this_01;
        List<HistoryStr> pLVar8;
        HistoryStr CStack_598;
        HistoryStr CStack_3d0;
        HistoryStr CStack_208;

        pEVar4 = Encoding.UTF8;
        JBMDFANLJNF = pEVar4.GetString(HOEKIKJFBFP.mBuffer);
        bVar2 = this.AddHistory(JBMDFANLJNF, CHAT_TYPE.GUILD);
        if (!(bVar2))
        {
            return;
        }
        pUVar5 = UIManager.Instance;
        this_00 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_00 != null;
        if (bVar2)
        {
            bVar2 = this_00.IsActive();
            if (bVar2)
            {
                pLVar8 = this.DPILPBMGPOH;
                iVar3 = pLVar8.Count;
                CStack_208 = pLVar8[(iVar3) + (-(1))];
                if ((this_00) != (null))
                {
                    CStack_3d0 = CStack_208;
                    this_00.ParseMessege(CStack_3d0);
                    return;
                }
            }
        }
        pUVar5 = UIManager.Instance;
        this_01 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            pLVar8 = this.DPILPBMGPOH;
            iVar3 = pLVar8.Count;
            CStack_208 = pLVar8[(iVar3) + (-(1))];
            CStack_598 = CStack_208;
            this_01.SetMessage(CStack_598);
        }
        return;
    }

    public void RecvLogin(Pack_V2_Login HOEKIKJFBFP)
    {
        bool bVar2;
        IEnumerator routine;
        UIManager pUVar3;
        UI_Community_Chat this_00;
        TableManager this_01;
        string BCLIJBDDECA;
        float fVar7;

        this._KKAMMBONPBI_k__BackingField = true;
        fVar7 = Time.time;
        this.KNNPMEMLDMF = fVar7;
        this.BPBMBIBLEDL = HOEKIKJFBFP.mUserSeq;
        this.AMGHMBMKLIA = HOEKIKJFBFP.mGuildIndex;
        this.KFKPBDBNEDG = HOEKIKJFBFP.mChannel;
        if ((this.DCLAGNHPHIF) != (null))
        {
            this.StopCoroutine(this.DCLAGNHPHIF);
            this.DCLAGNHPHIF = null;
        }
        routine = this.ConnectionCoroutine();
        this.DCLAGNHPHIF = routine;
        this.StartCoroutine(routine);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_00 != null;
        if (bVar2)
        {
            bVar2 = this_00.IsActive();
            if (bVar2)
            {
                this_00.JoinChannel(this.KFKPBDBNEDG);
                var pMVar5_00 = this.EverySecondsCoroutine();
                this.StartCoroutine(pMVar5_00);
                this.ReqGuildChatHistory();
                this.ReqWhisperTimeStamp();
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
                return;
            }
        }
        this_01 = TableManager.Instance;
        BCLIJBDDECA = this_01.GetDescription("chat_sys_001");
        var iStack_44 = (this.KFKPBDBNEDG) % (1000);
        this.AddAlarmToHistory(UtilityClass.StrFormat(BCLIJBDDECA, iStack_44));
        var pMVar5 = this.EverySecondsCoroutine();
        this.StartCoroutine(pMVar5);
        this.ReqGuildChatHistory();
        this.ReqWhisperTimeStamp();
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        return;
    }

    public bool AddHistoryStr(Dictionary<string, object> HHHAAPFAKPI, CHAT_TYPE MIKGDGFOFFE)
    {
        bool bVar4;
        CHAT_TYPE uVar6;
        CHAT_ACQUIRE_TYPE iVar7;
        EGAME_GOODS_TYPE BPNAGFPLDCE;
        int MJAPFAOHEPC;
        UIManager.eMAIN_UI UVar8;
        object pUVar9;
        string pSVar10;
        object pOVar11;
        long pCVar12;
        long iVar13;
        UserInfo pUVar14;
        TableManager pTVar15;
        string pSVar16;
        Dictionary<string, object> pDVar17;
        bool uVar18;
        List<BattleDeckObj> pLVar19;
        UIManager pUVar20;
        UI_Lobby pUVar21;
        string KJBEPNIOLDN;
        Dictionary<string, object> this_00;
        Dictionary<int, List<int>> pDVar22;
        BaseSubUI x;
        UI_Community this_01;
        WorldBossAttackManager pAVar24;
        WorldBossAttackManager pWVar25;
        EquipmentObj pGVar26;
        CharacterObj pGVar27;
        string ppSVar29;
        List<HistoryStr> this_02;
        long NCBKBOGDOJO;
        HistoryStr local_3f0 = new();
        int iVar7_f;
        HistoryStr GStack_cc8_f;
        HistoryStr local_228_f;

        if ((HHHAAPFAKPI) == (null))
        {
            return false;
        }
        bVar4 = HHHAAPFAKPI.ContainsKey("chat_type");
        if (!(bVar4))
        {
            return false;
        }
        bVar4 = HHHAAPFAKPI.ContainsKey("message");
        if (!(bVar4))
        {
            return false;
        }
        bVar4 = HHHAAPFAKPI.ContainsKey("lang_code");
        if (!(bVar4))
        {
            return false;
        }
        pUVar9 = HHHAAPFAKPI["chat_type"];
        uVar6 = (CHAT_TYPE)Convert.ToInt32(pUVar9);
        local_3f0.type = uVar6;
        pUVar9 = HHHAAPFAKPI["message"];
        pSVar10 = Convert.ToString(pUVar9);
        bVar4 = HHHAAPFAKPI.ContainsKey("nickname");
        if (bVar4)
        {
            pOVar11 = this.SafeParse(HHHAAPFAKPI, "nickname");
            var local_1160 = Convert.ToString(pOVar11);
            local_3f0.nickname = local_1160;
        }
        else
        {
            local_3f0.nickname = "";
        }
        bVar4 = HHHAAPFAKPI.ContainsKey("userId");
        if (bVar4)
        {
            pOVar11 = this.SafeParse(HHHAAPFAKPI, "userId");
            pCVar12 = Convert.ToInt64(pOVar11);
            NCBKBOGDOJO = pCVar12;
            local_3f0.userID = pCVar12;
        }
        else
        {
            NCBKBOGDOJO = 0;
        }
        pOVar11 = this.SafeParse(HHHAAPFAKPI, "guild_uid");
        iVar13 = Convert.ToInt64(pOVar11);
        local_3f0.guildUID = iVar13;
        pUVar14 = UserInfo.Instance;
        bVar4 = pUVar14.IsChatBlockUser(NCBKBOGDOJO);
        if (bVar4)
        {
            return false;
        }
        bVar4 = string.IsNullOrEmpty(pSVar10);
        if (bVar4)
        {
            return false;
        }
        pOVar11 = this.SafeParse(HHHAAPFAKPI, "acquireType");
        iVar7 = (CHAT_ACQUIRE_TYPE)Convert.ToInt32(pOVar11);
        pGVar27 = local_3f0.charObj;
        local_3f0.acquireType = iVar7;
        local_3f0.guildInfoObj = new();
        pGVar27 = new();
        if ((uVar6) <= CHAT_TYPE.NOTICE_WHISPER)
        {
            if ((uVar6) <= CHAT_TYPE.WHISPHER)
            {
                if ((uVar6) != CHAT_TYPE.NORMAL)
                {
                    if ((uVar6) != CHAT_TYPE.WHISPHER)
                    {
                        return false;
                    }
                    local_3f0.label1 = UtilityClass.StrFormat("{0}", pSVar10);
                    pUVar9 = HHHAAPFAKPI["whisper_id"];
                    local_3f0.whisperID = Convert.ToInt64(pUVar9);
                    this.AddUserWhisper(NCBKBOGDOJO, 1);
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                var uVar5 = Inlined.FUN_0175d6cc(pSVar10, this, local_3f0);
                return uVar5;
            }
            switch (uVar6)
            {
                case CHAT_TYPE.GUILD:
                    var uVar5 = Inlined.FUN_0175d6cc(pSVar10, this, local_3f0);
                    return uVar5;
                case CHAT_TYPE.GUILD_ALARM_NOTICE:
                    pTVar15 = TableManager.Instance;
                    local_3f0.guildInfoObj.mName = pTVar15.GetDescription("guild_info_17");
                    pSVar10 = "{0}";
                    local_3f0.label1 = UtilityClass.StrFormat(pSVar10, local_3f0.guildInfoObj.mName);
                    local_3f0.nickname = string.Empty;
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                case CHAT_TYPE.GUILD_ALARM_JOIN:
                    pTVar15 = TableManager.Instance;
                    ppSVar29 = "guild_member_30";
                    break;
                case CHAT_TYPE.GUILD_ALARM_WITHDRAW:
                    pTVar15 = TableManager.Instance;
                    pSVar10 = pTVar15.GetDescription("guild_member_28");
                    local_3f0.label1 = UtilityClass.StrFormat("{0}", pSVar10);
                    pUVar14 = UserInfo.Instance;
                    var local_228 = pUVar14.UserInfoObj;
                    uVar18 = Inlined.FUN_024e6cac(local_3f0.userID, local_228.mUserId);
                    if (!uVar18)
                    {
                        bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                        if (!(bVar4))
                        {
                            bVar4 = local_3f0.label1.Equals(string.Empty);
                            if (!(bVar4))
                            {
                                iVar7_f = this.DPILPBMGPOH.Count;
                                if ((50) < (iVar7_f))
                                {
                                    this.DPILPBMGPOH.RemoveAt(0);
                                }
                                this_02 = this.DPILPBMGPOH;
                                GStack_cc8_f = local_3f0;
                                local_228_f = GStack_cc8_f;
                                this_02.Add(local_228_f);
                                return true;
                            }
                        }
                        return false;
                    }
                    this.SendChangeGuild(0);
                    pUVar14 = UserInfo.Instance;
                    pUVar14.ResetGuildInfo();
                    pUVar14 = UserInfo.Instance;
                    pLVar19 = new();
                    pUVar14.ResetBattleDeck(pLVar19, GameDefine.DECK_TYPE.GUILD_BATTLE);
                    pUVar20 = UIManager.Instance;
                    pUVar21 = pUVar20.GetCurrentMainUI() as UI_Lobby;
                    bVar4 = pUVar21 != null;
                    if (bVar4)
                    {
                        pUVar21.GuildLockSetting();
                    }
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                case CHAT_TYPE.GUILD_ALARM_MASTER:
                    pTVar15 = TableManager.Instance;
                    ppSVar29 = "guild_member_29";
                    break;
                case CHAT_TYPE.GUILD_ALARM_SUBMASTER:
                    pTVar15 = TableManager.Instance;
                    ppSVar29 = "guild_member_31";
                    break;
                default:
                    if (uVar6 == CHAT_TYPE.NOTICE_NORMAL || uVar6 == CHAT_TYPE.NOTICE_GUILD || uVar6 == CHAT_TYPE.NOTICE_WHISPER)
                    {
                        return false;
                    }
                    return false;
            }
            pSVar16 = pTVar15.GetDescription(ppSVar29);
            pSVar10 = "{0}";
        }
        else
        {
            if (CHAT_TYPE.ACQUIRE_GUILD < (uVar6))
            {
                local_3f0.label1 = pSVar10;
                if (uVar6 == CHAT_TYPE.DEBUG_LOG_DAMAGE || uVar6 == CHAT_TYPE.DEBUG_LOG_AI || uVar6 == CHAT_TYPE.DEBUG_LOG_SPELL)
                {
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                if (uVar6 > CHAT_TYPE.GUILD_BATTLE_GUARDIAN_END)
                {
                    if ((uVar6) != CHAT_TYPE.DEBUG)
                    {
                        return false;
                    }
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                if (uVar6 == CHAT_TYPE.GUILD_BATTLE_DAY_START || uVar6 == CHAT_TYPE.GUILD_BATTLE_DAT_WIN || uVar6 == CHAT_TYPE.GUILD_BATTLE_DAY_LOSE)
                {
                    pDVar17 = HHHAAPFAKPI["opponent_guild_info"] as Dictionary<string, object>;
                    var local_228 = ServerObjectParser.ParseGuildInfoObj(pDVar17);
                    local_3f0.guildInfoObj = local_228;
                    if ((local_3f0.type) == (CHAT_TYPE.GUILD_BATTLE_DAY_START))
                    {
                        pTVar15 = TableManager.Instance;
                        ppSVar29 = "guild_chat_01";
                    }
                    else
                    {
                        if ((local_3f0.type) == (CHAT_TYPE.GUILD_BATTLE_DAT_WIN))
                        {
                            pTVar15 = TableManager.Instance;
                            ppSVar29 = "guild_chat_12";
                        }
                        else
                        {
                            pTVar15 = TableManager.Instance;
                            ppSVar29 = "guild_chat_13";
                        }
                    }
                    pSVar10 = pTVar15.GetDescription(ppSVar29);
                    local_3f0.label1 = UtilityClass.StrFormat(pSVar10, local_3f0.guildInfoObj.mName);
                    local_3f0.nickname = string.Empty;
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                if (uVar6 == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_START || uVar6 == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_WIN || uVar6 == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_LOSE)
                {
                    pUVar9 = HHHAAPFAKPI["opponent_user_id"];
                    local_3f0.guildWarOpponentUserID = Convert.ToInt64(pUVar9);
                    pUVar9 = HHHAAPFAKPI["opponent_user_nickname"];
                    pSVar10 = Convert.ToString(pUVar9);
                    local_3f0.guildWarOpponentUserNickname = pSVar10;
                    if ((uVar6) == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_START)
                    {
                        pTVar15 = TableManager.Instance;
                        pSVar16 = pTVar15.GetDescription("guild_chat_02");
                        pTVar15 = TableManager.Instance;
                        ppSVar29 = "guild_chat_03";
                    }
                    else
                    {
                        if ((uVar6) == CHAT_TYPE.GUILD_BATTLE_GUARDSTONE_WIN)
                        {
                            pTVar15 = TableManager.Instance;
                            pSVar16 = pTVar15.GetDescription("guild_chat_04");
                            pTVar15 = TableManager.Instance;
                            ppSVar29 = "guild_chat_05";
                        }
                        else
                        {
                            pTVar15 = TableManager.Instance;
                            pSVar16 = pTVar15.GetDescription("guild_chat_06");
                            pTVar15 = TableManager.Instance;
                            ppSVar29 = "guild_chat_07";
                        }
                    }
                    KJBEPNIOLDN = pTVar15.GetDescription(ppSVar29);
                    local_3f0.label1 = UtilityClass.StrFormat_3("[{0}]{1} [{2}]{3}", local_3f0.nickname, pSVar16, pSVar10, KJBEPNIOLDN);
                    local_3f0.nickname = string.Empty;
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                pUVar9 = HHHAAPFAKPI["day"];
                local_3f0.guildWarDay = Convert.ToInt32(pUVar9);
                if ((uVar6) == (CHAT_TYPE.GUILD_BATTLE_GUARDIAN_START))
                {
                    pTVar15 = TableManager.Instance;
                    pSVar10 = pTVar15.GetDescription("guild_chat_08");
                    pTVar15 = TableManager.Instance;
                    ppSVar29 = "guild_chat_09";
                }
                else
                {
                    pTVar15 = TableManager.Instance;
                    pSVar10 = pTVar15.GetDescription("guild_chat_10");
                    pTVar15 = TableManager.Instance;
                    ppSVar29 = "guild_chat_11";
                }
                pSVar16 = pTVar15.GetDescription(ppSVar29);
                local_3f0.label1 = UtilityClass.StrFormat_2("[{0}]{1}{2}", local_3f0.nickname, pSVar10, pSVar16);
                local_3f0.nickname = string.Empty;
                bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                if (!(bVar4))
                {
                    bVar4 = local_3f0.label1.Equals(string.Empty);
                    if (!(bVar4))
                    {
                        iVar7_f = this.DPILPBMGPOH.Count;
                        if ((50) < (iVar7_f))
                        {
                            this.DPILPBMGPOH.RemoveAt(0);
                        }
                        this_02 = this.DPILPBMGPOH;
                        GStack_cc8_f = local_3f0;
                        local_228_f = GStack_cc8_f;
                        this_02.Add(local_228_f);
                        return true;
                    }
                }
                return false;
            }
            if ((uVar6) == CHAT_TYPE.ALARM)
            {
                var uVar5 = Inlined.FUN_0175d6cc(pSVar10, this, local_3f0);
                return uVar5;
            }
            if (uVar6 != CHAT_TYPE.ACQUIRE && uVar6 != CHAT_TYPE.ACQUIRE_GUILD)
            {
                return false;
            }
            if (((((0) < (this.AMGHMBMKLIA)) && ((MIKGDGFOFFE) == (CHAT_TYPE.NORMAL))) && ((uVar6) != CHAT_TYPE.ACQUIRE_GUILD)) && ((iVar13) == (this.AMGHMBMKLIA)))
            {
                return false;
            }
            pGVar26 = local_3f0.equipObj;
            if ((iVar7) <= CHAT_ACQUIRE_TYPE.FindCronus)
            {
                if (CHAT_ACQUIRE_TYPE.charUltimateTranscendence < (iVar7))
                {
                    switch (iVar7)
                    {
                        case CHAT_ACQUIRE_TYPE.EquipMaking:
                            bVar4 = HHHAAPFAKPI.ContainsKey("equipment_obj");
                            if (!(bVar4))
                            {
                                return false;
                            }
                            pDVar17 = HHHAAPFAKPI["equipment_obj"] as Dictionary<string, object>;
                            var aGStack_4b0 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                            local_3f0.equipObj = aGStack_4b0;
                            local_3f0.label1 = this.GetChatNoticeDesc("chat_making_00");
                            local_3f0.label2 = this.GetChatNoticeDesc("chat_making_01");
                            var local_228 = local_3f0;
                            var GStack_10c8 = local_228.equipObj;
                            var GStack_de8 = GStack_10c8;
                            local_3f0.objectAction = this.SetItemAction(GStack_de8);
                            var GStack_cc8 = local_3f0;
                            var GStack_e30 = GStack_cc8.equipObj;
                            pGVar26 = GStack_e30;
                            break;
                        case CHAT_ACQUIRE_TYPE.RelicMaking:
                            bVar4 = HHHAAPFAKPI.ContainsKey("equipment_obj");
                            if (!(bVar4))
                            {
                                return false;
                            }
                            pDVar17 = HHHAAPFAKPI["equipment_obj"] as Dictionary<string, object>;
                            aGStack_4b0 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                            local_3f0.equipObj = aGStack_4b0;
                            local_3f0.label1 = this.GetChatNoticeDesc("chat_making_00");
                            local_3f0.label2 = this.GetChatNoticeDesc("chat_making_01");
                            local_228 = local_3f0;
                            GStack_10c8 = local_228.equipObj;
                            var GStack_e78 = GStack_10c8;
                            local_3f0.objectAction = this.SetRelicAction(GStack_e78);
                            GStack_cc8 = local_3f0;
                            var GStack_ec0 = GStack_cc8.equipObj;
                            pGVar26 = GStack_ec0;
                            break;
                        case CHAT_ACQUIRE_TYPE.EquipEnchant:
                            bVar4 = HHHAAPFAKPI.ContainsKey("equipment_obj");
                            if (!(bVar4))
                            {
                                return false;
                            }
                            pDVar17 = HHHAAPFAKPI["equipment_obj"] as Dictionary<string, object>;
                            aGStack_4b0 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                            local_3f0.equipObj = aGStack_4b0;
                            local_3f0.label1 = this.GetChatNoticeDesc("chat_equip_enchant_00");
                            pSVar10 = this.GetChatNoticeDesc("chat_equip_enchant_01");
                            var local_ab4 = local_3f0.equipObj.mEnchantLevel;
                            local_3f0.label2 = UtilityClass.StrFormat(pSVar10, local_ab4);
                            local_228 = local_3f0;
                            GStack_10c8 = local_228.equipObj;
                            var GStack_b00 = GStack_10c8;
                            local_3f0.objectAction = this.SetItemAction(GStack_b00);
                            GStack_cc8 = local_3f0;
                            var GStack_d10 = GStack_cc8.equipObj;
                            pGVar26 = GStack_d10;
                            break;
                        case CHAT_ACQUIRE_TYPE.EquipAwaken:
                            bVar4 = HHHAAPFAKPI.ContainsKey("equipment_obj");
                            if (!(bVar4))
                            {
                                return false;
                            }
                            pDVar17 = HHHAAPFAKPI["equipment_obj"] as Dictionary<string, object>;
                            aGStack_4b0 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                            local_3f0.equipObj = aGStack_4b0;
                            local_3f0.label1 = this.GetChatNoticeDesc("chat_equip_awaken_00");
                            local_3f0.label2 = this.GetChatNoticeDesc("chat_equip_awaken_01");
                            local_228 = local_3f0;
                            GStack_10c8 = local_228.equipObj;
                            var GStack_d58 = GStack_10c8;
                            local_3f0.objectAction = this.SetItemAction(GStack_d58);
                            GStack_cc8 = local_3f0;
                            var GStack_da0 = GStack_cc8.equipObj;
                            pGVar26 = GStack_da0;
                            break;
                        case CHAT_ACQUIRE_TYPE.RelicTranscend:
                            bVar4 = HHHAAPFAKPI.ContainsKey("equipment_obj");
                            if (!(bVar4))
                            {
                                return false;
                            }
                            pDVar17 = HHHAAPFAKPI["equipment_obj"] as Dictionary<string, object>;
                            aGStack_4b0 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                            local_3f0.equipObj = aGStack_4b0;
                            local_3f0.label1 = this.GetChatNoticeDesc("chat_relic_trans_00");
                            local_3f0.label2 = this.GetChatNoticeDesc("chat_relic_trans_01");
                            local_228 = local_3f0;
                            GStack_10c8 = local_228.equipObj;
                            var GStack_f08 = GStack_10c8;
                            local_3f0.objectAction = this.SetRelicAction(GStack_f08);
                            GStack_cc8 = local_3f0;
                            var GStack_f50 = GStack_cc8.equipObj;
                            pGVar26 = GStack_f50;
                            break;
                        default:
                            if ((iVar7) != (CHAT_ACQUIRE_TYPE.FindCronus))
                            {
                                bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                                if (!(bVar4))
                                {
                                    bVar4 = local_3f0.label1.Equals(string.Empty);
                                    if (!(bVar4))
                                    {
                                        iVar7_f = this.DPILPBMGPOH.Count;
                                        if ((50) < (iVar7_f))
                                        {
                                            this.DPILPBMGPOH.RemoveAt(0);
                                        }
                                        this_02 = this.DPILPBMGPOH;
                                        GStack_cc8_f = local_3f0;
                                        local_228_f = GStack_cc8_f;
                                        this_02.Add(local_228_f);
                                        return true;
                                    }
                                }
                                return false;
                            }
                            bVar4 = HHHAAPFAKPI.ContainsKey("stage_id");
                            if (!(bVar4))
                            {
                                return false;
                            }
                            pTVar15 = TableManager.Instance;
                            pUVar9 = HHHAAPFAKPI["stage_id"];
                            var iVar7_00 = Convert.ToInt32(pUVar9);
                            var local_228_1 = pTVar15.GetStage_1(iVar7_00);
                            pTVar15 = TableManager.Instance;
                            var GStack_cc8_1 = pTVar15.GetCronustowerInfo(local_228_1.mID);
                            pSVar10 = this.GetChatNoticeDesc("cronous_all_broadcast_secret_open_01");
                            pSVar10 = UtilityClass.StrFormat("{0}", pSVar10);
                            if ((GStack_cc8_1.mGrade) == (2))
                            {
                                pTVar15 = TableManager.Instance;
                                ppSVar29 = "selectstage_0002";
                            }
                            else
                            {
                                if ((GStack_cc8_1.mGrade) != (1))
                                {
                                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                                    if (!(bVar4))
                                    {
                                        bVar4 = local_3f0.label1.Equals(string.Empty);
                                        if (!(bVar4))
                                        {
                                            iVar7_f = this.DPILPBMGPOH.Count;
                                            if ((50) < (iVar7_f))
                                            {
                                                this.DPILPBMGPOH.RemoveAt(0);
                                            }
                                            this_02 = this.DPILPBMGPOH;
                                            GStack_cc8_f = local_3f0;
                                            local_228_f = GStack_cc8_f;
                                            this_02.Add(local_228_f);
                                            return true;
                                        }
                                    }
                                    return false;
                                }
                                pTVar15 = TableManager.Instance;
                                ppSVar29 = "selectstage_0001";
                            }
                            pSVar16 = pTVar15.GetDescription(ppSVar29);
                            pSVar16 = UtilityClass.StrFormat_1("{0}({1})", local_228_1.mStage_NameStr, pSVar16);
                            local_3f0.label1 = UtilityClass.StrFormat(pSVar10, pSVar16);
                            bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                            if (!(bVar4))
                            {
                                bVar4 = local_3f0.label1.Equals(string.Empty);
                                if (!(bVar4))
                                {
                                    iVar7_f = this.DPILPBMGPOH.Count;
                                    if ((50) < (iVar7_f))
                                    {
                                        this.DPILPBMGPOH.RemoveAt(0);
                                    }
                                    this_02 = this.DPILPBMGPOH;
                                    GStack_cc8_f = local_3f0;
                                    local_228_f = GStack_cc8_f;
                                    this_02.Add(local_228_f);
                                    return true;
                                }
                            }
                            return false;
                    }
                    local_3f0.itemName = this.GetEquipmentName(pGVar26);
                    local_3f0.charName = string.Empty;
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                switch (iVar7)
                {
                    case CHAT_ACQUIRE_TYPE.CharSummon:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        var GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_char_summon_00");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_char_summon_01");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        var local_228 = local_3f0;
                        var aGStack_4b0 = local_228.charObj;
                        var GStack_6f0 = aGStack_4b0;
                        pGVar27 = GStack_6f0;
                        break;
                    case CHAT_ACQUIRE_TYPE.CharEvolution:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_char_evo_00");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_char_evo_01");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_630 = aGStack_4b0;
                        pGVar27 = GStack_630;
                        break;
                    case CHAT_ACQUIRE_TYPE.CharAwaken:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_char_awaken_00");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_char_awaken_01");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_570 = aGStack_4b0;
                        pGVar27 = GStack_570;
                        break;
                    case CHAT_ACQUIRE_TYPE.CharTranscend:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_char_trans_00");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_char_trans_01");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_7b0 = aGStack_4b0;
                        pGVar27 = GStack_7b0;
                        break;
                    case CHAT_ACQUIRE_TYPE.CharTranscendTwo:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_char_trans2_00");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_char_trans2_01");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_870 = aGStack_4b0;
                        pGVar27 = GStack_870;
                        break;
                    case CHAT_ACQUIRE_TYPE.CharCombination:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_char_combination_00");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_char_combination_01");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_930 = aGStack_4b0;
                        pGVar27 = GStack_930;
                        break;
                    case CHAT_ACQUIRE_TYPE.CharDimensionShift:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_dimensionshift_01");
                        local_3f0.label2 = this.GetChatNoticeDesc("chat_dimensionshift_02");
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_9f0 = aGStack_4b0;
                        pGVar27 = GStack_9f0;
                        break;
                    case CHAT_ACQUIRE_TYPE.charUltimateTranscendence:
                        bVar4 = HHHAAPFAKPI.ContainsKey("char_obj");
                        if (!(bVar4))
                        {
                            return false;
                        }
                        pDVar17 = HHHAAPFAKPI["char_obj"] as Dictionary<string, object>;
                        pDVar22 = ServerObjectParser.CharGroupIDDirectionSetting(HHHAAPFAKPI);
                        GStack_cc8 = ServerObjectParser.ParseCharacterObj(pDVar17, pDVar22);
                        local_3f0.charObj = GStack_cc8;
                        local_3f0.label1 = this.GetChatNoticeDesc("chat_ultimate_00");
                        var pOVar11_00 = Inlined.FUN_024e6208(local_3f0.charObj.mUltimate_transcendence_level, "D2");
                        var pCVar12_00 = UtilityClass.StrFormat("chat_ultimate_{0}", pOVar11_00);
                        local_3f0.label2 = this.GetChatNoticeDesc(pCVar12_00);
                        local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                        local_3f0.itemName = string.Empty;
                        local_228 = local_3f0;
                        aGStack_4b0 = local_228.charObj;
                        var GStack_ab0 = aGStack_4b0;
                        pGVar27 = GStack_ab0;
                        break;
                    default:
                        if ((iVar7) == (0))
                        {
                            return false;
                        }
                        bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                        if (!(bVar4))
                        {
                            bVar4 = local_3f0.label1.Equals(string.Empty);
                            if (!(bVar4))
                            {
                                iVar7_f = this.DPILPBMGPOH.Count;
                                if ((50) < (iVar7_f))
                                {
                                    this.DPILPBMGPOH.RemoveAt(0);
                                }
                                this_02 = this.DPILPBMGPOH;
                                GStack_cc8_f = local_3f0;
                                local_228_f = GStack_cc8_f;
                                this_02.Add(local_228_f);
                                return true;
                            }
                        }
                        return false;
                }
                local_3f0.objectAction = this.SetCharAction(pGVar27);
                local_3f0.isObjectAwaken = (local_3f0.charObj.mAwaken) == (1);
                local_3f0.legendType = this.GetCharacterLegend(local_3f0.charObj.mID);
                pUVar9 = HHHAAPFAKPI["char_grade"];
                local_3f0.objectGrade = Convert.ToInt32(pUVar9);
                bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                if (!(bVar4))
                {
                    bVar4 = local_3f0.label1.Equals(string.Empty);
                    if (!(bVar4))
                    {
                        iVar7_f = this.DPILPBMGPOH.Count;
                        if ((50) < (iVar7_f))
                        {
                            this.DPILPBMGPOH.RemoveAt(0);
                        }
                        this_02 = this.DPILPBMGPOH;
                        GStack_cc8_f = local_3f0;
                        local_228_f = GStack_cc8_f;
                        this_02.Add(local_228_f);
                        return true;
                    }
                }
                return false;
            }
            if ((iVar7) <= CHAT_ACQUIRE_TYPE.GuildAlarmWithdrawReserve)
            {
                if ((iVar7) != (CHAT_ACQUIRE_TYPE.GuildBatleSeasonResultNotice))
                {
                    if ((iVar7) != (CHAT_ACQUIRE_TYPE.GuildAlarmWithdrawReserve))
                    {
                        bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                        if (!(bVar4))
                        {
                            bVar4 = local_3f0.label1.Equals(string.Empty);
                            if (!(bVar4))
                            {
                                iVar7_f = this.DPILPBMGPOH.Count;
                                if ((50) < (iVar7_f))
                                {
                                    this.DPILPBMGPOH.RemoveAt(0);
                                }
                                this_02 = this.DPILPBMGPOH;
                                GStack_cc8_f = local_3f0;
                                local_228_f = GStack_cc8_f;
                                this_02.Add(local_228_f);
                                return true;
                            }
                        }
                        return false;
                    }
                    pTVar15 = TableManager.Instance;
                    pSVar10 = pTVar15.GetDescription("guild_member_28");
                    local_3f0.label1 = UtilityClass.StrFormat("{0}", pSVar10);
                    pUVar14 = UserInfo.Instance;
                    var local_228_01 = pUVar14.UserInfoObj;
                    uVar18 = Inlined.FUN_024e6cac(local_3f0.userID, local_228_01.mUserId);
                    if (uVar18)
                    {
                        this.SendChangeGuild(0);
                        pUVar14 = UserInfo.Instance;
                        pUVar14.ResetGuildInfo();
                        pUVar14 = UserInfo.Instance;
                        pLVar19 = new();
                        pUVar14.ResetBattleDeck(pLVar19, GameDefine.DECK_TYPE.GUILD_BATTLE);
                        pUVar20 = UIManager.Instance;
                        pUVar21 = pUVar20.GetCurrentMainUI() as UI_Lobby;
                        bVar4 = pUVar21 != null;
                        if (bVar4)
                        {
                            pUVar21.GuildLockSetting();
                        }
                    }
                    pUVar20 = UIManager.Instance;
                    x = pUVar20.GetSubUI(UIManager.eSUB_UI.UI_Community);
                    bVar4 = x != null;
                    if (bVar4)
                    {
                        pUVar20 = UIManager.Instance;
                        this_01 = pUVar20.GetSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
                        this_01.ProcessGuildWithdrawReserve();
                    }
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                local_3f0.nickname = string.Empty;
                pTVar15 = TableManager.Instance;
                pSVar10 = pTVar15.GetDescription("chat_all_broadcast_guildbattle_01");
                ppSVar29 = "guild_name";
            }
            else
            {
                if ((iVar7) != (CHAT_ACQUIRE_TYPE.PVP_Number_One))
                {
                    if (iVar7 == CHAT_ACQUIRE_TYPE.WorldBoss_Start || iVar7 == CHAT_ACQUIRE_TYPE.WorldBoss_Each_No1 || iVar7 == CHAT_ACQUIRE_TYPE.WorldBoss_Total_No1)
                    {
                        return false;
                    }
                    switch (iVar7)
                    {
                        case CHAT_ACQUIRE_TYPE.WorldBoss_Attack_Start:
                            pTVar15 = TableManager.Instance;
                            local_3f0.label1 = pTVar15.GetDescription("worldboss_attack_0001");
                            pUVar20 = UIManager.Instance;
                            UVar8 = pUVar20.GetCurrentMainUiType();
                            if ((UVar8) == (UIManager.eMAIN_UI.UI_Lobby))
                            {
                                pWVar25 = WorldBossAttackManager.Instance;
                                pWVar25.SendRefreshServerInfo();
                            }
                            break;
                        case CHAT_ACQUIRE_TYPE.WorldBoss_Attack_Reward_Kill:
                        case CHAT_ACQUIRE_TYPE.WorldBoss_Attack_Reward_Join:
                            this_00 = HHHAAPFAKPI["notice_reward_obj"] as Dictionary<string, object>;
                            pUVar9 = this_00["id"];
                            var iVar7_01 = Convert.ToInt32(pUVar9);
                            pUVar9 = this_00["type"];
                            BPNAGFPLDCE = (EGAME_GOODS_TYPE) Convert.ToInt32(pUVar9);
                            pUVar9 = this_00["reward_id"];
                            MJAPFAOHEPC = Convert.ToInt32(pUVar9);
                            pTVar15 = TableManager.Instance;
                            var local_228 = pTVar15.GetNoticeReward(iVar7_01, BPNAGFPLDCE, MJAPFAOHEPC);
                            if (BPNAGFPLDCE == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                pDVar17 = HHHAAPFAKPI["equipment_obj"] as Dictionary<string, object>;
                                var aGStack_4b0 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                                pGVar26 = aGStack_4b0;
                                local_3f0.label1 = this.GetChatNoticeDesc(local_228.mDescription_2);
                                local_3f0.label2 = this.GetChatNoticeDesc(local_228.mDescription_3);
                                var GStack_10c8 = local_3f0.equipObj;
                                var GStack_1110 = GStack_10c8;
                                local_3f0.objectAction = this.SetItemAction(GStack_1110);
                                var GStack_cc8 = local_3f0;
                                var GStack_1158 = GStack_cc8.equipObj;
                                local_3f0.itemName = this.GetEquipmentName(GStack_1158);
                                local_3f0.charName = string.Empty;
                            }
                            else if (BPNAGFPLDCE == EGAME_GOODS_TYPE.CHAR)
                            {
                                var GStack_cc8 = UtilityClass.ChangeToInitCharObj(MJAPFAOHEPC, 1);
                                local_3f0.charObj = GStack_cc8;
                                pTVar15 = TableManager.Instance;
                                var local_228_1 = pTVar15.GetCharacterTable(local_3f0.charObj.mID);
                                local_3f0.label1 = this.GetChatNoticeDesc(local_228.mDescription_2);
                                local_3f0.label2 = this.GetChatNoticeDesc(local_228.mDescription_3);
                                local_3f0.charName = this.GetCharacterName(local_3f0.charObj.mID);
                                local_3f0.itemName = string.Empty;
                                var aGStack_4b0 = local_3f0.charObj;
                                var GStack_1010 = aGStack_4b0;
                                local_3f0.objectAction = this.SetCharAction(GStack_1010);
                                local_3f0.isObjectAwaken = (local_3f0.charObj.mAwaken) == (1);
                                local_3f0.legendType = this.GetCharacterLegend(local_3f0.charObj.mID);
                                pTVar15 = TableManager.Instance;
                                var GStack_10c8 = pTVar15.GetCharacterTable(local_3f0.charObj.mID);
                                local_3f0.objectGrade = GStack_10c8.mGrade;
                            }
                            else
                            {
                                pTVar15 = TableManager.Instance;
                                pSVar10 = pTVar15.GetDescription(local_228.mDescription_2);
                                pTVar15 = TableManager.Instance;
                                var local_228_1 = pTVar15.GetGoodsTable(BPNAGFPLDCE);
                                pTVar15 = TableManager.Instance;
                                pSVar16 = pTVar15.GetDescription(local_228.mDescription_3);
                                local_3f0.label1 = UtilityClass.StrFormat_2("{0} ã??{1}ã?? {2}", pSVar10, local_228_1.mNameDesStr, pSVar16);
                            }
                            pUVar9 = HHHAAPFAKPI["user_id"];
                            local_3f0.userID = Convert.ToInt64(pUVar9);
                            break;
                        case CHAT_ACQUIRE_TYPE.WorldBoss_Attack_LastAttack:
                            pTVar15 = TableManager.Instance;
                            local_3f0.label1 = pTVar15.GetDescription("worldboss_attack_0019");
                            pUVar9 = HHHAAPFAKPI["user_id"];
                            var pAVar23 = Convert.ToInt64(pUVar9);
                            local_3f0.userID = pAVar23;
                            pAVar24 = WorldBossAttackManager.Instance;
                            pAVar24.mLastUserNickName = local_3f0.nickname;
                            pAVar24 = WorldBossAttackManager.Instance;
                            pAVar24.mLastUserID = pAVar23;
                            pWVar25 = WorldBossAttackManager.Instance;
                            pWVar25.CheckSuccess();
                            break;
                        case CHAT_ACQUIRE_TYPE.WorldBoss_Attack_Fail:
                            pTVar15 = TableManager.Instance;
                            local_3f0.label1 = pTVar15.GetDescription("worldboss_attack_0031");
                            pAVar24 = WorldBossAttackManager.Instance;
                            pAVar24.mChatFail = true;
                            pWVar25 = WorldBossAttackManager.Instance;
                            pWVar25.FailProcess();
                            break;
                    }
                    bVar4 = string.IsNullOrEmpty(local_3f0.label1);
                    if (!(bVar4))
                    {
                        bVar4 = local_3f0.label1.Equals(string.Empty);
                        if (!(bVar4))
                        {
                            iVar7_f = this.DPILPBMGPOH.Count;
                            if ((50) < (iVar7_f))
                            {
                                this.DPILPBMGPOH.RemoveAt(0);
                            }
                            this_02 = this.DPILPBMGPOH;
                            GStack_cc8_f = local_3f0;
                            local_228_f = GStack_cc8_f;
                            this_02.Add(local_228_f);
                            return true;
                        }
                    }
                    return false;
                }
                local_3f0.nickname = string.Empty;
                pTVar15 = TableManager.Instance;
                pSVar10 = pTVar15.GetDescription("chat_all_broadcast_pvp_01");
                ppSVar29 = "nickname";
            }
            pUVar9 = HHHAAPFAKPI[ppSVar29];
            pSVar16 = Convert.ToString(pUVar9);
        }
        local_3f0.label1 = UtilityClass.StrFormat(pSVar10, pSVar16);
        bVar4 = string.IsNullOrEmpty(local_3f0.label1);
        if (!(bVar4))
        {
            bVar4 = local_3f0.label1.Equals(string.Empty);
            if (!(bVar4))
            {
                iVar7_f = this.DPILPBMGPOH.Count;
                if ((50) < (iVar7_f))
                {
                    this.DPILPBMGPOH.RemoveAt(0);
                }
                this_02 = this.DPILPBMGPOH;
                GStack_cc8_f = local_3f0;
                local_228_f = GStack_cc8_f;
                this_02.Add(local_228_f);
                return true;
            }
        }
        return false;
    }

    public void AddNoticeHistoryStr(Dictionary<string, object> HHHAAPFAKPI)
    {
        bool bVar2;
        int uVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        object pOVar7;
        string this_00;
        long this_01;
        long this_02;
        string pSVar8;
        UIManager pUVar9;
        UI_Community_Chat this_03;
        UI_ChatBar this_04;
        List<HistoryStr> this_05;

        pUVar6 = HHHAAPFAKPI["chat_type"];
        uVar3 = Convert.ToInt32(pUVar6);
        pOVar7 = this.SafeParse(HHHAAPFAKPI, "nickname");
        this_00 = Convert.ToString(pOVar7);
        pOVar7 = this.SafeParse(HHHAAPFAKPI, "userId");
        this_01 = Convert.ToInt64(pOVar7);
        pOVar7 = this.SafeParse(HHHAAPFAKPI, "guild_uid");
        this_02 = Convert.ToInt64(pOVar7);
        pOVar7 = this.SafeParse(HHHAAPFAKPI, "acquireType");
        iVar4 = Convert.ToInt32(pOVar7);
        pUVar6 = HHHAAPFAKPI["message"];
        pSVar8 = Convert.ToString(pUVar6);
        pSVar8 = UtilityClass.StrFormat("{0}", pSVar8);
        iVar5 = this.DPILPBMGPOH.Count;
        if ((0x32) < (iVar5))
        {
            this.DPILPBMGPOH.RemoveAt(0);
        }
        this_05 = this.DPILPBMGPOH;
        HistoryStr auStack_228 = new()
        {
            type = (CHAT_TYPE)uVar3,
            acquireType = (CHAT_ACQUIRE_TYPE)iVar4,
            nickname = this_00,
            label1 = pSVar8,
            userID = this_01,
            guildUID = this_02,
            equipObj = new(),
            guildInfoObj = new(),
            charObj = new(),
            objectAction = null
        };
        this_05.Add(auStack_228);
        pUVar9 = UIManager.Instance;
        this_03 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat) as UI_Community_Chat;
        bVar2 = this_03 != null;
        if (bVar2)
        {
            bVar2 = this_03.IsActive();
            if (bVar2)
            {
                if ((this_03) != (null))
                {
                    this_03.ParseMessege(auStack_228);
                    return;
                }
            }
        }
        pUVar9 = UIManager.Instance;
        this_04 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        bVar2 = this_04 != null;
        if ((bVar2) && ((this.mChatTabType) != CHAT_TYPE.GUILD))
        {
            this_04.SetMessage(auStack_228);
        }
        return;
    }

    public void ReqGuildChatHistory()
    {
        bool bVar1;
        TableManager this_00;
        string pSVar2;
        Dictionary<string, object> this_01;
        long lVar3;
        object pUVar4;
        CommonChatWebPacket this_03;
        string iStack_6c;
        int iStack_54;
        DateTime DStack_50;

        this_00 = TableManager.Instance;
        var DEIHIEHAEBC_00 = this_00.GetUrl(GameDefine.COMMON_CHAT_REQ_PACKET.REQ_GUILD_HISTORY);
        bVar1 = DEIHIEHAEBC_00 == string.Empty;
        if (bVar1)
        {
            pSVar2 = string.Format("url is empty : {0}", 3);
            LogClass.DebugLog(pSVar2, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        else
        {
            this_01 = new();
            DStack_50 = ServerTimeInfo.GetServerCurrentTime(true);
            lVar3 = Inlined.FUN_013a57a8(DStack_50);
            var uStack_48 = Inlined.FUN_0139f744((lVar3) - TimeSpan.FromDays(7).Ticks); // 6,048,000,000,000
            this_01["game_server_name"] = this.NPKIENNJJDE.mGameServerName;
            iStack_54 = this.AMGHMBMKLIA;
            this_01["guild_num"] = iStack_54;
            this_01["show_count"] = 50;
            this_01["show_type"] = 2;
            pUVar4 = Inlined.FUN_013a6648(uStack_48, "yyyy-MM-dd HH:mm:ss");
            this_01["begin_date"] = pUVar4;
            var uStack_68 = this.JOGMCOHGNON;
            this_01["channel_user_id"] = uStack_68;
            iStack_6c = this.NPKIENNJJDE.mLoginKey;
            this_01["login_key"] = iStack_6c;
            pSVar2 = Json.Serialize(this_01);
            this_03 = new(pSVar2, DEIHIEHAEBC_00, this.ParseGuildChat);
            this.SendCommonChatWebPacket(this_03, null);
        }
        return;
    }

    public void ReqWhisperTimeStamp()
    {
        bool bVar1;
        TableManager this_00;
        string DEIHIEHAEBC;
        string pSVar2;
        Dictionary<string, object> this_01;
        CommonChatWebPacket this_03;
        string local_44;

        this_00 = TableManager.Instance;
        DEIHIEHAEBC = this_00.GetUrl(GameDefine.COMMON_CHAT_REQ_PACKET.REQ_WHISPER_TIMESTAMP);
        bVar1 = DEIHIEHAEBC == String.Empty;
        if (bVar1)
        {
            pSVar2 = string.Format("url is empty : {0}", 1);
            LogClass.DebugLog(pSVar2, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        else
        {
            this_01 = new();
            this_01["game_server_name"] = this.NPKIENNJJDE.mGameServerName;
            var local_38 = this.JOGMCOHGNON;
            this_01["channel_user_id"] = local_38;
            local_44 = this.NPKIENNJJDE.mLoginKey;
            this_01["login_key"] = local_44;
            pSVar2 = Json.Serialize(this_01);
            this_03 = new(pSVar2, DEIHIEHAEBC, this.ParseWhisperTimpStamp);
            this.SendCommonChatWebPacket(this_03, null);
        }
        return;
    }

    public object SafeParse(Dictionary<string, object> LKOBEGMOCCD, string LHMIFGOPIPP)
    {
        bool bVar1;
        object pUVar2;

        bVar1 = LKOBEGMOCCD.ContainsKey(LHMIFGOPIPP);
        if (!(bVar1))
        {
            return null;
        }
        pUVar2 = LKOBEGMOCCD[LHMIFGOPIPP];
        return pUVar2;
    }

    public IEnumerator ConnectionCoroutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        NetworkManager this_00;
        ChatManager this_01;
        float fVar2;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) != (1))
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_01.BFJOOHINOCO = 0.0f;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            DKPPOLODFOJ = -(1);
            this_00 = NetworkManager.Instance;
            bVar1 = this_00.CheckRunNetwork(false);
            if (!(bVar1))
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            fVar2 = Time.time;
            if (((fVar2) - (this_01.KNNPMEMLDMF)) <= (1800.0f))
            {
                if ((10.0) < ((fVar2) - (this_01.BFJOOHINOCO)))
                {
                    this_01.BFJOOHINOCO = fVar2;
                    bVar1 = this_01.IsAlived;
                    if (!(bVar1))
                    {
                        this_01.MakeDisconnectAlarm();
                        this_01.ReConnect(true);
                    }
                    else
                    {
                        this_01.SendPing(0xe4c9077);
                    }
                }
            }
            else
            {
                this_01.KNNPMEMLDMF = fVar2;
                this_01.ReConnect(true);
            }
            if (((this_01.NPKIENNJJDE.mResult) != (100)) && ((0) < (this_01.NPKIENNJJDE.mWaitSeconds)))
            {
                yield break;
            }
            if ((this_01.NCKKHMBCJEL) != (null))
            {
                this_01.NCKKHMBCJEL.Invoke();
                this_01.NCKKHMBCJEL = null;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator EverySecondsCoroutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        GameObject pDVar3;
        WaitForSeconds pWVar4;
        ChatManager this_00;
        int index;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                this_00 = this;
                DKPPOLODFOJ = -(1);
                index = 0;
                while (true)
                {
                    iVar2 = this_00.BFLMAANJMBN.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    pDVar3 = this_00.BFLMAANJMBN[index];
                    bVar1 = pDVar3 == null;
                    if (!(bVar1))
                    {
                        pDVar3 = this_00.BFLMAANJMBN[index];
                        iVar2 = this_00.WhisperUserCount();
                        UtilityClass.SetActiveSafe(pDVar3, (0) < (iVar2));
                    }
                    index = (index) + (1);
                }
                pWVar4 = this_00.KCOEGDNPFJE;
                bVar1 = true;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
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

    public void AddUserWhisper(long CDCDCBCEADI, int IKNPJEDDCOB)
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        Dictionary<long, int> this_01;
        UserInfoObj local_108;

        this_00 = UserInfo.Instance;
        local_108 = this_00.UserInfoObj;
        if ((local_108.mUserId) != (CDCDCBCEADI))
        {
            if ((IKNPJEDDCOB) == (0))
            {
                this.ReadWhisper(CDCDCBCEADI);
            }
            else
            {
                bVar1 = this.JHFGBCJIJLL.ContainsKey(CDCDCBCEADI);
                this_01 = this.JHFGBCJIJLL;
                if (bVar1)
                {
                    iVar2 = this_01[CDCDCBCEADI];
                    this_01[CDCDCBCEADI] = (iVar2) + (IKNPJEDDCOB);
                }
                else
                {
                    this_01.Add(CDCDCBCEADI, IKNPJEDDCOB);
                }
            }
        }
        return;
    }

    public GameDefine.ELEGEND_CHAR_TYPE GetCharacterLegend(int EEMBMICGNJJ)
    {
        TableManager this_00;
        CharacterTableStr GStack_d8;

        this_00 = TableManager.Instance;
        GStack_d8 = this_00.GetCharacterTable(EEMBMICGNJJ);
        return GStack_d8.mLegendType;
    }

    public String GetCharacterName(int EEMBMICGNJJ)
    {
        TableManager this_00;
        CharacterTableStr GStack_d8;

        this_00 = TableManager.Instance;
        GStack_d8 = this_00.GetCharacterTable(EEMBMICGNJJ);
        return GStack_d8.mCharNameStr;
    }

    public String GetChatNoticeDesc(string LHMIFGOPIPP)
    {
        bool bVar1;
        TableManager this_00;
        string value;

        this_00 = TableManager.Instance;
        value = this_00.GetDescription(LHMIFGOPIPP);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            bVar1 = value.Equals("0");
            if (!(bVar1))
            {
                return value;
            }
        }
        return string.Empty;
    }

    public string GetEquipmentName(EquipmentObj DKEENLDPPDI)
    {
        TableManager this_00;
        string IPJKHGDPJFJ;
        EquipmentMainStr GStack_98;

        this_00 = TableManager.Instance;
        GStack_98 = this_00.GetEquipmentMainTable(DKEENLDPPDI.mID);
        var bVar1 = DKEENLDPPDI.mPrefix_opt_type;
        if ((bVar1) != (EEQUIPMENT_STAT_TYPE.NONE))
        {
            IPJKHGDPJFJ = UIUtilityClass.GetDescription_EquipPrefix(bVar1);
            GStack_98.mNameDesStr = UtilityClass.StrFormat_1("{0} {1}", IPJKHGDPJFJ, GStack_98.mNameDesStr);
        }
        return GStack_98.mNameDesStr;
    }

    public int GetJoinedChannel()
    {
        return (this.KFKPBDBNEDG) % (1000);
    }

    public void ParseGuildChat(Dictionary<string, object> JBMDFANLJNF)
    {
        int iVar2;
        Crypto this_00;
        List<object> this_01;
        Dictionary<string, object> this_02;
        string pUVar3;
        string s;
        byte[] pBVar4;
        Encoding pEVar5;
        string json;
        int index;
        GuildMessageInfo item;

        if ((JBMDFANLJNF) == (null))
        {
            return;
        }
        this.GNKDBDPNBGH.Clear();
        this_00 = new();
        this_00.Init();
        this_01 = JBMDFANLJNF["message_list"] as List<object>;
        index = 0;
        do
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            this_02 = this_01[index] as Dictionary<string, object>;
            pUVar3 = this_02["date"] as string;
            s = this_02["chat_msg"] as string;
            pBVar4 = Convert.FromBase64String(s);
#if !CSDP_BUNDLES_AS_TEXT
            pBVar4 = this_00.AES128Decrypt(pBVar4);
#endif
            pEVar5 = Encoding.UTF8;
            json = pEVar5.GetString(pBVar4, 0, pBVar4.Length);
            Json.Deserialize(json);
            item.chat_msg = json;
            item.chat_date = pUVar3;
            this.GNKDBDPNBGH.Add(item);
            this.AddHistory(json, TCPDefine.CHAT_TYPE.GUILD);
            index = (index) + (1);
        } while (true);
    }

    public void ParseWhisperTimpStamp(Dictionary<string, object> HHHAAPFAKPI)
    {
        bool bVar2;
        int iVar3;
        List<object> this_00;
        Dictionary<string, object> this_01;
        object pUVar4;
        long piVar5;
        long plVar6;
        int index;
        long lVar7;
        long CDCDCBCEADI;
        Dictionary<long, WhisperTimeStamp> this_02;
        long iVar8;
        long iVar9;
        long lVar10;
        WhisperTimeStamp CStack_80;

        this_00 = HHHAAPFAKPI["info"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            this_01 = this_00[index] as Dictionary<string, object>;
            pUVar4 = this_01["other_user_id"];
            piVar5 = (long)pUVar4;
            CDCDCBCEADI = piVar5;
            pUVar4 = this_01["message_count"];
            piVar5 = (long)pUVar4;
            iVar8 = piVar5;
            pUVar4 = this_01["read_timestamp"];
            plVar6 = (long)pUVar4;
            lVar10 = plVar6;
            pUVar4 = this_01["last_timestamp"];
            plVar6 = (long)pUVar4;
            lVar7 = plVar6;
            pUVar4 = this_01["del_timestamp"];
            piVar5 = (long)pUVar4;
            iVar9 = piVar5;
            if ((lVar10) < (lVar7))
            {
                this.AddUserWhisper(CDCDCBCEADI, (int)iVar8);
            }
            bVar2 = this.AJPMPBHBDLC.ContainsKey(CDCDCBCEADI);
            this_02 = this.AJPMPBHBDLC;
            if (bVar2)
            {
                CStack_80.message_count = iVar8;
                CStack_80.read_timestamp = lVar10;
                CStack_80.last_timestamp = lVar7;
                CStack_80.del_timestamp = iVar9;
                this_02[CDCDCBCEADI] = CStack_80;
            }
            else
            {
                CStack_80.message_count = iVar8;
                CStack_80.read_timestamp = lVar10;
                CStack_80.last_timestamp = lVar7;
                CStack_80.del_timestamp = iVar9;
                this_02.Add(CDCDCBCEADI, CStack_80);
            }
            index = (index) + (1);
        }
    }

    public void SendPing(int NGGLAFIGEFP)
    {
        int FFKGAOKGKID;
        long FFKGAOKGKID_00;
        long FFKGAOKGKID_01;

        FFKGAOKGKID = IPAddress.HostToNetworkOrder(NGGLAFIGEFP);
        FFKGAOKGKID_00 = IPAddress.HostToNetworkOrder(this.JOGMCOHGNON);
        FFKGAOKGKID_01 = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        this.CJDKBBEHMPP.BeginPack(TCPDefine.PACKET_ID.PING_REQ);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_01);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public Action SetCharAction(CharacterObj EANLOPNHBIE)
    {
        var auStack_f0 = EANLOPNHBIE;
        var charObj = auStack_f0;
        return () =>
        {
            int EEMBMICGNJJ;
            int OMAHPJCPLCM;
            Vector3 value;
            bool bVar2;
            UIManager this_00;
            UI_Popup_PlayerInfo this_01;
            TableManager this_02;
            Transform this_03;
            float fVar5;
            CharacterObj GStack_1c0;
            Vector3 aVStack_100;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
            this_02 = TableManager.Instance;
            bVar2 = this_02.IsBlockedFunctionControl("chat_auto_close_disable");
            if (bVar2)
            {
                bVar2 = this.IsActive();
                if (bVar2)
                {
                    this_03 = this_01.transform;
                    fVar5 = 3000.0f;
                }
                else
                {
                    this_03 = this_01.transform;
                    fVar5 = 0.0f;
                }
            }
            else 
            {
                this_03 = this_01.transform;
                fVar5 = 0.0f;
            }
            aVStack_100 = new(fVar5, 0.0f, -(2.0f));
            value = aVStack_100;
            this_03.localPosition = value;
            EEMBMICGNJJ = charObj.mID;
            OMAHPJCPLCM = charObj.mLevel;
            var aVStack_100_00 = charObj;
            GStack_1c0 = aVStack_100_00;
            this_01.Init(EEMBMICGNJJ, OMAHPJCPLCM, false, GStack_1c0);
            return;
        };
    }

    public Action SetItemAction(EquipmentObj DKEENLDPPDI)
    {
        var auStack_78 = DKEENLDPPDI;
        var equipObj = auStack_78;
        return () =>
        {
            Vector3 value;
            bool bVar2;
            UIManager this_00;
            UI_Popup_Equip this_01;
            TableManager this_02;
            Transform this_03;
            UIPanel this_04;
            float fVar5;
            EquipmentObj GStack_c0;
            Vector3 aVStack_78;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip) as UI_Popup_Equip;
            this_02 = TableManager.Instance;
            bVar2 = this_02.IsBlockedFunctionControl("chat_auto_close_disable");
            if (bVar2)
            {
                bVar2 = this.IsActive();
                if (bVar2)
                {
                    this_03 = this_01.transform;
                    fVar5 = 3000.0f;
                }
                else
                {
                    this_03 = this_01.transform;
                    fVar5 = 0.0f;
                }
            }
            else
            {
                this_03 = this_01.transform;
                fVar5 = 0.0f;
            }
            aVStack_78 = new(fVar5, 0.0f, -(2.0f));
            value = aVStack_78;
            this_03.localPosition = value;
            var aVStack_78_00 = equipObj;
            if ((this_01) != (null))
            {
                GStack_c0 = aVStack_78_00;
                this_01.Init(GStack_c0);
                this_04 = this_01.GetComponent<UIPanel>();
                this_04.depth = 0x96;
                return;
            }
        };
    }

    public Action SetRelicAction(EquipmentObj DKEENLDPPDI)
    {
        var auStack_78 = DKEENLDPPDI;
        var equipObj = auStack_78;
        return () =>
        {
            Vector3 value;
            bool bVar2;
            UIManager this_00;
            UI_Popup_Relic this_01;
            TableManager this_02;
            Transform this_03;
            UIPanel this_04;
            float fVar5;
            EquipmentObj GStack_c0;
            Vector3 aVStack_78;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic) as UI_Popup_Relic;
            this_02 = TableManager.Instance;
            bVar2 = this_02.IsBlockedFunctionControl("chat_auto_close_disable");
            if (bVar2)
            {
                bVar2 = this.IsActive();
                if (bVar2)
                {
                    this_03 = this_01.transform;
                    fVar5 = 3000.0f;
                }
                else
                {
                    this_03 = this_01.transform;
                    fVar5 = 0.0f;
                }
            }
            else
            {
                this_03 = this_01.transform;
                fVar5 = 0.0f;
            }
            aVStack_78 = new(fVar5, 0.0f, -(2.0f));
            value = aVStack_78;
            this_03.localPosition = value;
            var aVStack_78_00 = equipObj;
            if ((this_01) != (null))
            {
                GStack_c0 = aVStack_78_00;
                this_01.Init(GStack_c0);
                this_04 = this_01.GetComponent<UIPanel>();
                this_04.depth = 0x96;
                return;
            }
        };
    }

    public int WhisperUserCount()
    {
        int iVar1;

        iVar1 = this.JHFGBCJIJLL.Count;
        return iVar1;
    }

    public bool SendCommonChatWebPacket(ICommonChatWebPacket FCGDGEFAHDI, Action<Dictionary<string, object>> DEIHIEHAEBC)
    {
        bool bVar1;
        int iVar2;
        string pSVar6;
        string strB;
        object pOVar8;
        object IBCMBJBAJOD;
        IEnumerator routine;
        string ppSVar11;
        float fVar15;
        bool uVar3;

        var local_88 = this.ELFMMBCFMGH.GetEnumerator();
        var local_70 = local_88;
        do
        {
            uVar3 = local_70.MoveNext();
            if (!uVar3)
            {
                fVar15 = Time.realtimeSinceStartup;
                if ((0.1f) <= ((fVar15) - (this.IAPGLLJEPLF)))
                {
                    this.ELFMMBCFMGH.Enqueue(FCGDGEFAHDI);
                    fVar15 = Time.realtimeSinceStartup;
                    this.IAPGLLJEPLF = fVar15;
                    this.KEPBIBAPLMB = FCGDGEFAHDI.GetUrl();
                    bVar1 = UtilityClass.IsShowLog();
                    if (bVar1)
                    {
                        pOVar8 = FCGDGEFAHDI.GetUrl();
                        IBCMBJBAJOD = FCGDGEFAHDI.GetJsonData();
                        pSVar6 = UtilityClass.StrFormat_2("Send Data [{2}.{0}] : {1}", pOVar8, IBCMBJBAJOD, this.ELFMMBCFMGH.Count);
                        LogClass.DebugLog(pSVar6, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                    }
                    if ((this.EJIAAAMNIEO) == (null))
                    {
                        routine = this.HttpMessageLoop();
                        this.EJIAAAMNIEO = routine;
                        this.StartCoroutine(routine);
                    }
                    return true;
                }
                pSVar6 = FCGDGEFAHDI.GetUrl();
                iVar2 = pSVar6.CompareTo(this.KEPBIBAPLMB);
                if ((iVar2) != (0))
                {
                    this.ELFMMBCFMGH.Enqueue(FCGDGEFAHDI);
                    fVar15 = Time.realtimeSinceStartup;
                    this.IAPGLLJEPLF = fVar15;
                    this.KEPBIBAPLMB = FCGDGEFAHDI.GetUrl();
                    bVar1 = UtilityClass.IsShowLog();
                    if (bVar1)
                    {
                        pOVar8 = FCGDGEFAHDI.GetUrl();
                        IBCMBJBAJOD = FCGDGEFAHDI.GetJsonData();
                        pSVar6 = UtilityClass.StrFormat_2("Send Data [{2}.{0}] : {1}", pOVar8, IBCMBJBAJOD, this.ELFMMBCFMGH.Count);
                        LogClass.DebugLog(pSVar6, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                    }
                    if ((this.EJIAAAMNIEO) == (null))
                    {
                        routine = this.HttpMessageLoop();
                        this.EJIAAAMNIEO = routine;
                        this.StartCoroutine(routine);
                    }
                    return true;
                }
                pOVar8 = FCGDGEFAHDI.GetUrl();
                ppSVar11 = "0.1ì´? ì??ì?? ë??ì?¼í?? ì?´ë¦?ì?? í?¨í?·ì?´ ì??ì²­ë??ì??ë?¤. ({0})";
                pSVar6 = UtilityClass.StrFormat(ppSVar11, pOVar8);
                UtilityClass.DeviceTestLogger(pSVar6, string.Empty);
                return false;
            }
            var plVar4 = local_70.Current;
            pSVar6 = plVar4.GetUrl();
            strB = FCGDGEFAHDI.GetUrl();
            iVar2 = pSVar6.CompareTo(strB);
        } while ((iVar2) != (0));
        pOVar8 = FCGDGEFAHDI.GetUrl();
        ppSVar11 = "í??ì?? ì?´ë¯¸ ë??ì?¼í?? í?¨í?·ì?´ ì??ì?´ì?? ì? í?¨í??ì§? ì??ë?¤. ({0})";
        pSVar6 = UtilityClass.StrFormat(ppSVar11, pOVar8);
        UtilityClass.DeviceTestLogger(pSVar6, string.Empty);
        return false;
    }

    public IEnumerator HttpMessageLoop()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        int iVar3;
        string pSVar4;
        Dictionary<string, object> this_00;
        ICommonChatWebPacket pHVar5;
        Encoding pEVar6;
        object pUVar7;
        byte[] postData;
        WWW pWVar11;
        ChatManager this_01;
        ICommonChatWebPacket pIVar15;
        float fVar17;
        float fVar18;
        float fVar19;

        ICommonChatWebPacket NMAFKPCKELM = null;
        WWW FDAHLKDMMGJ = null;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                this_01 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        break;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        iVar3 = this_01.ELFMMBCFMGH.Count;
                        if ((iVar3) < (1))
                        {
                            this_01.Stop_Messaging();
                            yield break;
                        }
                        pHVar5 = this_01.ELFMMBCFMGH.Peek();
                        NMAFKPCKELM = pHVar5;
                        bVar2 = this_01.CheckNetworkState();
                        if (bVar2)
                        {
                            fVar17 = Time.realtimeSinceStartup;
                            this_01.LABBEOJFELA = fVar17;
                            pEVar6 = Encoding.UTF8;
                            pIVar15 = NMAFKPCKELM;
                            var uVar9 = pIVar15.GetJsonData();
                            postData = pEVar6.GetBytes(uVar9);
                            pIVar15 = NMAFKPCKELM;
                            pSVar4 = pIVar15.GetUrl();
                            pWVar11 = new(pSVar4, postData);
                            this_01.LKJPCJAMNKC = pWVar11;
                            FDAHLKDMMGJ = pWVar11;
                            DKPPOLODFOJ = -(3);
                            bVar2 = this_01.LKJPCJAMNKC.isDone;
                            if (bVar2)
                            {
                                pWVar11 = this_01.LKJPCJAMNKC;
                                DKPPOLODFOJ = 3;
                                HNDLHAEMIJF = pWVar11;
                                yield return HNDLHAEMIJF; continue;
                            }
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        break;
                    case 2:
                        DKPPOLODFOJ = -(3);
                        fVar17 = Time.realtimeSinceStartup;
                        pIVar15 = NMAFKPCKELM;
                        fVar19 = this_01.LABBEOJFELA;
                        fVar18 = pIVar15.GetSecondTimeOut();
                        if (((fVar17) - (fVar19)) <= (fVar18))
                        {
                            bVar2 = this_01.LKJPCJAMNKC.isDone;
                            if (bVar2)
                            {
                                pWVar11 = this_01.LKJPCJAMNKC;
                                DKPPOLODFOJ = 3;
                                HNDLHAEMIJF = pWVar11;
                                yield return HNDLHAEMIJF; continue;
                            }
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        bVar2 = this_01.ELFMMBCFMGH.Contains(NMAFKPCKELM);
                        if (bVar2)
                        {
                            this_01.ELFMMBCFMGH.Dequeue();
                        }
                        this_01.Run_Messaging();
                        if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                        yield break;
                    case 3:
                        DKPPOLODFOJ = -(3);
                        pSVar4 = this_01.LKJPCJAMNKC.error;
                        bVar2 = string.IsNullOrEmpty(pSVar4);
                        if (!(bVar2))
                        {
                            Debug.Log("www error");
                            if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                            yield break;
                        }
                        pSVar4 = this_01.LKJPCJAMNKC.text;
                        this_00 = Json.Deserialize(pSVar4) as Dictionary<string, object>;
                        pSVar4 = Json.Serialize(this_00);
                        pSVar4 = string.Concat("recv data: ", pSVar4);
                        LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                        bVar2 = this_00.ContainsKey("result_code");
                        if (bVar2)
                        {
                            pUVar7 = this_00["result_code"];
                            iVar3 = Convert.ToInt32(pUVar7);
                            if ((iVar3) != (100))
                            {
                                this_01.Stop_Messaging();
                            }
                        }
                        bVar2 = this_00.ContainsKey("result_message");
                        if (bVar2)
                        {
                            pUVar7 = this_00["result_message"];
                            Convert.ToString(pUVar7);
                        }
                        bVar2 = this_00.ContainsKey("server_timestamp");
                        if (bVar2)
                        {
                            pUVar7 = this_00["server_timestamp"];
                            Convert.ToInt64(pUVar7);
                        }
                        pIVar15 = NMAFKPCKELM;
                        pIVar15.OnRecvPacket(this_00);
                        bVar2 = this_01.ELFMMBCFMGH.Contains(NMAFKPCKELM);
                        if (bVar2)
                        {
                            this_01.ELFMMBCFMGH.Dequeue();
                        }
                        if (FDAHLKDMMGJ != null) FDAHLKDMMGJ.Dispose();
                        NMAFKPCKELM = null;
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
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public void ReadWhisper(long CDCDCBCEADI)
    {
        bool bVar1;
        UserInfo this_00;
        UserInfoObj local_f8;

        this_00 = UserInfo.Instance;
        local_f8 = this_00.UserInfoObj;
        if ((local_f8.mUserId) != (CDCDCBCEADI))
        {
            bVar1 = this.JHFGBCJIJLL.ContainsKey(CDCDCBCEADI);
            if (bVar1)
            {
                this.JHFGBCJIJLL.Remove(CDCDCBCEADI);
            }
        }
        return;
    }

    public Action SetNameAction(string NCBKBOGDOJO)
    {
        var userId = NCBKBOGDOJO;
        return () =>
        {
            long iVar1;
            UserInfo this_00;
            NetworkManager this_01;
            HttpData_GetUserInfo this_02;
            UserInfoObj GStack_108;

            iVar1 = long.Parse(userId);
            this_00 = UserInfo.Instance;
            GStack_108 = this_00.UserInfoObj;
            if ((iVar1) != (GStack_108.mUserId))
            {
                this_01 = NetworkManager.Instance;
                iVar1 = long.Parse(userId);
                this_02 = new(iVar1);
                this_01.SendPacket<HttpData_GetUserInfo>(this_02, (CABEIFEDMFA) =>
                {
                    Vector3 value;
                    bool bVar2;
                    int EEMBMICGNJJ;
                    int DMADOBKMJCC;
                    Dictionary<string, object> GDCDAPAAKAG;
                    UIManager this_00;
                    UI_Community_Info_Popup this_01;
                    TableManager this_02;
                    Transform this_03;
                    object pUVar4;
                    string NJOIIICCHFM;
                    float fVar6;
                    UserInfoObj GStack_2b8;

                    bVar2 = CABEIFEDMFA.ContainsKey("user_info");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = CABEIFEDMFA.ContainsKey("representative");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = CABEIFEDMFA.ContainsKey("battle_score");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = CABEIFEDMFA.ContainsKey("guild_name");
                    if (!(bVar2))
                    {
                        return;
                    }
                    GDCDAPAAKAG = CABEIFEDMFA["user_info"] as Dictionary<string, object>;
                    var auStack_1f0 = ServerObjectParser.ParseUserInfoObj(GDCDAPAAKAG);
                    var auStack_128 = auStack_1f0;
                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Community_Info_Popup) as UI_Community_Info_Popup;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    this_02 = TableManager.Instance;
                    bVar2 = this_02.IsBlockedFunctionControl("chat_auto_close_disable");
                    if (bVar2)
                    {
                        bVar2 = this.IsActive();
                        if (bVar2)
                        {
                            this_03 = this_01.transform;
                            fVar6 = 3000.0f;
                            var auStack_1f0_01 = new Vector3(fVar6, 0.0f, -(2.0f));
                            value = auStack_1f0_01;
                            this_03.localPosition = value;
                            auStack_1f0 = auStack_128;
                            pUVar4 = CABEIFEDMFA["representative"];
                            EEMBMICGNJJ = Convert.ToInt32(pUVar4);
                            pUVar4 = CABEIFEDMFA["battle_score"];
                            DMADOBKMJCC = Convert.ToInt32(pUVar4);
                            pUVar4 = CABEIFEDMFA["guild_name"];
                            NJOIIICCHFM = Convert.ToString(pUVar4);
                            if ((this_01) != (null))
                            {
                                GStack_2b8 = auStack_1f0;
                                this_01.Init(GStack_2b8, EEMBMICGNJJ, DMADOBKMJCC, NJOIIICCHFM, UI_Community_Info_Popup.OpenType.Chat, null);
                                return;
                            }
                            return;
                        }
                    }
                    this_03 = this_01.transform;
                    fVar6 = 0.0f;
                    var auStack_1f0_00 = new Vector3(fVar6, 0.0f, -(2.0f));
                    value = auStack_1f0_00;
                    this_03.localPosition = value;
                    auStack_1f0 = auStack_128;
                    pUVar4 = CABEIFEDMFA["representative"];
                    EEMBMICGNJJ = Convert.ToInt32(pUVar4);
                    pUVar4 = CABEIFEDMFA["battle_score"];
                    DMADOBKMJCC = Convert.ToInt32(pUVar4);
                    pUVar4 = CABEIFEDMFA["guild_name"];
                    NJOIIICCHFM = Convert.ToString(pUVar4);
                    if ((this_01) != (null))
                    {
                        GStack_2b8 = auStack_1f0;
                        this_01.Init(GStack_2b8, EEMBMICGNJJ, DMADOBKMJCC, NJOIIICCHFM, UI_Community_Info_Popup.OpenType.Chat, null);
                        return;
                    }
                    return;
                }, true);
            }
            return;
        };
    }

    public bool CheckNetworkState()
    {
        NetworkReachability NVar1;
        NetworkReachability NVar2;
        NVar2 = this.NBHJNBMGHPM;
        NVar1 = Application.internetReachability;
        if ((NVar2) != (NVar1))
        {
            NVar2 = Application.internetReachability;
            this.NBHJNBMGHPM = NVar2;
        }
        return (this.NBHJNBMGHPM) != (0);
    }

    public void Run_Messaging()
    {
        IEnumerator routine;
        this.Stop_Messaging();
        routine = this.HttpMessageLoop();
        this.EJIAAAMNIEO = routine;
        this.StartCoroutine(routine);
        return;
    }

    public void Stop_Messaging()
    {
        if ((this.LKJPCJAMNKC) != (null))
        {
            this.LKJPCJAMNKC.Dispose();
            this.LKJPCJAMNKC = null;
        }
        if ((this.EJIAAAMNIEO) != (null))
        {
            this.StopCoroutine(this.EJIAAAMNIEO);
            this.EJIAAAMNIEO = null;
        }
        this.LABBEOJFELA = 0.0f;
        this.KEPBIBAPLMB = string.Empty;
        return;
    }

    public void AddAlarmToWithdraw()
    {
        Dictionary<string, object> this_00;
        object pUVar1;
        TableManager this_01;
        UserInfo this_02;
        string JBMDFANLJNF;
        ELANGUAGE_TYPE GStack_1dc;
        UserInfoObj GStack_1d8;
        UserInfoObj GStack_108;

        this_00 = new();
        this_00["chat_type"] = 50;
        this_01 = TableManager.Instance;
        pUVar1 = this_01.GetDescription("chat_default_014");
        this_00["message"] = pUVar1;
        this_02 = UserInfo.Instance;
        GStack_1d8 = this_02.UserInfoObj;
        GStack_108 = GStack_1d8;
        GStack_1dc = GStack_108.GetLanguage();
        this_00["lang_code"] = (int)GStack_1dc;
        this_00["nickname"] = String.Empty;
        this_00["userId"] = 0;
        JBMDFANLJNF = Json.Serialize(this_00);
        this.AddHistory(JBMDFANLJNF, CHAT_TYPE.GUILD);
        return;
    }

    public List<HistoryStr> GetHistoryList()
    {
        return this.DPILPBMGPOH;
    }

    public void Req_UserWhisper(string ANHFBLBMMPK, long CHDOKKDHBEI)
    {
        bool bVar1;
        short FFKGAOKGKID;
        Encoding pEVar2;
        byte[] this_00;
        char[] FFKGAOKGKID_00;
        long FFKGAOKGKID_01;
        long FFKGAOKGKID_02;
        long FFKGAOKGKID_03;
        TCPChatClient x;

        pEVar2 = Encoding.UTF8;
        this_00 = pEVar2.GetBytes(ANHFBLBMMPK);
        FFKGAOKGKID_00 = this.EncodeMsg(this_00);
        FFKGAOKGKID = IPAddress.HostToNetworkOrder((short)FFKGAOKGKID_00.Length);
        FFKGAOKGKID_01 = IPAddress.HostToNetworkOrder(this.JOGMCOHGNON);
        FFKGAOKGKID_02 = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        FFKGAOKGKID_03 = IPAddress.HostToNetworkOrder(CHDOKKDHBEI);
        x = this.CJDKBBEHMPP;
        bVar1 = x == null;
        if (bVar1)
        {
            return;
        }
        this.CJDKBBEHMPP.BeginPack(PACKET_ID.USER_WHISPER_REQ);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_01);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_02);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_03);
        this.CJDKBBEHMPP.PackUInt16(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackChars(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public void SendChangeGroup(int EPDMKHIJJIG)
    {
        ELANGUAGE_TYPE GVar1;
        int FFKGAOKGKID;
        UserInfo this_00;
        long FFKGAOKGKID_00;
        long FFKGAOKGKID_01;
        UserInfoObj GStack_1d0;
        UserInfoObj GStack_108;

        this_00 = UserInfo.Instance;
        GStack_1d0 = this_00.UserInfoObj;
        GStack_108 = GStack_1d0;
        GVar1 = GStack_108.GetLanguage();
        FFKGAOKGKID = IPAddress.HostToNetworkOrder((EPDMKHIJJIG) + (((int)GVar1) * (1000)));
        FFKGAOKGKID_00 = IPAddress.HostToNetworkOrder(this.JOGMCOHGNON);
        FFKGAOKGKID_01 = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        this.CJDKBBEHMPP.BeginPack(PACKET_ID.GROUP_CHANGE_REQ);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_01);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public void SendUserChat(string ANHFBLBMMPK)
    {
        short FFKGAOKGKID;
        Encoding pEVar1;
        byte[] this_00;
        char[] FFKGAOKGKID_00;
        long FFKGAOKGKID_01;
        long FFKGAOKGKID_02;

        pEVar1 = Encoding.UTF8;
        this_00 = pEVar1.GetBytes(ANHFBLBMMPK);
        FFKGAOKGKID_00 = this.EncodeMsg(this_00);
        FFKGAOKGKID = IPAddress.HostToNetworkOrder((short)FFKGAOKGKID_00.Length);
        FFKGAOKGKID_01 = IPAddress.HostToNetworkOrder(this.JOGMCOHGNON);
        FFKGAOKGKID_02 = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        this.CJDKBBEHMPP.BeginPack(PACKET_ID.USER_CHAT_REQ);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_01);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_02);
        this.CJDKBBEHMPP.PackUInt16(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackChars(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public void SendUserGuildChat(string ANHFBLBMMPK)
    {
        short FFKGAOKGKID;
        int FFKGAOKGKID_00;
        Encoding pEVar1;
        byte[] this_00;
        char[] FFKGAOKGKID_01;
        long FFKGAOKGKID_02;
        long FFKGAOKGKID_03;

        pEVar1 = Encoding.UTF8;
        this_00 = pEVar1.GetBytes(ANHFBLBMMPK);
        FFKGAOKGKID_01 = this.EncodeMsg(this_00);
        FFKGAOKGKID = IPAddress.HostToNetworkOrder((short)FFKGAOKGKID_01.Length);
        FFKGAOKGKID_02 = IPAddress.HostToNetworkOrder(this.JOGMCOHGNON);
        FFKGAOKGKID_03 = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        FFKGAOKGKID_00 = IPAddress.HostToNetworkOrder(1);
        this.CJDKBBEHMPP.BeginPack(PACKET_ID.USER_GUILD_CHAT_V2_REQ);
        this.CJDKBBEHMPP.PackInt32(FFKGAOKGKID_00);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_02);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID_03);
        this.CJDKBBEHMPP.PackUInt16(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackChars(FFKGAOKGKID_01);
        this.CJDKBBEHMPP.EndPack();
        this.SendPacket();
        return;
    }

    public char[] EncodeMsg(byte[] JBGHJBOMOPG)
    {
        NetworkManager this_00;
        Crypto this_01;
        byte[] inArray;
        string this_02;
        char[] pCVar1;

        this_00 = NetworkManager.Instance;
#if CSDP_BUNDLES_AS_TEXT
        this_02 = Convert.ToBase64String(JBGHJBOMOPG);
#else
        this_01 = this_00.GetDefaultCrypto();
        inArray = this_01.AES128Encrypt(JBGHJBOMOPG);
        this_02 = Convert.ToBase64String(inArray);
#endif
        pCVar1 = this_02.ToCharArray();
        return pCVar1;
    }

    public void GetConnectUser(List<long> CKMNBBEJFLO, Action<List<UserChatInfo>> CLMJEMIFADL)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        UIManager this_01;
        List<long> pLVar4;
        TCPChatClient x;
        List<long> pLVar6;
        float fVar7;
        Action<List<UserChatInfo>> this_03;
        
        var callback = CLMJEMIFADL;
        if ((this.CKBHIJHKPOO) == (false))
        {
            this.IDJCGAOCLPF.Clear();
        }
        var uidList = CKMNBBEJFLO;
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Indicator);
        iVar2 = CKMNBBEJFLO.Count;
        if ((iVar2) < (0x65))
        {
            this_03 = callback;
            bVar1 = false;
        }
        else
        {
            this.MPBPFHKHCHO.Clear();
            uidList = this.MPBPFHKHCHO;
            iVar2 = CKMNBBEJFLO.Count;
            iVar2 = Mathf.Min(100, iVar2);
            pLVar6 = uidList;
            pLVar4 = CKMNBBEJFLO.GetRange(0, iVar2);
            pLVar6.AddRange(pLVar4);
            this.FGGGFONMJLO.Clear();
            pLVar6 = this.FGGGFONMJLO;
            var nextUidList = pLVar6;
            iVar3 = CKMNBBEJFLO.Count;
            pLVar4 = CKMNBBEJFLO.GetRange(iVar2, (iVar3) - (iVar2));
            pLVar6.AddRange(pLVar4);
            this_03 = (GKMEFHBPPKM) =>
            {
                List<long> CKMNBBEJFLO;
                
                var list = GKMEFHBPPKM;
                CKMNBBEJFLO = nextUidList;
                this.GetConnectUser(CKMNBBEJFLO, (FMANOJLPBFB) =>
                {
                    List<UserChatInfo> this_01;

                    this_01 = this.IDJCGAOCLPF;
                    this_01.AddRange(list);
                    var this_00 = callback;
                    this_00.Invoke(this.IDJCGAOCLPF);
                    return;
                });
                return;
            };
            bVar1 = true;
        }
        this.IMKKGHMOJCE = this_03;
        this.CKBHIJHKPOO = bVar1;
        fVar7 = Time.realtimeSinceStartup;
        this.JCLLMKIDJEM = fVar7;
        bVar1 = this.IsAlived;
        if (bVar1)
        {
            x = this.CJDKBBEHMPP;
            bVar1 = x != null;
            if (bVar1)
            {
                this.SendUserInfoList(uidList);
                return;
            }
        }
        this.NCKKHMBCJEL = () => this.GetConnectUser(uidList, callback);
        this.ReConnect(true);
        return;
    }

    public WhisperTimeStamp GetWhisperTimeStampInfo(long NCBKBOGDOJO)
    {
        bool bVar1;
        bVar1 = this.AJPMPBHBDLC.ContainsKey(NCBKBOGDOJO);
        if (!(bVar1))
        {
            return new();
        }
        return this.AJPMPBHBDLC[NCBKBOGDOJO];
    }

    public void SendUserInfoList(List<long> OLBPDOJCLMM)
    {
        int iVar1;
        long FFKGAOKGKID;
        long iVar2;
        long iVar3;
        TCPChatClient this_00;
        int iVar4;

        iVar3 = this.JOGMCOHGNON;
        iVar3 = IPAddress.HostToNetworkOrder(iVar3);
        FFKGAOKGKID = IPAddress.HostToNetworkOrder(this.BPBMBIBLEDL);
        iVar4 = 0;
        while (true)
        {
            iVar1 = OLBPDOJCLMM.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            iVar2 = OLBPDOJCLMM[iVar4];
            iVar2 = IPAddress.HostToNetworkOrder(iVar2);
            OLBPDOJCLMM[iVar4] = iVar2;
            iVar4 = (iVar4) + (1);
        }
        iVar1 = OLBPDOJCLMM.Count;
        iVar1 = IPAddress.HostToNetworkOrder(iVar1);
        this.CJDKBBEHMPP.BeginPack(PACKET_ID.USER_INFO_LIST_REQ);
        this.CJDKBBEHMPP.PackInt64(iVar3);
        this.CJDKBBEHMPP.PackInt64(FFKGAOKGKID);
        this.CJDKBBEHMPP.PackInt32(iVar1);
        iVar4 = 0;
        while (true)
        {
            iVar1 = OLBPDOJCLMM.Count;
            this_00 = this.CJDKBBEHMPP;
            if ((iVar1) <= (iVar4))
            {
                this_00.EndPack();
                this.SendPacket();
                return;
            }
            iVar3 = OLBPDOJCLMM[iVar4];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.PackInt64(iVar3);
            iVar4 = (iVar4) + (1);
        }
    }

    public void LoadUserWhisper(long NCBKBOGDOJO, Action CLMJEMIFADL)
    {
        bool bVar1;
        WhisperTimeStamp CStack_60;

        this.MLGGBJFANOP = CLMJEMIFADL;
        bVar1 = this.EKGPKBJOIPC.ContainsKey(NCBKBOGDOJO);
        if (bVar1)
        {
            bVar1 = this.EKGPKBJOIPC.ContainsKey(NCBKBOGDOJO);
            if ((!(bVar1)) || this.GetWhisperTimeStampInfo(NCBKBOGDOJO).message_count < 1)
            {
                CStack_60 = this.GetWhisperTimeStampInfo(NCBKBOGDOJO);
                if ((0) < (CStack_60.message_count))
                {
                    this.ReqWhisperTimeStamp();
                }
                return;
            }
        }
        this.ReqWhisperHistory(NCBKBOGDOJO);
        CStack_60 = this.GetWhisperTimeStampInfo(NCBKBOGDOJO);
        if ((0) < (CStack_60.message_count))
        {
            this.ReqWhisperTimeStamp();
        }
        return;
    }

    public void ReqWhisperHistory(long MGCNHEGOBGH)
    {
        string iVar1;
        bool bVar2;
        TableManager this_00;
        string pSVar3;
        Dictionary<string, object> this_01;
        List<Dictionary<string, object>> value;
        Dictionary<string, object> this_02;
        CommonChatWebPacket this_04;
        long iVar6;

        this_00 = TableManager.Instance;
        var DEIHIEHAEBC = this_00.GetUrl(GameDefine.COMMON_CHAT_REQ_PACKET.REQ_WHISPER_HISTORY);
        bVar2 = DEIHIEHAEBC == String.Empty;
        if (bVar2)
        {
            pSVar3 = string.Format("url is empty : {0}", 2);
            LogClass.DebugLog(pSVar3, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        else
        {
            iVar1 = this.NPKIENNJJDE.mLoginKey;
            iVar6 = this.JOGMCOHGNON;
            this_01 = new();
            this_01.Add("other_user_id", MGCNHEGOBGH);
            this_01.Add("show_type", 2);
            this_01.Add("begin_timestamp", 0);
            this_01.Add("show_count", 50);
            value = new();
            value.Add(this_01);
            this_02 = new();
            this_02["game_server_name"] = this.NPKIENNJJDE.mGameServerName;
            this_02["channel_user_id"] = iVar6;
            this_02["login_key"] = iVar1;
            this_02["other_user_id_list"] = value;
            this.ClearUserWhisperChat(MGCNHEGOBGH);
            pSVar3 = Json.Serialize(this_02);
            this_04 = new(pSVar3, DEIHIEHAEBC, this.ParseWhisperHistory);
            this.SendCommonChatWebPacket(this_04, null);
        }
        return;
    }

    public void ClearUserWhisperChat(long NCBKBOGDOJO)
    {
        int index;
        HistoryStr local_218;
        if ((this.DPILPBMGPOH) != (null))
        {
            index = this.DPILPBMGPOH.Count;
            while (true)
            {
                index = (index) + (-(1));
                if ((index) < (0))
                {
                    return;
                }
                if ((this.DPILPBMGPOH) == (null))
                {
                    break;
                }
                local_218 = this.DPILPBMGPOH[index];
                if ((local_218.type) == CHAT_TYPE.WHISPHER)
                {
                    local_218 = this.DPILPBMGPOH[index];
                    if ((local_218.userID) == (NCBKBOGDOJO))
                    {
                        this.DPILPBMGPOH.RemoveAt(index);
                    }
                }
            }
        }
    }

    public void ParseWhisperHistory(Dictionary<string, object> HHHAAPFAKPI)
    {
        bool bVar2;
        int iVar3;
        Crypto this_00;
        List<object> this_01;
        Dictionary<string, object> pDVar4;
        List<object> this_02;
        List<MessageInfo> this_03;
        object pUVar5;
        byte[] pBVar6;
        Encoding pEVar7;
        string json;
        long piVar8;
        int index;
        int index_00;
        long key;
        Dictionary<long, bool> this_04;

        if ((HHHAAPFAKPI) == (null))
        {
            return;
        }
        this_00 = new();
        this_00.Init();
        this_01 = HHHAAPFAKPI["info"] as List<object>;
        index = 0;
        do
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            pDVar4 = this_01[index] as Dictionary<string, object>;
            this_02 = pDVar4["message_list"] as List<object>;
            this_03 = new();
            index_00 = 0;
            key = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (index_00))
                {
                    break;
                }
                pDVar4 = this_02[index_00] as Dictionary<string, object>;
                pUVar5 = pDVar4["type"];
                //Builtin_Cast(pUVar5, Int64__TypeInfo);
                pUVar5 = pDVar4["timestamp"];
                //Builtin_Cast(pUVar5, Int64__TypeInfo);
                pUVar5 = pDVar4["chat_msg"];
                pBVar6 = Convert.FromBase64String((string)pUVar5);
#if !CSDP_BUNDLES_AS_TEXT
                pBVar6 = this_00.AES128Decrypt(pBVar6);
#endif
                pEVar7 = Encoding.UTF8;
                var pMVar9 = pBVar6.Length;
                json = pEVar7.GetString(pBVar6, 0, pMVar9);
                pDVar4 = Json.Deserialize(json) as Dictionary<string, object>;
                pUVar5 = pDVar4["whisper_id"];
                piVar8 = (long)pUVar5;
                key = piVar8;
                this.AddHistory(json, CHAT_TYPE.WHISPHER);
                bVar2 = this.EKGPKBJOIPC.ContainsKey(key);
                this_04 = this.EKGPKBJOIPC;
                if (bVar2)
                {
                    this_04[key] = true;
                }
                else
                {
                    this_04.Add(key, true);
                }
                index_00 = (index_00) + (1);
            }
            if ((this.MLGGBJFANOP) != (null))
            {
                this.MLGGBJFANOP.Invoke();
                this.ReadWhisper(key);
            }
            this.MLGGBJFANOP = null;
            index = (index) + (1);
        } while (true);
    }

    public void ChatDisconnect()
    {
        this.KFKPBDBNEDG = 0;
        this.Clear();
        return;
    }

}