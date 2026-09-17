using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System;
using UnityEngine;
using System.Threading;
using static TCPDefine;
using System.Linq;
using System.Text;

public class TCPChatClient : MonoBehaviour
{
    private const int KGMJIPMMNOC = 4096;
    private const int MCEFDPGOIHA = 2;
    private const int AIMDDOECHPB = 2;
    private const int AFCBOGBKBKD = 4;
    public Action<byte[]> mOnReceiveEventHandler;
    public Action mOnConnectedAction;
    private TcpClient CJDKBBEHMPP;
    private BinaryReader DKGDIMJEPOK;
    private BinaryWriter HGLHPJJMGCD;
    private BinaryReader JNJBMBLMGNC;
    private TCPDefine.ChatServerInfoStr NPKIENNJJDE;
    protected List<object> ANBJIOCIJAH;
    private IPAddress GDMFDEPNDII;
    private bool _CPJFEBFEEMN_k__BackingField;

    public bool IsConnected
    {
        get
        {
            if (CJDKBBEHMPP != null)
            {
                return CJDKBBEHMPP.Connected;
            }
            return false;
        }
    }

    public void DisConnect()
    {
        if ((this.CJDKBBEHMPP) != (null))
        {
            this.CJDKBBEHMPP.Close();
            this.ANBJIOCIJAH.Clear();
            this.Release();
            return;
        }
        return;
    }


    public void Update()
    {
        int uVar1;
        int iVar3;
        bool bVar4;
        short iVar5;
        long iVar6;
        Stream plVar7;
        byte[] uVar8;
        BinaryReader pBVar9;
        byte[] obj;

        if ((this._CPJFEBFEEMN_k__BackingField) == (false))
        {
            return;
        }
        if ((this.CJDKBBEHMPP) == (null))
        {
            return;
        }
        bVar4 = this.CJDKBBEHMPP.Connected;
        if (!(bVar4))
        {
            return;
        }
        bVar4 = Monitor.TryEnter(this.DKGDIMJEPOK);
        if (!(bVar4))
        {
            this.OnUpdateLogQueue();
            return;
        }
        pBVar9 = this.DKGDIMJEPOK;
        plVar7 = pBVar9.BaseStream;
        iVar6 = plVar7.Length;
        if ((iVar6) < (2))
        {
            obj = null;
            bVar4 = true;
        }
        else
        {
            plVar7.Position = 0;
            pBVar9 = this.DKGDIMJEPOK;
            iVar5 = pBVar9.ReadInt16();
            iVar5 = IPAddress.NetworkToHostOrder(iVar5);
            iVar3 = iVar5;
            if ((iVar6) < (iVar3))
            {
                plVar7.Position = iVar6;
                obj = null;
                bVar4 = true;
                Monitor.Exit(this.DKGDIMJEPOK);
                if (bVar4)
                {
                    return;
                }
                if (((obj) != (null)) && ((this.mOnReceiveEventHandler) != (null)))
                {
                    this.mOnReceiveEventHandler.Invoke(obj);
                }
                this.OnUpdateLogQueue();
                return;
            }
            if ((iVar3) < (2))
            {
                obj = null;
                bVar4 = true;
                Monitor.Exit(this.DKGDIMJEPOK);
                if (bVar4)
                {
                    return;
                }
                if (((obj) != (null)) && ((this.mOnReceiveEventHandler) != (null)))
                {
                    this.mOnReceiveEventHandler.Invoke(obj);
                }
                this.OnUpdateLogQueue();
                return;
            }
            pBVar9 = this.DKGDIMJEPOK;
            obj = pBVar9.ReadBytes((iVar3) - (2));
            uVar1 = (int)(iVar6 - iVar3 & (iVar6 - iVar3 >> 0x1f ^ 0xffffffffU));
            if ((0) < (uVar1))
            {
                pBVar9 = this.DKGDIMJEPOK;
                uVar8 = pBVar9.ReadBytes(uVar1);
                plVar7.Position = 0;
                plVar7.Write(uVar8, 0, uVar1);
            }
            plVar7.SetLength(uVar1);
            bVar4 = false;
        }
        Monitor.Exit(this.DKGDIMJEPOK);
        if (bVar4)
        {
            return;
        }
        if (((obj) != (null)) && ((this.mOnReceiveEventHandler) != (null)))
        {
            this.mOnReceiveEventHandler.Invoke(obj);
        }
        this.OnUpdateLogQueue();
        return;
    }

    public void OnUpdateLogQueue()
    {
        int iVar1;
        object message;

        while (true)
        {
            iVar1 = this.ANBJIOCIJAH.Count;
            if ((iVar1) < (1))
            {
                return;
            }
            message = this.ANBJIOCIJAH[0];
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            if ((this.ANBJIOCIJAH) == (null))
            {
                break;
            }
            this.ANBJIOCIJAH.RemoveAt(0);
        }
    }

    public void Release()
    {
        Destroy(this);
        return;
    }


    public void BeginPack(TCPDefine.PACKET_ID LDNGEAKKJFC)
    {
        short uVar3;
        MemoryStream plVar4;
        BinaryWriter pBVar5;

        if (((this.CJDKBBEHMPP) == (null)) || !CJDKBBEHMPP.Connected)
        {
            return;
        }
        pBVar5 = this.HGLHPJJMGCD;
        plVar4 = pBVar5.BaseStream as MemoryStream;
        plVar4.SetLength(0);
        pBVar5 = this.HGLHPJJMGCD;
        if ((pBVar5) != (null))
        {
            pBVar5.Seek(0, 0);
            pBVar5 = this.HGLHPJJMGCD;
            pBVar5.Write((short)0);
            pBVar5 = this.HGLHPJJMGCD;
            uVar3 = IPAddress.HostToNetworkOrder((short) LDNGEAKKJFC);
            if ((pBVar5) != (null))
            {
                pBVar5.Write(uVar3);
                return;
            }
        }
    }

    public void EndPack()
    {
        short host;
        short uVar3;
        MemoryStream plVar4;
        BinaryWriter pBVar5;
        if (((this.CJDKBBEHMPP) == (null)) || !CJDKBBEHMPP.Connected)
        {
            return;
        }
        pBVar5 = this.HGLHPJJMGCD;
        plVar4 = pBVar5.BaseStream as MemoryStream;
        pBVar5 = this.HGLHPJJMGCD;
        pBVar5.Seek(0, 0);
        pBVar5 = this.HGLHPJJMGCD;
        if ((plVar4) != (null))
        {
            host = (short) plVar4.Length;
            uVar3 = IPAddress.HostToNetworkOrder(host);
            if ((pBVar5) != (null))
            {
                pBVar5.Write(uVar3);
                return;
            }
        }
    }

    public void PackChars(char[] FFKGAOKGKID)
    {
        BinaryWriter pBVar1;
        pBVar1 = this.HGLHPJJMGCD;
        pBVar1.Write(FFKGAOKGKID);
        return;
    }

    public void PackUInt16(short FFKGAOKGKID)
    {
        BinaryWriter pBVar1;
        pBVar1 = this.HGLHPJJMGCD;
        pBVar1.Write(FFKGAOKGKID);
        return;
    }

    public void PackInt64(long FFKGAOKGKID)
    {
        BinaryWriter pBVar1;
        pBVar1 = this.HGLHPJJMGCD;
        pBVar1.Write(FFKGAOKGKID);
        return;
    }

    public void PackInt32(int FFKGAOKGKID)
    {
        BinaryWriter pBVar1;
        pBVar1 = this.HGLHPJJMGCD;
        pBVar1.Write(FFKGAOKGKID);
        return;
    }

    public void SendPacket()
    {
        NetworkStream pNVar3;
        MemoryStream plVar4;
        byte[] uVar5;
        long uVar6;
        BinaryWriter pBVar7;

        if (((this.CJDKBBEHMPP) == (null)) || !CJDKBBEHMPP.Connected)
        {
            return;
        }
        pNVar3 = this.CJDKBBEHMPP.GetStream();
        pBVar7 = this.HGLHPJJMGCD;
        if ((pBVar7) != (null))
        {
            plVar4 = pBVar7.BaseStream as MemoryStream;
            if ((plVar4) != (null))
            {
                uVar5 = plVar4.GetBuffer();
                uVar6 = plVar4.Length;
                if ((pNVar3) != (null))
                {
                    pNVar3.BeginWrite(uVar5, 0, (int) uVar6, OnSendCallback, uVar5);
                    return;
                }
            }
        }
    }

    private void OnSendCallback(IAsyncResult NOOCCCJJMLB)
    {
        if (CJDKBBEHMPP != null && CJDKBBEHMPP.Connected)
        {
            CJDKBBEHMPP.GetStream().EndWrite(NOOCCCJJMLB);
        }
    }

    public void Connect()
    {
        int port;
        LingerOption this_00;
        IPAddress address;
        TcpClient this_02;
        string iStack_48;
        int iStack_44;
        int iStack_38;
        int iStack_34;

        if ((this._CPJFEBFEEMN_k__BackingField) != (false))
        {
            iStack_34 = this.NPKIENNJJDE.mResult;
            string.Concat("[Connect] Result : ", iStack_34.ToString());
            iStack_38 = this.NPKIENNJJDE.mGameServerID;
            string.Concat("[Connect] ID : ", iStack_38.ToString());
            string.Concat("[Connect] IP : ", this.NPKIENNJJDE.mServerIP);
            iStack_44 = this.NPKIENNJJDE.mPort;
            string.Concat("[Connect] PORT : ", iStack_44.ToString());
            iStack_48 = this.NPKIENNJJDE.mLoginKey;
            string.Concat("[Connect] LoginKey : ", iStack_48.ToString());
            this_00 = new(true, 0);
            this.CJDKBBEHMPP.LingerState = this_00;
            this_02 = this.CJDKBBEHMPP;
            address = this.GDMFDEPNDII;
            port = this.NPKIENNJJDE.mPort;
            this_02.BeginConnect(address, port, OnConnected, null);
            string.Concat("[Chat] BeginConnect ip : ", this.GDMFDEPNDII);
        }
        return;
    }

    public void OnConnected(IAsyncResult NOOCCCJJMLB)
    {
        this.ANBJIOCIJAH.Add("OnConnect");
        this.CJDKBBEHMPP.EndConnect(NOOCCCJJMLB);
        if ((this.mOnConnectedAction) != (null))
        {
            NOOCCCJJMLB = null;
            this.mOnConnectedAction.Invoke();
        }
        this.BeginRecv();
        return;
    }

    public void BeginRecv()
    {
        NetworkStream pNVar3;
        MemoryStream plVar4;
        byte[] uVar5;
        int uVar6;
        BinaryReader pBVar7;

        if (((this.CJDKBBEHMPP) == (null)) || !CJDKBBEHMPP.Connected)
        {
            return;
        }
        pNVar3 = this.CJDKBBEHMPP.GetStream();
        pBVar7 = this.JNJBMBLMGNC;
        if ((pBVar7) != (null))
        {
            plVar4 = pBVar7.BaseStream as MemoryStream;
            uVar5 = plVar4.GetBuffer();
            uVar6 = plVar4.Capacity;
            if ((pNVar3) != (null))
            {
                pNVar3.BeginRead(uVar5, 0, uVar6, OnReadCallback, uVar5);
                return;
            }
        }
    }

    public void OnReadCallback(IAsyncResult NOOCCCJJMLB)
    {
        bool bVar1;
        int uVar2;
        NetworkStream pNVar3;
        MemoryStream plVar4;
        byte[] uVar5;
        string message;
        BinaryReader obj;
        BinaryReader pBVar6;
        int uStack_48;
        int uStack_44;
        bool abStack_34;

        abStack_34 = false;
        bVar1 = this.CJDKBBEHMPP.Connected;
        if (bVar1)
        {
            pNVar3 = this.CJDKBBEHMPP.GetStream();
            uVar2 = pNVar3.EndRead(NOOCCCJJMLB);
            if ((0) < (uVar2))
            {
                if ((0x1000) < (uVar2))
                {
                    uStack_44 = uVar2;
                    uStack_48 = 0x1000;
                    message = string.Format("recv packet size too bigger({0}bytes) than MAX_PACK_SIZE({1}bytes)", uStack_44, uStack_48);
                    throw new Exception(message);
                }
                obj = this.DKGDIMJEPOK;
                abStack_34 = false;
                Monitor.Enter(obj, ref abStack_34);
                pBVar6 = this.JNJBMBLMGNC;
                plVar4 = pBVar6.BaseStream as MemoryStream;
                plVar4.Position = 0;
                pBVar6 = this.JNJBMBLMGNC;
                uVar5 = pBVar6.ReadBytes(uVar2);
                pBVar6 = this.DKGDIMJEPOK;
                plVar4 = pBVar6.BaseStream as MemoryStream;
                plVar4.Write(uVar5, 0, uVar2);
                if (abStack_34 != (false))
                {
                    Monitor.Exit(obj);
                }
            }
            this.BeginRecv();
        }
        return;
    }


    public bool Initialize(ChatServerInfoStr OLPFONMJOEE)
    {
        IPAddress address;
        string iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        bool bVar8;
        AddressFamily family;
        bool uVar9;
        string pSVar10;
        IPHostEntry this_00;
        IPAddress[] pIVar11;
        TcpClient this_01;
        MemoryStream pMVar13;
        BinaryReader pBVar14;
        BinaryWriter this_02;
        MemoryStream plVar15;
        List<object> this_03;
        IPAddress this_04;
        string pSVar17;
        string pSVar18;
        bool auStack_34;

        auStack_34 = false;
        uVar9 = Inlined.FUN_01967254(OLPFONMJOEE);
        if (!uVar9)
        {
            return false;
        }
        pSVar17 = OLPFONMJOEE.mServerDNS;
        pSVar10 = OLPFONMJOEE.mServerIP;
        iVar2 = OLPFONMJOEE.mLoginKey;
        iVar3 = OLPFONMJOEE.mWaitSeconds;
        iVar4 = OLPFONMJOEE.mPort;
        iVar5 = OLPFONMJOEE.mGameServerID;
        pSVar18 = OLPFONMJOEE.mMessage;
        iVar6 = OLPFONMJOEE.mResult;
        this.NPKIENNJJDE.mGameServerName = OLPFONMJOEE.mGameServerName;
        this.NPKIENNJJDE.mLoginKey = iVar2;
        this.NPKIENNJJDE.mWaitSeconds = iVar3;
        this.NPKIENNJJDE.mPort = iVar4;
        this.NPKIENNJJDE.mGameServerID = iVar5;
        this.NPKIENNJJDE.mServerDNS = pSVar17;
        this.NPKIENNJJDE.mServerIP = pSVar10;
        this.NPKIENNJJDE.mMessage = pSVar18;
        this.NPKIENNJJDE.mResult = iVar6;
        auStack_34 = Socket.OSSupportsIPv6;
        pSVar10 = Inlined.FUN_01240194(auStack_34);
        string.Concat("OS IPv6 Enable : ", pSVar10);
        pSVar10 = OLPFONMJOEE.mServerDNS;
        bVar8 = IPAddress.TryParse(pSVar10, out this.GDMFDEPNDII);
        if (bVar8)
        {
            this_04 = this.GDMFDEPNDII;
        }
        else
        {
            pSVar10 = OLPFONMJOEE.mServerDNS;
            this_00 = Dns.GetHostEntry(pSVar10);
            pIVar11 = this_00.AddressList;
            this_04 = pIVar11[0];
            this.GDMFDEPNDII = this_04;
        }
        family = this_04.AddressFamily;
        this_01 = new(family);
        this.CJDKBBEHMPP = this_01;
        this.mOnReceiveEventHandler = null;
        pMVar13 = new();
        pBVar14 = new(pMVar13);
        this.DKGDIMJEPOK = pBVar14;
        pMVar13 = new();
        this_02 = new(pMVar13);
        this.HGLHPJJMGCD = this_02;
        if ((this_02) != (null))
        {
            plVar15 = this_02.BaseStream as MemoryStream;
            if ((plVar15) != (null))
            {
                plVar15.Capacity = 0x1000;
                pMVar13 = new();
                pBVar14 = new(pMVar13);
                this.JNJBMBLMGNC = pBVar14;
                if ((pBVar14) != (null))
                {
                    plVar15 = pBVar14.BaseStream as MemoryStream;
                    if ((plVar15) != (null))
                    {
                        plVar15.Capacity = 0x1000;
                        plVar15.SetLength(0x1000);
                        if ((this.ANBJIOCIJAH) == (null))
                        {
                            this_03 = new();
                            this.ANBJIOCIJAH = this_03;
                        }
                        bVar8 = (this.CJDKBBEHMPP) != (null);
                        this._CPJFEBFEEMN_k__BackingField = bVar8;
                        return bVar8;
                    }
                }
            }
        }
        return false;
    }

}