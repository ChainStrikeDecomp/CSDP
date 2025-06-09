using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System;
using UnityEngine;
using System.Threading;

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
        throw new NotImplementedException();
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

    private void OnUpdateLogQueue()
    {
        throw new NotImplementedException();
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
            pBVar5.Write(0);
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
}