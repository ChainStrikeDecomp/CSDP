using System;
using System.Collections.Generic;
using static GameDefine;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class PawnResource
{
    protected Dictionary<GameDefine.EPAWN_ANIMATION_TYPE, AnimationEffectInfoStr> GICCBCDCELH;
    protected Pawn PODKGCPKEGF;

    public virtual EffectData GetCommonEffect(EEffectType OMFLOJFMKNO, int GABHDKJMKBL = 0)
    {
        throw new NotImplementedException();
    }

    public virtual void Inner_Destroy()
    {
        List<EffectResourceInfoStr> this_00;
        Dictionary<int, List<EffectData>> this_01;
        int iVar1;
        bool uVar2;
        int iVar3;

        if ((this.GICCBCDCELH) != (null))
        {
            var auStack_98 = this.GICCBCDCELH.GetEnumerator();
            uVar2 = auStack_98.MoveNext();
            while (uVar2)
            {
                var auStack_140 = auStack_98.Current;
                var pEStack_c0 = auStack_140;
                var pOStack_118 = pEStack_c0.Value;
                this_01 = pOStack_118.mDictAddEffectData;
                this_00 = pOStack_118.mEffectData;
                if ((this_00) != (null))
                {
                    iVar1 = this_00.Count;
                    if ((0) < (iVar1))
                    {
                        iVar3 = 0;
                        do
                        {
                            var auStack_140_2 = this_00[iVar3];
                            iVar3 = (iVar3) + (1);
                        } while ((iVar1) != (iVar3));
                    }
                    this_00.Clear();
                }
                if ((this_01) != (null))
                {
                    var auStack_140_3 = this_01.GetEnumerator();
                    var pEStack_f0 = auStack_140_3;
                    while (true)
                    {
                        uVar2 = pEStack_f0.MoveNext();
                        if (!uVar2)
                        {
                            break;
                        }
                        var auStack_100 = pEStack_f0.Current;
                        var this_03 = auStack_100.Value;
                        iVar1 = this_03.Count;
                        iVar3 = 0;
                        while (true)
                        {
                            if ((iVar1) <= (iVar3))
                            {
                                break;
                            }
                            this_03[iVar3] = null;
                            iVar3 = (iVar3) + (1);
                        }
                        this_03.Clear();
                    }
                }
                uVar2 = auStack_98.MoveNext();
            }
            this.GICCBCDCELH.Clear();
        }
        this.PODKGCPKEGF = null;
        return;
    }


    public enum EEffectType
    {
        Appear = 0,
        FootStep = 1,
        Damage = 2,
        Die = 3,
        TurnEnable = 4,
        Select = 5,
        BeTargeted_Debuff_Ground = 6,
        BeTargeted_Debuff_Ground_All = 7,
        BeTargeted_Buff_Ground = 8,
        BeTargeted_Buff_Ground_All = 9,
        KnockBack = 10,
        Revival = 11,
        SummonGimmickTowerChangePosition = 12
    }

    public struct AnimationEffectInfoStr
    {
        // Fields
        public AnimationEffectScriptableObjectData mData;
        public List<GameDefine.EffectResourceInfoStr> mEffectData;
        public Dictionary<int, List<EffectData>> mDictAddEffectData;
    }

    public PawnResource(Pawn JOLNENHDAAN, ref GameDefine.JoinBattleCharacterStr GBOKKMKAPFM, GameDefine.EPARTY_TYPE ALPCFOBOJJK)
    {
        Dictionary<EPAWN_ANIMATION_TYPE, AnimationEffectInfoStr> this_00;
        this_00 = new();
        this.GICCBCDCELH = this_00;
        this.PODKGCPKEGF = JOLNENHDAAN;
        return;
    }

    public void LoadAnimationEffectData(EPAWN_ANIMATION_TYPE CKPLHNKMJAN)
    {
        float fVar1;
        Vector3 pLVar3;
        bool bVar4;
        int iVar5;
        UPResourceManager pUVar6;
        GameObject pSVar7;
        AnimationEffectScriptableObjectData pEVar8;
        List<EffectResourceInfoStr> this_00;
        AnimationEffectData pDVar9;
        string pSVar10;
        EffectData item;
        List<EffectData> this_01;
        EffectData item_00;
        AnimationEffectScriptableObjectData this_02;
        int iVar12;
        int index;
        PawnAnimationEffectDataInfo GVar13;
        Dictionary<int, List<EffectData>> local_a0;
        AnimationEffectInfoStr local_78;

        GVar13 = this.PODKGCPKEGF.GetAnimationEffectDataInfo(CKPLHNKMJAN);
        bVar4 = GVar13.Object == null;
        if (bVar4)
        {
            return;
        }
        GVar13 = this.PODKGCPKEGF.GetAnimationEffectDataInfo(CKPLHNKMJAN);
        this_02 = GVar13.Object as AnimationEffectScriptableObjectData;
        if ((this_02) != (null))
        {
            if ((this_02.mAnimationEffectDataList) == (null))
            {
                return;
            }
            iVar5 = this_02.mAnimationEffectDataList.Count;
            if ((iVar5) < (1))
            {
                return;
            }
            pUVar6 = UPResourceManager.Instance;
            pEVar8 = pUVar6.LoadResourceLimit<AnimationEffectScriptableObjectData>(this_02.name, this_02, 5, null);
            this_00 = new();
            local_a0 = null;
            index = 0;
            while (true)
            {
                iVar5 = this_02.mAnimationEffectDataList.Count;
                if ((iVar5) <= (index))
                {
                    if ((this.GICCBCDCELH) != (null))
                    {
                        local_78 = new()
                        {
                            mDictAddEffectData = local_a0,
                            mData = pEVar8,
                            mEffectData = this_00
                        };
                        this.GICCBCDCELH.Add(CKPLHNKMJAN, local_78);
                        return;
                    }
                }
                pDVar9 = this_02.mAnimationEffectDataList[index];
                pSVar7 = pDVar9.mPrefabObject;
                pUVar6 = UPResourceManager.Instance;
                pSVar10 = pSVar7.name;
                var pAVar11_go = pUVar6.LoadResourceLimit<GameObject>(pSVar10, pSVar7, 5, null);
                item = pAVar11_go.GetComponent<EffectData>();
                pDVar9 = this_02.mAnimationEffectDataList[index];
                pLVar3 = pDVar9.mOffsetPosition;
                fVar1 = pDVar9.mOffsetPosition.z;
                pDVar9 = this_02.mAnimationEffectDataList[index];
                if ((pDVar9) == (null))
                {
                    break;
                }
                var local_78_efr = new EffectResourceInfoStr()
                {
                    mEffectRes = item,
                    mOffset = pLVar3
                };
                this_00.Add(local_78_efr);
                pDVar9 = this_02.mAnimationEffectDataList[index];
                pSVar10 = pDVar9.mEventName;
                bVar4 = pSVar10.Equals(GameDefine.ANIM_EVENT_HACKLE_TILE);
                if (bVar4)
                {
                    if ((local_a0) == (null))
                    {
                        local_a0 = new();
                    }
                    this_01 = new();
                    this_01.Add(item);
                    iVar12 = 4;
                    do
                    {
                        pUVar6 = UPResourceManager.Instance;
                        pSVar10 = pSVar7.name;
                        pAVar11_go = pUVar6.LoadResourceLimit<GameObject>(pSVar10, pSVar7, 5, null);
                        item_00 = pAVar11_go.GetComponent<EffectData>();
                        this_01.Add(item_00);
                        iVar12 = (iVar12) + (-(1));
                    } while ((iVar12) != (0));
                    local_a0.Add(index, this_01);
                }
                index = (index) + (1);
            }
        }
    }

    public virtual void SetAnimatorController(Animator KCDHDCAKBKN)
    {
        return;
    }

    public virtual GameObject GetGameobjectProvation()
    {
        return null;
    }

    public virtual RuntimeAnimatorController GetSkillAnimator()
    {
        return null;
    }

    public List<EffectData> PlayAnimationEffect(string DOHKEPLHLIO, int BFKHIAHIMCP)
    {
        EPAWN_ANIMATION_TYPE bVar1;
        Vector3 GHAOEPKGFLJ;
        AnimationEffectScriptableObjectData x;
        bool bVar3;
        int iVar4;
        List<EffectData> this_00;
        AnimationEffectData pDVar5;
        List<EffectData> this_01;
        EffectData this_02;
        int index;
        string pSVar9;
        Dictionary<EPAWN_ANIMATION_TYPE, AnimationEffectInfoStr> this_03;
        BattlePawn this_04;
        Pawn CJLGMOCBDOH;
        Pawn OEOJJLABFMK;
        Vector3 IIPMGNBFIEK;
        Vector3 VVar10;
        EffectResourceInfoStr GStack_100;
        AnimationEffectInfoStr PStack_e8;
        EffectResourceInfoStr local_d0;
        AnimationEffectInfoStr local_b8;

        this_00 = new();
        bVar1 = this.PODKGCPKEGF.GMEKPJMJDBJ;
        bVar3 = this.GICCBCDCELH.ContainsKey(bVar1);
        if (bVar3)
        {
            local_b8 = this.GICCBCDCELH[bVar1];
            x = local_b8.mData;
            bVar3 = x == null;
            if (!(bVar3))
            {
                if ((x.mAnimationEffectDataList) != (null))
                {
                    local_b8 = this.GICCBCDCELH[bVar1];
                    if ((local_b8.mEffectData) != (null))
                    {
                        index = 0;
                        while (true)
                        {
                            local_b8 = this.GICCBCDCELH[bVar1];
                            iVar4 = local_b8.mEffectData.Count;
                            if ((iVar4) <= (index))
                            {
                                break;
                            }
                            pDVar5 = x.mAnimationEffectDataList[index];
                            bVar3 = pDVar5.mEventName.Equals(DOHKEPLHLIO);
                            if (bVar3)
                            {
                                pDVar5 = x.mAnimationEffectDataList[index];
                                pSVar9 = pDVar5.mEventName;
                                bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_HACKLE_TILE);
                                this_03 = this.GICCBCDCELH;
                                if (bVar3)
                                {
                                    local_b8 = this_03[bVar1];
                                    this_01 = local_b8.mDictAddEffectData[index];
                                    this_02 = this_01[BFKHIAHIMCP];
                                }
                                else
                                {
                                    local_b8 = this_03[bVar1];
                                    local_d0 = local_b8.mEffectData[index];
                                    this_02 = local_d0.mEffectRes;
                                }
                                bVar3 = this_02 != null;
                                if (bVar3)
                                {
                                    IIPMGNBFIEK = this.PODKGCPKEGF.GetCurrentPosition();
                                    pDVar5 = x.mAnimationEffectDataList[index];
                                    pSVar9 = pDVar5.mEventName;
                                    bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_JUMP_TILE);
                                    if (bVar3)
                                    {
                                        this_04 = this.PODKGCPKEGF as BattlePawn;
                                        VVar10 = this_04.GetDestination();
                                        this_04.SetCurrentPosition(VVar10);
                                    }
                                    else
                                    {
                                        pDVar5 = x.mAnimationEffectDataList[index];
                                        pSVar9 = pDVar5.mEventName;
                                        bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_JUMP_TILE_1);
                                        if (bVar3)
                                        {
                                            this_04 = this.PODKGCPKEGF as BattlePawn;
                                            VVar10 = this_04.GetDestination();
                                            this_04.SetCurrentPosition(VVar10);
                                        } 
                                        else
                                        {
                                            pDVar5 = x.mAnimationEffectDataList[index];
                                            pSVar9 = pDVar5.mEventName;
                                            bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_JUMP_TILE_2);
                                            if (bVar3)
                                            {
                                                this_04 = this.PODKGCPKEGF as BattlePawn;
                                                VVar10 = this_04.GetDestination();
                                                this_04.SetCurrentPosition(VVar10);
                                            }
                                        }
                                    }
                                    CJLGMOCBDOH = this.PODKGCPKEGF;
                                    VVar10 = Vector3.zero;
                                    OEOJJLABFMK = this.PODKGCPKEGF;
                                    local_b8 = this.GICCBCDCELH[bVar1];
                                    local_d0 = local_b8.mEffectData[index];
                                    GHAOEPKGFLJ = local_d0.mOffset;
                                    PStack_e8 = this.GICCBCDCELH[bVar1];
                                    GStack_100 = PStack_e8.mEffectData[index];
                                    this_02.Play_2(CJLGMOCBDOH, "RemovePlayEffectDataFromList", VVar10, OEOJJLABFMK, OEOJJLABFMK, 1.0f, GHAOEPKGFLJ, (GStack_100.mIsFollowOffsetByRotation) != (false), null);
                                    this.PODKGCPKEGF.AddPlayEffectDataToList(this_02);
                                    this_00.Add(this_02);
                                    pDVar5 = x.mAnimationEffectDataList[index];
                                    pSVar9 = pDVar5.mEventName;
                                    bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_JUMP_TILE);
                                    if (!(bVar3))
                                    {
                                        pDVar5 = x.mAnimationEffectDataList[index];
                                        pSVar9 = pDVar5.mEventName;
                                        bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_JUMP_TILE_1);
                                        if (!(bVar3))
                                        {
                                            pDVar5 = x.mAnimationEffectDataList[index];
                                            pSVar9 = pDVar5.mEventName;
                                            bVar3 = pSVar9.Equals(GameDefine.ANIM_EVENT_JUMP_TILE_2);
                                            if (!(bVar3))
                                            {
                                                index = (index) + (1);
                                                continue;
                                            }
                                        }
                                    }
                                    this.PODKGCPKEGF.SetCurrentPosition(IIPMGNBFIEK);
                                }
                            }
                            index = (index) + (1);
                        }
                    }
                }
            }
        }
        return this_00;
    }

    public virtual Transform GetTransformProvocationBone()
    {
        return null;
    }

    public virtual void SetResourceID_CommonResource(EPARTY_TYPE ALPCFOBOJJK, ref JoinBattleCharacterStr GBOKKMKAPFM)
    {
        return;
    }

    public virtual string PlaySkillEffect(BattlePawn MBNAGAINMGP, string GOEICEINNHC, bool BGMBLHJGOBA, bool KPCDEDKCNNF)
    {
        return String.Empty;
    }

    public void UnLoad()
    {
        AnimationEffectInfoStr x;
        List<EffectResourceInfoStr> this_00;
        Dictionary<int, List<EffectData>> this_01;
        int iVar1;
        bool uVar2;
        List<EffectData> this_02;
        int iVar3;

        if ((this.GICCBCDCELH) != (null))
        {
            var auStack_98 = this.GICCBCDCELH.GetEnumerator();
            uVar2 = auStack_98.MoveNext();
            while (uVar2)
            {
                var auStack_140 = auStack_98.Current;
                var pEStack_c0 = auStack_140;
                var pOStack_118 = pEStack_c0.Value;
                this_01 = pOStack_118.mDictAddEffectData;
                this_00 = pOStack_118.mEffectData;
                x = pOStack_118;
                if ((this_00) != (null))
                {
                    iVar1 = this_00.Count;
                    if ((0) < (iVar1))
                    {
                        iVar3 = 0;
                        do
                        {
                            // ??
                            //auStack_140 = this_00[iVar3];
                            iVar3 = (iVar3) + (1);
                        } while ((iVar1) != (iVar3));
                    }
                    this_00.Clear();
                }
                if ((this_01) != (null))
                {
                    var auStack_140_1 = this_01.GetEnumerator();
                    var pEStack_f0 = auStack_140_1;
                    while (true)
                    {
                        uVar2 = pEStack_f0.MoveNext();
                        if (!uVar2)
                        {
                            break;
                        }
                        var auStack_100 = pEStack_f0.Current;
                        this_02 = auStack_100.Value;
                        iVar1 = this_02.Count;
                        iVar3 = 0;
                        while (true)
                        {
                            if ((iVar1) <= (iVar3))
                            {
                                break;
                            }
                            this_02[iVar3] = null;
                            iVar3 = (iVar3) + (1);
                        }
                        this_02.Clear();
                    }
                }
                uVar2 = auStack_98.MoveNext();
            }
            this.GICCBCDCELH.Clear();
        }
        this.PODKGCPKEGF = null;
        return;
    }
}