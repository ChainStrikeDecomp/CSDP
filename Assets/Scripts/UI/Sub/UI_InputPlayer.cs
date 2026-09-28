using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

// this is an extension UI based on UI_InputId.
// it's used by the Local Alt login method, to log in as a non-primary
// local user.
public class UI_InputPlayer : BaseSubUI
{
    private UIInput PFBJILMMGMC;
    private GameObject OGHGCODMBDN;
    private Action<int> DMGELPNKLBD;

    public void Init(Action<int> EELLCGMECNG)
    {
        Transform pTVar1;
        UIInput pUVar2;
        GameObject pGVar3;
        UIButton pUVar4;

        this.DMGELPNKLBD = EELLCGMECNG;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Input");
        pUVar2 = pTVar1.GetComponent<UIInput>();
        this.PFBJILMMGMC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Button_Ok/Block");
        pGVar3 = pTVar1.gameObject;
        this.OGHGCODMBDN = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Button_Ok");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickOk);
        return;
    }

    public void ClickOk()
    {
        if (!int.TryParse(this.PFBJILMMGMC.value, out var inputId))
        {
            CommonMessageBox.Instance.ShowOk("ID must be a number.", "", "Invalid Input", null);
            return;
        }
        this.DMGELPNKLBD.Invoke(inputId);
    }

}