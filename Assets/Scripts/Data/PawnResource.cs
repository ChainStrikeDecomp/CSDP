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

    internal virtual EffectData GetCommonEffect(EEffectType OMFLOJFMKNO, int GABHDKJMKBL = 0)
    {
        throw new NotImplementedException();
    }

    internal virtual void Inner_Destroy()
    {
        throw new NotImplementedException();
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

    public void SetAnimatorController(Animator KCDHDCAKBKN)
    {
        return;
    }

    public GameObject GetGameobjectProvation()
    {
        return null;
    }

    public RuntimeAnimatorController GetSkillAnimator()
    {
        return null;
    }

}