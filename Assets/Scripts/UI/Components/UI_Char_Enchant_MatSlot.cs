using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Enchant_MatSlot : MonoBehaviour
{
    public GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    private GameObject GDINECDOCEF;
    private UI_PortraitInfo LHALJGKIHAE;
    private GameObject KCDBEOJDCNF;
    private Action PACMHOMAIBI;
    private Action JDKDCKEIKNH;
    private GameObject KGBILCHAEKM;
    private GameObject BOJEDACNLGE;

    public CharacterObj mCharObj {  get => _HJFDJPOFPHH_k__BackingField; }

    public void Init(Action PFCKOPNIJJE, Action LJGCKCCJPNO)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UIButton pUVar4;

        this.PACMHOMAIBI = PFCKOPNIJJE;
        this.JDKDCKEIKNH = LJGCKCCJPNO;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Frame_Legend");
        pGVar3 = pTVar2.gameObject;
        this.BOJEDACNLGE = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Item");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Item");
            pGVar3 = pTVar2.gameObject;
            this.GDINECDOCEF = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Item/Skill");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Item/Skill");
            pGVar3 = pTVar2.gameObject;
            this.KCDBEOJDCNF = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Item/Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pUVar4 = this.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickThis);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Activation");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Background/Activation");
            pGVar3 = pTVar2.gameObject;
            this.KGBILCHAEKM = pGVar3;
            pGVar3.SetActive(false);
        }
        this.Clear();
        return;
    }

    public void ClickThis()
    {
        bool uVar3;
        Action this_00;
        GameDefine.CharacterObj aEStack_1b0;
        GameDefine.CharacterObj aEStack_f0;

        aEStack_f0 = this._HJFDJPOFPHH_k__BackingField;
        aEStack_1b0 = new();
        uVar3 = aEStack_f0.Equals(aEStack_1b0);
        if (!uVar3)
        {
            this.Clear();
            this_00 = this.JDKDCKEIKNH;
        }
        else
        {
            this_00 = this.PACMHOMAIBI;
            if ((this_00) == (null))
            {
                return;
            }
        }
        this_00.Invoke();
        return;
    }

    public void Clear()
    {
        GameObject BGPFPBHEKJL;
        this._HJFDJPOFPHH_k__BackingField = new();
        BGPFPBHEKJL = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.SetActive_CharIcon(false);
        return;
    }

    public void SetActive_CharIcon(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject x;

        x = this.GDINECDOCEF;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GDINECDOCEF.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, bool HPGOBAHNMBE)
    {
        bool bVar1;
        GameObject x;
        GameObject pGVar2;
        UI_PortraitInfo this_01;
        CharacterObj GStack_1d0;
        CharacterObj auStack_110;

        this._HJFDJPOFPHH_k__BackingField = EANLOPNHBIE;
        pGVar2 = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.SetActive_CharIcon(true);
        this_01 = this.LHALJGKIHAE;
        auStack_110 = EANLOPNHBIE;
        GStack_1d0 = auStack_110;
        this_01.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        x = this.KCDBEOJDCNF;
        bVar1 = x != null;
        if (bVar1)
        {
            pGVar2 = this.KCDBEOJDCNF;
            UtilityClass.SetActiveSafe(pGVar2, HPGOBAHNMBE);
        }
        return;
    }

    public void SetActivation(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject x;
        x = this.KGBILCHAEKM;
        bVar1 = x != null;
        if (bVar1)
        {
            this.KGBILCHAEKM.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }
}