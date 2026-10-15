using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_InputId : BaseSubUI
{
    private UIInput PFBJILMMGMC;
    private GameObject OGHGCODMBDN;
    private Action DMGELPNKLBD;

    public void Init(Action EELLCGMECNG)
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
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Button_Ok");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickOk);
        return;
    }


    public void Update()
    {
        bool bVar1;
        string this_00;
        GameObject BGPFPBHEKJL;
        UILabel this_01;

        this_01 = this.PFBJILMMGMC.label;
        this_00 = this_01.text;
        BGPFPBHEKJL = this.OGHGCODMBDN;
        bVar1 = IsCorrect(this_00);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
        return;
    }

    public bool IsCorrect(string BGJPPJGAGKJ)
    {
        int iVar2;
        int index;
        char uVar1;

        iVar2 = BGJPPJGAGKJ.Length;
        if ((iVar2) != (0))
        {
            index = 0;
            do
            {
                iVar2 = BGJPPJGAGKJ.Length;
                if ((iVar2) <= (index))
                {
                    return true;
                }
                uVar1 = BGJPPJGAGKJ[index];
                index = (index) + (1);
            } while ((uVar1) != (' '));
            iVar2 = 0;
        }
        return iVar2 != 0;
    }


    public void ClickOk()
    {
        string HHHAAPFAKPI;

        HHHAAPFAKPI = this.PFBJILMMGMC.value;
        LocalPlayerData.SetData_2(LocalPlayerData.Type.ID, HHHAAPFAKPI);
        this.DMGELPNKLBD.Invoke();
        return;
    }

}