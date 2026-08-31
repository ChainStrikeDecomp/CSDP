using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading;

public class TCPRealTimePVPClient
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
        bool bVar1;
        Dictionary<string, TcpReceive> this_00;
        Dictionary<string, ProtoReceive> this_01;
        List<TCPRealTimePVPData> pLVar2;
        List<ReceiveMessageInfo> this_02;
        List<ProtoBufInfo> this_03;
        List<Dictionary<string, object>> this_04;
        LockedQueue<object> this_05;
        byte[] pBVar3;
        int iVar4;

        this_00 = new();
        this.DDJMKFEDEPG = this_00;
        this_01 = new();
        this.JFKALDCDDPB = this_01;
        pLVar2 = new();
        this.CKHAGBNGNCP = pLVar2;
        pLVar2 = new();
        this.EHOGLKFPPAC = pLVar2;
        this_02 = new();
        this.NABJJFKINBE = this_02;
        this_03 = new();
        this.AKCLDFAEJNP = this_03;
        this_04 = new();
        this.OIGALFCLMBK = this_04;
        bVar1 = EditorGameOption.IsShowLog;
        if (bVar1)
        {
            this_05 = new();
            this.ANBJIOCIJAH = this_05;
        }
        Interlocked.Exchange(ref this.KHGLHAHCALJ, 3);
        this.OMDGGKGCKKI.Clear();
        this.NOBPPILNMHP = 0.0f;
        this.IKPLLHNOJBP = 0;
        bVar1 = EditorGameOption.IsReplayMode;
        if (bVar1)
        {
            iVar4 = 4;
            this.JFKHOOIMNEP = 4;
        }
        else
        {
            iVar4 = this.JFKHOOIMNEP;
        }
        pBVar3 = new byte[iVar4];
        this.DKIGNOGGGAL = pBVar3;
        this.EDGCFKEPJNP.Init();
        this.InitProtoFunction();
        return;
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
        UIManager this_00;
        RealTimePvPManager this_01;
        LockedQueue<object> this_02;
        string pSVar1;

        this_02 = this.ANBJIOCIJAH;
        if ((this_02) != (null))
        {
            pSVar1 = this.PHEAINKOBAG;
            pSVar1 = UtilityClass.StrFormatThreadSafe("PvpClient.guid:{0} Base TCP Disconnect", pSVar1);
            this_02.Add(pSVar1);
        }
        this.OIGALFCLMBK.Clear();
        this.IKPLLHNOJBP = 0;
        this.NABJJFKINBE.Clear();
        this.AKCLDFAEJNP.Clear();
        this.CKHAGBNGNCP.Clear();
        this.EHOGLKFPPAC.Clear();
        this.GNCCCIDPCOM = 0;
        this.OMDGGKGCKKI.Clear();
        this.SocketEnd();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Arena_Matching);
        this_01 = RealTimePvPManager.Instance;
        this_01.HideArenaBlock();
        return;
    }

    public void SocketEnd()
    {
        LockedQueue<object> this_00;
        string IPJKHGDPJFJ;
        if (((this.KLBNPONGHFM) != (null)) && KLBNPONGHFM.Connected)
        {
            this.KLBNPONGHFM.Shutdown(SocketShutdown.Both);
        }
        this_00 = this.ANBJIOCIJAH;
        this.KLBNPONGHFM = null;
        if ((this_00) != (null))
        {
            IPJKHGDPJFJ = this.PHEAINKOBAG;
            this_00.Add(UtilityClass.StrFormatThreadSafe("PvpClient.guid:{0} Base TCP Socket Shutdown", IPJKHGDPJFJ));
            this.OnUpdateLogQueue();
            this.ANBJIOCIJAH.Clear();
        }
        Interlocked.Exchange(ref this.KHGLHAHCALJ, 3);
        return;
    }

    public void OnUpdateLogQueue()
    {
        object[] pOVar1;
        object message;
        int uVar3;

        if ((this.ANBJIOCIJAH) != (null))
        {
            pOVar1 = this.ANBJIOCIJAH.Splice();
            uVar3 = 0;
            while (true)
            {
                if ((pOVar1.Length) <= (uVar3))
                {
                    break;
                }
                message = pOVar1[uVar3];
                LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TCP, 0, null);
                uVar3 = (uVar3) + (1);
            }
        }
        return;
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

    public void InitProtoFunction()
    {
        Dictionary<string, ProtoReceive> this_00;

        this_00 = this.JFKALDCDDPB;
        this_00["ProtoLoginRep"] = ProtoLoginRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoMatchStartRep"] = ProtoMatchStartRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoMatchStopRep"] = ProtoMatchStopRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoRandomSeedReq"] = ProtoRandomSeedReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoRandomSeedRep"] = ProtoRandomSeedRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoGameStart"] = ProtoGameStart;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoCharacterInfoReq"] = ProtoCharacterInfoReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoCharacterInfoRep"] = ProtoCharacterInfoRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoDungeonLoadingCompleteReq"] = ProtoDungeonLoadingCompleteReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoLeaveBattleUser"] = ProtoLeaveBattleUser;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyBattleDecideEndReq"] = ProtoNotifyBattleDecideEndReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyBattleDecideEndRep"] = ProtoNotifyBattleDecideEndRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyMoveDecideEndReq"] = ProtoNotifyMoveDecideEndReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyMoveDecideEndRep"] = ProtoNotifyMoveDecideEndRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyTurnEndReq"] = ProtoNotifyTurnEndReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyTurnEndRep"] = ProtoNotifyTurnEndRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyBattleGiveUpReq"] = ProtoNotifyBattleGiveUpReq;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoNotifyBattleGiveUpRep"] = ProtoNotifyBattleGiveUpRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoCheckDataRep"] = ProtoCheckDataRep;
        this_00 = this.JFKALDCDDPB;
        this_00["ProtoBattleEndRep"] = ProtoBattleEndRep;
        return;
    }

    private void ProtoBattleEndRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoCheckDataRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyBattleGiveUpRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyBattleGiveUpReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyTurnEndRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyTurnEndReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyMoveDecideEndRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyMoveDecideEndReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyBattleDecideEndRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoNotifyBattleDecideEndReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoLeaveBattleUser(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoDungeonLoadingCompleteReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoCharacterInfoRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoCharacterInfoReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoGameStart(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoRandomSeedRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoRandomSeedReq(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoMatchStopRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoMatchStartRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    private void ProtoLoginRep(byte[] DAAGHJBNAKD)
    {
        throw new NotImplementedException();
    }

    public void Send(TCPRealTimePVPData ACDGBFAHHAO)
    {
        this.CKHAGBNGNCP.Add(ACDGBFAHHAO);
        return;
    }

    public void OnApplicationPause(bool PHFCNFINDBI)
    {
        bool bVar1;
        string pSVar2;
        UIManager this_00;
        BaseSubUI x;
        string str1;
        bool acStack_24;

        acStack_24 = PHFCNFINDBI;
        str1 = this.PHEAINKOBAG;
        pSVar2 = Inlined.FUN_01240194(acStack_24);
        pSVar2 = string.Concat("PvpClient.guid: ", str1, "[TcpManager] Called OnApplicationPause : ", pSVar2);
        LogClass.DebugLog(pSVar2, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        if (acStack_24)
        {
            this_00 = UIManager.Instance;
            x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Arena_Matching);
            bVar1 = x != null;
            if (bVar1)
            {
                this.Disconnect();
            }
        }
        return;
    }

    internal void SetReplayData(byte[] dJAGLOHJFKI)
    {
        throw new NotImplementedException();
    }

    internal void SetCryptoKey(string pOHLJIFLMCP)
    {
        throw new NotImplementedException();
    }
}