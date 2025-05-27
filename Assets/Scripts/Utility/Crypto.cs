using System.IO;
using System.Security.Cryptography;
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
}