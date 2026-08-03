using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_AppliedSpell : MonoBehaviour
{
    public GameDefine.AppliedSpellStr _BDENEAPNLOF_k__BackingField;
    private UISprite GGKLDCHNAEE;
    private UILabel OOMLCLMIPPN;
    private Action EOEAMHCBKNC;

    public AppliedSpellStr mSpell { get => _BDENEAPNLOF_k__BackingField; }

    public void Init()
    {
        bool bVar1;
        UISprite pUVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UIEventTrigger x;

        pUVar2 = this.GetComponent<UISprite>();
        this.GGKLDCHNAEE = pUVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.OOMLCLMIPPN = pUVar4;
        x = this.GetComponent<UIEventTrigger>();
        bVar1 = x != null;
        if (bVar1)
        {
            EventDelegate.Set(x.onPress, DoPress);
            return;
        }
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

    public bool SetData(AppliedSpellStr JKAPBKMDFHI, Action MCHAIMBOCLG)
    {
        ESPELL_TYPE sVar1;
        bool bVar2;
        int piVar3;
        string LNENGBAHBKI;
        UILabel this_00;
        UISprite this_01;

        this._BDENEAPNLOF_k__BackingField = JKAPBKMDFHI;
        this.EOEAMHCBKNC = MCHAIMBOCLG;
        bVar2 = string.IsNullOrEmpty(JKAPBKMDFHI.mResourceTable.mIconRsc);
        this_01 = this.GGKLDCHNAEE;
        if (bVar2)
        {
            this_01.spriteName = string.Empty;
            if ((this.OOMLCLMIPPN) != (null))
            {
                this.OOMLCLMIPPN.text = string.Empty;
                return false;
            }
        }
        this_01.spriteName = JKAPBKMDFHI.mResourceTable.mIconRsc;
        sVar1 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
        if (((sVar1) == ESPELL_TYPE.OVERLAP_STAMP) || ((sVar1) == ESPELL_TYPE.COUNT_SHIELD))
        {
            this_00 = this.OOMLCLMIPPN;
            piVar3 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
        }
        else
        {
            this_00 = this.OOMLCLMIPPN;
            if ((99) < (JKAPBKMDFHI.mKeepTurn_Origin))
            {
                LNENGBAHBKI = string.Empty;
                this_00.text = LNENGBAHBKI;
                return true;
            }
            piVar3 = JKAPBKMDFHI.mKeepTurn_Current;
        }
        LNENGBAHBKI = piVar3.ToString();
        this_00.text = LNENGBAHBKI;
        return true;
    }

}