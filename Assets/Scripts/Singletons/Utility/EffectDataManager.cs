using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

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

    public void DeleteMapData(MapData EKCKIOODABH)
    {
        int iVar1;
        MapData pDVar2;
        bool uVar3;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.CNFJKFALCAL.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pDVar2 = this.CNFJKFALCAL[index];
            if ((pDVar2) == (null))
            {
                break;
            }
            uVar3 = pDVar2.Equals(EKCKIOODABH);
            if (uVar3)
            {
                this.CNFJKFALCAL.RemoveAt(index);
                return;
            }
            index = (index) + (1);
        }
    }


    public void SetActiveBackGround(bool POCNBNHDDBG)
    {
        int iVar1;
        MapData this_00;
        GameObject BGPFPBHEKJL;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.CNFJKFALCAL.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.CNFJKFALCAL[index];
            if ((this_00) == (null))
            {
                break;
            }
            BGPFPBHEKJL = this_00.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            index = (index) + (1);
        }
    }

    public void PreLoadingEffect_InDungeon(bool KFANMCOGEGM)
    {
        bool bVar1;
        int iVar2;
        EffectData this_00;
        int index;
        index = 0;
        while (true)
        {
            iVar2 = this.OLOFHJLHGEM.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_00 = this.OLOFHJLHGEM[index];
            bVar1 = this_00 != null;
            if (bVar1)
            {
                if (KFANMCOGEGM)
                {
                    this_00.PreLoadingEffect_InDungeon();
                }
                else
                {
                    this_00.PreLoadingEffect_InDungeonEnd();
                }
            }
            index = (index) + (1);
        }
        return;
    }

    public void SetGraphicQualityPrefab(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM, bool DOBFMMNCNDE)
    {
        bool bVar1;
        int iVar2;
        EffectData pDVar3;
        GameObject pGVar4;
        int iVar5;

        if (DOBFMMNCNDE)
        {
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.OLOFHJLHGEM.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                pDVar3 = this.OLOFHJLHGEM[iVar5];
                pGVar4 = pDVar3.gameObject;
                bVar1 = pGVar4.activeSelf;
                pDVar3 = this.OLOFHJLHGEM[iVar5];
                pDVar3.HideObject_GraphicQualityOption.ResetChildObjectActiveByGraphicQualityOption(EODEHPPLFGM);
                pDVar3 = this.OLOFHJLHGEM[iVar5];
                pGVar4 = pDVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, bVar1);
                iVar5 = (iVar5) + (1);
            }
        }
        iVar5 = 0;
        while (true)
        {
            iVar2 = this.CNFJKFALCAL.Count;
            if ((iVar2) <= (iVar5))
            {
                return;
            }
            var pDVar3_1 = this.CNFJKFALCAL[iVar5];
            pGVar4 = pDVar3_1.gameObject;
            bVar1 = pGVar4.activeSelf;
            pDVar3_1 = this.CNFJKFALCAL[iVar5];
            if ((pDVar3_1.HideObject_GraphicQualityOption) == (null))
            {
                break;
            }
            pDVar3_1.HideObject_GraphicQualityOption.ResetChildObjectActiveByGraphicQualityOption(EODEHPPLFGM);
            pDVar3_1 = this.CNFJKFALCAL[iVar5];
            pGVar4 = pDVar3_1.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, bVar1);
            iVar5 = (iVar5) + (1);
        }
    }
}
