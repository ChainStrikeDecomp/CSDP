using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static UPSceneManager;

[Serializable]
public class HideObjectByGraphicQuality_Effect
{
    public List<GameObject> LowGraphicQuality;
    public List<GameObject> GuildWarBossMap;
    public List<HideObjectByStageType> hideObjectByStageType;
    private List<ChildObjectInfo> mChildObjectInfoList;
    private Transform mTransform;

    [Serializable]
    public struct HideObjectByStageType
    {
        public GameDefine.ESTAGE_TYPE stageType;
        public List<GameObject> hideObjectList;
    }

    public struct ChildObjectInfo
    {
        public bool IsActive;
        public int nLayer;
    }

    public HideObjectByGraphicQuality_Effect()
    {
        List<GameObject> pLVar1;
        List<HideObjectByStageType> this_00;
        List<ChildObjectInfo> this_01;

        pLVar1 = new();
        this.LowGraphicQuality = pLVar1;
        pLVar1 = new();
        this.GuildWarBossMap = pLVar1;
        this_00 = new();
        this.hideObjectByStageType = this_00;
        this_01 = new();
        this.mChildObjectInfoList = this_01;
    }

    public void Init(Transform HBPPIHCOOHD)
    {
        bool bVar1;
        SceneType UVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        int iVar4;
        int iVar5;
        UPSceneManager pUVar6;
        GameInfo pGVar7;
        GameObject pDVar8;
        Transform pTVar9;
        int iVar10;
        int index;
        HideObjectByStageType HVar11;

        this.mTransform = HBPPIHCOOHD;
        pUVar6 = UPSceneManager.Instance;
        UVar2 = pUVar6.CurrentSceneType;
        if ((UVar2) != (UPSceneManager.SceneType.Battle))
        {
            pUVar6 = UPSceneManager.Instance;
            UVar2 = pUVar6.CurrentSceneType;
            if ((UVar2) != (UPSceneManager.SceneType.BattleLoading))
            {
                this.InitChildObjectActiveInfoRecursive(this.mTransform);
                return;
            }
        }
        pGVar7 = GameInfo.Instance;
        GVar3 = pGVar7.GetStageType();
        if (GVar3 == GameDefine.ESTAGE_TYPE.GUILD_WAR_BOSS || GVar3 == GameDefine.ESTAGE_TYPE.WORLD_BOSS || GVar3 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            iVar10 = 0;
            while (true)
            {
                iVar4 = this.GuildWarBossMap.Count;
                if ((iVar4) <= (iVar10))
                {
                    break;
                }
                pDVar8 = this.GuildWarBossMap[iVar10];
                bVar1 = pDVar8 != null;
                if (bVar1)
                {
                    pDVar8 = this.GuildWarBossMap[iVar10];
                    pTVar9 = pDVar8.transform;
                    bVar1 = pTVar9 != null;
                    if (bVar1)
                    {
                        pDVar8 = this.GuildWarBossMap[iVar10];
                        pTVar9 = pDVar8.transform;
                        this.SetActiveAndLayerRecursive(pTVar9, false, 0xf);
                    }
                }
                iVar10 = (iVar10) + (1);
            }
        }
        iVar4 = this.hideObjectByStageType.Count;
        if ((0) < (iVar4))
        {
            iVar10 = 0;
            do
            {
                HVar11 = this.hideObjectByStageType[iVar10];
                if (HVar11.stageType != GameDefine.ESTAGE_TYPE.NONE)
                {
                    HVar11 = this.hideObjectByStageType[iVar10];
                    if ((HVar11.hideObjectList) != (null))
                    {
                        HVar11 = this.hideObjectByStageType[iVar10];
                        pGVar7 = GameInfo.Instance;
                        GVar3 = pGVar7.GetStageType();
                        if (GVar3 == (HVar11.stageType))
                        {
                            HVar11 = this.hideObjectByStageType[iVar10];
                            iVar5 = HVar11.hideObjectList.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    HVar11 = this.hideObjectByStageType[iVar10];
                                    pDVar8 = HVar11.hideObjectList[index];
                                    bVar1 = pDVar8 == null;
                                    if (!(bVar1))
                                    {
                                        HVar11 = this.hideObjectByStageType[iVar10];
                                        pDVar8 = HVar11.hideObjectList[index];
                                        pTVar9 = pDVar8.transform;
                                        bVar1 = pTVar9 == null;
                                        if (!(bVar1))
                                        {
                                            HVar11 = this.hideObjectByStageType[iVar10];
                                            pDVar8 = HVar11.hideObjectList[index];
                                            pTVar9 = pDVar8.transform;
                                            this.SetActiveAndLayerRecursive(pTVar9, false, 0xf);
                                        }
                                    }
                                    index = (index) + (1);
                                } while ((iVar5) != (index));
                            }
                        }
                    }
                }
                iVar10 = (iVar10) + (1);
            } while ((iVar10) != (iVar4));
        }
        this.InitChildObjectActiveInfoRecursive(this.mTransform);
        return;
    }

    public void InitChildObjectActiveInfoRecursive(Transform HBPPIHCOOHD)
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        GameObject pGVar4;
        Transform HBPPIHCOOHD_00;
        int index;

        pGVar4 = HBPPIHCOOHD.gameObject;
        bVar1 = pGVar4.activeSelf;
        pGVar4 = HBPPIHCOOHD.gameObject;
        uVar2 = pGVar4.layer;
        this.mChildObjectInfoList.Add(new() { IsActive = bVar1, nLayer = uVar2 });
        index = 0;
        while (true)
        {
            iVar3 = HBPPIHCOOHD.childCount;
            if ((iVar3) <= (index))
            {
                break;
            }
            HBPPIHCOOHD_00 = HBPPIHCOOHD.GetChild(index);
            this.InitChildObjectActiveInfoRecursive(HBPPIHCOOHD_00);
            index = (index) + (1);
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


    internal void OnDestroy()
    {
        int iVar1;
        int index;
        List<HideObjectByStageType> this_00;
        HideObjectByStageType HVar2;

        this.mChildObjectInfoList.Clear();
        index = 0;
        do
        {
            iVar1 = this.hideObjectByStageType.Count;
            this_00 = this.hideObjectByStageType;
            if ((iVar1) <= (index))
            {
                this_00.Clear();
                return;
            }
            HVar2 = this_00[index];
            if ((HVar2.hideObjectList) != (null))
            {
                HVar2 = this.hideObjectByStageType[index];
                HVar2.hideObjectList.Clear();
            }
            index = (index) + (1);
        } while (true);
    }

    public void ResetChildObjectActiveByGraphicQualityOption(EGRAPHIC_QUALITY_TYPE EODEHPPLFGM)
    {
        bool bVar1;
        int iVar2;
        GameObject pDVar3;
        Transform pTVar4;
        int index;
        int local_44;

        local_44 = 0;
        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.NONE)
        {
            EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        }
        local_44 = 0;
        this.ResetChildObjectActiveInfoRecursive(this.mTransform, ref local_44);
        if (EODEHPPLFGM == EGRAPHIC_QUALITY_TYPE.LOW)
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
        UtilityClass.SetActiveSafe(pGVar2, HVar3.IsActive);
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