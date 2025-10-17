using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static GameDefine;

public class Pawn : MonoBehaviour
{
    protected Transform HFPOFOKKJBH;
    protected Animator OLJJMNCCJCD;
    protected List<SkinnedMeshRenderer> LHFOMFAIACE;
    protected List<Material> LPDJGJLCFIN;
    protected List<GameDefine.PawnShaderInfoStr> BFNNNHOODEO;
    protected List<SkinnedMeshRenderer> HCFKIGPIGOO;
    protected List<Material> AOHMMEJOBKD;
    protected List<GameDefine.PawnShaderInfoStr> GOKCONGOAIH;
    protected WeakReference PNJNKEPBPEK;
    protected int OJELNAJCAIK;
    protected GameDefine.EPAWN_ANIMATION_TYPE DGIAMMEIALM;
    protected GameDefine.EPAWN_ANIMATION_TYPE GMEKPJMJDBJ;
    protected CharacterData EHOLBFPCOKE;
    protected int CNAIDFPLCIP;
    protected bool OHDLEBGPKIP;
    protected Vector3 GJDOHCEJJNE;
    protected Dictionary<GameDefine.EPAWN_ANIMATION_TYPE, int> BAEAFMCBAOD;
    protected float AELEKEIHNMD;
    protected List<EffectData> GKPOKGOGDDH;
    protected Vector3 FPDGPEJJMEK;
    protected BoxCollider CCLLAOJHONO;
    protected int PPBLMDNHDHG;
    protected int DINHEABPNFO;
    protected GameDefine.ELEGEND_CHAR_TYPE GPCFMINAABB;
    protected EffectData BLEGCNLMCKN;
    protected bool MNKBEBCIFLA;
    protected List<GameDefine.LowShadowInfo> FLAKIDFIIIE;
    protected float HNCFEPOAJJP;
    protected GameDefine.PawnShaderInfoStr JICEAJHPAKN;
    protected GameDefine.PawnShaderInfoStr GCPJBDHNMLL;
    protected GameDefine.PawnTextureInfoStr HJPKPMPIGAA;
    protected PawnResource HPOFEHFBNFI;
    protected Dictionary<GameDefine.EPAWN_ANIMATION_TYPE, Dictionary<string, List<EffectData>>> DILJGHGPEMP;
    protected GameDefine.EquipmentCostumeStr NFKJJIJFEDH;
    protected List<Cloth> CNKACNHGFKE;

    public Vector3 GetCurrentPosition()
    {
        return HFPOFOKKJBH.position;
    }

    public void Awake()
    {
        this.Inner_Awake();
        return;
    }

    public virtual void Inner_Awake()
    {
        throw new NotImplementedException();
    }

    public void OnEnable()
    {
        this.Inner_Enable();
        return;
    }

    public virtual void Inner_Enable()
    {
        throw new NotImplementedException();
    }

    public void Start()
    {
        this.Inner_Start();
        return;
    }

    public virtual void Inner_Start()
    {
        throw new NotImplementedException();
    }

    public void Update()
    {
        this.Inner_Update();
        return;
    }

    public virtual void Inner_Update()
    {
        throw new NotImplementedException();
    }

    public void LateUpdate()
    {
        this.Inner_LateUpdate();
        return;
    }

    public virtual void Inner_LateUpdate()
    {
        throw new NotImplementedException();
    }

    public virtual bool IsCrossFade()
    {
        throw new NotImplementedException();
    }

    public virtual bool IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE DKCINHCHMBM)
    {
        throw new NotImplementedException();
    }

    public virtual void OnReceiveAnimEvent(string DOHKEPLHLIO)
    {
        throw new NotImplementedException();
    }

    public virtual void SetAnimationID()
    {
        throw new NotImplementedException();
    }

    public void OnDestroy()
    {
        PawnResource pPVar1;

        pPVar1 = this.HPOFEHFBNFI;
        if ((pPVar1) != (null))
        {
            pPVar1.Inner_Destroy();
        }
        this.Inner_Destroy();
        return;
    }

    public virtual void Inner_Destroy()
    {
        throw new NotImplementedException();
    }

    public void ResetBottomShadow()
    {
        Vector3 value;
        bool bVar1;
        EGRAPHIC_QUALITY_TYPE uVar2;
        int iVar3;
        LowShadowInfo pDVar6;
        Transform pDVar4;
        LowShadowInfo this_00;
        Transform pDVar5;
        UPResourceManager this_01;
        GameObject pMVar7;
        Transform pTVar7;
        Transform value_00;
        MeshRenderer pMVar8;
        MeshRenderer this_02;
        Material this_03;
        int iVar8;
        List<Transform> this_04;
        List<Transform> pLVar10;
        List<LowShadowInfo> pLVar9;
        GameObject pSVar10;
        List<Transform> pLVar11;
        List<Transform> pLVar12;
        Vector3 other;
        Color CVar11;
        Vector3 local_80;

        uVar2 = (EGRAPHIC_QUALITY_TYPE)LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        if (uVar2 == EGRAPHIC_QUALITY_TYPE.LOW)
        {
            bVar1 = this.EHOLBFPCOKE.GetIsForceShadowOff();
            if (!(bVar1))
            {
                pLVar9 = this.FLAKIDFIIIE;
                if ((pLVar9) == (null))
                {
                    pLVar9 = new();
                    this.FLAKIDFIIIE = pLVar9;
                }
                iVar3 = pLVar9.Count;
                if ((iVar3) < (1))
                {
                    this_04 = this.EHOLBFPCOKE.ShadowTransformList;
                    iVar3 = this_04.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar10 = this.EHOLBFPCOKE.ShadowTransformList;
                        pDVar4 = this.GetRootBoneTransform();
                        pLVar10.Add(pDVar4);
                    }
                    iVar8 = 0;
                    while (true)
                    {
                        pLVar11 = this.EHOLBFPCOKE.ShadowTransformList;
                        iVar3 = pLVar11.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        this_00 = new();
                        pLVar12 = this.EHOLBFPCOKE.ShadowTransformList;
                        pDVar5 = pLVar12[iVar8];
                        this_00.mRootBone = pDVar5;
                        this_01 = UPResourceManager.Instance;
                        pMVar7 = this_01.LoadResource<GameObject>(GameDefine.RESOURCE_NAME_BOTTOM_SHADOW, null, -(1), null, UPSoundManager.Type.None);
                        this_00.mGoBottomShadow = pMVar7;
                        pTVar7 = pMVar7.transform;
                        value_00 = this.transform;
                        pTVar7.parent = (value_00);
                        pTVar7 = this_00.mGoBottomShadow.transform;
                        local_80 = new(HNCFEPOAJJP, 1.0f, HNCFEPOAJJP);
                        value.z = local_80.z;
                        value.x = local_80.x;
                        value.y = local_80.y;
                        pTVar7.localScale = (value);
                        pMVar8 = this_00.mGoBottomShadow.GetComponentInChildren<MeshRenderer>();
                        this_00.mBottomShadowMeshRenderer = pMVar8;
                        bVar1 = pMVar8 != null;
                        if (bVar1)
                        {
                            this_02 = this_00.mGoBottomShadow.GetComponentInChildren<MeshRenderer>();
                            this_03 = this_02.material;
                            CVar11 = this_03.GetColor(CommonRscEnumData.mID_TintColor_ShaderName);
                            this_00.mBottomShadowAlpha = CVar11.a;
                        }
                        this.FLAKIDFIIIE.Add(this_00);
                        iVar8 = (iVar8) + (1);
                    }
                }
                iVar8 = 0;
                while (true)
                {
                    iVar3 = this.FLAKIDFIIIE.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        return;
                    }
                    pDVar6 = this.FLAKIDFIIIE[iVar8];
                    if ((pDVar6) == (null))
                    {
                        break;
                    }
                    pSVar10 = pDVar6.mGoBottomShadow;
                    UtilityClass.SetActiveSafe(pSVar10, true);
                    iVar8 = (iVar8) + (1);
                }
            }
        }
        pLVar9 = this.FLAKIDFIIIE;
        if ((pLVar9) != (null))
        {
            iVar8 = 0;
            while (true)
            {
                iVar3 = pLVar9.Count;
                if ((iVar3) <= (iVar8))
                {
                    break;
                }
                pDVar6 = this.FLAKIDFIIIE[iVar8];
                pSVar10 = pDVar6.mGoBottomShadow;
                UtilityClass.SetActiveSafe(pSVar10, false);
                pLVar9 = this.FLAKIDFIIIE;
                iVar8 = (iVar8) + (1);
            }
        }
        return;
    }

    public Transform GetRootBoneTransform()
    {
        Transform pTVar1;
        pTVar1 = this.EHOLBFPCOKE.GetRootBoneTransform();
        return pTVar1;
    }

    public Pawn()
    {
        List<Cloth> this_00;

        this_00 = new();
        this.CNKACNHGFKE = this_00;
        return;
    }

    public int GetUID()
    {
        return this.CNAIDFPLCIP;
    }

    public int GetCharacterTableID()
    {
        return this.PPBLMDNHDHG;
    }

    public CharRscTableStr GetCharRscTable()
    {
        EquipmentCostumeStr local_40;

        local_40 = this.NFKJJIJFEDH;
        return Helper.GetCharRscTable(this.PPBLMDNHDHG, local_40);
    }

    public bool GetVisible()
    {
        bool bVar2;
        SkinnedMeshRenderer this_00;

        this_00 = this.LHFOMFAIACE[0];
        bVar2 = this_00.enabled;
        return bVar2;
    }

    internal Vector3 GetOffsetForUIDamage()
    {
        throw new NotImplementedException();
    }

    internal Vector3 GetOffsetForUISpell()
    {
        throw new NotImplementedException();
    }

    internal int GetSkillIndex(BattlePawn aJJEPFPPHON)
    {
        throw new NotImplementedException();
    }

    public void SetActive(bool POCNBNHDDBG)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
        this.SetVisible(POCNBNHDDBG);
        return;
    }

    public void SetCharacterTable(int BPFMJAGIOGM, bool GFAKFHCILAJ)
    {
        EquipmentCostumeStr pGVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        UPResourceManager this_00;
        GameObject this_01;
        bool uVar5;
        EffectData pEVar7;
        CharacterTableStr GStack_108;

        this.PPBLMDNHDHG = BPFMJAGIOGM;
        pTVar4 = TableManager.Instance;
        GStack_108 = pTVar4.GetCharacterTable(this.PPBLMDNHDHG);
        this.DINHEABPNFO = GStack_108.mCharacterGroupUID;
        this.GPCFMINAABB = GStack_108.mLegendType;
        if ((GStack_108.mLegendType) == ELEGEND_CHAR_TYPE.NONE)
        {
            bVar2 = false;
        }
        else
        {
            pTVar4 = TableManager.Instance;
            var GStack_108_rsc = pTVar4.GetCharRscTable(BPFMJAGIOGM);
            bVar2 = string.IsNullOrEmpty(GStack_108_rsc.mLegendLoopEffectStr);
            if (!(bVar2))
            {
                iVar3 = GStack_108_rsc.mLegendLoopEffectStr.Length;
                if ((1) < (iVar3))
                {
                    pEVar7 = this.BLEGCNLMCKN;
                    bVar2 = pEVar7 == null;
                    if (bVar2)
                    {
                        this_00 = UPResourceManager.Instance;
                        this_01 = this_00.LoadResource<GameObject>(GStack_108_rsc.mLegendLoopEffectStr, null, -(1), null, UPSoundManager.Type.None);
                        pEVar7 = this_01.GetComponent<EffectData>();
                        this.BLEGCNLMCKN = pEVar7;
                        this.AddPlayEffectDataToList(pEVar7);
                        this.StartLegendLoopEffect();
                    }
                }
            }
            pTVar4 = TableManager.Instance;
            bVar2 = pTVar4.IsBlockedFunctionControl("133_8_1");
            pGVar1 = this.NFKJJIJFEDH;
            uVar5 = Inlined.FUN_01a26c44(pGVar1);
            if (bVar2)
            {
                if (uVar5 && !Inlined.FUN_01a26c1c(pGVar1))
                {
                    bVar2 = false;
                } else
                {
                    bVar2 = true;
                }
            }
            else if (uVar5 && Inlined.FUN_01a25c7c(pGVar1))
            {
                bVar2 = false;
            }
            else
            {
                bVar2 = true;
            }
        }
        this.SetActiveLegendEffect(bVar2);
        return;
    }

    public void SetCostume(EquipmentCostumeStr CDFDNGMFLDD)
    {
        this.NFKJJIJFEDH = CDFDNGMFLDD;
        return;
    }
}
