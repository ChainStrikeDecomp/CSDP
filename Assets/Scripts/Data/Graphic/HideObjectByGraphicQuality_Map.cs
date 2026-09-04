using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

[Serializable]
public class HideObjectByGraphicQuality_Map
{
    public List<GameObject> LowGraphicQuality;
    private List<GameObject> GuildWarBossMap;
    private List<ChildObjectInfo> mChildObjectInfoList;
    private Transform mTransform;

    public struct ChildObjectInfo
    {
        public bool IsActive;
        public int nLayer;
    }

    public void OnDestroy()
    {
        this.mChildObjectInfoList.Clear();
        return;
    }

    public HideObjectByGraphicQuality_Map()
    {
        List<GameObject> pLVar1;
        List<ChildObjectInfo> this_00;

        pLVar1 = new();
        this.LowGraphicQuality = pLVar1;
        pLVar1 = new();
        this.GuildWarBossMap = pLVar1;
        this_00 = new();
        this.mChildObjectInfoList = this_00;
    }

    public void ResetChildObjectActiveByGraphicQualityOption(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        bool bVar1;
        int iVar2;
        GameObject pDVar3;
        Transform pTVar4;
        int index;
        int local_44;

        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.NONE)
        {
            EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        }
        local_44 = 0;
        this.ResetChildObjectActiveInfoRecursive(this.mTransform, ref local_44);
        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.NONE)
        {
            index = 0;
            while (true)
            {
                iVar2 = this.LowGraphicQuality.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar3 = this.LowGraphicQuality[index];
                bVar1 = pDVar3 != null;
                if (bVar1)
                {
                    pDVar3 = this.LowGraphicQuality[index];
                    pTVar4 = pDVar3.transform;
                    bVar1 = pTVar4 != null;
                    if (bVar1)
                    {
                        pDVar3 = this.LowGraphicQuality[index];
                        pTVar4 = pDVar3.transform;
                        this.SetActiveAndLayerRecursive(pTVar4, false, 0xf);
                    }
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void SetActiveAndLayerRecursive(Transform HBPPIHCOOHD, bool POCNBNHDDBG, int IIJDNMNLJHD)
    {
        int iVar1;
        GameObject pGVar2;
        Transform HBPPIHCOOHD_00;
        int index;

        pGVar2 = HBPPIHCOOHD.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, POCNBNHDDBG);
        pGVar2 = HBPPIHCOOHD.gameObject;
        pGVar2.layer = IIJDNMNLJHD;
        index = 0;
        while (true)
        {
            iVar1 = HBPPIHCOOHD.childCount;
            if ((iVar1) <= (index))
            {
                break;
            }
            HBPPIHCOOHD_00 = HBPPIHCOOHD.GetChild(index);
            this.SetActiveAndLayerRecursive(HBPPIHCOOHD_00, POCNBNHDDBG, IIJDNMNLJHD);
            index = (index) + (1);
        }
        return;
    }

    public void ResetChildObjectActiveInfoRecursive(Transform HBPPIHCOOHD, ref int FGNBLEPEEJI)
    {
        int iVar1;
        GameObject pGVar2;
        ChildObjectInfo HVar3;
        Transform HBPPIHCOOHD_00;
        int index;
        pGVar2 = HBPPIHCOOHD.gameObject;
        HVar3 = this.mChildObjectInfoList[FGNBLEPEEJI];
        pGVar2.layer = HVar3.nLayer;
        pGVar2 = HBPPIHCOOHD.gameObject;
        HVar3 = this.mChildObjectInfoList[FGNBLEPEEJI];
        UtilityClass.SetActiveSafe(pGVar2, HVar3.IsActive != false);
        index = 0;
        FGNBLEPEEJI = (FGNBLEPEEJI) + (1);
        while (true)
        {
            iVar1 = HBPPIHCOOHD.childCount;
            if ((iVar1) <= (index))
            {
                break;
            }
            HBPPIHCOOHD_00 = HBPPIHCOOHD.GetChild(index);
            this.ResetChildObjectActiveInfoRecursive(HBPPIHCOOHD_00, ref FGNBLEPEEJI);
            index = (index) + (1);
        }
        return;
    }
}