using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Summon_Select_Character_Slot : MonoBehaviour
{
    private UI_PortraitInfo _BLCHACJAOBB_k__BackingField;
    private GameObject BDMAMNILJCF;
    private GameDefine.CharacterTableStr _PBIOICCOKAP_k__BackingField;
    private Action<GameDefine.CharacterTableStr> OOEDPDKLLFK;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_PortraitInfo this_00;
        UIEventTrigger pUVar3;
        Callback this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_PortraitInfo");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_PortraitInfo>();
        this._BLCHACJAOBB_k__BackingField = this_00;
        this_00.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Ban");
        pGVar2 = pTVar1.gameObject;
        this.BDMAMNILJCF = pGVar2;
        pUVar3 = this.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.DoClick);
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

    public void SetData(CharacterTableStr EANLOPNHBIE, Action<CharacterTableStr> NNKJNLIBJIB)
    {
        short sVar2;
        GameObject BGPFPBHEKJL;
        UI_PortraitInfo this_00;

        this._PBIOICCOKAP_k__BackingField = EANLOPNHBIE;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        sVar2 = EANLOPNHBIE.mCharacterGroupUID;
        BGPFPBHEKJL = this._BLCHACJAOBB_k__BackingField.gameObject;
        if ((sVar2) < (1))
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.BDMAMNILJCF, true);
            return;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        UtilityClass.SetActiveSafe(this.BDMAMNILJCF, false);
        this_00 = this._BLCHACJAOBB_k__BackingField;
        var auStack_f8 = this._PBIOICCOKAP_k__BackingField;
        var GStack_1d8 = auStack_f8;
        this_00.SetData_1(GStack_1d8, GameDefine.EPARTY_TYPE.USER, 1, new());
        return;
    }
}