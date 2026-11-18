using FFmpeg.AutoGen;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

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
    public GameDefine.EPAWN_ANIMATION_TYPE GMEKPJMJDBJ;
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
        bool bVar1;
        int iVar2;
        GameObject pGVar3;
        Transform this_00;
        Dictionary<EPAWN_ANIMATION_TYPE, int> this_01;
        CharacterData pCVar4;
        Transform pUVar5;
        Animator pMVar6;
        List<Transform> pLVar7;
        Dictionary<EPAWN_ANIMATION_TYPE, Dictionary<string, List<EffectData>>> this_02;
        List<EffectData> this_03;
        Transform pDVar8;
        int index;
        Vector3 VVar10;

        this.PPBLMDNHDHG = 0;
        this.DINHEABPNFO = 0;
        pGVar3 = this.gameObject;
        this_00 = pGVar3.transform;
        VVar10 = this_00.localScale;
        this.FPDGPEJJMEK.x = VVar10.x;
        this.FPDGPEJJMEK.y = VVar10.y;
        this.FPDGPEJJMEK.z = VVar10.z;
        this.SetMyReference();
        this_01 = new();
        this.BAEAFMCBAOD = this_01;
        pGVar3 = this.gameObject;
        pCVar4 = pGVar3.GetComponent<CharacterData>();
        this.EHOLBFPCOKE = pCVar4;
        pUVar5 = this.GetComponent<Transform>();
        this.HFPOFOKKJBH = pUVar5;
        pGVar3 = this.gameObject;
        pMVar6 = pGVar3.GetComponentInChildren<Animator>();
        this.OLJJMNCCJCD = pMVar6;
        this.LHFOMFAIACE = new();
        this.LPDJGJLCFIN = new();
        this.HCFKIGPIGOO = new();
        this.AOHMMEJOBKD = new();
        this.MNKBEBCIFLA = false;
        this.SetShaderInfo();
        this.OHDLEBGPKIP = false;
        VVar10 = Vector3.zero;
        this.DGIAMMEIALM = EPAWN_ANIMATION_TYPE.NONE;
        this.GMEKPJMJDBJ = EPAWN_ANIMATION_TYPE.NONE;
        this.GJDOHCEJJNE.x = VVar10.x;
        this.GJDOHCEJJNE.y = VVar10.y;
        this.HNCFEPOAJJP = 1.0f;
        this.GJDOHCEJJNE.z = VVar10.z;
        this.OJELNAJCAIK = 0;
        this.AELEKEIHNMD = 0.0f;
        this.JICEAJHPAKN.mStoneShader = null;
        this.JICEAJHPAKN.mFreezeShader = null;
        this.JICEAJHPAKN.mTransparentShader = null;
        this.JICEAJHPAKN.mDieShader = null;
        this.JICEAJHPAKN.mAppearShader = null;
        this.JICEAJHPAKN.mBaseShader = null;
        this.HJPKPMPIGAA.mFreezeBumpMap = null;
        this.HJPKPMPIGAA.mFreezeStateTexture = null;
        this.HJPKPMPIGAA.mStoneBumpMap = null;
        this.HJPKPMPIGAA.mStoneStateTexture = null;
        this_02 = new();
        this.DILJGHGPEMP = this_02;
        this_03 = new();
        this.GKPOKGOGDDH = this_03;
        this.BLEGCNLMCKN = null;
        pLVar7 = this.EHOLBFPCOKE.GetClothTransformList();
        if ((pLVar7) != (null))
        {
            iVar2 = pLVar7.Count;
            if ((0) < (iVar2))
            {
                index = 0;
                do
                {
                    pDVar8 = pLVar7[index];
                    bVar1 = pDVar8 != null;
                    if (bVar1)
                    {
                        pDVar8 = pLVar7[index];
                        var pUVar5_cloth = pDVar8.GetComponent<Cloth>();
                        bVar1 = pUVar5_cloth != null;
                        if (bVar1)
                        {
                            this.CNKACNHGFKE.Add(pUVar5_cloth);
                        }
                    }
                    index = (index) + (1);
                    iVar2 = pLVar7.Count;
                } while ((index) < (iVar2));
            }
        }
        this.SetEnableAllCloths(false);
        return;
    }

    public virtual void SetMyReference()
    {
        WeakReference this_00;

        this_00 = new(this);
        this.PNJNKEPBPEK = this_00;
        return;
    }


    public void OnEnable()
    {
        this.Inner_Enable();
        return;
    }

    public virtual void Inner_Enable()
    {
        Vector3 value;
        bool bVar1;
        int uVar2;
        int iVar3;
        Transform pDVar4;
        LowShadowInfo pDVar4_lsi;
        LowShadowInfo this_00;
        UPResourceManager this_01;
        Material pMVar5;
        GameObject pMVar5_go; 
        Transform pTVar6;
        Transform value_00;
        MeshRenderer pMVar7;
        int iVar8;
        List<Transform> pLVar9;
        List<LowShadowInfo> pLVar10;
        GameObject pSVar11;
        Vector3 other;
        Color CVar12;
        Vector3 VStack_80;

        uVar2 = LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        if (uVar2 == (0))
        {
            bVar1 = this.EHOLBFPCOKE.GetIsForceShadowOff();
            if (!(bVar1))
            {
                pLVar10 = this.FLAKIDFIIIE;
                if ((pLVar10) == (null))
                {
                    pLVar10 = new();
                    this.FLAKIDFIIIE = pLVar10;
                }
                iVar3 = pLVar10.Count;
                if ((iVar3) < (1))
                {
                    pLVar9 = this.EHOLBFPCOKE.ShadowTransformList;
                    iVar3 = pLVar9.Count;
                    if ((iVar3) < (1))
                    {
                        pLVar9 = this.EHOLBFPCOKE.ShadowTransformList;
                        pDVar4 = this.GetRootBoneTransform();
                        pLVar9.Add(pDVar4);
                    }
                    iVar8 = 0;
                    while (true)
                    {
                        pLVar9 = this.EHOLBFPCOKE.ShadowTransformList;
                        iVar3 = pLVar9.Count;
                        if ((iVar3) <= (iVar8))
                        {
                            break;
                        }
                        this_00 = new();
                        pLVar9 = this.EHOLBFPCOKE.ShadowTransformList;
                        pDVar4 = pLVar9[iVar8];
                        this_00.mRootBone = pDVar4;
                        this_01 = UPResourceManager.Instance;
                        pMVar5_go = this_01.LoadResource<GameObject>(GameDefine.RESOURCE_NAME_BOTTOM_SHADOW, null, -(1), null, UPSoundManager.Type.None);
                        this_00.mGoBottomShadow = pMVar5_go;
                        pTVar6 = pMVar5_go.transform;
                        value_00 = this.transform;
                        pTVar6.parent = value_00;
                        pTVar6 = this_00.mGoBottomShadow.transform;
                        other.x = this.HNCFEPOAJJP;
                        other.y = 1.0f;
                        other.z = other.x;
                        VStack_80 = new(other.x, other.y, other.z);
                        value.z = VStack_80.z;
                        value.x = VStack_80.x;
                        value.y = VStack_80.y;
                        pTVar6.localScale = value;
                        pMVar7 = this_00.mGoBottomShadow.GetComponentInChildren<MeshRenderer>();
                        this_00.mBottomShadowMeshRenderer = pMVar7;
                        bVar1 = pMVar7 != null;
                        if (bVar1)
                        {
                            pMVar7 = this_00.mGoBottomShadow.GetComponentInChildren<MeshRenderer>();
                            pMVar5 = pMVar7.material;
                            CVar12 = pMVar5.GetColor(CommonRscEnumData.mID_TintColor_ShaderName);
                            this_00.mBottomShadowAlpha = CVar12.a;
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
                    pDVar4_lsi = this.FLAKIDFIIIE[iVar8];
                    if ((pDVar4_lsi) == (null))
                    {
                        break;
                    }
                    pSVar11 = pDVar4_lsi.mGoBottomShadow;
                    UtilityClass.SetActiveSafe(pSVar11, true);
                    iVar8 = (iVar8) + (1);
                }
            }
        }
        pLVar10 = this.FLAKIDFIIIE;
        if ((pLVar10) != (null))
        {
            iVar8 = 0;
            while (true)
            {
                iVar3 = pLVar10.Count;
                if ((iVar3) <= (iVar8))
                {
                    break;
                }
                pDVar4_lsi = this.FLAKIDFIIIE[iVar8];
                pSVar11 = pDVar4_lsi.mGoBottomShadow;
                UtilityClass.SetActiveSafe(pSVar11, false);
                pLVar10 = this.FLAKIDFIIIE;
                iVar8 = (iVar8) + (1);
            }
        }
        return;
    }


    public void Start()
    {
        this.Inner_Start();
        return;
    }

    public virtual void Inner_Start()
    {
        bool bVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        Shader pOVar5;
        SkinnedMeshRenderer pDVar6;
        Material pMVar7;
        Shader pSVar8;
        TableManager pTVar9;
        UPResourceManager pUVar10;
        Texture pTVar11;
        int index;
        CharacterData pCVar12;
        List<SkinnedMeshRenderer> this_00;
        CommonRscEnumData.Data pCVar13;
        CommonRscStr GStack_d0;
        CommonRscStr GStack_b0;
        PawnShaderInfoStr GStack_90;
        CommonRscStr GStack_90_rsc;

        pOVar5 = this.EHOLBFPCOKE.GetShader_Base();
        bVar1 = pOVar5 == null;
        if (bVar1)
        {
            if (((this.BFNNNHOODEO) == (null)) || this.BFNNNHOODEO.Count < 1)
            {
                this_00 = this.LHFOMFAIACE;
            }
            else
            {
                GStack_90 = this.BFNNNHOODEO[0];
                pOVar5 = GStack_90.mBaseShader;
                bVar1 = pOVar5 != null;
                if (!(bVar1))
                {
                    this_00 = this.LHFOMFAIACE;
                } else
                {
                    index = 0;
                    while (true)
                    {
                        iVar4 = this.BFNNNHOODEO.Count;
                        this_00 = this.LHFOMFAIACE;
                        if ((iVar4) <= (index))
                        {
                            break;
                        }
                        pDVar6 = this_00[index];
                        pMVar7 = pDVar6.material;
                        GStack_90 = this.BFNNNHOODEO[index];
                        pMVar7.shader = GStack_90.mBaseShader;
                        index = (index) + (1);
                    }
                }
            }
            pDVar6 = this_00[0];
            pMVar7 = pDVar6.material;
            pSVar8 = pMVar7.shader;
        }
        else
        {
            pSVar8 = this.EHOLBFPCOKE.GetShader_Base();
        }
        this.JICEAJHPAKN.mBaseShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterFreeze_ShaderName;
        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
        this.JICEAJHPAKN.mFreezeShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterStone_ShaderName;
        GStack_b0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_b0.mRscInfoStr);
        this.JICEAJHPAKN.mStoneShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterTransparent_ShaderName;
        GStack_d0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_d0.mRscInfoStr);
        this.JICEAJHPAKN.mTransparentShader = pSVar8;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_FREEZE_STATE, null, -(1), null, UPSoundManager.Type.None);
        this.HJPKPMPIGAA.mFreezeStateTexture = pTVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_FREEZE_BUMPMAP, null, -(1), null, UPSoundManager.Type.None);
        this.HJPKPMPIGAA.mFreezeBumpMap = pTVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_STONE_STATE, null, -(1), null, UPSoundManager.Type.None);
        this.HJPKPMPIGAA.mStoneStateTexture = pTVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_STONE_BUMPMAP, null, -(1), null, UPSoundManager.Type.None);
        pCVar12 = this.EHOLBFPCOKE;
        this.HJPKPMPIGAA.mStoneBumpMap = pTVar11;
        bVar1 = pCVar12.IsShouldApplyAlphaTest();
        bVar2 = this.EHOLBFPCOKE.IsShouldApplyShader_Blend();
        bVar3 = this.EHOLBFPCOKE.IsShouldApplyShader_Appear();
        if (bVar1)
        {
            if (bVar2)
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                    }
                    this.JICEAJHPAKN.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (bVar1)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                    bVar1 = pOVar5 == null;
                    if (!(bVar1))
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    } else
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    }
                }
            }
            else
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                    bVar1 = pOVar5;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                    }
                    this.JICEAJHPAKN.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (bVar1)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    } else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    }
                }
            }
        }
        else if (bVar2)
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                }
                this.JICEAJHPAKN.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (bVar1)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                } else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                }
            }
        }
        else
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                }
                this.JICEAJHPAKN.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (bVar1)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                } else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                }
            }
        }
        iVar4 = this.HCFKIGPIGOO.Count;
        if ((iVar4) < (1))
        {
            return;
        }
        pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Base();
        bVar1 = pOVar5 == null;
        if (bVar1)
        {
            if ((this.MNKBEBCIFLA) == (false))
            {
                pDVar6 = this.HCFKIGPIGOO[0];
                pMVar7 = pDVar6.material;
                pSVar8 = pMVar7.shader;
                this.GCPJBDHNMLL.mBaseShader = pSVar8;
            } else
            {
                iVar4 = this.GOKCONGOAIH.Count;
                if ((iVar4) < (1))
                {
                    pDVar6 = this.HCFKIGPIGOO[0];
                    pMVar7 = pDVar6.material;
                    pSVar8 = pMVar7.shader;
                    this.GCPJBDHNMLL.mBaseShader = pSVar8;
                } else
                {
                    GStack_90 = this.GOKCONGOAIH[0];
                    pOVar5 = GStack_90.mBaseShader;
                    bVar1 = pOVar5 != null;
                    if (!(bVar1))
                    {
                        pDVar6 = this.HCFKIGPIGOO[0];
                        pMVar7 = pDVar6.material;
                        pSVar8 = pMVar7.shader;
                        this.GCPJBDHNMLL.mBaseShader = pSVar8;
                    } else
                    {
                        GStack_90 = this.GOKCONGOAIH[0];
                        this.GCPJBDHNMLL.mBaseShader = GStack_90.mBaseShader;
                    }
                }
            }
        }
        else
        {
            pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Base();
            this.GCPJBDHNMLL.mBaseShader = pSVar8;
        }
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterFreeze_ShaderName;
        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
        this.GCPJBDHNMLL.mFreezeShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterStone_ShaderName;
        GStack_b0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_b0.mRscInfoStr);
        this.GCPJBDHNMLL.mStoneShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterTransparent_ShaderName;
        GStack_d0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_d0.mRscInfoStr);
        pCVar12 = this.EHOLBFPCOKE;
        this.GCPJBDHNMLL.mTransparentShader = pSVar8;
        bVar1 = pCVar12.IsShouldApplyAlphaTest();
        bVar2 = this.EHOLBFPCOKE.IsShouldApplyShader_Blend();
        bVar3 = this.EHOLBFPCOKE.IsShouldApplyShader_Appear();
        if (bVar1)
        {
            if (bVar2)
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    }
                    this.GCPJBDHNMLL.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (!(bVar1))
                {
                    return;
                }
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    this.GCPJBDHNMLL.mDieShader = pSVar8;
                    return;
                }
            }
            else
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                        GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    }
                    this.GCPJBDHNMLL.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (!(bVar1))
                {
                    return;
                }
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                    this.GCPJBDHNMLL.mDieShader = pSVar8;
                    return;
                }
            }
        }
        else if (bVar2)
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                }
                this.GCPJBDHNMLL.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (!(bVar1))
            {
                return;
            }
            pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
            bVar1 = pOVar5 == null;
            if (bVar1)
            {
                pTVar9 = TableManager.Instance;
                pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                this.GCPJBDHNMLL.mDieShader = pSVar8;
                return;
            }
        }
        else
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                    GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                }
                this.GCPJBDHNMLL.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (!(bVar1))
            {
                return;
            }
            pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
            bVar1 = pOVar5 == null;
            if (bVar1)
            {
                pTVar9 = TableManager.Instance;
                pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                GStack_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                pSVar8 = Shader.Find(GStack_90_rsc.mRscInfoStr);
                this.GCPJBDHNMLL.mDieShader = pSVar8;
                return;
            }
        }
        pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Die();
        this.GCPJBDHNMLL.mDieShader = pSVar8;
        return;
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
        bool bVar1;
        int iVar2;
        LowShadowInfo pDVar3;
        int index;
        List<LowShadowInfo> this_00;
        GameObject x;
        Transform pTVar3;
        Vector3 VVar5;
        Vector3 VVar6;
        Vector3 local_70;

        this_00 = this.FLAKIDFIIIE;
        if ((this_00) != (null))
        {
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar3 = this.FLAKIDFIIIE[index];
                x = pDVar3.mGoBottomShadow;
                bVar1 = x != null;
                if (bVar1)
                {
                    bVar1 = pDVar3.mGoBottomShadow.activeSelf;
                    if (bVar1)
                    {
                        pTVar3 = pDVar3.mRootBone;
                        bVar1 = pTVar3 != null;
                        if (bVar1)
                        {
                            pTVar3 = pDVar3.mGoBottomShadow.transform;
                            VVar5 = pDVar3.mRootBone.position;
                            VVar6 = pDVar3.mRootBone.position;
                            VVar5.z = VVar6.z;
                            VVar5.y = 0.0f;
                            local_70 = new(VVar5.x, VVar5.y, VVar5.z);
                            VVar6.z = local_70.z;
                            VVar6.x = local_70.x;
                            VVar6.y = local_70.y;
                            pTVar3.position = VVar6;
                        }
                    }
                }
                this_00 = this.FLAKIDFIIIE;
                index = (index) + (1);
            }
        }
        return;
    }

    public virtual bool IsCrossFade()
    {
        return false;
    }

    public virtual bool IsEndPlayAnimation(EPAWN_ANIMATION_TYPE DKCINHCHMBM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        string message;
        GameObject context;
        float fVar4;
        AnimatorStateInfo AStack_60;

        bVar1 = this.BAEAFMCBAOD.ContainsKey(DKCINHCHMBM);
        if (bVar1)
        {
            var uStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
            AStack_60 = uStack_88;
            iVar2 = Inlined.FUN_0160dca8(AStack_60);
            iVar3 = this.BAEAFMCBAOD[DKCINHCHMBM];
            if ((iVar2) == (iVar3))
            {
                uStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
                AStack_60 = uStack_88;
                fVar4 = Inlined.FUN_0160dcb0(AStack_60);
                if ((1.0f) <= (fVar4))
                {
                    return true;
                }
            }
            bVar1 = false;
        }
        else
        {
            message = UtilityClass.StrFormat("No Exist Animation [{0}]", DKCINHCHMBM);
            context = this.gameObject;
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, context);
            bVar1 = true;
        }
        return bVar1;
    }

    public virtual void OnReceiveAnimEvent(string DOHKEPLHLIO)
    {
        return;
    }

    public virtual void SetAnimationID()
    {
        BAEAFMCBAOD.Clear();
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
        bool bVar1;
        int iVar2;
        bool uVar3;
        List<EffectData> lVar4;
        Dictionary<string, List<EffectData>> this_01;
        LowShadowInfo pDVar5;
        LowShadowInfo this_02;
        int iVar6;
        CharacterData pCVar7;
        EffectData x;
        List<Cloth> this_03;
        List<Cloth> pLVar8;
        List<SkinnedMeshRenderer> pLVar8_1;
        List<Material> pLVar8_2;
        List<SkinnedMeshRenderer> pLVar8_3;
        List<Material> pLVar8_4;
        List<EffectData> pLVar8_5;
        List<LowShadowInfo> pLVar8_6;
        List<EffectData> pLVar9;
        List<LowShadowInfo> this_04;
        GameObject pSVar10;
        List<PawnShaderInfoStr> pLVar11;
        PawnShaderInfoStr GStack_110;

        this.StopAllPlayEffectData();
        this_03 = this.CNKACNHGFKE;
        this.HFPOFOKKJBH = null;
        this.OLJJMNCCJCD = null;
        if ((this_03) != (null))
        {
            iVar6 = 0;
            while (true)
            {
                iVar2 = this_03.Count;
                pLVar8 = this.CNKACNHGFKE;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pLVar8[iVar6] = null;
                this_03 = this.CNKACNHGFKE;
                iVar6 = (iVar6) + (1);
            }
            pLVar8.Clear();
        }
        if ((this.LHFOMFAIACE) != (null))
        {
            iVar2 = this.LHFOMFAIACE.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar8_1 = this.LHFOMFAIACE;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pLVar8_1[iVar6] = null;
                iVar6 = (iVar6) + (1);
            }
            pLVar8_1.Clear();
        }
        if ((this.LPDJGJLCFIN) != (null))
        {
            iVar2 = this.LPDJGJLCFIN.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar8_2 = this.LPDJGJLCFIN;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pLVar8_2[iVar6] = null;
                iVar6 = (iVar6) + (1);
            }
            pLVar8_2.Clear();
        }
        if ((this.BFNNNHOODEO) != (null))
        {
            iVar2 = this.BFNNNHOODEO.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar11 = this.BFNNNHOODEO;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                GStack_110 = pLVar11[iVar6];
                iVar6 = (iVar6) + (1);
            }
            pLVar11.Clear();
        }
        if ((this.HCFKIGPIGOO) != (null))
        {
            iVar2 = this.HCFKIGPIGOO.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar8_3 = this.HCFKIGPIGOO;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pLVar8_3[iVar6] = null;
                iVar6 = (iVar6) + (1);
            }
            pLVar8_3.Clear();
        }
        if ((this.AOHMMEJOBKD) != (null))
        {
            iVar2 = this.AOHMMEJOBKD.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar8_4 = this.AOHMMEJOBKD;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pLVar8_4[iVar6] = null;
                iVar6 = (iVar6) + (1);
            }
            pLVar8_4.Clear();
        }
        if ((this.GOKCONGOAIH) != (null))
        {
            iVar2 = this.GOKCONGOAIH.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar11 = this.GOKCONGOAIH;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                GStack_110 = pLVar11[iVar6];
                iVar6 = (iVar6) + (1);
            }
            pLVar11.Clear();
        }
        pCVar7 = this.EHOLBFPCOKE;
        bVar1 = pCVar7 != null;
        if (bVar1)
        {
            pCVar7 = this.EHOLBFPCOKE;
            Destroy(pCVar7);
        }
        if ((this.BAEAFMCBAOD) != (null))
        {
            this.BAEAFMCBAOD.Clear();
        }
        this.CCLLAOJHONO = null;
        this.JICEAJHPAKN = new();
        if ((this.DILJGHGPEMP) != (null))
        {
            var GStack_110_1 = this.DILJGHGPEMP.GetEnumerator();
            var pDStack_90 = GStack_110_1;
            uVar3 = pDStack_90.MoveNext();
            while (uVar3)
            {
                var auVar12 = pDStack_90.Current;
                var auStack_d0 = auVar12;
                var this_00 = auStack_d0.Value;
                var GStack_110_2 = this_00.GetEnumerator();
                var pDStack_c0 = GStack_110_2;
                while (true)
                {
                    uVar3 = pDStack_c0.MoveNext();
                    if (!uVar3)
                    {
                        break;
                    }
                    var auVar12_1 = pDStack_c0.Current;
                    var auStack_e0 = auVar12_1;
                    lVar4 = auStack_e0.Value;
                    if ((lVar4) != null)
                    {
                        auVar12_1 = pDStack_c0.Current;
                        auStack_e0 = auVar12_1;
                        pLVar8_5 = auStack_e0.Value;
                        iVar6 = 0;
                        while (true)
                        {
                            iVar2 = pLVar8_5.Count;
                            if ((iVar2) <= (iVar6))
                            {
                                break;
                            }
                            pLVar8_5[iVar6] = null;
                            iVar6 = (iVar6) + (1);
                        }
                        auVar12_1 = pDStack_c0.Current;
                        auStack_e0 = auVar12_1;
                        pLVar8_5 = auStack_e0.Value;
                        pLVar8_5.Clear();
                    }
                }
                auVar12 = pDStack_90.Current;
                auStack_d0 = auVar12;
                this_01 = auStack_d0.Value;
                this_01.Clear();
                uVar3 = pDStack_90.MoveNext();
            }
            this.DILJGHGPEMP.Clear();
        }
        pLVar9 = this.GKPOKGOGDDH;
        if ((pLVar9) != (null))
        {
            iVar6 = 0;
            while (true)
            {
                iVar2 = pLVar9.Count;
                pLVar9 = this.GKPOKGOGDDH;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pLVar9[iVar6] = null;
                pLVar9 = this.GKPOKGOGDDH;
                iVar6 = (iVar6) + (1);
            }
            pLVar9.Clear();
        }
        this_04 = this.FLAKIDFIIIE;
        this.CCLLAOJHONO = null;
        if ((this_04) != (null))
        {
            iVar6 = 0;
            while (true)
            {
                iVar2 = this_04.Count;
                pLVar8_6 = this.FLAKIDFIIIE;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pDVar5 = pLVar8_6[iVar6];
                pSVar10 = pDVar5.mGoBottomShadow;
                bVar1 = pSVar10 != null;
                if (bVar1)
                {
                    pDVar5 = this.FLAKIDFIIIE[iVar6];
                    pSVar10 = pDVar5.mGoBottomShadow;
                    Destroy(pSVar10);
                }
                this_02 = this.FLAKIDFIIIE[iVar6];
                this_02.Clear();
                this_04 = this.FLAKIDFIIIE;
                iVar6 = (iVar6) + (1);
            }
            pLVar8_6.Clear();
        }
        x = this.BLEGCNLMCKN;
        bVar1 = x != null;
        if (bVar1)
        {
            Destroy(this.BLEGCNLMCKN.gameObject);
            this.BLEGCNLMCKN = null;
        }
        this.HPOFEHFBNFI = null;
        return;
    }

    public void StopAllPlayEffectData()
    {
        bool bVar1;
        int iVar2;
        EffectData pDVar3;
        EffectData pDVar4;
        EffectData this_00;
        EffectData pDVar5;
        int index;
        List<EffectData> this_01;

        index = 0;
        while (true)
        {
            iVar2 = this.GKPOKGOGDDH.Count;
            this_01 = this.GKPOKGOGDDH;
            if ((iVar2) <= (index))
            {
                this_01.Clear();
                return;
            }
            pDVar3 = this_01[index];
            bVar1 = pDVar3.InactiveShow_DuringLifeTime;
            pDVar4 = this.GKPOKGOGDDH[index];
            pDVar4.InactiveShow_DuringLifeTime = false;
            this_00 = this.GKPOKGOGDDH[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Stop(false);
            pDVar5 = this.GKPOKGOGDDH[index];
            pDVar5.InactiveShow_DuringLifeTime = bVar1;
            this.GKPOKGOGDDH[index] = null;
            index = (index) + (1);
        }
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

    public virtual Transform GetRootBoneTransform()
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

    public Vector3 GetOffsetForUIDamage()
    {
        CharacterData this_00;
        Vector3 VVar2;

        this_00 = this.EHOLBFPCOKE;
        VVar2 = this_00.GetOffsetUIDamage();
        return VVar2;
    }

    public Vector3 GetOffsetForUISpell()
    {
        Vector3 VVar1;
        VVar1 = this.EHOLBFPCOKE.GetOffsetUISpell();
        return VVar1;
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

    public void AddPlayEffectDataToList(EffectData FIKNACCLJFO)
    {
        this.GKPOKGOGDDH.Add(FIKNACCLJFO);
        return;
    }

    public PawnAnimationEffectDataInfo GetAnimationEffectDataInfo(EPAWN_ANIMATION_TYPE EPBKNNCHPCA)
    {
        PawnAnimationEffectDataInfo GVar1;
        GVar1 = this.EHOLBFPCOKE.GetAnimationEffectDataInfo(EPBKNNCHPCA);
        return GVar1;
    }

    public virtual GameObject GetSummonGimmickChangePositionEffect()
    {
        return null;
    }

    public Transform GetTransform()
    {
        GameObject this_00;
        Transform pTVar1;
        this_00 = this.gameObject;
        pTVar1 = this_00.transform;
        return pTVar1;
    }

    public void SetActiveLegendEffect(bool KFANMCOGEGM)
    {
        SkinnedMeshRenderer pOVar1;
        Shader pOVar1_shader;
        bool bVar2;
        int iVar3;
        List<PawnMeshRendererInfoStr> pLVar4;
        int iVar5;
        List<PawnShaderInfoStr> pLVar6;
        PawnMeshRendererInfoStr local_f8;
        PawnShaderInfoStr local_90;

        this.MNKBEBCIFLA = KFANMCOGEGM;
        pLVar4 = this.EHOLBFPCOKE.GetWeaponSkinnedMeshRendererList();
        iVar3 = pLVar4.Count;
        if ((0) < (iVar3))
        {
            local_f8 = pLVar4[0];
            pOVar1 = local_f8.mSkinnedMeshRenderer;
            bVar2 = pOVar1 != null;
            if ((bVar2) && ((this.GOKCONGOAIH) != (null)))
            {
                local_f8 = pLVar4[0];
                pOVar1_shader = local_f8.mLegendShaderInfo.mBaseShader;
                bVar2 = pOVar1_shader != null;
                if (bVar2)
                {
                    this.GOKCONGOAIH.Clear();
                    iVar5 = 0;
                    if (KFANMCOGEGM)
                    {
                        while (true)
                        {
                            iVar3 = pLVar4.Count;
                            if ((iVar3) <= (iVar5))
                            {
                                break;
                            }
                            pLVar6 = this.GOKCONGOAIH;
                            local_f8 = pLVar4[iVar5];
                            local_90 = local_f8.mLegendShaderInfo;
                            pLVar6.Add(local_90);
                            iVar5 = (iVar5) + (1);
                        }
                    }
                    else
                    {
                        while (true)
                        {
                            iVar3 = pLVar4.Count;
                            if ((iVar3) <= (iVar5))
                            {
                                break;
                            }
                            pLVar6 = this.GOKCONGOAIH;
                            local_f8 = pLVar4[iVar5];
                            local_90 = local_f8.mShaderInfo;
                            pLVar6.Add(local_90);
                            iVar5 = (iVar5) + (1);
                        }
                    }
                }
            }
        }
        pLVar4 = this.EHOLBFPCOKE.GetCharacterSkinnedMeshRenderer();
        if ((pLVar4) != (null))
        {
            iVar3 = pLVar4.Count;
            if ((0) < (iVar3))
            {
                local_f8 = pLVar4[0];
                bVar2 = local_f8.mSkinnedMeshRenderer != null;
                if ((bVar2) && ((this.BFNNNHOODEO) != (null)))
                {
                    local_f8 = pLVar4[0];
                    pOVar1_shader = local_f8.mLegendShaderInfo.mBaseShader;
                    bVar2 = pOVar1_shader != null;
                    if (bVar2)
                    {
                        this.BFNNNHOODEO.Clear();
                        if (KFANMCOGEGM)
                        {
                            iVar5 = 0;
                            while (true)
                            {
                                iVar3 = pLVar4.Count;
                                if ((iVar3) <= (iVar5))
                                {
                                    break;
                                }
                                pLVar6 = this.BFNNNHOODEO;
                                local_f8 = pLVar4[iVar5];
                                local_90 = local_f8.mLegendShaderInfo;
                                pLVar6.Add(local_90);
                                iVar5 = (iVar5) + (1);
                            }
                        }
                        else
                        {
                            iVar5 = 0;
                            while (true)
                            {
                                iVar3 = pLVar4.Count;
                                if ((iVar3) <= (iVar5))
                                {
                                    break;
                                }
                                pLVar6 = this.BFNNNHOODEO;
                                local_f8 = pLVar4[iVar5];
                                local_90 = local_f8.mShaderInfo;
                                pLVar6.Add(local_90);
                                iVar5 = (iVar5) + (1);
                            }
                        }
                    }
                }
            }
            this.SetShaders();
            return;
        }
    }

    public void SetShaders()
    {
        bool bVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        Shader pOVar5;
        SkinnedMeshRenderer pDVar6;
        Material pMVar7;
        Shader pSVar8;
        TableManager pTVar9;
        UPResourceManager pUVar10;
        Texture pTVar11;
        int index;
        CharacterData pCVar12;
        List<SkinnedMeshRenderer> this_00;
        CommonRscEnumData.Data pCVar13;
        CommonRscStr GStack_d0;
        CommonRscStr GStack_b0;
        PawnShaderInfoStr local_90;
        CommonRscStr local_90_rsc;

        pOVar5 = this.EHOLBFPCOKE.GetShader_Base();
        bVar1 = pOVar5 == null;
        if (bVar1)
        {
            if (((this.BFNNNHOODEO) == (null)) || BFNNNHOODEO.Count < 1)
            {
                this_00 = this.LHFOMFAIACE;
            }
            else
            {
                local_90 = this.BFNNNHOODEO[0];
                pOVar5 = local_90.mBaseShader;
                bVar1 = pOVar5 != null;
                if (!(bVar1))
                {
                    this_00 = this.LHFOMFAIACE;
                } else
                {
                    index = 0;
                    while (true)
                    {
                        iVar4 = this.BFNNNHOODEO.Count;
                        this_00 = this.LHFOMFAIACE;
                        if ((iVar4) <= (index))
                        {
                            break;
                        }
                        pDVar6 = this_00[index];
                        pMVar7 = pDVar6.material;
                        local_90 = this.BFNNNHOODEO[index];
                        pMVar7.shader = local_90.mBaseShader;
                        index = (index) + (1);
                    }
                }
            }
            pDVar6 = this_00[0];
            pMVar7 = pDVar6.material;
            pSVar8 = pMVar7.shader;
        }
        else
        {
            pSVar8 = this.EHOLBFPCOKE.GetShader_Base();
        }
        this.JICEAJHPAKN.mBaseShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterFreeze_ShaderName;
        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
        this.JICEAJHPAKN.mFreezeShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterStone_ShaderName;
        GStack_b0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_b0.mRscInfoStr);
        this.JICEAJHPAKN.mStoneShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterTransparent_ShaderName;
        GStack_d0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_d0.mRscInfoStr);
        this.JICEAJHPAKN.mTransparentShader = pSVar8;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_FREEZE_STATE, null, -(1), null, UPSoundManager.Type.None);
        this.HJPKPMPIGAA.mFreezeStateTexture = pTVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_FREEZE_BUMPMAP, null, -(1), null, UPSoundManager.Type.None);
        this.HJPKPMPIGAA.mFreezeBumpMap = pTVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_STONE_STATE, null, -(1), null, UPSoundManager.Type.None);
        this.HJPKPMPIGAA.mStoneStateTexture = pTVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar11 = pUVar10.LoadResource<Texture>(GameDefine.TEXTURE_STONE_BUMPMAP, null, -(1), null, UPSoundManager.Type.None);
        pCVar12 = this.EHOLBFPCOKE;
        this.HJPKPMPIGAA.mStoneBumpMap = pTVar11;
        bVar1 = pCVar12.IsShouldApplyAlphaTest();
        bVar2 = this.EHOLBFPCOKE.IsShouldApplyShader_Blend();
        bVar3 = this.EHOLBFPCOKE.IsShouldApplyShader_Appear();
        if (bVar1)
        {
            if (bVar2)
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                    }
                    this.JICEAJHPAKN.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (bVar1)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                    bVar1 = pOVar5 == null;
                    if (!(bVar1))
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    } else
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    }
                }
            }
            else
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                    bVar1 = pOVar5;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                    }
                    this.JICEAJHPAKN.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (bVar1)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    } else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                        this.JICEAJHPAKN.mDieShader = pSVar8;
                    }
                }
            }
        }
        else if (bVar2)
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                }
                this.JICEAJHPAKN.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (bVar1)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                }
            }
        }
        else
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Appear();
                }
                this.JICEAJHPAKN.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (bVar1)
            {
                pOVar5 = this.EHOLBFPCOKE.GetShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                } 
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetShader_Die();
                    this.JICEAJHPAKN.mDieShader = pSVar8;
                }
            }
        }
        iVar4 = this.HCFKIGPIGOO.Count;
        if ((iVar4) < (1))
        {
            return;
        }
        pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Base();
        bVar1 = pOVar5 == null;
        if (bVar1)
        {
            if ((this.MNKBEBCIFLA) == (false))
            {
                pDVar6 = this.HCFKIGPIGOO[0];
                pMVar7 = pDVar6.material;
                pSVar8 = pMVar7.shader;
                this.GCPJBDHNMLL.mBaseShader = pSVar8;
            }
            else
            {
                iVar4 = this.GOKCONGOAIH.Count;
                if ((iVar4) < (1))
                {
                    pDVar6 = this.HCFKIGPIGOO[0];
                    pMVar7 = pDVar6.material;
                    pSVar8 = pMVar7.shader;
                    this.GCPJBDHNMLL.mBaseShader = pSVar8;
                } else
                {
                    local_90 = this.GOKCONGOAIH[0];
                    pOVar5 = local_90.mBaseShader;
                    bVar1 = pOVar5 != null;
                    if (!(bVar1))
                    {
                        pDVar6 = this.HCFKIGPIGOO[0];
                        pMVar7 = pDVar6.material;
                        pSVar8 = pMVar7.shader;
                        this.GCPJBDHNMLL.mBaseShader = pSVar8;
                    } 
                    else
                    {
                        local_90 = this.GOKCONGOAIH[0];
                        this.GCPJBDHNMLL.mBaseShader = local_90.mBaseShader;
                    }
                }
            }
        }
        else
        {
            pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Base();
            this.GCPJBDHNMLL.mBaseShader = pSVar8;
        }
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterFreeze_ShaderName;
        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
        this.GCPJBDHNMLL.mFreezeShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterStone_ShaderName;
        GStack_b0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_b0.mRscInfoStr);
        this.GCPJBDHNMLL.mStoneShader = pSVar8;
        pTVar9 = TableManager.Instance;
        pCVar13 = CommonRscEnumData.mStr_CharacterTransparent_ShaderName;
        GStack_d0 = pTVar9.GetCommonRscInfo(pCVar13.mId);
        pSVar8 = Shader.Find(GStack_d0.mRscInfoStr);
        pCVar12 = this.EHOLBFPCOKE;
        this.GCPJBDHNMLL.mTransparentShader = pSVar8;
        bVar1 = pCVar12.IsShouldApplyAlphaTest();
        bVar2 = this.EHOLBFPCOKE.IsShouldApplyShader_Blend();
        bVar3 = this.EHOLBFPCOKE.IsShouldApplyShader_Appear();
        if (bVar1)
        {
            if (bVar2)
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    }
                    this.GCPJBDHNMLL.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (!(bVar1))
                {
                    return;
                }
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolveBlend_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    this.GCPJBDHNMLL.mDieShader = pSVar8;
                    return;
                }
            }
            else
            {
                if (bVar3)
                {
                    pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    bVar1 = pOVar5 == null;
                    if (bVar1)
                    {
                        pTVar9 = TableManager.Instance;
                        pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                        local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                        pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    }
                    else
                    {
                        pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                    }
                    this.GCPJBDHNMLL.mAppearShader = pSVar8;
                }
                bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
                if (!(bVar1))
                {
                    return;
                }
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterCutOutDissolve_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                    this.GCPJBDHNMLL.mDieShader = pSVar8;
                    return;
                }
            }
        }
        else if (bVar2)
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                }
                this.GCPJBDHNMLL.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (!(bVar1))
            {
                return;
            }
            pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
            bVar1 = pOVar5 == null;
            if (bVar1)
            {
                pTVar9 = TableManager.Instance;
                pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolveBlend_ShaderName;
                local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                this.GCPJBDHNMLL.mDieShader = pSVar8;
                return;
            }
        }
        else
        {
            if (bVar3)
            {
                pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                bVar1 = pOVar5 == null;
                if (bVar1)
                {
                    pTVar9 = TableManager.Instance;
                    pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                    local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                    pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                }
                else
                {
                    pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Appear();
                }
                this.GCPJBDHNMLL.mAppearShader = pSVar8;
            }
            bVar1 = this.EHOLBFPCOKE.IsShouldApplyShader_Die();
            if (!(bVar1))
            {
                return;
            }
            pOVar5 = this.EHOLBFPCOKE.GetWeaponShader_Die();
            bVar1 = pOVar5 == null;
            if (bVar1)
            {
                pTVar9 = TableManager.Instance;
                pCVar13 = CommonRscEnumData.mStr_CharacterBaseDissolve_ShaderName;
                local_90_rsc = pTVar9.GetCommonRscInfo(pCVar13.mId);
                pSVar8 = Shader.Find(local_90_rsc.mRscInfoStr);
                this.GCPJBDHNMLL.mDieShader = pSVar8;
                return;
            }
        }
        pSVar8 = this.EHOLBFPCOKE.GetWeaponShader_Die();
        this.GCPJBDHNMLL.mDieShader = pSVar8;
        return;
    }

    public virtual void SetVisible(bool FMJMPNAMHEN)
    {
        bool bVar1;
        int iVar2;
        SkinnedMeshRenderer pDVar3;
        int iVar4;
        EffectData pEVar5;

        iVar4 = 0;
        while (true)
        {
            iVar2 = this.LHFOMFAIACE.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            pDVar3 = this.LHFOMFAIACE[iVar4];
            pDVar3.enabled = FMJMPNAMHEN;
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar2 = this.HCFKIGPIGOO.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            pDVar3 = this.HCFKIGPIGOO[iVar4];
            pDVar3.enabled = FMJMPNAMHEN;
            iVar4 = (iVar4) + (1);
        }
        pEVar5 = this.BLEGCNLMCKN;
        bVar1 = pEVar5 != null;
        if (!(bVar1))
        {
            return;
        }
        pEVar5 = this.BLEGCNLMCKN;
        if (FMJMPNAMHEN)
        {
            pEVar5.ResetShowHide();
            return;
        }
        pEVar5.ShowHide();
        return;
    }

    public virtual void StartLegendLoopEffect()
    {
        IEnumerator routine;
        routine = this.InnerPlayLegendLoopEffect();
        this.StartCoroutine(routine);
        return;
    }

    public void PlayAnimationByName(EPAWN_ANIMATION_TYPE JCNKPBENKJK, bool MDDBAJEJDCF, int NLMDKEGPCAH, float GAFCMCNAFPO)
    {
        int iVar1;
        EPAWN_ANIMATION_TYPE bVar2;
        bool bVar3;
        int iVar4;
        bool uVar5;
        string message;
        GameObject context;
        Animator this_00;

#if UNITY_EDITOR
        LogClass.DebugLog($"Pawn {this.name} playing animation {JCNKPBENKJK} ({MDDBAJEJDCF}, {NLMDKEGPCAH}, {GAFCMCNAFPO})", LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, null);
#endif

        if ((this.GMEKPJMJDBJ) != EPAWN_ANIMATION_TYPE.FAIL)
        {
            bVar3 = this.BAEAFMCBAOD.ContainsKey(JCNKPBENKJK);
            if (bVar3)
            {
                if (!(MDDBAJEJDCF))
                {
                    iVar1 = this.OJELNAJCAIK;
                    iVar4 = this.BAEAFMCBAOD[JCNKPBENKJK];
                    if ((iVar1) == (iVar4))
                    {
                        return;
                    }
                }
                iVar4 = this.BAEAFMCBAOD[JCNKPBENKJK];
                bVar2 = this.GMEKPJMJDBJ;
                this.OJELNAJCAIK = iVar4;
                this.GMEKPJMJDBJ = JCNKPBENKJK;
                this.DGIAMMEIALM = bVar2;
                this.RemoveAnimationEffectDict(bVar2);
                if ((this.OLJJMNCCJCD) != (null))
                {
                    this.OLJJMNCCJCD.enabled = true;
                    uVar5 = this.IsCrossFade();
                    this_00 = this.OLJJMNCCJCD;
                    if (!uVar5)
                    {
                        this_00.Play(this.OJELNAJCAIK, NLMDKEGPCAH, GAFCMCNAFPO);
                    }
                    else
                    {
                        this_00.CrossFadeInFixedTime(this.OJELNAJCAIK, this.AELEKEIHNMD);
                    }
                    if ((this.OLJJMNCCJCD) != (null))
                    {
                        this.OLJJMNCCJCD.Update(0.0f);
                        return;
                    }
                }
            }
            message = UtilityClass.StrFormat("No Exist Animation [{0}]", JCNKPBENKJK.ToString());
            context = this.gameObject;
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, context);
        }
        return;
    }

    public IEnumerator InnerPlayLegendLoopEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;
        Pawn OEOJJLABFMK;
        Pawn LBGLNKLKCMK;
        Pawn this_00;
        string ENJMEJBJNEL;
        EffectData this_01;
        Vector3 KPJMPKCIFPB;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_00 = this;
                DKPPOLODFOJ = -(1);
                BGPFPBHEKJL = this_00.BLEGCNLMCKN.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this_01 = this_00.BLEGCNLMCKN;
                ENJMEJBJNEL = String.Empty;
                KPJMPKCIFPB = Vector3.zero;
                OEOJJLABFMK = this_00.GetPawnReference();
                LBGLNKLKCMK = this_00.GetPawnReference();
                this_01.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, LBGLNKLKCMK, this_00.HNCFEPOAJJP, Vector3.zero, false, null);
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void RemoveAnimationEffectDict(EPAWN_ANIMATION_TYPE CKPLHNKMJAN)
    {
        bool bVar1;
        int iVar2;
        Dictionary<string, List<EffectData>> this_00;
        bool uVar3;
        List<EffectData> this_01;
        EffectData x;
        EffectData pEVar4;
        Dictionary<string, List<EffectData>> this_02;
        int index;

        bVar1 = this.DILJGHGPEMP.ContainsKey(CKPLHNKMJAN);
        if (bVar1)
        {
            this_00 = this.DILJGHGPEMP[CKPLHNKMJAN];
            var local_88 = this_00.GetEnumerator();
            uVar3 = local_88.MoveNext();
            while (uVar3)
            {
                var auVar5 = local_88.Current;
                var local_98 = auVar5;
                this_01 = local_98.Value;
                if ((this_01) != (null))
                {
                    iVar2 = this_01.Count;
                    if ((0) < (iVar2))
                    {
                        index = 0;
                        do
                        {
                            x = this_01[index];
                            bVar1 = x != null;
                            if (bVar1)
                            {
                                pEVar4 = this_01[index];
                                bVar1 = pEVar4.GetIsLooping();
                                if (bVar1)
                                {
                                    pEVar4 = this_01[index];
                                    pEVar4.Stop(false);
                                }
                            }
                            this_01[index] = null;
                            index = (index) + (1);
                            iVar2 = this_01.Count;
                        } while ((index) < (iVar2));
                    }
                    this_01.Clear();
                }
                uVar3 = local_88.MoveNext();
            }
            this_02 = this.DILJGHGPEMP[CKPLHNKMJAN];
            this_02.Clear();
            this.DILJGHGPEMP.Remove(CKPLHNKMJAN);
        }
        return;
    }

    public void PlayShader_Appear()
    {
        bool bVar1;
        int iVar2;
        SkinnedMeshRenderer pDVar3;
        Material pMVar4;
        Shader pOVar5;
        int index;
        Shader x;
        PawnShaderInfoStr GStack_80;

        index = 0;
        do
        {
            iVar2 = this.LHFOMFAIACE.Count;
            if ((iVar2) <= (index))
            {
                this.SetWeaponShader_Appear();
                this.SetVisibleFX(false, GameDefine.EBATTLE_PAWN_STATE.APPEAR);
                return;
            }
            x = this.JICEAJHPAKN.mAppearShader;
            if ((this.BFNNNHOODEO) != (null))
            {
                GStack_80 = this.BFNNNHOODEO[index];
                pOVar5 = GStack_80.mAppearShader;
                bVar1 = pOVar5 != null;
                if (bVar1)
                {
                    GStack_80 = this.BFNNNHOODEO[index];
                    x = GStack_80.mAppearShader;
                }
            }
            bVar1 = x != null;
            if (bVar1)
            {
                pDVar3 = this.LHFOMFAIACE[index];
                pMVar4 = pDVar3.material;
                pOVar5 = pMVar4.shader;
                bVar1 = pOVar5 != x;
                if (bVar1)
                {
                    pDVar3 = this.LHFOMFAIACE[index];
                    pMVar4 = pDVar3.material;
                    pMVar4.shader = x;
                    this.SetCharacterShadowShaderValueFromMap();
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public virtual void PlayShader_Base()
    {
        bool bVar1;
        int iVar2;
        GameDefine.ESCREEN_DIRECTION_TYPE GVar3;
        SkinnedMeshRenderer pDVar4;
        Material pMVar5;
        Shader pOVar6;
        ScreenDirectionManager this_00;
        int index;
        Shader x;
        PawnShaderInfoStr local_80;

        index = 0;
        do
        {
            iVar2 = this.LHFOMFAIACE.Count;
            if ((iVar2) <= (index))
            {
                this.SetWeaponShader_Base();
                this_00 = ScreenDirectionManager.Instance;
                GVar3 = this_00.GetCurrentDirectionType();
                if (GVar3 != (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
                {
                    this.SetVisibleFX(true, GameDefine.EBATTLE_PAWN_STATE.NONE);
                }
                return;
            }
            x = this.JICEAJHPAKN.mBaseShader;
            if ((this.BFNNNHOODEO) != (null))
            {
                local_80 = this.BFNNNHOODEO[index];
                pOVar6 = local_80.mBaseShader;
                bVar1 = pOVar6 != null;
                if (bVar1)
                {
                    local_80 = this.BFNNNHOODEO[index];
                    x = local_80.mBaseShader;
                }
            }
            bVar1 = x != null;
            if (bVar1)
            {
                pDVar4 = this.LHFOMFAIACE[index];
                pMVar5 = pDVar4.material;
                pOVar6 = pMVar5.shader;
                bVar1 = pOVar6 != x;
                if (bVar1)
                {
                    pDVar4 = this.LHFOMFAIACE[index];
                    pMVar5 = pDVar4.material;
                    pMVar5.shader = x;
                    this.SetCharacterShadowShaderValueFromMap();
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetCurrentPosition(Vector3 IIPMGNBFIEK)
    {
        this.HFPOFOKKJBH.position = IIPMGNBFIEK;
        return;
    }

    public void SetCurrentRotation(Vector3 KHLOENHANCG)
    {
        Transform this_00;
        Quaternion value;

        this_00 = this.HFPOFOKKJBH;
        value = Quaternion.Euler(KHLOENHANCG);
        this_00.rotation = value;
        return;
    }

    public Pawn GetPawnReference()
    {
        Pawn pPVar2;
        WeakReference pWVar3;

        pWVar3 = this.PNJNKEPBPEK;
        if ((pWVar3) != (null))
        {
            pPVar2 = pWVar3.Target as Pawn;
            return pPVar2;
        }
        return null;
    }

    public virtual void SetCharacterShadowShaderValueFromMap()
    {
        return;
    }

    public void SetVisibleFX(bool FMJMPNAMHEN, EBATTLE_PAWN_STATE CKPLHNKMJAN)
    {
        bool bVar1;
        int iVar2;
        List<PawnFXInfo> this_00;
        GameObject BGPFPBHEKJL;
        ELEGEND_CHAR_TYPE iVar3;
        int index;
        EffectData pEVar4;
        PawnFXInfo GVar5;

        this_00 = this.EHOLBFPCOKE.GetCharacterFXList();
        index = 0;
        do
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            GVar5 = this_00[index];
            iVar3 = this.GPCFMINAABB;
            if (((iVar3) != ELEGEND_CHAR_TYPE.NONE) == (GVar5.mIsLegend))
            {
                if (FMJMPNAMHEN)
                {
                    if ((iVar3) == ELEGEND_CHAR_TYPE.NORMAL)
                    {
                        pEVar4 = this.BLEGCNLMCKN;
                        bVar1 = pEVar4 != null;
                        if (bVar1)
                        {
                            pEVar4 = this.BLEGCNLMCKN;
                            if (FMJMPNAMHEN)
                            {
                                pEVar4.ResetShowHide();
                            }
                            else
                            {
                                pEVar4.ShowHide();
                            }
                        }
                    }
                    else
                    {
                        GVar5 = this_00[index];
                        BGPFPBHEKJL = GVar5.mTransform.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, FMJMPNAMHEN);
                    }
                }
                else
                {
                    GVar5 = this_00[index];
                    if ((CKPLHNKMJAN != EBATTLE_PAWN_STATE.APPEAR) || (!GVar5.mIsShowAppearAni))
                    {
                        GVar5 = this_00[index];
                        if ((CKPLHNKMJAN != EBATTLE_PAWN_STATE.DIE) || (!GVar5.mIsShowDieAni))
                        {
                            GVar5 = this_00[index];
                            if ((CKPLHNKMJAN != EBATTLE_PAWN_STATE.FREEZE) || (!GVar5.mIsShowFreezeAni))
                            {
                                GVar5 = this_00[index];
                                if ((CKPLHNKMJAN != EBATTLE_PAWN_STATE.STONE) || (!GVar5.mIsShowStoneAni))
                                {
                                    iVar3 = this.GPCFMINAABB;
                                    if ((iVar3) == ELEGEND_CHAR_TYPE.NORMAL)
                                    {
                                        pEVar4 = this.BLEGCNLMCKN;
                                        bVar1 = pEVar4 != null;
                                        if (bVar1)
                                        {
                                            pEVar4 = this.BLEGCNLMCKN;
                                            if (FMJMPNAMHEN)
                                            {
                                                pEVar4.ResetShowHide();
                                            }
                                            else
                                            {
                                                pEVar4.ShowHide();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        GVar5 = this_00[index];
                                        BGPFPBHEKJL = GVar5.mTransform.gameObject;
                                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, FMJMPNAMHEN);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetWeaponShader_Appear()
    {
        bool bVar1;
        int iVar2;
        SkinnedMeshRenderer pDVar3;
        Material pMVar4;
        Shader pOVar5;
        int index;
        Shader x;
        PawnShaderInfoStr GStack_80;

        index = 0;
        do
        {
            iVar2 = this.HCFKIGPIGOO.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            x = this.GCPJBDHNMLL.mAppearShader;
            if ((this.GOKCONGOAIH) != (null))
            {
                GStack_80 = this.GOKCONGOAIH[index];
                pOVar5 = GStack_80.mAppearShader;
                bVar1 = pOVar5 != null;
                if (bVar1)
                {
                    GStack_80 = this.GOKCONGOAIH[index];
                    x = GStack_80.mAppearShader;
                }
            }
            bVar1 = x != null;
            if (bVar1)
            {
                pDVar3 = this.HCFKIGPIGOO[index];
                pMVar4 = pDVar3.material;
                pOVar5 = pMVar4.shader;
                bVar1 = pOVar5 != x;
                if (bVar1)
                {
                    pDVar3 = this.HCFKIGPIGOO[index];
                    pMVar4 = pDVar3.material;
                    pMVar4.shader = x;
                    this.SetCharacterShadowShaderValueFromMap();
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetWeaponShader_Base()
    {
        bool bVar1;
        int iVar2;
        SkinnedMeshRenderer pDVar3;
        Material pMVar4;
        Shader pOVar5;
        int index;
        Shader x;
        PawnShaderInfoStr local_80;

        index = 0;
        do
        {
            iVar2 = this.HCFKIGPIGOO.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            x = this.GCPJBDHNMLL.mBaseShader;
            if ((this.GOKCONGOAIH) != (null))
            {
                local_80 = this.GOKCONGOAIH[index];
                pOVar5 = local_80.mBaseShader;
                bVar1 = pOVar5 != null;
                if (bVar1)
                {
                    local_80 = this.GOKCONGOAIH[index];
                    x = local_80.mBaseShader;
                }
            }
            bVar1 = x != null;
            if (bVar1)
            {
                pDVar3 = this.HCFKIGPIGOO[index];
                pMVar4 = pDVar3.material;
                pOVar5 = pMVar4.shader;
                bVar1 = pOVar5 != x;
                if (bVar1)
                {
                    pDVar3 = this.HCFKIGPIGOO[index];
                    pMVar4 = pDVar3.material;
                    pMVar4.shader = x;
                    this.SetCharacterShadowShaderValueFromMap();
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public Vector2 GetCurrent2DPosition()
    {
        Vector3 VVar1;
        Vector3 VVar2;
        Vector2 local_28;

        VVar1 = this.GetCurrentPosition();
        VVar2 = this.GetCurrentPosition();
        local_28 = new(VVar1.x, VVar2.z);
        return local_28;
    }

    public void ChangePosToRootboneForUI(bool JMJFMKILKBM)
    {
        Vector3 VVar8;
        Vector3 VVar9;
        Vector3 VVar10;
        Vector3 a;
        Vector3 VVar11;
        Vector3 VVar12;
        Vector3 VStack_60;

        this.OHDLEBGPKIP = JMJFMKILKBM;
        if (JMJFMKILKBM)
        {
            this.OHDLEBGPKIP = JMJFMKILKBM;
            VVar8 = this.GetMeshBounds();
            VVar9 = this.GetCurrentPosition();
            VVar10 = this.EHOLBFPCOKE.GetOffsetUIDamage();
            a = this.GetCurrentPosition();
            VVar11 = this.EHOLBFPCOKE.GetOffsetUIDamage();
            VVar12 = this.EHOLBFPCOKE.GetOffsetUIDamage();
            VVar11.z = VVar12.z;
            VVar11.y = ((VVar9.y) + (VVar10.y)) - (VVar8.y);
            VStack_60 = VVar11;
            VVar8 = VStack_60;
            VVar8 = a + VVar8;
            this.GJDOHCEJJNE = VVar8;
        }
        return;
    }

    public bool CheckShowLowShadow()
    {
        bool bVar1;
        LowShadowInfo pDVar3;
        GameObject pSVar4;

        if (((this.FLAKIDFIIIE) != (null)) && 0 < FLAKIDFIIIE.Count)
        {
            pDVar3 = this.FLAKIDFIIIE[0];
            pSVar4 = pDVar3.mGoBottomShadow;
            bVar1 = pSVar4 != null;
            if (bVar1)
            {
                pDVar3 = this.FLAKIDFIIIE[0];
                bVar1 = pDVar3.mGoBottomShadow.activeSelf;
                if (bVar1)
                {
                    pDVar3 = this.FLAKIDFIIIE[0];
                    var pSVar5 = pDVar3.mBottomShadowMeshRenderer;
                    bVar1 = pSVar5 != null;
                    if (bVar1)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public Transform GetAnimatorTransform()
    {
        GameObject this_00;
        Transform pTVar1;

        this_00 = this.OLJJMNCCJCD.gameObject;
        pTVar1 = this_00.transform;
        return pTVar1;
    }

    public float GetCurrentPlayAnimationNormalizedTime(EPAWN_ANIMATION_TYPE DKCINHCHMBM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        string message;
        GameObject context;
        float fVar4;
        AnimatorStateInfo AStack_60;

        bVar1 = this.BAEAFMCBAOD.ContainsKey(DKCINHCHMBM);
        if (bVar1)
        {
            var uStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
            AStack_60 = uStack_88;
            iVar2 = Inlined.FUN_0160dca8(AStack_60);
            iVar3 = this.BAEAFMCBAOD[DKCINHCHMBM];
            fVar4 = 0.0f;
            if ((iVar2) == (iVar3))
            {
                uStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
                AStack_60 = uStack_88;
                fVar4 = Inlined.FUN_0160dcb0(AStack_60);
            }
        }
        else
        {
            var uStack_88 = DKCINHCHMBM;
            message = UtilityClass.StrFormat("No Exist Animation [{0}]", uStack_88.ToString());
            context = this.gameObject;
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, context);
            fVar4 = 0.0f;
        }
        return fVar4;
    }

    public GameDefine.EPAWN_ANIMATION_TYPE GetCurrentPlayAnimationTypeEnum()
    {
        return this.GMEKPJMJDBJ;
    }

    public Vector3 GetCurrentRotation()
    {
        Quaternion QVar3;
        Quaternion local_30;

        QVar3 = this.HFPOFOKKJBH.rotation;
        local_30 = QVar3;
        return local_30.eulerAngles;
    }

    public String GetStunDamageAnimationName()
    {
        return this.EHOLBFPCOKE.stunDamageAniName;
    }

    public bool IsCurrentPlayAnimation(EPAWN_ANIMATION_TYPE DKCINHCHMBM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        bVar1 = this.BAEAFMCBAOD.ContainsKey(DKCINHCHMBM);
        if (bVar1)
        {
            AStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar2 = Inlined.FUN_0160dca8(AStack_60);
            iVar3 = this.BAEAFMCBAOD[DKCINHCHMBM];
            bVar1 = (iVar2) == (iVar3);
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public bool IsExistAnimationEffectData(EPAWN_ANIMATION_TYPE CKILDAANBOJ)
    {
        bool bVar1;
        PawnAnimationEffectDataInfo GVar2;

        GVar2 = this.EHOLBFPCOKE.GetAnimationEffectDataInfo(CKILDAANBOJ);
        bVar1 = GVar2.Object != null;
        return bVar1;
    }

    public bool IsExistAnimationState(EPAWN_ANIMATION_TYPE CKILDAANBOJ)
    {
        bool bVar1;

        bVar1 = this.DILJGHGPEMP.ContainsKey(CKILDAANBOJ);
        return bVar1;
    }

    public bool IsPlayingAnimation(EPAWN_ANIMATION_TYPE DKCINHCHMBM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        string message;
        GameObject context;
        float fVar4;
        AnimatorStateInfo local_60;

        bVar1 = this.BAEAFMCBAOD.ContainsKey(DKCINHCHMBM);
        if (bVar1)
        {
            var local_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
            local_60 = local_88;
            iVar2 = Inlined.FUN_0160dca8(local_60);
            iVar3 = this.BAEAFMCBAOD[DKCINHCHMBM];
            if ((iVar2) == (iVar3))
            {
                local_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
                local_60 = local_88;
                fVar4 = Inlined.FUN_0160dcb0(local_60);
                if ((fVar4) < (1.0f))
                {
                    return true;
                }
            }
        }
        else
        {
            var local_88 = DKCINHCHMBM;
            message = UtilityClass.StrFormat("No Exist Animation [{0}]", local_88.ToString());
            context = this.gameObject;
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, context);
        }
        return false;
    }

    public void PlayAnimationEffectByEvent(string DOHKEPLHLIO, int BFKHIAHIMCP)
    {
        bool bVar1;
        int iVar2;
        Dictionary<string, List<EffectData>> pDVar3;
        List<EffectData> this_00;
        EffectData this_01;
        EffectData item;
        List<EffectData> this_02;
        int index;

        bVar1 = this.DILJGHGPEMP.ContainsKey(this.GMEKPJMJDBJ);
        if (bVar1)
        {
            pDVar3 = this.DILJGHGPEMP[this.GMEKPJMJDBJ];
            bVar1 = pDVar3.ContainsKey(DOHKEPLHLIO);
            if (((BFKHIAHIMCP) == (0)) && (bVar1))
            {
                this_02 = null;
                goto LAB_01b61bc8;
            }
        }
        this_02 = this.HPOFEHFBNFI.PlayAnimationEffect(DOHKEPLHLIO, BFKHIAHIMCP);
    LAB_01b61bc8:
        this_00 = new();
        if ((this_02) != (null))
        {
            iVar2 = this_02.Count;
            if ((0) < (iVar2))
            {
                index = 0;
                do
                {
                    this_01 = this_02[index];
                    bVar1 = this_01.GetIsLooping();
                    if (bVar1)
                    {
                        item = this_02[index];
                        this_00.Add(item);
                    }
                    index = (index) + (1);
                    iVar2 = this_02.Count;
                } while ((index) < (iVar2));
            }
        }
        bVar1 = this.DILJGHGPEMP.ContainsKey(this.GMEKPJMJDBJ);
        if (!(bVar1))
        {
            pDVar3 = new();
            pDVar3.Add(DOHKEPLHLIO, this_00);
            this.DILJGHGPEMP.Add(this.GMEKPJMJDBJ, pDVar3);
            return;
        }
        pDVar3 = this.DILJGHGPEMP[this.GMEKPJMJDBJ];
        bVar1 = pDVar3.ContainsKey(DOHKEPLHLIO);
        if (bVar1)
        {
            return;
        }
        pDVar3 = this.DILJGHGPEMP[this.GMEKPJMJDBJ];
        pDVar3.Add(DOHKEPLHLIO, this_00);
        return;
    }

    public void PlayCustomAnimation(string LFMBEOFLOJM, bool MDDBAJEJDCF, int NLMDKEGPCAH, float GAFCMCNAFPO)
    {
        bool uVar1;
        Animator this_00;
        AnimatorStateInfo AStack_98;

        if (!(MDDBAJEJDCF))
        {
            AStack_98 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
            var uStack_70 = AStack_98;
            uVar1 = Inlined.FUN_0160dc58(uStack_70, LFMBEOFLOJM);
            if (uVar1)
            {
                return;
            }
        }
        uVar1 = this.IsCrossFade();
        this_00 = this.OLJJMNCCJCD;
        if (uVar1)
        {
            this_00.Play(LFMBEOFLOJM, NLMDKEGPCAH, GAFCMCNAFPO);
        }
        else
        {
            this_00.CrossFadeInFixedTime(LFMBEOFLOJM, this.AELEKEIHNMD);
        }
        if ((this.OLJJMNCCJCD) != (null))
        {
            this.OLJJMNCCJCD.Update(0.0f);
            return;
        }
    }

    public void SetLowShadowAlpha(float LNENGBAHBKI)
    {
        Color value;
        bool bVar1;
        int iVar2;
        LowShadowInfo pDVar3;
        Material this_00;
        int index;
        List<LowShadowInfo> this_01;
        MeshRenderer x;
        Color local_70;

        bVar1 = this.CheckShowLowShadow();
        if ((bVar1) && FLAKIDFIIIE != null)
        {
            this_01 = FLAKIDFIIIE;
            index = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pDVar3 = this.FLAKIDFIIIE[index];
                x = pDVar3.mBottomShadowMeshRenderer;
                bVar1 = x != null;
                if (bVar1)
                {
                    pDVar3 = this.FLAKIDFIIIE[index];
                    this_00 = pDVar3.mBottomShadowMeshRenderer.material;
                    iVar2 = CommonRscEnumData.mID_TintColor_ShaderName;
                    pDVar3 = this.FLAKIDFIIIE[index];
                    local_70 = new(0, 0, 0, ((1.0f) - (LNENGBAHBKI)) * (pDVar3.mBottomShadowAlpha));
                    value = local_70;
                    this_00.SetColor(iVar2, value);
                }
                this_01 = this.FLAKIDFIIIE;
                index = (index) + (1);
            }
        }
        return;
    }

    public Transform FindBone(string IBNNNEKJJJF)
    {
        Transform pTVar1;
        pTVar1 = this.HFPOFOKKJBH;
        pTVar1 = UtilityClass.FindRecursiveChildTransform(pTVar1, IBNNNEKJJJF);
        return pTVar1;
    }

    public BoneSocketInfo GetDamageSocketInfo()
    {
        BoneSocketInfo pGVar1;
        pGVar1 = this.EHOLBFPCOKE.GetDamageSocketInfo();
        return pGVar1;
    }

    public Vector3 GetMeshBounds()
    {
        SkinnedMeshRenderer this_00;
        float fVar1;
        Vector3 VVar4;
        Bounds local_58;
        Bounds local_40;
        float fVar2;
        float fVar3;

        if ((this.LHFOMFAIACE) == (null))
        {
            VVar4 = Vector3.zero;
            fVar3 = VVar4.z;
            fVar2 = VVar4.y;
            fVar1 = VVar4.x;
        }
        else
        {
            this_00 = this.LHFOMFAIACE[0];
            local_58 = this_00.bounds;
            local_40 = local_58;
            VVar4 = Inlined.FUN_01526914(local_40);
            fVar3 = VVar4.z;
            fVar2 = VVar4.y;
            fVar1 = VVar4.x;
        }
        VVar4.y = fVar2;
        VVar4.x = fVar1;
        VVar4.z = fVar3;
        return VVar4;
    }

    public int GetCharacterGroupUID()
    {
        return this.DINHEABPNFO;
    }

    public virtual void ChangeVisible(bool FMJMPNAMHEN)
    {
        this.SetVisible(FMJMPNAMHEN);
        this.SetVisibleFX(FMJMPNAMHEN, GameDefine.EBATTLE_PAWN_STATE.NONE);
        return;
    }

    public virtual Vector3 GetAttackGuideOffset()
    {
        return Vector3.zero;
    }

    public virtual void SetResourceID_CommonResource(EPARTY_TYPE ALPCFOBOJJK, JoinBattleCharacterStr GBOKKMKAPFM)
    {
        return;
    }

    public void SetEnableAllCloths(bool HBNJHJGDBHA)
    {
        int uVar1;
        int iVar2;
        Cloth this_00;
        int index;

        if (HBNJHJGDBHA)
        {
            uVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
            if (uVar1 != (1))
            {
                return;
            }
        }
        index = 0;
        while (true)
        {
            iVar2 = this.CNKACNHGFKE.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            this_00 = this.CNKACNHGFKE[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.enabled = HBNJHJGDBHA;
            index = (index) + (1);
        }
    }

    public List<SkinnedMeshRenderer> GetMeshRendererList()
    {
        return this.LHFOMFAIACE;
    }

    public void SetShaderInfo()
    {
        bool bVar1;
        int iVar2;
        List<PawnMeshRendererInfoStr> pLVar3;
        List<PawnShaderInfoStr> pLVar4;
        SkinnedMeshRenderer pDVar5;
        GameObject this_00;
        SkinnedMeshRenderer[] pUVar6;
        int iVar8;
        List<SkinnedMeshRenderer> this_01;
        List<SkinnedMeshRenderer> pLVar9;
        int uVar10;
        SkinnedMeshRenderer ppUVar11;
        PawnMeshRendererInfoStr GStack_1c8;
        PawnMeshRendererInfoStr GStack_160;
        PawnMeshRendererInfoStr GStack_f8;
        PawnShaderInfoStr GStack_90;

        pLVar3 = this.EHOLBFPCOKE.GetWeaponSkinnedMeshRendererList();
        iVar2 = pLVar3.Count;
        if ((0) < (iVar2))
        {
            GStack_f8 = pLVar3[0];
            pDVar5 = GStack_f8.mSkinnedMeshRenderer;
            bVar1 = pDVar5 != null;
            if (bVar1)
            {
                pLVar4 = new();
                this.GOKCONGOAIH = pLVar4;
                iVar8 = 0;
                while (true)
                {
                    iVar2 = pLVar3.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    pLVar9 = this.HCFKIGPIGOO;
                    GStack_f8 = pLVar3[iVar8];
                    pLVar9.Add(GStack_f8.mSkinnedMeshRenderer);
                    var pLVar9_material = this.AOHMMEJOBKD;
                    GStack_160 = pLVar3[iVar8];
                    var pDVar5_material = GStack_160.mSkinnedMeshRenderer.material;
                    pLVar9_material.Add(pDVar5_material);
                    pLVar4 = this.GOKCONGOAIH;
                    GStack_1c8 = pLVar3[iVar8];
                    GStack_90.mTransparentShader = GStack_1c8.mShaderInfo.mTransparentShader;
                    GStack_90.mDieShader = GStack_1c8.mShaderInfo.mDieShader;
                    GStack_90.mStoneShader = GStack_1c8.mShaderInfo.mStoneShader;
                    GStack_90.mFreezeShader = GStack_1c8.mShaderInfo.mFreezeShader;
                    GStack_90.mAppearShader = GStack_1c8.mShaderInfo.mAppearShader;
                    GStack_90.mBaseShader = GStack_1c8.mShaderInfo.mBaseShader;
                    pLVar4.Add(GStack_90);
                    iVar8 = (iVar8) + (1);
                }
            }
        }
        pLVar3 = this.EHOLBFPCOKE.GetCharacterSkinnedMeshRenderer();
        iVar2 = pLVar3.Count;
        if ((0) < (iVar2))
        {
            GStack_f8 = pLVar3[0];
            pDVar5 = GStack_f8.mSkinnedMeshRenderer;
            bVar1 = pDVar5 != null;
            if (bVar1)
            {
                pLVar4 = new();
                this.BFNNNHOODEO = pLVar4;
                iVar8 = 0;
                while (true)
                {
                    iVar2 = pLVar3.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    this_01 = this.HCFKIGPIGOO;
                    GStack_f8 = pLVar3[iVar8];
                    bVar1 = this_01.Contains(GStack_f8.mSkinnedMeshRenderer);
                    if (!(bVar1))
                    {
                        pLVar9 = this.LHFOMFAIACE;
                        GStack_f8 = pLVar3[iVar8];
                        pLVar9.Add(GStack_f8.mSkinnedMeshRenderer);
                        var pLVar9_material = this.LPDJGJLCFIN;
                        GStack_160 = pLVar3[iVar8];
                        var pDVar5_material = GStack_160.mSkinnedMeshRenderer.material;
                        pLVar9_material.Add(pDVar5_material);
                        pLVar4 = this.BFNNNHOODEO;
                        GStack_1c8 = pLVar3[iVar8];
                        GStack_90.mTransparentShader = GStack_1c8.mShaderInfo.mTransparentShader;
                        GStack_90.mDieShader = GStack_1c8.mShaderInfo.mDieShader;
                        GStack_90.mStoneShader = GStack_1c8.mShaderInfo.mStoneShader;
                        GStack_90.mFreezeShader = GStack_1c8.mShaderInfo.mFreezeShader;
                        GStack_90.mAppearShader = GStack_1c8.mShaderInfo.mAppearShader;
                        GStack_90.mBaseShader = GStack_1c8.mShaderInfo.mBaseShader;
                        pLVar4.Add(GStack_90);
                    }
                    iVar8 = (iVar8) + (1);
                }
                if ((this.HCFKIGPIGOO) != (null))
                {
                    iVar2 = this.HCFKIGPIGOO.Count;
                    if ((0) < (iVar2))
                    {
                        this.GCPJBDHNMLL.mStoneShader = null;
                        this.GCPJBDHNMLL.mFreezeShader = null;
                        this.GCPJBDHNMLL.mTransparentShader = null;
                        this.GCPJBDHNMLL.mDieShader = null;
                        this.GCPJBDHNMLL.mAppearShader = null;
                        this.GCPJBDHNMLL.mBaseShader = null;
                    }
                    return;
                }
                return;
            }
        }
        this_00 = this.gameObject;
        pUVar6 = this_00.GetComponentsInChildren<SkinnedMeshRenderer>();
        uVar10 = 0;
        while (true)
        {
            if ((pUVar6.Length) <= (uVar10))
            {
                break;
            }
            ppUVar11 = pUVar6[uVar10];
            bVar1 = this.HCFKIGPIGOO.Contains(ppUVar11);
            if (!(bVar1))
            {
                this.LHFOMFAIACE.Add(ppUVar11);
                var pLVar9_material = this.LPDJGJLCFIN;
                var pDVar5_material = ppUVar11.material;
                pLVar9_material.Add(pDVar5_material);
            }
            uVar10 = (uVar10) + (1);
        }
        if ((this.HCFKIGPIGOO) != (null))
        {
            iVar2 = this.HCFKIGPIGOO.Count;
            if ((0) < (iVar2))
            {
                this.GCPJBDHNMLL.mStoneShader = null;
                this.GCPJBDHNMLL.mFreezeShader = null;
                this.GCPJBDHNMLL.mTransparentShader = null;
                this.GCPJBDHNMLL.mDieShader = null;
                this.GCPJBDHNMLL.mAppearShader = null;
                this.GCPJBDHNMLL.mBaseShader = null;
            }
            return;
        }
    }

    public EquipmentCostumeStr GetCostume()
    {
        return NFKJJIJFEDH;
    }

    public virtual float GetFollowCharacterBoneCamereRatio()
    {
        float fVar1;
        fVar1 = this.EHOLBFPCOKE.GetFollowCharacterBoneCamereRatio();
        return fVar1;
    }

    public BoneSocketInfo GetEffectSocketInfo_01()
    {
        return EHOLBFPCOKE.GetEffectSocketInfo_01();
    }

    public BoneSocketInfo GetEffectSocketInfo_02()
    {
        return EHOLBFPCOKE.GetEffectSocketInfo_02();
    }

    public BoneSocketInfo GetEffectSocketInfo_03()
    {
        return EHOLBFPCOKE.GetEffectSocketInfo_03();
    }

    public BoneSocketInfo GetEffectSocketInfo_04()
    {
        return EHOLBFPCOKE.GetEffectSocketInfo_04();
    }

    public BoneSocketInfo GetEffectSocketInfo_05()
    {
        return EHOLBFPCOKE.GetEffectSocketInfo_05();
    }

    public BoneSocketInfo GetEffectSocketInfo_Legend()
    {
        return EHOLBFPCOKE.GetEffectSocketInfo_Legend();
    }

    public Vector3 GetMeshOffsetHeight()
    {
        var VVar2 = EHOLBFPCOKE.GetOffsetHeight();
        var VVar3 = GetMeshBounds();
        return new(VVar2.x, VVar2.y + VVar3.y, VVar2.z);
    }

    public float GetEffectScale()
    {
        return HNCFEPOAJJP;
    }

    public void OnStopEffect(string EIMMMHDBNHP)
    {
        return;
    }

    public void OnStopEffect_1(string HCHAAJELBLG, string EIMMMHDBNHP)
    {
        return;
    }

    public void SetShaderValue_Dissolve_Wp(float LNENGBAHBKI)
    {
        int iVar1;
        SkinnedMeshRenderer this_00;
        Material this_01;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.HCFKIGPIGOO[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_01 = this_00.material;
            this_01.SetFloat(CommonRscEnumData.mID_DissolveShaderVariableName, LNENGBAHBKI);
            index = (index) + (1);
        }
    }

    public bool GetFollowRootboneRolling()
    {
        bool bVar1;
        bVar1 = this.EHOLBFPCOKE.GetFollowRootboneRolling();
        return bVar1;
    }

    public void SetShaderValue_Dissolve(float LNENGBAHBKI)
    {
        int iVar1;
        SkinnedMeshRenderer this_00;
        Material this_01;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (index))
            {
                this.SetShaderValue_Dissolve_Wp(LNENGBAHBKI);
                this.SetLowShadowAlpha(LNENGBAHBKI);
                return;
            }
            this_00 = this.LHFOMFAIACE[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_01 = this_00.material;
            this_01.SetFloat(CommonRscEnumData.mID_DissolveShaderVariableName, LNENGBAHBKI);
            index = (index) + (1);
        }
    }

    public void InActiveBottomShadow()
    {
        int iVar1;
        LowShadowInfo pDVar2;
        int index;
        List<LowShadowInfo> this_00;
        GameObject BGPFPBHEKJL;

        this_00 = this.FLAKIDFIIIE;
        if ((this_00) != (null))
        {
            index = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                pDVar2 = this.FLAKIDFIIIE[index];
                BGPFPBHEKJL = pDVar2.mGoBottomShadow;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this_00 = this.FLAKIDFIIIE;
                index = (index) + (1);
            }
        }
        return;
    }

    public void PauseAnimation()
    {
        bool bVar1;
        Animator x;

        x = this.OLJJMNCCJCD;
        bVar1 = x != null;
        if (bVar1)
        {
            this.OLJJMNCCJCD.speed = 0.0f;
            return;
        }
        return;
    }

    public void ResumeAnimation()
    {
        bool bVar1;
        Animator x;

        x = this.OLJJMNCCJCD;
        bVar1 = x != null;
        if (bVar1)
        {
            this.OLJJMNCCJCD.speed = 1.0f;
            return;
        }
        return;
    }

}
