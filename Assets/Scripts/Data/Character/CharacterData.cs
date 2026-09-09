using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UPSceneManager;

public class CharacterData : MonoBehaviour
{
    public float RunSpeed;
    public Transform RootboneTransform;
    public bool FollowRootbone_Rolling;
    public List<Transform> ShadowTransformList;
    public Vector3 OffsetHeight;
    private Vector3 FJLOOEMJPMO;
    public List<GameDefine.BoneSocketInfo> BoneSocketInfoList;
    private GameDefine.BoneSocketInfo IOICDDLKIBA;
    private GameDefine.BoneSocketInfo AKMIMGGJALG;
    private GameDefine.BoneSocketInfo HLNGPPLAJFI;
    private GameDefine.BoneSocketInfo LMKFGDAOHHM;
    private GameDefine.BoneSocketInfo DDECLOLKNHN;
    private GameDefine.BoneSocketInfo ODFGAKKHEBI;
    private GameDefine.BoneSocketInfo GOFBNMEJJCG;
    public Vector3 OffsetUIDamage;
    public Vector3 OffsetUISpell;
    public float EffectScale;
    public bool IsTransparentForOverlap;
    public Transform ControlRotationBoneTransform;
    public Vector3 AttackGuideOffset;
    public List<GameDefine.PawnAnimationEffectDataInfo> AnimationEffectData;
    private Dictionary<GameDefine.EANIMATION_TYPE_EFFECT, GameDefine.PawnAnimationEffectDataInfo> HMMHMBLIGOF;
    public bool Apply_AlphaTest;
    public bool Apply_AppearShader;
    public bool Apply_TransparentShader;
    public bool Apply_BlendShader;
    public bool Apply_DieShader;
    public bool IsPlayDamageAni;
    public bool IsPlayIdleAni;
    public string stunDamageAniName;
    public bool IsAppearEffectPlay;
    public float PatternJumpRunSpeed;
    public AnimationCurve PatternJumpCurve;
    public Vector3 CloseEyePosition;
    public float KeepTime_CloseEye;
    public float KeepTime_OpenEye;
    public Transform mProjectileStartBoneTransform;
    public Vector3 mProjectileStartOffset;
    public Transform mProjectileEndBoneTransform;
    public Vector3 mProjectileEndOffset;
    public List<GameDefine.PawnMeshRendererInfoStr> mCharacterSkinnedMeshRenderer;
    public List<GameDefine.PawnMeshRendererInfoStr> mWeaponSkinnedMeshRendererList;
    public bool mIsIdleBlend_Lobby;
    public Vector3 mScale_Big;
    public Shader mShader_Base;
    public Shader mShader_Appear;
    public Shader mShader_Die;
    public Shader mShader_Transparent;
    public Shader mWeaponShader_Base;
    public Shader mWeaponShader_Appear;
    public Shader mWeaponShader_Die;
    public Shader mWeaponShader_Transparent;
    public List<GameDefine.PawnFXInfo> mCharacterFXList;
    public bool mIsForceDisable_AniBlend;
    public GameObject mSummonGimmickChangePositionEffect;
    public float mFollowCharacterBoneCamereRatio;
    public Vector2 mBossTargetMarkUIOffset;
    public bool mIsForceShadowOff;
    public List<Transform> mClothTransformList;

    public void Awake()
    {
        int iVar1;
        GameDefine.BoneSocketInfo pDVar2;
        GameDefine.BoneSocketInfo pGVar3;
        int index;
        Vector3 other;
        Vector3 VStack_50;
        index = 0;
        while (true)
        {
            iVar1 = this.BoneSocketInfoList.Count;
            if ((iVar1) <= (index))
            {
                other.x = this.OffsetHeight.x;
                other.z = this.OffsetHeight.z;
                other.y = (this.OffsetHeight.y) + (0.1f);
                VStack_50 = other;
                this.FJLOOEMJPMO.x = VStack_50.x;
                this.FJLOOEMJPMO.y = VStack_50.y;
                this.FJLOOEMJPMO.z = VStack_50.z;
                return;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.DAMAGE_SOCKET)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.IOICDDLKIBA = pGVar3;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.EFFECT_SOCKET_01)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.AKMIMGGJALG = pGVar3;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.EFFECT_SOCKET_02)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.HLNGPPLAJFI = pGVar3;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.EFFECT_SOCKET_03)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.LMKFGDAOHHM = pGVar3;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.EFFECT_SOCKET_04)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.DDECLOLKNHN = pGVar3;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.EFFECT_SOCKET_05)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.ODFGAKKHEBI = pGVar3;
            }
            if ((this.BoneSocketInfoList) == (null))
            {
                break;
            }
            pDVar2 = this.BoneSocketInfoList[index];
            if ((pDVar2.BoneSocketType) == GameDefine.EBONE_SOCKET_TYPE.EFFECT_SOCKET_LEGEND)
            {
                pGVar3 = this.BoneSocketInfoList[index];
                this.GOFBNMEJJCG = pGVar3;
            }
            index = (index) + (1);
        }
    }

    public void OnDestroy()
    {
        bool bVar1;
        int iVar2;
        GameDefine.BoneSocketInfo pDVar3;
        bool uVar4;
        UnityEngine.Object x;
        UnityEngine.Object pOVar5;
        int iVar6;
        List<GameDefine.BoneSocketInfo> this_00;
        List<PawnAnimationEffectDataInfo> this_01;
        List<GameDefine.PawnMeshRendererInfoStr> pLVar7;
        List<PawnFXInfo> this_02;
        PawnAnimationEffectDataInfo GVar8;
        PawnMeshRendererInfoStr GStack_108_1;
        Dictionary<GameDefine.EANIMATION_TYPE_EFFECT, GameDefine.PawnAnimationEffectDataInfo>.Enumerator GStack_108;
        PawnAnimationEffectDataInfo pDStack_a0;
        Dictionary<GameDefine.EANIMATION_TYPE_EFFECT, GameDefine.PawnAnimationEffectDataInfo>.Enumerator pDStack_80;

        this.RootboneTransform = null;
        if ((this.IOICDDLKIBA) != (null))
        {
            this.IOICDDLKIBA.BaseBoneTransform = null;
            this.IOICDDLKIBA = null;
        }
        if ((this.AKMIMGGJALG) != (null))
        {
            this.AKMIMGGJALG.BaseBoneTransform = null;
            this.AKMIMGGJALG = null;
        }
        if ((this.HLNGPPLAJFI) != (null))
        {
            this.HLNGPPLAJFI.BaseBoneTransform = null;
            this.HLNGPPLAJFI = null;
        }
        if ((this.LMKFGDAOHHM) != (null))
        {
            this.LMKFGDAOHHM.BaseBoneTransform = null;
            this.LMKFGDAOHHM = null;
        }
        if ((this.DDECLOLKNHN) != (null))
        {
            this.DDECLOLKNHN.BaseBoneTransform = null;
            this.DDECLOLKNHN = null;
        }
        if ((this.ODFGAKKHEBI) != (null))
        {
            this.ODFGAKKHEBI.BaseBoneTransform = null;
            this.ODFGAKKHEBI = null;
        }
        if ((this.GOFBNMEJJCG) != (null))
        {
            this.GOFBNMEJJCG.BaseBoneTransform = null;
            this.GOFBNMEJJCG = null;
        }
        this.PatternJumpCurve = null;
        this.mProjectileStartBoneTransform = null;
        if ((this.BoneSocketInfoList) != (null))
        {
            iVar2 = this.BoneSocketInfoList.Count;
            iVar6 = 0;
            while (true)
            {
                this_00 = this.BoneSocketInfoList;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pDVar3 = this_00[iVar6];
                if ((pDVar3) != (null))
                {
                    pDVar3 = this.BoneSocketInfoList[iVar6];
                    pDVar3.BaseBoneTransform = null;
                }
                iVar6 = (iVar6) + (1);
            }
            this_00.Clear();
        }
        this.ControlRotationBoneTransform = null;
        if ((this.HMMHMBLIGOF) != (null))
        {
            GStack_108 = this.HMMHMBLIGOF.GetEnumerator();
            pDStack_80 = GStack_108;
            uVar4 = pDStack_80.MoveNext();
            while (uVar4)
            {
                pDStack_a0 = pDStack_80.Current.Value;
                // ???? maybe an assert?
                uVar4 = pDStack_80.MoveNext();
            }
            this.HMMHMBLIGOF.Clear();
        }
        if ((this.AnimationEffectData) != (null))
        {
            iVar2 = this.AnimationEffectData.Count;
            iVar6 = 0;
            while (true)
            {
                this_01 = this.AnimationEffectData;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                GVar8 = this_01[iVar6];
                // ???? maybe an assert?
                iVar6 = (iVar6) + (1);
            }
            this_01.Clear();
        }
        if ((this.mCharacterSkinnedMeshRenderer) != (null))
        {
            iVar2 = this.mCharacterSkinnedMeshRenderer.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar7 = this.mCharacterSkinnedMeshRenderer;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                GStack_108_1 = pLVar7[iVar6];
                iVar6 = (iVar6) + (1);
            }
            pLVar7.Clear();
        }
        if ((this.mWeaponSkinnedMeshRendererList) != (null))
        {
            iVar2 = this.mWeaponSkinnedMeshRendererList.Count;
            iVar6 = 0;
            while (true)
            {
                pLVar7 = this.mWeaponSkinnedMeshRendererList;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                GStack_108_1 = pLVar7[iVar6];
                iVar6 = (iVar6) + (1);
            }
            pLVar7.Clear();
        }
        this.mWeaponShader_Appear = null;
        this.mWeaponShader_Base = null;
        this.mWeaponShader_Transparent = null;
        this.mWeaponShader_Die = null;
        this.mShader_Appear = null;
        this.mShader_Base = null;
        this.mShader_Transparent = null;
        this.mShader_Die = null;
        if ((this.mCharacterFXList) != (null))
        {
            iVar2 = this.mCharacterFXList.Count;
            iVar6 = 0;
            while (true)
            {
                this_02 = this.mCharacterFXList;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                // ???? assert?
                iVar6 = (iVar6) + (1);
            }
            this_02.Clear();
        }
        pOVar5 = this.mSummonGimmickChangePositionEffect;
        bVar1 = pOVar5 != null;
        if (bVar1)
        {
            pOVar5 = this.mSummonGimmickChangePositionEffect;
            Destroy(pOVar5);
            this.mSummonGimmickChangePositionEffect = null;
        }
        return;
    }

    public Vector3 GetAttackGuideOffset()
    {
        return this.AttackGuideOffset;
    }

    public float GetEffectScale()
    {
        return this.EffectScale;
    }

    public bool GetIsTransparentForOverlap()
    {
        return this.IsTransparentForOverlap;
    }

    public float GetRunSpeed()
    {
        return this.RunSpeed;
    }

    public Vector3 GetScale_Big()
    {
        return this.mScale_Big;
    }

    public CharacterData()
    {
        List<Transform> this_00;
        List<PawnAnimationEffectDataInfo> this_01;
        Keyframe[] keys;
        AnimationCurve this_02;
        List<PawnFXInfo> this_03;
        float fVar3;
        float fVar4;
        float fVar5;
        Vector3 VVar6;
        Keyframe KStack_d0;
        Keyframe KStack_90;
        Vector3 VStack_70;
        Vector3 VStack_60;
        Vector3 VStack_50;

        this.RunSpeed = 4.0f;
        this.FollowRootbone_Rolling = true;
        this_00 = new();
        this.ShadowTransformList = this_00;
        VStack_50 = new(0, 1.7f, 0);
        this.OffsetUIDamage.x = VStack_50.x;
        this.OffsetUIDamage.y = VStack_50.y;
        this.OffsetUIDamage.z = VStack_50.z;
        VStack_60 = new(0, 0, 1);
        this.OffsetUISpell.x = VStack_60.x;
        this.OffsetUISpell.y = VStack_60.y;
        this.OffsetUISpell.z = VStack_60.z;
        this.EffectScale = 1.0f;
        VStack_70 = new(0, 1.4f, 0);
        this.AttackGuideOffset.x = VStack_70.x;
        this.AttackGuideOffset.y = VStack_70.y;
        this.AttackGuideOffset.z = VStack_70.z;
        this_01 = new();
        this.AnimationEffectData = this_01;
        this.Apply_AppearShader = true;
        this.Apply_DieShader = true;
        this.IsPlayDamageAni = true;
        this.IsPlayIdleAni = true;
        this.IsAppearEffectPlay = true;
        this.PatternJumpRunSpeed = 4.0f;
        keys = new Keyframe[2];
        KStack_90 = new(0.0f, 0.0f, 0.0f, 1.0f);
        keys[0] = KStack_90;
        KStack_d0 = new(1.0f, 1.0f, 1.0f, 0.0f);
        keys[1] = KStack_d0;
        this_02 = new(keys);
        this.PatternJumpCurve = this_02;
        VVar6 = Vector3.zero;
        fVar5 = VVar6.z;
        fVar4 = VVar6.y;
        fVar3 = VVar6.x;
        this.CloseEyePosition.x = fVar3;
        this.CloseEyePosition.y = fVar4;
        this.CloseEyePosition.z = fVar5;
        this.mIsIdleBlend_Lobby = true;
        VVar6 = Vector3.one;
        this.mScale_Big.x = fVar3;
        this.mScale_Big.y = fVar4;
        this.mScale_Big.z = fVar5;
        this_03 = new();
        this.mCharacterFXList = this_03;
        this.mFollowCharacterBoneCamereRatio = 1.0f;
        return;
    }

    public bool GetIsForceShadowOff()
    {
        return this.mIsForceShadowOff;
    }

    public Transform GetRootBoneTransform()
    {
        return this.RootboneTransform;
    }

    public Vector2 GetBossTargetMarkUIOffset()
    {
        return this.mBossTargetMarkUIOffset;
    }

    public void InitAnimationEffectData(bool PLFFFFOBLHL)
    {
        SceneType UVar1;
        int iVar2;
        Dictionary<EANIMATION_TYPE_EFFECT, PawnAnimationEffectDataInfo> pDVar3;
        UPSceneManager pUVar4;
        ScriptableObject pSVar5;
        int index;
        PawnAnimationEffectDataInfo GVar6;
        PawnAnimationEffectDataInfo value;

        if ((this.HMMHMBLIGOF) != (null))
        {
            this.HMMHMBLIGOF.Clear();
        }
        if ((this.AnimationEffectData) != (null))
        {
            pDVar3 = new();
            this.HMMHMBLIGOF = pDVar3;
            index = 0;
            while (true)
            {
                iVar2 = this.AnimationEffectData.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pUVar4 = UPSceneManager.Instance;
                UVar1 = pUVar4.CurrentSceneType;
                if ((UVar1) == (UPSceneManager.SceneType.Battle))
                {
                    GVar6 = this.AnimationEffectData[index];
                    pSVar5 = GVar6.Object;
                    if (GVar6.type != EANIMATION_TYPE_EFFECT.IDLE_LOBBY)
                    {
                        if (PLFFFFOBLHL)
                        {
                            pDVar3 = this.HMMHMBLIGOF;
                            GVar6 = this.AnimationEffectData[index];
                            value = this.AnimationEffectData[index];
                            pDVar3.Add(GVar6.type, value);
                            index = index + 1;
                            continue;
                        }
                        GVar6 = this.AnimationEffectData[index];
                        if (GVar6.type != EANIMATION_TYPE_EFFECT.WAITSTART)
                        {
                            GVar6 = this.AnimationEffectData[index];
                            if (GVar6.type != EANIMATION_TYPE_EFFECT.WAITLOOP)
                            {
                                GVar6 = this.AnimationEffectData[index];
                                if (GVar6.type != EANIMATION_TYPE_EFFECT.PATTERNSTART)
                                {
                                    GVar6 = this.AnimationEffectData[index];
                                    if (GVar6.type != EANIMATION_TYPE_EFFECT.PATTERNLOOP)
                                    {
                                        GVar6 = this.AnimationEffectData[index];
                                        pSVar5 = GVar6.Object;
                                        if (GVar6.type != EANIMATION_TYPE_EFFECT.PATTERNEND)
                                        {
                                            pDVar3 = this.HMMHMBLIGOF;
                                            GVar6 = this.AnimationEffectData[index];
                                            value = this.AnimationEffectData[index];
                                            pDVar3.Add(GVar6.type, value);
                                            index = index + 1;
                                            continue;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    pUVar4 = UPSceneManager.Instance;
                    UVar1 = pUVar4.CurrentSceneType;
                    if ((UVar1) == (UPSceneManager.SceneType.BattleLoading))
                    {
                        GVar6 = this.AnimationEffectData[index];
                        pSVar5 = GVar6.Object;
                        if (GVar6.type != EANIMATION_TYPE_EFFECT.IDLE_LOBBY)
                        {
                            if (PLFFFFOBLHL)
                            {
                                pDVar3 = this.HMMHMBLIGOF;
                                GVar6 = this.AnimationEffectData[index];
                                value = this.AnimationEffectData[index];
                                pDVar3.Add(GVar6.type, value);
                                index = index + 1;
                                continue;
                            }
                            GVar6 = this.AnimationEffectData[index];
                            if (GVar6.type != EANIMATION_TYPE_EFFECT.WAITSTART)
                            {
                                GVar6 = this.AnimationEffectData[index];
                                if (GVar6.type != EANIMATION_TYPE_EFFECT.WAITLOOP)
                                {
                                    GVar6 = this.AnimationEffectData[index];
                                    if (GVar6.type != EANIMATION_TYPE_EFFECT.PATTERNSTART)
                                    {
                                        GVar6 = this.AnimationEffectData[index];
                                        if (GVar6.type != EANIMATION_TYPE_EFFECT.PATTERNLOOP)
                                        {
                                            GVar6 = this.AnimationEffectData[index];
                                            pSVar5 = GVar6.Object;
                                            if (GVar6.type != EANIMATION_TYPE_EFFECT.PATTERNEND)
                                            {
                                                pDVar3 = this.HMMHMBLIGOF;
                                                GVar6 = this.AnimationEffectData[index];
                                                value = this.AnimationEffectData[index];
                                                pDVar3.Add(GVar6.type, value);
                                                index = index + 1;
                                                continue;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    GVar6 = this.AnimationEffectData[index];
                    pSVar5 = GVar6.Object;
                    if (GVar6.type == EANIMATION_TYPE_EFFECT.IDLE_LOBBY)
                    {
                        pDVar3 = this.HMMHMBLIGOF;
                        GVar6 = this.AnimationEffectData[index];
                        value = this.AnimationEffectData[index];
                        pDVar3.Add(GVar6.type, value);
                    }
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public PawnAnimationEffectDataInfo GetAnimationEffectDataInfo(EPAWN_ANIMATION_TYPE EPBKNNCHPCA)
    {
        bool bVar1;
        Dictionary<EANIMATION_TYPE_EFFECT, PawnAnimationEffectDataInfo> this_00;
        EANIMATION_TYPE_EFFECT key;
        PawnAnimationEffectDataInfo GVar2;

        if (EPBKNNCHPCA == EPAWN_ANIMATION_TYPE.APPEAR)
        {
            key = EANIMATION_TYPE_EFFECT.APPEAR;
        }
        else
        {
            switch (EPBKNNCHPCA)
            {
                case EPAWN_ANIMATION_TYPE.SUCCESS:
                    key = EANIMATION_TYPE_EFFECT.SUCCESS;
                    break;
                case EPAWN_ANIMATION_TYPE.FAIL:
                    key = EANIMATION_TYPE_EFFECT.FAIL;
                    break;
                case EPAWN_ANIMATION_TYPE.ADJUST:
                    key = EANIMATION_TYPE_EFFECT.ADJUST;
                    break;
                case EPAWN_ANIMATION_TYPE.PREPARE_START:
                    key = EANIMATION_TYPE_EFFECT.WAITSTART;
                    break;
                case EPAWN_ANIMATION_TYPE.PREPARE_LOOP:
                    key = EANIMATION_TYPE_EFFECT.WAITLOOP;
                    break;
                case EPAWN_ANIMATION_TYPE.STARTWITHPATTERN:
                    key = EANIMATION_TYPE_EFFECT.PATTERNSTART;
                    break;
                case EPAWN_ANIMATION_TYPE.RUNWITHPATTERN:
                    key = EANIMATION_TYPE_EFFECT.PATTERNLOOP;
                    break;
                case EPAWN_ANIMATION_TYPE.ENDRUNWITHPATTERN:
                    key = EANIMATION_TYPE_EFFECT.PATTERNEND;
                    break;
                case EPAWN_ANIMATION_TYPE.IDLE_LOBBY:
                    key = EANIMATION_TYPE_EFFECT.IDLE_LOBBY;
                    break;
                default:
                    if ((EPBKNNCHPCA) == EPAWN_ANIMATION_TYPE.IDLE)
                    {
                        key = EANIMATION_TYPE_EFFECT.IDLE;
                    }
                    else
                    {
                        key = EANIMATION_TYPE_EFFECT.NONE;
                    }
                    break;
            }
        }
        this_00 = this.HMMHMBLIGOF;
        if ((this_00) != (null))
        {
            bVar1 = this_00.ContainsKey(key);
            if (bVar1)
            {
                GVar2 = this.HMMHMBLIGOF[key];
                return GVar2;
            }
            this_00 = null;
        }

        GVar2 = new();
        return GVar2;
    }

    public GameObject GetSummonGimmickChangePositionEffect()
    {
        return this.mSummonGimmickChangePositionEffect;
    }

    public List<PawnMeshRendererInfoStr> GetCharacterSkinnedMeshRenderer()
    {
        return this.mCharacterSkinnedMeshRenderer;
    }

    public List<PawnMeshRendererInfoStr> GetWeaponSkinnedMeshRendererList()
    {
        return this.mWeaponSkinnedMeshRendererList;
    }

    public Shader GetShader_Appear()
    {
        return this.mShader_Appear;
    }

    public Shader GetShader_Base()
    {
        return this.mShader_Base;
    }

    public Shader GetShader_Die()
    {
        return this.mShader_Die;
    }

    public Shader GetWeaponShader_Appear()
    {
        return this.mWeaponShader_Appear;
    }

    public Shader GetWeaponShader_Base()
    {
        return this.mWeaponShader_Base;
    }

    public Shader GetWeaponShader_Die()
    {
        return this.mWeaponShader_Die;
    }

    public bool IsShouldApplyAlphaTest()
    {
        return this.Apply_AlphaTest;
    }

    public bool IsShouldApplyShader_Appear()
    {
        return this.Apply_AppearShader;
    }

    public bool IsShouldApplyShader_Blend()
    {
        return this.Apply_BlendShader;
    }

    public bool IsShouldApplyShader_Die()
    {
        return this.Apply_DieShader;
    }

    public List<PawnFXInfo> GetCharacterFXList()
    {
        return this.mCharacterFXList;
    }

    public bool GetIsAppearEffectPlay()
    {
        return this.IsAppearEffectPlay;
    }

    public bool GetIsPlayDamageAni()
    {
        return this.IsPlayDamageAni;
    }

    public AnimationCurve GetPatternJumpCurve()
    {
        return this.PatternJumpCurve;
    }

    public float GetPatternJumpRunSpeed()
    {
        return this.PatternJumpRunSpeed;
    }

    public Vector3 GetOffsetUIDamage()
    {
        return this.OffsetUIDamage;
    }

    public BoneSocketInfo GetDamageSocketInfo()
    {
        return this.IOICDDLKIBA;
    }

    public bool IsForceDisable_AniBlend()
    {
        return this.mIsForceDisable_AniBlend;
    }

    public List<Transform> GetClothTransformList()
    {
        return this.mClothTransformList;
    }

    public bool GetIsPlayIdleAni()
    {
        return this.IsPlayIdleAni;
    }

    public float GetFollowCharacterBoneCamereRatio()
    {
        return this.mFollowCharacterBoneCamereRatio;
    }

    public GameDefine.BoneSocketInfo GetEffectSocketInfo_01()
    {
        return this.AKMIMGGJALG;
    }

    public GameDefine.BoneSocketInfo GetEffectSocketInfo_02()
    {
        return this.HLNGPPLAJFI;
    }

    public GameDefine.BoneSocketInfo GetEffectSocketInfo_03()
    {
        return this.LMKFGDAOHHM;
    }

    public GameDefine.BoneSocketInfo GetEffectSocketInfo_04()
    {
        return this.DDECLOLKNHN;
    }

    public GameDefine.BoneSocketInfo GetEffectSocketInfo_05()
    {
        return this.ODFGAKKHEBI;
    }

    public GameDefine.BoneSocketInfo GetEffectSocketInfo_Legend()
    {
        return this.GOFBNMEJJCG;
    }

    public Vector3 GetOffsetHeight()
    {
        return this.FJLOOEMJPMO;
    }

    internal Vector3 GetOffsetUISpell()
    {
        return this.OffsetUISpell;
    }

    public Vector3 GetCloseEyePosition()
    {
        return CloseEyePosition;
    }

    public float GetKeepTime_CloseEye()
    {
        return this.KeepTime_CloseEye;
    }

    public float GetKeepTime_OpenEye()
    {
        return this.KeepTime_OpenEye;
    }

    public bool IsIdleBlend_Lobby()
    {
        return this.mIsIdleBlend_Lobby;
    }

    public bool GetFollowRootboneRolling()
    {
        return this.FollowRootbone_Rolling;
    }
}