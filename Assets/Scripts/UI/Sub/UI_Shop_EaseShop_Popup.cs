using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Shop_EaseShop_Popup : BaseSubUI
{
    private UILabel[] JFLLCNJCMJL;
    private UIGrid HFNCHNGGCHP;
    private Transform EKJOPBPIPDN;
    private GameObject LLJPLIMGGHF;
    private List<UI_Shop_NormalSlot.Slot> ADDKAAINAKP;
    private Action ILNEMNLBJMO;

    public UI_Shop_EaseShop_Popup() : base()
    {
        List<UI_Shop_NormalSlot.Slot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    public override void Awake()
    {
        bool LNENGBAHBKI;
        Transform pTVar1;
        UILabel[] pUVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UIGrid pUVar7;
        GameObject pGVar8;
        TableManager pTVar9;
        string pSVar10;
        GameInfo this_00;
        List<EventDelegate> pLVar12;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Background");
        pUVar2 = new UILabel[4];
        pTVar3 = pTVar1.Find("Group_Goods/Gold_12/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[0] = pUVar4;
        pTVar3 = pTVar1.Find("Group_Goods/Cash_13/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[1] = pUVar4;
        pTVar3 = pTVar1.Find("Group_Goods/PVE_15/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[2] = pUVar4;
        pTVar3 = pTVar1.Find("Group_Goods/Heart_18/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[3] = pUVar4;
        this.JFLLCNJCMJL = pUVar2;
        pTVar3 = pTVar1.Find("Scroll View/Grid");
        this.EKJOPBPIPDN = pTVar3;
        pUVar7 = pTVar3.GetComponent<UIGrid>();
        this.HFNCHNGGCHP = pUVar7;
        pTVar3 = pTVar1.Find("Scroll View/Goods_Small");
        pGVar8 = pTVar3.gameObject;
        this.LLJPLIMGGHF = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar3 = pTVar1.Find("Label_Title");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("lobby_0004");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Group_Notice/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("shop0032");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Notice/Label_Notice");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("shop0033");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Per/Label_Notice");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common2014");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Button_X");
        var pUVar7_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7_1.onClick, UI_Shop_EaseShop_Popup_c__Awake_b__6_0);
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Notice");
        pUVar7_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7_1.onClick, ClickWithdrawSubscription);
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Per");
        pUVar7_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7_1.onClick, ClickPercentageSubscription);
        pTVar1 = pTVar1.Find("Group_Notice");
        pGVar8 = pTVar1.gameObject;
        this_00 = GameInfo.Instance;
        LNENGBAHBKI = this_00.IsUseWithdrawOffer();
        UtilityClass.SetActiveSafe(pGVar8, LNENGBAHBKI);
        return;
    }

    private void UI_Shop_EaseShop_Popup_c__Awake_b__6_0()
    {
        throw new NotImplementedException();
    }

    private void ClickWithdrawSubscription()
    {
        throw new NotImplementedException();
    }

    private void ClickPercentageSubscription()
    {
        throw new NotImplementedException();
    }

    public void Set(GameDefine.Shop_Tab_Tmp EDIJJKAHHHC, Action MGCFOAADLMH)
    {
        throw new NotImplementedException();
    }
}