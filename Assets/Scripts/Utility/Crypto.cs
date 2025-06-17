using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Windows;

public class Crypto
{
    private readonly int NEPLOCMCOBN;
    private bool FEPOINKICAO;
    private RijndaelManaged FIMOLODBLKI;

    public Crypto()
    {
        RijndaelManaged this_00;

        this.NEPLOCMCOBN = 0x80;
        this_00 = new();
        this.FIMOLODBLKI = this_00;
    }

    public byte[] AES128Encrypt(byte[] HHHAAPFAKPI)
    {
        if (!FEPOINKICAO)
        {
            LogClass.DebugLogWarning("System is not initialized.", null);
        }
        else
        {
#if UNITY_EDITOR
            // skip encryption for local development.
            return HHHAAPFAKPI;
#else
            using var memoryStream = new MemoryStream();
            using var cryptoStream = new CryptoStream(memoryStream, FIMOLODBLKI.CreateEncryptor(FIMOLODBLKI.Key, FIMOLODBLKI.IV), CryptoStreamMode.Write);
            cryptoStream.Write(HHHAAPFAKPI, 0, HHHAAPFAKPI.Length);
            cryptoStream.FlushFinalBlock();
            return memoryStream.ToArray();
#endif
        }
        return null;
    }

    public void Init()
    {
        TextAsset this_00;
        string pSVar2;
        char[] separator;
        byte[] uVar3;
        string[] pSVar4;
        Encoding pEVar5;
        RijndaelManaged pRVar6;

        this_00 = Resources.Load<TextAsset>("Remain/LocalTable/GERWTEdfGG");
        pSVar2 = this_00.text;
        separator = new char[1];
        separator[0] = ' ';
        pSVar4 = pSVar2.Split(separator);
        pRVar6 = this.FIMOLODBLKI;
        pRVar6.KeySize = this.NEPLOCMCOBN;
        pRVar6 = this.FIMOLODBLKI;
        if ((pRVar6) != (null))
        {
            pRVar6.BlockSize = this.NEPLOCMCOBN;
            pRVar6 = this.FIMOLODBLKI;
            pRVar6.Mode = CipherMode.CBC;
            pRVar6 = this.FIMOLODBLKI;
            pRVar6.Padding = PaddingMode.PKCS7;
            pRVar6 = this.FIMOLODBLKI;
            pEVar5 = Encoding.UTF8;
            if ((pSVar4.Length) != (0))
            {
                pSVar2 = pSVar4[0];
                //pSVar2 = ObscuredString.EncryptDecrypt(pSVar2);
                uVar3 = pEVar5.GetBytes(pSVar2);
                pRVar6.Key = uVar3;
                pRVar6 = this.FIMOLODBLKI;
                pEVar5 = Encoding.UTF8;
                if ((1) < (pSVar4.Length))
                {
                    pSVar2 = pSVar4[1];
                    //pSVar2 = ObscuredString.EncryptDecrypt(pSVar4[1]);
                    uVar3 = pEVar5.GetBytes(pSVar2);
                    if ((pRVar6) != (null))
                    {
                        pRVar6.IV = uVar3;
                        this.FEPOINKICAO = true;
                        return;
                    }
                }
            }
        }
    }

    public byte[] AES128Decrypt(byte[] HHHAAPFAKPI)
    {
#if UNITY_EDITOR
        // disable encryption for development
        return HHHAAPFAKPI;
#else
        byte[] uVar3;
        byte[] uVar4;
        ICryptoTransform transform;
        MemoryStream this_00;
        CryptoStream this_01;
        byte[] pBVar6;
        string ppSVar8;
        RijndaelManaged pRVar13;
        RijndaelManaged pRVar14;

        if ((this.FEPOINKICAO) == (false))
        {
            ppSVar8 = "System is not initialized.";
        }
        else
        {
            if (((HHHAAPFAKPI) != (null)) && ((HHHAAPFAKPI.Length) != (0)))
            {
                pRVar13 = this.FIMOLODBLKI;
                uVar3 = pRVar13.Key;
                pRVar14 = this.FIMOLODBLKI;
                uVar4 = pRVar14.IV;
                transform = pRVar13.CreateDecryptor(uVar3, uVar4);
                this_00 = new();
                this_01 = new(this_00, transform, CryptoStreamMode.Write);
                this_01.Write(HHHAAPFAKPI, 0, HHHAAPFAKPI.Length);
                this_01.Dispose();
                pBVar6 = this_00.ToArray();
                this_00.Dispose();
                return pBVar6;
            }
            ppSVar8 = "wrong byte-data parameter for decrypt!";
        }
        LogClass.DebugLogWarning(ppSVar8, null);
        return null;
#endif
    }

    public void SetKey(string LHMIFGOPIPP)
    {
        Encoding pEVar1;
        byte[] uVar2;
        RijndaelManaged pRVar3;

        pRVar3 = this.FIMOLODBLKI;
        pEVar1 = Encoding.UTF8;
        uVar2 = pEVar1.GetBytes(LHMIFGOPIPP);
        pRVar3.Key = uVar2;
        return;
    }

    public void SetIv(string AOJPLDNMAGN)
    {
        Encoding pEVar1;
        byte[] uVar2;
        RijndaelManaged pRVar3;

        pRVar3 = this.FIMOLODBLKI;
        pEVar1 = Encoding.UTF8;
        uVar2 = pEVar1.GetBytes(AOJPLDNMAGN);
        pRVar3.IV = (uVar2);
        return;
    }
}