using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Char_Conversion_Result : BaseSubUI
{
    private UILabel CLBPGHHJPOK;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        List<EventDelegate> pLVar7;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0286");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Reward/Slot/Label_Name");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("goods_45");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Char_Conversion_Result_Btn_Ok/Label_Ok");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0001");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Char_Conversion_Result_Btn_Shop/Label_Shop");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0074");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Reward/Slot/Label_Name/Label_Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.CLBPGHHJPOK = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Char_Conversion_Result_Btn_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar5.onClick;
        EventDelegate.Set(pLVar7, this.CustomBackFunction);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/UI_Char_Conversion_Result_Btn_Shop");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar5.onClick;
        EventDelegate.Set(pLVar7, this.ClickShop);
        return;
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Result);
        return;
    }

    public void ClickShop()
    {
        UPSceneManager this_00;
        UIManager pUVar1;

        this_00 = UPSceneManager.Instance;
        this_00.BeginFade(() =>
        {
            UIManager this_00;
            UI_Shop_Honor this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
            this_01.Set(UI_Shop_Honor.eTYPE.SOUL_STONE, null);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Bundle);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Result);
        return;
    }

    public void Set(int LABOJOAMEBN)
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_24;
        this_00 = this.CLBPGHHJPOK;
        iStack_24 = LABOJOAMEBN;
        LNENGBAHBKI = UtilityClass.StrFormat("x{0}", iStack_24);
        this_00.text = LNENGBAHBKI;
        return;
    }
}