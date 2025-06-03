using System;
using System.Collections.Generic;
using System.Net.Sockets;

public class TCPRealTimePVPClient : UnityEngine.Object
{
    public static readonly string RandomSeed;
    public static readonly string Stage;
    public static readonly string SetFirstTurn;
    public static readonly string MatchingInfo;
    public static readonly string CharInfo;
    public static readonly string BattlePartyInfo;
    public static readonly string BattleContinue;
    public static readonly string DungeonLoadingComplete;
    public static readonly string NotifyBattleDecideEnd;
    public static readonly string NotifyMoveDecideEnd;
    public static readonly string NotifyTurnEnd;
    public static readonly string NotifyBattleGiveUp;
    public static readonly string SetNextCurrentSkillPatternIndex;
    protected long KHGLHAHCALJ;
    protected float CEKICOHLFAE;
    protected Dictionary<string, TcpReceive> DDJMKFEDEPG;
    protected Dictionary<string, ProtoReceive> JFKALDCDDPB;
    protected ObscuredString EDEJBNGDAPI;
    protected ObscuredInt HKKBNFNHBKI;
    protected const int PHGNANIKKKF = 20;
    protected const int CHFCLKHAKOG = 2;
    protected int JFKHOOIMNEP;
    protected const int AFCBOGBKBKD = 4;
    private byte[] ACAGKNLDFNJ;
    protected string PHEAINKOBAG;
    protected Socket KLBNPONGHFM;
    private byte[] MGLFGECKILF;
    private byte[] DKIGNOGGGAL;
    protected List<TCPRealTimePVPData> CKHAGBNGNCP;
    protected List<TCPRealTimePVPData> EHOGLKFPPAC;
    protected LockedBuffer OMDGGKGCKKI;
    protected List<ReceiveMessageInfo> NABJJFKINBE;
    protected List<ProtoBufInfo> AKCLDFAEJNP;
    protected List<Dictionary<string, object>> OIGALFCLMBK;
    protected int IKPLLHNOJBP;
    protected LockedQueue<object> ANBJIOCIJAH;
    protected int GNCCCIDPCOM;
    protected float NOBPPILNMHP;
    protected Crypto EDGCFKEPJNP;

    public struct ReceiveMessageInfo
    {
        public short mHeader;
        public string mJson;
    }

    public delegate void TcpReceive(Dictionary<string, object> GDCDAPAAKAG);
    public delegate void ProtoReceive(byte[] DAAGHJBNAKD);

    public void OnDestroy()
    {
        this.Disconnect();
        return;
    }

    public virtual void Init()
    {
        throw new NotImplementedException();
    }

    public virtual void OnApplicationQuit()
    {
        this.Disconnect();
    }

    public virtual void Connect()
    {
        throw new NotImplementedException();
    }

    public virtual void ConnectSucceed()
    {
        throw new NotImplementedException();
    }

    public virtual void ConnectFailed()
    {
        throw new NotImplementedException();
    }

    public virtual void Disconnect()
    {
        throw new NotImplementedException();
    }

    public virtual void OnUpdateHeartBeat()
    {
        throw new NotImplementedException();
    }

    public virtual void OnUpdateJsonDataQueue()
    {
        throw new NotImplementedException();
    }

    public virtual void ReceiveMessageQueueProcess(ProtoBufInfo LGEDPFNEGJK)
    {
        throw new NotImplementedException();
    }

    public virtual void ReceiveMessageQueueProcess(short NPDJHAFFJIP, string HMMFDOGEBAH)
    {
        throw new NotImplementedException();
    }

    public TCPRealTimePVPClient()
    {
        byte[] pBVar1;
        string pSVar2;
        LockedBuffer this_00;
        Crypto this_01;
        Guid local_30;

        local_30 = new();
        this.KHGLHAHCALJ = 3;
        this.JFKHOOIMNEP = 2;
        pBVar1 = new byte[4];
        this.ACAGKNLDFNJ = pBVar1;
        local_30 = Guid.NewGuid();
        pSVar2 = local_30.ToString();
        this.PHEAINKOBAG = pSVar2;
        pBVar1 = new byte[2];
        this.MGLFGECKILF = pBVar1;
        this_00 = new(0x400000);
        this.OMDGGKGCKKI = this_00;
        this_01 = new();
        this.EDGCFKEPJNP = this_01;
    }

    static TCPRealTimePVPClient()
    {
        RandomSeed = "RandomSeed";
        Stage = "Stage";
        SetFirstTurn = "SetFirstTurn";
        MatchingInfo = "MatchingInfo";
        CharInfo = "CharInfo";
        BattlePartyInfo = "BattlePartyInfo";
        BattleContinue = "BattleContinue";
        DungeonLoadingComplete = "DungeonLoadingComplete";
        NotifyBattleDecideEnd = "NotifyBattleDecideEnd";
        NotifyMoveDecideEnd = "NotifyMoveDecideEnd";
        NotifyTurnEnd = "NotifyTurnEnd";
        NotifyBattleGiveUp = "NotifyBattleGiveUp";
        SetNextCurrentSkillPatternIndex = "SetNextCurrentSkillPatternIndex";
    }
}