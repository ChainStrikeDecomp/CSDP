using Google.Protobuf;
using MiniJSON;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static GameDefine;

public class TCPRealTimePVPData : UnityEngine.Object
{
    protected short KPHMNHJPJKM;
    protected int HLKIOHNLOAB;
    protected Dictionary<string, object> KNEBDOMGANF;
    protected string DNMDBMNMDLL;
    protected ProtoBufInfo DCGFODHMECI;
    protected bool HNILEMAKEEI;

    public TCPRealTimePVPData()
    {
        Dictionary<string, object> this_00;
        UserInfo this_01;
        UserInfoObj GStack_f8;

        this.HLKIOHNLOAB = 0;
        this.KPHMNHJPJKM = -(1);
        this_00 = new();
        this.KNEBDOMGANF = this_00;
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        this_00["user_id"] = GStack_f8.mUserGlobalId;
        this.HNILEMAKEEI = false;
        this.DCGFODHMECI.mName = null;
        this.DCGFODHMECI.mData = null;
    }

    public byte[] GetSendData(Crypto PFLFPEDADKP, bool FABINBGFLJN)
    {
        short uVar1;
        short value;
        bool bVar2;
        int iVar3;
        byte[] dst;
        Encoding pEVar4;
        string pSVar5;
        RealTimePvPManager this_00;
        int iVar6;
        byte[] pBVar7;
        byte[] HHHAAPFAKPI;
        byte[] pBVar8;
        byte[] pBVar9;

        bVar2 = EditorGameOption.ProtoBufRealTimePvp;
        if ((!(bVar2)) || (FABINBGFLJN))
        {
            pEVar4 = Encoding.UTF8;
            HHHAAPFAKPI = pEVar4.GetBytes(string.Empty);
            if (((this.KNEBDOMGANF) != (null)) && KNEBDOMGANF.Count != 0)
            {
                iVar3 = KNEBDOMGANF.Count;
                pSVar5 = Json.Serialize(this.KNEBDOMGANF);
                this.DNMDBMNMDLL = pSVar5;
                pEVar4 = Encoding.UTF8;
                HHHAAPFAKPI = pEVar4.GetBytes(this.DNMDBMNMDLL);
                if ((PFLFPEDADKP) != (null))
                {
                    HHHAAPFAKPI = PFLFPEDADKP.AES128Encrypt(HHHAAPFAKPI);
                    uVar1 = this.KPHMNHJPJKM;
                    if ((((uVar1) < (0xc)) && ((((1) << ((uVar1) & (0x1f))) & (0x822U)) != (0))) || ((uVar1) == (0xca)))
                    {
                        this_00 = RealTimePvPManager.Instance;
                        pSVar5 = this_00.GetBattleRoomName();
                        pSVar5 = pSVar5.Replace("matchkey:", string.Empty);
                        PFLFPEDADKP.SetKey(pSVar5);
                    }
                }
            }
            value = this.KPHMNHJPJKM;
            pBVar7 = BitConverter.GetBytes(value);
            if (FABINBGFLJN)
            {
                pBVar8 = BitConverter.GetBytes(HHHAAPFAKPI.Length);
            }
            else
            {
                pBVar8 = BitConverter.GetBytes(HHHAAPFAKPI.Length);
            }
            this.HLKIOHNLOAB = HHHAAPFAKPI.Length;
            Array.Reverse(pBVar7);
            Array.Reverse(pBVar8);
            dst = new byte[(pBVar8.Length) + ((pBVar7.Length) + (HHHAAPFAKPI.Length))];
            Buffer.BlockCopy(pBVar7, 0, dst, 0, pBVar7.Length);
            Buffer.BlockCopy(pBVar8, 0, dst, pBVar7.Length, pBVar8.Length);
            iVar3 = HHHAAPFAKPI.Length;
            iVar6 = (pBVar8.Length) + (pBVar7.Length);
        }
        else
        {
            pBVar7 = this.DCGFODHMECI.mName;
            if (((pBVar7) == (null)) || DCGFODHMECI.mData == null)
            {
                return null;
            }
            HHHAAPFAKPI = DCGFODHMECI.mData;
            if ((PFLFPEDADKP) != (null))
            {
                HHHAAPFAKPI = PFLFPEDADKP.AES128Encrypt(HHHAAPFAKPI);
                pBVar7 = this.DCGFODHMECI.mName;
            }
            iVar6 = (pBVar7.Length) + ((HHHAAPFAKPI.Length) + (8));
            pBVar7 = BitConverter.GetBytes(iVar6);
            pBVar8 = this.DCGFODHMECI.mName;
            pBVar8 = BitConverter.GetBytes(pBVar8.Length);
            dst = new byte[iVar6];
            Buffer.BlockCopy(pBVar7, 0, dst, 0, pBVar7.Length);
            Buffer.BlockCopy(pBVar8, 0, dst, pBVar7.Length, pBVar8.Length);
            pBVar9 = this.DCGFODHMECI.mName;
            Buffer.BlockCopy(pBVar9, 0, dst, (pBVar8.Length) + (pBVar7.Length), pBVar9.Length);
            pBVar9 = this.DCGFODHMECI.mName;
            iVar3 = HHHAAPFAKPI.Length;
            iVar6 = (pBVar8.Length) + ((pBVar7.Length) + (pBVar9.Length));
        }
        Buffer.BlockCopy(HHHAAPFAKPI, 0, dst, iVar6, iVar3);
        return dst;
    }

}