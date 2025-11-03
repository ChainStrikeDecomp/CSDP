using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapData : MonoBehaviour
{
    public Transform TileObject;
    public Transform BackImage;
    public float CharacterShadowPower;
    public float CharacterShadowLengthX;
    public float CharacterShadowLengthY;
    public Color CharacterOutRimColor;
    public float CharacterLightProbeSetValue;
    public List<GameObject> Animation_RoundStart;
    public List<GameObject> Effect_RoundStart;
    public List<Animator> MapAnimComponentList;
    public List<GameObject> StandEffectList;
    public List<GameObject> StartEffectList;
    public List<GameObject> LoopEffectList;
    public List<GameObject> EndEffectList;
    public List<EffectData> HJDNJHHJIPG;
    public List<EffectData> DGHHOCOBKAL;
    public List<EffectData> COBJJJIKOHC;
    public List<EffectData> JDIFOIAACNI;
    public HideObjectByGraphicQuality_Map HideObject_GraphicQualityOption;
    public List<GameObject> GuildbossPhasechangeShaderList;
    public float threshold_Bloom;
    public float softKnee_Bloom;
    public float intensity_Bloom;
    public float radius_Bloom;
    public bool antiFlicker_Bloom;

    public MapData()
    {
        List<GameObject> pLVar1;
        List<EffectData> pLVar2;
        List<Animator> pLVar3;
        Color CVar3;
        this.CharacterShadowPower = 0.4f;
        CVar3 = Color.white;
        this.CharacterOutRimColor.r = CVar3.r;
        this.CharacterOutRimColor.g = CVar3.g;
        this.CharacterOutRimColor.b = CVar3.b;
        this.CharacterOutRimColor.a = CVar3.a;
        this.CharacterLightProbeSetValue = 1.0f;
        pLVar3 = new();
        this.MapAnimComponentList = pLVar3;
        pLVar1 = new();
        this.StandEffectList = pLVar1;
        pLVar1 = new();
        this.StartEffectList = pLVar1;
        pLVar1 = new();
        this.LoopEffectList = pLVar1;
        pLVar1 = new();
        this.EndEffectList = pLVar1;
        pLVar2 = new();
        this.HJDNJHHJIPG = pLVar2;
        pLVar2 = new();
        this.DGHHOCOBKAL = pLVar2;
        pLVar2 = new();
        this.COBJJJIKOHC = pLVar2;
        pLVar2 = new();
        this.JDIFOIAACNI = pLVar2;
        pLVar1 = new();
        this.GuildbossPhasechangeShaderList = pLVar1;
        this.antiFlicker_Bloom = true;
        this.intensity_Bloom = 0.8f;
        this.radius_Bloom = 2.5f;
        this.threshold_Bloom = 0.8f;
        this.softKnee_Bloom = 0.5f;
    }

    public void Awake()
    {
        throw new NotImplementedException();
    }

    public void OnDestroy()
    {
        int iVar1;
        UnityEngine.Object pDVar2;
        EffectDataManager this_00;
        int iVar3;
        List<GameObject> pLVar4;
        List<EffectData> pLVar5;
        List<Animator> pLVar6;
        if ((this.Animation_RoundStart) != (null))
        {
            iVar1 = this.Animation_RoundStart.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar4 = this.Animation_RoundStart;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar4[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar4.Clear();
        }
        if ((this.Effect_RoundStart) != (null))
        {
            iVar1 = this.Effect_RoundStart.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar4 = this.Effect_RoundStart;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar4[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar4.Clear();
        }
        if ((this.MapAnimComponentList) != (null))
        {
            iVar1 = this.MapAnimComponentList.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar6 = this.MapAnimComponentList;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar6[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar6.Clear();
        }
        if ((this.StandEffectList) != (null))
        {
            iVar1 = this.StandEffectList.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar4 = this.StandEffectList;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar4[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar4.Clear();
        }
        if ((this.StartEffectList) != (null))
        {
            iVar1 = this.StartEffectList.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar4 = this.StartEffectList;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar4[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar4.Clear();
        }
        if ((this.LoopEffectList) != (null))
        {
            iVar1 = this.LoopEffectList.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar4 = this.LoopEffectList;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar4[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar4.Clear();
        }
        if ((this.EndEffectList) != (null))
        {
            iVar1 = this.EndEffectList.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar4 = this.EndEffectList;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pLVar4[iVar3] = null;
                iVar3 = (iVar3) + (1);
            }
            pLVar4.Clear();
        }
        if ((this.HJDNJHHJIPG) != (null))
        {
            iVar1 = this.HJDNJHHJIPG.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar5 = this.HJDNJHHJIPG;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pDVar2 = pLVar5[iVar3];
                Destroy(pDVar2);
                iVar3 = (iVar3) + (1);
            }
            pLVar5.Clear();
        }
        if ((this.DGHHOCOBKAL) != (null))
        {
            iVar1 = this.DGHHOCOBKAL.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar5 = this.DGHHOCOBKAL;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pDVar2 = pLVar5[iVar3];
                Destroy(pDVar2);
                iVar3 = (iVar3) + (1);
            }
            pLVar5.Clear();
        }
        if ((this.COBJJJIKOHC) != (null))
        {
            iVar1 = this.COBJJJIKOHC.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar5 = this.COBJJJIKOHC;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pDVar2 = pLVar5[iVar3];
                Destroy(pDVar2);
                iVar3 = (iVar3) + (1);
            }
            pLVar5.Clear();
        }
        if ((this.JDIFOIAACNI) != (null))
        {
            iVar1 = this.JDIFOIAACNI.Count;
            iVar3 = 0;
            while (true)
            {
                pLVar5 = this.JDIFOIAACNI;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                pDVar2 = pLVar5[iVar3];
                Destroy(pDVar2);
                iVar3 = (iVar3) + (1);
            }
            pLVar5.Clear();
        }
        this.HideObject_GraphicQualityOption.OnDestroy();
        this.HideObject_GraphicQualityOption = null;
        this_00 = EffectDataManager.Instance;
        this_00.DeleteMapData(this);
        return;
    }
}