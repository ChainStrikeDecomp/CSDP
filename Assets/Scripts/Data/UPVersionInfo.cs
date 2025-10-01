using System;
using UnityEngine;

public static class UPVersionInfo
{
    private static string HPHEIHMKJDE;

    public static string AppVersion
    {
        get
        {
            bool bVar1;
            string pSVar2;
            bVar1 = string.IsNullOrEmpty(UPVersionInfo.HPHEIHMKJDE);
            if (bVar1)
            {
                pSVar2 = Application.version;
                UPVersionInfo.HPHEIHMKJDE = pSVar2;
            }
            return UPVersionInfo.HPHEIHMKJDE;
        }
    }

    public static string ClientPatchVersion
    {
        get
        {
            bool bVar1;
            string pSVar2;
            pSVar2 = ObscuredPrefs.GetString("CLIENT_PATCH_VERSION");
            bVar1 = string.IsNullOrEmpty(pSVar2);
            if (bVar1)
            {
                ObscuredPrefs.SetString("CLIENT_PATCH_VERSION", "1.0.0");
            }
            pSVar2 = ObscuredPrefs.GetString("CLIENT_PATCH_VERSION");
            return pSVar2;
        }
        set => ObscuredPrefs.SetString("CLIENT_PATCH_VERSION", value);
    }

    public static int GameIndexByAppID
    {
        get
        {
            int uVar1;
            bool bVar2;
            RuntimePlatform RVar3;
            object arg1;
            string pSVar4;
            RuntimePlatform local_14;
            RVar3 = Application.platform;
            if ((RVar3) < (RuntimePlatform.NaCl))
            {
                uVar1 = (1) << (((int)RVar3) & (0x1f));
                if (((uVar1) & (0x103)) == (0))
                {
                    if (((uVar1) & (0x884)) != (0))
                    {
                        return 0xb0d;
                    }
                }
                else
                {
                    pSVar4 = Application.identifier;
                    bVar2 = pSVar4.Equals("com.com2us.ent.chains");
                    if (bVar2)
                    {
                        return 0xb0c;
                    }
                    pSVar4 = Application.identifier;
                    bVar2 = pSVar4.Equals("com.com2us.chains.normal.freefull.apple.global.ios.universal");
                    if (bVar2)
                    {
                        return 0xb0b;
                    }
                }
            }
            local_14 = Application.platform;
            pSVar4 = string.Concat("wrong platform-specific game index  : ", local_14.ToString());
            LogClass.DebugLogWarning(pSVar4, null);
            return -(1);
        }
    }

    static UPVersionInfo()
    {
        HPHEIHMKJDE = string.Empty;
    }
}