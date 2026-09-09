using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Summon_Select_CharacterDirection_Slot : MonoBehaviour
{
    public float mTooltipOffset;
    public UI_PortraitInfo mPortrait;
    public UISprite mSelectedBG;
    public GameDefine.CharacterTableStr _PBIOICCOKAP_k__BackingField;
    private Action<GameDefine.CharacterTableStr> OOEDPDKLLFK;

    public class SkillIcon : MonoBehaviour
    {
        public GameDefine.SkillTableStr mTableSkill;
        private UISprite PHLKOKIHKLC;

        public void Awake()
        {
            Transform pTVar1;
            UISprite pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Icon");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.PHLKOKIHKLC = pUVar2;
            return;
        }

        public void SetData(SkillTableStr EOOGBFIKHKM)
        {
            string BGJPPJGAGKJ;
            UISprite AFGHGGHIJIN;

            this.mTableSkill = EOOGBFIKHKM;
            BGJPPJGAGKJ = Inlined.FUN_01b28a60(EOOGBFIKHKM, new());
            AFGHGGHIJIN = this.PHLKOKIHKLC;
            UIUtilityClass.SetSprite(BGJPPJGAGKJ, AFGHGGHIJIN);
            return;
        }
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_PortraitInfo this_01;
        UISprite pUVar2;
        UIEventTrigger pUVar3;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Char/UI_PortraitInfo");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_PortraitInfo>();
        this.mPortrait = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Selecting");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.mSelectedBG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Char");
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.DoClick);
        return;
    }


    public UI_Summon_Select_CharacterDirection_Slot()
    {
        this.mTooltipOffset = 370.0f;
        return;
    }

    public void SetData(CharacterTableStr EANLOPNHBIE, Action<CharacterTableStr> NNKJNLIBJIB)
    {
        CharacterTableStr pGVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        int iVar6;
        UI_PortraitInfo this_00;
        List<SkillInfoInCharacterTableStr> pLVar7;
        SkillInfoInCharacterTableStr GVar8;
        CharacterTableStr GStack_2b0;
        SkillTableStr GStack_1d0;
        CharacterTableStr GStack_118;

        this._PBIOICCOKAP_k__BackingField = EANLOPNHBIE;
        pGVar1 = this._PBIOICCOKAP_k__BackingField;
        this_00 = this.mPortrait;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        var GStack_1d0_1 = pGVar1;
        GStack_2b0 = GStack_1d0_1;
        this_00.SetData_1(GStack_2b0, GameDefine.EPARTY_TYPE.USER, 1, new());
        iVar3 = 0;
        while (true)
        {
            pLVar7 = this._PBIOICCOKAP_k__BackingField.mSkillInfoList;
            iVar2 = pLVar7.Count;
            if ((iVar2) <= (iVar3))
            {
                break;
            }
            pLVar7 = this._PBIOICCOKAP_k__BackingField.mSkillInfoList;
            GVar8 = pLVar7[iVar3];
            if (GVar8.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                pTVar5 = TableManager.Instance;
                GStack_118 = pGVar1;
                iVar2 = Inlined.FUN_01a257f8(GStack_118);
                GStack_1d0 = pTVar5.GetSkillTable(iVar2);
                if ((GStack_1d0.mIsHideSkill) == (false))
                {
                    this.SetSkillIcon(0, GStack_1d0.mTableID);
                }
            }
            iVar3 = (iVar3) + (1);
        }
        GStack_118 = pGVar1;
        iVar3 = Inlined.FUN_01a258dc(GStack_118);
        if ((0) < (iVar3))
        {
            iVar6 = 0;
            iVar3 = 1;
            do
            {
                pTVar5 = TableManager.Instance;
                GStack_118 = pGVar1;
                iVar4 = Inlined.FUN_01a259a0(GStack_118, iVar6, out var _);
                GStack_1d0 = pTVar5.GetSkillTable(iVar4);
                if ((GStack_1d0.mIsHideSkill) == (false))
                {
                    if ((this._PBIOICCOKAP_k__BackingField.mLegendType) == (0))
                    {
                        if ((iVar3) < (4))
                        {
                            this.SetSkillIcon(iVar3, GStack_1d0.mTableID);
                        }
                    }
                    else if (iVar3 < 5)
                    {
                        this.SetSkillIcon(iVar3, GStack_1d0.mTableID);
                    }
                    iVar3 = (iVar3) + (1);
                }
                iVar6 = (iVar6) + (1);
                GStack_118 = pGVar1;
                iVar4 = Inlined.FUN_01a258dc(GStack_118);
            } while ((iVar6) < (iVar4));
        }
        return;
    }

    public void DoClick()
    {
        Action<CharacterTableStr> this_00;
        CharacterTableStr GStack_e8;

        this_00 = this.OOEDPDKLLFK;
        if ((this_00) != (null))
        {
            GStack_e8 = this._PBIOICCOKAP_k__BackingField;
            this_00.Invoke(GStack_e8);
        }
        return;
    }

    public void SetSelected(bool MMPNOKBLHED)
    {
        GameObject this_00;
        this_00 = this.mSelectedBG.gameObject;
        this_00.SetActive(MMPNOKBLHED);
        return;
    }

    public void SetSkillIcon(int IDMNGAEOCBB, int JLOFOOFNILA)
    {
        string n;
        Transform pTVar1;
        GameObject this_00;
        SkillIcon this_01;
        TableManager this_02;
        UIEventTrigger pUVar2;
        List<EventDelegate> GKMEFHBPPKM_00;
        SkillTableStr GStack_1e8;
        SkillTableStr GStack_118;

        var iStack_ac = IDMNGAEOCBB;
        n = string.Format("Group_Skill/Slot{0}", iStack_ac);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find(n);
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<SkillIcon>();
        this_02 = TableManager.Instance;
        GStack_118 = this_02.GetSkillTable(JLOFOOFNILA);
        var auStack_a8 = GStack_118;
        this_00.SetActive(true);
        var auStack_180 = auStack_a8;
        GStack_1e8 = auStack_180;
        this_01.SetData(GStack_1e8);
        pUVar2 = this_00.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM_00 = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM_00, this.DoClick);
        var GKMEFHBPPKM = pUVar2.onLongTouch;
        EventDelegate.Set(GKMEFHBPPKM, this.LongTouchSkill);
        return;
    }

    public void LongTouchSkill()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSKillInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        UI_Popup_Skill_Tooltip this_01;

        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        SkillIcon OGABLPCPKMI = null;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                IOMKFNNJCEB = this_01;
                this_01.Init();
                OGABLPCPKMI = null;
            }
            var this_02 = Inlined.FUN_0161ee04(UICamera.lastHit);
            var pUVar3 = this_02.GetComponent<SkillIcon>();
            var bVar2 = pUVar3 != null;
            if (bVar2)
            {
                var y = OGABLPCPKMI;
                if (pUVar3 != y)
                {
                    var pUVar4 = IOMKFNNJCEB;
                    var stack188 = _PBIOICCOKAP_k__BackingField;
                    var sVar1 = _PBIOICCOKAP_k__BackingField.mAttackRangeTableID;
                    var stack120 = pUVar3.mTableSkill;
                    var stack68 = stack188;
                    var stack00 = stack120;
                    pUVar4.SetData_1(stack68, sVar1, stack00, 1);
                    var pTVar3 = transform;
                    var VVar6 = pTVar3.localPosition;
                    var fVar5 = mTooltipOffset;
                    pTVar3 = IOMKFNNJCEB.transform;
                    VVar6.y = VVar6.y + fVar5;
                    pTVar3.localPosition = VVar6;
                    OGABLPCPKMI = pUVar3;
                }
            }
            if (pUVar3 != null)
            {
                if (!UtilityClass.GetMouseButtonUp())
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF;
                    continue;
                }
            }
            var pUVar4_1 = IOMKFNNJCEB;
            if (pUVar4_1 != null)
            {
                IOMKFNNJCEB.FadeOut();
            }
            yield break;
        }
    }
}