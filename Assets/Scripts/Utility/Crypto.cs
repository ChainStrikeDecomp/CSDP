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
            using var memoryStream = new MemoryStream();
            using var cryptoStream = new CryptoStream(memoryStream, FIMOLODBLKI.CreateEncryptor(FIMOLODBLKI.Key, FIMOLODBLKI.IV), CryptoStreamMode.Write);
            cryptoStream.Write(HHHAAPFAKPI, 0, HHHAAPFAKPI.Length);
            cryptoStream.FlushFinalBlock();
            return memoryStream.ToArray();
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

}