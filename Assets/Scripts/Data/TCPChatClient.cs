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
}