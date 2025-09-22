using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;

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

}