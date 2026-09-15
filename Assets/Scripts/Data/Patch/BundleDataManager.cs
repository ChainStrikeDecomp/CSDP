using System.Collections.Generic;
using System;
using System.IO;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class BundleDataManager
{
    public static readonly string BUNDLE_DATA_FILE_NAME;
    public List<AssetInfo> asset_list;
    public List<AssetInfo> scene_list;

    [Serializable]
    public class AssetInfo
    {
        public string path;
        public string bundle_name;
    }

    static BundleDataManager()
    {
        BUNDLE_DATA_FILE_NAME = "bundle_datas.txt";
    }

    public BundleDataManager()
    {
        List<AssetInfo> pLVar1;

        pLVar1 = new();
        this.asset_list = pLVar1;
        pLVar1 = new();
        this.scene_list = pLVar1;
        return;
    }

    public static BundleDataManager MakeByJson(string BDNEBCDDBPH, bool MHEJLENECKP)
    {
        bool bVar1;
        BundleDataManager pBVar2;
        StreamReader this_01;
        string s;
        Crypto this_00;
        byte[] pBVar3;
        Encoding pEVar4;

        bVar1 = File.Exists(BDNEBCDDBPH);
        pBVar2 = null;
        if (bVar1)
        {
#if CSDP_BUNDLES_AS_TEXT
            pBVar2 = JsonUtility.FromJson<BundleDataManager>(File.ReadAllText(BDNEBCDDBPH));
#else
            this_01 = new(BDNEBCDDBPH);
            s = this_01.ReadToEnd();
            this_01.Close();
            if (MHEJLENECKP)
            {
                this_00 = new();
                this_00.Init();
                pBVar3 = Convert.FromBase64String(s);
                pBVar3 = this_00.AES128Decrypt(pBVar3);
                pEVar4 = Encoding.UTF8;
                s = pEVar4.GetString(pBVar3, 0, pBVar3.Length);
            }
            pBVar2 = JsonUtility.FromJson<BundleDataManager>(s);
#endif
        }
        return pBVar2;
    }

}