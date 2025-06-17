using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleUtility
{
    public static readonly Vector2[] mArr_Direction;

    public static void SortPawnList_RealTimePvp(List<BattlePawn> KKKFKFCOAOM)
    {
        throw new NotImplementedException();
    }

    static BattleUtility()
    {
        Vector2[] pVVar1;

        pVVar1 = new Vector2[8];
        pVVar1[0] = new(0, 1);
        pVVar1[1] = new(1, 1);
        pVVar1[2] = new(1, 0);
        pVVar1[3] = new(1, -1);
        pVVar1[4] = new(0, -1);
        pVVar1[5] = new(-1, -1);
        pVVar1[6] = new(-1, 0);
        pVVar1[7] = new(-1, 1);
        BattleUtility.mArr_Direction = pVVar1;
        return;
    }

    public static int CalculatePercent(int LNENGBAHBKI, int JBJKENOOLAE)
    {
        int iVar1;
        iVar1 = Mathf.FloorToInt(((JBJKENOOLAE) * (LNENGBAHBKI)) * (0.01f));
        return iVar1;
    }
}