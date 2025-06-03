using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
}