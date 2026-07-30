using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Battle_Revival : BaseSubUI
{
    private UI_Battle_RevivalSlot[] IGBLIAPOKPH;
    private UIPlayTween KBAIKKALGIM;
    private int ENIFEDLFLPK;

    public void Init()
    {
        UIButton pUVar1;
        Transform pTVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UI_Battle_RevivalSlot[] pUVar7;
        GameObject this_00;
        UI_Battle_RevivalSlot pUVar8;
        uint uVar11;
        uint uStack_54;

        var pUVar1_1 = this.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar1_1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Button_check");
        pUVar1 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar1.onClick, ClickConfirm);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Button_check/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0001");
        pUVar4.text = pSVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Button_cancel");
        pUVar1 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar1.onClick, ClickCancel);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Button_cancel/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0008");
        if ((pUVar4) != (null))
        {
            pUVar4.text = pSVar6;
            pUVar7 = new UI_Battle_RevivalSlot[4];
            this.IGBLIAPOKPH = pUVar7;
            uVar11 = 0;
            while (true)
            {
                if ((pUVar7.Length) <= (uVar11))
                {
                    return;
                }
                pUVar7 = this.IGBLIAPOKPH;
                pTVar2 = this.transform;
                uStack_54 = uVar11;
                pSVar6 = UtilityClass.StrFormat("Base/Portrait{0}", uStack_54.ToString());
                pTVar2 = pTVar2.Find(pSVar6);
                this_00 = pTVar2.gameObject;
                pUVar8 = this_00.AddComponent<UI_Battle_RevivalSlot>();
                pUVar7[uVar11] = pUVar8;
                pUVar7 = this.IGBLIAPOKPH;
                if ((pUVar7.Length) <= (uVar11))
                {
                    break;
                }
                pUVar7[uVar11].Init();
                pUVar7 = this.IGBLIAPOKPH;
                uVar11 = (uVar11) + (1);
            }
        }
    }

    public void ClickCancel()
    {
        bool bVar1;
        int AGPPIFAPBJM;
        GameObject BGPFPBHEKJL;
        UI_Battle this_00;
        GameInfo this_01;
        BattlePartyManager pBVar2;
        BattlePartyManager this_02;
        BattleParty pBVar3;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = UI_Battle.Instance;
        this_00.ShowCharInfo(this.ENIFEDLFLPK);
        this_01 = GameInfo.Instance;
        bVar1 = this_01.IsAutoBattle;
        if (bVar1)
        {
            return;
        }
        pBVar2 = BattlePartyManager.Instance;
        this_02 = BattlePartyManager.Instance;
        pBVar3 = this_02.GetUserParty();
        AGPPIFAPBJM = pBVar3.GetUID();
        pBVar2.ResetSelectPawn(AGPPIFAPBJM);
        pBVar2 = BattlePartyManager.Instance;
        pBVar3 = pBVar2.GetUserParty();
        pBVar3.EnableController();
        return;
    }

    public void ClickConfirm()
    {
        bool bVar1;
        TableManager this_00;
        BattlePartyManager pBVar2;
        BattlePawn pBVar4;
        GameObject pGVar5;
        BattleParty pBVar6;
        GameInfo pGVar7;
        UI_Battle this_01;
        UIToggle this_02;
        TweenScale[] pTVar8;
        UI_Battle_RevivalSlot[] pUVar9;
        int uVar10;
        int iVar11;
        int iVar12;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("137_3_1");
        if (bVar1)
        {
            uVar10 = 0;
            while (true)
            {
                if ((this.IGBLIAPOKPH.Length) <= (uVar10))
                {
                    uVar10 = -1;
                    break;
                }
                pUVar9 = this.IGBLIAPOKPH;
                this_02 = pUVar9[uVar10]._MHBODJMJMGK_k__BackingField;
                bVar1 = this_02.value;
                if (bVar1)
                {
                    break;
                }
                uVar10 = (uVar10) + (1);
            }
            pBVar2 = BattlePartyManager.Instance;
            pUVar9 = this.IGBLIAPOKPH;
            pBVar4 = pBVar2.GetPawnByUID(pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField, true);
            bVar1 = pBVar4 != null;
            if (bVar1)
            {
                bVar1 = pBVar4.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                if (bVar1)
                {
                    this_01 = UI_Battle.Instance;
                    this_01.ShowNotification_CanNotRevival();
                    return;
                }
            }
            pGVar5 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pBVar2 = BattlePartyManager.Instance;
            pBVar6 = pBVar2.GetUserParty();
            pBVar6.SetSelectButtonControlType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.SKILL);
            pBVar2 = BattlePartyManager.Instance;
            pBVar6 = pBVar2.GetUserParty();
            pUVar9 = this.IGBLIAPOKPH;
            pBVar6.SelectPawnToController(pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField, false);
            pGVar7 = GameInfo.Instance;
            bVar1 = pGVar7.IsAutoBattle;
            if (bVar1)
            {
                return;
            }
            pBVar2 = BattlePartyManager.Instance;
            pBVar6 = pBVar2.GetUserParty();
            pBVar6.EnableController();
            return;
        }
        uVar10 = 0;
        iVar11 = 0;
        iVar12 = 0;
        while (true)
        {
            if ((this.IGBLIAPOKPH.Length) <= (uVar10))
            {
                break;
            }
            pUVar9 = this.IGBLIAPOKPH;
            if ((0) < (pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField))
            {
                pUVar9 = this.IGBLIAPOKPH;
                pTVar8 = pUVar9[uVar10].mTsEffects;
                pGVar5 = pTVar8[0].gameObject;
                bVar1 = pGVar5.activeSelf;
                if (bVar1)
                {
                    pBVar2 = BattlePartyManager.Instance;
                    pUVar9 = this.IGBLIAPOKPH;
                    iVar12 = (iVar12) + (1);
                    pBVar4 = pBVar2.GetPawnByUID(pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField, true);
                    bVar1 = pBVar4 != null;
                    if (bVar1)
                    {
                        bVar1 = pBVar4.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                        iVar11 = (iVar11) + (bVar1 ? 1 : 0);
                    }
                }
            }
            uVar10 = (uVar10) + (1);
        }
        if (((iVar12) < (1)) || ((iVar12) != (iVar11)))
        {
            uVar10 = 0;
            do
            {
                if ((this.IGBLIAPOKPH.Length) <= (uVar10))
                {
                    return;
                }
                pUVar9 = this.IGBLIAPOKPH;
                if ((0) < (pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField))
                {
                    pUVar9 = this.IGBLIAPOKPH;
                    pTVar8 = pUVar9[uVar10].mTsEffects;
                    pGVar5 = pTVar8[0].gameObject;
                    bVar1 = pGVar5.activeSelf;
                    if (bVar1)
                    {
                        pBVar2 = BattlePartyManager.Instance;
                        pUVar9 = this.IGBLIAPOKPH;
                        pBVar4 = pBVar2.GetPawnByUID(pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField, true);
                        bVar1 = pBVar4 != null;
                        if (bVar1)
                        {
                            bVar1 = pBVar4.IsAppliedSpell(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL, false);
                            if (!(bVar1))
                            {
                                pGVar5 = this.gameObject;
                                UtilityClass.SetActiveSafe(pGVar5, false);
                                pBVar2 = BattlePartyManager.Instance;
                                pBVar6 = pBVar2.GetUserParty();
                                pBVar6.SetSelectButtonControlType(GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE.SKILL);
                                pBVar2 = BattlePartyManager.Instance;
                                pBVar6 = pBVar2.GetUserParty();
                                pUVar9 = this.IGBLIAPOKPH;
                                pBVar6.SelectPawnToController(pUVar9[uVar10]._BMEKKHBMEKE_k__BackingField, false);
                                pGVar7 = GameInfo.Instance;
                                bVar1 = pGVar7.IsAutoBattle;
                                if (bVar1)
                                {
                                    return;
                                }
                                pBVar2 = BattlePartyManager.Instance;
                                pBVar6 = pBVar2.GetUserParty();
                                pBVar6.EnableController();
                                return;
                            }
                        }
                    }
                }
                uVar10 = (uVar10) + (1);
            } while (true);
        }
        this_01 = UI_Battle.Instance;
        this_01.ShowNotification_CanNotRevival();
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP, bool LJGMDAPHJFO)
    {
        bool bVar1;
        int iVar2;
        GameObject this_00;
        List<BattlePawn> this_01;
        GameObject pGVar4;
        BattlePawn IGBLBAECHJP_00;
        GameInfo this_02;
        BattlePartyManager this_03;
        BattleParty this_04;
        int uVar6;
        UI_Battle_RevivalSlot[] pUVar7;
        UI_Battle_RevivalSlot this_05;
        UIToggle this_06;

        iVar2 = IGBLBAECHJP.GetUID();
        this.ENIFEDLFLPK = iVar2;
        this_00 = this.gameObject;
        UtilityClass.SetActiveSafe(this_00, true);
        this_01 = this.GetSortedDeadMembers();
        uVar6 = 0;
        while (true)
        {
            if ((this.IGBLIAPOKPH.Length) <= (uVar6))
            {
                break;
            }
            pUVar7 = this.IGBLIAPOKPH;
            pGVar4 = pUVar7[uVar6].gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            uVar6 = (uVar6) + (1);
        }
        uVar6 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (uVar6))
            {
                this.KBAIKKALGIM.Play(true);
                this_02 = GameInfo.Instance;
                bVar1 = this_02.IsAutoBattle;
                if (bVar1)
                {
                    return;
                }
                this_03 = BattlePartyManager.Instance;
                this_04 = this_03.GetUserParty();
                this_04.DisableController();
                return;
            }
            pUVar7 = this.IGBLIAPOKPH;
            pGVar4 = pUVar7[uVar6].gameObject;
            UtilityClass.SetActiveSafe(pGVar4, true);
            pUVar7 = this.IGBLIAPOKPH;
            this_05 = pUVar7[uVar6];
            IGBLBAECHJP_00 = this_01[uVar6];
            this_05.SetData(IGBLBAECHJP_00, LJGMDAPHJFO);
            pUVar7 = this.IGBLIAPOKPH;
            this_06 = pUVar7[uVar6]._MHBODJMJMGK_k__BackingField;
            bVar1 = this_06.value;
            pUVar7 = this.IGBLIAPOKPH;
            if ((pUVar7) == (null))
            {
                break;
            }
            pUVar7[uVar6].DoClick(bVar1);
            uVar6 = (uVar6) + (1);
        }
    }

    public List<BattlePawn> GetSortedDeadMembers()
    {
        int iVar1;
        List<BattlePawn> this_00;
        BattlePawn item;
        BattlePartyManager pBVar2;
        BattleParty pBVar3;
        int IDMNGAEOCBB;

        this_00 = new();
        IDMNGAEOCBB = 0;
        while (true)
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetUserParty();
            iVar1 = pBVar3.GetDeadMemberCount(false);
            if ((iVar1) <= (IDMNGAEOCBB))
            {
                break;
            }
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetUserParty();
            item = pBVar3.GetDeadMemberByIndex(IDMNGAEOCBB, false);
            this_00.Add(item);
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        this_00.Sort((ANHELAKFIGB, PCOADJCPOEN) =>
        {
            bool bVar1;
            int iVar2;
            int iVar3;
            bool uVar4;
            int iStack_24;

            iStack_24 = ANHELAKFIGB.GetGrade();
            iVar2 = PCOADJCPOEN.GetGrade();
            uVar4 = Inlined.FUN_024e61bc(iStack_24, iVar2);
            if (!uVar4)
            {
                iStack_24 = ANHELAKFIGB.GetGrade();
                iVar2 = PCOADJCPOEN.GetGrade();
            }
            else
            {
                bVar1 = PCOADJCPOEN.IsAwaken();
                uVar4 = Inlined.FUN_012402dc(ANHELAKFIGB.IsAwaken(), bVar1);
                if (!uVar4)
                {
                    bVar1 = PCOADJCPOEN.IsAwaken();
                    iVar3 = Inlined.FUN_012403e4(ANHELAKFIGB.IsAwaken(), bVar1);
                    return -(iVar3);
                }
                iStack_24 = ANHELAKFIGB.GetCurrentLevel();
                iVar2 = PCOADJCPOEN.GetCurrentLevel();
                uVar4 = Inlined.FUN_024e61bc(iStack_24, iVar2);
                if (uVar4)
                {
                    return 0;
                }
                iStack_24 = ANHELAKFIGB.GetCurrentLevel();
                iVar2 = PCOADJCPOEN.GetCurrentLevel();
            }
            iVar3 = Inlined.FUN_024e6118(iStack_24, iVar2);
            return -(iVar3);
        });
        return this_00;
    }

}