using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Portrait_SkillGroup : MonoBehaviour
{
    public UIGrid KNLGJKILICE;
    public List<SlotInfo> ADDKAAINAKP;
    public int IPDDFLPKDJB;

    public class SlotInfo
    {
        public Transform mTransform;
        public UISprite mImage;
        public UISprite mDimmed;
        public UILabel mLabelCooltime;
        public UISprite mSprCooltime;
        public int mSkillTableID;
        public int mCurCoolTime;
        public bool mIsDead;

        public void Init(Transform LBMMGPPOFME)
        {
            Transform pTVar1;
            UISprite pUVar2;
            UILabel pUVar3;

            this.mTransform = LBMMGPPOFME;
            pTVar1 = LBMMGPPOFME.Find("Image");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.mImage = pUVar2;
            pTVar1 = LBMMGPPOFME.Find("Dimd");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.mDimmed = pUVar2;
            pTVar1 = LBMMGPPOFME.Find("Cooltime");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.mLabelCooltime = pUVar3;
            pTVar1 = LBMMGPPOFME.Find("Cooltime/Sprite");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.mSprCooltime = pUVar2;
            this.mSkillTableID = -(1);
            this.mCurCoolTime = -(1);
            this.mIsDead = false;
            return;
        }


        public void Refresh(BattlePawn AJJEPFPPHON, BattlePawnSkillStr JLAEHBJFNMH, bool ALKCCJPDAJB)
        {
            int iVar1;
            GameObject pGVar2;
            string pSVar3;
            UILabel this_00;
            UISprite AFGHGGHIJIN;

            pGVar2 = this.mTransform.gameObject;
            pGVar2.SetActive(true);
            this.UpdateDead(ALKCCJPDAJB);
            if (!(ALKCCJPDAJB))
            {
                this.UpdateDimmed(AJJEPFPPHON);
                iVar1 = JLAEHBJFNMH.mTableID;
                if ((this.mSkillTableID) != (iVar1))
                {
                    this.mCurCoolTime = -(1);
                    this.mSkillTableID = iVar1;
                    pSVar3 = JLAEHBJFNMH.mIconNameStr;
                    AFGHGGHIJIN = this.mImage;
                    UIUtilityClass.SetSprite(pSVar3, AFGHGGHIJIN);
                }
                iVar1 = JLAEHBJFNMH.mCoolTime_Current;
                if ((this.mCurCoolTime) != (iVar1))
                {
                    this.mCurCoolTime = iVar1;
                    pGVar2 = this.mLabelCooltime.gameObject;
                    if ((iVar1) < (1))
                    {
                        pGVar2.SetActive(false);
                        return;
                    }
                    pGVar2.SetActive(true);
                    this_00 = this.mLabelCooltime;
                    pSVar3 = Inlined.FUN_024e61d4(this.mCurCoolTime);
                    if ((this_00) != (null))
                    {
                        this_00.text = pSVar3;
                        if ((this.mSprCooltime) != (null))
                        {
                            this.mSprCooltime.fillAmount = (this.mCurCoolTime) / (JLAEHBJFNMH.mCoolTime_Origin);
                            return;
                        }
                    }
                }
            }
            return;
        }

        public void UpdateDead(bool ALKCCJPDAJB)
        {
            GameObject pGVar1;
            bool value;

            if (((this.mIsDead) != (false)) == (ALKCCJPDAJB))
            {
                return;
            }
            this.mIsDead = ALKCCJPDAJB;
            if (ALKCCJPDAJB)
            {
                this.mCurCoolTime = -(1);
                pGVar1 = this.mDimmed.gameObject;
                pGVar1.SetActive(true);
                pGVar1 = this.mLabelCooltime.gameObject;
                value = false;
            }
            else
            {
                pGVar1 = this.mDimmed.gameObject;
                pGVar1.SetActive(false);
                pGVar1 = this.mLabelCooltime.gameObject;
                value = true;
            }
            pGVar1.SetActive(value);
            return;
        }

        public void UpdateDimmed(BattlePawn AJJEPFPPHON)
        {
            ushort uVar1;
            bool bVar2;
            bool uVar5;
            GameObject BGPFPBHEKJL;
            AppliedSpellStr auStack_558;
            AppliedSpellStr GStack_3a0;
            AppliedSpellStr auStack_1e8;

            auStack_1e8 = new();
            bVar2 = AJJEPFPPHON.IsCanUseSkill(false, false);
            if (bVar2)
            {
                GStack_3a0 = AJJEPFPPHON.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
                auStack_1e8 = GStack_3a0;
                auStack_558 = new();
                uVar5 = auStack_1e8.Equals(auStack_558);
                BGPFPBHEKJL = this.mDimmed.gameObject;
                if (uVar5)
                {
                    bVar2 = false;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
                    return;
                }
            }
            else
            {
                BGPFPBHEKJL = this.mDimmed.gameObject;
            }
            bVar2 = true;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
            return;
        }

    }

    public UI_Battle_Portrait_SkillGroup()
    {
        ADDKAAINAKP = new();
    }

    public void Awake()
    {
        Transform pTVar1;
        pTVar1 = this.transform;
        Inlined.FUN_01b87490(this, pTVar1);
        return;
    }

    public void Refresh(BattlePawn JOLNENHDAAN)
    {
        int iVar1;
        bool ALKCCJPDAJB;
        int iVar11;
        int iVar12;
        SlotInfo this_00;
        SlotInfo pDVar13;
        GameObject this_01;
        int index;
        UIGrid pUVar14;
        int IDMNGAEOCBB;
        BattlePawnSkillStr local_2c0;
        BattlePawnSkillStr local_1b8;

        iVar11 = JOLNENHDAAN.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        ALKCCJPDAJB = JOLNENHDAAN.IsDead();
        if ((iVar11) < (1))
        {
            index = 0;
        }
        else
        {
            index = 0;
            IDMNGAEOCBB = 0;
            do
            {
                local_1b8 = JOLNENHDAAN.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                iVar1 = local_1b8.mCoolTime_Origin;
                if (((0) < (iVar1)) && ((local_1b8.mIsHideSkill) == (false)))
                {
                    iVar12 = this.ADDKAAINAKP.Count;
                    if ((iVar12) <= (index))
                    {
                        break;
                    }
                    this_00 = this.ADDKAAINAKP[index];
                    local_2c0 = local_1b8;
                    local_2c0.mIsHideSkill = false;
                    this_00.Refresh(JOLNENHDAAN, local_2c0, ALKCCJPDAJB);
                    index = (index) + (1);
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar11));
        }
        if ((this.IPDDFLPKDJB) != (index))
        {
            pUVar14 = this.KNLGJKILICE;
            this.IPDDFLPKDJB = index;
            pUVar14.Reposition();
            index = this.IPDDFLPKDJB;
        }
        while (true)
        {
            iVar11 = this.ADDKAAINAKP.Count;
            if ((iVar11) <= (index))
            {
                return;
            }
            pDVar13 = this.ADDKAAINAKP[index];
            if ((pDVar13) == (null))
            {
                break;
            }
            this_01 = pDVar13.mTransform.gameObject;
            this_01.SetActive(false);
            index = (index) + (1);
        }
    }

}