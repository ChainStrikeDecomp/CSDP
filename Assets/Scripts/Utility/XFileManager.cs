using System;
using System.IO;
using UnityEngine;

public static class XFileManager
{
    public static void Init()
    {
        return;
    }

    public static bool IsExistStreamingAsset(string NKHOBNCEKHD)
    {
        bool bVar1;
        string pSVar2;

        pSVar2 = XFileManager.GetStreamingAssetsPath(NKHOBNCEKHD);
#if UNITY_ANDROID
        // Android StreamingAssets work differently, we can't easily check for existence.
        if (pSVar2.StartsWith("jar:")) return true;
#endif
        bVar1 = File.Exists(pSVar2);
        if (bVar1)
        {
            return true;
        }
        pSVar2 = Application.dataPath;
        bVar1 = pSVar2.Contains(".obb");
        return bVar1;
    }

    public static string GetStreamingAssetsPath(string NKHOBNCEKHD)
    {
        string pSVar1;
        string str1;

        pSVar1 = Application.streamingAssetsPath;
        var local_24 = Path.DirectorySeparatorChar;
        str1 = local_24.ToString();
        pSVar1 = string.Concat(pSVar1, str1, NKHOBNCEKHD);
        return pSVar1;
    }

}