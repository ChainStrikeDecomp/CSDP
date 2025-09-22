using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HerculesManager : MonoSingletonT<HerculesManager>
{
    public void Init()
    {
        Object pOVar1;
        pOVar1 = this.gameObject;
        Object.DontDestroyOnLoad(pOVar1);
        pOVar1 = this.gameObject;
        pOVar1.name = "HerculesManager";
        /* The below is intentionally disabled, it appears to be related to anti-cheat functionality which is not a priority.
        HerculesPlugin.InitializeHercules("chains", null, 0);
        */
        return;
    }

    public void SetUserId(string KOLEMAHHDNF)
    {
        /*
         * HerculesPlugin.SetUserId(KOLEMAHHDNF);
         */
    }

    public string GetFunnels() { return string.Empty; }
    public uint IsEmulator() { return 0; }
    public uint IsRepackaged() { return 0; }
}
