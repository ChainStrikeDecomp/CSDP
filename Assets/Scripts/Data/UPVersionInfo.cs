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
    }

    static UPVersionInfo()
    {
        HPHEIHMKJDE = string.Empty;
    }
}