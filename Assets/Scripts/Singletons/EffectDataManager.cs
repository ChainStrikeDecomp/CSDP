using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EffectDataManager : SingletonT<EffectDataManager>
{
    private List<EffectData> OLOFHJLHGEM;
    private List<MapData> CNFJKFALCAL;

    public EffectDataManager()
    {
        List<EffectData> this_00;
        List<MapData> this_01;

        this_00 = new();
        this.OLOFHJLHGEM = this_00;
        this_01 = new();
        this.CNFJKFALCAL = this_01;
        return;
    }

    public void OnApplicationQuit()
    {
        int iVar1;
        EffectData pDVar2;
        int index;
        index = 0;
        while (true)
        {
            iVar1 = this.OLOFHJLHGEM.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pDVar2 = this.OLOFHJLHGEM[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            index = (index) + (1);
            pDVar2.InactiveShow_DuringLifeTime = false;
        }
    }
}
