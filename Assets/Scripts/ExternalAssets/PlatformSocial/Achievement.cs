
using hive;
using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a Com2Us asset (for HIVE) so the class here is a placeholder
 * without functionality to facilitate code decomps.
 */
public class Achievement
{
    internal static void Clear(int v)
    {
    }

    internal static void Increment(int i, int v)
    {
    }

    public void Achievement_Show()
    {
        bool bVar1;
        RuntimePlatform RVar2;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            AuthV4.GenericNotSupported("View Achievements", () => { });
            /*
            if ((State._KKAMMBONPBI_k__BackingField) == (false))
            {
                UtilityClass.DeviceTestLogger("Achievement Social Login", string.Empty);
                Auth.Login(Achievement_c__Show_b__0_0);
                return;
            }
            RVar2 = Application.platform;
            if ((RVar2) == (RuntimePlatform.IPhonePlayer))
            {
                ProviderApple.showAchievements(Achievement_c__Show_b__0_2);
                return;
            }
            if ((RVar2) == (RuntimePlatform.Android))
            {
                ProviderGoogle.showAchievements(Achievement_c__Show_b__0_1);
                return;
            }
            */
        }
        return;
    }
}