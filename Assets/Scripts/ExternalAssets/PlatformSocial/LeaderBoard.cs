
using hive;
using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

/**
 * This class is a PLACEHOLDER. DO NOT ATTEMPT TO DECOMP THIS CLASS.
 * This class belongs to a Com2Us asset (for HIVE) so the class here is a placeholder
 * without functionality to facilitate code decomps.
 */
public class LeaderBoard
{
    public static void Show()
    {
        bool bVar1;
        RuntimePlatform RVar2;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            AuthV4.GenericNotSupported("View Leaderboard", () => { });
        }
        return;
    }
}