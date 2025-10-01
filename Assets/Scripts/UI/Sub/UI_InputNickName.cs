using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_InputNickName : BaseSubUI
{
    private UIInput PFBJILMMGMC;
    private GameObject OGHGCODMBDN;
    private Action DMGELPNKLBD;
    private bool LJOJKBMLKHC;

    public void Init(Action EELLCGMECNG)
    {
        Color LNENGBAHBKI;
        Transform pTVar1;
        Transform pTVar2;
        UIInput pUVar3;
        GameObject pGVar4;
        UIButton this_00;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        Color CStack_60;

        pTVar1 = this.transform;
        this.LJOJKBMLKHC = false;
        this.DMGELPNKLBD = EELLCGMECNG;
        pTVar2 = pTVar1.Find("Background/Input");
        pUVar3 = pTVar2.GetComponent<UIInput>();
        this.PFBJILMMGMC = pUVar3;
        pTVar2 = pTVar1.Find("Background/Normal_Group");
        pGVar4 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar2 = pTVar1.Find("Background/Change_Group");
        pGVar4 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pTVar2 = pTVar1.Find("Background/Normal_Group/Button_Ok/Block");
        pGVar4 = pTVar2.gameObject;
        this.OGHGCODMBDN = pGVar4;
        pTVar2 = pTVar1.Find("Background/Normal_Group/Button_Ok");
        this_00 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(this_00.onClick, () => ClickOk(true));
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Label_No");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pUVar3 = this.PFBJILMMGMC;
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common_msg0033");
        pUVar3.defaultText = pSVar7;
        pUVar3 = this.PFBJILMMGMC;
        CStack_60 = new(0.58f, 0.58f, 0.58f);
        LNENGBAHBKI = CStack_60;
        pUVar3.defaultColor = LNENGBAHBKI;
        pTVar2 = pTVar1.Find("Background/Label_Contents");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common_msg0032");
        pUVar5.text = pSVar7;
        pTVar2 = pTVar1.Find("Background/Change_Group/Button_Change/Label_No");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0001");
        pUVar5.text = pSVar7;
        pTVar2 = pTVar1.Find("Background/Change_Group/Button_No/Label_Yes");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0008");
        pUVar5.text = pSVar7;
        pTVar1 = pTVar1.Find("Background/Label_Title");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0064");
        pUVar5.text = pSVar7;
        return;
    }

    private void ClickOk(bool DDMNFCJNICE)
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        if ((this.LJOJKBMLKHC) == (false))
        {
            return;
        }
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_InputNickName);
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

    private bool IsCorrect(string BGJPPJGAGKJ)
    {
        throw new NotImplementedException();
    }
}