using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Costume_Char_Popup_Use : UI_Costume_Char_Popup_Base
{
    private UIToggle CBDLHADFOBH;
    private UIButton EKEOEHEBONF;
    private UIButton CLEJLLHAJKF;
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
        WaitForSeconds this_00;
        GameTableDataStr GVar12;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Lock");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.EKEOEHEBONF = pUVar3;
        EventDelegate.Set(pUVar3.onClick, ClickLock);
        pUVar5 = this.EKEOEHEBONF.GetComponent<UIToggle>();
        this.CBDLHADFOBH = pUVar5;
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Preview");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0611");
        pUVar7.text = pSVar9;
        EventDelegate.Set(pUVar6.onClick, ClickPreview);
        pTVar2 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Clear");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.CLEJLLHAJKF = pUVar3;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0067");
        pUVar7.text = pSVar9;
        EventDelegate.Set(this.CLEJLLHAJKF.onClick, ClickClear);
        pTVar1 = pTVar1.Find("UI_Costume_Char_Popup_Use_Btn_Ability");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6.onClick, ClickAbility);
        EventDelegate.Set(this.EFJNFLEILFD.onClick, ClickClose);
        pTVar8 = TableManager.Instance;
        GVar12 = pTVar8.GetGameInfo(0x4963c, 0);
        this_00 = new((GVar12.mValue01) / (1000.0f));
        this.KGOLNKHFKEM = this_00;
        return;
    }

    public void ClickPreview()
    {
        throw new NotImplementedException();
    }

    public void ClickAbility()
    {
        throw new NotImplementedException();
    }

    public void ClickClear()
    {
        throw new NotImplementedException();
    }

    public void ClickClose()
    {
        throw new NotImplementedException();
    }

    public void ClickLock()
    {
        throw new NotImplementedException();
    }

    public override void SetData(CharacterObj EANLOPNHBIE, EquipmentCostumeStr NJHDLAAILAP, bool KCIHJIMHDDA, Action PJHADGLDCNE, Action<int> MNENCCOOJKB = null)
    {
        throw new NotImplementedException();
    }

    public override void SetCostumeData(EquipmentCostumeStr NJHDLAAILAP)
    {
        throw new NotImplementedException();
    }
}