using System;
using UnityEngine;

public static class BattleComponents
{
    private static readonly string MLDCMJJOIPD = "BattleComponents( will be destroyed at end of battle. )";
    private static GameObject KLMKENNMIAE = null;

    public static void Release()
    {
        bool bVar1;
        UnityEngine.Object pOVar2;

        pOVar2 = BattleComponents.KLMKENNMIAE;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            pOVar2 = BattleComponents.KLMKENNMIAE;
            UnityEngine.Object.Destroy(pOVar2);
            BattleComponents.KLMKENNMIAE = null;
        }
        return;
    }


    public static bool IsExist<T>()
    {
        bool bVar1;
        Transform pTVar2;
        Type pTVar3;
        string n;
        GameObject x;
        GameObject this_00;

        x = BattleComponents.KLMKENNMIAE;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return false;
        }
        this_00 = BattleComponents.KLMKENNMIAE;
        pTVar2 = this_00.transform;
        pTVar3 = typeof(T);
        n = pTVar3.ToString();
        pTVar2 = pTVar2.Find(n);
        bVar1 = pTVar2;
        return bVar1;
    }

    public static bool Remove<T>()
    {
        bool bVar1;
        Transform pTVar2;
        Type pTVar3;
        string n;
        GameObject this_00;

        this_00 = BattleComponents.KLMKENNMIAE;
        pTVar2 = this_00.transform;
        pTVar3 = typeof(T);
        n = pTVar3.ToString();
        pTVar2 = pTVar2.Find(n);
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            GameObject.DestroyImmediate(pTVar2);
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public static T Regist<T>()
        where T : MonoSingletonT<T>
    {
        bool bVar1;
        T pBVar2;
        GameObject x;
        GameObject pGVar3;

        x = BattleComponents.KLMKENNMIAE;
        bVar1 = x != null;
        if (bVar1)
        {
            pGVar3 = BattleComponents.KLMKENNMIAE;
            pBVar2 = pGVar3.AddComponent<T>();
            return pBVar2;
        }
        return null;
    }

    public static void Init()
    {
        GameObject this_00;
        string name;

        name = BattleComponents.MLDCMJJOIPD;
        this_00 = new(name);
        BattleComponents.KLMKENNMIAE = this_00;
        GameObject.DontDestroyOnLoad(KLMKENNMIAE);
        return;
    }

}
