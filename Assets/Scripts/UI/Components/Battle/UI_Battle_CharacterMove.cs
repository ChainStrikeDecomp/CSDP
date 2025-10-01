using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_CharacterMove : MonoBehaviour
{
    private BattlePawn _NHMMPPAGECM_k__BackingField;
    private UILabel IDGPIDGNFGG;
    private TweenScale MJMEGMPBOOP;
    private TweenScale KKFHNFLEJAL;
    private Action EOEAMHCBKNC; 
    private GameObject LPMAADBCPKP;

    public void Init()
    {
        Transform pTVar1;
        GameObject pGVar2;
        TweenScale pTVar3;
        UIEventTrigger pUVar5;

        this.SetAp();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimd");
        pGVar2 = pTVar1.gameObject;
        this.LPMAADBCPKP = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_select_start");
        pTVar3 = pTVar1.GetComponent<TweenScale>();
        this.MJMEGMPBOOP = pTVar3;
        EventDelegate.Set(pTVar3.onFinished, DoSelectEffect);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_select");
        pTVar3 = pTVar1.GetComponent<TweenScale>();
        this.KKFHNFLEJAL = pTVar3;
        pUVar5 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar5.onPress, DoPress);
        return;
    }

    public void DoPress()
    {
        if ((this.EOEAMHCBKNC) != (null))
        {
            this.EOEAMHCBKNC.Invoke();
            return;
        }
        return;
    }

    public void DoSelectEffect()
    {
        GameObject pGVar1;

        pGVar1 = this.MJMEGMPBOOP.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.KKFHNFLEJAL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.KKFHNFLEJAL.ResetToBeginning();
        this.KKFHNFLEJAL.PlayForward();
        return;
    }

    public void SetAp()
    {
        bool bVar1;
        Transform pTVar2;
        string LNENGBAHBKI;
        UILabel pUVar3;
        BattlePawn x;
        AppliedSpellStr GStack_1f0;
        int local_34;

        local_34 = 0;
        pUVar3 = this.IDGPIDGNFGG;
        bVar1 = pUVar3 == null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Lb_Ap");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.IDGPIDGNFGG = pUVar3;
        }
        local_34 = 1;
        x = this._NHMMPPAGECM_k__BackingField;
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this._NHMMPPAGECM_k__BackingField.IsAppliedSpell(GameDefine.ESPELL_TYPE.AP_CONSUME_DECREASE, false);
            if (bVar1)
            {
                GStack_1f0 = this._NHMMPPAGECM_k__BackingField.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.AP_CONSUME_DECREASE);
                GStack_1f0.mSpellInfo.mChangeValue01 = (1) - (GStack_1f0.mSpellInfo.mChangeValue01);
                local_34 = GStack_1f0.mSpellInfo.mChangeValue01;
                local_34 = Mathf.Max(0, GStack_1f0.mSpellInfo.mChangeValue01);
            }
        }
        pUVar3 = this.IDGPIDGNFGG;
        LNENGBAHBKI = local_34.ToString();
        pUVar3.text = LNENGBAHBKI;
        return;
    }

    public void SetData(BattlePawn IGBLBAECHJP, Action MCHAIMBOCLG, bool EDDBIHDIAFC)
    {
        bool bVar2;
        int iVar3;
        GameObject pGVar4;
        bool uVar7;
        BattlePartyManager this_00;
        BattleParty this_01;
        AppliedSpellStr aEStack_568;
        AppliedSpellStr GStack_3b0;
        AppliedSpellStr aEStack_1f8;

        aEStack_1f8 = new();
        this._NHMMPPAGECM_k__BackingField = IGBLBAECHJP;
        this.EOEAMHCBKNC = MCHAIMBOCLG;
        this.SetAp();
        pGVar4 = this.KKFHNFLEJAL.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pGVar4 = this.MJMEGMPBOOP.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        if (EDDBIHDIAFC)
        {
            bVar2 = IGBLBAECHJP.IsCanAction();
            if (!(bVar2))
            {
                pGVar4 = this.LPMAADBCPKP;
                bVar2 = true;
                UtilityClass.SetActiveSafe(pGVar4, bVar2);
                return;
            }
            GStack_3b0 = IGBLBAECHJP.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.CHARM);
            aEStack_1f8 = GStack_3b0;
            aEStack_568 = new();
            uVar7 = aEStack_1f8.Equals(aEStack_568);
            if (!uVar7)
            {
                pGVar4 = this.LPMAADBCPKP;
                bVar2 = true;
                UtilityClass.SetActiveSafe(pGVar4, bVar2);
                return;
            }
            bVar2 = IGBLBAECHJP.GetDidMoveForMultiActionModeInCurrentTurn();
            pGVar4 = this.LPMAADBCPKP;
            if (!(bVar2))
            {
                this_00 = BattlePartyManager.Instance;
                this_01 = this_00.GetUserParty();
                iVar3 = this_01.GetActionPoint();
                bVar2 = (iVar3) < (1);
                UtilityClass.SetActiveSafe(pGVar4, bVar2);
                return;
            }
        }
        else
        {
            pGVar4 = this.LPMAADBCPKP;
        }
        bVar2 = true;
        UtilityClass.SetActiveSafe(pGVar4, bVar2);
        return;
    }

    public void SetCheck(bool AEPNDFAFOOH)
    {
        GameObject pGVar2;

        pGVar2 = this.KKFHNFLEJAL.gameObject;
        if (!(AEPNDFAFOOH))
        {
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.MJMEGMPBOOP.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            return;
        }
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.MJMEGMPBOOP.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        this.MJMEGMPBOOP.ResetToBeginning();
        this.MJMEGMPBOOP.PlayForward();
        return;
    }

}