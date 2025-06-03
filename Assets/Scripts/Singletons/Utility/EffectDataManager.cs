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

    public void AddEffectData(EffectData LHKCNNPNOPL)
    {
        this.OLOFHJLHGEM.Add(LHKCNNPNOPL);
        return;
    }

    public void DeleteEffectData(EffectData LHKCNNPNOPL)
    {
        int iVar1;
        EffectData pDVar2;
        bool uVar3;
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
            uVar3 = pDVar2.Equals(LHKCNNPNOPL);
            if (uVar3)
            {
                this.OLOFHJLHGEM.RemoveAt(index);
                return;
            }
            index = (index) + (1);
        }
    }

    internal void DeleteMapData(MapData mapData)
    {
        throw new NotImplementedException();
    }
}
