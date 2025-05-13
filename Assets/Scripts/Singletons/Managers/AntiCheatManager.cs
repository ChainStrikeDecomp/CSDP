using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AntiCheatManager : MonoSingletonT<AntiCheatManager>
{
    public void Init()
    {
        UnityEngine.Object pOVar1;

        pOVar1 = this.gameObject;
        DontDestroyOnLoad(pOVar1);
        pOVar1 = this.gameObject;
        pOVar1.name = "AntiCheatManager";
        /* These are intentionally disabled as the anti-cheat functionality is not a priority.
        ObscuredCheatingDetector.StartDetection_1(AntiCheatManager__Init_b__0_0);
        ObscuredPrefs.onAlterationDetected = AntiCheatManager__Init_b__0_1__MethodInfo;
        SpeedHackDetector.StartDetection_1(AntiCheatManager__Init_b__0_2__MethodInfo);
        */
        return;
    }
}
