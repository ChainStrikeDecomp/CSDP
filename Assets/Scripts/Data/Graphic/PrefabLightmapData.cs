using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteAlways]
public class PrefabLightmapData : MonoBehaviour
{
    [SerializeField]
    private RendererInfo[] m_RendererInfo;
    [SerializeField]
    private Texture2D[] m_Lightmaps;

    [Serializable]
    private struct RendererInfo
    {
        public Renderer renderer;
        public int lightmapIndex;
        public Vector4 lightmapOffsetScale;
    }

    public void Awake()
    {
        int uVar1;
        LightmapData[] this_00;
        LightmapData[] value;
        LightmapData this_01;
        Texture2D[] pTVar4;
        int uVar5;

        if (((this.m_RendererInfo) == (null)) || ((this.m_RendererInfo.Length) == (0)))
        {
            return;
        }
        this_00 = LightmapSettings.lightmaps;
        if ((this.m_Lightmaps) != (null))
        {
            value = new LightmapData[this.m_Lightmaps.Length + this_00.Length];
            this_00.CopyTo(value, 0);
            uVar5 = 0;
            while (true)
            {
                if ((this.m_Lightmaps.Length) <= (uVar5))
                {
                    PrefabLightmapData.ApplyRendererInfo(this.m_RendererInfo, this_00.Length);
                    LogClass.DebugLog($"Lightmap count {value.Length}, scene name {SceneManager.GetActiveScene().name}", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    LightmapSettings.lightmaps = value;
                    return;
                }
                this_01 = new();
                if ((value) == (null))
                {
                    break;
                }
                uVar1 = (uVar5) + (this_00.Length);
                value[uVar1] = this_01;
                uVar1 = (uVar5) + (this_00.Length);
                pTVar4 = this.m_Lightmaps;
                value[uVar1].lightmapColor = pTVar4[uVar5];
                uVar5 = (uVar5) + (1);
            }
        }
    }

    private static void ApplyRendererInfo(RendererInfo[] JFGEPFDJCMH, int GHCHBLCFGOH)
    {
        int iVar1;
        Vector4 value;
        bool bVar2;
        Renderer x;
        int uVar4;

        uVar4 = 0;
        while (true)
        {
            if ((JFGEPFDJCMH.Length) <= (uVar4))
            {
                break;
            }
            x = JFGEPFDJCMH[uVar4].renderer;
            iVar1 = JFGEPFDJCMH[uVar4].lightmapIndex;
            value = JFGEPFDJCMH[uVar4].lightmapOffsetScale;
            bVar2 = x == null;
            if (!(bVar2))
            {
                x.lightmapIndex = (iVar1) + (GHCHBLCFGOH);
                x.lightmapScaleOffset = value;
            }
            uVar4 = (uVar4) + (1);
        }
        return;
    }
}