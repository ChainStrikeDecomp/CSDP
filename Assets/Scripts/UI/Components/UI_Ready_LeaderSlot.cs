using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Ready_LeaderSlot : MonoBehaviour
{
    private GameObject BALMJGLIKLB;
    private UI_PortraitInfo PGEGLPOPJAN;
    private Action KGILOIKJDKC;
    public Base_UI_Ready.eTEAM mTeam;
    private GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;

    public GameDefine.CharacterObj mCharObj { get => _HJFDJPOFPHH_k__BackingField; }

    public void Init(Base_UI_Ready.eTEAM FDIGAHNJJNK, Action BDFGJDLPMFO)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_PortraitInfo this_00;
        UIButton pUVar3;

        this.KGILOIKJDKC = BDFGJDLPMFO;
        this.mTeam = FDIGAHNJJNK;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Fx_Selecting");
        pGVar2 = pTVar1.gameObject;
        this.BALMJGLIKLB = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Common_CharacterInfo");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_PortraitInfo>();
        this.PGEGLPOPJAN = this_00;
        this_00.Init();
        pGVar2 = this.PGEGLPOPJAN.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pUVar3 = this.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, ClickButton);
        return;
    }

    public void ClickButton()
    {
        if ((this.KGILOIKJDKC) != (null))
        {
            this.KGILOIKJDKC.Invoke();
            return;
        }
        return;
    }

    public void SetEffect(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.BALMJGLIKLB;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

}