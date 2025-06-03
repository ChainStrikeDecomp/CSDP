using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PHelper
{
    public static void CheckPatch(PCore.PatchEventReceiver KPPBJBBGNJO)
    {
        PCore this_00;
        this_00 = PCore.Instance;
        this_00.CheckPatch(KPPBJBBGNJO);
        return;
    }

    public static void StartPatch()
    {
        PCore this_00;
        this_00 = PCore.Instance;
        this_00.StartPatch();
        return;
    }

    public static UnityEngine.Object LoadAsset(string HCHAAJELBLG)
    {
        PCore this_00;
        UnityEngine.Object pOVar1;
        this_00 = PCore.Instance;
        pOVar1 = this_00.LoadAsset(HCHAAJELBLG);
        return pOVar1;
    }

    public static UnityEngine.Object LoadSceneAsset(string HCHAAJELBLG)
    {
        PCore this_00;
        UnityEngine.Object pOVar1;
        this_00 = PCore.Instance;
        pOVar1 = this_00.LoadSceneAsset(HCHAAJELBLG);
        return pOVar1;
    }

    public static Dictionary<string, string> GetABPaths()
    {
        PCore pAVar1;
        pAVar1 = PCore.Instance;
        return pAVar1.GetABPaths();
    }

    public static String GetABPath(string LHMIFGOPIPP)
    {
        PCore this_00;
        string pSVar1;
        this_00 = PCore.Instance;
        pSVar1 = this_00.GetABPath(LHMIFGOPIPP);
        return pSVar1;
    }

    public static void UnloadLoadedBundles()
    {
        PCore this_00;
        this_00 = PCore.Instance;
        this_00.UnloadLoadedBundles(false);
        return;
    }

    public static void Release(bool JEIHCEKBMOE)
    {
        PCore this_00;
        this_00 = PCore.Instance;
        this_00.Release(JEIHCEKBMOE);
        return;
    }

}
