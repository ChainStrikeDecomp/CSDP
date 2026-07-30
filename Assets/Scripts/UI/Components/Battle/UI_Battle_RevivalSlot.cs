using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_RevivalSlot : MonoBehaviour
{
    public int _BMEKKHBMEKE_k__BackingField;
    public UIToggle _MHBODJMJMGK_k__BackingField;
    public TweenScale[] mTsEffects;
    private UISprite ADPGKHJFOIO;
    private UISprite[] MCAHEPGLOOO;
    private UISprite GBACGFILNNI;
    private UILabel JNOCGLGJCKH;
    private GameObject LKELEBALAOA;
    private BoxCollider CCLLAOJHONO;
    private bool OIGJDBCJMKP;

    public void Init()
    {
        Transform pTVar1;
        TweenScale[] pTVar2;
        UIToggle pUVar3;
        UISprite pUVar4;
        UISprite[] pUVar5;
        string n;
        UILabel pUVar8;
        BoxCollider pUVar9;
        GameObject pGVar10;
        uint uVar11;
        uint uStack_54;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_select");
        pTVar2 = pTVar1.GetComponents<TweenScale>();
        this.mTsEffects = pTVar2;
        pUVar3 = this.GetComponent<UIToggle>();
        this._MHBODJMJMGK_k__BackingField = pUVar3;
        EventDelegate.Set(pUVar3.onChange, () =>
        {
            bool POCNBNHDDBG;

            POCNBNHDDBG = this._MHBODJMJMGK_k__BackingField.value;
            this.DoClick(POCNBNHDDBG);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Image");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar4;
        pUVar5 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar5;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar5.Length) <= (uVar11))
            {
                break;
            }
            pUVar5 = this.MCAHEPGLOOO;
            pTVar1 = this.transform;
            uStack_54 = uVar11;
            n = UtilityClass.StrFormat("Info/Group_Grade/Grade{0}", uStack_54.ToString());
            pTVar1 = pTVar1.Find(n);
            pUVar4 = pTVar1.GetComponent<UISprite>();
            pUVar5[uVar11] = pUVar4;
            pUVar5 = this.MCAHEPGLOOO;
            uVar11 = (uVar11) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Label-Name (1)");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Area");
        if ((pTVar1) != (null))
        {
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.GBACGFILNNI = pUVar4;
            pUVar9 = this.GetComponent<BoxCollider>();
            this.CCLLAOJHONO = pUVar9;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Spell/Die_Cantrevive");
            if ((pTVar1) != (null))
            {
                pGVar10 = pTVar1.gameObject;
                this.LKELEBALAOA = pGVar10;
                this.OIGJDBCJMKP = false;
                return;
            }
        }
    }

    public void DoClick(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        uint uVar4;
        TweenScale[] pTVar5;

        pTVar5 = this.mTsEffects;
        bVar1 = this.OIGJDBCJMKP;
        BGPFPBHEKJL = pTVar5[0].gameObject;
        if ((bVar1) == (false))
        {
            if (!(POCNBNHDDBG))
            {
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            uVar4 = 0;
            while (true)
            {
                if ((this.mTsEffects.Length) <= (uVar4))
                {
                    break;
                }
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].ResetToBeginning();
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].PlayForward();
                uVar4 = (uVar4) + (1);
            }
        }
        else
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            uVar4 = 0;
            while (true)
            {
                if ((this.mTsEffects.Length) <= (uVar4))
                {
                    break;
                }
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].ResetToBeginning();
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].PlayForward();
                uVar4 = (uVar4) + (1);
            }
        }
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP, bool LJGMDAPHJFO)
    {
        bool bVar2;
        int iVar3;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        EPARTY_TYPE NPOJGFKGIFE;
        string pSVar4;
        TableManager this_00;
        GameObject pGVar6;
        uint uVar7;
        TweenScale[] pTVar8;
        UnityEngine.Object pOVar9;
        Collider this_01;
        UISprite[] pUVar10;
        UILabel this_02;
        UISprite pUVar11;
        bool uVar12;
        int local_64;

        iVar3 = IGBLBAECHJP.GetUID();
        this._BMEKKHBMEKE_k__BackingField = iVar3;
        iVar3 = IGBLBAECHJP.GetCharacterTableID();
        var local_148 = IGBLBAECHJP.GetCostume();
        var local_90 = local_148;
        pSVar4 = UIUtilityClass.GetCharacterPortrait(iVar3, local_90);
        UIUtilityClass.SetSprite(pSVar4, this.ADPGKHJFOIO);
        uVar7 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar7))
            {
                break;
            }
            pUVar10 = this.MCAHEPGLOOO;
            pGVar6 = pUVar10[uVar7].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar7 = (uVar7) + (1);
        }
        uVar7 = 0;
        while (true)
        {
            iVar3 = IGBLBAECHJP.GetGrade();
            if ((iVar3) <= (uVar7))
            {
                break;
            }
            this_00 = TableManager.Instance;
            iVar3 = IGBLBAECHJP.GetCharacterTableID();
            var local_148_1 = this_00.GetCharacterTable(iVar3);
            pUVar10 = this.MCAHEPGLOOO;
            pUVar11 = pUVar10[uVar7];
            uVar12 = local_148_1.mIsAwaken;
            if ((local_148_1.mLegendType) == ELEGEND_CHAR_TYPE.NONE)
            {
                pSVar4 = UIUtilityClass.GetSpriteName_Grade(uVar12);
            }
            else
            {
                pSVar4 = UIUtilityClass.GetSpriteName_GradeLegend(uVar12);
            }
            pUVar11.spriteName = pSVar4;
            pUVar10 = this.MCAHEPGLOOO;
            pGVar6 = pUVar10[uVar7].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            uVar7 = (uVar7) + (1);
        }
        this_02 = this.JNOCGLGJCKH;
        local_64 = IGBLBAECHJP.GetCurrentLevel();
        pSVar4 = Inlined.FUN_024e61d4(local_64);
        this_02.text = pSVar4;
        pUVar11 = this.GBACGFILNNI;
        OMFLOJFMKNO = IGBLBAECHJP.GetAttackRangeTypeEnum();
        NPOJGFKGIFE = IGBLBAECHJP.GetPartyType();
        pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, NPOJGFKGIFE, false);
        pUVar11.spriteName = pSVar4;
        this.OIGJDBCJMKP = LJGMDAPHJFO;
        if (LJGMDAPHJFO)
        {
            pTVar8 = this.mTsEffects;
            pGVar6 = pTVar8[0].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pOVar9 = this.CCLLAOJHONO;
            bVar2 = pOVar9 != null;
            if (!(bVar2))
            {
                bVar2 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                if (bVar2)
                {
                    pGVar6 = this.LKELEBALAOA;
                    UtilityClass.SetActiveSafe(pGVar6, true);
                    pOVar9 = this.CCLLAOJHONO;
                    bVar2 = pOVar9 != null;
                    if (bVar2)
                    {
                        this.CCLLAOJHONO.enabled = false;
                    }
                }
                return;
            }
            this_01 = this.CCLLAOJHONO;
            bVar2 = false;
        }
        else
        {
            pOVar9 = this.CCLLAOJHONO;
            bVar2 = pOVar9 != null;
            if (!(bVar2))
            {
                bVar2 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                if (bVar2)
                {
                    pGVar6 = this.LKELEBALAOA;
                    UtilityClass.SetActiveSafe(pGVar6, true);
                    pOVar9 = this.CCLLAOJHONO;
                    bVar2 = pOVar9 != null;
                    if (bVar2)
                    {
                        this.CCLLAOJHONO.enabled = false;
                    }
                }
                return;
            }
            this_01 = this.CCLLAOJHONO;
            bVar2 = true;
        }
        this_01.enabled = bVar2;
        bVar2 = IGBLBAECHJP.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
        if (bVar2)
        {
            pGVar6 = this.LKELEBALAOA;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pOVar9 = this.CCLLAOJHONO;
            bVar2 = pOVar9 != null;
            if (bVar2)
            {
                this.CCLLAOJHONO.enabled = false;
            }
        }
        return;
    }
}