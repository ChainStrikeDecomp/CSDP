using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Portrait_SkillGroup : MonoBehaviour
{
    private UIGrid KNLGJKILICE;
    private List<SlotInfo> ADDKAAINAKP;
    private int IPDDFLPKDJB;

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

        internal void Refresh(BattlePawn AJJEPFPPHON, GameDefine.BattlePawnSkillStr JLAEHBJFNMH, bool ALKCCJPDAJB)
        {
            throw new NotImplementedException();
        }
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