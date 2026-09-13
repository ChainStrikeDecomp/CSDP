using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Costume_Char_Popup_Select : UI_Costume_Char_Popup_Base
{
    private UIToggle CBDLHADFOBH;
    private UIButton EKEOEHEBONF;
    private UIButton DKPJJKCFKLM;
    private UIButton GAADHHAIJHK;
    private GameObject PAGADPBIBDI;
    private BoxCollider KJELBGCGAOI;
    private GameDefine.EquipmentCostumeStr BKGAIFJBKHI;
    private WaitForSeconds KGOLNKHFKEM;

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UIToggle pUVar5;
        UIButton pUVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        GameObject pGVar10;
        WaitForSeconds this_00;
        List<EventDelegate> pLVar12;
        GameTableDataStr GVar13;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Lock");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.EKEOEHEBONF = pUVar3;
        pLVar12 = pUVar3.onClick;
        EventDelegate.Set(pLVar12, this.ClickLock);
        pUVar5 = this.EKEOEHEBONF.GetComponent<UIToggle>();
        this.CBDLHADFOBH = pUVar5;
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Preview");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0611");
        pUVar7.text = pSVar9;
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickPreview);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Sell");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0070");
        pUVar7.text = pSVar9;
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickSell);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Buy");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.DKPJJKCFKLM = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0616");
        pUVar7.text = pSVar9;
        pLVar12 = this.DKPJJKCFKLM.onClick;
        EventDelegate.Set(pLVar12, this.ClickBuy);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Install");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.GAADHHAIJHK = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0071");
        pUVar7.text = pSVar9;
        pLVar12 = this.GAADHHAIJHK.onClick;
        EventDelegate.Set(pLVar12, this.ClickInstall);
        pTVar2 = this.GAADHHAIJHK.transform;
        pTVar2 = pTVar2.Find("Dim");
        pGVar10 = pTVar2.gameObject;
        this.PAGADPBIBDI = pGVar10;
        var pUVar6_1 = this.GAADHHAIJHK.GetComponent<BoxCollider>();
        this.KJELBGCGAOI = pUVar6_1;
        pTVar1 = pTVar1.Find("UI_Costume_Char_Popup_Select_Btn_Ability");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        pLVar12 = pUVar6.onClick;
        EventDelegate.Set(pLVar12, this.ClickAbility);
        pLVar12 = this.EFJNFLEILFD.onClick;
        EventDelegate.Set(pLVar12, this.ClickClose);
        pTVar8 = TableManager.Instance;
        GVar13 = pTVar8.GetGameInfo(0x4963c, 0);
        this_00 = new((GVar13.mValue01) / (1000.0f));
        this.KGOLNKHFKEM = this_00;
        return;
    }

    public UI_Costume_Char_Popup_Select()
    {
        this.LKBAIPPCCDJ = 1;
        return;
    }

    public void ClickClose()
    {
        throw new NotImplementedException();
    }

    public void ClickInstall()
    {
        throw new NotImplementedException();
    }

    public void ClickBuy()
    {
        throw new NotImplementedException();
    }

    public void ClickSell()
    {
        throw new NotImplementedException();
    }

    public void ClickPreview()
    {
        throw new NotImplementedException();
    }

    public void ClickLock()
    {
        throw new NotImplementedException();
    }

    public void ClickAbility()
    {
        UIManager this_00;
        UI_Collection_Effect_State_Popup this_01;
        EquipmentCostumeStr GStack_80;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_State_Popup) as UI_Collection_Effect_State_Popup;
        GStack_80 = this.NAJMBBMFFAI;
        this_01.SetCostumeObj(GStack_80, UI_Collection_Effect_State_Popup.eTYPE.COSTUME_SELECT);
        return;
    }
}