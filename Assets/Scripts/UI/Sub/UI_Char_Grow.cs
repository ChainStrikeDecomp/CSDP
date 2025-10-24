using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;
using System;
using static GameDefine;

public class UI_Char_Grow : BaseSubUI
{
    private eSTATE _NKHBHBLILCE_k__BackingField;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private bool HCDHMPIPBEL;

    public eSTATE mCurState
    {
        get => _NKHBHBLILCE_k__BackingField;
        set => _NKHBHBLILCE_k__BackingField = value;
    }

    public enum eSTATE
    {
        ENCHANT = 0,
        EVOLUTION = 1,
        EVOLUTION_COMPLETE = 2,
        AWAKEN = 3,
        AWAKEN_COMPLETE = 4,
        TRANS = 5,
        TRANS_COMPLETE = 6,
        ULTIMATE = 7
    }

    public override void Awake()
    {
        base.Awake();
        this.InitTabs();
        this._NKHBHBLILCE_k__BackingField = 0;
        return;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        UIToggle pOVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIToggle pUVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_1");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        // pOVar2
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = pOVar2.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.ENCHANT);
                return;
            }
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment03");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment03");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_2");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        // pOVar2
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = pOVar2.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.EVOLUTION);
                return;
            }
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment04");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment04");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_3");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        // pUVar7
        EventDelegate.Set(pUVar7.onChange, () =>
        {
            bool bVar1;

            bVar1 = pUVar7.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.AWAKEN);
                return;
            }
            return;
        });
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0008");
        pUVar4.text = pSVar6;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0008");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_4");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        // pOVar2
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = pOVar2.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.TRANS);
                return;
            }
            return;
        });
        pOVar2.value = true;
        return;
    }

    private void SetState(eSTATE DJGCFHHJPLL)
    {
        throw new NotImplementedException();
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        this.FHKHNNOKAMK = EANLOPNHBIE;
        if ((this.HCDHMPIPBEL) != (false))
        {
            this.SetState(this._NKHBHBLILCE_k__BackingField);
            return;
        }
        this.HCDHMPIPBEL = true;
        return;
    }

    internal bool GetIsValidUltimate()
    {
        throw new NotImplementedException();
    }
}