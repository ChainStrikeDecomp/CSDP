using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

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

    internal void Init(Transform pTVar5)
    {
        throw new NotImplementedException();
    }

    internal void OnDestroy()
    {
        throw new NotImplementedException();
    }

    internal void ResetChildObjectActiveByGraphicQualityOption(GameDefine.EGRAPHIC_QUALITY_TYPE nONE)
    {
        throw new NotImplementedException();
    }
}